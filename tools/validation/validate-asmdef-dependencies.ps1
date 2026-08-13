[CmdletBinding()]
param(
    [string]$ProjectPath = (Join-Path $PSScriptRoot '..\..\game\LangHong')
)

$ErrorActionPreference = 'Stop'
$resolvedProjectPath = [System.IO.Path]::GetFullPath($ProjectPath)
$assetsPath = Join-Path $resolvedProjectPath 'Assets\_Project'
$failures = [System.Collections.Generic.List[string]]::new()

if (-not (Test-Path -LiteralPath $assetsPath -PathType Container)) {
    Write-Output "Assembly validation skipped: project source root does not exist yet: $assetsPath"
    exit 0
}

$assemblies = @{}
$assemblyFiles = @(Get-ChildItem -LiteralPath $assetsPath -Recurse -Filter '*.asmdef' -File)

foreach ($file in $assemblyFiles) {
    try {
        $definition = Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    }
    catch {
        $failures.Add("Invalid asmdef JSON: $($file.FullName) - $($_.Exception.Message)")
        continue
    }

    if ([string]::IsNullOrWhiteSpace($definition.name)) {
        $failures.Add("Assembly definition has no name: $($file.FullName)")
        continue
    }

    if ($assemblies.ContainsKey($definition.name)) {
        $failures.Add("Duplicate assembly name '$($definition.name)': $($file.FullName)")
        continue
    }

    $assemblies[$definition.name] = [pscustomobject]@{
        Name = [string]$definition.name
        File = $file.FullName
        Definition = $definition
        References = @($definition.references | Where-Object { $_ -is [string] -and -not $_.StartsWith('GUID:') })
    }
}

function Test-ReferenceAllowed {
    param(
        [string]$AssemblyName,
        [string]$ReferenceName
    )

    if ($ReferenceName -match '^(?:DOTween|DG\.Tweening)(?:\.|$)') {
        return $AssemblyName -match '\.Presentation(?:\.|$)'
    }

    if ($AssemblyName -match '\.Domain$') {
        return $ReferenceName -eq 'LangHong.Foundation.DomainPrimitives'
    }

    if ($AssemblyName -match '\.Contracts$') {
        return $ReferenceName -eq 'LangHong.Foundation.DomainPrimitives'
    }

    if ($AssemblyName -match '\.Application$') {
        return $ReferenceName -eq 'LangHong.Foundation.DomainPrimitives' -or
            $ReferenceName -eq 'LangHong.Foundation.ApplicationAbstractions' -or
            $ReferenceName -match '\.Domain$' -or
            $ReferenceName -match '\.Contracts$'
    }

    if ($AssemblyName -match '\.Infrastructure$') {
        return $ReferenceName -notmatch '\.Presentation$'
    }

    if ($AssemblyName -match '\.Presentation$') {
        return $ReferenceName -notmatch '\.(Infrastructure|Server)$'
    }

    if ($AssemblyName -match '\.Server$') {
        return $ReferenceName -notmatch '\.Presentation($|\.)' -and
            $ReferenceName -notmatch '^Unity\.(Addressables|InputSystem|TextMeshPro|Timeline|RenderPipelines|2D\.Animation)' -and
            $ReferenceName -notmatch '^UnityEngine\.UI$'
    }

    return $true
}

foreach ($assembly in $assemblies.Values) {
    foreach ($reference in $assembly.References) {
        if (-not (Test-ReferenceAllowed -AssemblyName $assembly.Name -ReferenceName $reference)) {
            $failures.Add("Forbidden dependency: $($assembly.Name) -> $reference")
        }
    }

    if ($assembly.Name -match '\.(Domain|Contracts)$' -and $assembly.Definition.noEngineReferences -ne $true) {
        $failures.Add("Pure assembly must set noEngineReferences=true: $($assembly.Name)")
    }

    if ($assembly.Name -match '\.Server$') {
        $constraints = @($assembly.Definition.defineConstraints)
        if ($constraints -notcontains 'UNITY_SERVER') {
            $failures.Add("Server assembly must require UNITY_SERVER: $($assembly.Name)")
        }
    }
}

$visiting = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
$visited = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)

function Visit-Assembly {
    param(
        [string]$Name,
        [System.Collections.Generic.List[string]]$Path
    )

    if ($visited.Contains($Name)) {
        return
    }

    if (-not $visiting.Add($Name)) {
        $cycle = @($Path) + $Name
        $script:failures.Add("Assembly dependency cycle: $($cycle -join ' -> ')")
        return
    }

    $nextPath = [System.Collections.Generic.List[string]]::new()
    foreach ($item in $Path) { $nextPath.Add($item) }
    $nextPath.Add($Name)

    foreach ($reference in $assemblies[$Name].References) {
        if ($assemblies.ContainsKey($reference)) {
            Visit-Assembly -Name $reference -Path $nextPath
        }
    }

    [void]$visiting.Remove($Name)
    [void]$visited.Add($Name)
}

foreach ($name in $assemblies.Keys) {
    Visit-Assembly -Name $name -Path ([System.Collections.Generic.List[string]]::new())
}

foreach ($serverAssembly in @($assemblies.Values | Where-Object { $_.Name -match '\.Server$' })) {
    $reachable = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
    $queue = [System.Collections.Generic.Queue[string]]::new()
    foreach ($reference in $serverAssembly.References) {
        $queue.Enqueue($reference)
    }

    while ($queue.Count -gt 0) {
        $reference = $queue.Dequeue()
        if (-not $reachable.Add($reference)) {
            continue
        }

        if ($reference -match '\.Presentation($|\.)' -or
            $reference -match '^(?:DOTween|DG\.Tweening)(?:\.|$)' -or
            $reference -match '^Unity\.(Addressables|InputSystem|TextMeshPro|Timeline|RenderPipelines|2D\.Animation)' -or
            $reference -match '^UnityEngine\.UI$') {
            $failures.Add("Server dependency graph contains forbidden presentation assembly: $($serverAssembly.Name) -> $reference")
        }

        if (-not $assemblies.ContainsKey($reference)) {
            continue
        }

        $referencedAssembly = $assemblies[$reference]
        if (@($referencedAssembly.Definition.defineConstraints) -contains '!UNITY_SERVER') {
            $failures.Add("Server dependency graph contains client-only assembly: $($serverAssembly.Name) -> $reference")
        }

        foreach ($nestedReference in $referencedAssembly.References) {
            $queue.Enqueue($nestedReference)
        }
    }
}

Write-Output "Assembly definitions checked: $($assemblyFiles.Count)"

if ($failures.Count -gt 0) {
    Write-Output "Assembly dependency validation failed with $($failures.Count) issue(s):"
    foreach ($failure in $failures) {
        Write-Output " - $failure"
    }
    exit 1
}

Write-Output 'Assembly dependency validation passed.'
