using XIVMechSim.Core.Native.Interfaces;

namespace XIVMechSim.Tests;

internal sealed class FakeActionTimelinePreload : IActionTimelinePreload
{
    public void Preload(IEnumerable<(ushort Id, string Key)> rows, string tag) { }
}

