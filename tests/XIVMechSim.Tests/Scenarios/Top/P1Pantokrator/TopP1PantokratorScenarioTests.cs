using System.Numerics;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Core.SimObjects;
using XIVMechSim.Scenarios.Top;
using XIVMechSim.Scenarios.Top.P1Pantokrator;
using static XIVMechSim.Core.Game.Party.PartyRole;
using static XIVMechSim.Scenarios.Top.TopConstants;

namespace XIVMechSim.Tests;

public class TopP1PantokratorScenarioTests
{
    private const float GroupsInPlace = 6.5f;
    private const float DebuffsAreOut = 6f;
    private const float SecondConesShow = 11.2f;
    private const float TanksInPlace = 43f;

    private static readonly PartyRole[] Group1 = [MainTank, MeleeDpsA, PhysRangedDps, RegenHealer];

    private sealed record Hit(uint Action, PartyRole[] Roles, float At, float Bearing);

    private static IEnumerable<int> Seeds() => Enumerable.Range(0, 40);

    // Flame Thrower and Ballistic Impact only leave Damage Down, so a run without deaths can still be a sloppy one.
    [TestCaseSource(nameof(Seeds))]
    public void TheStratTakesOnlyTheHitsItIsMeantTo(int seed) => TakesOnlyTheHitsItIsMeantTo(seed, null);

    private static IEnumerable<TestCaseData> Patterns() =>
        from cones in TopP1PantokratorState.ConeBearings
        from clockwise in new[] { true, false }
        from seed in Enumerable.Range(0, 10)
        select new TestCaseData(cones, clockwise, seed);

    [TestCaseSource(nameof(Patterns))]
    public void TheStratClearsEveryConePattern(int cones, bool clockwise, int seed)
        => TakesOnlyTheHitsItIsMeantTo(seed, o => (o.FirstCones, o.Clockwise) = (cones, clockwise));

    private static void TakesOnlyTheHitsItIsMeantTo(int seed, Action<TopP1PantokratorStateOverrides>? overrides)
    {
        var (run, hits) = Play(seed, overrides);
        Assert.That(run.Passed, run.ToString());

        Assert.Multiple(() =>
        {
            Assert.That(Of(hits, ActionId.FlameThrower, ActionId.FlameThrower_7B0D).Where(h => h.Roles.Length > 0).Select(Describe), Is.Empty, "Flame Thrower");
            Assert.That(Of(hits, ActionId.BallisticImpact).Where(h => h.Roles.Length > 0).Select(Describe), Is.Empty, "Ballistic Impact");
            Assert.That(Of(hits, ActionId.GuidedMissileKyrios).Select(h => h.Roles.Length), Is.EqualTo(Enumerable.Repeat(1, 8)), "Guided Missile targets");
            Assert.That(Of(hits, ActionId.CondensedWaveCannonKyrios).Select(h => h.Roles.Length), Is.EqualTo(Enumerable.Repeat(3, 8)), "Condensed Wave Cannon soakers");
            Assert.That(Of(hits, ActionId.WaveCannonKyrios).Select(h => h.Roles.Length), Is.EqualTo(Enumerable.Repeat(1, 6)), "Wave Cannon targets");
            Assert.That(Of(hits, ActionId.DiffuseWaveCannonKyrios).Select(h => h.Roles.Order()), Is.EqualTo(Enumerable.Repeat(new[] { MainTank, OffTank }, 10)), "Diffuse Wave Cannon targets");
        });
    }

    [TestCase(0, true)]
    [TestCase(30, false)]
    [TestCase(150, true)]
    public void TheConesStartAndTurnAsRolled(int cones, bool clockwise)
    {
        var (_, hits) = Play(1, o => (o.FirstCones, o.Clockwise) = (cones, clockwise));
        var axes = Of(hits, ActionId.FlameThrower_7B0D, ActionId.FlameThrower).Where((_, i) => i % 2 == 0).Select(h => h.Bearing).ToList();
        Assert.That(axes, Has.Count.EqualTo(14));
        for (var step = 0; step < axes.Count; step++)
            Assert.That(MathF.Sin((axes[step] - cones - (clockwise ? 30 : -30) * step) * MathF.PI / 180f), Is.EqualTo(0f).Within(0.04f), $"step {step}");
    }

    // Casts overlap two at a time, but a pair's telegraph only shows once the pair before it has gone.
    [Test]
    public void OnlyOnePairOfConesShowsAtATime()
    {
        var shown = 0;
        var overlapping = new List<float>();
        var run = ScenarioRun.Execute(typeof(TopP1PantokratorScenario), 0, 1, new ScenarioRunOptions
        {
            Probe = p =>
            {
                var telegraphs = p.World.Children.OfType<SimEnemy>().Count(e =>
                    e.IsCasting && e.CastActionId is ActionId.FlameThrower or ActionId.FlameThrower_7B0D
                    && e.Casting.Progress * e.Casting.Total >= e.Casting.OmenDelay);
                shown = Math.Max(shown, telegraphs);
                if (telegraphs > 2) overlapping.Add(p.Time);
            },
        });
        Assert.That(run.Passed, run.ToString());
        Assert.That(shown, Is.GreaterThanOrEqualTo(2));
        Assert.That(overlapping, Is.Empty);
    }

    [TestCase(0, 90f)]
    [TestCase(30, -30f)]
    [TestCase(60, 0f)]
    [TestCase(90, 0f)]
    [TestCase(120, 0f)]
    [TestCase(150, 30f)]
    public void TheFirstSafeSpotFollowsTheMarkersAndNotTheDirection(int cones, float groupOne)
    {
        foreach (var clockwise in new[] { true, false })
            AtTime(SecondConesShow, [MainTank, OffTank, RegenHealer, ShieldHealer, MeleeDpsA, MeleeDpsB, PhysRangedDps, CasterDps], p =>
            {
                foreach (var role in Enum.GetValues<PartyRole>())
                {
                    var at = p.Member(role)!.Position;
                    var expected = Group1.Contains(role) ? groupOne : groupOne + 180f;
                    Assert.That(TopCompass.Turn(expected, TopCompass.Bearing(new Vector2(at.X, at.Z))), Is.EqualTo(0f).Within(3f), $"{role}, clockwise {clockwise}");
                }
            }, o => (o.FirstCones, o.Clockwise) = (cones, clockwise));
    }

    [Test]
    public void PuddlesDropOnEveryoneTenTimes()
    {
        var (_, hits) = Play(1);
        Assert.That(Of(hits, ActionId.BallisticImpact).Count(), Is.EqualTo(80));
    }

    [Test]
    public void ForcedNumbersDecideTheDebuffs()
    {
        PartyRole[] order = [CasterDps, RegenHealer, MeleeDpsB, MainTank, ShieldHealer, PhysRangedDps, OffTank, MeleeDpsA];
        (ushort Line, ushort Missile, ushort Cannon)[] debuffs =
        [
            (StatusId.FirstInLine, StatusId.GuidedMissileKyrios12s, StatusId.CondensedWaveCannonKyrios24s),
            (StatusId.SecondInLine, StatusId.GuidedMissileKyrios18s, StatusId.CondensedWaveCannonKyrios30s),
            (StatusId.ThirdInLine, StatusId.GuidedMissileKyrios24s, StatusId.CondensedWaveCannonKyrios12s),
            (StatusId.FourthInLine, StatusId.GuidedMissileKyrios30s, StatusId.CondensedWaveCannonKyrios18s),
        ];
        AtTime(DebuffsAreOut, order, p => Assert.Multiple(() =>
        {
            for (var i = 0; i < order.Length; i++)
            {
                var (line, missile, cannon) = debuffs[i / 2];
                var member = p.Member(order[i])!;
                Assert.That(new[] { line, missile, cannon }.All(member.HasStatus), Is.True, $"{order[i]} should be number {i / 2 + 1}");
            }
        }));
    }

    [Test]
    public void GroupOneTakesNorthWhenNobodyHasToFlex()
        => AtTime(GroupsInPlace, [MainTank, OffTank, RegenHealer, ShieldHealer, MeleeDpsA, MeleeDpsB, PhysRangedDps, CasterDps],
            p => Assert.That(North(p), Is.EquivalentTo(Group1)));

    [Test]
    public void SharedNumbersFlexTankThenMeleeThenRanged()
        => AtTime(GroupsInPlace, [MainTank, MeleeDpsA, PhysRangedDps, RegenHealer, OffTank, ShieldHealer, MeleeDpsB, CasterDps],
            p => Assert.That(North(p), Is.EquivalentTo(new[] { MeleeDpsA, RegenHealer, OffTank, MeleeDpsB })));

    [Test]
    public void ATankSharingDiffuseWithoutAnInvulnDies()
    {
        var run = ScenarioRun.Execute(typeof(TopP1PantokratorScenario), 0, 1, new ScenarioRunOptions
        {
            PlayerRole = MainTank,
            UserActionsEnabled = true,
            WriteArtifactsOnFailure = false,
            Takeovers = [new Takeover(TanksInPlace, null)],
        });
        Assert.That(run.Deaths.Select(d => (d.Role, d.ActionId)), Is.EqualTo(new[] { (MainTank, (uint?)ActionId.DiffuseWaveCannonKyrios) }), run.ToString());
    }

    private static (ScenarioRun Run, List<Hit> Hits) Play(int seed, Action<TopP1PantokratorStateOverrides>? overrides = null)
    {
        var hits = new List<Hit>();
        var listening = false;
        var run = ScenarioRun.Execute(typeof(TopP1PantokratorScenario), 0, seed, new ScenarioRunOptions
        {
            Overrides = o => overrides?.Invoke((TopP1PantokratorStateOverrides)o),
            Probe = p =>
            {
                if (listening) return;
                listening = true;
                p.World.ActionResolved += r => hits.Add(new Hit(r.Action.ActionId, r.Hits.OfType<ISimPartyMember>().Select(m => m.Role).ToArray(), p.Time, 180f - r.Origin.Rotation * 180f / MathF.PI));
            },
        });
        return (run, hits);
    }

    private static void AtTime(float time, PartyRole[] inLineOrder, Action<ScenarioProbe> check, Action<TopP1PantokratorStateOverrides>? overrides = null)
    {
        var reached = false;
        var run = ScenarioRun.Execute(typeof(TopP1PantokratorScenario), 0, 1, new ScenarioRunOptions
        {
            StopAt = time + 0.5f,
            Overrides = o =>
            {
                overrides?.Invoke((TopP1PantokratorStateOverrides)o);
                for (var i = 0; i < inLineOrder.Length; i++)
                    ((TopP1PantokratorStateOverrides)o).InLine[inLineOrder[i]] = i / 2 + 1;
            },
            Probe = p =>
            {
                if (!p.Crossed(time)) return;
                reached = true;
                check(p);
            },
        });
        Assert.That(run.Failure, Is.Null);
        Assert.That(reached, Is.True);
    }

    private static IEnumerable<PartyRole> North(ScenarioProbe p) => Enum.GetValues<PartyRole>().Where(r => p.Member(r)!.Position.Z < 0f);

    private static IEnumerable<Hit> Of(IEnumerable<Hit> hits, params uint[] actions) => hits.Where(h => actions.Contains(h.Action));

    private static string Describe(Hit hit) => $"{string.Join(" ", hit.Roles)} at {hit.At:F2}";
}
