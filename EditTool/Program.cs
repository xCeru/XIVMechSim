using System;
using System.IO;
using System.Text.RegularExpressions;

string path = @"D:\Games\FFXIV Mods\CustomPlugin\AsuMech-Upgraded\XIVMechSim\Scenarios\Top\TopConstants.cs";
string content = File.ReadAllText(path);

// Add missing StatusIds: GuidedMissileKyrios and CondensedWaveCannonKyrios timers
// Insert after PantokratorInLine4 and before the closing brace of StatusId
content = Regex.Replace(content, 
    @"public const ushort PantokratorInLine4 = 3451;\s+// 0xD7B \u2014 Fourth in Line \(same as FourthInLine\)\n    }",
    "public const ushort PantokratorInLine4 = 3451;  // 0xD7B \u2014 Fourth in Line (same as FourthInLine)\n\n        // Guided Missile Kyrios timers (applied with In Line, expire at different times)\n        public const ushort GuidedMissileKyrios12s = 3495;  // 0xDA7 \u2014 12s timer (First in Line)\n        public const ushort GuidedMissileKyrios18s = 3496;  // 0xDA8 \u2014 18s timer (Second in Line)\n        public const ushort GuidedMissileKyrios24s = 3497;  // 0xDA9 \u2014 24s timer (Third in Line)\n        public const ushort GuidedMissileKyrios30s = 3498;  // 0xDAA \u2014 30s timer (Fourth in Line)\n\n        // Condensed Wave Cannon Kyrios timers\n        public const ushort CondensedWaveCannonKyrios12s = 3507;  // 0xDB3 \u2014 12s timer (Third in Line)\n        public const ushort CondensedWaveCannonKyrios18s = 3508;  // 0xDB4 \u2014 18s timer (Fourth in Line)\n        public const ushort CondensedWaveCannonKyrios24s = 3509;  // 0xDB5 \u2014 24s timer (First in Line)\n        public const ushort CondensedWaveCannonKyrios30s = 3510;  // 0xDB6 \u2014 30s timer (Second in Line)\n    }");

File.WriteAllText(path, content);
Console.WriteLine("StatusIds added successfully!");