using System.Collections.Generic;
using System.Linq;
using XIVMechSim.Scenarios.Dsr.P1Knights;
using XIVMechSim.Scenarios.Dsr.P2Thordan;
using XIVMechSim.Scenarios.Dsr.P3Nidhogg;
using XIVMechSim.Scenarios.Dsr.P4Eyes;
using XIVMechSim.Scenarios.Dsr.P5Wrath;
using XIVMechSim.Scenarios.Dsr.P5Death;
using XIVMechSim.Scenarios.Dsr.P6DoubleDragons;
using XIVMechSim.Scenarios.Dsr.P7DragonKing;
using XIVMechSim.Scenarios.M10s.AlleyOopTwo;
using XIVMechSim.Scenarios.M10s.ArenaSplit;
using XIVMechSim.Scenarios.M10s.DeepAerial;
using XIVMechSim.Scenarios.M10s.DeepVarial;
using XIVMechSim.Scenarios.M10s.InsaneAir;
using XIVMechSim.Scenarios.M10s.Opener;
using XIVMechSim.Scenarios.M10s.SickestTakeoff;
using XIVMechSim.Scenarios.M10s.Snaking;
using XIVMechSim.Scenarios.M10s.XtremeSnaking;
using XIVMechSim.Scenarios.M11s.ArenaSplit;
using XIVMechSim.Scenarios.M11s.Ecliptic;
using XIVMechSim.Scenarios.M11s.Meteorain;
using XIVMechSim.Scenarios.M11s.Opener;
using XIVMechSim.Scenarios.M11s.OrbitalOmen;
using XIVMechSim.Scenarios.M11s.UltimateWeapons;
using XIVMechSim.Scenarios.M12s.Act1;
using XIVMechSim.Scenarios.M12s.Opener;
using XIVMechSim.Scenarios.M12s.CurtainCall;
using XIVMechSim.Scenarios.M12s.Slaughtershed;
using XIVMechSim.Scenarios.M12s.Replication1;
using XIVMechSim.Scenarios.M12s.Act2;
using XIVMechSim.Scenarios.M12s.Act3;
using XIVMechSim.Scenarios.M12s.MutatingCells;
using XIVMechSim.Scenarios.M12s.Replication2;
using XIVMechSim.Scenarios.M12s.Finale;
using XIVMechSim.Scenarios.M12s.IdyllicDream;
using XIVMechSim.Scenarios.M9s.Aetherletting;
using XIVMechSim.Scenarios.M9s.Coffinmaker;
using XIVMechSim.Scenarios.M9s.Deathmatch;
using XIVMechSim.Scenarios.M9s.Final;
using XIVMechSim.Scenarios.M9s.Flails;
using XIVMechSim.Scenarios.M9s.HellInACell;
using XIVMechSim.Scenarios.M9s.VampStomp;
using XIVMechSim.Scenarios.M9s.VampStomp2;
using XIVMechSim.Scenarios.Fru.IntermissionIceVeil;
using XIVMechSim.Scenarios.Fru.P1FallOfFaith;
using XIVMechSim.Scenarios.Fru.P1TurnOfTheHeavens;
using XIVMechSim.Scenarios.Fru.P1UtopianSky;
using XIVMechSim.Scenarios.Fru.P2DiamondDust;
using XIVMechSim.Scenarios.Fru.P2LightRampant;
using XIVMechSim.Scenarios.Fru.P2MirrorMirror;
using XIVMechSim.Scenarios.Fru.P2QuadrupleSlap;
using XIVMechSim.Scenarios.Fru.P3Apocalypse;
using XIVMechSim.Scenarios.Fru.P3UltimateRelativity;
using XIVMechSim.Scenarios.Fru.P4CrystallizeTime;
using XIVMechSim.Scenarios.Fru.P4DarklitDragonsong;
using XIVMechSim.Scenarios.Fru.P4Materialization;
using XIVMechSim.Scenarios.Fru.P5FulgentBlade;
using XIVMechSim.Scenarios.Fru.P5PandorasBox;
using XIVMechSim.Scenarios.Fru.P5ParadiseLost;
using XIVMechSim.Scenarios.Fru.P5ParadiseRegained;
using XIVMechSim.Scenarios.Top.P1Pantokrator;
using XIVMechSim.Scenarios.Top.P1ProgramLoop;
using XIVMechSim.Scenarios.Top.P2PartySynergy;
using XIVMechSim.Scenarios.Top.P3HelloWorld;
using XIVMechSim.Scenarios.Top.P3Intermission;
using XIVMechSim.Scenarios.Top.P3Monitors;
using XIVMechSim.Scenarios.Top.P4BlueScreen;
using XIVMechSim.Scenarios.Top.P5Delta;
using XIVMechSim.Scenarios.Top.P5Omega;
using XIVMechSim.Scenarios.Top.P5Sigma;
using XIVMechSim.Scenarios.Tea.P1LivingLiquid;
using XIVMechSim.Scenarios.Tea.I1LimitCut;
using XIVMechSim.Scenarios.Tea.I2TemporalStasis;
using XIVMechSim.Scenarios.Tea.P2BjCc;
using XIVMechSim.Scenarios.Tea.P3AlexanderPrime;
using XIVMechSim.Scenarios.Tea.P4PerfectAlexander;
using XIVMechSim.Scenarios.Top.P6AlphaOmega;
using XIVMechSim.Scenarios.Top.P6WaveCannon2;
using XIVMechSim.Scenarios.Ucob.P1Twintania;
using XIVMechSim.Scenarios.Ucob.P2Nael;
using XIVMechSim.Scenarios.Ucob.P3Blackfire;
using XIVMechSim.Scenarios.Ucob.P3Quickmarch;
using XIVMechSim.Scenarios.Ucob.P3SeventhUmbralEra;
using XIVMechSim.Scenarios.Ucob.P3Fellruin;
using XIVMechSim.Scenarios.Ucob.P3Heavensfall;
using XIVMechSim.Scenarios.Ucob.P3GrandOctet;
using XIVMechSim.Scenarios.Ucob.P3Tenstrike;
using XIVMechSim.Scenarios.Ucob.P4Adds;
using XIVMechSim.Scenarios.Ucob.P5Exaflares;
using XIVMechSim.Scenarios.Ucob.P5GoldenBahamut;
using XIVMechSim.Scenarios.Ucob.P5PhoenixTransition;
using XIVMechSim.Scenarios.Umad;
using XIVMechSim.Scenarios.Umad.P1Opening;
using XIVMechSim.Scenarios.Umad.P1TeleTrouncing;
using XIVMechSim.Scenarios.Umad.P2Forsaken;
using XIVMechSim.Scenarios.Umad.P2Trines;
using XIVMechSim.Scenarios.Umad.P3BlackHole;
using XIVMechSim.Scenarios.Umad.P3DecisiveBattle;
using XIVMechSim.Scenarios.Umad.P3LimitCut;
using XIVMechSim.Scenarios.Umad.P4KefkaSays;
using XIVMechSim.Scenarios.Umad.P5Celestriad;
using XIVMechSim.Scenarios.Umad.P5Exaflares;
using XIVMechSim.Scenarios.Umad.P5Flood;
using XIVMechSim.Scenarios.Uwu.P1Garuda;
using XIVMechSim.Scenarios.Uwu.P2Ifrit;
using XIVMechSim.Scenarios.Uwu.P3Titan;
using XIVMechSim.Scenarios.Uwu.PrimalRoulette;
using XIVMechSim.Scenarios.Uwu.UltimateAnnihilation;
using XIVMechSim.Scenarios.Uwu.UltimatePredation;
using XIVMechSim.Scenarios.Uwu.UltimateSuppression;

namespace XIVMechSim.Scenarios;

// Every runnable scenario, in menu order, plus the zone -> phase -> scenario tree derived from it in
// first-appearance order. Fresh instances per Create: a scenario holds its run state.
public sealed class ScenarioCatalog
{
    public IReadOnlyList<IScenario> Scenarios { get; }
    public IReadOnlyList<IZone> Zones { get; }
    private readonly Dictionary<IZone, IReadOnlyList<IPhase>> phasesByZone;
    private readonly Dictionary<IPhase, IReadOnlyList<IScenario>> scenariosByPhase;
    private readonly Dictionary<IZone, IReadOnlyList<IReadOnlyList<IScenario>>> partsByZone = new();

    private ScenarioCatalog(IReadOnlyList<IScenario> scenarios)
    {
        Scenarios = scenarios;
        var zones = new List<IZone>();
        var phases = new Dictionary<IZone, List<IPhase>>();
        var byPhase = new Dictionary<IPhase, List<IScenario>>();
        foreach (var scenario in scenarios)
        {
            var phase = scenario.Phase;
            var zone = phase.Zone;
            if (!phases.TryGetValue(zone, out var zonePhases))
            {
                zonePhases = [];
                phases[zone] = zonePhases;
                zones.Add(zone);
            }
            if (!zonePhases.Contains(phase)) zonePhases.Add(phase);
            if (!byPhase.TryGetValue(phase, out var phaseScenarios))
            {
                phaseScenarios = [];
                byPhase[phase] = phaseScenarios;
            }
            phaseScenarios.Add(scenario);
        }
        Zones = zones;
        phasesByZone = phases.ToDictionary(kv => kv.Key, IReadOnlyList<IPhase> (kv) => kv.Value);
        scenariosByPhase = byPhase.ToDictionary(kv => kv.Key, IReadOnlyList<IScenario> (kv) => kv.Value);
        foreach (var zone in zones) partsByZone[zone] = GroupParts(zone, FightOf(zone));
    }

    // An ultimate's phase is picked first, then one of its parts; phases split across Phase
    // objects (TOP's intermission, P6 continued) still share the name the fight gives them.
    private static IReadOnlyList<IReadOnlyList<IScenario>> GroupParts(IZone zone, IReadOnlyList<IScenario> fight)
    {
        var groups = new List<List<IScenario>>();
        foreach (var scenario in fight)
        {
            if (zone.Category == IZone.Ultimate && groups.Count > 0 && groups[^1][0].Phase.Name is { Length: > 0 } name && scenario.Phase.Name == name)
                groups[^1].Add(scenario);
            else
                groups.Add([scenario]);
        }
        return groups.Select(IReadOnlyList<IScenario> (g) => g).ToList();
    }

    public IReadOnlyList<IPhase> PhasesOf(IZone zone) => phasesByZone[zone];
    public IReadOnlyList<IScenario> ScenariosOf(IPhase phase) => scenariosByPhase[phase];

    // The fight as the menu offers it: one entry per phase, each holding its parts in fight order.
    public IReadOnlyList<IReadOnlyList<IScenario>> PhaseGroupsOf(IZone zone) => partsByZone[zone];

    public IReadOnlyList<IScenario> PartsOf(IScenario scenario)
        => partsByZone[scenario.Phase.Zone].First(g => g.Contains(scenario));

    // The fight's scenarios in the order the fight plays them.
    public IReadOnlyList<IScenario> FightOf(IZone zone) => PhasesOf(zone).SelectMany(ScenariosOf).ToList();

    public static ScenarioCatalog Create() => new(
    [
        new UmadP1OpeningScenario(),
        new UmadP1TeleTrouncingScenario(),
        new UmadP2ForsakenScenario(),
        new UmadP2TrinesScenario(),
        new UmadP3DecisiveBattleScenario(),
        new UmadP3LimitCutScenario(),
        new UmadP3BlackHoleScenario(),
        new UmadP4KefkaSaysScenario(),
        new UmadP5FloodScenario(),
        new UmadP5CelestriadScenario(),
        new UmadP5ExaflaresScenario(),
        new UmadP5ForsakenNull(),
        new FruP1UtopianSkyScenario(),
        new FruP1TurnOfTheHeavensScenario(),
        new FruP1FallOfFaithScenario(),
        new FruP2QuadrupleSlapScenario(),
        new FruP2DiamondDustScenario(),
        new FruP2MirrorMirrorScenario(),
        new FruP2LightRampantScenario(),
        new FruIceVeilScenario(),
        new FruP3UltimateRelativityScenario(),
        new FruP3ApocalypseScenario(),
        new FruP4MaterializationScenario(),
        new FruP4DarklitDragonsongScenario(),
        new FruP4CrystallizeTimeScenario(),
        new FruP5FulgentBladeScenario(),
        new FruP5ParadiseRegainedScenario(),
        new FruP5PandorasBoxScenario(),
        new FruP5FulgentBlade2Scenario(),
        new FruP5ParadiseRegained2Scenario(),
        new FruP5FulgentBlade3Scenario(),
        new FruP5ParadiseLostScenario(),
        new TopP1ProgramLoopScenario(),
        new TopP1PantokratorScenario(),
        new TopP2PartySynergyScenario(),
        new TopP3IntermissionScenario(),
        new TopP3HelloWorldScenario(),
        new TopP3MonitorsScenario(),
        new TopP4BlueScreenScenario(),
        new TopP5DeltaScenario(),
        new TopP5SigmaScenario(),
        new TopP5OmegaScenario(),
        new TopP6WaveCannon2Scenario(),
        new TopP6AlphaOmegaScenario(),
        new UwuP1GarudaScenario(),
        new UwuP2IfritScenario(),
        new UwuP3TitanScenario(),
        new UwuP3TitanGaolsScenario(),
        new UltimatePredationScenario(),
        new UltimateAnnihilationScenario(),
        new UltimateSuppressionScenario(),
        new PrimalRouletteScenario(),
        new TeaP1LivingLiquidScenario(),
        new TeaI1LimitCutScenario(),
        new TeaP2BjCcScenario(),
        new TeaI2TemporalStasisScenario(),
        new TeaP3AlexanderPrimeScenario(),
        new TeaP4PerfectAlexanderScenario(),
        new UcobP1TwintaniaScenario(),
        new UcobP2NaelScenario(),
        new UcobP3SeventhUmbralEraScenario(),
        new UcobP3QuickmarchScenario(),
        new UcobP3BlackfireScenario(),
        new UcobP3FellruinScenario(),
        new UcobP3HeavensfallScenario(),
        new UcobP3TenstrikeScenario(),
        new UcobP3GrandOctetScenario(),
        new UcobP4AddsScenario(),
        new UcobP5ExaflaresScenario(),
        new UcobP5PhoenixTransitionScenario(),
        new UcobP5GoldenBahamutScenario(),
        new DsrP1KnightsScenario(),
        new DsrP2ThordanScenario(),
        new DsrP3NidhoggScenario(),
        new DsrP4EyesScenario(),
        new DsrP5WrathScenario(),
        new DsrP5DeathScenario(),
        new DsrP6DoubleDragonsScenario(),
        new DsrP6CauterizeScenario(),
        new DsrP7DragonKingScenario(),
        new M9sVampStompScenario(),
        new M9sCoffinmakerScenario(),
        new M9sAetherlettingScenario(),
        new M9sVampStomp2Scenario(),
        new M9sFlailsScenario(),
        new M9sHellInACellScenario(),
        new M9sDeathmatchScenario(),
        new M9sFinalScenario(),
        new M10sOpenerScenario(),
        new M10sSickestTakeoffScenario(),
        new M10sInsaneAirScenario(),
        new M10sSnakingScenario(),
        new M10sDeepVarialScenario(),
        new M10sDeepAerialScenario(),
        new M10sArenaSplitScenario(),
        new M10sXtremeSnakingScenario(),
        new M10sAlleyOopTwoScenario(),
        new M11sOpenerScenario(),
        new M11sUltimateWeaponsScenario(),
        new M11sOrbitalOmenScenario(),
        new M11sMeteorainScenario(),
        new M11sArenaSplitScenario(),
        new M11sEclipticScenario(),
        new M12sOpenerScenario(),
        new M12sAct1Scenario(),
        new M12sAct2Scenario(),
        new M12sAct3Scenario(),
        new M12sCurtainCallScenario(),
        new M12sSlaughtershedScenario(),
        new M12sReplication1Scenario(),
        new M12sReplication2Scenario(),
        new M12sMutatingCellsScenario(),
        new M12sIdyllicDreamScenario(),
        new M12sFinaleScenario(),
    ]);
}

