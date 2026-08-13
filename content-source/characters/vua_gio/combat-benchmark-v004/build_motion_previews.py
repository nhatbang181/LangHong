from pathlib import Path
from typing import Iterable

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parent
OUTPUT = ROOT / "preview"

ACTIONS = [
    {
        "id": "basic-3-v004",
        "title": "Basic-3 v004 planted-fan motion block",
        "source": ROOT / "basic-3-motion-block/processed-v002-scale-v002",
        "prefix": "attack",
        "beats": [
            ("ready", 180),
            ("anticipation", 150),
            ("aim", 80),
            ("remote click / release", 50),
            ("contact", 90),
            ("follow-through", 110),
            ("launch / recovery", 150),
            ("settle / cancel-ready", 220),
        ],
    },
    {
        "id": "floor-fan-deploy-v001",
        "title": "Floor Fan Deploy v001 motion block",
        "source": ROOT / "floor-fan-deploy-motion-block/processed-v001",
        "prefix": "cast",
        "beats": [
            ("mark placement", 180),
            ("crouch / reach", 140),
            ("retrieve compact prop", 110),
            ("base ground contact", 140),
            ("unfold support", 110),
            ("open cage / rotor", 120),
            ("remote click / spin-up", 80),
            ("recover / independent loop", 220),
        ],
    },
]


def render_frame(action: dict, index: int, label: str) -> Image.Image:
    sprite = Image.open(action["source"] / f"{action['prefix']}-{index}.png").convert("RGBA")
    canvas = Image.new("RGBA", (768, 768), "#25222f")
    sprite = sprite.resize((768, 768), Image.Resampling.NEAREST)
    canvas.alpha_composite(sprite)
    draw = ImageDraw.Draw(canvas)
    font = ImageFont.load_default(size=26)
    draw.line((0, 616, 768, 616), fill="#84798d", width=3)
    draw.text((24, 22), f"{action['title']} | {index}/8 | {label}", fill="#fff4de", font=font)
    draw.text(
        (24, 716),
        "motion/art review cadence only - gameplay timing remains simulation data",
        fill="#b9aeca",
        font=font,
    )
    return canvas.convert("RGB")


def write_preview(action: dict) -> None:
    frames = [
        render_frame(action, index, label)
        for index, (label, _) in enumerate(action["beats"], start=1)
    ]
    durations = [duration for _, duration in action["beats"]]
    frames[0].save(
        OUTPUT / f"{action['id']}.gif",
        save_all=True,
        append_images=frames[1:],
        duration=durations,
        loop=0,
        disposal=2,
        optimize=False,
    )

    thumb = 384
    contact = Image.new("RGB", (thumb * 4, thumb * 2), "#25222f")
    for index, frame in enumerate(frames):
        contact.paste(
            frame.resize((thumb, thumb), Image.Resampling.NEAREST),
            ((index % 4) * thumb, (index // 4) * thumb),
        )
    contact.save(OUTPUT / f"{action['id']}-contact-sheet.png", optimize=True)


def main(actions: Iterable[dict] = ACTIONS) -> None:
    OUTPUT.mkdir(parents=True, exist_ok=True)
    for action in actions:
        write_preview(action)


if __name__ == "__main__":
    main()
