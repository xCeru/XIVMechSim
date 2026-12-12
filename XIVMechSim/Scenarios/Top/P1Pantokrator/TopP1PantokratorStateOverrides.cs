using XIVMechSim.Scenarios;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

// User-forced rolls for TopP1PantokratorState; null leaves a field randomized.
public sealed class TopP1PantokratorStateOverrides
{
    // In Line assignment: 1-4, two players each
    public PerRoleSetting<int> InLine { get; set; } = new();

    public SettingsConflicts Validate()
    {
        return new SettingsConflicts();
    }
}