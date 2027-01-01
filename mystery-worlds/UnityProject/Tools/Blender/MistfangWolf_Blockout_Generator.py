"""MYSTERY WORLDS — Mistfang Wolf Blender blockout generator.
Run in Blender 4.x. Exports MistfangWolf_Blockout.glb beside this script.
Silhouette blockout only: not final topology, UV/PBR, rig, clips, VFX, prefab or Unity validation.
"""
import bpy, math
from pathlib import Path
from mathutils import Vector

CREATURE = "MistfangWolf"
COLLECTION_NAME = "MW_MistfangWolf_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "MistfangWolf_Blockout.glb")

for obj in list(bpy.data.objects):
    if obj.get("mw_generator") == CREATURE:
        bpy.data.objects.remove(obj, do_unlink=True)
collection = bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection = bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)

def material(name, color, roughness=0.78, metallic=0.0, emission=0.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if emission and "Emission Color" in bsdf.inputs:
        bsdf.inputs["Emission Color"].default_value = (*color, 1)
        bsdf.inputs["Emission Strength"].default_value = emission
    return m

coat = material("MW_SlateSilver_Coat_Blockout", (0.16,0.21,0.26), .86)
mantle = material("MW_Crescent_Keratin_Blockout", (0.28,0.39,0.46), .55, .12)
dark = material("MW_DeepJoint_Blockout", (0.045,0.065,0.08), .8)
cyan = material("MW_Frosted_Cyan_Accent", (0.12,0.72,0.78), .32, .08, 1.1)
eye = material("MW_IceAmber_Eye", (0.72,0.65,0.36), .28, .1, .35)

def own(obj, name, mat):
    obj.name = name
    obj["mw_generator"] = CREATURE
    for c in list(obj.users_collection): c.objects.unlink(obj)
    collection.objects.link(obj)
    if mat: obj.data.materials.append(mat)
    return obj

def ico(name, loc, scale, mat, sub=2):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub, radius=1, location=loc)
    o=bpy.context.object; o.scale=scale
    return own(o,name,mat)

def limb(name, a, b, radius, mat):
    a,b=Vector(a),Vector(b); d=b-a
    bpy.ops.mesh.primitive_cone_add(vertices=12, radius1=radius, radius2=radius*.72,
                                    depth=d.length, location=(a+b)*.5)
    o=bpy.context.object; o.rotation_mode="QUATERNION"
    o.rotation_quaternion=d.to_track_quat("Z","Y")
    return own(o,name,mat)

def fin(name, loc, scale, rot_y=0):
    o=ico(name,loc,scale,mantle,2); o.rotation_euler[1]=rot_y
    return o

# Local axis: forward is negative Y; quadruped is compact and deep-chested.
ico("MW_Ribcage_Core",(0,0,1.55),(.72,1.15,.62),coat,3)
ico("MW_Deep_Chest",(0,-.72,1.55),(.78,.72,.72),coat,3)
ico("MW_Low_Hindquarters",(0,.78,1.48),(.68,.72,.58),coat,3)
ico("MW_Neck",(0,-1.12,1.72),(.48,.64,.55),coat,2)
ico("MW_Broad_Short_Muzzle",(0,-1.72,1.56),(.42,.48,.30),coat,2)
ico("MW_Jaw",(0,-1.62,1.36),(.36,.42,.17),dark,2)

# Four limbs with upper/lower sections and paw pads.
for side in (-1,1):
    for front, y in ((True,-.78),(False,.86)):
        x=side*(.48 if front else .46)
        hip=(x,y,1.40); knee=(side*.58,y-.06,.78 if front else .82)
        ankle=(side*.60,y-.12,.27); paw=(side*.60,y-.28,.16)
        limb("MW_Limb_Upper_%s_%s"%(side,front),hip,knee,.19,coat)
        ico("MW_Joint_%s_%s"%(side,front),knee,(.20,.18,.19),mantle,1)
        limb("MW_Limb_Lower_%s_%s"%(side,front),knee,ankle,.125,dark)
        ico("MW_Paw_%s_%s"%(side,front),paw,(.22,.30,.13),coat,2)
        for toe in (-1,0,1):
            ico("MW_Toe_%s_%s_%s"%(side,front,toe),
                (paw[0]+toe*.105,paw[1]-.18,paw[2]-.01),(.075,.16,.075),dark,1)

# Raised overlapping crescent shoulder mantle; anatomical fins, not weapons.
for i,(x,y,z,sx,sy,sz,ang) in enumerate([
    (-.42,-.78,2.05,.24,.62,.48,-.30),(-.18,-.94,2.18,.22,.66,.56,-.12),
    (.18,-.94,2.18,.22,.66,.56,.12),(.42,-.78,2.05,.24,.62,.48,.30),
    (-.30,-.35,2.00,.20,.50,.42,-.22),(.30,-.35,2.00,.20,.50,.42,.22)]):
    fin("MW_Crescent_Mantle_Fin_%02d"%i,(x,y,z),(sx,sy,sz),ang)

# Swept-back ear fins and restrained luminous brow ridge.
fin("MW_Left_EarFin",(-.28,-1.25,2.00),(.15,.42,.30),-.55)
fin("MW_Right_EarFin",(.28,-1.25,2.00),(.15,.42,.30),.55)
ico("MW_Frost_Brow_Ridge",(0,-1.55,1.86),(.31,.18,.055),cyan,2)
for side in (-1,1):
    ico("MW_Eye_%s"%side,(side*.34,-1.61,1.68),(.065,.055,.055),eye,2)
    ico("MW_Cheek_Mark_%s"%side,(side*.38,-1.48,1.48),(.045,.12,.055),cyan,1)

# Long tail ending in two leaf-like stabilizer lobes.
tail=[(0,.98,1.58),(0,1.45,1.50),(.05,1.92,1.42),(.12,2.35,1.48),(.18,2.70,1.62)]
for i in range(len(tail)-1):
    a,b=tail[i],tail[i+1]
    limb("MW_Tail_Segment_%02d"%i,a,b,.16-i*.018,coat)
    ico("MW_Tail_Joint_%02d"%i,a,(.13-i*.012,)*3,mantle,1)
fin("MW_Tail_Leaf_Upper",(.22,2.93,1.83),(.10,.48,.25),-.45)
fin("MW_Tail_Leaf_Lower",(.22,2.96,1.39),(.10,.48,.25),.45)

for obj in list(collection.objects):
    if obj.type=="MESH":
        bpy.context.view_layer.objects.active=obj; obj.select_set(True)
        bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
        obj.select_set(False)
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects: obj.select_set(True)
bpy.context.view_layer.objects.active=next(iter(collection.objects),None)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH,export_format="GLB",use_selection=True)
print("Mistfang Wolf blockout exported:",EXPORT_PATH)
print("BLOCKOUT ONLY: production sculpt, UV/PBR, rig, clips, VFX, prefab and Unity QA remain pending.")
