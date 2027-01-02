"""Read-only preflight for all 15 Level 1 artist delivery packages.

Scans an external handoff directory; never copies/imports assets into Unity and
never approves licences or production quality. Empty files and staging-labelled
files do not satisfy deliverable categories.
"""
from pathlib import Path
import argparse
import json
import sys

PACKAGES = (
    ("thornmaw-boar", "creature"),
    ("mirefang-crocodile", "creature"),
    ("canopy-prowler", "creature"),
    ("venomcrest-serpent", "creature"),
    ("stonehide-bear", "creature"),
    ("webveil-spider", "creature"),
    ("emberclaw-scorpion", "creature"),
    ("mistfang-wolf", "creature"),
    ("cliffstorm-eagle", "creature"),
    ("rootbreaker-ram", "creature"),
    ("deepwater-guardian", "creature"),
    ("nightglass-panther", "creature"),
    ("ironback-monitor", "creature"),
    ("rock-titan", "creature"),
    ("golden-egg", "reward"),
)
SOURCE_EXTS = {".blend", ".ma", ".mb", ".max", ".ztl", ".abc"}
MODEL_EXTS = {".fbx", ".glb", ".gltf"}
TEXTURE_EXTS = {".png", ".tga", ".jpg", ".jpeg", ".tif", ".tiff", ".exr", ".webp"}
BLOCKED_MARKERS = ("blockout", "starter", "placeholder", "proxy", "greybox", "graybox")


def classify(path):
    lowered = path.as_posix().lower()
    if any(marker in lowered for marker in BLOCKED_MARKERS):
        return "staging_or_placeholder"
    ext = path.suffix.lower()
    if ext in SOURCE_EXTS:
        return "editable_source"
    if ext in MODEL_EXTS:
        return "model_export"
    if ext == ".prefab":
        return "prefab"
    if ext == ".mat":
        return "material"
    if ext in TEXTURE_EXTS:
        return "texture"
    if ext == ".anim":
        return "animation_clip"
    if ext == ".controller":
        return "animator_controller"
    return "other"


def inspect_package(root, asset_id, kind):
    folder = root / asset_id
    files = []
    if folder.is_dir():
        for path in sorted(folder.rglob("*")):
            if path.is_file() and path.stat().st_size > 0:
                files.append({
                    "path": path.relative_to(folder).as_posix(),
                    "category": classify(path.relative_to(folder)),
                    "bytes": path.stat().st_size,
                })
    categories = {item["category"] for item in files}
    required = {
        "editable_source", "model_export", "prefab", "material",
        "texture", "animation_clip", "animator_controller",
    }
    if kind == "reward":
        required.add("vfx_prefab")
    # Golden Egg reveal VFX is a separately named prefab.
    if kind == "reward" and any(
        item["category"] == "prefab" and "VFX_GoldenEggReveal" in item["path"]
        for item in files
    ):
        categories.add("vfx_prefab")
    missing = sorted(required - categories)
    manifest = folder / "Licences" / "asset-provenance.json"
    return {
        "asset_id": asset_id,
        "kind": kind,
        "folder_exists": folder.is_dir(),
        "file_count": len(files),
        "files": files,
        "missing_categories": missing,
        "provenance_manifest_present": manifest.is_file() and manifest.stat().st_size > 0,
        "preflight_complete": not missing and manifest.is_file() and manifest.stat().st_size > 0,
    }


def audit(delivery_root):
    results = [inspect_package(delivery_root, asset_id, kind)
               for asset_id, kind in PACKAGES]
    return {
        "scope": "external_artist_delivery_preflight_only",
        "packages_checked": len(results),
        "packages_structurally_complete": sum(x["preflight_complete"] for x in results),
        "packages": results,
        "limitations": [
            "Does not verify creator identity, ownership, licence terms, or legal permission.",
            "Does not verify topology, UV quality, rigging, skinning, animation quality, or visual realism.",
            "Does not import into Unity, compile, run Play Mode, build Android, or test a device.",
            "A present provenance manifest must still pass validate_level1_asset_provenance.py and human rights review.",
        ],
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--delivery-root", required=True, type=Path,
                        help="External folder containing one subfolder per exact asset ID.")
    parser.add_argument("--write-report", type=Path,
                        help="Optional JSON report destination; must be outside the Unity Assets tree.")
    args = parser.parse_args()
    root = args.delivery_root.resolve()
    if not root.is_dir():
        print(f"FAIL: delivery root does not exist: {root}")
        return 2
    result = audit(root)
    print(f"Level 1 external packages checked: {result['packages_checked']}")
    print(f"Structurally complete handoffs: {result['packages_structurally_complete']}/15")
    for item in result["packages"]:
        state = "PREFLIGHT COMPLETE — HUMAN REVIEW REQUIRED" if item["preflight_complete"] else "BLOCKED"
        print(f"{state}: {item['asset_id']}")
        if not item["folder_exists"]:
            print("  - missing package folder")
        for missing in item["missing_categories"]:
            print(f"  - missing non-empty deliverable category: {missing}")
        if not item["provenance_manifest_present"]:
            print("  - missing non-empty Licences/asset-provenance.json")
    if args.write_report:
        destination = args.write_report.resolve()
        if "Assets" in destination.parts:
            print("FAIL: report destination must not be inside a Unity Assets folder.")
            return 2
        destination.parent.mkdir(parents=True, exist_ok=True)
        destination.write_text(json.dumps(result, indent=2) + chr(10), encoding="utf-8")
        print(f"Report written: {destination}")
    print("LIMIT: preflight completeness is not production approval or licence verification.")
    return 0 if result["packages_structurally_complete"] == 15 else 1


if __name__ == "__main__":
    sys.exit(main())
