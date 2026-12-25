using System.Linq;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Scenarios;
using Dalamud.Bindings.ImGui;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

public sealed class TopP1PantokratorSettingsWindow
{
    public TopP1PantokratorStateOverrides Overrides { get; } = new();

    private PartyRole editingSeat = PartyRole.MainTank;

    private static readonly string[] InLineLabels = ["Random", "1", "2", "3", "4"];
    private static readonly string[] ConeLabels = ["Random", "N / S", "NNE / SSW", "ENE / WSW", "E / W", "ESE / WNW", "SSE / NNW"];

    public void Draw()
    {
        var solo = !PerRole.SeatsActive;
        if (ImGui.Button("Auto"))
        {
            Overrides.FirstCones = null;
            Overrides.Clockwise = null;
            if (solo) Overrides.InLine.Mine = null;
        }
        if (SettingsGrid.Begin("##p1pantokrator"))
        {
            DrawConeRows();
            if (solo) DrawPlayerRows();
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

    private void DrawConeRows()
    {
        SettingsGrid.Row("First cones:");
        var bearings = TopP1PantokratorState.ConeBearings.ToList();
        var cones = Overrides.FirstCones is { } bearing ? bearings.IndexOf(bearing) + 1 : 0;
        SettingsGrid.ItemWidth(140);
        if (ImGui.Combo("##plcones", ref cones, ConeLabels, ConeLabels.Length))
            Overrides.FirstCones = cones == 0 ? null : bearings[cones - 1];

        SettingsGrid.Row("Rotation:");
        if (ImGui.RadioButton("Random##plrotation", Overrides.Clockwise == null)) Overrides.Clockwise = null;
        ImGui.SameLine();
        if (ImGui.RadioButton("CW##plrotation", Overrides.Clockwise == true)) Overrides.Clockwise = true;
        ImGui.SameLine();
        if (ImGui.RadioButton("CCW##plrotation", Overrides.Clockwise == false)) Overrides.Clockwise = false;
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