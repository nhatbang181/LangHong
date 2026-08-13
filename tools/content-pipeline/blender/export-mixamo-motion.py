#!/usr/bin/env python3
"""Export a Mixamo-style FBX action as neutral sampled motion data.

Run this script through Blender, not system Python. The output deliberately keeps
all three local rotation axes so a reviewed 2D retarget mapping can choose the
correct projection without baking an unverified gameplay animation.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import math
import sys
from pathlib import Path

import bpy


SEMANTIC_BONES = {
    "root": ("mixamorig:Hips", "Hips"),
    "spine": ("mixamorig:Spine", "Spine"),
    "chest": ("mixamorig:Spine2", "Spine2", "mixamorig:Spine1", "Spine1"),
    "neck": ("mixamorig:Neck", "Neck"),
    "head": ("mixamorig:Head", "Head"),
    "upper_arm_left": ("mixamorig:LeftArm", "LeftArm"),
    "lower_arm_left": ("mixamorig:LeftForeArm", "LeftForeArm"),
    "hand_left": ("mixamorig:LeftHand", "LeftHand"),
    "upper_arm_right": ("mixamorig:RightArm", "RightArm"),
    "lower_arm_right": ("mixamorig:RightForeArm", "RightForeArm"),
    "hand_right": ("mixamorig:RightHand", "RightHand"),
    "upper_leg_left": ("mixamorig:LeftUpLeg", "LeftUpLeg"),
    "lower_leg_left": ("mixamorig:LeftLeg", "LeftLeg"),
    "foot_left": ("mixamorig:LeftFoot", "LeftFoot"),
    "upper_leg_right": ("mixamorig:RightUpLeg", "RightUpLeg"),
    "lower_leg_right": ("mixamorig:RightLeg", "RightLeg"),
    "foot_right": ("mixamorig:RightFoot", "RightFoot"),
}


def parse_args() -> argparse.Namespace:
    argv = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--input", required=True, type=Path, help="Mixamo-style FBX input")
    parser.add_argument("--output", required=True, type=Path, help="Output motion-source JSON")
    parser.add_argument("--fps", type=float, default=12.0, help="Sampling rate for presentation reference")
    parser.add_argument("--action", help="Optional Blender action name; defaults to the imported active action")
    parser.add_argument("--source-id", required=True, help="Stable source animation ID")
    parser.add_argument("--source-url", required=True, help="Acquisition page or source record URL")
    parser.add_argument("--source-license", required=True, help="License/terms label recorded at acquisition")
    parser.add_argument("--rights-note", required=True, help="Human-readable rights/provenance note")
    return parser.parse_args(argv)


def import_fbx(path: Path) -> None:
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    if hasattr(bpy.ops.wm, "fbx_import"):
        bpy.ops.wm.fbx_import(filepath=str(path))
    else:
        bpy.ops.import_scene.fbx(filepath=str(path))


def find_armature() -> bpy.types.Object:
    armatures = [obj for obj in bpy.context.scene.objects if obj.type == "ARMATURE"]
    if not armatures:
        raise RuntimeError("Imported FBX contains no armature")
    return max(armatures, key=lambda obj: len(obj.pose.bones))


def choose_action(armature: bpy.types.Object, requested: str | None) -> bpy.types.Action:
    if requested:
        action = bpy.data.actions.get(requested)
        if action is None:
            raise RuntimeError(f"Action not found: {requested}")
    else:
        action = armature.animation_data.action if armature.animation_data else None
        if action is None and bpy.data.actions:
            action = bpy.data.actions[0]
        if action is None:
            raise RuntimeError("Imported FBX contains no animation action")
    if armature.animation_data is None:
        armature.animation_data_create()
    armature.animation_data.action = action
    return action


def resolve_bones(armature: bpy.types.Object) -> dict[str, str]:
    available = armature.pose.bones
    resolved: dict[str, str] = {}
    for semantic, candidates in SEMANTIC_BONES.items():
        match = next((name for name in candidates if available.get(name) is not None), None)
        if match:
            resolved[semantic] = match
    required = {"root", "chest", "upper_arm_left", "upper_arm_right", "upper_leg_left", "upper_leg_right"}
    missing = sorted(required.difference(resolved))
    if missing:
        raise RuntimeError("Required Mixamo bones are missing: " + ", ".join(missing))
    return resolved


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return "sha256:" + digest.hexdigest()


def rounded(values) -> list[float]:
    return [round(float(value), 6) for value in values]


def sample_motion(
    armature: bpy.types.Object,
    action: bpy.types.Action,
    bones: dict[str, str],
    target_fps: float,
) -> tuple[float, list[dict]]:
    scene = bpy.context.scene
    source_fps = scene.render.fps / scene.render.fps_base
    start, end = action.frame_range
    duration = max(0.0, (end - start) / source_fps)
    sample_count = max(2, int(math.ceil(duration * target_fps)) + 1)
    samples: list[dict] = []

    for index in range(sample_count):
        normalized = index / (sample_count - 1)
        frame = start + (end - start) * normalized
        base_frame = math.floor(frame)
        scene.frame_set(base_frame, subframe=frame - base_frame)
        tracks = {}
        for semantic, bone_name in bones.items():
            bone = armature.pose.bones[bone_name]
            euler = bone.rotation_quaternion.to_euler("XYZ") if bone.rotation_mode == "QUATERNION" else bone.rotation_euler
            tracks[semantic] = {
                "sourceBone": bone_name,
                "localPosition": rounded(bone.location),
                "localEulerDegrees": rounded(math.degrees(value) for value in euler),
                "localScale": rounded(bone.scale),
            }
        samples.append(
            {
                "timeSeconds": round(duration * normalized, 6),
                "normalizedTime": round(normalized, 6),
                "tracks": tracks,
            }
        )
    return duration, samples


def main() -> int:
    args = parse_args()
    input_path = args.input.resolve()
    output_path = args.output.resolve()
    if not input_path.is_file():
        raise FileNotFoundError(input_path)
    if args.fps <= 0:
        raise ValueError("--fps must be positive")

    import_fbx(input_path)
    armature = find_armature()
    action = choose_action(armature, args.action)
    bones = resolve_bones(armature)
    duration, samples = sample_motion(armature, action, bones, args.fps)

    record = {
        "schemaVersion": 1,
        "recordType": "neutral_3d_motion_source",
        "status": "motion_reference_pending_2d_projection_and_human_review",
        "runtimeEligible": False,
        "source": {
            "sourceId": args.source_id,
            "fileName": input_path.name,
            "fileSha256": sha256(input_path),
            "url": args.source_url,
            "license": args.source_license,
            "rightsNote": args.rights_note,
        },
        "sampling": {
            "action": action.name,
            "durationSeconds": round(duration, 6),
            "fps": args.fps,
            "sampleCount": len(samples),
            "rotationAxes": "local XYZ retained; 2D projection is intentionally not inferred",
        },
        "resolvedBones": bones,
        "samples": samples,
    }
    output_path.parent.mkdir(parents=True, exist_ok=True)
    output_path.write_text(json.dumps(record, indent=2) + "\n", encoding="utf-8")
    print(output_path)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
