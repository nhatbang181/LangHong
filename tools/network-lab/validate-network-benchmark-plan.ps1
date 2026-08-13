[CmdletBinding()]
param(
    [string]$PlanPath = (Join-Path $PSScriptRoot '..\..\config\benchmarks\realtime-1v1-phase0.json')
)

$ErrorActionPreference = 'Stop'
$resolvedPlanPath = [System.IO.Path]::GetFullPath($PlanPath)
$plan = Get-Content -LiteralPath $resolvedPlanPath -Raw -Encoding UTF8 | ConvertFrom-Json
$failures = [System.Collections.Generic.List[string]]::new()

function Require-Equal {
    param($Actual, $Expected, [string]$Message)
    if ($Actual -ne $Expected) {
        $failures.Add($Message)
    }
}

Require-Equal $plan.schemaVersion 1 'schemaVersion must be 1.'
Require-Equal $plan.workload.playersPerMatch 2 'playersPerMatch must be 2 for the Phase 0 1v1 workload.'
Require-Equal $plan.workload.simulationTickHz 60 'simulationTickHz must be 60.'
Require-Equal $plan.networkMatrix.cartesianProduct $true 'Network profiles must use the same Cartesian product.'
Require-Equal $plan.manualExecution.userAuthorizationRequired $true 'User authorization must be required.'
Require-Equal $plan.manualExecution.autoInstallPackages $false 'Plan must not auto-install packages.'
Require-Equal $plan.manualExecution.autoRunUnity $false 'Plan must not auto-run Unity.'
Require-Equal $plan.manualExecution.autoProvisionPaidService $false 'Plan must not auto-provision paid services.'

$candidateIds = @($plan.candidates | ForEach-Object { $_.candidateId })
foreach ($candidateId in @('network.fishnet-tugboat', 'network.photon-fusion-server')) {
    if ($candidateIds -notcontains $candidateId) {
        $failures.Add("Missing candidate '$candidateId'.")
    }
}

foreach ($requiredValue in @(0, 20, 80, 150)) {
    if (@($plan.networkMatrix.rttMs) -notcontains $requiredValue) {
        $failures.Add("RTT matrix missing '$requiredValue' ms.")
    }
}
foreach ($requiredValue in @(0, 10, 30)) {
    if (@($plan.networkMatrix.jitterMs) -notcontains $requiredValue) {
        $failures.Add("Jitter matrix missing '$requiredValue' ms.")
    }
}
foreach ($requiredValue in @(0, 1, 3)) {
    if (@($plan.networkMatrix.packetLossPercent) -notcontains $requiredValue) {
        $failures.Add("Packet-loss matrix missing '$requiredValue' percent.")
    }
}

if ($plan.status -eq 'locked') {
    foreach ($candidate in $plan.candidates) {
        if ([string]::IsNullOrWhiteSpace([string]$candidate.packageVersion) -or
            [string]::IsNullOrWhiteSpace([string]$candidate.licenseCostEvidence)) {
            $failures.Add("Locked candidate '$($candidate.candidateId)' requires packageVersion and licenseCostEvidence.")
        }
    }
    foreach ($field in @('correctionP95WorldUnitsMax', 'bandwidthPerPlayerKbpsMax', 'costPer1000MatchesUsdMax')) {
        if ($null -eq $plan.acceptance.PSObject.Properties[$field].Value) {
            $failures.Add("Locked plan requires acceptance threshold '$field'.")
        }
    }
}

if ($failures.Count -gt 0) {
    throw "Network benchmark plan validation failed:`n - $($failures -join "`n - ")"
}

Write-Output "Network benchmark candidates checked: $($candidateIds.Count)"
Write-Output "Network profile combinations planned: $(@($plan.networkMatrix.rttMs).Count * @($plan.networkMatrix.jitterMs).Count * @($plan.networkMatrix.packetLossPercent).Count)"
Write-Output "Network benchmark plan status: $($plan.status)"
Write-Output 'Network benchmark plan validation passed.'
