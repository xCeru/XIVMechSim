$files = Get-ChildItem -Recurse -Filter "*.cs" -File | Where-Object { $_.FullName -notmatch "(bin|obj)" }
foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw -Encoding UTF8
    $newContent = $content
    $newContent = $newContent -replace "â€", "—"
    $newContent = $newContent -replace "â†—", "→"
    $newContent = $newContent -replace "â†'", "↑"
    $newContent = $newContent -replace 'â†"', "↓"
    $newContent = $newContent -replace "â€¢", "•"
    $newContent = $newContent -replace "â€"", "–"
    $newContent = $newContent -replace "â€™", "'"
    $newContent = $newContent -replace "â€˜", "'"
    $newContent = $newContent -replace "â€œ", '"'
    $newContent = $newContent -replace 'â€`', '"'
    $newContent = $newContent -replace "Ã—", "×"
    $newContent = $newContent -replace "Â·", "·"
    $newContent = $newContent -replace "â€‚", ","
    $newContent = $newContent -replace "â€º", "›"
    $newContent = $newContent -replace "â€¹", "‹"
    $newContent = $newContent -replace "â€\?", "..."
    $newContent = $newContent -replace "â€¦", "..."
    $newContent = $newContent -replace "â€ ", " "
    if ($content -ne $newContent) {
        Set-Content -Path $file.FullName -Value $newContent -Encoding UTF8
        Write-Host "Fixed: $($file.FullName)"
    }
}