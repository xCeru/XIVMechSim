using XIVMechSim.Scenarios;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

// User-forced rolls for TopP1PantokratorState; null leaves a field randomized.
public sealed class TopP1PantokratorStateOverrides
{
    // Bearing of the first pair of cones, one of TopP1PantokratorState.ConeBearings.
    public int? FirstCones { get; set; }

    public bool? Clockwise { get; set; }

    // In Line assignment: 1-4, two players each
    public PerRoleSetting<int> InLine { get; set; } = new();

    public SettingsConflicts Validate()
    {
        return new SettingsConflicts();
    }
}