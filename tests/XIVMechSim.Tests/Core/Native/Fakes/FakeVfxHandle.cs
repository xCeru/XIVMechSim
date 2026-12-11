using System.Numerics;
using XIVMechSim.Core.Native.Interfaces;

namespace XIVMechSim.Tests;

internal sealed class FakeVfxHandle : IStaticVfxProxy
{
    public void SetScale(Vector3 scale) { }
    public void Remove() { }
}

