"""Read-only inventory and truthful manifest-template helper for Thornmaw deliveries.

The input folder is an external artist handoff, not Unity Assets. This tool never
copies, imports, renames, or overwrites delivered art. A generated template is
intentionally incomplete and cannot pass the production provenance gate.
"""
from pathlib import Path
import argparse
import hashlib
import json
import sys

ASSET_ID = "thornmaw-boar"
REQUIRED_CLIPS = ("Idle", "Walk", "Run", "Charge", "Attack", "Hit",
                  "Retreat", "Turn_L", "Turn_R", "Stagger")
BLOCKED_MARKERS = ("blockout", "starter", "placeholder", "proxy", "greybox", "graybox")
IMAGE_EXTS = {".png", ".tif", ".tiff", ".exr", ".jpg", ".jpeg", ".tga", ".webp"}
MODEL_EXTS = {".fbx", ".glb", ".gltf", ".obj"}
SOURCE_EXTS = {".blend", ".ma", ".mb", ".max", ".ztl", ".abc"}


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def safe_files(root):
    root = root.resolve()
    for path in sorted(root.rglob("*")):
        if not path.is_file():
            continue
        resolved = path.resolve()
        try:
            resolved.relative_to(root)
        except ValueError:
            continue
        rel = path.relative_to(root).as_posix()
        lowered = (rel + path.stem).lower()
        is_staging = any(marker in lowered for marker in BLOCKED_MARKERS)
        yield path, rel, is_staging


def inventory(root):
    files = []
    for path, rel, is_staging in safe_files(root):
        suffix = path.suffix.lower()
        category = ("staging_reference_or_blockout" if is_staging else
                    "editable_source" if suffix in SOURCE_EXTS else
                    "unity_model_export" if suffix in MODEL_EXTS else
                    "texture" if suffix in IMAGE_EXTS else
                    "other")
        files.append({"path": rel, "sha256": sha256(path), "category": category,
                      "bytes": path.stat().st_size})
    return files


def make_template(files):
    source_files = [{"path": item["path"], "sha256": item["sha256"]}
                    for item in files if item["category"] == "editable_source"]
    return {
        "asset_id": ASSET_ID,
        "creator": "REPLACE_WITH_VERIFIED_CREATOR_OR_RIGHTS_HOLDER",
        "source_project": "REPLACE_WITH_ACTUAL_EDITABLE_SOURCE_PROJECT",
        "license": {
            "name": "REPLACE_WITH_EXACT_LICENSE_OR_SIGNED_PERMISSION",
            "commercial_use": False,
            "redistribution_in_game": False,
            "modification_allowed": False,
            "mobile_distribution": False,
            "attribution_required": True,
            "attribution_text": "REPLACE_IF_REQUIRED"
        },
        "source_files": source_files,
        "provenance_evidence": []
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--delivery-root", required=True, type=Path,
                        help="External handoff folder containing source/unity/textures/animation/evidence.")
    parser.add_argument("--write-template", action="store_true",
                        help="Create manifest.json only if absent; never overwrite.")
    args = parser.parse_args()
    root = args.delivery_root.resolve()
    if not root.is_dir():
        print(f"FAIL: delivery folder does not exist: {root}")
        return 2

    files = inventory(root)
    counts = {}
    for item in files:
        counts[item["category"]] = counts.get(item["category"], 0) + 1
    print(f"Asset: {ASSET_ID}")
    print(f"External delivery files inventoried: {len(files)}")
    for category in ("editable_source", "unity_model_export", "texture",
                     "staging_reference_or_blockout", "other"):
        print(f"  {category}: {counts.get(category, 0)}")
    for item in files:
        print(f"FILE {item['category']} {item['path']} sha256={item['sha256']} bytes={item['bytes']}")

    manifest_path = root / "manifest.json"
    if args.write_template:
        if manifest_path.exists():
            print("NOT WRITTEN: manifest.json already exists; existing artist data preserved.")
            return 3
        manifest_path.write_text(json.dumps(make_template(files), indent=2) + chr(10),
                                 encoding="utf-8")
        print("CREATED INCOMPLETE manifest.json template; rights/evidence fields require truthful completion.")
    else:
        print("READ-ONLY: no files were created or changed.")

    missing = []
    if not any(x["category"] == "editable_source" for x in files):
        missing.append("editable native source project")
    if not any(x["category"] == "unity_model_export" for x in files):
        missing.append("Unity model interchange export (FBX/GLB/glTF/OBJ)")
    if not any(x["category"] == "texture" for x in files):
        missing.append("authored texture maps")
    staging_count = counts.get("staging_reference_or_blockout", 0)
    if staging_count:
        print(f"NOTE: {staging_count} staging/reference/blockout file(s) are listed separately and are not counted as production deliverables.")
    if missing:
        print("DELIVERY GAPS: " + "; ".join(missing))
    print("REQUIRED CLIPS: " + ", ".join(REQUIRED_CLIPS))
    print("LIMIT: inventory and hashes do not verify authorship, licence rights, rig quality, animation content, Unity import, or production approval.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
