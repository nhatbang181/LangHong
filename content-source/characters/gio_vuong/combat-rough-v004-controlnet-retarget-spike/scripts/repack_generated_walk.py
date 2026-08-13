from __future__ import annotations

from pathlib import Path

from PIL import Image


SOURCE = Path(
    r"D:\2D_Game_new\content-source\characters\gio_vuong"
    r"\combat-rough-v004-controlnet-retarget-spike\walk\raw"
    r"\walk-reference-conditioned-v001.png"
)
DESTINATION = SOURCE.with_name("walk-reference-conditioned-v001-repacked.png")

FRAME_COUNT = 8
CELL_WIDTH = 320
CELL_HEIGHT = 640
BOTTOM_MARGIN = 36
MAGENTA = (255, 0, 255, 255)


def is_foreground(pixel: tuple[int, int, int, int]) -> bool:
    red, green, blue, alpha = pixel
    return alpha > 16 and not (red > 185 and blue > 165 and green < 105)


def main() -> None:
    image = Image.open(SOURCE).convert("RGBA")
    active_columns: list[int] = []
    for x in range(image.width):
        if any(is_foreground(image.getpixel((x, y))) for y in range(image.height)):
            active_columns.append(x)

    runs: list[tuple[int, int]] = []
    if active_columns:
        start = previous = active_columns[0]
        for x in active_columns[1:]:
            if x - previous > 8:
                runs.append((start, previous + 1))
                start = x
            previous = x
        runs.append((start, previous + 1))

    if len(runs) != FRAME_COUNT:
        raise RuntimeError(f"Expected {FRAME_COUNT} foreground groups, found {len(runs)}: {runs}")

    sheet = Image.new("RGBA", (CELL_WIDTH * FRAME_COUNT, CELL_HEIGHT), MAGENTA)
    for index, (left, right) in enumerate(runs):
        ys = [
            y
            for x in range(left, right)
            for y in range(image.height)
            if is_foreground(image.getpixel((x, y)))
        ]
        top, bottom = min(ys), max(ys) + 1
        sprite = image.crop((left, top, right, bottom))
        if sprite.height > CELL_HEIGHT - 2 * BOTTOM_MARGIN:
            scale = (CELL_HEIGHT - 2 * BOTTOM_MARGIN) / sprite.height
            sprite = sprite.resize(
                (round(sprite.width * scale), round(sprite.height * scale)),
                Image.Resampling.LANCZOS,
            )
        x = index * CELL_WIDTH + (CELL_WIDTH - sprite.width) // 2
        y = CELL_HEIGHT - BOTTOM_MARGIN - sprite.height
        sheet.alpha_composite(sprite, (x, y))

    sheet.convert("RGB").save(DESTINATION)
    print(DESTINATION)


if __name__ == "__main__":
    main()
