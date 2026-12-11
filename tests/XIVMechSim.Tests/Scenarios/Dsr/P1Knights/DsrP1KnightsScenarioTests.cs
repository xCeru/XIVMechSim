using XIVMechSim.Core.UserActions;
using XIVMechSim.Scenarios.Dsr.P1Knights;
using static XIVMechSim.Core.Game.Party.PartyRole;

namespace XIVMechSim.Tests;

public class DsrP1KnightsScenarioTests
{
    // The second Faith Unmoving, which no bot resists by itself.
    private const float FaithUnmoving = 81.98f;

    [Test]
    public void FaithUnmovingSparesWhoeverCarriesKnockbackImmunity()
    {
        var moves = new ForcedMoves();
        (XIVMechSim.Core.Game.Party.PartyRole Role, ushort Status)[] immune =
            [(MainTank, KnockbackImmunity.ArmsLength), (RegenHealer, KnockbackImmunity.Surecast), (OffTank, KnockbackImmunity.InnerStrength)];
        var run = ScenarioRun.Execute(typeof(DsrP1KnightsScenario), 0, 1, new ScenarioRunOptions
        {
            PlayerRole = MainTank,
            StopAt = FaithUnmoving + 1f,
            Probe = p =>
            {
                if (!p.Crossed(FaithUnmoving - 2f)) return;
                moves.Watch(p);
                foreach (var (role, status) in immune) p.Member(role)!.AddStatus(status, 6f);
            },
        });
        Assert.That(run.Failure, Is.Null, run.ToString);
        Assert.Multiple(() =>
        {
            foreach (var (role, _) in immune)
                Assert.That(moves.Moved(role, FaithUnmoving - 0.1f, FaithUnmoving + 0.5f), Is.False, $"{role} is immune");
            Assert.That(moves.Moved(MeleeDpsA, FaithUnmoving - 0.1f, FaithUnmoving + 0.5f), Is.True, "MeleeDpsA has no immunity");
        });
    }
}

