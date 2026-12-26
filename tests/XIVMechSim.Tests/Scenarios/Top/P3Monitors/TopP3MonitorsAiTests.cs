using System.Numerics;
using XIVMechSim.Core;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Core.SimObjects;
using XIVMechSim.Scenarios.Top.P3Monitors;
using static XIVMechSim.Core.Game.Party.PartyRole;

namespace XIVMechSim.Tests;

// LPDU: counted north to south along the conga line, monitor players take M1-M3 and the rest N1-N5.
// Spots are for Omega's monitor firing west and mirror east-west when it fires east.
public class TopP3MonitorsAiTests
{
    private const float JustBeforeTheMonitorsFire = 19.9f;

    private static readonly PartyRole[] Conga =
        [ShieldHealer, RegenHealer, MainTank, OffTank, MeleeDpsA, MeleeDpsB, PhysRangedDps, CasterDps];

    private static readonly Vector2[] MonitorSpots = [new(9.2f, -11.3f), new(-9.1f, -7.8f), new(-9.2f, 8.4f)];
    private static readonly Vector2[] OtherSpots = [new(1.8f, -15.4f), new(12.4f, -3.9f), new(12.5f, 4.5f), new(5.6f, 10.1f), new(2f, 17.4f)];

    private static readonly PartyRole[][] MonitorSets =
    [
        [ShieldHealer, RegenHealer, MainTank],
        [MeleeDpsB, PhysRangedDps, CasterDps],
        [ShieldHealer, OffTank, CasterDps],
        [MainTank, MeleeDpsA, PhysRangedDps],
    ];

    [Test]
    public void EveryoneStandsOnTheirLpduSpotAndEachMonitorHitsItsPair(
        [Values(0, 1)] int strat, [Values] MonitorCleave bossSide, [Values(0, 1, 2, 3)] int set, [Values(1, 2, 3)] int seed)
    {
        var chosen = MonitorSets[set];
        var checkedSpots = false;
        var run = ScenarioRun.Execute(typeof(TopP3MonitorsScenario), strat, seed, new ScenarioRunOptions
        {
            PlayerRole = chosen[0],
            Overrides = o =>
            {
                var overrides = (TopP3MonitorsStateOverrides)o;
                overrides.BossSide = bossSide;
                foreach (var role in Conga) overrides.Monitor[role] = chosen.Contains(role);
            },
            Probe = p =>
            {
                if (!p.Crossed(JustBeforeTheMonitorsFire)) return;
                checkedSpots = true;
                AssertLayout(p, ((TopP3MonitorsScenario)p.Game.ActiveScenario!).LastState!);
            },
        });
        Assert.That(run.Passed, run.ToString());
        Assert.That(checkedSpots);
    }

    private static void AssertLayout(ScenarioProbe p, TopP3MonitorsState state)
    {
        var monitors = Conga.Where(r => state.Monitors.Contains(r)).ToArray();
        var others = Conga.Except(monitors).ToArray();
        var mirror = state.BossSide == CleaveSide.Left ? 1f : -1f;
        Assert.Multiple(() =>
        {
            for (var i = 0; i < monitors.Length; i++) AssertAt(p, monitors[i], MonitorSpots[i], mirror, $"M{i + 1}");
            for (var i = 0; i < others.Length; i++) AssertAt(p, others[i], OtherSpots[i], mirror, $"N{i + 1}");
            Assert.That(CoveredBy(p, state, monitors[0]), Is.EquivalentTo(new[] { others[1], others[2] }), "M1 hits N2 N3");
            Assert.That(CoveredBy(p, state, monitors[1]), Is.EquivalentTo(new[] { monitors[0], others[0] }), "M2 hits M1 N1");
            Assert.That(CoveredBy(p, state, monitors[2]), Is.EquivalentTo(new[] { others[3], others[4] }), "M3 hits N4 N5");
        });
    }

    private static void AssertAt(ScenarioProbe p, PartyRole role, Vector2 spot, float mirror, string name)
        => Assert.That(Vector2.Distance(At(p, role), spot with { X = spot.X * mirror }), Is.LessThan(0.6f), $"{name} ({role}) stands at {At(p, role)}");

    private static PartyRole[] CoveredBy(ScenarioProbe p, TopP3MonitorsState state, PartyRole monitor)
    {
        var rotation = p.Member(monitor)!.Rotation;
        var right = new Vector2(-MathF.Cos(rotation), MathF.Sin(rotation));
        var side = state.MonitorSides[state.Monitors.ToList().IndexOf(monitor)] == CleaveSide.Right ? 1f : -1f;
        return Conga.Where(r => r != monitor && Vector2.Dot(At(p, r) - At(p, monitor), right) * side > 0f).ToArray();
    }

    private static Vector2 At(ScenarioProbe p, PartyRole role) => new(p.Member(role)!.Position.X, p.Member(role)!.Position.Z);
}
