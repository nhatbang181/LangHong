[CmdletBinding()]
param(
    [string]$ConfigRoot,
    [string]$RepositoryRoot
)

$ErrorActionPreference = 'Stop'

if ([string]::IsNullOrWhiteSpace($RepositoryRoot)) {
    $RepositoryRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
}
else {
    $RepositoryRoot = [System.IO.Path]::GetFullPath($RepositoryRoot)
}

if ([string]::IsNullOrWhiteSpace($ConfigRoot)) {
    $ConfigRoot = Join-Path $RepositoryRoot 'config\narrative'
}
else {
    $ConfigRoot = [System.IO.Path]::GetFullPath($ConfigRoot)
}

$failures = [System.Collections.Generic.List[string]]::new()
$stableIdPattern = '^[a-z0-9][a-z0-9_.-]{2,127}$'
$repositoryPrefix = $RepositoryRoot.TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar
$graphCount = 0
$nodeCount = 0
$choiceCount = 0

function Add-Failure {
    param([string]$Message)
    $failures.Add($Message)
}

function Test-StableId {
    param(
        [object]$Value,
        [string]$Label
    )

    if ($Value -isnot [string] -or $Value -notmatch $stableIdPattern) {
        Add-Failure "$Label is not a valid stable ID: '$Value'"
        return $false
    }

    return $true
}

function Has-Property {
    param(
        [object]$Object,
        [string]$Name
    )

    return $null -ne $Object -and $null -ne $Object.PSObject.Properties[$Name]
}

$configFiles = @(
    if (Test-Path -LiteralPath $ConfigRoot -PathType Container) {
        Get-ChildItem -LiteralPath $ConfigRoot -Filter '*.json' -File | Sort-Object FullName
    }
)

if ($configFiles.Count -eq 0) {
    Add-Failure "No narrative config JSON found under '$ConfigRoot'."
}

foreach ($file in $configFiles) {
    $relativeFile = $file.FullName.Substring($repositoryPrefix.Length)
    try {
        $pack = Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    }
    catch {
        Add-Failure "$relativeFile is not valid JSON: $($_.Exception.Message)"
        continue
    }

    if ($pack.schemaVersion -ne 1) {
        Add-Failure "$relativeFile schemaVersion must be 1."
    }

    $null = Test-StableId $pack.packId "$relativeFile packId"
    if (($pack.contentVersion -isnot [int] -and $pack.contentVersion -isnot [long]) -or
        $pack.contentVersion -le 0) {
        Add-Failure "$relativeFile contentVersion must be a positive integer."
    }

    $allowedOutcomes = [System.Collections.Generic.HashSet[string]]::new(
        [System.StringComparer]::Ordinal)
    foreach ($outcomeId in @($pack.allowedOutcomeIds)) {
        if (Test-StableId $outcomeId "$relativeFile allowed outcome") {
            if (-not $allowedOutcomes.Add($outcomeId)) {
                Add-Failure "$relativeFile duplicates allowed outcome '$outcomeId'."
            }
        }
    }

    $localizationKeys = [System.Collections.Generic.HashSet[string]]::new(
        [System.StringComparer]::Ordinal)
    if ([string]::IsNullOrWhiteSpace($pack.localizationSource)) {
        Add-Failure "$relativeFile localizationSource cannot be empty."
    }
    else {
        $localizationPath = [System.IO.Path]::GetFullPath(
            (Join-Path $RepositoryRoot ([string]$pack.localizationSource)))
        if (-not $localizationPath.StartsWith(
                $repositoryPrefix,
                [System.StringComparison]::OrdinalIgnoreCase)) {
            Add-Failure "$relativeFile localizationSource escapes repository root."
        }
        elseif (-not (Test-Path -LiteralPath $localizationPath -PathType Leaf)) {
            Add-Failure "$relativeFile localizationSource does not exist: '$($pack.localizationSource)'"
        }
        else {
            $sourceText = Get-Content -LiteralPath $localizationPath -Raw -Encoding UTF8
            foreach ($match in [regex]::Matches(
                    $sourceText,
                    '`(?<key>narrative\.[a-z0-9_.-]+)`')) {
                $null = $localizationKeys.Add($match.Groups['key'].Value)
            }
        }
    }

    $graphIds = [System.Collections.Generic.HashSet[string]]::new(
        [System.StringComparer]::Ordinal)
    foreach ($graph in @($pack.graphs)) {
        $graphCount++
        $graphLabel = "$relativeFile graph '$($graph.id)'"
        if (Test-StableId $graph.id "$relativeFile graph ID") {
            if (-not $graphIds.Add([string]$graph.id)) {
                Add-Failure "$relativeFile duplicates graph ID '$($graph.id)'."
            }
        }

        if (($graph.version -isnot [int] -and $graph.version -isnot [long]) -or
            $graph.version -le 0) {
            Add-Failure "$graphLabel version must be a positive integer."
        }

        $null = Test-StableId $graph.startNodeId "$graphLabel startNodeId"
        $nodes = @($graph.nodes)
        if ($nodes.Count -eq 0 -or $nodes.Count -gt 128) {
            Add-Failure "$graphLabel must contain 1..128 nodes."
            continue
        }

        $nodeMap = @{}
        foreach ($node in $nodes) {
            $nodeCount++
            if (Test-StableId $node.id "$graphLabel node ID") {
                if ($nodeMap.ContainsKey([string]$node.id)) {
                    Add-Failure "$graphLabel duplicates node ID '$($node.id)'."
                }
                else {
                    $nodeMap[[string]$node.id] = $node
                }
            }
        }

        if (-not $nodeMap.ContainsKey([string]$graph.startNodeId)) {
            Add-Failure "$graphLabel start node '$($graph.startNodeId)' does not exist."
        }

        $choiceIds = [System.Collections.Generic.HashSet[string]]::new(
            [System.StringComparer]::Ordinal)
        $adjacency = @{}
        $indegree = @{}
        $terminalChoiceCount = 0
        foreach ($nodeId in $nodeMap.Keys) {
            $adjacency[$nodeId] = [System.Collections.Generic.List[string]]::new()
            $indegree[$nodeId] = 0
        }

        foreach ($node in $nodes) {
            if (-not $nodeMap.ContainsKey([string]$node.id)) {
                continue
            }

            $nodeLabel = "$graphLabel node '$($node.id)'"
            $null = Test-StableId $node.speakerId "$nodeLabel speakerId"
            if (Test-StableId $node.lineKey "$nodeLabel lineKey") {
                if (-not $localizationKeys.Contains([string]$node.lineKey)) {
                    Add-Failure "$nodeLabel lineKey '$($node.lineKey)' is missing from localization source."
                }
            }

            $choices = @($node.choices)
            if ($choices.Count -lt 1 -or $choices.Count -gt 3) {
                Add-Failure "$nodeLabel must contain 1..3 choices."
            }

            foreach ($choice in $choices) {
                $choiceCount++
                $choiceLabel = "$nodeLabel choice '$($choice.id)'"
                if (Test-StableId $choice.id "$nodeLabel choice ID") {
                    if (-not $choiceIds.Add([string]$choice.id)) {
                        Add-Failure "$graphLabel duplicates choice ID '$($choice.id)'."
                    }
                }

                if (Test-StableId $choice.textKey "$choiceLabel textKey") {
                    if (-not $localizationKeys.Contains([string]$choice.textKey)) {
                        Add-Failure "$choiceLabel textKey '$($choice.textKey)' is missing from localization source."
                    }
                }

                if (-not (Has-Property $choice 'terminal') -or $choice.terminal -isnot [bool]) {
                    Add-Failure "$choiceLabel terminal must be a boolean."
                    continue
                }

                $hasNextNode = Has-Property $choice 'nextNodeId'
                if ($choice.terminal) {
                    $terminalChoiceCount++
                    if ($hasNextNode) {
                        Add-Failure "$choiceLabel is terminal and cannot define nextNodeId."
                    }
                }
                else {
                    if (-not $hasNextNode -or -not (Test-StableId $choice.nextNodeId "$choiceLabel nextNodeId")) {
                        Add-Failure "$choiceLabel is non-terminal and requires nextNodeId."
                    }
                    elseif (-not $nodeMap.ContainsKey([string]$choice.nextNodeId)) {
                        Add-Failure "$choiceLabel points to missing node '$($choice.nextNodeId)'."
                    }
                    else {
                        $adjacency[[string]$node.id].Add([string]$choice.nextNodeId)
                        $indegree[[string]$choice.nextNodeId] =
                            [int]$indegree[[string]$choice.nextNodeId] + 1
                    }
                }

                $requiredFacts = [System.Collections.Generic.HashSet[string]]::new(
                    [System.StringComparer]::Ordinal)
                foreach ($factId in @($choice.requiredAllFacts)) {
                    if (Test-StableId $factId "$choiceLabel required fact") {
                        if (-not $requiredFacts.Add([string]$factId)) {
                            Add-Failure "$choiceLabel duplicates required fact '$factId'."
                        }
                    }
                }

                $forbiddenFacts = [System.Collections.Generic.HashSet[string]]::new(
                    [System.StringComparer]::Ordinal)
                foreach ($factId in @($choice.forbiddenAnyFacts)) {
                    if (Test-StableId $factId "$choiceLabel forbidden fact") {
                        if (-not $forbiddenFacts.Add([string]$factId)) {
                            Add-Failure "$choiceLabel duplicates forbidden fact '$factId'."
                        }
                        elseif ($requiredFacts.Contains([string]$factId)) {
                            Add-Failure "$choiceLabel both requires and forbids fact '$factId'."
                        }
                    }
                }

                $seenChoiceOutcomes = [System.Collections.Generic.HashSet[string]]::new(
                    [System.StringComparer]::Ordinal)
                foreach ($outcomeId in @($choice.outcomeIds)) {
                    if (Test-StableId $outcomeId "$choiceLabel outcome") {
                        if (-not $seenChoiceOutcomes.Add([string]$outcomeId)) {
                            Add-Failure "$choiceLabel duplicates outcome '$outcomeId'."
                        }
                        elseif (-not $allowedOutcomes.Contains([string]$outcomeId)) {
                            Add-Failure "$choiceLabel uses unknown outcome '$outcomeId'."
                        }
                    }
                }
            }
        }

        if ($terminalChoiceCount -eq 0) {
            Add-Failure "$graphLabel has no terminal choice."
        }

        if ($nodeMap.ContainsKey([string]$graph.startNodeId)) {
            $reachable = [System.Collections.Generic.HashSet[string]]::new(
                [System.StringComparer]::Ordinal)
            $queue = [System.Collections.Generic.Queue[string]]::new()
            $queue.Enqueue([string]$graph.startNodeId)
            while ($queue.Count -gt 0) {
                $current = $queue.Dequeue()
                if (-not $reachable.Add($current)) {
                    continue
                }

                foreach ($nextNode in $adjacency[$current]) {
                    $queue.Enqueue($nextNode)
                }
            }

            foreach ($nodeId in $nodeMap.Keys) {
                if (-not $reachable.Contains([string]$nodeId)) {
                    Add-Failure "$graphLabel contains unreachable node '$nodeId'."
                }
            }
        }

        $zeroIndegree = [System.Collections.Generic.Queue[string]]::new()
        foreach ($nodeId in $nodeMap.Keys) {
            if ([int]$indegree[$nodeId] -eq 0) {
                $zeroIndegree.Enqueue([string]$nodeId)
            }
        }

        $processedNodes = 0
        while ($zeroIndegree.Count -gt 0) {
            $current = $zeroIndegree.Dequeue()
            $processedNodes++
            foreach ($nextNode in $adjacency[$current]) {
                $indegree[$nextNode] = [int]$indegree[$nextNode] - 1
                if ([int]$indegree[$nextNode] -eq 0) {
                    $zeroIndegree.Enqueue($nextNode)
                }
            }
        }

        if ($processedNodes -ne $nodeMap.Count) {
            Add-Failure "$graphLabel contains a cycle; Phase 0-1 graphs must be acyclic."
        }
    }
}

Write-Output "Narrative packs checked: $($configFiles.Count)"
Write-Output "Narrative graphs/nodes/choices checked: $graphCount/$nodeCount/$choiceCount"

if ($failures.Count -gt 0) {
    Write-Output "Narrative content validation failed with $($failures.Count) issue(s):"
    foreach ($failure in $failures) {
        Write-Output " - $failure"
    }
    exit 1
}

Write-Output 'Narrative content validation passed.'
