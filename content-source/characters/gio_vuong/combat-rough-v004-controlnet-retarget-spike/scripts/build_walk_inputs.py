from __future__ import annotations

from collections import Counter
from pathlib import Path

from PIL import Image, ImageChops


ROOT = Path(r"D:\2D_Game_new")
PACKAGE = ROOT / "content-source/characters/gio_vuong/combat-rough-v004-controlnet-retarget-spike"
MOTION_ROW = (
    ROOT
    / "content-source/characters/gio_vuong/combat-rough-v003-reference-retarget"
    / "walk/references/walk-motion-row.png"
)
MASTER = (
    ROOT
    / "content-source/characters/gio_vuong/combat-master-v001"
    / "processed-exact-side/combat_master-1.png"
)

FRAME_COUNT = 8
CANVAS = 512
GUIDE_HEIGHT = 350
MASTER_HEIGHT = 350
MAGENTA = (255, 0, 255, 255)


def content_bbox(image: Image.Image, background: tuple[int, int, int, int], threshold: int = 18):
    rgba = image.convert("RGBA")
    bg = Image.new("RGBA", rgba.size, background)
    diff = ImageChops.difference(rgba, bg).convert("RGB")
    mask = diff.point(lambda value: 255 if value > threshold else 0).convert("L")
    return mask.getbbox()


def fit_nearest(image: Image.Image, target_height: int) -> Image.Image:
    scale = target_height / image.height
    width = max(1, round(image.width * scale))
    return image.resize((width, target_height), Image.Resampling.NEAREST)


def main() -> None:
    guide_dir = PACKAGE / "walk/guides"
    workflow_dir = PACKAGE / "walk/workflow"
    guide_dir.mkdir(parents=True, exist_ok=True)
    workflow_dir.mkdir(parents=True, exist_ok=True)

    row = Image.open(MOTION_ROW).convert("RGBA")
    common_rgb = Counter(row.convert("RGB").getdata()).most_common(1)[0][0]
    background = (*common_rgb, 255)

    boundaries = [round(index * row.width / FRAME_COUNT) for index in range(FRAME_COUNT + 1)]
    for index in range(FRAME_COUNT):
        cell = row.crop((boundaries[index], 0, boundaries[index + 1], row.height))
        bbox = content_bbox(cell, background)
        if bbox is None:
            raise RuntimeError(f"No motion content found in frame {index + 1}")
        sprite = cell.crop(bbox)
        fitted = fit_nearest(sprite, GUIDE_HEIGHT)
        canvas = Image.new("RGBA", (CANVAS, CANVAS), background)
        x = (CANVAS - fitted.width) // 2
        y = CANVAS - 56 - fitted.height
        canvas.alpha_composite(fitted, (x, y))
        canvas.convert("RGB").save(guide_dir / f"walk-guide-{index + 1:02d}.png")

    master = Image.open(MASTER).convert("RGBA")
    master_bbox = master.getbbox()
    if master_bbox is None:
        raise RuntimeError("Exact master has no visible pixels")
    master_sprite = master.crop(master_bbox)
    fitted_master = fit_nearest(master_sprite, MASTER_HEIGHT)
    init = Image.new("RGBA", (CANVAS, CANVAS), MAGENTA)
    init.alpha_composite(
        fitted_master,
        ((CANVAS - fitted_master.width) // 2, CANVAS - 56 - fitted_master.height),
    )
    init.convert("RGB").save(workflow_dir / "exact-master-init.png")


if __name__ == "__main__":
    main()
