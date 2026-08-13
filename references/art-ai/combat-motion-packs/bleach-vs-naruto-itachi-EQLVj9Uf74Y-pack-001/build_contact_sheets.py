from __future__ import annotations

from pathlib import Path
from PIL import Image, ImageChops, ImageDraw, ImageFont, ImageStat


ROOT = Path(__file__).resolve().parent
FRAMES_ROOT = ROOT / "frames"
OUTPUT_ROOT = ROOT / "contact-sheets"

# Browser screenshot coordinates. Keep only the YouTube player and exclude the
# recommendations/title area. These captures are analysis-only and never enter
# the Unity runtime asset tree.
PLAYER_CROP = (62, 68, 843, 628)
GAMEPLAY_CROP = (76, 68, 810, 550)


def parse_time(path: Path) -> float:
    token = path.stem.split("-", 1)[1].removesuffix("s").replace("_", ".")
    return float(token)


def make_sheet(folder: Path, stride: int) -> None:
    files = sorted(folder.glob("*.png"))[::stride]
    if not files:
        return

    thumb_w, thumb_h = 360, 258
    label_h = 26
    columns = 4
    rows = (len(files) + columns - 1) // columns
    sheet = Image.new("RGB", (columns * thumb_w, rows * (thumb_h + label_h)), "#171717")
    draw = ImageDraw.Draw(sheet)
    font = ImageFont.load_default(size=16)

    for index, path in enumerate(files):
        frame = Image.open(path).convert("RGB").crop(PLAYER_CROP)
        frame.thumbnail((thumb_w, thumb_h), Image.Resampling.LANCZOS)
        x = (index % columns) * thumb_w
        y = (index // columns) * (thumb_h + label_h)
        sheet.paste(frame, (x, y))
        draw.text(
            (x + 8, y + thumb_h + 4),
            f"source frame {path.stem.split('-', 1)[0]} | {parse_time(path):.3f}s",
            fill="#f4f0e8",
            font=font,
        )

    OUTPUT_ROOT.mkdir(parents=True, exist_ok=True)
    sheet.save(OUTPUT_ROOT / f"{folder.name}-every-{stride}-frames.png", optimize=True)


def write_diff_report(folder: Path) -> None:
    files = sorted(folder.glob("*.png"))
    rows = ["frame,time_seconds,mean_abs_pixel_delta"]
    previous = None
    for index, path in enumerate(files):
        frame = Image.open(path).convert("RGB").crop(GAMEPLAY_CROP)
        if previous is None:
            delta = 0.0
        else:
            diff = ImageChops.difference(frame, previous)
            delta = sum(ImageStat.Stat(diff).mean) / 3.0
        rows.append(f"{index},{parse_time(path):.6f},{delta:.6f}")
        previous = frame
    (folder / "frame-deltas.csv").write_text("\n".join(rows) + "\n", encoding="utf-8")


def make_gif(folder: Path) -> None:
    files = sorted(folder.glob("*.png"))
    if not files:
        return
    frames = []
    for path in files:
        frame = Image.open(path).convert("RGB").crop(GAMEPLAY_CROP)
        frame.thumbnail((734, 482), Image.Resampling.LANCZOS)
        frames.append(frame)
    OUTPUT_ROOT.mkdir(parents=True, exist_ok=True)
    frames[0].save(
        OUTPUT_ROOT / f"{folder.name}-30fps.gif",
        save_all=True,
        append_images=frames[1:],
        duration=33,
        loop=0,
        disposal=2,
        optimize=False,
    )


def main() -> None:
    strides = {
        "w01-ground-entry": 3,
        "w02-close-impact": 2,
        "w03-crow-chain": 2,
        "w04-air-vortex": 2,
        "w05-finisher": 2,
    }
    for name, stride in strides.items():
        folder = FRAMES_ROOT / name
        make_sheet(folder, stride)
        write_diff_report(folder)
        make_gif(folder)


if __name__ == "__main__":
    main()
