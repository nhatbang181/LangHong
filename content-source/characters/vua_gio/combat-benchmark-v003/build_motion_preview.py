from pathlib import Path
from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parent
SOURCE = ROOT / "basic-3-motion-block/processed-v002"
OUTPUT = ROOT / "preview"

BEATS = [
    ("ready", 180),
    ("anticipation", 150),
    ("release start", 80),
    ("release / brace", 50),
    ("contact", 90),
    ("overshoot", 110),
    ("recoil / launch", 150),
    ("settle", 220),
]


def render_frame(index: int, label: str) -> Image.Image:
    sprite = Image.open(SOURCE / f"attack-{index}.png").convert("RGBA")
    canvas = Image.new("RGBA", (768, 768), "#25222f")
    sprite = sprite.resize((768, 768), Image.Resampling.NEAREST)
    canvas.alpha_composite(sprite)
    draw = ImageDraw.Draw(canvas)
    font = ImageFont.load_default(size=28)
    draw.line((0, 616, 768, 616), fill="#84798d", width=3)
    draw.text((24, 22), f"Basic-3 v003 motion block | {index}/8 | {label}", fill="#fff4de", font=font)
    draw.text((24, 716), "preview cadence only - not gameplay timing authority", fill="#b9aeca", font=font)
    return canvas.convert("RGB")


def main() -> None:
    OUTPUT.mkdir(parents=True, exist_ok=True)
    frames = [render_frame(i, label) for i, (label, _) in enumerate(BEATS, start=1)]
    durations = [duration for _, duration in BEATS]
    frames[0].save(
        OUTPUT / "basic-3-v003-motion-block.gif",
        save_all=True,
        append_images=frames[1:],
        duration=durations,
        loop=0,
        disposal=2,
        optimize=False,
    )

    thumb = 384
    contact = Image.new("RGB", (thumb * 4, thumb * 2), "#25222f")
    for i, frame in enumerate(frames):
        reduced = frame.resize((thumb, thumb), Image.Resampling.NEAREST)
        contact.paste(reduced, ((i % 4) * thumb, (i // 4) * thumb))
    contact.save(OUTPUT / "basic-3-v003-motion-block-contact-sheet.png", optimize=True)


if __name__ == "__main__":
    main()
