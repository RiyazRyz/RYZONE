"""MYSTERY WORLDS — Deepwater Guardian Blender blockout generator.
Run in Blender 4.x. Exports DeepwaterGuardian_Blockout.glb beside this script.
Silhouette blockout only; not production topology, UV/PBR, rig, clips, VFX, prefab or Unity QA.
"""
import bpy
from pathlib import Path
from mathutils import Vector
CREATURE="DeepwaterGuardian"
COLLECTION_NAME="MW_DeepwaterGuardian_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "DeepwaterGuardian_Blockout.glb")
for obj in list(bpy.data.objects):
    if obj.get("mw_generator")==CREATURE:
        bpy.data.objects.remove(obj,do_unlink=True)
collection=bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection=bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)
def mat(name,color,rough=.7,metal=0,emission=0):
    m=bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color=(*color,1);m.use_nodes=True
    bs=m.node_tree.nodes.get("Principled BSDF")
    bs.inputs["Base Color"].default_value=(*color,1)
    bs.inputs["Roughness"].default_value=rough
    bs.inputs["Metallic"].default_value=metal
    if emission:
        bs.inputs["Emission Color"].default_value=(*color,1)
        bs.inputs["Emission Strength"].default_value=emission
    return m
skin=mat("DG_DeepTeal_WetSkin",(.025,.19,.21),.32,.12)
scale=mat("DG_OceanSlate_CeramicScales",(.035,.105,.13),.48,.24)
plate=mat("DG_Flexible_Aqua_Underside",(.12,.38,.37),.52,.05)
fin=mat("DG_MineralFin_MutedAqua",(.18,.52,.51),.38,.18,.12)
edge=mat("DG_PearlGrey_FinEdges",(.52,.72,.69),.35,.2,.08)
dark=mat("DG_ShadowDetails",(.012,.045,.052),.5)
glow=mat("DG_SensoryPit_LowGlow",(.18,.85,.77),.28,0,.6)
def own(o,name,m):
    o.name=name;o["mw_generator"]=CREATURE
    for c in list(o.users_collection):c.objects.unlink(o)
    collection.objects.link(o)
    if m:o.data.materials.append(m)
    return o
def ico(name,loc,s,m,sub=2):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1,location=loc)
    o=bpy.context.object;o.scale=s
    return own(o,name,m)
def link(name,a,b,r,m,r2=None):
    a,b=Vector(a),Vector(b);d=b-a
    bpy.ops.mesh.primitive_cone_add(vertices=12,radius1=r,radius2=(r2 if r2 is not None else r*.7),depth=d.length,location=(a+b)*.5)
    o=bpy.context.object;o.rotation_mode="QUATERNION";o.rotation_quaternion=d.to_track_quat("Z","Y")
    return own(o,name,m)
def fin_shape(name,base,tip,width,material):
    a,b=Vector(base),Vector(tip);d=b-a
    bpy.ops.mesh.primitive_cone_add(vertices=16,radius1=width,radius2=.018,depth=d.length,location=(a+b)*.5)
    o=bpy.context.object;o.rotation_mode="QUATERNION";o.rotation_quaternion=d.to_track_quat("Z","Y")
    o.scale.y=1.0
    return own(o,name,material)
# Compact central amphibious body, broad shoulder and tapering rear.
ico("DG_CentralBody",(0,0,1.45),(.82,1.18,.55),skin,3)
ico("DG_ShoulderShell",(0,-.48,1.68),(.78,.82,.48),scale,3)
ico("DG_RearMantle",(0,.68,1.52),(.62,.66,.42),scale,2)
# Shielded brow, filter-like muzzle and paired sensory pits.
ico("DG_ShieldedBrow",(0,-1.02,1.70),(.53,.48,.34),scale,2)
ico("DG_FilterMuzzle",(0,-1.38,1.47),(.45,.35,.23),skin,2)
for side in (-1,1):
    ico("DG_SensoryPit_%s"%side,(side*.38,-1.30,1.77),(.075,.06,.07),glow,2)
# Four fin-limbs: two fore and two rear, each with a robust base and broad paddle.
for side in (-1,1):
    for front,y in ((True,-.62),(False,.78)):
        x=side*.55
        shoulder=(x,y,1.30)
        elbow=(side*.88,y-.10,.88)
        paddle=(side*1.12,y-.32,.38)
        link("DG_FinLimb_BoneBlock_%s_%s"%(side,front),shoulder,elbow,.20,skin,.13)
        fin_shape("DG_FinPaddle_%s_%s"%(side,front),elbow,paddle,.34,fin)
        # Three rounded trailing rays make the fin read as a flexible paddle.
        for j in (-1,0,1):
            start=(elbow[0]+side*j*.10,elbow[1],elbow[2]-.02)
            end=(paddle[0]+side*j*.18,paddle[1]-.12,paddle[2]-.05)
            link("DG_FinRay_%s_%s_%s"%(side,front,j),start,end,.045,edge,.018)
# Three offset translucent mineral dorsal fins.
fin_shape("DG_DorsalMineralFin_A",(0,-.55,1.92),(-.08,-.78,2.55),.28,fin)
fin_shape("DG_DorsalMineralFin_B",(0,.00,1.92),(.08,-.02,2.82),.34,edge)
fin_shape("DG_DorsalMineralFin_C",(0,.53,1.84),(.10,.82,2.35),.25,fin)
# Short armored tail and terminal fin.
link("DG_ArmoredTail",(0,1.02,1.42),(0,1.78,1.32),.22,scale,.12)
fin_shape("DG_TailFin",(0,1.70,1.32),(0,2.20,1.45),.23,fin)
# Layered flexible underside plates, kept separate for future rig refinement.
for i in range(5):
    y=-.62+i*.30
    ico("DG_Underside_FlexiblePlate_%02d"%i,(0,y,1.05),(.53,.24,.12),plate,1)
# Overlapping dark teal ceramic scale patches along both flanks.
for side in (-1,1):
    for i in range(4):
        y=-.58+i*.38
        ico("DG_FlankCeramicScale_%s_%02d"%(side,i),(side*.68,y,1.48),(.16,.25,.22),scale,1)
# Apply scale for predictable export dimensions.
for obj in list(collection.objects):
    if obj.type=="MESH":
        bpy.context.view_layer.objects.active=obj;obj.select_set(True)
        bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);obj.select_set(False)
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:obj.select_set(True)
bpy.context.view_layer.objects.active=next(iter(collection.objects),None)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH,export_format="GLB",use_selection=True)
print("Deepwater Guardian blockout exported:",EXPORT_PATH)
print("BLOCKOUT ONLY: ground/swim rig, ten DG_* clips, PBR maps, prefab, water navigation, VFX and Unity/device QA pending.")
