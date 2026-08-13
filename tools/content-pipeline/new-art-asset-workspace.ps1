[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter(Mandatory = $true)]
    [string]$AssetId,

    [string]$CatalogPath = (Join-Path $PSScriptRoot '..\..\content-source\catalogs\phase0-vietnamization.asset-catalog.v1.json'),

    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
$resolvedCatalogPath = [System.IO.Path]::GetFullPath($CatalogPath)

if (-not (Test-Path -LiteralPath $resolvedCatalogPath -PathType Leaf)) {
    throw "Asset production catalog not found: $resolvedCatalogPath"
}

$catalog = Get-Content -LiteralPath $resolvedCatalogPath -Raw -Encoding UTF8 | ConvertFrom-Json
$matchedSet = $null
$matchedItem = $null

foreach ($set in @($catalog.sets)) {
    foreach ($item in @($set.items)) {
        if ([string]$item.assetId -eq $AssetId) {
            if ($null -ne $matchedItem) {
                throw "Duplicate assetId '$AssetId' exists in the catalog. Run validate-art-records.ps1."
            }

            $matchedSet = $set
            $matchedItem = $item
        }
    }
}

if ($null -eq $matchedItem) {
    throw "AssetId '$AssetId' was not found in $resolvedCatalogPath"
}

$sourceRoot = [System.IO.Path]::GetFullPath((Join-Path $repoRoot ([string]$matchedSet.sourceRoot)))
$repoPrefix = $repoRoot.TrimEnd([System.IO.Path]::DirectorySeparatorChar) + [System.IO.Path]::DirectorySeparatorChar
if (-not $sourceRoot.StartsWith($repoPrefix, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "Catalog sourceRoot resolves outside the repository: $sourceRoot"
}

$workspaceRoot = Join-Path $sourceRoot ([string]$matchedItem.fileStem)
$briefDirectory = Join-Path $workspaceRoot 'brief'
$briefPath = Join-Path $briefDirectory "$($matchedItem.fileStem).brief.json"
$briefSchemaPath = Join-Path $repoRoot 'config\schemas\art-asset-brief.schema.json'
$briefSchemaRelativePath = [System.IO.Path]::GetRelativePath($briefDirectory, $briefSchemaPath).Replace('\', '/')

if ((Test-Path -LiteralPath $briefPath -PathType Leaf) -and -not $Force) {
    throw "Brief already exists: $briefPath. Use -Force only when replacing an intentional draft."
}

$now = [DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ')
$outputs = @($matchedItem.requiredSlots | ForEach-Object {
    [ordered]@{
        slot = [string]$_
        deliverable = "Transparent export for semantic slot '$($_)'."
    }
})

$brief = [ordered]@{
    '$schema' = $briefSchemaRelativePath
    schemaVersion = 1
    briefId = "brief.$($matchedItem.assetId)"
    assetId = [string]$matchedItem.assetId
    assetVersion = [string]$matchedItem.assetVersion
    catalogId = [string]$catalog.catalogId
    setId = [string]$matchedSet.setId
    status = 'draft'
    canonStatus = 'candidate'
    owner = 'art/technical-art'
    workingNameVi = [string]$matchedItem.workingNameVi
    assetClass = [string]$matchedSet.assetClass
    purpose = "DRAFT: describe the gameplay, story, or set-dressing function before locking this brief."
    culturalContext = [ordered]@{
        regionKitId = [string]$catalog.regionKitId
        ecologyId = 'ecology.delta_freshwater_orchard'
        eraBandId = 'era.vietnam.1998_2010'
        spaceId = 'space.phase0.unspecified'
        function = 'DRAFT: identify the actual user and function of this object.'
        materialHistory = 'DRAFT: identify construction, age, wear, repair, wealth, and local availability.'
        evidenceGrade = 'pending'
        sensitivity = [ordered]@{
            level = 'none'
            reviewOwner = 'art/cultural-review'
            status = 'not_required'
        }
    }
    visual = [ordered]@{
        styleProfileId = [string]$catalog.styleProfileId
        projection = 'orthographic_3q_topdown'
        silhouette = 'DRAFT: define primary and secondary silhouette at gameplay size.'
        construction = 'DRAFT: describe real material joins and construction rather than a game reference.'
        paletteFamily = 'palette.delta_fw.phase0_candidate'
        lightDirection = 'screen_upper_left'
        prohibitedElements = @(
            'baked_text_logo_or_price',
            'baked_floor_or_unapproved_shadow',
            'generic_east_asian_or_tropical_shorthand',
            'copied_reference_silhouette_or_layout'
        )
    }
    geometry = [ordered]@{
        baseTilePx = [int]$catalog.scaleAuthorities.baseTilePx
        widthTiles = [double]$matchedItem.footprint.widthTiles
        heightTiles = [double]$matchedItem.footprint.heightTiles
        pivotPolicy = [string]$matchedItem.pivotPolicy
        collisionClass = 'collision.pending_authoring'
        occlusionPolicy = 'DRAFT: define foreground and mask behavior explicitly.'
        shadowPolicy = 'Separate contact shadow; do not bake a generic oval shadow.'
    }
    states = @($matchedItem.requiredSlots)
    referencePolicy = [ordered]@{
        referenceRecordIds = @()
        analysisOnlyMayCondition = $false
        conditioningInputIds = @()
        rightsReviewStatus = 'pending'
        allowArtistNamePrompts = $false
    }
    generation = [ordered]@{
        mode = [string]$matchedSet.generationMode
        allowedToolIds = @('openai.gpt-image-2', 'agent-sprite-forge.generate2dsprite', 'aseprite.authoring')
        rawBackground = '#FF00FF'
        oneRepresentationPerRawImage = $true
        requireHumanPaintOver = $true
        shipRawGeneration = $false
    }
    technical = [ordered]@{
        sourceFormat = [string]$matchedSet.sourceFormat
        fileStem = [string]$matchedItem.fileStem
        pixelsPerUnit = [int]$catalog.scaleAuthorities.baseTilePx
        filterMode = 'point'
        compression = 'platform_review_required'
        mipMaps = $false
        address = [string]$matchedItem.address
        addressablesGroup = [string]$matchedSet.addressablesGroup
        atlasId = [string]$matchedSet.atlasId
    }
    acceptance = [ordered]@{
        requiredCaptures = @($matchedItem.acceptanceCaptures)
        hardGates = @(
            'brief_and_rights_review_locked_before_generation',
            'human_art_and_cultural_review_required',
            'gameplay_size_and_state_continuity_pass',
            'unity_import_and_device_evidence_pending_until_user_run'
        )
    }
    outputs = $outputs
    createdAtUtc = $now
    updatedAtUtc = $now
}

if ($PSCmdlet.ShouldProcess($workspaceRoot, "Create art workspace and draft brief for $AssetId")) {
    foreach ($directoryName in @('brief', 'references', 'generations', 'selected', 'layered-source', 'exports', 'provenance')) {
        New-Item -ItemType Directory -Path (Join-Path $workspaceRoot $directoryName) -Force | Out-Null
    }

    $brief | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $briefPath -Encoding UTF8
    Write-Output "Created draft art workspace: $workspaceRoot"
    Write-Output "Draft brief: $briefPath"
    Write-Output 'Next gate: replace DRAFT fields, attach rights records, then set status=locked only after review.'
}
