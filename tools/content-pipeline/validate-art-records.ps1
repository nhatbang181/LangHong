[CmdletBinding()]
param(
    [string]$ContentSourcePath = (Join-Path $PSScriptRoot '..\..\content-source'),
    [string]$ToolAllowlistPath = (Join-Path $PSScriptRoot '..\..\config\art\ai-art-tool-allowlist.json'),
    [string]$StyleProfilePath = (Join-Path $PSScriptRoot '..\..\config\art\style-profiles\lang-hong-overworld-pixel-inspired.v0.4.json'),
    [string]$ProductionStyleProfilePath = (Join-Path $PSScriptRoot '..\..\config\art\style-profiles\lang-hong-overworld-pixel-inspired.v0.5.json'),
    [string]$ProductionCatalogPath = (Join-Path $PSScriptRoot '..\..\content-source\catalogs\phase0-vietnamization.asset-catalog.v1.json')
)

$ErrorActionPreference = 'Stop'
$resolvedSourcePath = [System.IO.Path]::GetFullPath($ContentSourcePath)
$resolvedAllowlistPath = [System.IO.Path]::GetFullPath($ToolAllowlistPath)
$resolvedStyleProfilePath = [System.IO.Path]::GetFullPath($StyleProfilePath)
$resolvedProductionStyleProfilePath = [System.IO.Path]::GetFullPath($ProductionStyleProfilePath)
$resolvedProductionCatalogPath = [System.IO.Path]::GetFullPath($ProductionCatalogPath)
$failures = [System.Collections.Generic.List[string]]::new()
$stableIdPattern = '^[a-z0-9]+(?:[._-][a-z0-9]+)+$'
$sha256Pattern = '^sha256:[a-f0-9]{64}$'
$semverPattern = '^[0-9]+\.[0-9]+\.[0-9]+$'
$fileStemPattern = '^[a-z0-9]+(?:_[a-z0-9]+)+_v[0-9]{3}$'

function Get-Value {
    param($Object, [string]$Name)

    if ($null -eq $Object) {
        return $null
    }

    $property = $Object.PSObject.Properties[$Name]
    if ($null -eq $property) {
        return $null
    }

    return $property.Value
}

function Add-Failure {
    param([string]$Path, [string]$Message)
    $failures.Add("$Path - $Message")
}

function Read-JsonRecord {
    param([System.IO.FileInfo]$File)

    try {
        return Get-Content -LiteralPath $File.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    }
    catch {
        Add-Failure -Path $File.FullName -Message "Invalid JSON: $($_.Exception.Message)"
        return $null
    }
}

if (-not (Test-Path -LiteralPath $resolvedAllowlistPath -PathType Leaf)) {
    throw "AI art tool allowlist not found: $resolvedAllowlistPath"
}

if (-not (Test-Path -LiteralPath $resolvedStyleProfilePath -PathType Leaf)) {
    throw "Art style profile not found: $resolvedStyleProfilePath"
}

if (-not (Test-Path -LiteralPath $resolvedProductionStyleProfilePath -PathType Leaf)) {
    throw "Production art style profile not found: $resolvedProductionStyleProfilePath"
}

if (-not (Test-Path -LiteralPath $resolvedProductionCatalogPath -PathType Leaf)) {
    throw "Art production catalog not found: $resolvedProductionCatalogPath"
}

$styleProfileFile = Get-Item -LiteralPath $resolvedStyleProfilePath
$styleProfile = Read-JsonRecord -File $styleProfileFile
$styleProfileId = ''

if ($null -ne $styleProfile) {
    $styleProfileId = [string](Get-Value $styleProfile 'profileId')
    if ((Get-Value $styleProfile 'schemaVersion') -ne 1) {
        Add-Failure $styleProfileFile.FullName 'schemaVersion must be 1.'
    }
    if ($styleProfileId -notmatch $stableIdPattern) {
        Add-Failure $styleProfileFile.FullName "Invalid profileId '$styleProfileId'."
    }
    if ([string](Get-Value $styleProfile 'status') -notin @('candidate', 'accepted', 'retired')) {
        Add-Failure $styleProfileFile.FullName 'status must be candidate, accepted, or retired.'
    }

    $referencePolicy = Get-Value $styleProfile 'referencePolicy'
    if ((Get-Value $referencePolicy 'conditioningRequiresRightsApproval') -ne $true -or
        (Get-Value $referencePolicy 'allowArtistNamePrompts') -ne $false) {
        Add-Failure $styleProfileFile.FullName 'Reference policy must require rights approval and forbid artist-name prompts.'
    }

    if ([version](Get-Value $styleProfile 'version') -ge [version]'0.4.0') {
        $culturalIdentity = Get-Value $styleProfile 'culturalIdentity'
        if ([string](Get-Value $culturalIdentity 'country') -ne 'vietnam' -or
            [string](Get-Value $culturalIdentity 'launchAnchor') -ne 'fictional_southern_vietnam_riverside_market_village' -or
            [string](Get-Value $culturalIdentity 'memoryPeriod') -ne '1998_2010_childhood_memory' -or
            [int](Get-Value $culturalIdentity 'identitySignalsMinimum') -lt 3) {
            Add-Failure $styleProfileFile.FullName 'Vietnamese cultural anchor, memory period, or recognition-signal gate is missing.'
        }

        $uiFeel = Get-Value $styleProfile 'uiFeel'
        if ((Get-Value $uiFeel 'globalCrtFilterAllowed') -ne $false -or
            (Get-Value $uiFeel 'reducedMotionRequired') -ne $true -or
            [string](Get-Value $uiFeel 'fontPolicy') -ne 'full_vietnamese_diacritics_at_target_size') {
            Add-Failure $styleProfileFile.FullName 'UI feel must forbid global CRT treatment, require reduced motion, and support Vietnamese diacritics.'
        }

        $environmentConversion = Get-Value $styleProfile 'environmentConversion'
        if ([string](Get-Value $environmentConversion 'method') -ne 'semantic_redesign_from_analysis_not_style_transfer' -or
            (Get-Value $environmentConversion 'analysisOnlyMayCondition') -ne $false -or
            (Get-Value $environmentConversion 'largeCollisionPropsOnePerRawImage') -ne $true -or
            (Get-Value $environmentConversion 'semanticStateLayersRequired') -ne $true) {
            Add-Failure $styleProfileFile.FullName 'Environment conversion must use semantic redesign and standalone large-prop authoring.'
        }
    }

    $pixelGrammar = Get-Value $styleProfile 'pixelGrammar'
    if ((Get-Value $pixelGrammar 'uniformDitherAllowed') -ne $false -or
        (Get-Value $pixelGrammar 'integerNearestNeighborOnly') -ne $true) {
        Add-Failure $styleProfileFile.FullName 'Pixel grammar must forbid uniform dithering and require integer nearest-neighbor scaling.'
    }

    $character = Get-Value $styleProfile 'character'
    if ([string](Get-Value $character 'headMeasurement') -ne 'skeletal_cranium_excluding_hair_hat_ears_and_accessories') {
        Add-Failure $styleProfileFile.FullName 'Character head measurement must exclude hair, hat, ears, and accessories.'
    }
    if ([string](Get-Value $character 'baldCraniumPolicy') -ne 'never_expand_to_hair_or_hat_silhouette_volume') {
        Add-Failure $styleProfileFile.FullName 'Bald cranium policy is missing or invalid.'
    }

    $projection = Get-Value $styleProfile 'projection'
    $yaw = Get-Value $projection 'cardinalYawDegrees'
    if ((Get-Value $yaw 'south') -ne 0 -or (Get-Value $yaw 'west') -ne -90 -or
        (Get-Value $yaw 'east') -ne 90 -or (Get-Value $yaw 'north') -ne 180 -or
        [double](Get-Value $yaw 'horizontalTolerance') -gt 15) {
        Add-Failure $styleProfileFile.FullName 'Cardinal yaw contract must keep west/east at true side profile within 15 degrees.'
    }
    if ([string](Get-Value $projection 'elevatedCameraCue') -ne 'show_top_plane_without_rotating_cardinal_body_yaw') {
        Add-Failure $styleProfileFile.FullName 'Elevated camera cue must not rotate cardinal body yaw.'
    }

    $sideView = Get-Value $character 'sideView'
    if ([string](Get-Value $sideView 'headSilhouette') -ne 'asymmetric_forehead_nose_chin_profile' -or
        [string](Get-Value $sideView 'shoulderHipDepth') -ne 'stacked_not_equal_exposure' -or
        [string](Get-Value $sideView 'eyePolicy') -ne 'one_dominant_near_eye' -or
        [string](Get-Value $sideView 'frontEyePolicy') -ne 'two_symmetric_minimum_2x2_clusters' -or
        [string](Get-Value $sideView 'backFacePolicy') -ne 'no_facial_markers') {
        Add-Failure $styleProfileFile.FullName 'Directional anatomy/face-marker contract is missing or invalid.'
    }

    foreach ($rangeName in @('logicalHeightPx', 'standingHeadUnits')) {
        $range = Get-Value $character $rangeName
        $min = [double](Get-Value $range 'min')
        $target = [double](Get-Value $range 'target')
        $max = [double](Get-Value $range 'max')
        if ($min -gt $target -or $target -gt $max) {
            Add-Failure $styleProfileFile.FullName "Character range '$rangeName' must satisfy min <= target <= max."
        }
    }

    $landmarks = Get-Value $character 'landmarksAtTargetHeightPx'
    $headTop = [int](Get-Value $landmarks 'headTop')
    $chin = [int](Get-Value $landmarks 'chin')
    $shoulder = [int](Get-Value $landmarks 'shoulder')
    $elbow = [int](Get-Value $landmarks 'elbow')
    $wrist = [int](Get-Value $landmarks 'wrist')
    $hip = [int](Get-Value $landmarks 'hip')
    $knee = [int](Get-Value $landmarks 'knee')
    $ankle = [int](Get-Value $landmarks 'ankle')
    $feet = [int](Get-Value $landmarks 'feetBaseline')
    if (-not ($headTop -lt $chin -and $chin -lt $shoulder -and $shoulder -lt $hip -and $hip -lt $knee -and $knee -lt $ankle -and $ankle -lt $feet)) {
        Add-Failure $styleProfileFile.FullName 'Body landmarks must progress from head top to feet baseline.'
    }
    if (-not ($shoulder -lt $elbow -and $elbow -lt $wrist -and $wrist -lt $feet)) {
        Add-Failure $styleProfileFile.FullName 'Arm landmarks must progress from shoulder to wrist above the feet baseline.'
    }
    $targetHeight = [int](Get-Value (Get-Value $character 'logicalHeightPx') 'target')
    if ($feet -ne $targetHeight) {
        Add-Failure $styleProfileFile.FullName 'feetBaseline must equal logicalHeightPx.target.'
    }

    $expectedSequence = @('mannequin', 'identity_master', 'overworld_master', 'overworld_animation', 'combat_master', 'portrait')
    $actualSequence = @(Get-Value $styleProfile 'representationSequence')
    if (($actualSequence -join '|') -ne ($expectedSequence -join '|')) {
        Add-Failure $styleProfileFile.FullName 'representationSequence does not match the accepted identity-first workflow.'
    }
    if (@(Get-Value $styleProfile 'rejectIf').Count -lt 4) {
        Add-Failure $styleProfileFile.FullName 'At least four explicit aesthetic reject conditions are required.'
    }
}

$productionStyleProfileFile = Get-Item -LiteralPath $resolvedProductionStyleProfilePath
$productionStyleProfile = Read-JsonRecord -File $productionStyleProfileFile
$productionStyleProfileId = ''

if ($null -ne $productionStyleProfile) {
    $productionStyleProfileId = [string](Get-Value $productionStyleProfile 'profileId')
    if ((Get-Value $productionStyleProfile 'schemaVersion') -ne 1) {
        Add-Failure $productionStyleProfileFile.FullName 'schemaVersion must be 1.'
    }
    if ($productionStyleProfileId -notmatch $stableIdPattern) {
        Add-Failure $productionStyleProfileFile.FullName "Invalid profileId '$productionStyleProfileId'."
    }
    if ([version](Get-Value $productionStyleProfile 'version') -lt [version]'0.5.0') {
        Add-Failure $productionStyleProfileFile.FullName 'Production catalog requires the Vietnamization profile v0.5.0 or newer.'
    }
}

$productionCatalogFile = Get-Item -LiteralPath $resolvedProductionCatalogPath
$productionCatalog = Read-JsonRecord -File $productionCatalogFile
$catalogAssetById = @{}
$catalogSetByAssetId = @{}
$catalogSetCount = 0
$catalogAssetCount = 0

if ($null -ne $productionCatalog) {
    if ((Get-Value $productionCatalog 'schemaVersion') -ne 1) {
        Add-Failure $productionCatalogFile.FullName 'schemaVersion must be 1.'
    }

    $catalogId = [string](Get-Value $productionCatalog 'catalogId')
    if ($catalogId -notmatch $stableIdPattern) {
        Add-Failure $productionCatalogFile.FullName "Invalid catalogId '$catalogId'."
    }
    if ([string](Get-Value $productionCatalog 'version') -notmatch $semverPattern) {
        Add-Failure $productionCatalogFile.FullName 'Catalog version must be semantic versioning.'
    }
    if ((Get-Value $productionCatalog 'runtimeEligible') -ne $false) {
        Add-Failure $productionCatalogFile.FullName 'Planning catalog itself must have runtimeEligible=false.'
    }
    if ([string](Get-Value $productionCatalog 'styleProfileId') -ne $productionStyleProfileId) {
        Add-Failure $productionCatalogFile.FullName "styleProfileId must match production profile '$productionStyleProfileId'."
    }

    $generationDefaults = Get-Value $productionCatalog 'generationDefaults'
    if ([string](Get-Value $generationDefaults 'rawBackground') -ne '#FF00FF' -or
        (Get-Value $generationDefaults 'oneRepresentationPerRawImage') -ne $true -or
        (Get-Value $generationDefaults 'analysisOnlyReferenceMayCondition') -ne $false -or
        (Get-Value $generationDefaults 'humanPaintOverRequired') -ne $true) {
        Add-Failure $productionCatalogFile.FullName 'Generation defaults must keep magenta raw background, one representation, no analysis-only conditioning, and human paint-over.'
    }

    $batchIds = @{}
    $batchOrders = @{}
    foreach ($batch in @(Get-Value $productionCatalog 'batches')) {
        $batchId = [string](Get-Value $batch 'batchId')
        $batchOrder = [int](Get-Value $batch 'order')
        if ($batchId -notmatch $stableIdPattern) {
            Add-Failure $productionCatalogFile.FullName "Invalid batchId '$batchId'."
        }
        elseif ($batchIds.ContainsKey($batchId)) {
            Add-Failure $productionCatalogFile.FullName "Duplicate batchId '$batchId'."
        }
        else {
            $batchIds[$batchId] = $true
        }
        if ($batchOrders.ContainsKey($batchOrder)) {
            Add-Failure $productionCatalogFile.FullName "Duplicate batch order '$batchOrder'."
        }
        else {
            $batchOrders[$batchOrder] = $batchId
        }
    }

    $setIds = @{}
    foreach ($set in @(Get-Value $productionCatalog 'sets')) {
        $catalogSetCount++
        $setId = [string](Get-Value $set 'setId')
        $batchId = [string](Get-Value $set 'batchId')
        if ($setId -notmatch $stableIdPattern) {
            Add-Failure $productionCatalogFile.FullName "Invalid setId '$setId'."
        }
        elseif ($setIds.ContainsKey($setId)) {
            Add-Failure $productionCatalogFile.FullName "Duplicate setId '$setId'."
        }
        else {
            $setIds[$setId] = $true
        }
        if (-not $batchIds.ContainsKey($batchId)) {
            Add-Failure $productionCatalogFile.FullName "Set '$setId' references unknown batchId '$batchId'."
        }

        foreach ($setIdField in @('addressablesGroup', 'atlasId')) {
            $setIdValue = [string](Get-Value $set $setIdField)
            if ($setIdValue -notmatch $stableIdPattern) {
                Add-Failure $productionCatalogFile.FullName "Set '$setId' has invalid $setIdField '$setIdValue'."
            }
        }

        $labels = @(Get-Value $set 'labels')
        if ($labels.Count -lt 1 -or $labels.Count -gt 4 -or @($labels | Sort-Object -Unique).Count -ne $labels.Count) {
            Add-Failure $productionCatalogFile.FullName "Set '$setId' must have 1-4 unique Addressables labels."
        }
        foreach ($label in $labels) {
            if ([string]$label -notmatch $stableIdPattern) {
                Add-Failure $productionCatalogFile.FullName "Set '$setId' has invalid label '$label'."
            }
        }

        foreach ($item in @(Get-Value $set 'items')) {
            $catalogAssetCount++
            $assetId = [string](Get-Value $item 'assetId')
            $fileStem = [string](Get-Value $item 'fileStem')
            $displayNameKey = [string](Get-Value $item 'displayNameKey')
            $address = [string](Get-Value $item 'address')
            $status = [string](Get-Value $item 'status')
            $nextGate = [string](Get-Value $item 'nextGate')

            if ($assetId -notmatch $stableIdPattern -or $assetId -match '(^|[._-])(final|draft|temp|copy)([._-]|$)') {
                Add-Failure $productionCatalogFile.FullName "Invalid or revision-like assetId '$assetId'."
                continue
            }
            if ($catalogAssetById.ContainsKey($assetId)) {
                Add-Failure $productionCatalogFile.FullName "Duplicate assetId '$assetId'."
                continue
            }

            $catalogAssetById[$assetId] = $item
            $catalogSetByAssetId[$assetId] = $set

            if ([string](Get-Value $item 'assetVersion') -notmatch $semverPattern) {
                Add-Failure $productionCatalogFile.FullName "Asset '$assetId' has invalid assetVersion."
            }
            if ($fileStem -notmatch $fileStemPattern -or $fileStem -ne ($assetId -replace '\.', '_')) {
                Add-Failure $productionCatalogFile.FullName "Asset '$assetId' fileStem must be the dot-to-underscore stable ID form."
            }
            if ($displayNameKey -ne "asset.$assetId.name") {
                Add-Failure $productionCatalogFile.FullName "Asset '$assetId' displayNameKey must be 'asset.$assetId.name'."
            }
            $expectedAddress = 'art/' + (($assetId -split '\.') -join '/')
            if ($address -ne $expectedAddress) {
                Add-Failure $productionCatalogFile.FullName "Asset '$assetId' address must be '$expectedAddress'."
            }
            if ((Get-Value $item 'requiresHumanReview') -ne $true) {
                Add-Failure $productionCatalogFile.FullName "Asset '$assetId' must require human review."
            }
            if ($status -in @('cataloged', 'brief_locked', 'in_production', 'technical_export_pass') -and (Get-Value $item 'runtimeEligible') -ne $false) {
                Add-Failure $productionCatalogFile.FullName "Asset '$assetId' cannot be runtime eligible at status '$status'."
            }
            if ($nextGate -eq 'none' -and $status -notin @('approved', 'retired')) {
                Add-Failure $productionCatalogFile.FullName "Asset '$assetId' may use nextGate=none only when approved or retired."
            }

            $slots = @(Get-Value $item 'requiredSlots')
            if ($slots.Count -lt 1 -or @($slots | Sort-Object -Unique).Count -ne $slots.Count) {
                Add-Failure $productionCatalogFile.FullName "Asset '$assetId' must have unique semantic slots."
            }
            foreach ($slot in $slots) {
                if ([string]$slot -notmatch '^[a-z0-9]+(?:[._-][a-z0-9]+)*$') {
                    Add-Failure $productionCatalogFile.FullName "Asset '$assetId' has invalid slot '$slot'."
                }
            }
        }
    }
}

$allowlistFile = Get-Item -LiteralPath $resolvedAllowlistPath
$allowlist = Read-JsonRecord -File $allowlistFile
$toolEntries = @()
$toolById = @{}

if ($null -ne $allowlist) {
    if ((Get-Value $allowlist 'schemaVersion') -ne 1) {
        Add-Failure $allowlistFile.FullName 'schemaVersion must be 1.'
    }

    $toolEntries = @(Get-Value $allowlist 'entries')
    foreach ($entry in $toolEntries) {
        $toolId = [string](Get-Value $entry 'toolId')
        if ($toolId -notmatch $stableIdPattern) {
            Add-Failure $allowlistFile.FullName "Invalid toolId '$toolId'."
            continue
        }
        if ($toolById.ContainsKey($toolId)) {
            Add-Failure $allowlistFile.FullName "Duplicate toolId '$toolId'."
            continue
        }
        $toolById[$toolId] = $entry

        foreach ($requiredField in @('kind', 'provider', 'product', 'status', 'commercialUseBasis', 'termsUrl', 'termsReviewedAt', 'dataPolicyReview', 'disclosure', 'owner')) {
            if ([string]::IsNullOrWhiteSpace([string](Get-Value $entry $requiredField))) {
                Add-Failure $allowlistFile.FullName "Tool '$toolId' missing '$requiredField'."
            }
        }
    }
}

if (-not (Test-Path -LiteralPath $resolvedSourcePath -PathType Container)) {
    throw "Content source path not found: $resolvedSourcePath"
}

$briefFiles = @(Get-ChildItem -LiteralPath $resolvedSourcePath -Recurse -File -Filter '*.brief.json')
$characterBriefCount = 0
$genericBriefCount = 0
$requiredRigs = @('combat_side', 'overworld_3q')
$requiredClips = @('locomotion.idle', 'locomotion.run', 'combat.basic_attack', 'reaction.hit', 'social.emote_wave')
$requiredParts = @(
    'body/head', 'body/torso',
    'body/arm_upper_l', 'body/arm_lower_l', 'body/hand_l',
    'body/arm_upper_r', 'body/arm_lower_r', 'body/hand_r',
    'body/leg_upper_l', 'body/leg_lower_l', 'body/foot_l',
    'body/leg_upper_r', 'body/leg_lower_r', 'body/foot_r',
    'face/eyes', 'face/mouth', 'hair/back', 'hair/front',
    'costume/upper', 'costume/lower', 'accessory/back', 'accessory/front'
)

foreach ($file in $briefFiles) {
    $brief = Read-JsonRecord -File $file
    if ($null -eq $brief) {
        continue
    }

    if ($null -ne (Get-Value $brief 'assetClass')) {
        $genericBriefCount++
        foreach ($field in @('briefId', 'assetId', 'assetVersion', 'catalogId', 'setId', 'status', 'canonStatus', 'owner', 'workingNameVi', 'assetClass', 'purpose')) {
            if ([string]::IsNullOrWhiteSpace([string](Get-Value $brief $field))) {
                Add-Failure $file.FullName "Missing '$field'."
            }
        }

        foreach ($idField in @('briefId', 'assetId', 'catalogId', 'setId')) {
            $idValue = [string](Get-Value $brief $idField)
            if ($idValue -notmatch $stableIdPattern) {
                Add-Failure $file.FullName "Invalid stable ID in '$idField': '$idValue'."
            }
        }

        $genericAssetId = [string](Get-Value $brief 'assetId')
        if (-not $catalogAssetById.ContainsKey($genericAssetId)) {
            Add-Failure $file.FullName "assetId '$genericAssetId' is absent from the production catalog."
            continue
        }

        $catalogItem = $catalogAssetById[$genericAssetId]
        $catalogSet = $catalogSetByAssetId[$genericAssetId]
        $technical = Get-Value $brief 'technical'
        $visual = Get-Value $brief 'visual'
        $geometry = Get-Value $brief 'geometry'
        $generation = Get-Value $brief 'generation'
        $referencePolicy = Get-Value $brief 'referencePolicy'

        $matchingPairs = @(
            @('assetVersion', (Get-Value $brief 'assetVersion'), (Get-Value $catalogItem 'assetVersion')),
            @('setId', (Get-Value $brief 'setId'), (Get-Value $catalogSet 'setId')),
            @('assetClass', (Get-Value $brief 'assetClass'), (Get-Value $catalogSet 'assetClass')),
            @('fileStem', (Get-Value $technical 'fileStem'), (Get-Value $catalogItem 'fileStem')),
            @('address', (Get-Value $technical 'address'), (Get-Value $catalogItem 'address')),
            @('addressablesGroup', (Get-Value $technical 'addressablesGroup'), (Get-Value $catalogSet 'addressablesGroup')),
            @('atlasId', (Get-Value $technical 'atlasId'), (Get-Value $catalogSet 'atlasId')),
            @('styleProfileId', (Get-Value $visual 'styleProfileId'), $productionStyleProfileId),
            @('pivotPolicy', (Get-Value $geometry 'pivotPolicy'), (Get-Value $catalogItem 'pivotPolicy')),
            @('generation.mode', (Get-Value $generation 'mode'), (Get-Value $catalogSet 'generationMode'))
        )
        foreach ($pair in $matchingPairs) {
            if ([string]$pair[1] -ne [string]$pair[2]) {
                Add-Failure $file.FullName "'$($pair[0])' must match catalog value '$($pair[2])'."
            }
        }

        if ([double](Get-Value $geometry 'widthTiles') -ne [double](Get-Value (Get-Value $catalogItem 'footprint') 'widthTiles') -or
            [double](Get-Value $geometry 'heightTiles') -ne [double](Get-Value (Get-Value $catalogItem 'footprint') 'heightTiles')) {
            Add-Failure $file.FullName 'Geometry footprint must match the catalog.'
        }

        $briefStates = @(Get-Value $brief 'states')
        foreach ($requiredSlot in @(Get-Value $catalogItem 'requiredSlots')) {
            if ($briefStates -notcontains $requiredSlot) {
                Add-Failure $file.FullName "Missing catalog semantic state '$requiredSlot'."
            }
        }

        if ((Get-Value $referencePolicy 'analysisOnlyMayCondition') -ne $false -or
            (Get-Value $referencePolicy 'allowArtistNamePrompts') -ne $false) {
            Add-Failure $file.FullName 'Reference policy must forbid analysis-only conditioning and artist-name prompts.'
        }
        if ((Get-Value $generation 'oneRepresentationPerRawImage') -ne $true -or
            (Get-Value $generation 'requireHumanPaintOver') -ne $true -or
            (Get-Value $generation 'shipRawGeneration') -ne $false -or
            [string](Get-Value $generation 'rawBackground') -ne '#FF00FF') {
            Add-Failure $file.FullName 'Generation safety flags do not match the accepted asset pipeline.'
        }
        foreach ($toolId in @(Get-Value $generation 'allowedToolIds')) {
            if (-not $toolById.ContainsKey([string]$toolId)) {
                Add-Failure $file.FullName "allowedToolId '$toolId' is absent from the allowlist."
                continue
            }
            $toolStatus = [string](Get-Value $toolById[[string]$toolId] 'status')
            if ($toolStatus -notin @('approved_for_internal_spike', 'approved_for_production_tooling')) {
                Add-Failure $file.FullName "allowedToolId '$toolId' has non-runnable status '$toolStatus'."
            }
        }

        if ([string](Get-Value $technical 'filterMode') -ne 'point' -or
            (Get-Value $technical 'mipMaps') -ne $false) {
            Add-Failure $file.FullName 'Pixel-inspired source requires point filtering and disabled mip maps before device review.'
        }

        $genericStatus = [string](Get-Value $brief 'status')
        $rightsStatus = [string](Get-Value $referencePolicy 'rightsReviewStatus')
        if ($genericStatus -ne 'draft' -and $rightsStatus -ne 'approved') {
            Add-Failure $file.FullName "Brief status '$genericStatus' requires rightsReviewStatus=approved."
        }
        if ($genericStatus -ne 'draft' -and (Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8) -match 'DRAFT:') {
            Add-Failure $file.FullName "Brief status '$genericStatus' still contains DRAFT placeholders."
        }

        continue
    }

    $characterBriefCount++

    foreach ($field in @('briefId', 'assetId', 'status', 'canonStatus', 'owner', 'characterId', 'identityProfileId', 'purpose')) {
        if ([string]::IsNullOrWhiteSpace([string](Get-Value $brief $field))) {
            Add-Failure $file.FullName "Missing '$field'."
        }
    }

    foreach ($idField in @('briefId', 'assetId', 'characterId', 'identityProfileId')) {
        $idValue = [string](Get-Value $brief $idField)
        if ($idValue -notmatch $stableIdPattern) {
            Add-Failure $file.FullName "Invalid stable ID in '$idField': '$idValue'."
        }
    }

    $briefStyleProfileId = [string](Get-Value (Get-Value $brief 'artDirection') 'styleProfileId')
    if ($briefStyleProfileId -ne $styleProfileId) {
        Add-Failure $file.FullName "styleProfileId '$briefStyleProfileId' does not match validated profile '$styleProfileId'."
    }

    $rigTargets = @(Get-Value $brief 'rigTargets')
    foreach ($requiredRig in $requiredRigs) {
        if ($rigTargets -notcontains $requiredRig) {
            Add-Failure $file.FullName "Phase 0 character brief missing rig '$requiredRig'."
        }
    }

    $semanticParts = @(Get-Value $brief 'semanticParts')
    foreach ($requiredPart in $requiredParts) {
        if ($semanticParts -notcontains $requiredPart) {
            Add-Failure $file.FullName "Missing semantic part '$requiredPart'."
        }
    }

    $clipIds = @(@(Get-Value $brief 'animations') | ForEach-Object { [string](Get-Value $_ 'clipId') })
    foreach ($requiredClip in $requiredClips) {
        if ($clipIds -notcontains $requiredClip) {
            Add-Failure $file.FullName "Missing benchmark clip '$requiredClip'."
        }
    }

    $aiPolicy = Get-Value $brief 'aiPolicy'
    if ((Get-Value $aiPolicy 'requireReferenceConditioning') -ne $true -or
        (Get-Value $aiPolicy 'requireHumanPaintOver') -ne $true -or
        (Get-Value $aiPolicy 'allowArtistNamePrompts') -ne $false -or
        (Get-Value $aiPolicy 'shipRawGeneration') -ne $false) {
        Add-Failure $file.FullName 'AI policy safety flags do not match the accepted pipeline.'
    }

    foreach ($toolId in @(Get-Value $aiPolicy 'allowedToolIds')) {
        if (-not $toolById.ContainsKey([string]$toolId)) {
            Add-Failure $file.FullName "allowedToolId '$toolId' is absent from the allowlist."
            continue
        }
        $status = [string](Get-Value $toolById[[string]$toolId] 'status')
        if ($status -notin @('approved_for_internal_spike', 'approved_for_production_tooling')) {
            Add-Failure $file.FullName "allowedToolId '$toolId' has non-runnable status '$status'."
        }
    }

    $status = [string](Get-Value $brief 'status')
    $rightsStatus = [string](Get-Value (Get-Value $brief 'rightsReview') 'status')
    if ($status -ne 'draft' -and $rightsStatus -ne 'approved') {
        Add-Failure $file.FullName "Brief status '$status' requires rightsReview.status=approved."
    }

    $cosmetics = Get-Value $brief 'cosmetics'
    if ((Get-Value $cosmetics 'costumeCount') -lt 3 -or (Get-Value $cosmetics 'hairCount') -lt 2 -or (Get-Value $cosmetics 'accessoryCount') -lt 1) {
        Add-Failure $file.FullName 'Phase 0 benchmark requires 3 costumes, 2 hairstyles, and 1 accessory.'
    }
}

$provenanceFiles = @(Get-ChildItem -LiteralPath $resolvedSourcePath -Recurse -File -Filter '*.provenance.json')
foreach ($file in $provenanceFiles) {
    $record = Read-JsonRecord -File $file
    if ($null -eq $record) {
        continue
    }

    if ((Get-Value $record 'schemaVersion') -ne 1) {
        Add-Failure $file.FullName 'schemaVersion must be 1.'
    }

    if ((Get-Value $record 'aiAssisted') -eq $true -and $null -eq (Get-Value $record 'generation')) {
        Add-Failure $file.FullName 'AI-assisted asset requires generation metadata.'
    }

    $approval = Get-Value $record 'approval'
    foreach ($approvalType in @('art', 'technical', 'rights')) {
        if ((Get-Value $approval $approvalType) -ne 'approved') {
            Add-Failure $file.FullName "Approval '$approvalType' is not approved."
        }
    }

    foreach ($hash in @(@(Get-Value $record 'sourceHashes') + @(Get-Value $record 'exportHashes'))) {
        if ([string]$hash -notmatch $sha256Pattern) {
            Add-Failure $file.FullName "Invalid SHA-256 record '$hash'."
        }
    }
}

Write-Output "AI art tools checked: $($toolEntries.Count)"
Write-Output "Art style profile checked: $styleProfileId"
Write-Output "Production art style profile checked: $productionStyleProfileId"
Write-Output "Production catalog checked: $catalogSetCount set(s), $catalogAssetCount asset(s)"
Write-Output "Character briefs checked: $characterBriefCount"
Write-Output "Non-character/costume briefs checked: $genericBriefCount"
Write-Output "Provenance records checked: $($provenanceFiles.Count)"

if ($failures.Count -gt 0) {
    $message = "Art record validation failed with $($failures.Count) issue(s):`n - " + ($failures -join "`n - ")
    throw $message
}

Write-Output 'Art record validation passed.'
