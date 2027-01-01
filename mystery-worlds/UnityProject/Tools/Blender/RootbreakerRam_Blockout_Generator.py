"""MYSTERY WORLDS — Rootbreaker Ram Blender blockout generator.
Run in Blender 4.x. Exports RootbreakerRam_Blockout.glb beside this script.
Silhouette blockout only; not production topology, UV/PBR, rig, clips, VFX, prefab or Unity QA.
"""
import bpy
from pathlib import Path
from mathutils import Vector
CREATURE="RootbreakerRam"
COLLECTION_NAME="MW_RootbreakerRam_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "RootbreakerRam_Blockout.glb")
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
hide=mat("RR_DarkUmber_Hide",(.19,.14,.095),.88)
mantle=mat("RR_BarkCeramic_Mantle",(.24,.27,.16),.72,.08)
horn=mat("RR_WeatheredMineral_Horn",(.38,.30,.17),.58,.12)
hoof=mat("RR_Basalt_SplitHoof",(.055,.06,.052),.55)
vein=mat("RR_MutedFernMineral_Inlay",(.18,.29,.16),.65)
eye=mat("RR_WarmMineral_Eye",(.58,.39,.12),.3,0)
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
def plate(name,loc,scale,rot,m=mantle):
    o=ico(name,loc,scale,m,2);o.rotation_euler[1]=rot
    return o
# Low, broad, forward-weighted body and deep chest.
ico("RR_DeepChest",(0,-.48,1.48),(.78,.92,.68),hide,3)
ico("RR_BroadRibcage",(0,.20,1.48),(.72,1.02,.58),hide,3)
ico("RR_CompactHindquarters",(0,1.00,1.40),(.62,.68,.52),hide,2)
ico("RR_Neck",(0,-1.05,1.62),(.55,.60,.57),hide,2)
ico("RR_WideMuzzle",(0,-1.52,1.45),(.48,.48,.32),hide,2)
ico("RR_LowerJaw",(0,-1.43,1.24),(.40,.42,.16),hoof,2)
# Four strong legs, fetlocks, broad split hooves.
for side in (-1,1):
    for front,y in ((True,-.85),(False,.95)):
        x=side*(.50 if front else .43)
        shoulder=(x,y,1.35);knee=(side*.57,y-.05,.76 if front else .78)
        fetlock=(side*.58,y-.10,.28)
        link("RR_LegUpper_%s_%s"%(side,front),shoulder,knee,.22,hide)
        ico("RR_Knee_%s_%s"%(side,front),knee,(.23,.22,.20),mantle,1)
        link("RR_LegLower_%s_%s"%(side,front),knee,fetlock,.14,hide)
        ico("RR_HoofCrown_%s_%s"%(side,front),(fetlock[0],fetlock[1]-.05,.20),(.24,.25,.16),hoof,2)
        for toe in (-1,1):
            ico("RR_SplitHoof_%s_%s_%s"%(side,front,toe),
                (fetlock[0]+toe*.12,fetlock[1]-.20,.13),(.12,.25,.13),hoof,1)
# Overlapping bark-ceramic shoulder and upper-back shield plates.
for i,(x,y,z,sx,sy,sz,angle) in enumerate([
(-.48,-.78,1.98,.25,.52,.40,-.30),(-.20,-.90,2.10,.26,.58,.44,-.12),
(.20,-.90,2.10,.26,.58,.44,.12),(.48,-.78,1.98,.25,.52,.40,.30),
(-.42,-.15,1.98,.23,.52,.36,-.24),(.42,-.15,1.98,.23,.52,.36,.24),
(-.24,.38,1.91,.22,.46,.32,-.16),(.24,.38,1.91,.22,.46,.32,.16)]):
    plate("RR_BarkCeramic_ShieldPlate_%02d"%i,(x,y,z),(sx,sy,sz),angle)
# Two asymmetrical swept-back layered crown horns.
link("RR_LeftHornRoot",(-.28,-1.22,1.90),(-.43,-1.50,2.20),.22,horn,.15)
link("RR_LeftHornSweep",(-.43,-1.50,2.20),(-.78,-1.82,2.45),.15,horn,.045)
link("RR_RightHornRoot",(.28,-1.22,1.90),(.43,-1.48,2.18),.24,horn,.16)
link("RR_RightHornSweep",(.43,-1.48,2.18),(.80,-1.72,2.66),.16,horn,.045)
# Flattened mineral ridges on horn roots, kept organic and non-architectural.
plate("RR_LeftHornRootFlare",(-.40,-1.39,2.13),(.19,.34,.16),-.55,horn)
plate("RR_RightHornRootFlare",(.40,-1.38,2.12),(.20,.34,.17),.55,horn)
for side in (-1,1):
    ico("RR_AlertEye_%s"%side,(side*.43,-1.63,1.68),(.065,.06,.055),eye,2)
# Root-vein mineral inlays as subtle short raised lines.
for i,(a,b) in enumerate([
((-.43,-.83,2.16),(-.28,-.62,2.24)),((-.20,-.98,2.22),(-.10,-.70,2.28)),
((.20,-.98,2.22),(.10,-.70,2.28)),((.43,-.83,2.16),(.28,-.62,2.24)),
((-.30,.05,2.12),(-.16,.28,2.16)),((.30,.05,2.12),(.16,.28,2.16))]):
    link("RR_RootVein_Inlay_%02d"%i,a,b,.035,vein,.025)
# Short tail with a modest tuft, not a weapon.
link("RR_Tail",(0,1.38,1.48),(0,1.90,1.34),.10,hide,.07)
ico("RR_TailTuft",(0,1.98,1.32),(.15,.22,.13),mantle,1)
for obj in list(collection.objects):
    if obj.type=="MESH":
        bpy.context.view_layer.objects.active=obj;obj.select_set(True)
        bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);obj.select_set(False)
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:obj.select_set(True)
bpy.context.view_layer.objects.active=next(iter(collection.objects),None)
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH,export_format="GLB",use_selection=True)
print("Rootbreaker Ram blockout exported:",EXPORT_PATH)
print("BLOCKOUT ONLY: production topology, UV/PBR, rig, ten RR_* clips, VFX, prefab and Unity/device QA pending.")
