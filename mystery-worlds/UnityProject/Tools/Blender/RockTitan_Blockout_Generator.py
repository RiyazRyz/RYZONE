"""MYSTERY WORLDS — Rock Titan Blender silhouette blockout generator.
Run in Blender 4.x. Exports RockTitan_Blockout.glb beside this script.
Blockout only; not production topology, UV/PBR, articulated rig, clips, VFX, prefab or Unity QA.
"""
import bpy
from pathlib import Path
from mathutils import Vector
CREATURE="RockTitan"
COLLECTION_NAME="MW_RockTitan_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "RockTitan_Blockout.glb")
for obj in list(bpy.data.objects):
    if obj.get("mw_generator")==CREATURE:
        bpy.data.objects.remove(obj,do_unlink=True)
collection=bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection=bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)
def mat(name,color,rough=.8,metal=0):
    m=bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color=(*color,1);m.use_nodes=True
    bs=m.node_tree.nodes.get("Principled BSDF")
    bs.inputs["Base Color"].default_value=(*color,1)
    bs.inputs["Roughness"].default_value=rough
    bs.inputs["Metallic"].default_value=metal
    return m
basalt=mat("RT_CharcoalBasalt",(.095,.11,.13),.88,.04)
edge=mat("RT_WeatheredBasaltEdges",(.22,.25,.28),.78,.05)
quartz=mat("RT_PaleQuartzSeams",(.52,.59,.64),.42,.12)
amber=mat("RT_MutedAmberMineral",(.34,.20,.09),.58,.16)
joint=mat("RT_DarkPivotStone",(.045,.055,.065),.72,.08)
def own(o,name,m):
    o.name=name;o["mw_generator"]=CREATURE
    for c in list(o.users_collection):c.objects.unlink(o)
    collection.objects.link(o)
    if m:o.data.materials.append(m)
    return o
def ico(name,loc,scale,m,sub=1):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1,location=loc)
    o=bpy.context.object;o.scale=scale
    return own(o,name,m)
def link(name,a,b,r,m,r2=None,vertices=8):
    a,b=Vector(a),Vector(b);d=b-a
    bpy.ops.mesh.primitive_cone_add(vertices=vertices,radius1=r,radius2=(r2 if r2 is not None else r*.72),depth=d.length,location=(a+b)*.5)
    o=bpy.context.object;o.rotation_mode="QUATERNION";o.rotation_quaternion=d.to_track_quat("Z","Y")
    return own(o,name,m)
def slab(name,loc,scale,rot,m):
    o=ico(name,loc,scale,m,1);o.rotation_euler[1]=rot
    return o
# Tapered suspended central mass: deliberately non-humanoid and with an open chest void.
ico("RT_TaperedCore_Upper",(0,-.05,2.75),(.78,.56,.92),basalt,2)
ico("RT_TaperedCore_Lower",(0,.02,1.95),(.60,.52,.65),edge,1)
# Deep negative-space chest gap formed by two separate side masses.
ico("RT_LeftChestMass",(-.43,-.18,2.65),(.42,.48,.68),edge,1)
ico("RT_RightChestMass",(.43,-.18,2.62),(.40,.48,.62),basalt,1)
# Small floating crown-stone and visible mineral neck column.
link("RT_MineralNeckColumn",(0,-.02,3.35),(0,-.02,3.83),.19,edge,.14)
ico("RT_FloatingCrownStone",(0,-.02,4.02),(.48,.40,.36),basalt,1)
slab("RT_CrownQuartzFacet",(.12,-.35,4.10),(.22,.08,.12),-.18,quartz)
# Three separated upright dorsal basalt fins with uneven heights and spacing.
link("RT_DorsalFin_Left",(-.40,.35,2.78),(-.62,.42,3.72),.23,basalt,.035)
link("RT_DorsalFin_Center",(0,.42,2.85),(.04,.48,3.95),.27,edge,.045)
link("RT_DorsalFin_Right",(.42,.35,2.72),(.68,.40,3.62),.22,basalt,.03)
# Two unequal stone spars: left arm shorter, right arm longer.
for side,length in ((-1,.78),(1,1.08)):
    shoulder=(side*.62,-.04,2.95)
    elbow=(side*(.72+length*.35),-.05,2.45)
    wrist=(side*(.82+length*.65),-.12,1.95)
    link("RT_ArmUpper_%s"%side,shoulder,elbow,.22,edge,.15)
    ico("RT_ElbowPivot_%s"%side,elbow,(.17,.18,.17),joint,1)
    link("RT_ArmLower_%s"%side,elbow,wrist,.16,basalt,.11)
    ico("RT_WristPivot_%s"%side,wrist,(.14,.15,.14),joint,1)
    # Broad three-pronged mineral hand, no fist or claws.
    palm=(wrist[0]+side*.13,wrist[1]-.05,wrist[2]-.02)
    ico("RT_ThreeProngPalm_%s"%side,palm,(.22,.20,.18),edge,1)
    for i,(dz,dy) in enumerate(((.22,-.04),(0,-.13),(-.22,-.04))):
        start=(palm[0]+side*.10,palm[1],palm[2]+dz*.25)
        end=(palm[0]+side*(.42 if i==1 else .34),palm[1]+dy,palm[2]+dz)
        link("RT_ThreeProng_%s_%02d"%(side,i),start,end,.095,edge,.025)
# Short, widely spaced pillar legs and offset slab feet.
for side in (-1,1):
    hip=(side*.38,.05,1.55)
    ankle=(side*.48,.00,.55)
    link("RT_PillarLeg_%s"%side,hip,ankle,.25,basalt,.20)
    ico("RT_GroundPivot_%s"%side,ankle,(.23,.24,.20),joint,1)
    slab("RT_OffsetSlabFoot_%s"%side,(side*.55,-.12,.27),(.38,.48,.18),side*.16,edge)
# Pale quartz seams as restrained narrow material ridges, not symbols.
for side in (-1,1):
    link("RT_QuartzSeam_Core_%s"%side,(side*.48,-.50,2.25),(side*.35,-.51,2.82),.025,quartz,.018,6)
    link("RT_QuartzSeam_Arm_%s"%side,(side*.70,-.22,2.68),(side*.82,-.24,2.40),.022,quartz,.015,6)
# A few muted amber inclusions embedded in stone surfaces.
for i,loc in enumerate(((-.34,-.48,2.92),(.38,-.46,2.18),(.05,-.48,3.02))):
    ico("RT_MutedAmberInclusion_%02d"%i,loc,(.045,.035,.06),amber,1)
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
print("Rock Titan blockout exported:",EXPORT_PATH)
print("BLOCKOUT ONLY: production topology, UV/PBR, articulated stone rig, ten RT_* clips, VFX, prefab and Unity/device QA pending.")
