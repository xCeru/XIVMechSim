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
    private static readonly Placement BossPlacement =
        new(new Vector3(-0.191f, 0f, -0.298f), 0.030f);

    // Flame Thrower cast starts (from ACT log, re-anchored to t=0 at Pantokrator cast start)
    // Step 0 uses FlameThrower_7B0D (31501), steps 1-13 use FlameThrower (32368)
    private static readonly float[] FlameThrowerStarts =
    [
        7.11f, 9.13f, 11.14f, 13.15f, 15.12f, 17.14f, 19.15f,
        21.12f, 23.13f, 25.14f, 27.15f, 29.16f, 31.12f, 33.13f,
    ];

    // Ballistic Impact cast starts
    private static readonly float[] BallisticImpactStarts =
    [
        14.63f, 16.65f, 18.66f, 20.67f, 22.64f,
        24.65f, 26.66f, 28.67f, 30.63f, 32.64f,
    ];

    // Diffuse Wave Cannon volleys (each has two cones)
    private static readonly (float First, float Second)[] DiffuseVolleys =
    [
        (43.85f, 43.85f),
        (45.90f, 45.95f),
        (48.01f, 48.01f),
        (50.06f, 50.11f),
        (52.17f, 52.17f),
    ];

    private SimWorld world = null!;
    private SimParty party = null!;
    private TopP1PantokratorState state = null!;
    private SimEnemy? boss;

    public TopP1PantokratorState? LastState { get; private set; }

    private SimCharacter[]? diffuseTargets;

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

    // One In Line number's debuffs.
    private sealed record DebuffGroup(
        int Number,
        ushort LineStatus,
        ushort MissileStatus,
        int MissileSeconds,
        ushort CannonStatus,
        int CannonSeconds,
        float ApplyAt);

    private static readonly DebuffGroup[] DebuffGroups =
    [
        new(1, StatusId.FirstInLine, StatusId.GuidedMissileKyrios12s, 12,
            StatusId.CondensedWaveCannonKyrios24s, 24, 4.97f),
        new(2, StatusId.SecondInLine, StatusId.GuidedMissileKyrios18s, 18,
            StatusId.CondensedWaveCannonKyrios30s, 30, 4.97f),
        new(3, StatusId.ThirdInLine, StatusId.GuidedMissileKyrios24s, 24,
            StatusId.CondensedWaveCannonKyrios12s, 12, 4.97f),
        new(4, StatusId.FourthInLine, StatusId.GuidedMissileKyrios30s, 30,
            StatusId.CondensedWaveCannonKyrios18s, 18, 5.01f),
    ];

    // Kyrios waves: debuff expiry triggers clears, then ActionEffect fires ~0.08s later
    private sealed record KyriosWave(
        float ExpiryAt,
        float CastAt,
        int MissileGroup,
        int CannonGroup);

    private static readonly KyriosWave[] KyriosWaves =
    [
        new(17.01f, 17.09f, MissileGroup: 0, CannonGroup: 2),
        new(22.99f, 23.08f, MissileGroup: 1, CannonGroup: 3),
        new(28.98f, 29.07f, MissileGroup: 2, CannonGroup: 0),
        new(35.01f, 35.10f, MissileGroup: 3, CannonGroup: 1),
    ];

    public void Run(SimWorld worldParam, int? selectedAi)
    {
        world = worldParam;
        party = worldParam.Party;
        state = new TopP1PantokratorState(world.Rng, party, settingsWindow.Overrides);
        LastState = state;
        diffuseTargets = null;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<TopP1PantokratorState>)AiStrats[idx]).Run(state, world);

        // Spawn Pantokrator boss at exact position from ACT log
        boss = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.OmegaBeetle, // 15708 - same as OmegaP1
            NameId: BNpcNameId.OmegaBeetle,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Visibility: SpawnVisibility.Visible,
            Placement: BossPlacement));

        // Timeline anchor: Pantokrator cast starts at t=0
        world.Events.Add(0f, () => boss?.Cast(TopActions.Pantokrator));

        ScheduleDebuffs();
        ScheduleFlameThrowers();
        ScheduleBallisticImpacts();
        ScheduleKyriosWaves();
        ScheduleLateCannons();

        // The enrage: the boss falls just before it goes off, as for a party that clears.
        world.Events.Add(58.69f, () => boss?.Cast(TopActions.AtomicRay));
        world.Events.Add(63.20f, () => boss?.Defeat());
    }

    private void ScheduleDebuffs()
    {
        foreach (var group in DebuffGroups)
        {
            world.Events.Add(group.ApplyAt, () =>
            {
                foreach (var role in state.WithNumber(group.Number))
                {
                    if (Living(role) is not { } member) continue;

                    member.AddStatus(group.LineStatus, 9999f);
                    member.AddStatus(group.MissileStatus, group.MissileSeconds);
                    member.AddStatus(group.CannonStatus, group.CannonSeconds);
                }
            });
        }
    }

    private void ScheduleFlameThrowers()
    {
        for (var i = 0; i < FlameThrowerStarts.Length; i++)
        {
            var step = i;
            var start = FlameThrowerStarts[i];

            world.Events.Add(start, () =>
            {
                var action = step == 0
                    ? TopActions.FlameThrower_7B0D  // 31501 - first cast
                    : TopActions.P1FlameThrowerRot; // 32368 - rotating casts

                var turned = state.FirstCones + (state.Clockwise ? 30f : -30f) * step;
                // Rotation runs counter-clockwise from south, bearings clockwise from north.
                var rotation = BossPlacement.Rotation - turned * MathF.PI / 180f;

                // First cone
                boss?.CastFromHelper(
                    action,
                    at: BossPlacement with { Rotation = rotation });

                // Second cone is exactly opposite the first
                boss?.CastFromHelper(
                    action,
                    at: BossPlacement with { Rotation = rotation + MathF.PI });
            });
        }
    }

    private void ScheduleBallisticImpacts()
    {
        foreach (var start in BallisticImpactStarts)
        {
            world.Events.Add(start, () =>
            {
                // Circle at each living member's position at cast start
                foreach (var member in LivingMembers().ToList())
                {
                    // Pass a Vector3 location, not the character
                    boss?.CastFromHelper(
                        TopActions.BallisticImpact,
                        member.Position,
                        at: BossPlacement);
                }
            });
        }
    }

    private void ScheduleKyriosWaves()
    {
        foreach (var wave in KyriosWaves)
        {
            // Debuff expiry clears the statuses
            world.Events.Add(wave.ExpiryAt, () => ClearKyriosDebuffs(wave));

            // Actual helper ActionEffects trail the expiry by ~0.08s
            world.Events.Add(wave.CastAt, () => FireKyriosWave(wave));
        }
    }

    private void ClearKyriosDebuffs(KyriosWave wave)
    {
        var missileGroup = DebuffGroups[wave.MissileGroup];
        foreach (var role in state.WithNumber(missileGroup.Number))
        {
            RemoveStatus(role, missileGroup.MissileStatus);
            RemoveStatus(role, missileGroup.LineStatus);
        }

        var cannonGroup = DebuffGroups[wave.CannonGroup];
        foreach (var role in state.WithNumber(cannonGroup.Number))
            RemoveStatus(role, cannonGroup.CannonStatus);
    }

    private void FireKyriosWave(KyriosWave wave)
    {
        // Guided Missile: circle centered on the missile holder
        foreach (var role in state.WithNumber(DebuffGroups[wave.MissileGroup].Number))
        {
            if (Living(role) is not { } target) continue;

            boss?.CastFromHelper(
                TopActions.GuidedMissileKyrios,
                target,
                at: target.Placement());
        }

        // Condensed Wave Cannon: 50y x 6y stack line from boss through cannon holder
        foreach (var role in state.WithNumber(DebuffGroups[wave.CannonGroup].Number))
        {
            if (Living(role) is not { } target) continue;

            boss?.CastFromHelper(
                TopActions.CondensedWaveCannonKyrios,
                target,
                at: BossPlacement);
        }
    }

    private void ScheduleLateCannons()
    {
        // First three Wave Cannon helpers at 43.85
        world.Events.Add(43.85f, () => FireWaveCannon(state.WaveCannonSet1));

        // Diffuse Wave Cannon volleys (each volley = two cones)
        foreach (var volley in DiffuseVolleys)
        {
            world.Events.Add(volley.First, () => FireDiffuse(0));
            world.Events.Add(volley.Second, () => FireDiffuse(1));
        }

        // Remaining three Wave Cannons at 52.88
        world.Events.Add(52.88f, () => FireWaveCannon(state.WaveCannonSet2));
    }

    private void FireDiffuse(int index)
    {
        var origin = boss?.Position ?? BossPlacement.Position;

        // Select once on first volley, retain pair throughout sequence
        var targets = diffuseTargets ??=
            party.Find.FarestN(origin, 2).ToArray();

        if (boss is null || index >= targets.Length) return;

        boss.CastFromHelper(
            TopActions.DiffuseWaveCannonKyrios,
            targets[index],
            at: BossPlacement);
    }

    private void FireWaveCannon(IReadOnlyList<PartyRole> set)
    {
        foreach (var role in set)
        {
            if (party.Get(role) is not { } target || !target.IsAlive()) continue;

            boss?.CastFromHelper(
                TopActions.WaveCannonKyrios,
                target,
                at: BossPlacement);
        }
    }

    private SimCharacter? Living(PartyRole role) =>
        party.Get(role) is { } member && member.IsAlive()
            ? member
            : null;

    private IEnumerable<SimCharacter> LivingMembers()
    {
        foreach (var role in PerRole.All)
            if (Living(role) is { } member)
                yield return member;
    }

    private void RemoveStatus(PartyRole role, ushort statusId)
    {
        if (party.Get(role) is { } member)
            member.RemoveStatus(statusId);
    }

    public MpMessage? BuildReplayStateMessage()
        => LastState is { } s ? new TopP1PantokratorAiReplayStateMessage(s.InLine.List, s.FirstCones, s.Clockwise) : null;

    public object? StartReplay(MpMessage message, int aiIndex, PartyRole myRole, SimWorld replayWorld)
    {
        if (message is not TopP1PantokratorAiReplayStateMessage msg) return null;
        if (TopP1PantokratorState.FromNetworkReplay(replayWorld.Party, msg.InLine, msg.FirstCones, msg.Clockwise) is not { } shadowState) return null;
        ((IScenarioAi<TopP1PantokratorState>)AiStrats[aiIndex]).Run(shadowState, replayWorld);
        return shadowState;
    }
}