$sourceRoot = 'D:\2D_Game_new\content-source\characters\gio_vuong\combat-rough-v007-exact-action-retarget'
$targetRoot = 'D:\2D_Game_new\content-source\characters\gio_vuong\combat-rough-v008-pose-locked-fixed-scale'
$generatedRoot = 'C:\Users\nhatb\.codex\generated_images\019fe66a-7185-78c3-902a-c406c3592e6f'
$python = 'C:\Users\nhatb\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe'
$repacker = Join-Path $sourceRoot 'scripts\repack_five_frames.py'

$actions = @(
    @{ Name = 'run'; Source = 'exec-7a3d358e-4f14-4bb0-b606-2d2c2344ef86.png'; Raw = 'run-v008-v001.png' },
    @{ Name = 'attack-1-sweep'; Source = 'exec-5a6ec67b-92ea-41c5-b5f6-4e4a090d9bff.png'; Raw = 'attack-1-v008-v002.png' },
    @{ Name = 'attack-2-thrust'; Source = 'exec-e3821d42-71e3-4384-99d0-a2d6b90c3a7c.png'; Raw = 'attack-2-v008-v001-grid.png'; Repack = 'attack-2-v008-v001-1x5.png' },
    @{ Name = 'attack-3-lunge'; Source = 'exec-a1142c99-754b-47d2-9103-45b201669fc0.png'; Raw = 'attack-3-v008-v001-grid.png'; Repack = 'attack-3-v008-v001-1x5.png' }
)

foreach ($action in $actions) {
    $actionRoot = Join-Path $targetRoot $action.Name
    $rawRoot = Join-Path $actionRoot 'raw'
    $referenceRoot = Join-Path $actionRoot 'references'
    New-Item -ItemType Directory -Force -Path $rawRoot, $referenceRoot | Out-Null
    Copy-Item -LiteralPath (Join-Path $generatedRoot $action.Source) -Destination (Join-Path $rawRoot $action.Raw)
    Copy-Item -LiteralPath (Join-Path (Join-Path $sourceRoot $action.Name) 'references\motion-plate-authority.png') -Destination (Join-Path $referenceRoot 'motion-plate-authority.png')
    if ($action.Repack) {
        & $python $repacker (Join-Path $rawRoot $action.Raw) (Join-Path $rawRoot $action.Repack)
    }
}

New-Item -ItemType Directory -Force -Path (Join-Path $targetRoot 'references') | Out-Null
Copy-Item -LiteralPath (Join-Path $sourceRoot 'references\body-scale-anchor-2x4.png') -Destination (Join-Path $targetRoot 'references\body-scale-anchor-2x4.png')
Copy-Item -LiteralPath (Join-Path $sourceRoot 'references\body-scale-anchor-2x3.png') -Destination (Join-Path $targetRoot 'references\body-scale-anchor-2x3.png')
Copy-Item -LiteralPath 'D:\2D_Game_new\content-source\characters\gio_vuong\combat-master-v001\processed-exact-side\combat_master-1.png' -Destination (Join-Path $targetRoot 'references\exact-master.png')
