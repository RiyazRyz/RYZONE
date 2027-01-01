from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SCRIPT = ROOT / "Tools/Blender/ThornmawBoar_SculptStarter.py"
source = SCRIPT.read_text(encoding="utf-8")

required = (
    "ThornmawBoar_Blockout_Generator.py",
    "ThornmawBoar_SculptStarter.blend",
    "BlockoutImports",
    "SculptBase_VoxelFuse",
    "organic_prefixes",
    "Keratin ridge thorn",
    "Bristle tuft",
    "Tusks |",
    "Leg |",
    "voxel_size = 0.035",
    "Artist_Sculpt_Multires",
    'sculpt_base["asset_id"] = "thornmaw-boar"',
    'sculpt_base["status"] = "AUTHORING_STARTER_NOT_PRODUCTION"',
    "NOT a finished sculpt",
)
for token in required:
    assert token in source, f"Missing sculpt starter contract: {token}"

assert "Assets/MysteryWorlds/Art/Characters/ThornmawBoar/" not in source
assert "Licences/asset-provenance.json" not in source
print("PASS: Thornmaw sculpt starter reuses the existing blockout and writes only to staging.")
print("LIMIT: static contract only; Blender execution, sculpt quality, topology, and production acceptance remain unverified.")
