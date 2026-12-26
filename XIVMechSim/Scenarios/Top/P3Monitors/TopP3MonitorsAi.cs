using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using XIVMechSim.Core;
using XIVMechSim.Core.Game.Ai;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Core.SimObjects;
using XIVMechSim.Core.Native.Interfaces;

namespace XIVMechSim.Scenarios.Top.P3Monitors;

public sealed class TopP3MonitorsAi(bool automarkers) : IScenarioAi<TopP3MonitorsState>
{
    public string Name => automarkers ? "LPDU (automarkers)" : "LPDU";

    private const float MovePrompt = 0.3f;

    // Conga line north to south: H1 > H2 > T1 > T2 > M1 > M2 > R1 > R2 (LPDU).
    private static readonly PartyRole[] Conga =
    [
        PartyRole.ShieldHealer, PartyRole.RegenHealer, PartyRole.MainTank, PartyRole.OffTank,
        PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps,
    ];

    private static readonly Vector2[] MonitorSpotsForWestCleave = [new(9.2f, -11.3f), new(-9.1f, -7.8f), new(-9.2f, 8.4f)];
    private static readonly Vector2[] OtherSpotsForWestCleave = [new(1.8f, -15.4f), new(12.4f, -3.9f), new(12.5f, 4.5f), new(5.6f, 10.1f), new(2f, 17.4f)];
    private static readonly Vector2 MainTankBesideOmega = new(-1.5f, -11f);
    private static readonly Vector2 MainTankNorth = new(0f, -15.5f);

    private const float SettleDistance = 2.5f;
    private const float DepartureSpread = 0.6f;
    private const float SettleSpread = 0.4f;

    private TopP3MonitorsState state = null!;
    private Rng noise = null!;
    private AiManager ai = null!;

    public void Run(TopP3MonitorsState s, SimWorld world)
    {
        state = s;
        noise = world.Stream("top-p3-monitors-ai");
        ai = new AiManager(world);
        ai.Move(1f + MovePrompt, CongaWestOfOmega, jitter: 0.2f);
        foreach (var role in MonitorsNorthToSouth())
            HeadForTheLayout(role, 11.7f, 15.5f);
        foreach (var role in OthersNorthToSouth())
            HeadForTheLayout(role, 12.1f, 16f);
        var monitors = MonitorsNorthToSouth();
        for (var i = 0; i < monitors.Count; i++)
            TurnInPlace(world, 17f, monitors[i], FacingToCleave(i));
        ai.Move(20.8f + MovePrompt, MainTankReturnsToOmega);
        ai.Move(23.9f + MovePrompt, MainTankPullsOmegaNorth);

        if (!automarkers) return;
        ai.Automarker(10.8f, MonitorMarkers);
        ai.Automarker(20.4f, () => new Dictionary<PartyRole, Sign>());
    }

    private static IAiMove CongaWestOfOmega()
        => AiMove.Create(Enumerable.Range(0, 8).Select(i => (Vector2?)new Vector2(-12.8f, -9.8f + 2.8f * i)).ToArray())
                 .Assignments(Conga);

    private void HeadForTheLayout(PartyRole role, float leave, float settle)
    {
        var spot = LayoutSpot(role);
        var shortOfTheSpot = spot + Vector2.Normalize(CongaSpot(role) - spot) * SettleDistance;
        ai.Move(leave + MovePrompt + noise.NextFloat(0f, DepartureSpread), () => AiMove.Single(role, shortOfTheSpot));
        ai.Move(settle + MovePrompt + noise.NextFloat(0f, SettleSpread), () => AiMove.Single(role, spot));
    }

    private static Vector2 CongaSpot(PartyRole role) => new(-12.8f, -9.8f + 2.8f * Array.IndexOf(Conga, role));

    private Vector2 LayoutSpot(PartyRole role)
    {
        var monitors = MonitorsNorthToSouth();
        var spot = monitors.Contains(role) ? MonitorSpotsForWestCleave[monitors.IndexOf(role)] : OtherSpotsForWestCleave[OthersNorthToSouth().IndexOf(role)];
        return state.BossSide == CleaveSide.Right ? spot with { X = -spot.X } : spot;
    }

    private static IAiMove MainTankReturnsToOmega() => AiMove.Single(PartyRole.MainTank, MainTankBesideOmega);

    private static IAiMove MainTankPullsOmegaNorth() => AiMove.Single(PartyRole.MainTank, MainTankNorth);

    private List<PartyRole> MonitorsNorthToSouth() => Conga.Where(role => state.Monitors.Contains(role)).ToList();

    private List<PartyRole> OthersNorthToSouth() => Conga.Where(role => !state.Monitors.Contains(role)).ToList();

    private static void TurnInPlace(SimWorld world, float time, PartyRole role, float rotation)
        => world.Events.Add(time, () =>
        {
            if (world.Party.Get(role) is { } member && member.IsAlive())
                member.MoveTo(member.Position, AiManager.RunSpeed, rotation);
        });

    private float FacingToCleave(int monitor)
    {
        var cleave = monitor switch
        {
            0 => state.BossSide == CleaveSide.Left ? 90f : 270f,
            1 => 0f,
            _ => 180f,
        };
        var side = state.MonitorSides[state.Monitors.ToList().IndexOf(MonitorsNorthToSouth()[monitor])];
        var facing = side == CleaveSide.Right ? cleave - 90f : cleave + 90f;
        return MathF.PI - facing * MathF.PI / 180f;
    }

    private Dictionary<PartyRole, Sign> MonitorMarkers()
    {
        var marks = new Dictionary<PartyRole, Sign>();
        Sign[] binds = [Sign.Bind1, Sign.Bind2, Sign.Bind3];
        Sign[] attacks = [Sign.Attack1, Sign.Attack2, Sign.Attack3, Sign.Attack4, Sign.Attack5];
        var monitors = MonitorsNorthToSouth();
        var others = OthersNorthToSouth();
        for (var i = 0; i < monitors.Count; i++) marks[monitors[i]] = binds[i];
        for (var i = 0; i < others.Count; i++) marks[others[i]] = attacks[i];
        return marks;
    }
}

