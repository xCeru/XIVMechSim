using System;
using System.IO;
using System.Text.RegularExpressions;

string path = @"D:\Games\FFXIV Mods\CustomPlugin\AsuMech-Upgraded\XIVMechSim\Scenarios\Top\TopConstants.cs";
string content = File.ReadAllText(path);

// Fix 1: Add Pantokrator to BNpcBaseId
content = Regex.Replace(content, 
    @"public const uint CosmoComet = 15727;\s+// 0x3D6F [^\n]*\n    }",
    "public const uint CosmoComet = 15727;         // 0x3D6F \u2014 P6 small comet\n\n        // Pantokrator P1\n        public const uint OmegaP1Pantokrator = 15728;  // 0x3D70 \u2014 P1 Pantokrator boss\n        public const uint Helper = 9020;               // 0x233C \u2014 generic invisible helper (same as OmegaHelper)\n    }");

// Fix 2: Add Pantokrator to BNpcLayoutId
content = Regex.Replace(content, 
    @"public const uint AlphaOmega = 0x91E4E6;\n    }",
    "public const uint AlphaOmega = 0x91E4E6;\n\n        // Pantokrator P1\n        public const uint OmegaP1Pantokrator = 0x91E4E7;\n    }");

// Fix 3: Add Pantokrator to BNpcNameId
content = Regex.Replace(content, 
    @"public const uint CosmoComet = 12260;\n    }",
    "public const uint CosmoComet = 12260;\n\n        // Pantokrator P1\n        public const uint OmegaP1Pantokrator = 12261;\n        public const uint Helper = 7695;\n    }");

// Fix 4: Add Pantokrator ActionIds
content = Regex.Replace(content, 
    @"public const uint MagicNumber = 31670;\s+// 0x7BB6\n    }",
    "public const uint MagicNumber = 31670;                      // 0x7BB6\n\n        // Pantokrator P1\n        public const uint Pantokrator = 31507;                  // 0x7B0B \u2014 main cast\n        public const uint FlameThrower = 31501;                 // 0x7B0D\n        public const uint FlameThrowerRot = 32368;              // 0x7E70\n        public const uint BallisticImpact = 31500;              // 0x7B0C\n        public const uint DiffuseWaveCannonKyrios = 31504;      // 0x7B10\n        public const uint GuidedMissileKyrios = 31502;          // 0x7B0E\n        public const uint CondensedWaveCannonKyrios = 31503;    // 0x7B03\n        public const uint WaveCannonKyrios = 31505;             // 0x7B05\n        public const uint AtomicRay = 31480;                    // 0x7AF8 \u2014 enrage\n    }");

// Fix 5: Add Pantokrator StatusIds
content = Regex.Replace(content, 
    @"public const ushort HWImmuneBlueRot = 3433;\s+// 'performance debugger'\n    }",
    "public const ushort HWImmuneBlueRot = 3433;                 // 'performance debugger'\n\n        // Pantokrator P1 debuffs\n        // In Line assignments (applied at Pantokrator resolve +68.71s)\n        public const ushort PantokratorInLine1 = 3004;  // 0xBBC \u2014 First in Line (same as FirstInLine)\n        public const ushort PantokratorInLine2 = 3005;  // 0xBBD \u2014 Second in Line (same as SecondInLine)\n        public const ushort PantokratorInLine3 = 3006;  // 0xBBE \u2014 Third in Line (same as ThirdInLine)\n        public const ushort PantokratorInLine4 = 3451;  // 0xD7B \u2014 Fourth in Line (same as FourthInLine)\n\n        // Guided Missile Kyrios timers (applied with In Line, expire at different times)\n        public const ushort GuidedMissileKyrios12s = 3495;  // 0xDA7 \u2014 12s timer (First in Line)\n        public const ushort GuidedMissileKyrios18s = 3496;  // 0xDA8 \u2014 18s timer (Second in Line)\n        public const ushort GuidedMissileKyrios24s = 3497;  // 0xDA9 \u2014 24s timer (Third in Line)\n        public const ushort GuidedMissileKyrios30s = 3498;  // 0xDAA \u2014 30s timer (Fourth in Line)\n\n        // Condensed Wave Cannon Kyrios timers\n        public const ushort CondensedWaveCannonKyrios12s = 3507;  // 0xDB3 \u2014 12s timer (Third in Line)\n        public const ushort CondensedWaveCannonKyrios18s = 3508;  // 0xDB4 \u2014 18s timer (Fourth in Line)\n        public const ushort CondensedWaveCannonKyrios24s = 3509;  // 0xDB5 \u2014 24s timer (First in Line)\n        public const ushort CondensedWaveCannonKyrios30s = 3510;  // 0xDB6 \u2014 30s timer (Second in Line)\n    }");

// Fix 6: Add Pantokrator Geometry
content = Regex.Replace(content, 
    @"public static readonly Vector3 LegsSideTargetR = new\(-22f, 0f, -50f\);\n    }",
    "public static readonly Vector3 LegsSideTargetR = new(-22f, 0f, -50f);\n\n        // Pantokrator P1 geometry\n        public const float FlameThrowerAngle = 60f * MathF.PI / 180f;  // 60\u00b0 cone\n        public const float BallisticImpactRadius = 5f;\n    }");

File.WriteAllText(path, content);
Console.WriteLine("All edits applied successfully!");