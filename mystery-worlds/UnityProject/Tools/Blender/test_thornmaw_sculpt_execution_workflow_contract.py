from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
WORKFLOW = ROOT.parents[2] / ".github/workflows/mystery-worlds-level1-production-gate.yml"
source = WORKFLOW.read_text(encoding="utf-8")

required = (
    "Generate Thornmaw editable sculpt starter in staging",
    "blender --background --python ThornmawBoar_SculptStarter.py",
    "ThornmawBoar_SculptStarter.blend",
    "Verify Thornmaw sculpt starter output file",
    "BlockoutImports/*.blend",
    "continue-on-error: true",
)
for token in required:
    assert token in source, f"Missing Blender execution workflow contract: {token}"

assert "Assets/MysteryWorlds/Art/Characters/ThornmawBoar/ThornmawBoar_SculptStarter.blend" not in source
print("PASS: workflow executes the Thornmaw editable authoring starter in isolated staging and includes the .blend in the shared inventory artifact.")
print("LIMIT: this test checks workflow source only; Blender output is verified only by the actual Actions run.")
