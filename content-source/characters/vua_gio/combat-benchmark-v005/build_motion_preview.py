from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parent
SOURCE = ROOT / "full-chain-motion-block" / "selected-frames-v001"
OUTPUT = ROOT / "preview"

BEATS = [
    ("guard / folded fan", 100),
    ("Basic 1 reach", 67),
    ("fan opens / jab", 50),
    ("Basic 1 contact", 67),
    ("target recoil / bridge", 100),
    ("Basic 2 startup", 83),
    ("low kick / stand travel", 50),
    ("base locks / low buckle", 83),
    ("remote draw / chain bridge", 67),
    ("Basic 3 aim", 83),
    ("rotor spin-up", 50),
    ("gust contact / hit-stop", 67),
    ("grounded skid", 83),
    ("short lift", 83),
    ("landing / reel", 133),
    ("attacker guard / target stagger", 100),
]


def load_sprite(index: int) -> Image.Image:
    return Image.open(SOURCE / f"full_chain-{index}.png").convert("RGBA")


def validate_frames() -> None:
    for index in range(1, 17):
        frame = load_sprite(index)
        if frame.size != (384, 384):
            raise ValueError(f"frame {index} must remain 384x384, got {frame.size}")
        bbox = frame.getchannel("A").getbbox()
        if bbox is None:
            raise ValueError(f"frame {index} is empty")
        left, top, right, bottom = bbox
        if left <= 0 or top <= 0 or right >= 384 or bottom >= 384:
            raise ValueError(f"frame {index} touches output edge: {bbox}")


def render_review_frame(index: int, label: str) -> Image.Image:
    sprite = load_sprite(index).resize((768, 768), Image.Resampling.NEAREST)
    canvas = Image.new("RGBA", (768, 768), "#25222f")
    canvas.alpha_composite(sprite)
    draw = ImageDraw.Draw(canvas)
    font = ImageFont.load_default(size=25)
    draw.line((0, 690, 768, 690), fill="#84798d", width=3)
    draw.text((22, 20), f"Vua Gio full chain v005 | {index}/16 | {label}", fill="#fff4de", font=font)
    draw.text(
        (22, 724),
        "paired motion review only - hit/timing authority remains 60 Hz simulation data",
        fill="#b9aeca",
        font=font,
    )
    return canvas.convert("RGB")


def write_transparent_sheet() -> None:
    cell = 384
    sheet = Image.new("RGBA", (cell * 4, cell * 4), (0, 0, 0, 0))
    for index in range(1, 17):
        frame = load_sprite(index)
        sheet.alpha_composite(frame, (((index - 1) % 4) * cell, ((index - 1) // 4) * cell))
    sheet.save(OUTPUT / "full-chain-v005-transparent-sheet.png", optimize=True)


def write_preview() -> None:
    frames = [
        render_review_frame(index, label)
        for index, (label, _) in enumerate(BEATS, start=1)
    ]
    durations = [duration for _, duration in BEATS]
    frames[0].save(
        OUTPUT / "full-chain-v005.gif",
        save_all=True,
        append_images=frames[1:],
        duration=durations,
        loop=0,
        disposal=2,
        optimize=False,
    )

    thumb = 384
    contact = Image.new("RGB", (thumb * 4, thumb * 4), "#25222f")
    for index, frame in enumerate(frames):
        contact.paste(
            frame.resize((thumb, thumb), Image.Resampling.NEAREST),
            ((index % 4) * thumb, (index // 4) * thumb),
        )
    contact.save(OUTPUT / "full-chain-v005-contact-sheet.png", optimize=True)


def main() -> None:
    OUTPUT.mkdir(parents=True, exist_ok=True)
    validate_frames()
    write_transparent_sheet()
    write_preview()


if __name__ == "__main__":
    main()
