using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using XIVMechSim.Core;
using XIVMechSim.Core.EnemyActions;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.Game.Ai;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Core.Native;
using XIVMechSim.Core.SimObjects;
using XIVMechSim.Multiplayer;
using FFXIVClientStructs.FFXIV.Client.Game;
using static XIVMechSim.Scenarios.Top.TopConstants;
using XIVMechSim.Core.Native.Interfaces;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

public sealed class TopP1PantokratorScenario : IMultiplayerReplayable
{
    public string Name => "Pantokrator";
    public IPhase Phase => TopZone.P1;
    public float BgmSecondsAtStart => 0f;
    public bool SupportsMultiplayer => true;

    public IReadOnlyList<IScenarioAi> AiStrats => [new TopP1PantokratorAi()];

    public void DrawSettings() => settingsWindow.Draw();
    public bool HasPerPlayerSettings => true;
    public void DrawPerPlayerSettings() => settingsWindow.DrawPerPlayer();
    public bool HasLocalSettings => true;
    public object SettingsOverrides => settingsWindow.Overrides;
    public IReadOnlyList<string> SettingsConflicts => settingsWindow.Overrides.Validate().Problems;

    private readonly TopP1PantokratorSettingsWindow settingsWindow = new();

    private SimWorld world = null!;
    private TopP1PantokratorState state = null!;

    public void Run(SimWorld worldParam, int? selectedAi)
    {
        world = worldParam;
        state = new TopP1PantokratorState(world.Rng, settingsWindow.Overrides);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<TopP1PantokratorState>)AiStrats[idx]).Run(state, world);

        // TODO: Implement Pantokrator P1 mechanic
        // Spawn boss, setup arena, etc.
    }

    public MpMessage? BuildReplayStateMessage()
        => null;

    public object? StartReplay(MpMessage message, int aiIndex, PartyRole myRole, SimWorld replayWorld)
        => null;
}