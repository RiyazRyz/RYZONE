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
import os
import tempfile
import sys
import re
import traceback
import bpy

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))
from Level1_GLB_Mesh_Validator import validate_glb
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
        # Export to a unique pending file first. A failed rerun must never make
        # an older valid staging GLB look like a fresh successful export.
        with tempfile.NamedTemporaryFile(
            prefix="." + creature + "_pending_",
            suffix=".glb",
            dir=str(OUTPUT_DIR),
            delete=False,
        ) as pending_file:
            pending_output_path = Path(pending_file.name)
        replacement = "EXPORT_PATH = " + repr(str(pending_output_path))
        source, replacements = re.subn(
            r"^\s*EXPORT_PATH\s*=.*$",
            replacement,
            source,
            count=1,
            flags=re.MULTILINE,
        )

        # Thornmaw predates the shared EXPORT_PATH convention and writes via
        # out_path = out_dir + "...". Redirect that one legacy declaration too.
        if replacements == 0:
            source, replacements = re.subn(
                r"""^\s*out_path\s*=\s*out_dir\s*\+\s*['"]([^'"]+)['"]\s*$""",
                "out_path = " + repr(str(pending_output_path)),
                source,
                count=1,
                flags=re.MULTILINE,
            )

        if replacements != 1:
            pending_output_path.unlink(missing_ok=True)
            results.append((creature, False, "generator has no supported unique output-path declaration"))
            print("FAIL: expected one EXPORT_PATH or legacy out_path declaration")
            continue

        try:
            namespace = {
                "__name__": "__mw_blockout_generator__",
                "__file__": str(source_path),
            }
            exec(compile(source, str(source_path), "exec"), namespace, namespace)
            if not pending_output_path.is_file():
                raise RuntimeError("generator completed without creating a new staging GLB")
            valid, message = validate_glb(pending_output_path)
            if valid:
                os.replace(str(pending_output_path), str(output_path))
                results.append((creature, True, message))
                print("PASS: " + message)
            else:
                results.append((creature, False, message))
                print("FAIL: " + message)
        except Exception:
            details = traceback.format_exc()
            results.append((creature, False, details))
            print("FAIL: generator raised an exception")
            print(details)
        finally:
            if pending_output_path.exists():
                pending_output_path.unlink()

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
