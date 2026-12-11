using XIVMechSim.Core.Native.Implementations.Pointers;
using XIVMechSim.Core.Native.Interfaces;
using FFXIVClientStructs.FFXIV.Client.LayoutEngine;

namespace XIVMechSim.Core.Native.Implementations;

internal sealed unsafe class RsvFunctions : IRsvFunctions
{
    private const int HeaderLength = 4 + 0x30;

    // RsvReceive dereferences the LayoutWorld singleton, so it must be up. Best-effort like RSF.
    public void Add(byte[] record)
    {
        var fn = ResolvedStringPointers.RsvReceive;
        if (fn == null || record == null || record.Length < HeaderLength || LayoutWorld.Instance() == null) return;
        fixed (byte* p = record)
            fn(p);
    }
}

