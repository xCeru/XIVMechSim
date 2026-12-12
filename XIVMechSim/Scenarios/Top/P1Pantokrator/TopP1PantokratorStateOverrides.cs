using XIVMechSim.Core.Game.Party;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

// User-forced rolls for TopP1PantokratorState; null leaves a field randomized.
public sealed class TopP1PantokratorStateOverrides
{
    // TODO: Add overrideable settings here

    public SettingsConflicts Validate()
    {
        return new SettingsConflicts();
    }
}