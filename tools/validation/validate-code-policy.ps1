[CmdletBinding()]
param(
    [string]$ProjectSourceRoot
)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
if ([string]::IsNullOrWhiteSpace($ProjectSourceRoot)) {
    $ProjectSourceRoot = Join-Path $repoRoot 'game\LangHong\Assets\_Project'
}
else {
    $ProjectSourceRoot = [System.IO.Path]::GetFullPath($ProjectSourceRoot)
}

$failures = [System.Collections.Generic.List[string]]::new()

function Get-RelativePath {
    param([string]$FullPath)

    $prefix = $repoRoot.TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar
    $normalized = [System.IO.Path]::GetFullPath($FullPath)
    if ($normalized.StartsWith($prefix, [System.StringComparison]::OrdinalIgnoreCase)) {
        return $normalized.Substring($prefix.Length)
    }

    return $normalized
}

function Test-Patterns {
    param(
        [System.IO.FileInfo[]]$Files,
        [System.Collections.IDictionary]$Patterns,
        [string]$PolicyLabel
    )

    foreach ($file in $Files) {
        $source = Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8
        foreach ($entry in $Patterns.GetEnumerator()) {
            if ($source -match $entry.Key) {
                $failures.Add(
                    "$(Get-RelativePath $file.FullName): $PolicyLabel forbids $($entry.Value).")
            }
        }
    }
}

if (-not (Test-Path -LiteralPath $ProjectSourceRoot -PathType Container)) {
    throw "Project source root does not exist: $ProjectSourceRoot"
}

$sourceFiles = @(Get-ChildItem -LiteralPath $ProjectSourceRoot -Recurse -Filter '*.cs' -File)
$domainFiles = @($sourceFiles | Where-Object {
        $_.FullName -match '[\\/]Domain[\\/]'
    })
$runtimeFiles = @($sourceFiles | Where-Object {
        $_.FullName -notmatch '[\\/]Editor[\\/]'
    })
$nonPresentationFiles = @($sourceFiles | Where-Object {
        $_.FullName -notmatch '[\\/]Presentation[\\/]'
    })

$domainForbidden = [ordered]@{
    '(?m)^\s*using\s+UnityEngine\s*;' = 'UnityEngine imports in Domain'
    '\bUnityEngine\.' = 'UnityEngine types in Domain'
    '\bMonoBehaviour\b' = 'MonoBehaviour in Domain'
    '(?m)^\s*using\s+System\.(?:IO|Net)(?:\.|\s*;)' = 'filesystem/network I/O imports in Domain'
    '\b(?:PlayFab|FishNet|Photon|Fusion)\b' = 'vendor SDK references in Domain'
    '\bRandom\.Range\s*\(' = 'ambient Unity random in Domain'
    '\bTime\.(?:time|deltaTime|fixedDeltaTime|realtimeSinceStartup)\b' = 'ambient Unity time in Domain'
}
Test-Patterns -Files $domainFiles -Patterns $domainForbidden -PolicyLabel 'Domain dependency policy'

$runtimeForbidden = [ordered]@{
    '\bGameObject\.Find\s*\(' = 'GameObject.Find wiring'
    '\bResources\.Load(?:<[^>]+>)?\s*\(' = 'string-driven Resources.Load'
    '\bDateTime(?:Offset)?\.Now\b' = 'local ambient clock access'
    '\bclass\s+[A-Za-z_][A-Za-z0-9_]*Manager\b' = 'new catch-all Manager classes'
}
Test-Patterns -Files $runtimeFiles -Patterns $runtimeForbidden -PolicyLabel 'Runtime code policy'

$presentationVendorForbidden = [ordered]@{
    '(?m)^\s*using\s+DG\.Tweening\s*;' = 'DOTween imports outside Presentation'
    '\bDG\.Tweening\.' = 'DOTween types outside Presentation'
}
Test-Patterns -Files $nonPresentationFiles -Patterns $presentationVendorForbidden -PolicyLabel 'Presentation vendor boundary'

$sidecarRoots = @(
    (Join-Path $ProjectSourceRoot 'Modules'),
    (Join-Path $ProjectSourceRoot 'Tests')
)
$sidecarCandidates = @(
    foreach ($root in $sidecarRoots) {
        if (Test-Path -LiteralPath $root -PathType Container) {
            Get-ChildItem -LiteralPath $root -Recurse -File |
                Where-Object { $_.Extension -in @('.cs', '.asmdef', '.md') }
        }
    }
)
foreach ($file in $sidecarCandidates) {
    if (-not (Test-Path -LiteralPath ($file.FullName + '.meta') -PathType Leaf)) {
        $failures.Add("$(Get-RelativePath $file.FullName): missing Unity .meta sidecar.")
    }
}

Write-Output "Code policy source/domain/non-presentation files checked: $($sourceFiles.Count)/$($domainFiles.Count)/$($nonPresentationFiles.Count)"
Write-Output "Unity sidecars checked: $($sidecarCandidates.Count)"

if ($failures.Count -gt 0) {
    Write-Output "Code policy validation failed with $($failures.Count) issue(s):"
    foreach ($failure in $failures) {
        Write-Output " - $failure"
    }

    exit 1
}

Write-Output 'Code policy validation passed.'
