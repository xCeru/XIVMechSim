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
    public float BgmSecondsAtStart => 63.74f;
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
    private SimEnemy? omega;
    private readonly SimEnemy?[] helpers = new SimEnemy?[4];

    public void Run(SimWorld worldParam, int? selectedAi)
    {
        world = worldParam;
        state = new TopP1PantokratorState(world.Rng, settingsWindow.Overrides);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<TopP1PantokratorState>)AiStrats[idx]).Run(state, world);

        // TODO: Implement Pantokrator P1 mechanic
        // This is a placeholder - constants need to be added to TopConstants
        
        // Pantokrator Timeline (from implementation notes):
        // 63.74s - Pantokrator cast
        // 68.71s - Apply debuffs based on In Line
        // 28s - Spawn helpers
        // 70.85f - FlameThrower (helper1, helper2)
        // 72.87f - FlameThrowerRot (helper3, helper4)
        // 82.06f - BallisticImpact (helper1) at (-4.07, 0, 11.50)
        // 86.38f - BallisticImpact at (7.96, 0, 8.42)
        // 96.38f - BallisticImpact at (-3.70, 0, -11.97)
        // 107.59f - DiffuseWaveCannonKyrios (repeated)
        
        // TODO: Add constants to TopConstants:
        // - ActionId.Pantokrator
        // - ActionId.FlameThrower
        // - ActionId.FlameThrowerRot
        // - ActionId.BallisticImpact
        // - ActionId.DiffuseWaveCannonKyrios
        // - BNpcBaseId.OmegaP1Pantokrator
        // - BNpcBaseId.Helper
        // - StatusId.PantokratorInLine1-4
        // - LayoutId.OmegaP1Pantokrator
        
        // Placeholder: just spawn a beetle at center (like Program Loop)
        world.Events.Add(0.1f, () => {
            omega = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.OmegaBeetle,
                NameId: BNpcNameId.OmegaBeetle,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(Vector3.Zero, 0f)
            ));
        });
    }

    public MpMessage? BuildReplayStateMessage()
        => null;

    public object? StartReplay(MpMessage message, int aiIndex, PartyRole myRole, SimWorld replayWorld)
        => null;
}