using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using XIVMechSim.Core.Game.Ai;
using XIVMechSim.Core.Game.Party;
using XIVMechSim.Core.SimObjects;
using static XIVMechSim.Scenarios.Top.TopConstants;

namespace XIVMechSim.Scenarios.Top.P1Pantokrator;

public sealed class TopP1PantokratorAi : IScenarioAi<TopP1PantokratorState>
{
    public string Name => "LPDU";
    public string Group => "LPDU";

    private TopP1PantokratorState state = null!;
    private SimWorld world = null!;

    public void Run(TopP1PantokratorState stateParam, SimWorld worldParam)
    {
        state = stateParam;
        world = worldParam;

        // TODO: Implement LPDU strat for Pantokrator P1
        var ai = new AiManager(world);
        // Placeholder - bots stay at center
        ai.Move(0f, () => AiMove.All(Vector2.Zero), arrivalTime: 60f);
    }
}