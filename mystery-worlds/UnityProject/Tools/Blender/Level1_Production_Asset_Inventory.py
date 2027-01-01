"""Inventory Level 1 production packages and staging GLB exports.

This tool is read-only with respect to source assets. It writes CSV/JSON
inventory reports and never upgrades a file-presence result to production approval.
Run with Python 3.10+; no Blender API is required.
"""
from pathlib import Path
import csv
import hashlib
import json

SCRIPT_DIR = Path(__file__).resolve().parent
UNITY_ROOT = SCRIPT_DIR.parents[1]
ART_ROOT = UNITY_ROOT / "Assets" / "MysteryWorlds" / "Art"
CHARACTER_ROOT = ART_ROOT / "Characters"
EGG_ROOT = ART_ROOT / "Rewards" / "GoldenEgg"
STAGING_ROOT = ART_ROOT / "BlockoutImports"
OUTPUT_DIR = UNITY_ROOT / "Assets" / "MysteryWorlds" / "Reports"

CREATURES = (
    ("Thornmaw Boar", "thornmaw-boar", "ThornmawBoar"),
    ("Mirefang Crocodile", "mirefang-crocodile", "MirefangCrocodile"),
    ("Canopy Prowler", "canopy-prowler", "CanopyProwler"),
    ("Venomcrest Serpent", "venomcrest-serpent", "VenomcrestSerpent"),
    ("Stonehide Bear", "stonehide-bear", "StonehideBear"),
    ("Webveil Spider", "webveil-spider", "WebveilSpider"),
    ("Emberclaw Scorpion", "emberclaw-scorpion", "EmberclawScorpion"),
    ("Mistfang Wolf", "mistfang-wolf", "MistfangWolf"),
    ("Cliffstorm Eagle", "cliffstorm-eagle", "CliffstormEagle"),
    ("Rootbreaker Ram", "rootbreaker-ram", "RootbreakerRam"),
    ("Deepwater Guardian", "deepwater-guardian", "DeepwaterGuardian"),
    ("Nightglass Panther", "nightglass-panther", "NightglassPanther"),
    ("Ironback Monitor", "ironback-monitor", "IronbackMonitor"),
    ("Rock Titan", "rock-titan", "RockTitan"),
)
CATEGORIES = {
    "model_source": {".fbx", ".obj", ".dae", ".glb", ".gltf"},
    "authoring_scene": {".blend"},
    "prefab": {".prefab"},
    "material": {".mat"},
    "texture": {".png", ".tga", ".jpg", ".jpeg", ".webp", ".tif", ".tiff", ".exr"},
    "animation_clip": {".anim"},
    "animator_controller": {".controller"},
}
GENERATOR_SUFFIX = "_Blockout_Generator.py"


def files_with_extensions(folder, extensions):
    if not folder.is_dir():
        return []
    return sorted(
        path for path in folder.rglob("*")
        if path.is_file() and path.suffix.lower() in extensions
    )


def describe(paths):
    return {
        "count": len(paths),
        "files": [str(path) for path in paths],
        "bytes": sum(path.stat().st_size for path in paths),
    }


def inventory():
    rows = []
    for name, creature_id, folder_name in CREATURES:
        folder = CHARACTER_ROOT / folder_name
        categories = {
            key: describe(files_with_extensions(folder, extensions))
            for key, extensions in CATEGORIES.items()
        }
        missing = [key for key, info in categories.items() if info["count"] == 0]
        generator = SCRIPT_DIR / (folder_name + GENERATOR_SUFFIX)
        stage_file = STAGING_ROOT / (folder_name + "_Blockout.glb")
        rows.append({
            "step": len(rows) + 1,
            "asset": name,
            "asset_id": creature_id,
            "production_folder": str(folder),
            "production_categories": categories,
            "missing_categories": missing,
            "generator_source_present": generator.is_file(),
            "staging_glb_present": stage_file.is_file(),
            "staging_glb_bytes": stage_file.stat().st_size if stage_file.is_file() else 0,
            "staging_glb_sha256": hashlib.sha256(stage_file.read_bytes()).hexdigest() if stage_file.is_file() else "",
            "status": "PACKAGE_FILES_PRESENT_REVIEW_REQUIRED" if not missing else "BLOCKED_MISSING_" + "_".join(missing).upper(),
        })

    egg_categories = {
        "model_source": describe(files_with_extensions(EGG_ROOT, CATEGORIES["model_source"])),
        "prefab": describe(files_with_extensions(EGG_ROOT, CATEGORIES["prefab"])),
        "material": describe(files_with_extensions(EGG_ROOT, CATEGORIES["material"])),
        "texture": describe(files_with_extensions(EGG_ROOT, CATEGORIES["texture"])),
        "animation_clip": describe(files_with_extensions(EGG_ROOT, CATEGORIES["animation_clip"])),
        "animator_controller": describe(files_with_extensions(EGG_ROOT, CATEGORIES["animator_controller"])),
    }
    exact_prefab = EGG_ROOT / "PF_GoldenEgg.prefab"
    exact_vfx = EGG_ROOT / "VFX" / "VFX_GoldenEggReveal.prefab"
    egg_missing = [key for key, info in egg_categories.items() if info["count"] == 0]
    if not exact_prefab.is_file():
        egg_missing.append("exact_reward_prefab")
    if not exact_vfx.is_file():
        egg_missing.append("exact_reveal_vfx_prefab")
    egg = {
        "step": 15,
        "asset": "Golden Egg",
        "asset_id": "golden-egg",
        "production_folder": str(EGG_ROOT),
        "production_categories": egg_categories,
        "exact_reward_prefab_present": exact_prefab.is_file(),
        "exact_reveal_vfx_prefab_present": exact_vfx.is_file(),
        "missing_categories": egg_missing,
        "generator_source_present": (SCRIPT_DIR / ("GoldenEgg" + GENERATOR_SUFFIX)).is_file(),
        "staging_glb_present": (STAGING_ROOT / "GoldenEgg_Blockout.glb").is_file(),
        "staging_glb_bytes": (STAGING_ROOT / "GoldenEgg_Blockout.glb").stat().st_size if (STAGING_ROOT / "GoldenEgg_Blockout.glb").is_file() else 0,
        "staging_glb_sha256": hashlib.sha256((STAGING_ROOT / "GoldenEgg_Blockout.glb").read_bytes()).hexdigest() if (STAGING_ROOT / "GoldenEgg_Blockout.glb").is_file() else "",
        "status": "PACKAGE_FILES_PRESENT_REVIEW_REQUIRED" if not egg_missing else "BLOCKED_MISSING_" + "_".join(egg_missing).upper(),
    }
    rows.append(egg)
    return rows


def write_reports(rows, output_dir=OUTPUT_DIR):
    output_dir.mkdir(parents=True, exist_ok=True)
    json_path = output_dir / "Level1_Production_Asset_Inventory.json"
    csv_path = output_dir / "Level1_Production_Asset_Inventory.csv"
    summary = {
        "scope": "read-only file inventory; not production approval",
        "production_assets_checked": len(rows),
        "packages_with_missing_categories": sum(bool(row["missing_categories"]) for row in rows),
        "staging_glbs_present": sum(bool(row["staging_glb_present"]) for row in rows),
        "generator_sources_present": sum(bool(row["generator_source_present"]) for row in rows),
        "assets": rows,
        "limitations": [
            "File presence does not prove valid mesh geometry, UVs, PBR quality, rigging, animation, licensing, or Unity import.",
            "A Blender authoring scene is source material only and is not counted as an imported Unity model.",
            "A staging GLB is a blockout candidate, not a production model or playable prefab.",
            "Unity Editor audits, Play Mode, Android build, and physical-device QA remain separate gates.",
        ],
    }
    json_path.write_text(json.dumps(summary, indent=2), encoding="utf-8")
    fields = ("step", "asset", "asset_id", "status", "missing_categories",
              "generator_source_present", "staging_glb_present", "staging_glb_bytes",
              "staging_glb_sha256", "production_folder")
    with csv_path.open("w", newline="", encoding="utf-8") as stream:
        writer = csv.DictWriter(stream, fieldnames=fields)
        writer.writeheader()
        for row in rows:
            flat = dict(row)
            flat["missing_categories"] = ";".join(row["missing_categories"])
            writer.writerow({key: flat.get(key, "") for key in fields})
    return csv_path, json_path


def main():
    rows = inventory()
    csv_path, json_path = write_reports(rows)
    print(f"Level 1 packages inventoried: {len(rows)}")
    print("Packages with missing categories:", sum(bool(row["missing_categories"]) for row in rows))
    print("Staging GLB files present:", sum(bool(row["staging_glb_present"]) for row in rows))
    print("Generator sources present:", sum(bool(row["generator_source_present"]) for row in rows))
    print("CSV:", csv_path)
    print("JSON:", json_path)
    print("This is a file inventory only; it does not grant production approval.")


if __name__ == "__main__":
    main()
