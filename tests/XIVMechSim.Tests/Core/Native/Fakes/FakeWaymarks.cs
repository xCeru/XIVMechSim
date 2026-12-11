using System.Collections.Generic;
using System.Numerics;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.Native.Interfaces;

namespace XIVMechSim.Tests;

internal sealed class FakeWaymarks : IWaymarks
{
    public bool Place(IReadOnlyList<(WaymarkSlot Slot, Vector3 Position)> markers) => true;
    public void ClearAll() { }
}

