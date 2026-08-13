from pathlib import Path
from PIL import Image, ImageChops, ImageDraw


ROOT = Path(r"D:\2D_Game_new")
OUT = ROOT / "content-source/characters/gio_vuong/combat-rough-v007-exact-action-retarget"


SPECS = {
    "run": {
        "source": ROOT / "references/art-ai/motion-library/user-batch-005/action-sheets/012-spear-user-action-sheet.png",
        "crop": (88, 180, 720, 285),
        "count": 8,
        "grid": (4, 2),
        "frame_bounds": [(18, 66), (92, 140), (170, 222), (251, 301), (330, 369), (410, 451), (479, 525), (553, 602)],
    },
    "attack-1-sweep": {
        "source": ROOT / "references/art-ai/motion-library/user-batch-009/action-sheets-preview/024-staff-warrior-green-part-2.png",
        "crop": (88, 0, 720, 112),
        "count": 8,
        "grid": (4, 2),
        "frame_bounds": [(6, 61), (88, 159), (171, 242), (249, 292), (304, 365), (377, 437), (474, 552), (554, 620)],
    },
    "attack-2-thrust": {
        "source": ROOT / "references/art-ai/motion-library/user-batch-005/action-sheets/012-spear-user-action-sheet.png",
        "crop": (88, 350, 690, 480),
        "count": 5,
        "grid": (3, 2),
        "frame_bounds": [(4, 78), (79, 153), (170, 244), (250, 334), (326, 416)],
    },
    "attack-3-lunge": {
        "source": ROOT / "references/art-ai/motion-library/user-batch-007/action-sheets-preview/045-spear-monk-part-1.png",
        "crop": (88, 285, 720, 375),
        "count": 5,
        "grid": (3, 2),
        "frame_bounds": [(2, 93), (130, 221), (245, 340), (360, 451), (470, 550)],
    },
}


def foreground_bbox(im: Image.Image):
    rgb = im.convert("RGB")
    bg = Image.new("RGB", rgb.size, rgb.getpixel((0, 0)))
    diff = ImageChops.difference(rgb, bg).convert("L")
    mask = diff.point(lambda p: 255 if p > 10 else 0)
    return mask.getbbox()


def make_plate(name: str, spec: dict):
    source = Image.open(spec["source"]).convert("RGB")
    x0, y0, x1, y1 = spec["crop"]
    row = source.crop((x0, y0, x1, y1))
    action_dir = OUT / name
    ref_dir = action_dir / "references"
    ref_dir.mkdir(parents=True, exist_ok=True)
    row.save(ref_dir / "motion-row-authority.png")
    source.save(ref_dir / "source-sheet-authority.png")

    count = spec["count"]
    cols, rows = spec["grid"]
    cell = 256
    plate = Image.new("RGB", (cols * cell, rows * cell), (127, 127, 122))
    for i in range(count):
        sx0, sx1 = spec["frame_bounds"][i]
        frame = row.crop((sx0, 0, sx1, row.height))
        bbox = foreground_bbox(frame)
        if bbox is None:
            raise RuntimeError(f"No foreground for {name} frame {i + 1}")
        frame = frame.crop(bbox)
        max_w, max_h = 210, 210
        scale = min(max_w / frame.width, max_h / frame.height)
        size = (max(1, round(frame.width * scale)), max(1, round(frame.height * scale)))
        frame = frame.resize(size, Image.Resampling.NEAREST)
        col, row_i = i % cols, i // cols
        px = col * cell + (cell - frame.width) // 2
        py = row_i * cell + cell - 20 - frame.height
        plate.paste(frame, (px, py))

    if count < cols * rows:
        draw = ImageDraw.Draw(plate)
        for i in range(count, cols * rows):
            col, row_i = i % cols, i // cols
            draw.text((col * cell + 70, row_i * cell + 120), "EMPTY", fill=(70, 70, 68))

    plate.save(ref_dir / "motion-plate-authority.png")


for action_name, action_spec in SPECS.items():
    make_plate(action_name, action_spec)
