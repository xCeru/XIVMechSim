$files = Get-ChildItem -Recurse -Filter "*.cs" -File | Where-Object { $_.FullName -notmatch "(bin|obj)" }
foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw -Encoding UTF8
    $newContent = $content
    $newContent = $newContent -replace "Â·", "·"
    $newContent = $newContent -replace "Ã—", "×"
    $newContent = $newContent -replace "â†'", "↑"
    $newContent = $newContent -replace "â†"", "↓"
    if ($content -ne $newContent) {
        Set-Content -Path $file.FullName -Value $newContent -Encoding UTF8
    }
}