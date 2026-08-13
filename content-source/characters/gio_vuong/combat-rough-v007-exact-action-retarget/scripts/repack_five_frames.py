from pathlib import Path
import sys
from PIL import Image


if len(sys.argv) != 3:
    raise SystemExit("usage: repack_five_frames.py INPUT OUTPUT")

source_path = Path(sys.argv[1])
output_path = Path(sys.argv[2])
source = Image.open(source_path).convert("RGB")
cell_w = source.width // 3
cell_h = source.height // 2
output = Image.new("RGB", (cell_w * 5, cell_h), (255, 0, 255))

for index in range(5):
    col = index % 3
    row = index // 3
    frame = source.crop((col * cell_w, row * cell_h, (col + 1) * cell_w, (row + 1) * cell_h))
    output.paste(frame, (index * cell_w, 0))

output_path.parent.mkdir(parents=True, exist_ok=True)
output.save(output_path)
