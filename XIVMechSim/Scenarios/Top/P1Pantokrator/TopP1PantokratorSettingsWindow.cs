using XIVMechSim.Core.Game.Party;
using Dalamud.Bindings.ImGui;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

public sealed class TopP1PantokratorSettingsWindow
{
    public TopP1PantokratorStateOverrides Overrides { get; } = new();

    private PartyRole editingSeat = PartyRole.MainTank;

    public void Draw()
    {
        if (PerRole.SeatsActive) return;
        if (SettingsGrid.Begin("##p1pantokrator"))
        {
            DrawPlayerRows();
            SettingsGrid.End();
        }
    }

    public void DrawPerPlayer()
    {
        if (SettingsGrid.Begin("##p1pantokratorplayers"))
        {
            editingSeat = SettingsGrid.SeatRow("##plseat", editingSeat);
            DrawPlayerRows();
            SettingsGrid.End();
        }
    }

    private void DrawPlayerRows()
    {
        var whose = PerRole.SeatsActive ? "" : "Your ";
        SettingsGrid.Row($"{whose}Pantokrator Settings (placeholder):");
        SettingsGrid.ItemWidth(140);
        ImGui.Text("No settings implemented yet");
    }
}