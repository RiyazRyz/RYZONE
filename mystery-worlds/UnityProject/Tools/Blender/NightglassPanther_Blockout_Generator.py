"""MYSTERY WORLDS — Nightglass Panther Blender blockout generator.
Run in Blender 4.x. Exports NightglassPanther_Blockout.glb beside this script.
Silhouette blockout only; not production topology, UV/PBR, rig, clips, VFX, prefab or Unity QA.
"""
import bpy
from pathlib import Path
from mathutils import Vector
CREATURE="NightglassPanther"
COLLECTION_NAME="MW_NightglassPanther_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "NightglassPanther_Blockout.glb")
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
coat=mat("NP_Graphite_ShortCoat",(.045,.055,.07),.82)
glass=mat("NP_SmokyObsidian_ShoulderGlass",(.16,.19,.23),.28,.42)
glassline=mat("NP_SilverGlass_Striation",(.48,.54,.61),.34,.25)
claw=mat("NP_DarkClaw",(.018,.025,.032),.4,.12)
eye=mat("NP_MoonSilver_Eye",(.56,.64,.72),.26,.18)
mark=mat("NP_BrokenMoonSilver_Markings",(.28,.34,.41),.5,.16)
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
def plate(name,loc,scale,rot,m):
    o=ico(name,loc,scale,m,2);o.rotation_euler[1]=rot
    return o
# Long, low stalking torso with deep chest and compact rear.
ico("NP_DeepChest",(0,-.48,1.22),(.70,.88,.55),coat,3)
ico("NP_LongRibcage",(0,.24,1.20),(.60,1.18,.43),coat,3)
ico("NP_CompactHindquarters",(0,1.08,1.20),(.56,.62,.42),coat,2)
ico("NP_Neck",(0,-1.02,1.27),(.44,.62,.40),coat,2)
ico("NP_CompactHead",(0,-1.48,1.25),(.42,.46,.30),coat,3)
ico("NP_LowMuzzle",(0,-1.82,1.13),(.34,.32,.18),coat,2)
# Four low articulated-looking limbs with rounded paws and restrained claws.
for side in (-1,1):
    for front,y in ((True,-.72),(False,.92)):
        x=side*(.46 if front else .40)
        shoulder=(x,y,1.18);elbow=(side*.52,y-.04,.68)
        paw=(side*.54,y-.12,.20)
        link("NP_LegUpper_%s_%s"%(side,front),shoulder,elbow,.18,coat,.13)
        ico("NP_Joint_%s_%s"%(side,front),elbow,(.17,.18,.16),coat,1)
        link("NP_LegLower_%s_%s"%(side,front),elbow,paw,.12,coat,.08)
        ico("NP_Paw_%s_%s"%(side,front),paw,(.22,.26,.13),coat,2)
        for toe in (-1,0,1):
            ico("NP_Toe_%s_%s_%s"%(side,front,toe),(paw[0]+toe*.10,paw[1]-.16,.15),(.07,.12,.06),claw,1)
# Broad swept smoky-glass shoulder armor fins; opaque, rounded, not blades or wings.
plate("NP_LeftShoulderGlassFin",(-.48,-.62,1.63),(.30,.72,.48),-.48,glass)
plate("NP_RightShoulderGlassFin",(.48,-.62,1.63),(.30,.72,.48),.48,glass)
# Thin internal striation ridges on the glass plates.
for side in (-1,1):
    for i in range(3):
        y=-.90+i*.22
        link("NP_GlassStriation_%s_%02d"%(side,i),(side*.70,y,1.72),(side*.66,y+.16,1.50),.025,glassline,.015)
# Split ear tips and short whisker fans.
for side in (-1,1):
    link("NP_SplitEar_%s"%side,(side*.25,-1.55,1.47),(side*.34,-1.67,1.75),.13,coat,.035)
    for j in (-1,0,1):
        link("NP_WhiskerFan_%s_%s"%(side,j),(side*.30,-1.80,1.22),(side*(.54+abs(j)*.04),-1.98,1.20+j*.08),.018,mark,.008)
    ico("NP_Eye_%s"%side,(side*.35,-1.73,1.36),(.055,.045,.045),eye,2)
# Long flexible tail ending in a flattened two-lobed stabilizer.
tail_points=[(0,1.45,1.25),(0,1.85,1.22),(.02,2.22,1.10),(.08,2.52,1.02)]
for i in range(len(tail_points)-1):
    link("NP_TailSegment_%02d"%i,tail_points[i],tail_points[i+1],.105-i*.018,coat,.08-i*.014)
plate("NP_TailStabilizer_Left",(-.18,2.58,1.00),(.23,.32,.10),-.22,glass)
plate("NP_TailStabilizer_Right",(.22,2.58,1.00),(.23,.32,.10),.22,glass)
# Broken broad moon-silver bands, never spots or rosettes.
for side in (-1,1):
    for i,(y,z) in enumerate([(-.05,1.52),(.32,1.50),(.68,1.47)]):
        link("NP_BrokenMoonBand_%s_%02d"%(side,i),(side*.53,y,z),(side*.60,y+.14,z-.04),.035,mark,.025)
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
print("Nightglass Panther blockout exported:",EXPORT_PATH)
print("BLOCKOUT ONLY: final topology, UV/PBR, deformation rig, ten NP_* clips, VFX, prefab and Unity/device QA pending.")
