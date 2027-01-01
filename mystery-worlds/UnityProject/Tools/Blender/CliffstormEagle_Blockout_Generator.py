"""MYSTERY WORLDS — Cliffstorm Eagle Blender blockout generator.
Run in Blender 4.x. Exports CliffstormEagle_Blockout.glb beside this script.
Silhouette blockout only; not production topology, UV/PBR, rig, clips, VFX, prefab or Unity QA.
"""
import bpy
from pathlib import Path
from mathutils import Vector

CREATURE="CliffstormEagle"
COLLECTION_NAME="MW_CliffstormEagle_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "CliffstormEagle_Blockout.glb")
for obj in list(bpy.data.objects):
    if obj.get("mw_generator")==CREATURE:
        bpy.data.objects.remove(obj,do_unlink=True)
collection=bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection=bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)

def mat(name,color,rough=.72,metal=0):
    m=bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color=(*color,1); m.use_nodes=True
    bs=m.node_tree.nodes.get("Principled BSDF")
    bs.inputs["Base Color"].default_value=(*color,1)
    bs.inputs["Roughness"].default_value=rough
    bs.inputs["Metallic"].default_value=metal
    return m
feather=mat("CE_StormCharcoal_Feather_Blockout",(.105,.15,.19),.86)
edge=mat("CE_SilverGrey_FeatherEdges",(.36,.43,.48),.72)
body=mat("CE_DeepStorm_Body",(.07,.105,.14),.82)
horn=mat("CE_DarkHorn_BeakTalons",(.025,.035,.042),.48)
crown=mat("CE_PaleCrown",(.48,.55,.58),.7)
amber=mat("CE_MutedAmber",(.58,.38,.12),.35)

def own(o,name,material):
    o.name=name; o["mw_generator"]=CREATURE
    for c in list(o.users_collection): c.objects.unlink(o)
    collection.objects.link(o)
    if material:o.data.materials.append(material)
    return o
def ico(name,loc,scale,material,sub=2):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1,location=loc)
    o=bpy.context.object;o.scale=scale
    return own(o,name,material)
def link(name,a,b,r,material):
    a,b=Vector(a),Vector(b); d=b-a
    bpy.ops.mesh.primitive_cone_add(vertices=12,radius1=r,radius2=r*.7,depth=d.length,location=(a+b)*.5)
    o=bpy.context.object;o.rotation_mode="QUATERNION";o.rotation_quaternion=d.to_track_quat("Z","Y")
    return own(o,name,material)
def feather_shape(name,a,b,width,material):
    a,b=Vector(a),Vector(b); mid=(a+b)*.5
    # Tapered feather body, aligned along its span.
    o=ico(name,mid,(width,(b-a).length*.55,.075),material,2)
    o.rotation_mode="QUATERNION";o.rotation_quaternion=(b-a).to_track_quat("Y","Z")
    return o

# Streamlined kite-chested torso and short neck.
ico("CE_Kite_Chest",(0,0,1.75),(.78,1.05,.62),body,3)
ico("CE_Back_Core",(0,.66,1.78),(.58,.78,.48),feather,2)
link("CE_Neck",(0,-.55,1.95),(0,-1.12,2.20),.31,body)
ico("CE_Head",(0,-1.22,2.25),(.38,.43,.34),feather,2)
ico("CE_Beak_Base",(0,-1.57,2.18),(.25,.30,.18),horn,2)
link("CE_Hooked_Beak",(0,-1.68,2.18),(0,-1.83,1.98),.13,horn)
for s in (-1,1):
    ico("CE_Eye_%s"%s,(s*.30,-1.36,2.32),(.055,.06,.05),amber,2)
# Split crown marking and short swept crest.
feather_shape("CE_Crown_Crest_A",(-.08,-1.25,2.48),(-.22,-.95,2.78),.12,crown)
feather_shape("CE_Crown_Crest_B",(.08,-1.25,2.48),(.25,-.96,2.70),.11,edge)

# Four primary wing-finger spars on each side, with layered feather fans.
for side in (-1,1):
    root=(side*.52,-.05,1.92)
    tips=[
      (side*1.10,-.35,2.18),(side*1.65,-.48,2.25),
      (side*2.22,-.50,2.12),(side*2.82,-.38,1.92)]
    for i,tip in enumerate(tips):
        link("CE_Wing_Finger_%s_%d"%(side,i),root,tip,.105,edge)
        # layered secondaries trailing behind each spar
        for j in range(3):
            start=(side*(.78+i*.34),-.02+j*.12,1.92-j*.04)
            end=(tip[0]*.78,tip[1]+.42+j*.16,tip[2]-.20-j*.08)
            feather_shape("CE_Flight_Feather_%s_%d_%d"%(side,i,j),start,end,.13,feather if j%2 else edge)
    # broad inner wing membrane/coverts
    ico("CE_Wing_Coverts_%s"%side,(side*1.05,.10,1.98),(.72,.60,.18),feather,2)
    for j in range(4):
        feather_shape("CE_Secondary_%s_%d"%(side,j),
          (side*(.62+j*.20),.10,1.92),(side*(1.05+j*.32),.70+j*.08,1.72),.14,edge if j%2 else feather)

# Three asymmetrical tail rudder feathers.
for i,(end,w) in enumerate([((-.38,2.20,1.78),.20),((.10,2.42,1.72),.23),((.52,2.12,1.88),.18)]):
    feather_shape("CE_Tail_Rudder_%d"%i,(0,.72,1.78),end,w,edge if i==1 else feather)

# Two legs with rounded gripping toes; avoid blade-like talons.
for side in (-1,1):
    hip=(side*.34,.22,1.42); ankle=(side*.40,.30,.78); foot=(side*.42,-.02,.62)
    link("CE_Leg_%s"%side,hip,ankle,.13,body)
    link("CE_Tarsus_%s"%side,ankle,foot,.10,horn)
    ico("CE_Foot_Pad_%s"%side,foot,(.19,.22,.10),horn,2)
    for t in (-1,0,1):
        link("CE_Rounded_Talon_%s_%s"%(side,t),
             (foot[0]+t*.09,foot[1]-.05,foot[2]),
             (foot[0]+t*.13,foot[1]-.24,foot[2]-.04),.065,horn)

# Apply scale only to keep export dimensions predictable.
for o in list(collection.objects):
    if o.type=="MESH":
        bpy.context.view_layer.objects.active=o;o.select_set(True)
        bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.select_set(False)
bpy.ops.object.select_all(action="DESELECT")
for o in collection.objects:o.select_set(True)
bpy.context.view_layer.objects.active=next(iter(collection.objects),None)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH,export_format="GLB",use_selection=True)
print("Cliffstorm Eagle blockout exported:",EXPORT_PATH)
print("BLOCKOUT ONLY: production rig, ten CE_* clips, PBR maps, prefab, VFX and Unity/device QA pending.")
