[CmdletBinding()]
param(
    [string]$LibraryRoot = (Join-Path $PSScriptRoot '..\..\references\art-ai\motion-library')
)

$ErrorActionPreference = 'Stop'
$library = (Resolve-Path -LiteralPath $LibraryRoot).Path
$catalogPath = Join-Path $library 'catalog\catalog.generated.jsonl'
if (-not (Test-Path -LiteralPath $catalogPath)) { throw "Catalog not built: $catalogPath" }

$entries = @(Get-Content -LiteralPath $catalogPath -Encoding utf8 | Where-Object { $_.Trim() } | ForEach-Object { $_ | ConvertFrom-Json })
$errors = [System.Collections.Generic.List[string]]::new()
$seenIds = @{}
$seenPaths = @{}

foreach ($entry in $entries) {
    foreach ($field in @('id', 'relativePath', 'sha256', 'reviewStatus', 'rights')) {
        if ($null -eq $entry.$field -or $entry.$field -eq '') { $errors.Add("$($entry.id): missing $field") }
    }
    if ($entry.sha256 -notmatch '^[a-f0-9]{64}$') { $errors.Add("$($entry.id): invalid sha256") }
    if ($seenIds.ContainsKey($entry.id)) { $errors.Add("duplicate id: $($entry.id)") } else { $seenIds[$entry.id] = $true }
    if ($seenPaths.ContainsKey($entry.relativePath)) { $errors.Add("duplicate path: $($entry.relativePath)") } else { $seenPaths[$entry.relativePath] = $true }
    $sourcePath = Join-Path $library ($entry.relativePath.Replace('/', '\'))
    if (-not (Test-Path -LiteralPath $sourcePath)) { $errors.Add("$($entry.id): missing source $($entry.relativePath)") }
    if ($entry.identityAuthority -ne $false) { $errors.Add("$($entry.id): external ref cannot be identity authority") }
    if ($entry.styleAuthority -ne $false) { $errors.Add("$($entry.id): external ref cannot be style authority") }
    if ($entry.rights.runtimeEligible -ne $false) { $errors.Add("$($entry.id): raw reference cannot be runtime eligible") }
    if (@('unreviewed', 'reviewed', 'rejected') -notcontains $entry.reviewStatus) { $errors.Add("$($entry.id): invalid reviewStatus") }
}

if ($errors.Count -gt 0) {
    $errors | ForEach-Object { Write-Error $_ }
    throw "Motion catalog validation failed with $($errors.Count) error(s)."
}

[ordered]@{
    result = 'PASS'
    entriesChecked = $entries.Count
    uniqueIds = $seenIds.Count
    sourceFilesPresent = $seenPaths.Count
} | ConvertTo-Json
