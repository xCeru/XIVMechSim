using XIVMechSim.Core.Game.Party;
using XIVMechSim.Scenarios;

namespace XIVMechSim;

// What the main window has set up for the next Start. Strat is null when the selected region has
// no strat to run.
public sealed record ScenarioSelection(IScenario Scenario, int? Strat, int Waymark, int? Seed, PartyRole? RoleOverride);

