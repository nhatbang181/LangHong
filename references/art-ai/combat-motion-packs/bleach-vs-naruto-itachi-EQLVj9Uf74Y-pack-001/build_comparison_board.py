from pathlib import Path
from PIL import Image, ImageDraw, ImageFont


PACK = Path(__file__).resolve().parent
REPO = PACK.parents[3]
OLD_PREVIEW = REPO / "content-source/characters/vua_gio/combat-benchmark-v002/preview/basic-3-peak-preview.png"
SOURCE_DIR = PACK / "frames/w02-close-impact"
OUTPUT = PACK / "contact-sheets/v002-vs-reference-motion-board.png"
ACTION_CROP = (76, 300, 810, 550)


def fit(image: Image.Image, size: tuple[int, int]) -> Image.Image:
    result = image.copy()
    result.thumbnail(size, Image.Resampling.NEAREST)
    return result


def main() -> None:
    board = Image.new("RGB", (1800, 1040), "#141414")
    draw = ImageDraw.Draw(board)
    title_font = ImageFont.load_default(size=28)
    label_font = ImageFont.load_default(size=20)
    note_font = ImageFont.load_default(size=18)

    draw.text((36, 24), "WHY BASIC-3 V002 DOES NOT READ AS COMBAT", fill="#fff4de", font=title_font)
    draw.text((36, 72), "V002 rejected motion gate", fill="#ff7b72", font=label_font)
    draw.text((650, 72), "Frame-step relationship reference only - not a visual-style target", fill="#7ee787", font=label_font)

    old = Image.open(OLD_PREVIEW).convert("RGB")
    old = fit(old, (560, 430))
    board.paste(old, (36, 118))
    notes = [
        "- body has no deep coil or force line",
        "- fan is beside the body, not gripped through the arc",
        "- gust is detached from fan and contact",
        "- no target reaction proves the hit",
        "- equal pose spacing reads as a pose sheet",
    ]
    y = 585
    for note in notes:
        draw.text((48, y), note, fill="#e6edf3", font=note_font)
        y += 42

    picks = [
        ("000-6_670s.png", "ready / overlap"),
        ("002-6_737s.png", "compression"),
        ("004-6_803s.png", "cross-through"),
        ("008-6_937s.png", "release line"),
        ("009-6_970s.png", "contact begins"),
        ("014-7_137s.png", "contact presentation"),
        ("016-7_203s.png", "recoil / redirect"),
        ("028-7_603s.png", "follow-up payoff"),
    ]
    cell_w, cell_h = 555, 220
    for index, (name, label) in enumerate(picks):
        frame = Image.open(SOURCE_DIR / name).convert("RGB").crop(ACTION_CROP)
        frame.thumbnail((cell_w, 185), Image.Resampling.LANCZOS)
        col = index % 2
        row = index // 2
        x = 650 + col * 565
        y = 118 + row * 220
        board.paste(frame, (x, y))
        draw.text((x + 8, y + 188), label, fill="#fff4de", font=note_font)
        draw.text((x + 360, y + 188), name.split("-", 1)[1].removesuffix(".png").replace("_", "."), fill="#9da7b3", font=note_font)

    draw.text(
        (650, 1000),
        "Required v003 chain: grip/socket -> anticipation -> release/smear -> contact + target reaction -> overshoot/recovery",
        fill="#79c0ff",
        font=note_font,
    )
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    board.save(OUTPUT, optimize=True)


if __name__ == "__main__":
    main()
