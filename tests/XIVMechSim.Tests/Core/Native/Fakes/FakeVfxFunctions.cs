using System.Numerics;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.Native.Interfaces;

namespace XIVMechSim.Tests;

internal sealed class FakeVfxFunctions : IVfxFunctions
{
    public HashSet<string> Paths { get; } = [];

    public IStaticVfxProxy? SpawnStatic(string path, Placement placement, Vector3 scale)
    {
        Paths.Add(path);
        return new FakeVfxHandle();
    }
}

