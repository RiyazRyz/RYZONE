"""Create a non-production UV layout preflight from the Thornmaw sculpt starter.

Run after ThornmawBoar_SculptStarter.py:
  blender --background <SculptStarter.blend> --python ThornmawBoar_UV_Preflight.py

The source sculpt is preserved. This duplicates the coarse base cage, removes
its multires modifier on the duplicate only, creates a Smart UV Project layout,
and writes a separate staging .blend. This is NOT retopology, artist-approved
UVs, a baked texture set, or a production model.
"""
from pathlib import Path
import bpy

HERE = Path(__file__).resolve().parent
UNITY_ROOT = HERE.parents[1]
STAGING = UNITY_ROOT / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports"
OUTPUT = STAGING / "Thornmaw_UV_Preflight_NOT_PRODUCTION.blend"
SOURCE_NAME = "Thornmaw_SculptBase_NOT_PRODUCTION"
OUTPUT_NAME = "Thornmaw_UV_Preflight_NOT_PRODUCTION"

source = bpy.data.objects.get(SOURCE_NAME)
if source is None or source.type != "MESH":
    raise RuntimeError("Missing editable Thornmaw sculpt base: " + SOURCE_NAME)

# Work on a private duplicate; never modify the original sculpt starter.
uv_mesh = source.copy()
uv_mesh.data = source.data.copy()
uv_mesh.name = OUTPUT_NAME
collection = bpy.data.collections.get("Thornmaw_UV_Preflight")
if collection is None:
    collection = bpy.data.collections.new("Thornmaw_UV_Preflight")
    bpy.context.scene.collection.children.link(collection)
collection.objects.link(uv_mesh)

# The preflight unwraps the base cage, not the high-density multires result.
for modifier in list(uv_mesh.modifiers):
    if modifier.type == "MULTIRES":
        uv_mesh.modifiers.remove(modifier)

bpy.ops.object.select_all(action="DESELECT")
uv_mesh.select_set(True)
bpy.context.view_layer.objects.active = uv_mesh
if uv_mesh.data.uv_layers:
    uv_mesh.data.uv_layers.remove(uv_mesh.data.uv_layers[0])
uv_mesh.data.uv_layers.new(name="UV_Preflight")

bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.smart_project(island_margin=0.02)
bpy.ops.object.mode_set(mode="OBJECT")

uv_layer = uv_mesh.data.uv_layers.get("UV_Preflight")
if uv_layer is None or len(uv_layer.data) == 0:
    raise RuntimeError("UV preflight did not create UV coordinates")
uv_values = [item.uv for item in uv_layer.data]
if any(not (0.0 <= uv.x <= 1.0 and 0.0 <= uv.y <= 1.0) for uv in uv_values):
    raise RuntimeError("UV preflight contains coordinates outside the 0-1 tile")

uv_mesh["asset_id"] = "thornmaw-boar"
uv_mesh["status"] = "UV_PREFLIGHT_NOT_PRODUCTION"
uv_mesh["uv_method"] = "Blender Smart UV Project; requires artist seam/layout review"
uv_mesh["source_object"] = SOURCE_NAME
uv_mesh["production_warning"] = "Not retopologized; not approved for baking or production use."

STAGING.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT))
print("CREATED UV PREFLIGHT:", OUTPUT)
print("UV loops:", len(uv_layer.data))
print("LIMIT: coarse sculpt base unwrap only; no retopology or production UV approval.")
