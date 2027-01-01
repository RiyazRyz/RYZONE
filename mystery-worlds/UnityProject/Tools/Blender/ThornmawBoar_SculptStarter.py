"""Create an editable Thornmaw sculpt-starting file from the existing blockout.

Run with Blender 4.x:
  blender --background --python Tools/Blender/ThornmawBoar_SculptStarter.py

Outputs are isolated under Assets/MysteryWorlds/Art/BlockoutImports/.
This creates a fused torso/head sculpt base and a .blend workspace only.
It is NOT a finished sculpt, retopology, UV set, PBR texture, rig, animation,
production model, or licence/provenance evidence.
"""
from pathlib import Path
import runpy
import bpy

HERE = Path(__file__).resolve().parent
UNITY_ROOT = HERE.parents[1]
GENERATOR = HERE / "ThornmawBoar_Blockout_Generator.py"
STAGING = UNITY_ROOT / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports"
OUTPUT = STAGING / "ThornmawBoar_SculptStarter.blend"

if not GENERATOR.is_file():
    raise FileNotFoundError("Existing Thornmaw blockout generator is missing: " + str(GENERATOR))

# Reuse the established original base-mesh generator; it writes only to staging.
runpy.run_path(str(GENERATOR), run_name="__main__")

core_names = (
    "Body | heavy barrel torso",
    "Chest | muscular shoulder mass",
    "Neck | sloped head connection",
    "Head | broad boar skull",
    "Muzzle | tapered snout",
)
source_objects = [bpy.data.objects.get(name) for name in core_names]
missing = [name for name, obj in zip(core_names, source_objects) if obj is None]
if missing:
    raise RuntimeError("Required blockout anatomy parts missing: " + ", ".join(missing))

# Bring the major organic silhouette forms into the editable sculpt base too.
# Eyes and hooves intentionally remain separate detail objects.
organic_prefixes = (
    "Nose |",
    "Ear",
    "Tusks |",
    "Leg |",
    "Tail",
    "Keratin ridge thorn",
    "Bristle tuft",
)
organic_details = [
    obj for obj in bpy.context.scene.objects
    if obj.type == "MESH" and obj.name.startswith(organic_prefixes)
]
source_objects.extend(organic_details)

collection_name = "ThornmawBoar_SculptStarter"
collection = bpy.data.collections.get(collection_name)
if collection is None:
    collection = bpy.data.collections.new(collection_name)
    bpy.context.scene.collection.children.link(collection)

copies = []
for source in source_objects:
    duplicate = source.copy()
    duplicate.data = source.data.copy()
    duplicate.name = "SCULPT_BASE_" + source.name
    collection.objects.link(duplicate)
    copies.append(duplicate)

bpy.ops.object.select_all(action="DESELECT")
for obj in copies:
    obj.select_set(True)
bpy.context.view_layer.objects.active = copies[0]
bpy.ops.object.join()
sculpt_base = bpy.context.object
sculpt_base.name = "Thornmaw_SculptBase_NOT_PRODUCTION"

# Fuse overlapping anatomy masses into one editable sculpt surface.
remesh = sculpt_base.modifiers.new("SculptBase_VoxelFuse", "REMESH")
remesh.mode = "VOXEL"
remesh.voxel_size = 0.035
bpy.context.view_layer.objects.active = sculpt_base
bpy.ops.object.modifier_apply(modifier=remesh.name)

smooth = sculpt_base.modifiers.new("SculptBase_InitialRelax", "SMOOTH")
smooth.factor = 0.65
smooth.iterations = 3
bpy.ops.object.modifier_apply(modifier=smooth.name)

# Keep a modest multiresolution sculpt level for artist refinement.
multi = sculpt_base.modifiers.new("Artist_Sculpt_Multires", "MULTIRES")
bpy.ops.object.multires_subdivide(modifier=multi.name, mode="CATMULL_CLARK")
bpy.ops.object.multires_subdivide(modifier=multi.name, mode="CATMULL_CLARK")
multi.levels = 2
multi.sculpt_levels = 2
multi.render_levels = 1

sculpt_base["asset_id"] = "thornmaw-boar"
sculpt_base["status"] = "AUTHORING_STARTER_NOT_PRODUCTION"
sculpt_base["artist_next_steps"] = "Refine anatomy; inspect topology; retopologize; UV unwrap; bake PBR; rig; animate; review."

# Save a native editable Blender file; do not export it into production intake.
STAGING.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=str(OUTPUT))
print("CREATED EDITABLE SCULPT STARTER:", OUTPUT)
print("LIMIT: blockout-derived authoring base only; no production acceptance is implied.")
