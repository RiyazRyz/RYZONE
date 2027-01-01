"""Create CSV/JSON audit reports for existing Level 1 staging GLB exports.

Run with Blender's bundled Python or a compatible Python 3 interpreter.
This is a staging audit only; it does not approve production assets.
"""
from pathlib import Path
import csv
import hashlib
import json
import re
import struct

SCRIPT_DIR = Path(__file__).resolve().parent
UNITY_ROOT = SCRIPT_DIR.parents[1]
OUTPUT_DIR = UNITY_ROOT / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports"
ASSETS = (
    "ThornmawBoar", "MirefangCrocodile", "CanopyProwler",
    "VenomcrestSerpent", "StonehideBear", "WebveilSpider",
    "EmberclawScorpion", "MistfangWolf", "CliffstormEagle",
    "RootbreakerRam", "DeepwaterGuardian", "NightglassPanther",
    "IronbackMonitor", "RockTitan", "GoldenEgg",
)

def main():
    from Level1_GLB_Mesh_Validator import validate_glb
    from Level1_GLB_Node_Transform_Audit import inspect_world_bounds

    rows = []
    for asset in ASSETS:
        path = OUTPUT_DIR / (asset + "_Blockout.glb")
        valid, message = validate_glb(path)
        digest = hashlib.sha256(path.read_bytes()).hexdigest() if path.is_file() else ""
        match = re.search(r"bounds ([0-9.]+ x [0-9.]+ x [0-9.]+) m", message)
        world_status = "PENDING"
        world_bounds = ""
        world_message = "world-space node audit not available"
        if valid:
            try:
                world = inspect_world_bounds(path)
                world_status = "PASS"
                world_bounds = " x ".join(f"{value:.3f}" for value in world["extent"])
                world_message = world["space"]
            except (OSError, ValueError, KeyError, TypeError, json.JSONDecodeError, struct.error) as exc:
                world_status = "FAIL"
                world_message = str(exc)
        rows.append({
            "asset": asset,
            "status": "PASS" if valid else "FAIL",
            "message": message,
            "glb": str(path),
            "sha256": digest,
            "mesh_accessor_bounds": match.group(1) if match else "",
            "bounds_space": "mesh-local POSITION accessor; node transforms not applied",
            "world_space_audit": world_status,
            "world_space_bounds": world_bounds,
            "world_space_message": world_message,
            "unit_note": "GLB coordinate units; metre convention requires review",
        })

    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)
    csv_path = OUTPUT_DIR / "Level1_Blockout_Audit.csv"
    fields = ("asset", "status", "message", "glb", "sha256",
              "mesh_accessor_bounds", "bounds_space", "world_space_audit", "world_space_bounds", "world_space_message", "unit_note")
    with csv_path.open("w", newline="", encoding="utf-8") as stream:
        writer = csv.DictWriter(stream, fieldnames=fields)
        writer.writeheader()
        writer.writerows(rows)

    json_path = OUTPUT_DIR / "Level1_Blockout_Audit.json"
    json_path.write_text(json.dumps({
        "report_scope": "staging blockout export audit; not production approval",
        "bounds_note": "Aggregated mesh-local POSITION accessor bounds; node transforms are not applied.",
        "unit_note": "GLB coordinate units; metre convention and Unity imported bounds require separate review.",
        "world_space_note": "World-space bounds apply active-scene node hierarchy transforms; review against Unity imported bounds.",
        "assets": rows,
    }, indent=2), encoding="utf-8")
    passed = sum(row["status"] == "PASS" for row in rows)
    print("Level 1 staging GLB validation:", passed, "/", len(rows))
    print("CSV:", csv_path)
    print("JSON:", json_path)
    print("No production approval is implied by this report.")

if __name__ == "__main__":
    main()
