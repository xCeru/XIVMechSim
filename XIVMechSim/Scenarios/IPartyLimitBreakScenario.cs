using XIVMechSim.Core.Game;
using XIVMechSim.Core.Game.Party;

namespace XIVMechSim.Scenarios;

// A scenario that keeps the party's one limit break gauge, as the real fight does: the host's
// gauge is every peer's, and each human's limit break reaches the host as it lands.
public interface IPartyLimitBreakScenario
{
    void OnPartyLimitBreak(PartyRole role, uint actionId, LimitBreakAim aim);
}

