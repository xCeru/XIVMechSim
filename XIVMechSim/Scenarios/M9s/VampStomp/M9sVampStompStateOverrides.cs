using XIVMechSim.Core.Game.Party;

namespace XIVMechSim.Scenarios.M9s.VampStomp;

// User-controlled overrides for M9sVampStompState. Spin pins all three bat rings to one direction
// (null keeps each ring's spin random); ring start angles are always randomized.
public sealed class M9sVampStompStateOverrides
{
    public BatSpin? Spin { get; set; }
    public PartyRole? BrutalRainTarget { get; set; }
}

