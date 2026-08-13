#!/usr/bin/env python3
"""Transfer a locked whole-body palette variant to complete animation frames.

The mapping is learned from a source/variant pair with identical alpha. Each opaque
animation pixel is matched to the nearest source-palette colour and receives the
corresponding most-common variant colour. Alpha and geometry are never changed.
"""

from __future__ import annotations

import argparse
import hashlib
import json
from collections import Counter, defaultdict
from pathlib import Path

from PIL import Image


def image_data(image: Image.Image):
    return image.get_flattened_data()


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return f"sha256:{digest.hexdigest()}"


def load_rgba(path: Path) -> Image.Image:
    return Image.open(path).convert("RGBA")


def learn_palette(source: Image.Image, variant: Image.Image) -> dict[tuple[int, int, int], tuple[int, int, int]]:
    if source.size != variant.size:
        raise ValueError("Reference source and variant must have identical dimensions.")
    if list(image_data(source.getchannel("A"))) != list(image_data(variant.getchannel("A"))):
        raise ValueError("Reference source and variant must have identical alpha silhouettes.")

    candidates: dict[tuple[int, int, int], Counter[tuple[int, int, int]]] = defaultdict(Counter)
    for src, dst in zip(image_data(source), image_data(variant)):
        if src[3] == 0:
            continue
        candidates[src[:3]][dst[:3]] += 1
    return {src: counts.most_common(1)[0][0] for src, counts in candidates.items()}


def nearest_color(color: tuple[int, int, int], palette: tuple[tuple[int, int, int], ...]) -> tuple[int, int, int]:
    return min(
        palette,
        key=lambda item: 3 * (color[0] - item[0]) ** 2
        + 4 * (color[1] - item[1]) ** 2
        + 2 * (color[2] - item[2]) ** 2,
    )


def transfer(image: Image.Image, mapping: dict[tuple[int, int, int], tuple[int, int, int]]) -> Image.Image:
    palette = tuple(mapping)
    resolved: dict[tuple[int, int, int], tuple[int, int, int]] = {}
    output = Image.new("RGBA", image.size)
    pixels: list[tuple[int, int, int, int]] = []
    for r, g, b, a in image_data(image):
        if a == 0:
            pixels.append((0, 0, 0, 0))
            continue
        color = (r, g, b)
        destination_color = resolved.get(color)
        if destination_color is None:
            source_color = nearest_color(color, palette)
            destination_color = mapping[source_color]
            resolved[color] = destination_color
        nr, ng, nb = destination_color
        pixels.append((nr, ng, nb, a))
    output.putdata(pixels)
    return output


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--reference-source", required=True, type=Path)
    parser.add_argument("--reference-variant", required=True, type=Path)
    parser.add_argument("--input", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--manifest", required=True, type=Path)
    parser.add_argument("--variant-id", required=True)
    args = parser.parse_args()

    reference_source = load_rgba(args.reference_source)
    reference_variant = load_rgba(args.reference_variant)
    mapping = learn_palette(reference_source, reference_variant)
    args.output.mkdir(parents=True, exist_ok=True)

    records = []
    for source_path in sorted(args.input.glob("*.png")):
        if source_path.name in {"raw-sheet.png", "raw-sheet-clean.png", "sheet-transparent.png"}:
            continue
        source = load_rgba(source_path)
        variant = transfer(source, mapping)
        destination = args.output / source_path.name
        variant.save(destination, optimize=True)
        alpha_preserved = list(image_data(source.getchannel("A"))) == list(image_data(variant.getchannel("A")))
        if not alpha_preserved:
            raise ValueError(f"Alpha changed for {source_path.name}.")
        records.append(
            {
                "source": str(source_path),
                "sourceSha256": sha256(source_path),
                "output": str(destination),
                "outputSha256": sha256(destination),
                "size": list(source.size),
                "alphaPreserved": True,
            }
        )

    manifest = {
        "schemaVersion": 1,
        "variantId": args.variant_id,
        "operation": "deterministic_reference_palette_transfer",
        "referenceSource": str(args.reference_source),
        "referenceSourceSha256": sha256(args.reference_source),
        "referenceVariant": str(args.reference_variant),
        "referenceVariantSha256": sha256(args.reference_variant),
        "silhouetteChanged": False,
        "paletteEntryCount": len(mapping),
        "files": records,
        "runtimeEligible": False,
    }
    args.manifest.parent.mkdir(parents=True, exist_ok=True)
    args.manifest.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
