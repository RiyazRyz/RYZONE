"""MYSTERY WORLDS — Level 1 blockout batch exporter for Blender 4.x.

Runs the existing 14 creature + Golden Egg blockout generators in one Blender
session and exports GLB files into a clearly separated staging folder.

IMPORTANT:
- These are silhouette/blockout previews, NOT production-ready assets.
- This script does not create rigs, animation clips, production UVs, baked PBR
  maps, LODs, colliders, Unity prefabs, or VFX.
- It never writes into the production Characters/<Creature> folders.
- Run from Blender's Scripting workspace or:
    blender --background --python Level1_Blockout_Batch_Exporter.py
"""

from pathlib import Path
import re
import struct
import traceback
import bpy

SCRIPT_DIR = Path(__file__).resolve().parent
UNITY_ROOT = SCRIPT_DIR.parents[1]
OUTPUT_DIR = UNITY_ROOT / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports"

GENERATORS = (
    ("ThornmawBoar", "ThornmawBoar_Blockout_Generator.py"),
    ("MirefangCrocodile", "MirefangCrocodile_Blockout_Generator.py"),
    ("CanopyProwler", "CanopyProwler_Blockout_Generator.py"),
    ("VenomcrestSerpent", "VenomcrestSerpent_Blockout_Generator.py"),
    ("StonehideBear", "StonehideBear_Blockout_Generator.py"),
    ("WebveilSpider", "WebveilSpider_Blockout_Generator.py"),
    ("EmberclawScorpion", "EmberclawScorpion_Blockout_Generator.py"),
    ("MistfangWolf", "MistfangWolf_Blockout_Generator.py"),
    ("CliffstormEagle", "CliffstormEagle_Blockout_Generator.py"),
    ("RootbreakerRam", "RootbreakerRam_Blockout_Generator.py"),
    ("DeepwaterGuardian", "DeepwaterGuardian_Blockout_Generator.py"),
    ("NightglassPanther", "NightglassPanther_Blockout_Generator.py"),
    ("IronbackMonitor", "IronbackMonitor_Blockout_Generator.py"),
    ("RockTitan", "RockTitan_Blockout_Generator.py"),
    ("GoldenEgg", "GoldenEgg_Blockout_Generator.py"),
)

def validate_glb(path: Path) -> tuple[bool, str]:
    if not path.is_file():
        return False, "export file was not created"
    if path.stat().st_size < 20:
        return False, "file is too small to be a valid GLB"
    with path.open("rb") as stream:
        header = stream.read(12)
    if len(header) != 12:
        return False, "truncated GLB header"
    magic, version, declared_length = struct.unpack("<4sII", header)
    if magic != b"glTF":
        return False, "GLB magic header is missing"
    if version != 2:
        return False, "expected GLB version 2"
    if declared_length != path.stat().st_size:
        return False, "GLB declared length does not match file size"
    return True, "GLB v2 header and file length valid"

def main():
    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)

    if not hasattr(bpy.ops, "export_scene") or not hasattr(bpy.ops.export_scene, "gltf"):
        raise RuntimeError(
            "Blender glTF exporter is unavailable. Enable/install the official "
            "glTF 2.0 exporter for this Blender version, then rerun."
        )

    print("\n=== MYSTERY WORLDS LEVEL 1 BLOCKOUT EXPORT ===")
    print("Blender:", bpy.app.version_string)
    print("Staging output:", OUTPUT_DIR)
    print("Production status: BLOCKOUT ONLY — NOT PRODUCTION ASSETS")

    results = []
    for creature, filename in GENERATORS:
        source_path = SCRIPT_DIR / filename
        output_path = OUTPUT_DIR / (creature + "_Blockout.glb")
        print("\n---", creature, "---")

        if not source_path.is_file():
            results.append((creature, False, "missing generator: " + filename))
            print("FAIL: generator file missing")
            continue

        source = source_path.read_text(encoding="utf-8")
        replacement = "EXPORT_PATH = " + repr(str(output_path))
        source, replacements = re.subn(
            r"^\\s*EXPORT_PATH\\s*=.*$",
            replacement,
            source,
            count=1,
            flags=re.MULTILINE,
        )

        # Thornmaw predates the shared EXPORT_PATH convention and writes via
        # out_path = out_dir + "...". Redirect that one legacy declaration too.
        if replacements == 0:
            source, replacements = re.subn(
                r"""^\\s*out_path\\s*=\\s*out_dir\\s*\\+\\s*['"]([^'"]+)['"]\\s*$""",
                "out_path = " + repr(str(output_path)),
                source,
                count=1,
                flags=re.MULTILINE,
            )

        if replacements != 1:
            results.append((creature, False, "generator has no supported unique output-path declaration"))
            print("FAIL: expected one EXPORT_PATH or legacy out_path declaration")
            continue

        try:
            namespace = {"__name__": "__mw_blockout_generator__"}
            exec(compile(source, str(source_path), "exec"), namespace, namespace)
            valid, message = validate_glb(output_path)
            results.append((creature, valid, message))
            print(("PASS: " if valid else "FAIL: ") + message)
        except Exception:
            details = traceback.format_exc()
            results.append((creature, False, details))
            print("FAIL: generator raised an exception")
            print(details)

    print("\n=== BATCH SUMMARY ===")
    passed = sum(1 for _, ok, _ in results if ok)
    for creature, ok, message in results:
        print(("PASS " if ok else "FAIL ") + creature + " — " + message.splitlines()[0])
    print("Exports passing basic GLB file validation:", passed, "/", len(GENERATORS))
    print("Output folder:", OUTPUT_DIR)
    print("These outputs are staging blockouts only. Do not move them into production folders")
    print("or mark any creature/reward production-ready without modelling, rig, PBR, animation,")
    print("LOD, collider, prefab, VFX, Unity import, visual review and device QA.")
    if passed != len(GENERATORS):
        raise RuntimeError("One or more Level 1 blockout exports failed; inspect the report above.")

if __name__ == "__main__":
    main()
