from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SCRIPT = ROOT / "Tools/Blender/ThornmawBoar_UV_Preflight.py"
source = SCRIPT.read_text(encoding="utf-8")

required = (
    "Thornmaw_SculptBase_NOT_PRODUCTION",
    "Thornmaw_UV_Preflight_NOT_PRODUCTION.blend",
    "Thornmaw_UV_Preflight_NOT_PRODUCTION",
    "uv_mesh = source.copy()",
    "uv_mesh.data = source.data.copy()",
    'modifier.type == "MULTIRES"',
    'uv_mesh.data.uv_layers.new(name="UV_Preflight")',
    "bpy.ops.uv.smart_project",
    "0.0 <= uv.x <= 1.0",
    'uv_mesh["status"] = "UV_PREFLIGHT_NOT_PRODUCTION"',
    "requires artist seam/layout review",
    "not approved for baking or production use",
    "degenerate_uv_faces",
    "abs(twice_area) <= 1e-10",
    "Thornmaw_UV_Preflight_Report_NOT_PRODUCTION.json",
    '"production_approved": False',
    "island overlap",
    "texel density",
)
missing = [token for token in required if token not in source]
assert not missing, "Missing UV preflight contract: " + ", ".join(missing)
assert "bpy.data.objects.remove(source" not in source
assert "ThornmawBoar_Source.blend" not in source
print("PASS: UV preflight duplicates the source and labels output as non-production.")
print("LIMIT: static contract only; Blender execution, seam quality, texel density, and artist approval remain unverified.")
