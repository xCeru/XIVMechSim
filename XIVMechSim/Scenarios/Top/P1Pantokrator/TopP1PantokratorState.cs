using System;
using System.Collections.Generic;
using System.Linq;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Scenarios;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

// State for Pantokrator P1 mechanic
public sealed class TopP1PantokratorState
{
    // In Line assignment: 1-4, two players each
    private readonly Dictionary<PartyRole, int> inLine = new();

    public TopP1PantokratorState(Rng rng, TopP1PantokratorStateOverrides overrides)
    {
        // Assign In Line numbers 1-4, two players each
        var roles = Enum.GetValues<PartyRole>().ToList();
        rng.Shuffle(roles);

        for (int i = 0; i < roles.Count; i++)
        {
            var num = (i / 2) + 1; // 1,1,2,2,3,3,4,4
            inLine[roles[i]] = num;
        }

        // Override with user settings if provided
        if (overrides.InLine.AnySet)
        {
            var forced = overrides.InLine.Resolve(PartyRole.MainTank);
            foreach (var kvp in forced)
                inLine[kvp.Role] = kvp.Value;
        }
    }

    public int GetInLineNumber(PartyRole role) => inLine.TryGetValue(role, out var n) ? n : 0;
}