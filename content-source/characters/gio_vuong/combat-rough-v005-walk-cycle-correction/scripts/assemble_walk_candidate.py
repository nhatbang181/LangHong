from pathlib import Path
from PIL import Image


ROOT = Path(__file__).resolve().parents[1]
FIRST_HALF_SOURCE = Path(
    r"C:\Users\nhatb\.codex\generated_images\019fe66a-7185-78c3-902a-c406c3592e6f\exec-aaa9aa8d-c540-444e-82b1-a4e841a59034.png"
)
SECOND_HALF_SOURCE = Path(
    r"C:\Users\nhatb\.codex\generated_images\019fe66a-7185-78c3-902a-c406c3592e6f\exec-6e834fcf-d379-4142-aaab-ecd3febc20d2.png"
)
OUTPUT = ROOT / "walk" / "raw" / "walk-v005-assembled-2x4.png"


def cells(image: Image.Image, rows: int, cols: int):
    cell_w = image.width // cols
    cell_h = image.height // rows
    return [
        image.crop((col * cell_w, row * cell_h, (col + 1) * cell_w, (row + 1) * cell_h))
        for row in range(rows)
        for col in range(cols)
    ]


def main() -> None:
    first_sheet = Image.open(FIRST_HALF_SOURCE).convert("RGB")
    second_sheet = Image.open(SECOND_HALF_SOURCE).convert("RGB")
    first = cells(first_sheet, 2, 4)[:4]
    second = cells(second_sheet, 2, 2)

    cell_w, cell_h = first[0].size
    if any(frame.size != (cell_w, cell_h) for frame in second):
        second = [frame.resize((cell_w, cell_h), Image.Resampling.LANCZOS) for frame in second]

    output = Image.new("RGB", (cell_w * 4, cell_h * 2), (255, 0, 255))
    for index, frame in enumerate(first + second):
        row, col = divmod(index, 4)
        output.paste(frame, (col * cell_w, row * cell_h))

    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    output.save(OUTPUT)
    print(OUTPUT)


if __name__ == "__main__":
    main()
