"""Read-only census of tracked-style Unity Assets by file extension.

The tool inspects the local UnityProject/Assets tree and writes a JSON report.
It does not modify, import, create, or approve game assets.
"""
from pathlib import Path
import json

SCRIPT_DIR = Path(__file__).resolve().parent
UNITY_ROOT = SCRIPT_DIR.parents[1]
ASSETS_ROOT = UNITY_ROOT / "Assets"
OUTPUT_PATH = UNITY_ROOT / "Docs" / "LEVEL1_UNITY_ASSET_TREE_CENSUS.json"

CATEGORIES = {
    "scenes": {".unity"},
    "prefabs": {".prefab"},
    "model_sources": {".fbx", ".obj", ".dae", ".glb", ".gltf"},
    "materials": {".mat"},
    "textures": {".png", ".tga", ".jpg", ".jpeg", ".webp", ".tif", ".tiff", ".exr", ".hdr"},
    "animation_clips": {".anim"},
    "animator_controllers": {".controller"},
    "terrain_data": {".asset"},
    "audio": {".wav", ".ogg", ".mp3", ".aiff"},
    "scripts": {".cs"},
    "shaders": {".shader", ".compute", ".hlsl", ".cginc"},
}


def census(assets_root):
    root = Path(assets_root)
    files = sorted(p for p in root.rglob("*") if p.is_file()) if root.is_dir() else []
    results = {}
    for category, extensions in CATEGORIES.items():
        matches = [p for p in files if p.suffix.lower() in extensions]
        results[category] = {
            "count": len(matches),
            "files": [p.relative_to(root).as_posix() for p in matches],
        }
    return {
        "scope": "Unity Assets directory file census only",
        "assets_root_exists": root.is_dir(),
        "total_files": len(files),
        "categories": results,
        "production_approval": "NOT_GRANTED",
        "limitations": [
            "File counts do not prove asset quality, validity, licensing, import success, or runtime behaviour.",
            "This report does not inspect assets stored outside the supplied Assets directory.",
            "A source generator or Editor tool is not a scene, prefab, model, or playable game asset.",
            "Unity Editor validation, Play Mode, Android build, and device QA remain separate.",
        ],
    }


def write_report(assets_root=ASSETS_ROOT, output_path=OUTPUT_PATH):
    report = census(assets_root)
    destination = Path(output_path)
    destination.parent.mkdir(parents=True, exist_ok=True)
    destination.write_text(json.dumps(report, indent=2), encoding="utf-8")
    return destination, report


if __name__ == "__main__":
    path, report = write_report()
    print(f"Unity Assets files: {report['total_files']}")
    for category, details in report["categories"].items():
        print(f"{category}: {details['count']}")
    print(f"Report: {path}")
    print("Production approval: NOT_GRANTED")
