[CmdletBinding()]
param(
    [string]$WorkspaceRoot = (Join-Path $PSScriptRoot '..\..')
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath $WorkspaceRoot).Path
$library = Join-Path $root 'references\art-ai\motion-library'
$output = Join-Path $library 'selections\vua-gio\review-pack-v1'
New-Item -ItemType Directory -Force -Path $output | Out-Null
Add-Type -AssemblyName System.Drawing

$studies = @(
    [pscustomobject]@{ action='walk'; slug='walk-fox-secondary'; label='WALK secondary - fox locomotion / leg phase only'; source='user-batch-007\action-sheets-preview\012-fox-kicker-locomotion.png'; row=1; frames=8 },
    [pscustomobject]@{ action='walk'; slug='walk-martial-secondary'; label='WALK secondary - humanoid martial artist / weight transfer'; source='user-batch-005\action-sheets\018-orange-haired-martial-artist-action-sheet.png'; row=1; frames=8 },
    [pscustomobject]@{ action='kick'; slug='kick-schoolgirl-support'; label='KICK support - chamber/contact/recoil order; not exact front thrust'; source='user-batch-007\action-sheets-preview\026-schoolgirl-kick-action-sheet.png'; row=3; frames=8 },
    [pscustomobject]@{ action='kick'; slug='kick-fox-support'; label='KICK support - support-leg brace/contact; high kick must not be copied'; source='user-batch-007\action-sheets-preview\011-fox-kicker-attacks-hurt-dead.png'; row=1; frames=5 },
    [pscustomobject]@{ action='kick'; slug='kick-martial-reject'; label='KICK contrast/reject - high roundhouse family'; source='user-batch-007\action-sheets-preview\014-orange-haired-martial-artist-part-2.png'; row=1; frames=4 },
    [pscustomobject]@{ action='palm'; slug='palm-martial-primary'; label='PALM primary - grounded startup/weight shift/release'; source='user-batch-005\action-sheets\018-orange-haired-martial-artist-action-sheet.png'; row=4; frames=4 },
    [pscustomobject]@{ action='palm'; slug='palm-martial-secondary'; label='PALM secondary - alternate release'; source='user-batch-007\action-sheets-preview\014-orange-haired-martial-artist-part-2.png'; row=0; frames=3 },
    [pscustomobject]@{ action='palm'; slug='wind-release-support'; label='WIND support - direction/body-FX separation only'; source='user-batch-010\action-sheets-preview\022-female-wind-projectile-sheet.png'; row=2; frames=8 }
)

$sourceGridX = 90
$sourceRowHeight = 96
$sourceGridWidth = 630
$sourceCellWidth = $sourceGridWidth / 8.0

function Save-Crop([Drawing.Bitmap]$bitmap, [Drawing.Rectangle]$rect, [string]$path) {
    $crop = $bitmap.Clone($rect, $bitmap.PixelFormat)
    try { $crop.Save($path, [Drawing.Imaging.ImageFormat]::Png) } finally { $crop.Dispose() }
}

foreach ($study in $studies) {
    $sourcePath = Join-Path $library $study.source
    $actionDir = Join-Path $output $study.action
    $studyDir = Join-Path $actionDir $study.slug
    $framesDir = Join-Path $studyDir 'frames'
    New-Item -ItemType Directory -Force -Path $framesDir | Out-Null
    $bitmap = [Drawing.Bitmap]::FromFile($sourcePath)
    try {
        if ($bitmap.Width -ne 720 -or $bitmap.Height -ne 480) { throw "Unexpected source dimensions: $sourcePath" }
        $rowY = $study.row * $sourceRowHeight
        Save-Crop $bitmap ([Drawing.Rectangle]::new(0, $rowY, 720, $sourceRowHeight)) (Join-Path $studyDir 'source-row-exact.png')
        for ($i = 0; $i -lt $study.frames; $i++) {
            $x0 = [int][Math]::Floor($sourceGridX + ($i * $sourceCellWidth))
            $x1 = [int][Math]::Floor($sourceGridX + (($i + 1) * $sourceCellWidth))
            $framePath = Join-Path $framesDir ('frame-{0:D2}.png' -f ($i + 1))
            Save-Crop $bitmap ([Drawing.Rectangle]::new($x0, $rowY, ($x1 - $x0), $sourceRowHeight)) $framePath
        }
    } finally { $bitmap.Dispose() }

    $gifPath = Join-Path $studyDir 'slow-reference.gif'
    # Keep every authored/reference drawing. The single-pass GIF encoder is
    # intentionally used here because the palettegen split graph can collapse
    # frames on Windows ffmpeg builds, which makes motion review misleading.
    & ffmpeg -hide_banner -loglevel error -y -framerate 2 -start_number 1 -i (Join-Path $framesDir 'frame-%02d.png') -vf 'scale=iw*3:ih*3:flags=neighbor' -r 2 -loop 0 $gifPath
    if ($LASTEXITCODE -ne 0) { throw "ffmpeg failed for $($study.slug)" }
}

foreach ($action in @('walk', 'kick', 'palm')) {
    $actionStudies = @($studies | Where-Object action -eq $action)
    $canvasWidth = 980
    $itemHeight = 138
    $canvas = [Drawing.Bitmap]::new($canvasWidth, ($actionStudies.Count * $itemHeight))
    $graphics = [Drawing.Graphics]::FromImage($canvas)
    $font = [Drawing.Font]::new('Arial', 12, [Drawing.FontStyle]::Bold)
    $brush = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(25, 25, 25))
    try {
        $graphics.Clear([Drawing.Color]::FromArgb(210, 210, 210))
        for ($i = 0; $i -lt $actionStudies.Count; $i++) {
            $study = $actionStudies[$i]
            $rowPath = Join-Path (Join-Path (Join-Path $output $action) $study.slug) 'source-row-exact.png'
            $row = [Drawing.Bitmap]::FromFile($rowPath)
            try {
                $y = $i * $itemHeight
                $graphics.DrawString($study.label, $font, $brush, 12, $y + 8)
                $graphics.DrawImageUnscaled($row, 12, $y + 36)
            } finally { $row.Dispose() }
        }
        $canvas.Save((Join-Path (Join-Path $output $action) 'contact-sheet-exact-crops.png'), [Drawing.Imaging.ImageFormat]::Png)
    } finally {
        $brush.Dispose(); $font.Dispose(); $graphics.Dispose(); $canvas.Dispose()
    }
}

$manifest = [ordered]@{
    schemaVersion = 1
    packId = 'vua-gio.motion-review-pack.v1'
    generatedAt = (Get-Date).ToUniversalTime().ToString('o')
    sourcePolicy = 'exact-pixel crops from user-supplied reference sheets; no redraw or generative edit'
    timingPolicy = '2 fps review playback only; not authored runtime timing'
    studies = @($studies | ForEach-Object {
        [ordered]@{ action=$_.action; slug=$_.slug; label=$_.label; source=$_.source.Replace('\','/'); sourceRow=$_.row; frameCount=$_.frames }
    })
    noMatch = @(
        [ordered]@{ action='front_thrust_kick_exact'; reason='Only general/high-kick support rows exist.' },
        [ordered]@{ action='fan_deploy'; reason='No reach/squat/place/switch/withdraw electronic-fan reference exists.' }
    )
}
$manifest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $output 'review-pack.generated.json') -Encoding utf8
$manifest | ConvertTo-Json -Depth 8
