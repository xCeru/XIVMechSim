$path = "D:\Games\FFXIV Mods\CustomPlugin\AsuMech-Upgraded\XIVMechSim\Scenarios\Top\TopConstants.cs"
$content = Get-Content $path -Raw -Encoding UTF8

# Fix 1: Add Pantokrator to BNpcBaseId
$old1 = "public const uint CosmoComet = 15727;         // 0x3D6F — P6 small comet`n    }"
$new1 = "public const uint CosmoComet = 15727;         // 0x3D6F — P6 small comet`n`n        // Pantokrator P1`n        public const uint OmegaP1Pantokrator = 15728;  // 0x3D70 — P1 Pantokrator boss`n        public const uint Helper = 9020;               // 0x233C — generic invisible helper (same as OmegaHelper)`n    }"
$content = $content -replace [regex]::Escape($old1), $new1

# Fix 2: Add Pantokrator to BNpcLayoutId
$old2 = "public const uint AlphaOmega = 0x91E4E6;`n    }"
$new2 = "public const uint AlphaOmega = 0x91E4E6;`n`n        // Pantokrator P1`n        public const uint OmegaP1Pantokrator = 0x91E4E7;`n    }"
$content = $content -replace [regex]::Escape($old2), $new2

# Fix 3: Add Pantokrator to BNpcNameId
$old3 = "public const uint CosmoComet = 12260;`n    }"
$new3 = "public const uint CosmoComet = 12260;`n`n        // Pantokrator P1`n        public const uint OmegaP1Pantokrator = 12261;`n        public const uint Helper = 7695;`n    }"
$content = $content -replace [regex]::Escape($old3), $new3

# Fix 4: Add Pantokrator ActionIds
$old4 = "public const uint MagicNumber = 31670;                      // 0x7BB6`n    }"
$new4 = "public const uint MagicNumber = 31670;                      // 0x7BB6`n`n        // Pantokrator P1`n        public const uint Pantokrator = 31507;                  // 0x7B0B — main cast`n        public const uint FlameThrower = 31501;                 // 0x7B0D`n        public const uint FlameThrowerRot = 32368;              // 0x7E70`n        public const uint BallisticImpact = 31500;              // 0x7B0C`n        public const uint DiffuseWaveCannonKyrios = 31504;      // 0x7B10`n        public const uint GuidedMissileKyrios = 31502;          // 0x7B0E`n        public const uint CondensedWaveCannonKyrios = 31503;    // 0x7B03`n        public const uint WaveCannonKyrios = 31505;             // 0x7B05`n        public const uint AtomicRay = 31480;                    // 0x7AF8 — enrage`n    }"
$content = $content -replace [regex]::Escape($old4), $new4

# Fix 5: Add Pantokrator StatusIds
$old5 = "public const ushort HWImmuneBlueRot = 3433;                 // 'performance debugger'`n    }"
$new5 = "public const ushort HWImmuneBlueRot = 3433;                 // 'performance debugger'`n`n        // Pantokrator P1 debuffs`n        // In Line assignments (applied at Pantokrator resolve +68.71s)`n        public const ushort PantokratorInLine1 = 3004;  // 0xBBC — First in Line (same as FirstInLine)`n        public const ushort PantokratorInLine2 = 3005;  // 0xBBD — Second in Line (same as SecondInLine)`n        public const ushort PantokratorInLine3 = 3006;  // 0xBBE — Third in Line (same as ThirdInLine)`n        public const ushort PantokratorInLine4 = 3451;  // 0xD7B — Fourth in Line (same as FourthInLine)`n`n        // Guided Missile Kyrios timers (applied with In Line, expire at different times)`n        public const ushort GuidedMissileKyrios12s = 3495;  // 0xDA7 — 12s timer (First in Line)`n        public const ushort GuidedMissileKyrios18s = 3496;  // 0xDA8 — 18s timer (Second in Line)`n        public const ushort GuidedMissileKyrios24s = 3497;  // 0xDA9 — 24s timer (Third in Line)`n        public const ushort GuidedMissileKyrios30s = 3498;  // 0xDAA — 30s timer (Fourth in Line)`n`n        // Condensed Wave Cannon Kyrios timers`n        public const ushort CondensedWaveCannonKyrios12s = 3507;  // 0xDB3 — 12s timer (Third in Line)`n        public const ushort CondensedWaveCannonKyrios18s = 3508;  // 0xDB4 — 18s timer (Fourth in Line)`n        public const ushort CondensedWaveCannonKyrios24s = 3509;  // 0xDB5 — 24s timer (First in Line)`n        public const ushort CondensedWaveCannonKyrios30s = 3510;  // 0xDB6 — 30s timer (Second in Line)`n    }"
$content = $content -replace [regex]::Escape($old5), $new5

# Fix 6: Add Pantokrator Geometry
$old6 = "public static readonly Vector3 LegsSideTargetR = new(-22f, 0f, -50f);`n    }"
$new6 = "public static readonly Vector3 LegsSideTargetR = new(-22f, 0f, -50f);`n`n        // Pantokrator P1 geometry`n        public const float FlameThrowerAngle = 60f * MathF.PI / 180f;  // 60° cone`n        public const float BallisticImpactRadius = 5f;`n    }"
$content = $content -replace [regex]::Escape($old6), $new6

Set-Content $path -Value $content -Encoding UTF8
Write-Host "All edits applied successfully!"