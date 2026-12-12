using XIVMechSim.Core.Game.Party;
using XIVMechSim.Scenarios;
using Dalamud.Bindings.ImGui;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

public sealed class TopP1PantokratorSettingsWindow
{
    public TopP1PantokratorStateOverrides Overrides { get; } = new();

    private PartyRole editingSeat = PartyRole.MainTank;

    private static readonly string[] InLineLabels = ["Random", "1", "2", "3", "4"];

    public void Draw()
    {
        if (PerRole.SeatsActive) return;
        if (ImGui.Button("Auto")) Overrides.InLine.Mine = null;
        if (SettingsGrid.Begin("##p1pantokrator"))
        {
            DrawPlayerRows();
            SettingsGrid.End();
        }
    }

    public void DrawPerPlayer()
    {
        if (ImGui.Button("Auto")) Overrides.InLine.Clear();
        if (SettingsGrid.Begin("##p1pantokratorplayers"))
        {
            editingSeat = SettingsGrid.SeatRow("##plseat", editingSeat);
            DrawPlayerRows();
            SettingsGrid.ForcedRecapRow("In Line set:", Overrides.InLine);
            SettingsGrid.End();
        }
    }

    private void DrawPlayerRows()
    {
        var whose = PerRole.SeatsActive ? "" : "Your ";
        SettingsGrid.Row($"{whose}In Line:");
        var number = Overrides.InLine.Effective(editingSeat) ?? 0;
        SettingsGrid.ItemWidth(140);
        if (ImGui.Combo("##plnumber", ref number, InLineLabels, InLineLabels.Length))
            Overrides.InLine.Set(editingSeat, number == 0 ? null : number);
    }
}