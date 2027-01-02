"""Create a NON-PRODUCTION UV/GLB review export for Thornmaw.

Usage:
  blender --background <source.blend> --python Thornmaw_UV_GLTF_Review_Export.py -- --output-dir <folder>

The source .blend is never saved or modified. A temporary duplicate mesh is
created in memory, receives a Smart UV Project, and is exported as a review GLB.
This does NOT create production textures, a rig, weights, animation, or a Unity
prefab. UV overlap and visual quality still require artist review.
"""
from pathlib import Path
import json
import sys

import bpy

ASSET_OBJECT = "Thornmaw_SculptBase_NOT_PRODUCTION"
EXPORT_OBJECT = "Thornmaw_UVReview_NOT_PRODUCTION"


def parse_output_dir(argv):
    if "--output-dir" not in argv:
        raise SystemExit("Required argument: --output-dir <folder>")
    index = argv.index("--output-dir")
    if index + 1 >= len(argv):
        raise SystemExit("Missing value after --output-dir")
    return Path(argv[index + 1]).expanduser().resolve()


def main():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    out_dir = parse_output_dir(argv)
    out_dir.mkdir(parents=True, exist_ok=True)

    source = bpy.data.objects.get(ASSET_OBJECT)
    if source is None or source.type != "MESH":
        raise RuntimeError(
            f"Expected mesh object {ASSET_OBJECT!r}; source file was not changed"
        )

    # Work only on a temporary duplicate. Never save the opened .blend.
    duplicate = source.copy()
    duplicate.data = source.data.copy()
    duplicate.name = EXPORT_OBJECT
    duplicate.data.name = EXPORT_OBJECT + "_Mesh"
    bpy.context.scene.collection.objects.link(duplicate)

    report = {
        "asset_id": source.get("asset_id", "thornmaw_boar"),
        "status": "NON_PRODUCTION_REVIEW_EXPORT",
        "source_blend": bpy.data.filepath,
        "source_object": source.name,
        "export_object": duplicate.name,
        "source_modified": False,
        "uv_method": "Blender Smart UV Project",
        "uv_layer_name": "UVMap_Review",
        "glb_file": "Thornmaw_UVReview_NOT_PRODUCTION.glb",
        "production_approval": False,
        "limitations": [
            "Temporary duplicate only; original object and mesh datablock are not edited.",
            "Smart UV Project is an automatic starting point, not an artist-approved unwrap.",
            "UV overlap, texel density, seams, deformation, and texture appearance are not certified.",
            "No PBR texture maps, armature, weights, animation, Unity prefab, or Android validation are created.",
            "Do not use this review export as a production game asset.",
        ],
    }

    try:
        # Keep a predictable, separate UV layer on the duplicate.
        while duplicate.data.uv_layers:
            duplicate.data.uv_layers.remove(duplicate.data.uv_layers[0])
        duplicate.data.uv_layers.new(name="UVMap_Review")

        bpy.ops.object.select_all(action="DESELECT")
        duplicate.select_set(True)
        bpy.context.view_layer.objects.active = duplicate

        bpy.ops.object.mode_set(mode="EDIT")
        bpy.ops.mesh.select_all(action="SELECT")
        bpy.ops.uv.smart_project(
            angle_limit=1.151917,
            island_margin=0.02,
            area_weight=0.0,
            correct_aspect=True,
            scale_to_bounds=False,
        )
        bpy.ops.object.mode_set(mode="OBJECT")

        uv_layer = duplicate.data.uv_layers.get("UVMap_Review")
        if uv_layer is None or len(uv_layer.data) == 0:
            raise RuntimeError("Smart UV Project did not produce UV coordinates")

        coords = [tuple(item.uv) for item in uv_layer.data]
        report["uv_diagnostics"] = {
            "uv_layer_count": len(duplicate.data.uv_layers),
            "uv_loop_count": len(coords),
            "min_u": min(value[0] for value in coords),
            "max_u": max(value[0] for value in coords),
            "min_v": min(value[1] for value in coords),
            "max_v": max(value[1] for value in coords),
            "all_coordinates_finite": all(
                __import__("math").isfinite(component)
                for value in coords for component in value
            ),
        }

        glb_path = out_dir / report["glb_file"]
        bpy.ops.object.select_all(action="DESELECT")
        duplicate.select_set(True)
        bpy.context.view_layer.objects.active = duplicate
        bpy.ops.export_scene.gltf(
            filepath=str(glb_path),
            export_format="GLB",
            use_selection=True,
            export_apply=False,
        )
        if not glb_path.is_file() or glb_path.stat().st_size == 0:
            raise RuntimeError("GLB exporter returned without a non-empty file")

        report["export"] = {
            "file": str(glb_path),
            "size_bytes": glb_path.stat().st_size,
            "format": "glTF Binary (GLB)",
        }
        report["result"] = "REVIEW_EXPORT_CREATED_NOT_PRODUCTION"
    except Exception as exc:
        report["result"] = "FAILED"
        report["error"] = str(exc)
        raise
    finally:
        # Leave Edit Mode before deleting the temporary object.
        if bpy.context.object is not None and bpy.context.object.mode != "OBJECT":
            bpy.ops.object.mode_set(mode="OBJECT")

        # Remove only the temporary duplicate and its copied mesh.
        duplicate_mesh = duplicate.data
        bpy.data.objects.remove(duplicate, do_unlink=True)
        if duplicate_mesh.users == 0:
            bpy.data.meshes.remove(duplicate_mesh)

        # Restore source selection state without saving the file.
        bpy.ops.object.select_all(action="DESELECT")
        source.select_set(True)
        bpy.context.view_layer.objects.active = source

        report_path = out_dir / "Thornmaw_UVReview_Export_Report.json"
        report_path.write_text(json.dumps(report, indent=2), encoding="utf-8")
        print("THORNMAW UV REVIEW REPORT:", report_path)
        print("RESULT:", report.get("result", "FAILED"))
        print("SOURCE BLEND SAVED: NO")


if __name__ == "__main__":
    main()
