[CmdletBinding()]
param(
    [switch]$RequireLinuxServerModule
)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
$projectPath = Join-Path $repoRoot 'game\LangHong'
$failures = [System.Collections.Generic.List[string]]::new()

function Get-RepoRelativePath {
    param([string]$FullPath)

    $normalizedRoot = $repoRoot.TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar
    $normalizedPath = [System.IO.Path]::GetFullPath($FullPath)
    if ($normalizedPath.StartsWith($normalizedRoot, [System.StringComparison]::OrdinalIgnoreCase)) {
        return $normalizedPath.Substring($normalizedRoot.Length)
    }

    return $normalizedPath
}

$requiredFiles = @(
    '.gitignore',
    '.gitattributes',
    'game/LangHong/ProjectSettings/ProjectVersion.txt',
    'game/LangHong/Packages/manifest.json',
    'contracts/README.md',
    'config/README.md',
    'config/schemas/asset-provenance.schema.json',
    'config/schemas/character-art-brief.schema.json',
    'config/schemas/art-asset-brief.schema.json',
    'config/schemas/art-asset-production-catalog.schema.json',
    'config/schemas/ai-art-tool-allowlist.schema.json',
    'config/schemas/realtime-benchmark-plan.schema.json',
    'config/schemas/release-manifest.schema.json'
    'config/schemas/narrative-dialogue-graph.schema.json'
    'config/art/ai-art-tool-allowlist.json'
    'content-source/README.md'
    'content-source/catalogs/phase0-vietnamization.asset-catalog.v1.json'
    'tools/content-pipeline/validate-art-records.ps1'
    'tools/content-pipeline/new-art-asset-workspace.ps1'
    'tools/content-pipeline/export-aseprite-source.ps1'
    'config/benchmarks/realtime-1v1-phase0.json'
    'tools/network-lab/validate-network-benchmark-plan.ps1'
    'config/narrative/phase0-prologue.v1.json'
    'tools/content-pipeline/validate-narrative-content.ps1'
    'tools/validation/validate-code-policy.ps1'
    'tools/validation/LangHong.GameplayProofs.StaticCompile.csproj'
)

foreach ($relativePath in $requiredFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $repoRoot $relativePath) -PathType Leaf)) {
        $failures.Add("Missing required foundation file: $relativePath")
    }
}

$projectVersionPath = Join-Path $projectPath 'ProjectSettings\ProjectVersion.txt'
if (Test-Path -LiteralPath $projectVersionPath) {
    $projectVersion = Get-Content -LiteralPath $projectVersionPath -Raw -Encoding UTF8
    if ($projectVersion -notmatch 'm_EditorVersion:\s+6000\.5\.7f1') {
        $failures.Add('Unity project must remain pinned to 6000.5.7f1 for the current migration validation gate.')
    }
}

$manifestPath = Join-Path $projectPath 'Packages\manifest.json'
if (Test-Path -LiteralPath $manifestPath) {
    try {
        $manifest = Get-Content -LiteralPath $manifestPath -Raw -Encoding UTF8 | ConvertFrom-Json
        $expectedPackages = [ordered]@{
            'com.unity.2d.animation' = '15.1.0'
            'com.unity.2d.psdimporter' = '14.0.3'
            'com.unity.2d.aseprite' = '5.0.3'
            'com.unity.2d.spriteshape' = '15.0.3'
            'com.unity.2d.tilemap.extras' = '8.0.3'
            'com.unity.addressables' = '2.9.1'
            'com.unity.render-pipelines.universal' = '17.5.0'
            'com.unity.inputsystem' = '1.20.0'
            'com.unity.test-framework' = '1.7.0'
            'com.unity.localization' = '1.5.12'
            'com.unity.modules.androidjni' = '1.0.0'
            'com.unity.ugui' = '2.5.0'
        }

        foreach ($entry in $expectedPackages.GetEnumerator()) {
            $actual = $manifest.dependencies.PSObject.Properties[$entry.Key].Value
            if ($actual -ne $entry.Value) {
                $failures.Add("Package pin mismatch: $($entry.Key) expected $($entry.Value), actual '$actual'")
            }
        }

        foreach ($forbiddenPackage in @('com.unity.visualscripting', 'com.unity.collab-proxy', 'com.unity.multiplayer.center')) {
            if ($null -ne $manifest.dependencies.PSObject.Properties[$forbiddenPackage]) {
                $failures.Add("Unnecessary baseline package must be removed: $forbiddenPackage")
            }
        }
    }
    catch {
        $failures.Add("Invalid Packages/manifest.json: $($_.Exception.Message)")
    }
}

$jsonRoots = @(
    (Join-Path $repoRoot 'config'),
    (Join-Path $repoRoot 'contracts'),
    (Join-Path $repoRoot 'content-source')
)
$jsonFiles = @(
    foreach ($root in $jsonRoots) {
        if (Test-Path -LiteralPath $root) {
            Get-ChildItem -LiteralPath $root -Recurse -Filter '*.json' -File
        }
    }
)

foreach ($file in $jsonFiles) {
    try {
        $null = Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    }
    catch {
        $relative = Get-RepoRelativePath -FullPath $file.FullName
        $failures.Add("Invalid JSON: $relative - $($_.Exception.Message)")
    }
}

$gitIgnorePath = Join-Path $repoRoot '.gitignore'
if (Test-Path -LiteralPath $gitIgnorePath) {
    $gitIgnore = Get-Content -LiteralPath $gitIgnorePath -Raw -Encoding UTF8
    foreach ($marker in @('[Ll]ibrary/', '[Tt]emp/', '[Uu]ser[Ss]ettings/', '.env', '*.keystore')) {
        if ($gitIgnore -notmatch [regex]::Escape($marker)) {
            $failures.Add(".gitignore missing required marker: $marker")
        }
    }
}

$gitAttributesPath = Join-Path $repoRoot '.gitattributes'
if (Test-Path -LiteralPath $gitAttributesPath) {
    $gitAttributes = Get-Content -LiteralPath $gitAttributesPath -Raw -Encoding UTF8
    foreach ($extension in @('*.psd', '*.psb', '*.aseprite', '*.wav')) {
        if ($gitAttributes -notmatch [regex]::Escape("$extension filter=lfs")) {
            $failures.Add(".gitattributes missing Git LFS rule: $extension")
        }
    }
}

$assemblyValidationSucceeded = & (Join-Path $PSScriptRoot 'validate-asmdef-dependencies.ps1') -ProjectPath $projectPath
if (-not $?) {
    $failures.Add('Assembly dependency validation failed.')
}
$assemblyValidationSucceeded | Write-Output

try {
    & (Join-Path $repoRoot 'tools\content-pipeline\validate-art-records.ps1') | Write-Output
}
catch {
    $failures.Add("Art record validation failed: $($_.Exception.Message)")
}

try {
    & (Join-Path $repoRoot 'tools\network-lab\validate-network-benchmark-plan.ps1') | Write-Output
}
catch {
    $failures.Add("Network benchmark plan validation failed: $($_.Exception.Message)")
}

try {
    & (Join-Path $repoRoot 'tools\content-pipeline\validate-narrative-content.ps1') |
        Write-Output
}
catch {
    $failures.Add("Narrative content validation failed: $($_.Exception.Message)")
}

try {
    & (Join-Path $PSScriptRoot 'validate-code-policy.ps1') | Write-Output
}
catch {
    $failures.Add("Code policy validation failed: $($_.Exception.Message)")
}

try {
    $staticCompileProject = Join-Path $PSScriptRoot 'LangHong.GameplayProofs.StaticCompile.csproj'
    & dotnet build $staticCompileProject --nologo --verbosity quiet | Write-Output
    if ($LASTEXITCODE -ne 0) {
        $failures.Add("Pure gameplay Domain static compile failed with exit code $LASTEXITCODE.")
    }
}
catch {
    $failures.Add("Pure gameplay Domain static compile could not run: $($_.Exception.Message)")
}

if ($RequireLinuxServerModule) {
    $editorRoot = 'C:\Program Files\Unity\Hub\Editor\6000.5.7f1\Editor'
    $playbackEngines = Join-Path $editorRoot 'Data\PlaybackEngines'
    $linuxModules = @(
        Get-ChildItem -LiteralPath $playbackEngines -Directory -ErrorAction SilentlyContinue |
            Where-Object { $_.Name -match 'Linux.*(Server|Standalone)' }
    )
    if ($linuxModules.Count -eq 0) {
        $failures.Add('Linux Dedicated Server Build Support is required but is not installed for Unity 6000.5.7f1.')
    }
}

Write-Output "JSON files checked: $($jsonFiles.Count)"

if ($failures.Count -gt 0) {
    Write-Output "Repository validation failed with $($failures.Count) issue(s):"
    foreach ($failure in $failures) {
        Write-Output " - $failure"
    }
    exit 1
}

Write-Output 'Repository validation passed.'
