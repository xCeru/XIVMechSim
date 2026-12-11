using System.Numerics;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.SimObjects;

namespace XIVMechSim.Scenarios.Top;

public static class TopPositioned
{
    public static IPositioned From(Placement placement) => new At(placement.Position, placement.Rotation);

    private readonly record struct At(Vector3 Position, float Rotation) : IPositioned;
}

