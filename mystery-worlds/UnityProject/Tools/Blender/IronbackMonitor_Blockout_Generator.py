"""MYSTERY WORLDS — Ironback Monitor Blender blockout generator.
Run in Blender 4.x. Exports IronbackMonitor_Blockout.glb beside this script.
Silhouette blockout only; not production topology, UV/PBR, rig, clips, VFX, prefab or Unity QA.
"""
import bpy
from pathlib import Path
from mathutils import Vector
CREATURE="IronbackMonitor"
COLLECTION_NAME="MW_IronbackMonitor_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "IronbackMonitor_Blockout.glb")
for obj in list(bpy.data.objects):
    if obj.get("mw_generator")==CREATURE:
        bpy.data.objects.remove(obj,do_unlink=True)
collection=bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection=bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)
def mat(name,color,rough=.7,metal=0):
    m=bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color=(*color,1);m.use_nodes=True
    bs=m.node_tree.nodes.get("Principled BSDF")
    bs.inputs["Base Color"].default_value=(*color,1)
    bs.inputs["Roughness"].default_value=rough
    bs.inputs["Metallic"].default_value=metal
    return m
hide=mat("IM_WarmIronGrey_FlexibleHide",(.19,.21,.20),.76,.08)
scute=mat("IM_DarkBasalt_KeratinScutes",(.105,.12,.115),.48,.22)
seam=mat("IM_MutedCopperBrown_ScuteSeams",(.31,.17,.095),.56,.24)
claw=mat("IM_WeatheredDarkClaw",(.045,.052,.05),.42,.16)
ochre=mat("IM_MineralOchre_Accent",(.42,.30,.14),.58,.12)
eye=mat("IM_RecessedAmberEye",(.38,.27,.12),.28,.12)
def own(o,name,m):
    o.name=name;o["mw_generator"]=CREATURE
    for c in list(o.users_collection):c.objects.unlink(o)
    collection.objects.link(o)
    if m:o.data.materials.append(m)
    return o
def ico(name,loc,scale,m,sub=2):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1,location=loc)
    o=bpy.context.object;o.scale=scale
    return own(o,name,m)
def link(name,a,b,r,m,r2=None):
    a,b=Vector(a),Vector(b);d=b-a
    bpy.ops.mesh.primitive_cone_add(vertices=12,radius1=r,radius2=(r2 if r2 is not None else r*.72),depth=d.length,location=(a+b)*.5)
    o=bpy.context.object;o.rotation_mode="QUATERNION";o.rotation_quaternion=d.to_track_quat("Z","Y")
    return own(o,name,m)
def scute_plate(name,loc,scale,tilt,material):
    o=ico(name,loc,scale,material,2);o.rotation_euler[1]=tilt
    return o
# Long, low torso and broad shoulder mass.
ico("IM_MainBody",(0,.05,1.22),(.72,1.42,.52),hide,3)
ico("IM_DeepShoulder",(0,-.72,1.28),(.78,.78,.58),hide,3)
ico("IM_HipMass",(0,1.00,1.20),(.62,.72,.48),hide,2)
# Wedge head with reinforced blunt muzzle and recessed sensory eyes.
ico("IM_Neck",(0,-1.10,1.30),(.48,.58,.40),hide,2)
ico("IM_WedgeHead",(0,-1.55,1.30),(.43,.48,.31),hide,3)
ico("IM_ReinforcedBluntMuzzle",(0,-1.90,1.16),(.40,.30,.20),scute,2)
for side in (-1,1):
    ico("IM_RecessedEye_%s"%side,(side*.35,-1.72,1.42),(.052,.05,.045),eye,2)
    for j in (-1,0,1):
        link("IM_SensoryWhiskerFrill_%s_%s"%(side,j),(side*.34,-1.86,1.24),(side*(.53+abs(j)*.04),-2.02,1.20+j*.07),.022,ochre,.009)
# Four muscular, splayed limbs and broad toes.
for side in (-1,1):
    for front,y in ((True,-.78),(False,.92)):
        x=side*(.50 if front else .46)
        shoulder=(x,y,1.18);elbow=(side*.70,y-.04,.70);foot=(side*.78,y-.10,.20)
        link("IM_LegUpper_%s_%s"%(side,front),shoulder,elbow,.22,hide,.16)
        ico("IM_LegJoint_%s_%s"%(side,front),elbow,(.20,.20,.18),hide,1)
        link("IM_LegLower_%s_%s"%(side,front),elbow,foot,.15,hide,.10)
        ico("IM_BroadFoot_%s_%s"%(side,front),foot,(.25,.30,.13),hide,2)
        for toe in (-1,0,1,2):
            ico("IM_BroadToe_%s_%s_%s"%(side,front,toe),(foot[0]+side*(toe-0.5)*.10,foot[1]-.18,.15),(.075,.14,.065),claw,1)
# Three large offset shield-scute ridges sloping backward.
scute_plate("IM_DorsalRidge_A",(-.02,-.72,1.78),(.48,.62,.30),-.22,scute)
scute_plate("IM_DorsalRidge_B",(.03,-.10,1.88),(.52,.72,.34),-.12,scute)
scute_plate("IM_DorsalRidge_C",(.00,.58,1.72),(.43,.62,.27),.18,scute)
# Layered overlapping scutes along the spine and both flanks.
for side in (-1,1):
    for i,y in enumerate((-.82,-.42,-.02,.38,.78)):
        z=1.58 if i<3 else 1.50
        scute_plate("IM_FlankShield_%s_%02d"%(side,i),(side*.59,y,z),(.18,.28,.16),side*.16,scute)
        link("IM_CopperSeam_%s_%02d"%(side,i),(side*.70,y-.12,z+.02),(side*.70,y+.12,z-.01),.025,seam,.018)
# Thick counterbalancing tail with reinforced segmented collar at its base.
tail=[(0,1.35,1.25),(0,1.78,1.20),(0,2.20,1.12),(0,2.62,1.02),(0,3.00,.92)]
for i in range(len(tail)-1):
    link("IM_TailSegment_%02d"%i,tail[i],tail[i+1],.24-i*.035,hide,.20-i*.03)
for i in range(3):
    y=1.46+i*.16
    scute_plate("IM_TailCollarScute_%02d"%i,(0,y,1.40-i*.035),(.34,.20,.16),-.10,scute)
# Restrained mineral-ochre flecks between selected scutes.
for side in (-1,1):
    for i,y in enumerate((-.50,.18,.70)):
        ico("IM_OchreMineralAccent_%s_%02d"%(side,i),(side*.70,y,1.48),(.045,.08,.035),ochre,1)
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
print("Ironback Monitor blockout exported:",EXPORT_PATH)
print("BLOCKOUT ONLY: final topology, UV/PBR, quadruped/tail rig, ten IM_* clips, VFX, prefab and Unity/device QA pending.")
