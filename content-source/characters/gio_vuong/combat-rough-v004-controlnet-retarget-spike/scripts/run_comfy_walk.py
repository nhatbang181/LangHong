from __future__ import annotations

import argparse
import json
import shutil
import time
import urllib.error
import urllib.request
from pathlib import Path


COMFY = Path(r"C:\Users\nhatb\ComfyUI-Installs\LangHong-ControlNet-v0.28.0")
PACKAGE = Path(
    r"D:\2D_Game_new\content-source\characters\gio_vuong"
    r"\combat-rough-v004-controlnet-retarget-spike"
)
SERVER = "http://127.0.0.1:8188"

POSITIVE = (
    "one adult Vietnamese male 2D side-view game character, facing right, "
    "bald head, compact realistic 3.7-head body proportions, same identity and outfit as input image, "
    "black short-sleeve street shirt with gold ornamental trim and a narrow red inner stripe, "
    "straight black trousers, black shoes, carrying one long metal pig spear vertically behind his back, "
    "clear readable walking pose, exactly two arms and exactly two legs, single character, "
    "clean hand-painted pixel game sprite, crisp silhouette, solid magenta background"
)

NEGATIVE = (
    "front view, back view, facing left, extra person, duplicate body, extra arm, extra hand, extra leg, "
    "missing limb, fused limb, twisted torso, reversed feet, backward knee, deformed anatomy, floating weapon, "
    "two weapons, cropped body, touching border, photorealistic, 3d render, text, logo, scenery, shadow, blur"
)


def workflow(frame: int) -> dict:
    return {
        "1": {
            "class_type": "CheckpointLoaderSimple",
            "inputs": {"ckpt_name": "v1-5-pruned-emaonly.safetensors"},
        },
        "2": {
            "class_type": "CLIPTextEncode",
            "inputs": {"text": POSITIVE, "clip": ["1", 1]},
        },
        "3": {
            "class_type": "CLIPTextEncode",
            "inputs": {"text": NEGATIVE, "clip": ["1", 1]},
        },
        "4": {
            "class_type": "LoadImage",
            "inputs": {"image": "gio-vuong-exact-master-init.png"},
        },
        "5": {
            "class_type": "VAEEncode",
            "inputs": {"pixels": ["4", 0], "vae": ["1", 2]},
        },
        "6": {
            "class_type": "LoadImage",
            "inputs": {"image": f"walk-guide-{frame:02d}.png"},
        },
        "7": {
            "class_type": "Canny",
            "inputs": {"image": ["6", 0], "low_threshold": 0.20, "high_threshold": 0.55},
        },
        "8": {
            "class_type": "ControlNetLoader",
            "inputs": {"control_net_name": "control_v11p_sd15_canny.pth"},
        },
        "9": {
            "class_type": "ControlNetApplyAdvanced",
            "inputs": {
                "positive": ["2", 0],
                "negative": ["3", 0],
                "control_net": ["8", 0],
                "image": ["7", 0],
                "strength": 1.65,
                "start_percent": 0.0,
                "end_percent": 0.88,
                "vae": ["1", 2],
            },
        },
        "10": {
            "class_type": "KSampler",
            "inputs": {
                "model": ["1", 0],
                "seed": 840011 + frame,
                "steps": 22,
                "cfg": 7.0,
                "sampler_name": "dpmpp_2m",
                "scheduler": "karras",
                "positive": ["9", 0],
                "negative": ["9", 1],
                "latent_image": ["5", 0],
                "denoise": 1.0,
            },
        },
        "11": {
            "class_type": "VAEDecode",
            "inputs": {"samples": ["10", 0], "vae": ["1", 2]},
        },
        "12": {
            "class_type": "SaveImage",
            "inputs": {"images": ["11", 0], "filename_prefix": f"gio_vuong_v004/walk-{frame:02d}"},
        },
    }


def request_json(path: str, payload: dict | None = None) -> dict:
    data = None if payload is None else json.dumps(payload).encode("utf-8")
    request = urllib.request.Request(
        SERVER + path,
        data=data,
        headers={"Content-Type": "application/json"} if data is not None else {},
    )
    with urllib.request.urlopen(request, timeout=30) as response:
        return json.loads(response.read())


def wait_for_output(prompt_id: str, timeout_seconds: int = 900) -> Path:
    deadline = time.time() + timeout_seconds
    while time.time() < deadline:
        history = request_json(f"/history/{prompt_id}")
        item = history.get(prompt_id)
        if item:
            status = item.get("status", {})
            if status.get("status_str") == "error":
                raise RuntimeError(json.dumps(item, indent=2))
            images = item.get("outputs", {}).get("12", {}).get("images", [])
            if images:
                image = images[0]
                return COMFY / "output" / image.get("subfolder", "") / image["filename"]
        time.sleep(2)
    raise TimeoutError(f"Timed out waiting for prompt {prompt_id}")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--frames", default="1-8", help="Examples: 6 or 1,4,6 or 1-8")
    args = parser.parse_args()
    requested: list[int] = []
    for token in args.frames.split(","):
        token = token.strip()
        if "-" in token:
            start, end = (int(value) for value in token.split("-", 1))
            requested.extend(range(start, end + 1))
        else:
            requested.append(int(token))

    raw_dir = PACKAGE / "walk/raw"
    workflow_dir = PACKAGE / "walk/workflow"
    raw_dir.mkdir(parents=True, exist_ok=True)
    workflow_dir.mkdir(parents=True, exist_ok=True)

    for frame in requested:
        graph = workflow(frame)
        (workflow_dir / f"walk-{frame:02d}-api.json").write_text(
            json.dumps(graph, indent=2), encoding="utf-8"
        )
        response = request_json("/prompt", {"prompt": graph})
        source = wait_for_output(response["prompt_id"])
        destination = raw_dir / f"walk-{frame:02d}-raw.png"
        shutil.copy2(source, destination)
        print(destination)


if __name__ == "__main__":
    main()
