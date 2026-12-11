using System.Numerics;
using XIVMechSim.Core.Game;
using XIVMechSim.Core.Game.Geometry;
using XIVMechSim.Core.SimObjects;
using XIVMechSim.Scenarios.M11s;

namespace XIVMechSim.Tests;

public class SimEnemyTests
{
    [TestCase(2f)]
    [TestCase(6f)]
    public void SetTargetFollowsAtTheSpeedItIsGiven(float speed)
    {
        FakeGame.Install();
        var world = new SimWorld(new EventScheduler());
        world.Tick(0.016f);
        var chaser = Spawn(world, Vector3.Zero);
        var target = Spawn(world, new Vector3(0f, 0f, 30f));
        chaser.SetTarget(target, follow: true, speed: speed);
        for (var i = 0; i < 60; i++) world.Tick(1f / 60f);
        Assert.That(chaser.Position.Z, Is.EqualTo(speed).Within(0.2f));
    }

    private static SimEnemy Spawn(SimWorld world, Vector3 at)
        => world.SpawnEnemy(new EnemySpawnConfig(BNpcBaseId: M11sConstants.BNpcBaseId.Helper, Level: 1, Placement: new Placement(at, 0f)))!;
}

