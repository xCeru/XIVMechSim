using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using XIVMechSim.Core.Game.Ai;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Core.SimObjects;
using XIVMechSim.Scenarios;
using XIVMechSim.Scenarios.Top;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

// EU LPDU. Two stacks (SW / NE) rotate clockwise with the Flame Thrower cones, staying one
// step ahead of the chase; each rotation step also clears the Ballistic Impact puddle that
// just spawned under the stack. Missile players split 4.5s before their debuff expires,
// drop the missile 40° ahead of their stack, keep rotating while out, and rejoin before
// their group's next Condensed Wave Cannon so exactly three soak each line. For Diffuse
// Wave Cannon the tanks stand farther out than anyone else (NW / NE) and take the five
// volleys while the non-tanks wait inside the hitbox, in the two windows between the
// west / south / east Wave Cannon beam corridors; each Wave Cannon set walks out to its
// beam spot, fires, and walks back.
public sealed class TopP1PantokratorAi : IScenarioAi<TopP1PantokratorState>
{
    public string Name => "LPDU";
    public string Group => "LPDU";

    // Ring radii from the boss, scenario-local.
    private const float StackRadius = 12.5f;
    private const float MissileRadius = 15f;
    private const float TankRadius = 14f;
    private const float BeamRadius = 12f;
    private const float InsideRadius = 7f;

    // The missile player rides this far clockwise of their stack, outside it.
    private const float MissileOffset = 40f;
    private const float StepBearing = 30f;
    private const float Group1Base = 225f;   // SW
    private const float Group2Base = 45f;    // NE
    private const float MovePrompt = 0.3f;
    private const float SplitLead = 4.5f;
    private const float RejoinAfter = 5.5f;

    // Flame Thrower cast starts; the cones point at bearing 178.2 + 30k (compass) and the
    // stacks answer base + 30k, one 60°-cone width ahead of the chase.
    private static readonly float[] FlameCasts =
    [
        7.11f, 9.13f, 11.14f, 13.15f, 15.12f, 17.14f, 19.15f,
        21.12f, 23.13f, 25.14f, 27.15f, 29.16f, 31.12f, 33.13f,
    ];

    // Guided Missile expiries per wave; wave i belongs to In-Line i + 1.
    private static readonly float[] MissileTimes = [17.01f, 22.99f, 28.98f, 35.01f];

    // Beam spots sit just south of the D/B waymarks: outside both tank cones (which cover
    // 255-15 and 345-105) yet far enough from each other's corridors.
    private const float BeamEast = 108f;
    private const float BeamSouth = 180f;
    private const float BeamWest = 252f;

    // Inside-hitbox windows between the three beam corridors (each corridor sweeps
    // half-width 3y: at InsideRadius that is ~25° around its bearing).
    private static readonly float[] EastWindow = [137f, 144f, 152f];
    private static readonly float[] WestWindow = [210f, 217f, 224f];

    private TopP1PantokratorState state = null!;
    private SimWorld world = null!;
    private AiManager ai = null!;
    private Dictionary<PartyRole, bool> inGroup1 = null!;
    private readonly Dictionary<PartyRole, (float Split, float Rejoin)> missileWindow = new();
    private readonly Dictionary<PartyRole, Vector2> windowSpot = new();

    public void Run(TopP1PantokratorState s, SimWorld simWorld)
    {
        state = s;
        world = simWorld;
        ai = new AiManager(world);
        inGroup1 = TopLightParties.SplitByInLine(state.WithNumber);
        missileWindow.Clear();
        windowSpot.Clear();

        PlanMissileWindows();
        PlanRotation();
        PlanWaveCannonPhase();
    }

    private void PlanMissileWindows()
    {
        for (var wave = 0; wave < MissileTimes.Length; wave++)
        {
            var expiry = MissileTimes[wave];
            var window = (Split: expiry - SplitLead, Rejoin: expiry + RejoinAfter);
            foreach (var role in state.WithNumber(wave + 1))
                missileWindow[role] = window;
        }
    }

    // One move per rotation step for every role: the stack ring, or the missile ring for
    // whoever is out dropping theirs. Targets are absolute, so a step and a puddle dodge
    // landing on the same spot collapse into one move.
    private void PlanRotation()
    {
        // Approach: everyone to their group's base spot before the first cone.
        foreach (var role in PerRole.All)
            Go(0.3f, role, Spot(BaseOf(role), StackRadius), 0.5f, 6.5f);

        // Move k targets base + 30k. Moves 1-13 follow the first thirteen casts; move 14 is
        // the final puddle dodge, after the last cast but before its puddle resolves.
        var moveTimes = FlameCasts.Take(FlameCasts.Length - 1).Select(c => c + 0.4f).Append(33.1f).ToArray();
        for (var k = 1; k <= moveTimes.Length; k++)
        {
            var move = moveTimes[k - 1];
            var arrival = k < moveTimes.Length ? moveTimes[k] - 0.05f : FlameCasts[^1] + 3.8f;
            foreach (var role in PerRole.All)
            {
                var bearing = BaseOf(role) + StepBearing * k;
                var outNow = missileWindow.TryGetValue(role, out var window) && move >= window.Split && move <= window.Rejoin;
                var target = outNow ? Spot(bearing + MissileOffset, MissileRadius) : Spot(bearing, StackRadius);
                Go(move, role, target, 0.3f, arrival);
            }
        }

        // Splits: pre-position to the next rotation step's missile spot.
        foreach (var (role, window) in missileWindow)
        {
            var k = NextMoveIndex(moveTimes, window.Split);
            Go(window.Split, role, Spot(BaseOf(role) + StepBearing * k + MissileOffset, MissileRadius), 0.3f, window.Split + 2f);
            // Rejoin before the group's next cannon; the wave-4 player rejoins via the
            // window move instead (the puddles are done by then).
            if (window.Rejoin < 38f)
                Go(window.Rejoin, role, Spot(BaseOf(role) + StepBearing * LastMoveIndex(moveTimes, window.Rejoin), StackRadius), 0.3f, window.Rejoin + 2.5f);
        }
    }

    private void PlanWaveCannonPhase()
    {
        var nonTanks = PerRole.All.Where(r => r is not (PartyRole.MainTank or PartyRole.OffTank)).ToList();
        var set1 = state.WaveCannonSet1.OrderBy(r => (int)r).ToList();
        var set2 = state.WaveCannonSet2.OrderBy(r => (int)r).ToList();

        // Window seats: the set-1 targets take the seats nearest their beam spot's exit,
        // set 2 fills in behind them.
        windowSpot[set1[0]] = Point(InsideRadius, EastWindow[0]);
        windowSpot[set1[1]] = Point(InsideRadius, EastWindow[2]);
        windowSpot[set1[2]] = Point(InsideRadius, WestWindow[2]);
        windowSpot[set2[0]] = Point(InsideRadius, EastWindow[1]);
        windowSpot[set2[1]] = Point(InsideRadius, WestWindow[0]);
        windowSpot[set2[2]] = Point(InsideRadius, WestWindow[1]);

        // Non-tanks inside the hitbox; tanks out to max range so the Diffuse snapshot at
        // 43.85 picks them and only them.
        foreach (var role in nonTanks)
            Go(38.5f, role, windowSpot[role], 0f, 41.5f);
        Go(41.5f, PartyRole.MainTank, Point(TankRadius, 315f), 0f, 43.7f);
        Go(41.5f, PartyRole.OffTank, Point(TankRadius, 45f), 0f, 43.7f);

        // Set 1 walks out, fires at ~44.95, walks back; set 2 repeats at ~53.98.
        Beam(set1[0], BeamEast, 43.0f, 45.3f);
        Beam(set1[1], BeamSouth, 43.0f, 45.3f);
        Beam(set1[2], BeamWest, 43.0f, 45.3f);
        Beam(set2[0], BeamEast, 52.4f, 54.3f);
        Beam(set2[1], BeamSouth, 52.4f, 54.3f);
        Beam(set2[2], BeamWest, 52.4f, 54.3f);

        // From here on nobody moves: the tanks eat the remaining volleys and everyone
        // holds through Atomic Ray.
    }

    private void Beam(PartyRole role, float beamBearing, float outAt, float backAt)
    {
        Go(outAt, role, Point(BeamRadius, beamBearing), 0f, outAt + 1.6f);
        Go(backAt, role, windowSpot[role], 0f, backAt + 1.6f);
    }

    private float BaseOf(PartyRole role) => inGroup1.TryGetValue(role, out var g1) && g1 ? Group1Base : Group2Base;

    private static int NextMoveIndex(float[] moveTimes, float time)
    {
        for (var i = 0; i < moveTimes.Length; i++)
            if (moveTimes[i] > time)
                return i + 1;
        return moveTimes.Length;
    }

    private static int LastMoveIndex(float[] moveTimes, float time)
    {
        var last = 0;
        for (var i = 0; i < moveTimes.Length; i++)
            if (moveTimes[i] <= time)
                last = i + 1;
        return last;
    }

    private static Vector2 Spot(float bearing, float radius) => TopCompass.Point(radius, bearing);
    private static Vector2 Point(float radius, float bearing) => TopCompass.Point(radius, bearing);

    private void Go(float time, PartyRole role, Vector2 destination, float jitter, float? arrival, [CallerLineNumber] int line = 0)
        => At(time, () =>
        {
            if (world.Party.Get(role) is not { } member || !member.IsAlive()) return;
            ai.Move(MovePrompt, () => AiMove.Single(role, destination), jitter: jitter, arrivalTime: arrival, at: time + MovePrompt, line: line);
        });

    private void At(float time, Action action) => world.Events.Add(time, action);
}