[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter(Mandatory = $true)]
    [string]$AsepritePath,

    [Parameter(Mandatory = $true)]
    [string]$SourcePath,

    [Parameter(Mandatory = $true)]
    [string]$OutputDirectory,

    [ValidatePattern('^r[0-9]{3}$')]
    [string]$ExportRevision = 'r001'
)

$ErrorActionPreference = 'Stop'
$resolvedAsepritePath = [System.IO.Path]::GetFullPath($AsepritePath)
$resolvedSourcePath = [System.IO.Path]::GetFullPath($SourcePath)
$resolvedOutputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory)

if (-not (Test-Path -LiteralPath $resolvedAsepritePath -PathType Leaf)) {
    throw "Aseprite executable not found: $resolvedAsepritePath"
}

if (-not (Test-Path -LiteralPath $resolvedSourcePath -PathType Leaf)) {
    throw "Aseprite source not found: $resolvedSourcePath"
}

$extension = [System.IO.Path]::GetExtension($resolvedSourcePath).ToLowerInvariant()
if ($extension -notin @('.ase', '.aseprite')) {
    throw "Source must be .ase or .aseprite, got '$extension'."
}

$sourceStem = [System.IO.Path]::GetFileNameWithoutExtension($resolvedSourcePath)
if ($sourceStem -notmatch '^[a-z0-9]+(?:_[a-z0-9]+)+_v[0-9]{3}$') {
    throw "Source file stem must follow the catalog convention, got '$sourceStem'."
}

$sheetPath = Join-Path $resolvedOutputDirectory "$sourceStem`__$ExportRevision.png"
$dataPath = Join-Path $resolvedOutputDirectory "$sourceStem`__$ExportRevision.json"
$manifestPath = Join-Path $resolvedOutputDirectory "$sourceStem`__$ExportRevision.export.json"

if ($PSCmdlet.ShouldProcess($resolvedSourcePath, "Export deterministic PNG/JSON revision $ExportRevision")) {
    New-Item -ItemType Directory -Path $resolvedOutputDirectory -Force | Out-Null

    $arguments = @(
        '--batch',
        '--all-layers',
        '--list-tags',
        '--list-slices',
        $resolvedSourcePath,
        '--sheet', $sheetPath,
        '--data', $dataPath,
        '--format', 'json-array',
        '--sheet-type', 'packed',
        '--border-padding', '1',
        '--shape-padding', '2',
        '--extrude'
    )

    & $resolvedAsepritePath @arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Aseprite export failed with exit code $LASTEXITCODE."
    }

    foreach ($expectedPath in @($sheetPath, $dataPath)) {
        if (-not (Test-Path -LiteralPath $expectedPath -PathType Leaf)) {
            throw "Aseprite reported success but expected export is missing: $expectedPath"
        }
    }

    $manifest = [ordered]@{
        schemaVersion = 1
        source = $resolvedSourcePath
        sourceSha256 = "sha256:$((Get-FileHash -LiteralPath $resolvedSourcePath -Algorithm SHA256).Hash.ToLowerInvariant())"
        sheet = $sheetPath
        sheetSha256 = "sha256:$((Get-FileHash -LiteralPath $sheetPath -Algorithm SHA256).Hash.ToLowerInvariant())"
        data = $dataPath
        dataSha256 = "sha256:$((Get-FileHash -LiteralPath $dataPath -Algorithm SHA256).Hash.ToLowerInvariant())"
        exportRevision = $ExportRevision
        exportedAtUtc = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ')
        asepriteVersion = (& $resolvedAsepritePath --version | Select-Object -First 1)
        commandProfile = 'png_json_array_packed_border1_shape2_extrude'
        runtimeEligible = $false
    }

    $manifest | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $manifestPath -Encoding UTF8
    Write-Output "Aseprite sheet: $sheetPath"
    Write-Output "Aseprite metadata: $dataPath"
    Write-Output "Export manifest: $manifestPath"
    Write-Output 'runtimeEligible=false until human art/technical/rights and Unity import gates pass.'
}
