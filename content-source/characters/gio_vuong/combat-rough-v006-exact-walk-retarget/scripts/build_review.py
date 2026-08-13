from pathlib import Path

from PIL import Image, ImageDraw


ROOT = Path(r"D:\2D_Game_new")
PACKAGE = ROOT / "content-source/characters/gio_vuong/combat-rough-v006-exact-walk-retarget"
GUIDES = (
    ROOT
    / "content-source/characters/gio_vuong/combat-rough-v004-controlnet-retarget-spike"
    / "walk/guides"
)
PROCESSED = PACKAGE / "walk/processed/candidate-v004"
REFERENCE_PLATE = PACKAGE / "walk/references/walk-motion-plate-2x4.png"
REVIEW = PACKAGE / "walk/review/motion-vs-retarget-candidate-v004.png"

CELL = 256
COLS = 4
ROWS = 2
BG = (132, 132, 126, 255)
HEADER = 34


def build_reference_plate() -> Image.Image:
    plate = Image.new("RGBA", (CELL * COLS, CELL * ROWS), BG)
    for index in range(8):
        guide = Image.open(GUIDES / f"walk-guide-{index + 1:02d}.png").convert("RGBA")
        guide = guide.resize((CELL, CELL), Image.Resampling.NEAREST)
        row, col = divmod(index, COLS)
        plate.alpha_composite(guide, (col * CELL, row * CELL))
    REFERENCE_PLATE.parent.mkdir(parents=True, exist_ok=True)
    plate.convert("RGB").save(REFERENCE_PLATE)
    return plate


def main() -> None:
    reference = build_reference_plate()
    retarget = Image.open(PROCESSED / "sheet-transparent.png").convert("RGBA")
    output = Image.new("RGBA", (CELL * COLS, HEADER * 2 + CELL * ROWS * 2), (35, 38, 43, 255))
    draw = ImageDraw.Draw(output)
    draw.text((12, 10), "MOTION AUTHORITY - EXACT 8 POSES", fill=(240, 240, 240, 255))
    output.alpha_composite(reference, (0, HEADER))
    second_header_y = HEADER + CELL * ROWS
    draw.text((12, second_header_y + 10), "V006 RETARGET - CHARACTER + WEAPON REPLACED", fill=(240, 240, 240, 255))
    retarget_bg = Image.new("RGBA", retarget.size, BG)
    retarget_bg.alpha_composite(retarget)
    output.alpha_composite(retarget_bg, (0, second_header_y + HEADER))
    REVIEW.parent.mkdir(parents=True, exist_ok=True)
    output.convert("RGB").save(REVIEW)
    print(REFERENCE_PLATE)
    print(REVIEW)


if __name__ == "__main__":
    main()
