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
    private SimEnemy? omega;
    private readonly SimEnemy?[] helpers = new SimEnemy[6]; // 6 helpers total
    private readonly List<SimEventObject?> towers = [];

    public void Run(SimWorld worldParam, int? selectedAi)
    {
        world = worldParam;
        state = new TopP1PantokratorState(world.Rng, settingsWindow.Overrides);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<TopP1PantokratorState>)AiStrats[idx]).Run(state, world);

        // ============================================================
        // Pantokrator P1 Timeline - REBASED FOR PRACTICE MODE
        // All times relative to Pantokrator cast start at t=2.0s
        // Original ACT times: Pantokrator cast at 63.74s
        // Offsets = original_time - 63.74 + 2.0
        // ============================================================
        
        const float CastStart = 2.0f;           // Pantokrator cast begins
        const float CastEnd = CastStart + 4.7f; // 6.7s - cast ends, debuffs applied
        const float FormChange = 8.0f;          // 68.88 - 63.74 + 2.0 = 7.14 → ~8.0s
        
        // Flame Thrower sequence (offsets from cast start: 7.11, 9.13, 11.15)
        const float Flame1 = CastStart + 7.11f;  // 9.11s
        const float Flame2 = CastStart + 9.13f;  // 11.13s
        const float Flame3 = CastStart + 11.15f; // 13.15s
        
        // Ballistic Impact (offsets: 18.32, 22.64, 32.64)
        const float Ballistic1 = CastStart + 18.32f; // 20.32s
        const float Ballistic2 = CastStart + 22.64f; // 24.64s
        const float Ballistic3 = CastStart + 32.64f; // 34.64s
        
        // Flame Thrower Rot #3 (offset: 27.15)
        const float FlameRot3 = CastStart + 27.15f;  // 29.15s
        
        // Diffuse Wave Cannon (offset: 43.85)
        const float Diffuse1 = CastStart + 43.85f;   // 45.85s
        const float Diffuse2 = Diffuse1 + 4.0f;      // 49.85s
        const float Diffuse3 = Diffuse2 + 4.0f;      // 53.85s
        const float Diffuse4 = Diffuse3 + 4.0f;      // 57.85s
        
        // Enrage (offset: 58.69)
        const float Enrage = CastStart + 58.69f;     // 60.69s

        // Spawn Pantokrator Omega + helpers immediately
        world.Events.Add(0.1f, () => {
            // Spawn boss
            omega = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.OmegaBeetle,
                NameId: BNpcNameId.OmegaBeetle,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(Vector3.Zero, 0f)
            ));
            // Set to Pantokrator form immediately
            if (omega != null) omega.SetModelState(4);

            // Spawn 6 helper NPCs
            var spawnPos = new Vector3(0f, 0f, 0f); // Arena center
            for (int i = 0; i < 6; i++)
            {
                helpers[i] = world.SpawnEnemy(new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.Helper,
                    Level: 1,
                    EnemyList: EnemyListMode.Never,
                    Visibility: SpawnVisibility.InvisibleHelper,
                    Placement: new Placement(spawnPos, GetHelperHeading(i))
                ));
            }
        });

        // Pantokrator main cast - 4.7s cast
        world.Events.Add(CastStart, () => omega?.Cast(ActionId.Pantokrator, animationLock: 4.7f));

        // Pantokrator resolves - apply all debuffs based on In Line assignment
        world.Events.Add(CastEnd, ApplyPantokratorDebuffs);

        // Weapon form change visual (already in Pantokrator form, but keep for effect timing)
        world.Events.Add(FormChange, () => {
            if (omega != null) omega.SetModelState(4);
        });

        // Flame Thrower sequence - first pair (7B0D)
        world.Events.Add(Flame1, () => {
            helpers[0]?.Cast(ActionId.FlameThrower, animationLock: 3.7f); // Helper 1 - South
            helpers[1]?.Cast(ActionId.FlameThrower, animationLock: 3.7f); // Helper 2 - South
        });

        // Flame Thrower rotating sequence - second pair (7E70)
        world.Events.Add(Flame2, () => {
            helpers[2]?.Cast(ActionId.FlameThrowerRot, animationLock: 3.7f); // Helper 3 - NE (28.3°)
            helpers[3]?.Cast(ActionId.FlameThrowerRot, animationLock: 3.7f); // Helper 4 - NW (-151.7°)
        });

        // Flame Thrower rotating - third pair
        world.Events.Add(Flame3, () => {
            helpers[4]?.Cast(ActionId.FlameThrowerRot, animationLock: 3.7f); // Helper 5 - E (58.3°)
            helpers[5]?.Cast(ActionId.FlameThrowerRot, animationLock: 3.7f); // Helper 6 - W (-121.7°)
        });

        // Ballistic Impact sequence from helper 1 (index 0)
        world.Events.Add(Ballistic1, () => helpers[0]?.CastFromHelper(ActionId.BallisticImpact, at: new Placement(new Vector3(-4.07f, 0, 11.50f), 0f))); // NE
        world.Events.Add(Ballistic2, () => helpers[0]?.CastFromHelper(ActionId.BallisticImpact, at: new Placement(new Vector3(7.96f, 0, 8.42f), 0f)));   // SE
        world.Events.Add(Ballistic3, () => helpers[0]?.CastFromHelper(ActionId.BallisticImpact, at: new Placement(new Vector3(-3.70f, 0, -11.97f), 0f))); // South

        // Flame Thrower Rot #3 from helper 1
        world.Events.Add(FlameRot3, () => helpers[0]?.Cast(ActionId.FlameThrowerRot, animationLock: 3.7f)); // SW (-61.7°)

        // Diffuse Wave Cannon Kyrios (repeated every 4s)
        world.Events.Add(Diffuse1, () => helpers[0]?.Cast(ActionId.DiffuseWaveCannonKyrios, animationLock: 3.7f));
        world.Events.Add(Diffuse2, () => helpers[0]?.Cast(ActionId.DiffuseWaveCannonKyrios, animationLock: 3.7f));
        world.Events.Add(Diffuse3, () => helpers[0]?.Cast(ActionId.DiffuseWaveCannonKyrios, animationLock: 3.7f));
        world.Events.Add(Diffuse4, () => helpers[0]?.Cast(ActionId.DiffuseWaveCannonKyrios, animationLock: 3.7f));

        // Enrage - Atomic Ray
        world.Events.Add(Enrage, () => omega?.Cast(ActionId.AtomicRay, animationLock: 4.7f));
    }

    private float GetHelperHeading(int index)
    {
        // Headings from ACT log (in radians)
        return index switch
        {
            0 => -1.7f * MathF.PI / 180f,    // Helper 1: South (-1.7°)
            1 => 178.3f * MathF.PI / 180f,   // Helper 2: South (178.3°)
            2 => 28.3f * MathF.PI / 180f,    // Helper 3: NE (28.3°)
            3 => -151.7f * MathF.PI / 180f,  // Helper 4: NW (-151.7°)
            4 => 58.3f * MathF.PI / 180f,    // Helper 5 - E (58.3°)
            5 => -121.7f * MathF.PI / 180f,  // Helper 6 - W (-121.7°)
            _ => 0f
        };
    }

    private void ApplyPantokratorDebuffs()
    {
        // Apply debuffs based on In Line assignment (1-4, two players each)
        var inLineGroups = new Dictionary<int, List<PartyRole>>();
        foreach (var role in Enum.GetValues<PartyRole>())
        {
            if (world.Party.Get(role) is { } member && member.IsAlive())
            {
                var num = state.GetInLineNumber(role);
                if (!inLineGroups.ContainsKey(num)) inLineGroups[num] = new List<PartyRole>();
                inLineGroups[num].Add(role);
            }
        }

        foreach (var kvp in inLineGroups)
        {
            var inLineNum = kvp.Key;
            var roles = kvp.Value;
            
            foreach (var role in roles)
            {
                if (world.Party.Get(role) is { } member && member.IsAlive())
                {
                    // Apply In Line debuff
                    var inLineDebuff = GetInLineDebuff(inLineNum);
                    if (inLineDebuff != 0)
                        member.AddStatus(inLineDebuff, 120f); // Long duration

                    // Apply Guided Missile Kyrios timer
                    var missileDebuff = GetMissileDebuff(inLineNum);
                    if (missileDebuff != 0)
                        member.AddStatus(missileDebuff, GetMissileDuration(inLineNum));

                    // Apply Condensed Wave Cannon Kyrios timer
                    var cannonDebuff = GetCannonDebuff(inLineNum);
                    if (cannonDebuff != 0)
                        member.AddStatus(cannonDebuff, GetCannonDuration(inLineNum));
                }
            }
        }
    }

    private ushort GetInLineDebuff(int inLine)
    {
        return inLine switch
        {
            1 => StatusId.PantokratorInLine1,
            2 => StatusId.PantokratorInLine2,
            3 => StatusId.PantokratorInLine3,
            4 => StatusId.PantokratorInLine4,
            _ => 0
        };
    }

    private ushort GetMissileDebuff(int inLine)
    {
        return inLine switch
        {
            1 => StatusId.GuidedMissileKyrios12s,  // First in Line - 12s
            2 => StatusId.GuidedMissileKyrios18s,  // Second in Line - 18s
            3 => StatusId.GuidedMissileKyrios24s,  // Third in Line - 24s
            4 => StatusId.GuidedMissileKyrios30s,  // Fourth in Line - 30s
            _ => 0
        };
    }

    private float GetMissileDuration(int inLine)
    {
        return inLine switch
        {
            1 => 12f,
            2 => 18f,
            3 => 24f,
            4 => 30f,
            _ => 0f
        };
    }

    private ushort GetCannonDebuff(int inLine)
    {
        return inLine switch
        {
            1 => StatusId.CondensedWaveCannonKyrios24s,  // First in Line - 24s
            2 => StatusId.CondensedWaveCannonKyrios30s,  // Second in Line - 30s
            3 => StatusId.CondensedWaveCannonKyrios12s,  // Third in Line - 12s
            4 => StatusId.CondensedWaveCannonKyrios18s,  // Fourth in Line - 18s
            _ => 0
        };
    }

    private float GetCannonDuration(int inLine)
    {
        return inLine switch
        {
            1 => 24f,
            2 => 30f,
            3 => 12f,
            4 => 18f,
            _ => 0f
        };
    }

    public MpMessage? BuildReplayStateMessage()
        => null;

    public object? StartReplay(MpMessage message, int aiIndex, PartyRole myRole, SimWorld replayWorld)
        => null;
}