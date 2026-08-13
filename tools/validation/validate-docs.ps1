[CmdletBinding()]
param(
    [switch]$Strict
)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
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

$requiredRelativePaths = @(
    'AGENTS.md',
    'README.md',
    'GAME_DESIGN_DOCUMENT.md',
    'docs/START_HERE.md',
    'docs/README.md',
    'docs/DOCUMENTATION_GOVERNANCE.md',
    'docs/status/CURRENT.md',
    'docs/CHANGELOG.md',
    'docs/architecture/README.md',
    'docs/adr/README.md',
    'docs/features/README.md',
    'docs/templates/README.md'
)

foreach ($relativePath in $requiredRelativePaths) {
    $absolutePath = Join-Path $repoRoot $relativePath
    if (-not (Test-Path -LiteralPath $absolutePath -PathType Leaf)) {
        $failures.Add("Missing required documentation file: $relativePath")
    }
}

$markdownFiles = @(
    Get-ChildItem -LiteralPath $repoRoot -Recurse -Filter '*.md' -File |
        Where-Object {
            $_.FullName -notmatch '\\.git\\' -and
            $_.FullName -notmatch '\\(Library|Temp|Logs|UserSettings|Obj|Builds?)\\'
        }
)

function Get-LocalMarkdownTargets {
    param([System.IO.FileInfo]$File)

    $content = Get-Content -LiteralPath $File.FullName -Raw -Encoding UTF8
    foreach ($match in [regex]::Matches($content, '\]\((?<target>[^)]+)\)')) {
        $target = $match.Groups['target'].Value.Trim()
        if ($target.StartsWith('<') -and $target.EndsWith('>')) {
            $target = $target.Substring(1, $target.Length - 2)
        }
        if ($target -match '^(https?://|mailto:|#)' -or [string]::IsNullOrWhiteSpace($target)) {
            continue
        }

        $target = ($target -split '#', 2)[0]
        if ([string]::IsNullOrWhiteSpace($target)) {
            continue
        }

        $resolved = [System.IO.Path]::GetFullPath((Join-Path $File.DirectoryName $target))
        [pscustomobject]@{
            Source = $File.FullName
            Raw = $target
            Resolved = $resolved
        }
    }
}

$linkTargetsBySource = @{}
foreach ($file in $markdownFiles) {
    $targets = @(Get-LocalMarkdownTargets -File $file)
    $linkTargetsBySource[$file.FullName] = $targets
    foreach ($target in $targets) {
        if (-not (Test-Path -LiteralPath $target.Resolved)) {
            $relativeSource = Get-RepoRelativePath -FullPath $file.FullName
            $failures.Add("Broken link: $relativeSource -> $($target.Raw)")
        }
    }
}

$roots = @(
    'README.md',
    'AGENTS.md',
    'GAME_DESIGN_DOCUMENT.md',
    'docs/START_HERE.md',
    'docs/README.md'
) | ForEach-Object { [System.IO.Path]::GetFullPath((Join-Path $repoRoot $_)) }

$reachable = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
$queue = [System.Collections.Generic.Queue[string]]::new()
foreach ($root in $roots) {
    if (Test-Path -LiteralPath $root -PathType Leaf) {
        $queue.Enqueue($root)
    }
}

while ($queue.Count -gt 0) {
    $current = $queue.Dequeue()
    if (-not $reachable.Add($current)) {
        continue
    }

    foreach ($target in @($linkTargetsBySource[$current])) {
        $candidate = $target.Resolved
        if (Test-Path -LiteralPath $candidate -PathType Container) {
            $candidate = Join-Path $candidate 'README.md'
        }
        if ((Test-Path -LiteralPath $candidate -PathType Leaf) -and
            ([System.IO.Path]::GetExtension($candidate) -ieq '.md') -and
            -not $reachable.Contains($candidate)) {
            $queue.Enqueue([System.IO.Path]::GetFullPath($candidate))
        }
    }
}

$documentationFiles = @(
    $markdownFiles | Where-Object {
        $_.FullName.StartsWith((Join-Path $repoRoot 'docs'), [System.StringComparison]::OrdinalIgnoreCase)
    }
)

foreach ($file in $documentationFiles) {
    if (-not $reachable.Contains($file.FullName)) {
        $relativePath = Get-RepoRelativePath -FullPath $file.FullName
        $failures.Add("Orphan documentation file (not reachable from README/START_HERE): $relativePath")
    }
}

$agentsPath = Join-Path $repoRoot 'AGENTS.md'
if (Test-Path -LiteralPath $agentsPath) {
    $agentsContent = Get-Content -LiteralPath $agentsPath -Raw -Encoding UTF8
    foreach ($marker in @('Mandatory context load', 'Mandatory closeout', 'validate-docs.ps1')) {
        if ($agentsContent -notmatch [regex]::Escape($marker)) {
            $failures.Add("AGENTS.md missing required workflow marker: $marker")
        }
    }
}

$currentPath = Join-Path $repoRoot 'docs/status/CURRENT.md'
if (Test-Path -LiteralPath $currentPath) {
    $currentContent = Get-Content -LiteralPath $currentPath -Raw -Encoding UTF8
    if ($currentContent -notmatch 'SYNCED|SYNC PENDING|NOT APPLICABLE') {
        $failures.Add('CURRENT.md must declare Google Docs mirror status.')
    }
}

if ($Strict) {
    foreach ($file in $documentationFiles) {
        if ($file.Name -ieq 'README.md' -or $file.FullName -match '\\templates\\') {
            continue
        }
        $head = (Get-Content -LiteralPath $file.FullName -Encoding UTF8 -TotalCount 12) -join "`n"
        if ($head -notmatch '(Status|Canonical for|Purpose|Owner|Review)') {
            $relativePath = Get-RepoRelativePath -FullPath $file.FullName
            $failures.Add("Strict metadata check failed: $relativePath")
        }
    }
}

Write-Output "Documentation files checked: $($documentationFiles.Count)"
Write-Output "Markdown files checked: $($markdownFiles.Count)"
Write-Output "Reachable Markdown files: $($reachable.Count)"

if ($failures.Count -gt 0) {
    Write-Output "Documentation validation failed with $($failures.Count) issue(s):"
    foreach ($failure in $failures) {
        Write-Output " - $failure"
    }
    exit 1
}

Write-Output 'Documentation validation passed.'
