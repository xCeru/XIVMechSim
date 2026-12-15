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

    // Ballistic Impact cast starts (10 waves)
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
    private SimEnemy? boss;

    private SimCharacter[]? diffuseTargets;
    private List<SimCharacter>? waveCannonOrder;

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

    // Debuff groups matching the ACT log assignments
    private sealed record DebuffGroup(
        int SlotA,
        int SlotB,
        ushort LineStatus,
        ushort MissileStatus,
        int MissileSeconds,
        ushort CannonStatus,
        int CannonSeconds,
        float ApplyAt);

    private static readonly DebuffGroup[] DebuffGroups =
    [
        // First pair (slots 0,1): FirstInLine, 12s missile, 24s cannon
        new(0, 1, StatusId.FirstInLine, StatusId.GuidedMissileKyrios12s, 12,
            StatusId.CondensedWaveCannonKyrios24s, 24, 4.97f),

        // Second pair (slots 2,3): SecondInLine, 18s missile, 30s cannon
        new(2, 3, StatusId.SecondInLine, StatusId.GuidedMissileKyrios18s, 18,
            StatusId.CondensedWaveCannonKyrios30s, 30, 4.97f),

        // Third pair (slots 4,5): ThirdInLine, 24s missile, 12s cannon
        new(4, 5, StatusId.ThirdInLine, StatusId.GuidedMissileKyrios24s, 24,
            StatusId.CondensedWaveCannonKyrios12s, 12, 4.97f),

        // Fourth pair (slots 6,7): FourthInLine, 30s missile, 18s cannon
        new(6, 7, StatusId.FourthInLine, StatusId.GuidedMissileKyrios30s, 30,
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
        world.Events.Add(0f, () => boss?.Cast(ActionId.Pantokrator, animationLock: 2.1f));

        ScheduleDebuffs();
        ScheduleFlameThrowers();
        ScheduleBallisticImpacts();
        ScheduleKyriosWaves();
        ScheduleLateCannons();

        // Enrage: Atomic Ray
        world.Events.Add(58.69f, () => boss?.Cast(ActionId.AtomicRay, animationLock: 3.1f));

        // FadeOut despawns 1.3s later, matching logged 68.98 removal
        world.Events.Add(67.68f, () => boss?.FadeOut());
    }

    private void ScheduleDebuffs()
    {
        foreach (var group in DebuffGroups)
        {
            world.Events.Add(group.ApplyAt, () =>
            {
                foreach (var slot in Slots(group))
                {
                    if (Living(slot) is not { } member) continue;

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
                    ? ActionId.FlameThrower_7B0D  // 31501 - first cast
                    : ActionId.FlameThrower;      // 32368 - rotating casts

                // Log heading begins at 3.11 and advances +30° per pair.
                // native = π - logHeading, hence the negative step here.
                var rotation = MathF.PI - 3.11f - step * MathF.PI / 6f;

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
                        ActionId.BallisticImpact,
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
        foreach (var slot in Slots(missileGroup))
        {
            RemoveStatus(slot, missileGroup.MissileStatus);
            RemoveStatus(slot, missileGroup.LineStatus);
        }

        var cannonGroup = DebuffGroups[wave.CannonGroup];
        foreach (var slot in Slots(cannonGroup))
            RemoveStatus(slot, cannonGroup.CannonStatus);
    }

    private void FireKyriosWave(KyriosWave wave)
    {
        // Guided Missile: circle centered on the missile holder
        foreach (var slot in Slots(DebuffGroups[wave.MissileGroup]))
        {
            if (Living(slot) is not { } target) continue;

            boss?.CastFromHelper(
                ActionId.GuidedMissileKyrios,
                target,
                at: target.Placement());
        }

        // Condensed Wave Cannon: 50y x 6y stack line from boss through cannon holder
        foreach (var slot in Slots(DebuffGroups[wave.CannonGroup]))
        {
            if (Living(slot) is not { } target) continue;

            boss?.CastFromHelper(
                ActionId.CondensedWaveCannonKyrios,
                target,
                at: BossPlacement);
        }
    }

    private void ScheduleLateCannons()
    {
        // First three Wave Cannon helpers at 43.85
        world.Events.Add(43.85f, () => FireWaveCannon(0));

        // Diffuse Wave Cannon volleys (each volley = two cones)
        foreach (var volley in DiffuseVolleys)
        {
            world.Events.Add(volley.First, () => FireDiffuse(0));
            world.Events.Add(volley.Second, () => FireDiffuse(1));
        }

        // Remaining three Wave Cannons at 52.88
        world.Events.Add(52.88f, () => FireWaveCannon(1));
    }

    private void FireDiffuse(int index)
    {
        var origin = boss?.Position ?? BossPlacement.Position;

        // Select once on first volley, retain pair throughout sequence
        var targets = diffuseTargets ??=
            party.Find.FarestN(origin, 2).ToArray();

        if (boss is null || index >= targets.Length) return;

        boss.CastFromHelper(
            ActionId.DiffuseWaveCannonKyrios,
            targets[index],
            at: BossPlacement);
    }

    private void FireWaveCannon(int groupIndex)
    {
        var order = waveCannonOrder;

        if (order is null)
        {
            order = LivingMembers()
                .Where(member => !IsTank(member))
                .ToList();

            Shuffle(order);
            waveCannonOrder = order;
        }

        // groupIndex 0 = first three non-tanks; groupIndex 1 = remaining three
        foreach (var target in order.Skip(groupIndex * 3).Take(3))
        {
            boss?.CastFromHelper(
                ActionId.WaveCannonKyrios,
                target,
                at: BossPlacement);
        }
    }

    private void Shuffle(List<SimCharacter> order)
    {
        for (var i = order.Count - 1; i > 0; i--)
        {
            var j = world.Rng.Next(i + 1);
            (order[i], order[j]) = (order[j], order[i]);
        }
    }

    private static bool IsTank(SimCharacter member) =>
        member is ISimPartyMember
        {
            Role: PartyRole.MainTank or PartyRole.OffTank
        };

    private SimCharacter? Living(int slot) =>
        party.Get(slot) is { } member && member.IsAlive()
            ? member
            : null;

    private IEnumerable<SimCharacter> LivingMembers()
    {
        for (var slot = 0; slot < 8; slot++)
            if (Living(slot) is { } member)
                yield return member;
    }

    private void RemoveStatus(int slot, ushort statusId)
    {
        if (party.Get(slot) is { } member)
            member.RemoveStatus(statusId);
    }

    private static IEnumerable<int> Slots(DebuffGroup group)
    {
        yield return group.SlotA;
        yield return group.SlotB;
    }

    public MpMessage? BuildReplayStateMessage()
        => null;

    public object? StartReplay(MpMessage message, int aiIndex, PartyRole myRole, SimWorld replayWorld)
        => null;
}