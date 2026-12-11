using XIVMechSim.Core.Native.Implementations.Pointers;
using XIVMechSim.Core.Native.Interfaces;

namespace XIVMechSim.Core.Native.Implementations;

internal sealed unsafe class RsfFunctions : IRsfFunctions
{
    private const int RecordLength = 0x48;

    // Best-effort: a missed signature or short record is skipped, never breaks a scenario run.
    public void Add(byte[] record)
    {
        var fn = ResolvedStringPointers.RsfReceive;
        if (fn == null || record == null || record.Length < RecordLength) return;
        fixed (byte* p = record)
            fn(p);
    }
}

