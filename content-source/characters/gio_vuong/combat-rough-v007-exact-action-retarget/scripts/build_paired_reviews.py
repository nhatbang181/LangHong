from pathlib import Path
from PIL import Image, ImageDraw, ImageFont


ROOT = Path(r"D:\2D_Game_new\content-source\characters\gio_vuong\combat-rough-v007-exact-action-retarget")
CELL = 256
HEADER = 36
LABEL_W = 92
BG = (36, 39, 44, 255)
REF_BG = (96, 98, 96, 255)


def fit(image: Image.Image) -> Image.Image:
    image = image.convert("RGBA")
    bbox = image.getbbox()
    if bbox:
        image = image.crop(bbox)
    scale = min((CELL - 20) / image.width, (CELL - 20) / image.height)
    size = (max(1, round(image.width * scale)), max(1, round(image.height * scale)))
    return image.resize(size, Image.Resampling.NEAREST)


def place(canvas: Image.Image, image: Image.Image, x: int, y: int, background) -> None:
    panel = Image.new("RGBA", (CELL, CELL), background)
    image = fit(image)
    panel.alpha_composite(image, ((CELL - image.width) // 2, (CELL - image.height) // 2))
    canvas.alpha_composite(panel, (x, y))


def crop_grid(path: Path, rows: int, cols: int, occupied: int):
    image = Image.open(path).convert("RGBA")
    width = image.width // cols
    height = image.height // rows
    frames = []
    for index in range(occupied):
        col = index % cols
        row = index // cols
        frames.append(image.crop((col * width, row * height, (col + 1) * width, (row + 1) * height)))
    return frames


def build(action: str, ref_grid: tuple[int, int], count: int, processed: str, frame_prefix: str) -> None:
    action_root = ROOT / action
    refs = crop_grid(action_root / "references" / "motion-plate-authority.png", *ref_grid, count)
    outputs = [Image.open(action_root / "processed" / processed / f"{frame_prefix}-{i}.png") for i in range(1, count + 1)]
    canvas = Image.new("RGBA", (LABEL_W + CELL * count, HEADER + CELL * 2), BG)
    draw = ImageDraw.Draw(canvas)
    font = ImageFont.load_default()
    draw.text((8, 12), action.upper(), fill="white", font=font)
    draw.text((8, HEADER + CELL // 2), "REF", fill="white", font=font)
    draw.text((8, HEADER + CELL + CELL // 2), "OUTPUT", fill="white", font=font)
    for index, (ref, output) in enumerate(zip(refs, outputs)):
        x = LABEL_W + index * CELL
        place(canvas, ref, x, HEADER, REF_BG)
        place(canvas, output, x, HEADER + CELL, (0, 0, 0, 0))
        draw.text((x + 6, 12), f"F{index + 1:02d}", fill="white", font=font)
    review_dir = action_root / "review"
    review_dir.mkdir(parents=True, exist_ok=True)
    canvas.save(review_dir / "reference-vs-output.png")


build("run", (2, 4), 8, "candidate-v001", "run")
build("attack-1-sweep", (2, 4), 8, "candidate-v002", "attack")
build("attack-2-thrust", (2, 3), 5, "candidate-v002", "attack")
build("attack-3-lunge", (2, 3), 5, "candidate-v002", "attack")
