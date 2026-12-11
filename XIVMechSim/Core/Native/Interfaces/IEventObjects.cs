using XIVMechSim.Core.Game;
using XIVMechSim.Core.SimObjects;

namespace XIVMechSim.Core.Native.Interfaces;

public interface IEventObjects
{
    // Placement is world space and overrides config.Placement. Null when the 40-slot pool is full.
    IEventObjectProxy? Spawn(EventObjectSpawnConfig config, Placement placement);
}

