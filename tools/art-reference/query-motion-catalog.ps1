[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$QueryPath,
    [string]$LibraryRoot = (Join-Path $PSScriptRoot '..\..\references\art-ai\motion-library'),
    [string]$OutputPath
)

$ErrorActionPreference = 'Stop'
$library = (Resolve-Path -LiteralPath $LibraryRoot).Path
$catalogPath = Join-Path $library 'catalog\catalog.generated.jsonl'
if (-not (Test-Path -LiteralPath $catalogPath)) { throw "Catalog not built: $catalogPath" }
$query = Get-Content -LiteralPath $QueryPath -Raw -Encoding utf8 | ConvertFrom-Json
$entries = @(Get-Content -LiteralPath $catalogPath -Encoding utf8 | Where-Object { $_.Trim() } | ForEach-Object { $_ | ConvertFrom-Json })
$hardNames = @($query.hardConstraints.PSObject.Properties.Name)

function Get-FieldValue($object, [string]$path) {
    $value = $object
    foreach ($segment in $path.Split('.')) {
        if ($null -eq $value) { return $null }
        $value = $value.$segment
    }
    return $value
}

function Test-FieldMatch($entry, [string]$field, $expected) {
    $actual = @(Get-FieldValue $entry $field)
    $wanted = @($expected)
    if ($actual.Count -eq 0 -or $wanted.Count -eq 0) { return $false }
    return @($actual | Where-Object { $wanted -contains $_ }).Count -gt 0
}

function Get-CandidateResult($entry, [string[]]$requiredFields) {
    $matched = [System.Collections.Generic.List[string]]::new()
    $missing = [System.Collections.Generic.List[string]]::new()
    foreach ($field in $hardNames) {
        if (Test-FieldMatch $entry $field $query.hardConstraints.$field) { $matched.Add($field) }
        else { $missing.Add($field) }
    }
    $eligible = @($requiredFields | Where-Object { $missing -contains $_ }).Count -eq 0
    $softScore = 0.0
    foreach ($preference in @($query.softPreferences)) {
        if (Test-FieldMatch $entry $preference.field $preference.values) { $softScore += [double]$preference.weight }
    }
    [pscustomobject][ordered]@{
        id = $entry.id
        relativePath = $entry.relativePath
        eligibleForSelection = $eligible -and -not $entry.duplicateOf
        matchedCriteria = @($matched)
        missingCriteria = @($missing)
        matchedHardCount = $matched.Count
        requiredHardCount = $requiredFields.Count
        softScore = $softScore
        allowedRoles = @($entry.rights.allowedRoles)
        reviewStatus = $entry.reviewStatus
        limitations = @($entry.limitations)
    }
}

$stages = [System.Collections.Generic.List[object]]::new()
$stages.Add([pscustomobject]@{ name = 'exact'; requiredFields = $hardNames; reason = 'All hard constraints are required.' })
foreach ($fallback in @($query.fallbackSteps)) {
    $required = @($fallback.requiredFields)
    $unknown = @($required | Where-Object { $hardNames -notcontains $_ })
    if ($unknown.Count -gt 0) { throw "Fallback '$($fallback.name)' references unknown hard fields: $($unknown -join ', ')" }
    if ($required.Count -eq 0) { throw "Fallback '$($fallback.name)' cannot remove every hard constraint." }
    $stages.Add([pscustomobject]@{ name = $fallback.name; requiredFields = $required; reason = $fallback.reason })
}

$chosenStage = $null
$candidates = @()
foreach ($stage in $stages) {
    $stageCandidates = @($entries | ForEach-Object { Get-CandidateResult $_ $stage.requiredFields } |
        Where-Object eligibleForSelection |
        Sort-Object @{Expression='softScore';Descending=$true}, @{Expression='matchedHardCount';Descending=$true}, id)
    if ($stageCandidates.Count -gt 0) {
        $chosenStage = $stage
        $candidates = @($stageCandidates | Select-Object -First ([int]$query.maxCandidates))
        break
    }
}

if ($chosenStage) {
    $result = [ordered]@{
        schemaVersion = 1
        queryId = $query.queryId
        decision = 'REVIEW_REQUIRED'
        autoSelected = $false
        fallbackStage = $chosenStage.name
        fallbackReason = $chosenStage.reason
        requiredFields = @($chosenStage.requiredFields)
        candidates = $candidates
        discoveryCandidates = @()
    }
} else {
    $discovery = @($entries | ForEach-Object { Get-CandidateResult $_ $hardNames } |
        Where-Object { $_.matchedHardCount -gt 0 } |
        Sort-Object @{Expression='matchedHardCount';Descending=$true}, @{Expression='softScore';Descending=$true}, id |
        Select-Object -First ([int]$query.maxCandidates))
    foreach ($candidate in $discovery) { $candidate.eligibleForSelection = $false }
    $result = [ordered]@{
        schemaVersion = 1
        queryId = $query.queryId
        decision = 'NO_MATCH'
        autoSelected = $false
        fallbackStage = $null
        fallbackReason = 'No candidate satisfies the exact constraints or any explicitly declared fallback step.'
        requiredFields = @()
        candidates = @()
        discoveryCandidates = $discovery
    }
}

$json = $result | ConvertTo-Json -Depth 10
if ($OutputPath) { $json | Set-Content -LiteralPath $OutputPath -Encoding utf8 }
$json
