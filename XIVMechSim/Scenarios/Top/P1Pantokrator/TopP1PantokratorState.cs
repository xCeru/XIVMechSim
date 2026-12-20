using System;
using System.Collections.Generic;
using System.Linq;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Scenarios;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

// State for the Pantokrator P1 mechanic. Rolls the In Line assignment (1-4, two players
// each) for the debuffs applied at the Pantokrator resolve, and the two Wave Cannon
// Kyrios sets (3 non-tanks each) so the scenario and the AI agree on who stands where.
public sealed class TopP1PantokratorState
{
    private readonly List<PartyRole> inLineOrder = new();

    public TopP1PantokratorState(Rng rng, TopP1PantokratorStateOverrides overrides)
    {
        // Assign In Line numbers 1-4, two players each. inLineOrder[2k] and
        // inLineOrder[2k + 1] are In Line k + 1.
        var roles = rng.Shuffle(Enum.GetValues<PartyRole>()).ToList();
        inLineOrder.AddRange(roles);

        // Override with user settings if provided
        if (overrides.InLine.AnySet)
        {
            var forced = overrides.InLine.Resolve(PartyRole.MainTank);
            foreach (var kvp in forced)
            {
                if (kvp.Value is < 1 or > 4) continue;
                var slot = 2 * (kvp.Value - 1);
                // Swap whoever currently holds that slot with the forced role.
                var other = inLineOrder[slot];
                var mine = inLineOrder.IndexOf(kvp.Role);
                inLineOrder[slot] = kvp.Role;
                inLineOrder[mine] = other;
            }
        }

        // Wave Cannon Kyrios: two sets of 3 non-tanks each, rolled once so a seed
        // reproduces the run and the AI can position the marked players.
        var nonTanks = inLineOrder.Where(role => role is not (PartyRole.MainTank or PartyRole.OffTank)).ToList();
        var shuffled = rng.Shuffle(nonTanks).ToList();
        WaveCannonSet1 = [shuffled[0], shuffled[1], shuffled[2]];
        WaveCannonSet2 = [shuffled[3], shuffled[4], shuffled[5]];
    }

    public int NumberOf(PartyRole role)
    {
        var index = inLineOrder.IndexOf(role);
        return index < 0 ? 0 : index / 2 + 1;
    }

    public IEnumerable<PartyRole> WithNumber(int number)
    {
        var slot = 2 * (number - 1);
        if (slot + 1 < inLineOrder.Count)
        {
            yield return inLineOrder[slot];
            yield return inLineOrder[slot + 1];
        }
    }

    // The two Wave Cannon Kyrios sets: set 1 fires at 43.85, set 2 at 52.88.
    public IReadOnlyList<PartyRole> WaveCannonSet1 { get; }
    public IReadOnlyList<PartyRole> WaveCannonSet2 { get; }
}