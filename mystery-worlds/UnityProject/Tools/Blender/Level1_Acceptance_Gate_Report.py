"""Create a per-asset acceptance gate report from the Level 1 file inventory."""
import json
from pathlib import Path

HERE = Path(__file__).resolve().parent
INVENTORY_SCRIPT = HERE / "Level1_Production_Asset_Inventory.py"
OUTPUT = HERE.parents[1] / "Assets" / "MysteryWorlds" / "Reports" / "Level1_Acceptance_Gate_Report.json"

CREATURE_GATES = {
    "model_source": "model_source",
    "rig_review": None,
    "skinning_review": None,
    "prefab": "prefab",
    "material": "material",
    "texture": "texture",
    "animation_clip": "animation_clip",
    "animator_controller": "animator_controller",
    "unity_validation": None,
    "mobile_validation": None,
}
EGG_GATES = {
    "model_source": "model_source",
    "prefab": "prefab",
    "material": "material",
    "texture": "texture",
    "animation_clip": "animation_clip",
    "animator_controller": "animator_controller",
    "exact_reward_prefab": "exact_reward_prefab",
    "exact_reveal_vfx_prefab": "exact_reveal_vfx_prefab",
    "unity_validation": None,
    "mobile_validation": None,
}


def build_gate_rows(inventory_rows):
    report = []
    for row in inventory_rows:
        categories = row["production_categories"]
        is_egg = row["asset_id"] == "golden-egg"
        required = EGG_GATES if is_egg else CREATURE_GATES
        checks = {}
        for gate, category in required.items():
            if category is None:
                checks[gate] = {
                    "status": "PENDING_MANUAL_REVIEW",
                    "evidence": [],
                }
                continue
            if is_egg and category == "exact_reward_prefab":
                present = row["exact_reward_prefab_present"]
                evidence = []
            elif is_egg and category == "exact_reveal_vfx_prefab":
                present = row["exact_reveal_vfx_prefab_present"]
                evidence = []
            else:
                found = categories.get(category, {})
                present = found.get("count", 0) > 0
                evidence = found.get("files", [])
            checks[gate] = {
                "status": "FILE_PRESENT_REVIEW_REQUIRED" if present else "BLOCKED_MISSING_FILE",
                "evidence": evidence,
            }
        report.append({
            "step": row["step"],
            "asset": row["asset"],
            "asset_id": row["asset_id"],
            "gates": checks,
            "pending_or_blocked": [
                key for key, value in checks.items()
                if value["status"] != "FILE_PRESENT_REVIEW_REQUIRED"
            ],
            "production_approval": "NOT_GRANTED",
        })
    return report


def write_report(inventory_rows, output_path=OUTPUT):
    output_path.parent.mkdir(parents=True, exist_ok=True)
    payload = {
        "scope": "evidence-aware checklist report; not production approval",
        "assets_checked": len(inventory_rows),
        "assets": build_gate_rows(inventory_rows),
        "limitations": [
            "File presence does not prove mesh quality, valid rigging, skinning, animation, or prefab correctness.",
            "Rig, skinning, Unity validation, and mobile validation remain manual evidence gates.",
            "Blender authoring scenes and generator scripts are not production Unity assets.",
        ],
    }
    output_path.write_text(json.dumps(payload, indent=2), encoding="utf-8")
    return output_path


def main():
    import importlib.util
    spec = importlib.util.spec_from_file_location("level1_inventory", INVENTORY_SCRIPT)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    rows = module.inventory()
    path = write_report(rows)
    print("Acceptance gate report assets:", len(rows))
    print("Report:", path)
    print("Production approval is not granted by this report.")


if __name__ == "__main__":
    main()
