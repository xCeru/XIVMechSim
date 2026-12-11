# XIVMechSim

![XIVMechSim](images/icon6464.png)

*FFXIV raid mechanics simulator, from Savage to Ultimate, with a Learn mode*

---

> **Disclosure:** XIVMechSim is built on the foundation of [AnoMech](https://github.com/anomek/AnoMech) by Anomek and its fork [AsuMech](https://github.com/Asunnya/AsuMech) by Asunnya. The engine, zone system, sim core, and most scenarios originate from those projects. This repository applies a project rename (AsuMech → XIVMechSim) and adds custom LPDU strats for Futures Rewritten.

---

XIVMechSim simulates FFXIV raid mechanics client-side, so you can practice them solo or with friends. Go to any Inn, open the plugin with `/XIVMechSim` (or `/asu`) and start practicing!

Questions, strats and bug reports: join the [XIVMechSim Discord](https://discord.gg/y6kTkdaXjz).

**WARNING!!!**

**You are cut off from server traffic while in the sim zone.** To keep the fake zone stable, the plugin firewalls incoming packets from the server.  
While simulating:
- Players joining or leaving your party will not appear in the party list until you leave the sim zone.
- Ready checks will not pop.

## Features

**Fights**
- **Ultimates:** Dancing Mad, Futures Rewritten, The Omega Protocol, The Epic of Alexander, Dragonsong's Reprise, The Weapon's Refrain, The Unending Coil of Bahamut
- **Savage:** AAC Heavyweight M1–M4 (M9S, M10S, M11S, M12S)
- See [Currently Implemented](#currently-implemented) for every phase and strat

**Practice**
- A full fake party: bots play the strat you pick, or practice solo where a scenario offers it
- Streak and best streak, speed control, and Watch mode (the strat's AI plays your seat slowed down, outside the streak)
- Multiplayer through the XIVMechSim relay

**Learn Mode** (still being built; lessons are drafts)
- Strats as lessons (not yet for TEA or the new TOP phases), step by step at four levels: **Observe** (watch), **Guided** (slowed down with hints), **Assisted** (hints fade as you improve), **Exam** (no help; counts toward streak)
- Strat pictures (toolbox, raidplan.io, Strategy Board, XIVPlan) beside each step with 👍/👎 feedback
- Step drills that repeat the part you fail, run reports, and a roll selector for the variation you fail most
- Overlays: upcoming resolution areas, next casts with timers, bot inspector showing which strat call sent a bot where
- Mitigation training against a mit plan (sheets and WTFDIG), with bots that use the planned mitigations

**Interface**
- One window: search and browse fights by expansion and category, with recent fights at hand

**Other Plugins**
- Splatoon layouts and fight scripts work inside a run: XIVMechSim reports the fight's zone, combat (dropped briefly on restart), duty, and phase scene (TOP P1/P5/P6, DSR P2/P3/P5, FRU P1, Dancing Mad P1–P3). Doppels are in the party list so priority lists with *Fill automatically* resolve them. Toggle in settings.

**Feedback from Inside the Game**
- Report a problem during a run (solo run pauses while you write); run details included
- Scenario and strat requests without a GitHub account, with a Discord link
- Optional recording of your real Savage/Ultimate pulls to verify sims against the real fight

**Bots**
- They plan routes around hazards and arena walls instead of walking straight lines

## Installation

Add this custom repository in Dalamud (`/xlsettings` → Experimental → Custom Plugin Repositories), then install XIVMechSim from the plugin installer:

```
https://raw.githubusercontent.com/YOUR_USERNAME/XIVMechSim/xivmechsim-release/pluginmaster.json
```

*(Replace `YOUR_USERNAME` with your GitHub username after forking/pushing)*

## Coming from AnoMech

XIVMechSim started as a fork of [AnoMech](https://github.com/anomek/AnoMech) by Anomek and continues taking its new scenarios.
- Only one of the two plugins can be installed at a time: uninstall AnoMech first. Its settings (relay, streaks, recent fights) are imported on first XIVMechSim start.
- The old `/anomech` and `/ano` commands still open XIVMechSim.
- AnoMech's own plugin repository: https://github.com/anomek/MyDalamudPlugins

## Beta: Advanced Simulation Resolution

The simulator includes a beta feature that properly resolves most skills, triggers, and gauges during simulation. As this is still in beta, some edge cases and less common interactions may not resolve correctly.

---

## Currently Implemented

*All using default NA PF strats unless noted otherwise:*

### Dancing Mad (Ultimate)
- P1 Opening *merry-go-round*
- P1 Tele-trouncing _by [Evernow](https://github.com/Evernow)_
- P2 Forsaken
  - NA: Kroxy-Rinon 341, South Adjust 341, diamond/week-one positions
  - EU _by [Wydox](https://github.com/Wydox)_: **[LPDU] Buddies**, Old p3Z Buddy Meow, Old zP6 South Adjust
  - JP _by [altair9x](https://github.com/altair9x)_: Yan
- P2 Trines *[party first CW, tanks near and far](https://raidplan.io/plan/apkh6ytq72w8pt3v)*
- P3 Bowels of Agony *tank LB3 BoA*
- P3 Limit Cut _by [Evernow](https://github.com/Evernow)_
- P3 Black Hole *old BH (single tethers, N/S stomps)*: D>S>A, S>D>A _by [Evernow]_
- P4 Kefka Says: kefkabin, kefkabin with gazes (N/DPS S) _by [Evernow]_
- P5 Flood _by [Evernow]_
- P5 Exaflares _by [Wydox](https://github.com/Wydox)_
- P5 Celestriad _by [RoarkGit](https://github.com/RoarkGit)_
- P5 Forsaken Null *no AI or damage*

### Futures Rewritten (Ultimate) _by [grayparser](https://github.com/grayparser)_
- P1 Utopian Sky
- P1 Turn of the Heavens
- P1 Fall of Faith
- P2 Quadruple Slap
- P2 Diamond Dust
- P2 Mirror, Mirror
- P2 Light Rampant
- Intermission Ice Veil
- P3 Ultimate Relativity **[LPDU strat available]**
- P3 Apocalypse
- P4 Materialization
- P4 Darklit Dragonsong **[LPDU strat available]**
  - NA
  - NA, you take Somber Dance
- P4 Crystallize Time
- P5 Fulgent Blade
- P5 Paradise Regained
- P5 Pandora's Box (tank LB3)
- P5 Fulgent Blade II, Paradise Regained II, Fulgent Blade III
- P5 Paradise Lost (enrage)

### The Omega Protocol (Ultimate)
- P1 Program Loop _by [Evernow](https://github.com/Evernow)_
- P2 Party Synergy: NA PF, **LPDU** _by [Quantumlyy](https://github.com/Quantumlyy)_
- P3 Intermission _by [Evernow]_
- P3 Hello World _by [Evernow]_
- P3 Monitors _by [Evernow]_
- P4 Blue Screen _by [Evernow]_
- P5 Delta: Standard, Tuufless (Elemental) _by [AppleCronch](https://github.com/AppleCronch)_
- P5 Sigma: Standard, Tuufless (Elemental) _by [AppleCronch]_
- P5 Omega
- P6 Exasquares / Wave Cannon 2
- P6 Alpha Omega (whole phase, NAUR) _by [Evernow]_

### The Epic of Alexander (Ultimate) _by [Evernow](https://github.com/Evernow)_
- P1 Living Liquid
- Limit Cut
- P2 Brute Justice and Cruise Chaser
- Temporal Stasis
- P3 Alexander Prime
- P4 Perfect Alexander

### The Weapon's Refrain (Ultimate)
- P1 Garuda _by [Asunnya](https://github.com/Asunnya)_
- P2 Ifrit _by [Asunnya]_
- P3 Titan _by [Asunnya]_
- P3 Titan Gaols (drill) _by [Asunnya]_
- Ultimate Predation _by [WorstAquaPlayer](https://github.com/WorstAquaPlayer)_
- Ultimate Annihilation _by [Asunnya]_
- Ultimate Suppression _by [WorstAquaPlayer]_
- Primal Roulette _by [Asunnya]_

### The Unending Coil of Bahamut (Ultimate) _by [RoarkGit](https://github.com/RoarkGit)_
- P1 Twintania _by [Asunnya]_
- P2 Nael deus Darnus _by [Asunnya]_
- P3 Bahamut Prime _by [Asunnya]_ (Seventh Umbral, Quickmarch, Blackfire, Fellruin, Heavensfall, Tenstrike, Grand Octet)
- P4 Adds _by [Asunnya]_
- P5 Phoenix Transition _by [Asunnya]_
- P5 Golden Bahamut _by [Asunnya]_
- Exaflares

### Dragonsong's Reprise (Ultimate) _by [Asunnya]_
- P1 Knights, P4 The Eyes, P5 Wrath/Death, P6 Wyrmsbreath–Wroth/Cauterize, P7 Dragon-king Thordan

### Savage (AAC Heavyweight)
- **M1 (M9S)** _by [Asunnya]_: Vamp Stomp, Hell in a Cell, Aetherletting, Coffinmaker, Undead Deathmatch, Flails, Vamp Stomp 2, Final
- **M2 (M10S)** _by [Asunnya]_: Flame Floater–Pyrotation, Sickest Take-off–Deep Impact, Xtreme Spectacular–Insane Air, Fire/Watersnaking–Hot Impact, Deep Varial–Deep Impact, Deep Aerial
- **M3 (M11S)** _by [Asunnya]_: Raw Steel–Void Stardust, Dance of Domination–One and Only, Great Wall–Orbital Omen, Meteorain–Triple Tyrannhilation, Arena Split, Ecliptic–Heartbreak Kick
- **M4 (M12S)** _by [Asunnya]_: The Fixer–Mortal Slayer, Grotesquerie Acts 1–3, Curtain Call, Slaughtershed, Replication 1–2, Mutating Cells–Double Sobat, Idyllic Dream, Finale

---

## Details

- Spawns fake party members and boss NPCs into the live game client
- Drives their positions, cast bars, tethers, and VFX so mechanics play out visually
- Your fake party members are full-fledged bots that execute mechanics
- Some scenarios also offer solo mode for distraction-free practice

## How to Help

1. Report issues: bad timing, wrong damage, config not working as expected
2. Bot AI currently covers strategies from my region. Adding strats for other regions needs little coding — PRs welcome
3. Adding a new scenario is more involved: `tools/parser.py` generates a baseline from a log, then randomization, mechanic-failure logic, and bot AI are added by hand
4. Plugin development, reverse-engineering help, and improvement ideas are also welcome

## Known Issues

- Visuals closely match retail, but damage snapshot timings are best guesses
- In TOP Omega Protocol: tether distance thresholds are rough estimates
- Not all skills resolve properly yet

## Support

XIVMechSim is free. If it helps you, support it on [Ko-fi](https://ko-fi.com/asunnya) or with Pix (key `1286e0e5-ab51-4a73-9b3a-ec20e94b5da9`). The ♥ button in the plugin window has both, with a Pix QR code.

---

## Acknowledgments

Thanks to **[Anomek](https://github.com/anomek)** for **[AnoMech](https://github.com/anomek/AnoMech)** — the engine, zone system, sim core, and most scenarios started there.

Thanks to **[Asunnya](https://github.com/Asunnya)** for **[AsuMech](https://github.com/Asunnya/AsuMech)** — the fork that added Savage, DSR, UCOB, UWU, Learn mode, multiplayer, and more.

Thanks to contributors:
- [WorstAquaPlayer](https://github.com/WorstAquaPlayer) — core rewrites, crash fixes, extra scenarios
- [Wydox](https://github.com/Wydox) — core improvements, extra scenarios and strategies
- [Evernow](https://github.com/Evernow) — multiplayer (WIP), core improvements, extra scenarios and strategies, TEA, TOP P1/P3/P4/P6
- [AlexisLynd](https://github.com/AlexisLynd) — files making TEA look like the real fight
- [Ziggycuff](https://github.com/Ziggycuff) — job actions (MNK, VPR, BRD, RDM, NIN, more)
- [AppleCronch](https://github.com/AppleCronch) — Tuufless strategies for TOP P5 Delta and Sigma
- [RoarkGit](https://github.com/RoarkGit) — win streaks, extra scenarios
- [grayparser](https://github.com/grayparser) — core improvements, extra scenarios (FRU)
- [altair9x](https://github.com/altair9x) — extra strategies
- [Quantumlyy](https://github.com/Quantumlyy) — extra strategies (TOP LPDU)
- [Linqx](https://github.com/Linqx) — success/failure checkmarks
- [Asunnya](https://github.com/Asunnya) — M9S–M11S, UWU P1–P3/Ultimate Annihilation, DSR P1–P4/P5/P6/P7, UCOB P1–P2

XIVMechSim leans heavily on other Dalamud plugins. Huge thanks to their authors!

XIVMechSim's zone changes are built on **Hyperborea**, the baseline for loading a solo duty arena. [Evernow](https://github.com/Evernow) improved that code and made it safer.

**FFXIV-RaidsRewritten** and **bossmod** were the initial inspiration, though neither is part of the codebase anymore.