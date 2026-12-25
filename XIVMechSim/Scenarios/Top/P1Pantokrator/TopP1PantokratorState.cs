using System;
using System.Collections.Generic;
using System.Linq;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Core.SimObjects;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

public sealed class TopP1PantokratorState
{
    // The first pair points along this bearing and the opposite one, so half a circle covers every start.
    public static readonly IReadOnlyList<int> ConeBearings = [0, 30, 60, 90, 120, 150];

    public int FirstCones { get; }
    public bool Clockwise { get; }

    // InLine[2k] and InLine[2k + 1] are In Line k + 1.
    public RoleList InLine { get; }

    // Three non-tanks each.
    public IReadOnlyList<PartyRole> WaveCannonSet1 { get; } = [];
    public IReadOnlyList<PartyRole> WaveCannonSet2 { get; } = [];

    public TopP1PantokratorState(Rng rng, SimParty party, TopP1PantokratorStateOverrides overrides)
    {
        InLine = new RoleListBuilder
        {
            Slots = overrides.InLine.Resolve(party.PlayerRole)
                             .Where(r => r.Value is >= 1 and <= 4)
                             .ToDictionary(r => r.Role, r => new[] { 2 * r.Value - 2, 2 * r.Value - 1 }),
        }.Build(rng, party);

        var marked = rng.Shuffle(PerRole.All.Where(role => role is not (PartyRole.MainTank or PartyRole.OffTank))).ToList();
        WaveCannonSet1 = marked.Take(3).ToList();
        WaveCannonSet2 = marked.Skip(3).ToList();

        var rolledCones = rng.NextObj(ConeBearings.ToArray());
        var rolledClockwise = rng.NextBool();
        FirstCones = overrides.FirstCones is { } forced && ConeBearings.Contains(forced) ? forced : rolledCones;
        Clockwise = overrides.Clockwise ?? rolledClockwise;
    }

    private TopP1PantokratorState(SimParty party, PartyRole[] inLine, int firstCones, bool clockwise)
    {
        InLine = new RoleList(party, inLine);
        FirstCones = firstCones;
        Clockwise = clockwise;
    }

    // Without the Wave Cannon sets, which no strat reads.
    public static TopP1PantokratorState? FromNetworkReplay(SimParty party, PartyRole[]? inLine, int firstCones, bool clockwise)
        => inLine is { Length: 8 } && inLine.Distinct().Count() == 8 && inLine.All(Enum.IsDefined) && ConeBearings.Contains(firstCones)
            ? new(party, inLine, firstCones, clockwise)
            : null;

    public IEnumerable<PartyRole> WithNumber(int number) => [InLine[2 * number - 2], InLine[2 * number - 1]];
}
