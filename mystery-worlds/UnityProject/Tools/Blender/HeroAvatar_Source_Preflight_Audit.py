"""MYSTERY WORLDS — Hero Avatar Blender source preflight audit.

Run in Blender 4.x with the authored Hero mesh selected or present in the scene.
Read-only: this script does not modify, rename, delete, or export any objects.
It reports structural evidence only; it cannot certify visual quality or animation.
"""

import bpy
from collections import Counter

REPORT_NAME = "MW_HERO_AVATAR_SOURCE_PREFLIGHT.txt"
MESH_NAME_HINTS = ("hero", "body", "character", "avatar")
ARMATURE_NAME_HINTS = ("hero", "rig", "armature", "skeleton")
MIN_UV_MAPS = 1
MAX_MATERIAL_SLOTS_REVIEW = 6
MAX_BONES_REVIEW = 80


def name_matches(obj, hints):
    name = obj.name.lower()
    return any(hint in name for hint in hints)


def mesh_stats(obj):
    mesh = obj.data
    mesh.calc_loop_triangles()
    loose_vertices = sum(1 for v in mesh.vertices if len(v.link_edges) == 0)
    zero_area = sum(1 for p in mesh.polygons if p.area <= 1e-10)
    non_manifold_edges = sum(1 for e in mesh.edges if len(e.link_faces) != 2)
    weighted_groups = set()
    for vertex in mesh.vertices:
        for assignment in vertex.groups:
            if assignment.weight > 1e-5:
                weighted_groups.add(assignment.group)
    return {
        "vertices": len(mesh.vertices),
        "triangles": len(mesh.loop_triangles),
        "polygons": len(mesh.polygons),
        "uv_layers": len(mesh.uv_layers),
        "materials": len(obj.material_slots),
        "loose_vertices": loose_vertices,
        "zero_area_faces": zero_area,
        "non_manifold_edges": non_manifold_edges,
        "weighted_group_indices": weighted_groups,
    }


def run_audit():
    lines = [
        "MYSTERY WORLDS — HERO AVATAR BLENDER SOURCE PREFLIGHT",
        "READ ONLY — no objects or source data are modified.",
        "This is a structural preflight, not visual/rigging certification.",
        "",
    ]
    warnings = []
    errors = []

    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    armatures = [o for o in bpy.context.scene.objects if o.type == "ARMATURE"]
    candidate_meshes = [o for o in meshes if name_matches(o, MESH_NAME_HINTS)]
    candidate_rigs = [o for o in armatures if name_matches(o, ARMATURE_NAME_HINTS)]

    lines.append("Scene: " + bpy.context.scene.name)
    lines.append("Mesh objects: " + str(len(meshes)))
    lines.append("Armature objects: " + str(len(armatures)))
    lines.append("Hero-named mesh candidates: " + str(len(candidate_meshes)))
    lines.append("Hero-named rig candidates: " + str(len(candidate_rigs)))
    lines.append("")

    if not candidate_meshes:
        errors.append("No mesh candidate found. Name the authored hero mesh/body clearly.")
    if not candidate_rigs:
        errors.append("No armature candidate found. A real deform rig is required.")

    for obj in candidate_meshes:
        stats = mesh_stats(obj)
        lines.append("MESH: " + obj.name)
        for key in (
            "vertices", "triangles", "polygons", "uv_layers", "materials",
            "loose_vertices", "zero_area_faces", "non_manifold_edges"
        ):
            lines.append("  " + key + ": " + str(stats[key]))

        if stats["uv_layers"] < MIN_UV_MAPS:
            warnings.append(obj.name + ": no UV map found.")
        if stats["materials"] == 0:
            warnings.append(obj.name + ": no material slots assigned.")
        if stats["loose_vertices"]:
            warnings.append(obj.name + ": loose vertices found.")
        if stats["zero_area_faces"]:
            warnings.append(obj.name + ": zero-area faces found.")
        if stats["non_manifold_edges"]:
            warnings.append(obj.name + ": non-manifold/open boundary edges found; review intentional openings.")
        if stats["materials"] > MAX_MATERIAL_SLOTS_REVIEW:
            warnings.append(obj.name + ": material slots exceed the initial mobile review target.")

        armature_modifiers = [m for m in obj.modifiers if m.type == "ARMATURE"]
        if not armature_modifiers:
            warnings.append(obj.name + ": no Armature modifier found.")
        else:
            for modifier in armature_modifiers:
                if modifier.object is None:
                    errors.append(obj.name + ": Armature modifier has no rig object.")
                else:
                    lines.append("  armature_modifier: " + modifier.object.name)

        if not stats["weighted_group_indices"]:
            warnings.append(obj.name + ": no vertex groups have non-zero weights.")
        lines.append("")

    for rig in candidate_rigs:
        bones = rig.data.bones
        deform_bones = [b for b in bones if b.use_deform]
        lines.append("RIG: " + rig.name)
        lines.append("  total_bones: " + str(len(bones)))
        lines.append("  deform_bones: " + str(len(deform_bones)))
        lines.append("  pose_bones: " + str(len(rig.pose.bones)))
        if not deform_bones:
            errors.append(rig.name + ": no deform bones are enabled.")
        if len(deform_bones) > MAX_BONES_REVIEW:
            warnings.append(rig.name + ": deform bone count exceeds preferred mobile review target.")
        lines.append("")

    lines.append("RESULT: " + ("REVIEW REQUIRED" if errors or warnings else "STRUCTURAL PREFLIGHT PASSED"))
    if errors:
        lines.append("")
        lines.append("ERRORS:")
        lines.extend("- " + item for item in errors)
    if warnings:
        lines.append("")
        lines.append("WARNINGS:")
        lines.extend("- " + item for item in warnings)

    lines.extend([
        "",
        "MANUAL REVIEW STILL REQUIRED:",
        "- humanoid proportions, anatomy, silhouette, and originality",
        "- skin-weight deformation across all required poses",
        "- facial, hand, shoulder, hip, knee, and foot deformation",
        "- UV distortion, texel density, texture maps, and material response",
        "- animation quality, retargeting, and Unity Humanoid mapping",
        "- Unity import, Android profiling, licensing, and in-game visual review",
        "- global restriction: no religious buildings, symbols, or worship-place-like shapes",
    ])

    report = "\n".join(lines)
    print(report)
    with open(bpy.path.abspath("//" + REPORT_NAME), "w", encoding="utf-8") as handle:
        handle.write(report + "\n")
    print("\nSaved report beside the .blend file as: " + REPORT_NAME)


if __name__ == "__main__":
    run_audit()
