from pathlib import Path

from PIL import Image, ImageDraw


ROOT = Path(__file__).resolve().parent.parent
BODY = ROOT / "basic-3-body" / "processed-v004"
FAN = ROOT / "basic-3-fan" / "processed-v002"
GUST = ROOT / "basic-3-gust" / "processed-v002"
OUT = ROOT / "preview"

FRAME_SIZE = (176, 80)
SCALE = 4
BODY_POS = (6, 8)
FAN_POS = (45, 8)
GUST_POS = (100, 8)
GUST_FRAME_BY_BODY = (None, None, None, 1, 3, 4)
FRAME_DURATIONS_MS = (170, 125, 105, 90, 110, 190)


def load_rgba(path: Path) -> Image.Image:
    return Image.open(path).convert("RGBA")


def compose_frame(index: int) -> Image.Image:
    frame = Image.new("RGBA", FRAME_SIZE, (0, 0, 0, 0))
    frame.alpha_composite(load_rgba(BODY / f"attack-{index}.png"), BODY_POS)
    frame.alpha_composite(load_rgba(FAN / f"combat-{index}.png"), FAN_POS)
    gust_index = GUST_FRAME_BY_BODY[index - 1]
    if gust_index is not None:
        frame.alpha_composite(load_rgba(GUST / f"projectile-{gust_index}.png"), GUST_POS)
    return frame


def dark_stage(frame: Image.Image) -> Image.Image:
    stage = Image.new("RGBA", FRAME_SIZE, (35, 32, 43, 255))
    draw = ImageDraw.Draw(stage)
    draw.rectangle((0, 65, FRAME_SIZE[0], FRAME_SIZE[1]), fill=(54, 49, 61, 255))
    draw.line((0, 65, FRAME_SIZE[0], 65), fill=(113, 102, 119, 255), width=1)
    stage.alpha_composite(frame)
    return stage.resize((FRAME_SIZE[0] * SCALE, FRAME_SIZE[1] * SCALE), Image.Resampling.NEAREST)


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    transparent_frames = [compose_frame(index) for index in range(1, 7)]

    sheet = Image.new("RGBA", (FRAME_SIZE[0] * 3, FRAME_SIZE[1] * 2), (0, 0, 0, 0))
    for index, frame in enumerate(transparent_frames):
        sheet.alpha_composite(frame, ((index % 3) * FRAME_SIZE[0], (index // 3) * FRAME_SIZE[1]))
    sheet.save(OUT / "basic-3-composite-sheet.png")

    dark_frames = [dark_stage(frame) for frame in transparent_frames]
    dark_frames[0].save(
        OUT / "basic-3-composite-preview.gif",
        save_all=True,
        append_images=dark_frames[1:],
        duration=FRAME_DURATIONS_MS,
        loop=0,
        disposal=2,
    )
    dark_frames[3].save(OUT / "basic-3-peak-preview.png")


if __name__ == "__main__":
    main()
