$content = Get-Content "D:\Games\FFXIV Mods\CustomPlugin\AsuMech-Upgraded\XIVMechSim\Scenarios\Top\TopConstants.cs" -Raw -Encoding UTF8

$oldContent = @"
        public const uint OmegaHelper = 9020;         // 0x233C — generic invisible helper used by all phases
        public const uint OmegaBeetle = 15708;        // 0x3D5C — P1 boss
        public const uint OmegaFinal = 15717;         // 0x3D65 — P3 boss
        public const uint CosmoMeteor = 15726;        // 0x3D6E — P6 big meteor
        public const uint CosmoComet = 15727;         // 0x3D6F — P6 small comet
    }"

$newContent = @"
        public const uint OmegaHelper = 9020;         // 0x233C — generic invisible helper used by all phases
        public const uint OmegaBeetle = 15708;        // 0x3D5C — P1 boss
        public const uint OmegaFinal = 15717;         // 0x3D65 — P3 boss
        public const uint CosmoMeteor = 15726;        // 0x3D6E — P6 big meteor
        public const uint CosmoComet = 15727;         // 0x3D6F — P6 small comet

        // Pantokrator P1
        public const uint OmegaP1Pantokrator = 15728;  // 0x3D70 — P1 Pantokrator boss
        public const uint Helper = 9020;               // 0x233C — generic invisible helper (same as OmegaHelper)
    }"

$newContent = $content -replace [regex]::Escape($oldContent), $newContent

Set-Content "D:\Games\FFXIV Mods\CustomPlugin\AsuMech-Upgraded\XIVMechSim\Scenarios\Top\TopConstants.cs" -Value $newContent -Encoding UTF8
Write-Host "Updated BNpcBaseId"