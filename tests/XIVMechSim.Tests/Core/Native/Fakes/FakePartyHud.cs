using XIVMechSim.Core.Native.Interfaces;
using XIVMechSim.Core.SimObjects;

namespace XIVMechSim.Tests;

internal sealed class FakePartyHud : IPartyHud
{
    public void Refresh(SimParty party) { }
    public void Clear() { }
}

