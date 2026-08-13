[CmdletBinding()]
param(
    [string]$EditorPath = 'C:\Program Files\Unity\Hub\Editor\6000.5.7f1\Editor\Unity.exe',
    [string]$ProjectPath,
    [string]$ArtifactsPath
)

$ErrorActionPreference = 'Stop'

if ([string]::IsNullOrWhiteSpace($ProjectPath)) {
    $ProjectPath = Join-Path $PSScriptRoot '..\..\game\LangHong'
}

if ([string]::IsNullOrWhiteSpace($ArtifactsPath)) {
    $ArtifactsPath = Join-Path $PSScriptRoot '..\..\artifacts\unity-validation'
}

$resolvedProjectPath = [System.IO.Path]::GetFullPath($ProjectPath)
$resolvedArtifactsPath = [System.IO.Path]::GetFullPath($ArtifactsPath)

if (-not (Test-Path -LiteralPath $EditorPath -PathType Leaf)) {
    throw "Unity Editor not found: $EditorPath"
}

New-Item -ItemType Directory -Path $resolvedArtifactsPath -Force | Out-Null
$logPath = Join-Path $resolvedArtifactsPath 'editmode-tests.log'
$resultPath = Join-Path $resolvedArtifactsPath 'editmode-results.xml'

$arguments = @(
    '-batchmode',
    '-nographics',
    '-projectPath', $resolvedProjectPath,
    '-runTests',
    '-testPlatform', 'EditMode',
    '-testResults', $resultPath,
    '-logFile', $logPath
)

$process = Start-Process -FilePath $EditorPath -ArgumentList $arguments -Wait -PassThru -NoNewWindow
if ($process.ExitCode -ne 0) {
    if (Test-Path -LiteralPath $logPath) {
        Get-Content -LiteralPath $logPath -Tail 120 -Encoding UTF8
    }
    throw "Unity EditMode validation failed with exit code $($process.ExitCode)."
}

Write-Output "Unity EditMode validation passed. Results: $resultPath"
