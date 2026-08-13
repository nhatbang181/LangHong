#!/usr/bin/env python3
"""Create a deterministic costume palette variant without changing silhouettes."""

from __future__ import annotations

import argparse
import json
from pathlib import Path

from PIL import Image


UPPER_FILES = {
    "body-torso.png",
    "costume-upper-overlay.png",
    "arm-near-upper.png",
    "arm-far-upper.png",
}
LOWER_FILES = {
    "body-pelvis.png",
    "leg-near-upper.png",
    "leg-far-upper.png",
    "leg-near-lower-foot.png",
    "leg-far-lower-foot.png",
}


def is_skin(r: int, g: int, b: int) -> bool:
    return r > 105 and r > g * 1.08 and g > b * 0.92 and (r - b) > 22


def ramp(luma: float, dark: tuple[int, int, int], light: tuple[int, int, int]) -> tuple[int, int, int]:
    t = max(0.0, min(1.0, (luma - 28.0) / 205.0))
    return tuple(round(d + (hi - d) * t) for d, hi in zip(dark, light))


def recolor(image: Image.Image, filename: str) -> Image.Image:
    source = image.convert("RGBA")
    output = Image.new("RGBA", source.size)
    result: list[tuple[int, int, int, int]] = []

    for r, g, b, a in source.getdata():
        if a == 0 or is_skin(r, g, b):
            result.append((r, g, b, a))
            continue

        luma = 0.2126 * r + 0.7152 * g + 0.0722 * b
        if filename in UPPER_FILES:
            nr, ng, nb = ramp(luma, (25, 54, 57), (175, 211, 196))
        elif filename in LOWER_FILES:
            # Preserve clearly warm shoe/leather pixels while recoloring neutral trousers.
            if r > b * 1.25 and r > g * 1.08 and luma > 35:
                nr, ng, nb = ramp(luma, (50, 28, 22), (122, 76, 52))
            else:
                nr, ng, nb = ramp(luma, (20, 27, 45), (76, 91, 119))
        else:
            nr, ng, nb = r, g, b

        result.append((nr, ng, nb, a))

    output.putdata(result)
    return output


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--input", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--manifest", required=True, type=Path)
    parser.add_argument("--preview", type=Path)
    args = parser.parse_args()

    args.output.mkdir(parents=True, exist_ok=True)
    records = []
    images = []
    for source_path in sorted(args.input.glob("*.png")):
        source = Image.open(source_path).convert("RGBA")
        variant = recolor(source, source_path.name)
        destination = args.output / source_path.name
        variant.save(destination, optimize=True)
        records.append({
            "file": source_path.name,
            "size": list(source.size),
            "alphaPreserved": list(source.getchannel("A").getdata()) == list(variant.getchannel("A").getdata()),
        })
        images.append((source_path.name, variant))

    if args.preview:
        args.preview.parent.mkdir(parents=True, exist_ok=True)
        preview = Image.new("RGBA", (4 * 256, 3 * 256), (0, 0, 0, 0))
        semantic_order = [
            "head-base.png", "body-torso.png", "body-pelvis.png", "costume-upper-overlay.png",
            "arm-near-upper.png", "arm-near-lower-hand.png", "arm-far-upper.png", "arm-far-lower-hand.png",
            "leg-near-upper.png", "leg-near-lower-foot.png", "leg-far-upper.png", "leg-far-lower-foot.png",
        ]
        by_name = dict(images)
        for index, name in enumerate(semantic_order):
            preview.alpha_composite(by_name[name], ((index % 4) * 256, (index // 4) * 256))
        preview.save(args.preview, optimize=True)

    manifest = {
        "schemaVersion": 1,
        "variantId": "phase0_villager.skin_b.dusty_teal",
        "method": "deterministic_palette_remap",
        "silhouetteChanged": False,
        "runtimeEligible": False,
        "files": records,
    }
    args.manifest.parent.mkdir(parents=True, exist_ok=True)
    args.manifest.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
