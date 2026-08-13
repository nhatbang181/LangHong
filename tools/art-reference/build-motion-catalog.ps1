[CmdletBinding()]
param(
    [string]$LibraryRoot = (Join-Path $PSScriptRoot '..\..\references\art-ai\motion-library')
)

$ErrorActionPreference = 'Stop'
$library = (Resolve-Path -LiteralPath $LibraryRoot).Path
$catalog = Join-Path $library 'catalog'
$batchCatalog = Join-Path $catalog 'batches'
New-Item -ItemType Directory -Force -Path $batchCatalog | Out-Null

$annotationsById = @{}
$annotationsRoot = Join-Path $catalog 'annotations'
if (Test-Path -LiteralPath $annotationsRoot) {
    foreach ($annotationFile in (Get-ChildItem -LiteralPath $annotationsRoot -File -Filter '*.json' | Sort-Object Name)) {
        $annotationSet = Get-Content -LiteralPath $annotationFile.FullName -Raw -Encoding utf8 | ConvertFrom-Json
        foreach ($annotation in @($annotationSet.entries)) {
            if ($annotationsById.ContainsKey($annotation.id)) { throw "Duplicate annotation id: $($annotation.id)" }
            $annotationsById[$annotation.id] = $annotation
        }
    }
}

Add-Type -AssemblyName System.Drawing

function New-StableId([string]$batch, [string]$relativeWithinBatch) {
    $slug = ($relativeWithinBatch.ToLowerInvariant() -replace '\.png$', '' -replace '[^a-z0-9]+', '-').Trim('-')
    return "motionref.$batch.$slug"
}

function Get-RelativePath([string]$root, [string]$fullPath) {
    $rootPrefix = $root.TrimEnd('\', '/') + [IO.Path]::DirectorySeparatorChar
    if (-not $fullPath.StartsWith($rootPrefix, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Path '$fullPath' is outside root '$root'."
    }
    return $fullPath.Substring($rootPrefix.Length)
}

$all = [System.Collections.Generic.List[object]]::new()
$batches = Get-ChildItem -LiteralPath $library -Directory |
    Where-Object { $_.Name -like 'user-batch-*' } |
    Sort-Object Name

foreach ($batch in $batches) {
    $manifestPath = Join-Path $batchCatalog ($batch.Name + '.json')
    $previousByPath = @{}
    if (Test-Path -LiteralPath $manifestPath) {
        $previous = Get-Content -LiteralPath $manifestPath -Raw -Encoding utf8 | ConvertFrom-Json
        foreach ($entry in $previous.entries) { $previousByPath[$entry.relativePath] = $entry }
    }

    $entries = [System.Collections.Generic.List[object]]::new()
    foreach ($file in (Get-ChildItem -LiteralPath $batch.FullName -Recurse -File -Filter '*.png' | Sort-Object FullName)) {
        $relative = (Get-RelativePath $library $file.FullName).Replace('\', '/')
        $relativeWithinBatch = (Get-RelativePath $batch.FullName $file.FullName).Replace('\', '/')
        $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
        $image = [Drawing.Image]::FromFile($file.FullName)
        try { $width = $image.Width; $height = $image.Height } finally { $image.Dispose() }
        $old = $previousByPath[$relative]

        $entry = [ordered]@{
            schemaVersion = 1
            id = if ($old.id) { $old.id } else { New-StableId $batch.Name $relativeWithinBatch }
            relativePath = $relative
            sha256 = $hash
            dimensions = [ordered]@{ width = $width; height = $height }
            duplicateOf = $null
            reviewStatus = if ($old.reviewStatus) { $old.reviewStatus } else { 'unreviewed' }
            subjectTypes = @($old.subjectTypes | Where-Object { $null -ne $_ })
            views = @($old.views | Where-Object { $null -ne $_ })
            actions = @($old.actions | Where-Object { $null -ne $_ })
            props = @($old.props | Where-Object { $null -ne $_ })
            mechanics = @($old.mechanics | Where-Object { $null -ne $_ })
            usefulFor = @($old.usefulFor | Where-Object { $null -ne $_ })
            limitations = @($old.limitations | Where-Object { $null -ne $_ })
            notes = if ($old.notes) { $old.notes } else { '' }
            rights = if ($old.rights) { $old.rights } else { [ordered]@{
                classification = 'user_supplied_reference_unverified'
                allowedRoles = @('analysis_only')
                visualConditioningAllowed = $false
                runtimeEligible = $false
            }}
            identityAuthority = $false
            styleAuthority = $false
        }
        if ($annotationsById.ContainsKey($entry.id)) {
            $annotation = $annotationsById[$entry.id]
            foreach ($field in @('reviewStatus', 'subjectTypes', 'views', 'actions', 'props', 'mechanics', 'usefulFor', 'limitations', 'notes')) {
                if ($annotation.PSObject.Properties.Name -contains $field) { $entry[$field] = $annotation.$field }
            }
        }
        $entries.Add([pscustomobject]$entry)
    }

    $manifest = [ordered]@{
        schemaVersion = 1
        batchId = $batch.Name
        generatedAt = (Get-Date).ToUniversalTime().ToString('o')
        entries = $entries
    }
    $manifest | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $manifestPath -Encoding utf8
    foreach ($entry in $entries) { $all.Add($entry) }
}

$canonicalByHash = @{}
foreach ($entry in ($all | Sort-Object relativePath)) {
    if ($canonicalByHash.ContainsKey($entry.sha256)) {
        $entry.duplicateOf = $canonicalByHash[$entry.sha256]
    } else {
        $canonicalByHash[$entry.sha256] = $entry.id
    }
}

# Rewrite batch manifests after global duplicate resolution.
foreach ($batch in $batches) {
    $manifestPath = Join-Path $batchCatalog ($batch.Name + '.json')
    $manifest = Get-Content -LiteralPath $manifestPath -Raw -Encoding utf8 | ConvertFrom-Json
    $manifest.entries = @($all | Where-Object { $_.relativePath.StartsWith($batch.Name + '/') })
    $manifest | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $manifestPath -Encoding utf8
}

$jsonlPath = Join-Path $catalog 'catalog.generated.jsonl'
$lines = foreach ($entry in ($all | Sort-Object id)) { $entry | ConvertTo-Json -Depth 10 -Compress }
$lines | Set-Content -LiteralPath $jsonlPath -Encoding utf8

$duplicates = @($all | Where-Object duplicateOf | ForEach-Object {
    [ordered]@{ id = $_.id; relativePath = $_.relativePath; duplicateOf = $_.duplicateOf }
})
$duplicateReport = [ordered]@{
    schemaVersion = 1
    generatedAt = (Get-Date).ToUniversalTime().ToString('o')
    duplicateCount = $duplicates.Count
    duplicates = $duplicates
}
$duplicateReport | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $catalog 'duplicate-report.generated.json') -Encoding utf8

$summary = [ordered]@{
    schemaVersion = 1
    generatedAt = (Get-Date).ToUniversalTime().ToString('o')
    imageCount = $all.Count
    canonicalImageCount = @($all | Where-Object { -not $_.duplicateOf }).Count
    duplicateCount = $duplicates.Count
    reviewedCount = @($all | Where-Object reviewStatus -eq 'reviewed').Count
    unreviewedCount = @($all | Where-Object reviewStatus -eq 'unreviewed').Count
}
$summary | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $catalog 'catalog-summary.generated.json') -Encoding utf8
$summary | ConvertTo-Json -Depth 4
