using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using XIVMechSim.Core.Game.Ai;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Core.SimObjects;
using XIVMechSim.Scenarios.Legacy;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

public sealed class TopP1PantokratorAi : IScenarioAi<TopP1PantokratorState>
{
    public string Name => "LPDU";
    public string Group => "LPDU";

    private const float StackRadius = 12f;
    private const float MissileRadius = 18.5f;
    private const float TankRadius = 13.5f;
    private const float WaveCannonRadius = 11.3f;
    private const float RotationStep = 30f;
    private const float BesideCone = 45f;
    private const float MissileLead = 30f;
    private const float QuarterTurn = 90f;
    private const float Sidestep = 30f;
    private const float LeaveBeforeMissile = 5.5f;
    private const float RejoinAfterMissile = 1.9f;
    private const float InvulnSeconds = 10f;

    private static readonly float[] RotateTimes =
    [
        10.76f, 12.78f, 14.79f, 16.80f, 18.77f, 20.79f, 22.80f,
        24.77f, 26.78f, 28.79f, 30.80f, 32.81f, 34.77f,
    ];

    private static readonly float[] MissileTimes = [17.09f, 23.08f, 29.07f, 35.10f];

    private static readonly Dictionary<PartyRole, Vector2> WaveCannonSpots = new()
    {
        [PartyRole.MainTank] = TopCompass.Point(TankRadius, 0f),
        [PartyRole.OffTank] = TopCompass.Point(TankRadius, 0f),
        [PartyRole.RegenHealer] = TopCompass.Point(WaveCannonRadius, 270f),
        [PartyRole.MeleeDpsA] = TopCompass.Point(WaveCannonRadius, 236f),
        [PartyRole.PhysRangedDps] = TopCompass.Point(WaveCannonRadius, 199f),
        [PartyRole.CasterDps] = TopCompass.Point(WaveCannonRadius, 161f),
        [PartyRole.MeleeDpsB] = TopCompass.Point(WaveCannonRadius, 124f),
        [PartyRole.ShieldHealer] = TopCompass.Point(WaveCannonRadius, 90f),
    };

    private TopP1PantokratorState state = null!;
    private SimWorld world = null!;
    private AiManager ai = null!;
    private Dictionary<PartyRole, bool> inGroup1 = null!;

    public void Run(TopP1PantokratorState s, SimWorld simWorld)
    {
        state = s;
        world = simWorld;
        ai = new AiManager(world);
        inGroup1 = TopLightParties.SplitByInLine(state.WithNumber, TopLightParties.LpduGroup1);

        ai.Move(1f, GroupsNorthAndSouth);
        ai.Move(7.4f, GroupsToFirstSafeSpot);
        RotateAheadOfTheCones();
        for (var number = 1; number <= MissileTimes.Length; number++)
            TakeMissileAheadOfTheGroup(number);

        ai.Move(37f, SpreadForWaveCannons);
        world.Events.Add(43.5f, InvulnBothTanks);
    }

    private IAiMove GroupsNorthAndSouth()
        => EveryoneAt(role => TopCompass.Point(StackRadius, HomeBearing(role)));

    private IAiMove GroupsToFirstSafeSpot()
        => EveryoneAt(role => TopCompass.Point(StackRadius, FirstSafeBearing(role)));

    private void RotateAheadOfTheCones()
    {
        for (var i = 0; i < RotateTimes.Length; i++)
        {
            var time = RotateTimes[i];
            var rotations = i + 1;
            ai.Move(time, () => EveryoneAt(role => IsOutWithMissile(role, time) ? MissileSpot(role, rotations) : StackSpot(role, rotations)));
        }
    }

    private void TakeMissileAheadOfTheGroup(int number)
    {
        var leave = MissileTimes[number - 1] - LeaveBeforeMissile;
        var rejoin = MissileTimes[number - 1] + RejoinAfterMissile;
        foreach (var role in state.WithNumber(number))
        {
            ai.Move(leave, () => AiMove.Single(role, MissileSpot(role, RotationsBy(leave))));
            if (rejoin < 37f)
                ai.Move(rejoin, () => AiMove.Single(role, StackSpot(role, RotationsBy(rejoin))));
        }
    }

    private static IAiMove SpreadForWaveCannons()
        => EveryoneAt(role => WaveCannonSpots[role]);

    private void InvulnBothTanks()
    {
        foreach (var role in new[] { PartyRole.MainTank, PartyRole.OffTank })
            if (world.Party.Get(role) is { } tank && tank.IsAlive() && world.Party.IsBotDriven(tank))
                DamageSolver.GiveBotInvuln(tank, InvulnSeconds);
    }

    private static IAiMove EveryoneAt(Func<PartyRole, Vector2> spot)
        => AiMove.Create(PerRole.All.Select(role => (Vector2?)spot(role)).ToArray()).NaturalOrder();

    private bool IsOutWithMissile(PartyRole role, float time)
        => Enumerable.Range(1, MissileTimes.Length).Any(number =>
            state.WithNumber(number).Contains(role)
            && time >= MissileTimes[number - 1] - LeaveBeforeMissile
            && time < MissileTimes[number - 1] + RejoinAfterMissile);

    private static int RotationsBy(float time) => RotateTimes.Count(rotate => rotate <= time);

    private float Forward => state.Clockwise ? 1f : -1f;

    private float HomeBearing(PartyRole role) => inGroup1[role] ? 0f : 180f;

    private float FirstSafeBearing(PartyRole role) => HomeBearing(role) + state.FirstCones switch
    {
        0 => QuarterTurn,
        30 => -Sidestep,
        150 => Sidestep,
        _ => 0f,
    };

    private float GroupBearing(PartyRole role, int rotations)
    {
        var aheadOfCone = state.FirstCones + Forward * (BesideCone + RotationStep);
        var ownSide = MathF.Abs(TopCompass.Turn(FirstSafeBearing(role), aheadOfCone)) < 90f ? aheadOfCone : aheadOfCone + 180f;
        return ownSide + Forward * RotationStep * (rotations - 1);
    }

    private Vector2 StackSpot(PartyRole role, int rotations) => TopCompass.Point(StackRadius, GroupBearing(role, rotations));

    private Vector2 MissileSpot(PartyRole role, int rotations) => TopCompass.Point(MissileRadius, GroupBearing(role, rotations) + Forward * MissileLead);
}
