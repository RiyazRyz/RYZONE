from pathlib import Path
import ast

ROOT = Path(__file__).resolve().parents[2]
WORKFLOW = ROOT.parents[1] / ".github/workflows/mystery-worlds-level1-production-gate.yml"
AUDIT = Path(__file__).with_name("ThornmawBoar_SculptReview_Audit.py")
workflow = WORKFLOW.read_text(encoding="utf-8")
source = AUDIT.read_text(encoding="utf-8")
ast.parse(source)

required_workflow = (
    "Audit Thornmaw sculpt geometry and render review views",
    "ThornmawBoar_SculptReview_Audit.py",
    "Thornmaw_SculptGeometry_Audit.json",
    "Thornmaw_SculptReview/*",
)
for token in required_workflow:
    assert token in workflow, f"Missing review workflow contract: {token}"

required_source = (
    "Thornmaw_SculptBase_NOT_PRODUCTION",
    "non_manifold_edges",
    "boundary_edges",
    "loose_vertices",
    "zero_or_near_zero_area_faces",
    "uv_diagnostics",
    "loops_outside_0_1_tile",
    "zero_or_near_zero_area_faces",
    "armature_modifier_names",
    "vertex_group_count",
    "scale_is_applied_identity",
    "Thornmaw_Sculpt_{label}.png",
    '"front": Vector(',
    '"side": Vector(',
    '"three_quarter": Vector(',
    "read-only geometry diagnostics; not production approval",
    "available_engines = {",
    '"BLENDER_EEVEE" in available_engines',
    '"BLENDER_WORKBENCH" in available_engines',
)
for token in required_source:
    assert token in source, f"Missing geometry review contract: {token}"

assert "bpy.ops.wm.save_as_mainfile" not in source, "Review audit must not save over the authoring .blend"
assert '"limitations": [' in source, "Limitations must remain explicit"
assert "UV presence, UV tile bounds" in source, "UV diagnostics must be explicitly limited to diagnostic evidence"
assert "No texture, PBR, animation, licence, Unity import, or Android runtime validation is performed." in source, "Production validation limits must remain explicit"
print("PASS: Thornmaw geometry audit, three-view render, and non-destructive staging contracts.")
print("LIMIT: static source checks only; actual geometry metrics and renders require the Blender CI run.")
