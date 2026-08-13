$source = 'C:\Users\nhatb\.codex\generated_images\019fe66a-7185-78c3-902a-c406c3592e6f\exec-57845a03-4c18-4a60-aeb8-ca5d43974c32.png'
$target = 'D:\2D_Game_new\content-source\characters\gio_vuong\combat-rough-v007-exact-action-retarget\attack-2-thrust\raw\attack-2-v007-v001-grid.png'
New-Item -ItemType Directory -Force -Path (Split-Path -Parent $target) | Out-Null
Copy-Item -LiteralPath $source -Destination $target
& 'C:\Users\nhatb\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe' 'D:\2D_Game_new\content-source\characters\gio_vuong\combat-rough-v007-exact-action-retarget\scripts\repack_five_frames.py' $target 'D:\2D_Game_new\content-source\characters\gio_vuong\combat-rough-v007-exact-action-retarget\attack-2-thrust\raw\attack-2-v007-v001-1x5.png'
