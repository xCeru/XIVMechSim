$files = Get-ChildItem -Recurse -Filter "*.cs" -File | Where-Object { $_.FullName -notmatch "(bin|obj)" }
foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw -Encoding UTF8
    $newContent = $content
    # Replace AsuMech with XIVMechSim (case sensitive)
    $newContent = $newContent -replace "AsuMech", "XIVMechSim"
    # Replace AnoMech with XIVMechSim (case sensitive)
    $newContent = $newContent -replace "AnoMech", "XIVMechSim"
    # Replace "Asu " with "XIVMechSim " (for phrases like "AsuMech" that became "XIVMechSim")
    # But be careful not to break "Asu" in other contexts
    if ($content -ne $newContent) {
        Set-Content -Path $file.FullName -Value $newContent -Encoding UTF8
        Write-Host "Fixed: $($file.FullName)"
    }
}