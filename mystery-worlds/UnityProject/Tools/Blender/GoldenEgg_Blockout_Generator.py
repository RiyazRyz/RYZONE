"""MYSTERY WORLDS — Golden Egg Blender blockout generator.
Run in Blender 4.x. Exports GoldenEgg_Blockout.glb beside this script.
Blockout only; not production topology, UV/PBR texture maps, animation, VFX, prefab or Unity QA.
"""
import bpy, math
from pathlib import Path
from mathutils import Vector
CREATURE="GoldenEgg"
COLLECTION_NAME="MW_GoldenEgg_Blockout"
EXPORT_PATH = str(Path(__file__).resolve().parents[2] / "Assets" / "MysteryWorlds" / "Art" / "BlockoutImports" / "GoldenEgg_Blockout.glb")
for obj in list(bpy.data.objects):
    if obj.get("mw_generator")==CREATURE:
        bpy.data.objects.remove(obj,do_unlink=True)
collection=bpy.data.collections.get(COLLECTION_NAME)
if collection is None:
    collection=bpy.data.collections.new(COLLECTION_NAME)
    bpy.context.scene.collection.children.link(collection)
def mat(name,color,rough,metal):
    m=bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color=(*color,1);m.use_nodes=True
    bs=m.node_tree.nodes.get("Principled BSDF")
    bs.inputs["Base Color"].default_value=(*color,1)
    bs.inputs["Roughness"].default_value=rough
    bs.inputs["Metallic"].default_value=metal
    return m
gold=mat("GE_WarmMetallicGold_Blockout",(.72,.43,.075),.28,.82)
light=mat("GE_LighterGold_EdgeVariation",(.95,.70,.22),.32,.72)
dark=mat("GE_ShadowGold_Band",(.35,.20,.035),.4,.7)
def own(o,name,material):
    o.name=name;o["mw_generator"]=CREATURE
    for c in list(o.users_collection):c.objects.unlink(o)
    collection.objects.link(o)
    if material:o.data.materials.append(material)
    return o
# Build a smooth lathed egg profile with a softly flattened base and offset crown.
profile=[(0.0,0.0),(.34,.0),(.52,.10),(.67,.30),(.76,.58),(.78,.88),(.72,1.18),(.60,1.46),(.43,1.68),(.24,1.82),(.08,1.88),(0.0,1.89)]
segments=64
verts=[];faces=[]
for radius,z in profile:
    for i in range(segments):
        a=2*math.pi*i/segments
        verts.append((radius*math.cos(a),radius*math.sin(a),z))
for ring in range(len(profile)-1):
    for i in range(segments):
        a=ring*segments+i;b=ring*segments+(i+1)%segments
        c=(ring+1)*segments+(i+1)%segments;d=(ring+1)*segments+i
        faces.append((a,b,c,d))
mesh=bpy.data.meshes.new("GE_EggShell_BlockoutMesh")
mesh.from_pydata(verts,[],faces);mesh.materials.append(gold);mesh.materials.append(light);mesh.materials.append(dark)
mesh.update()
egg=bpy.data.objects.new("GE_MainEggShell",mesh);collection.objects.link(egg);egg["mw_generator"]=CREATURE
for poly in mesh.polygons:
    poly.use_smooth=True
    ring=poly.index//segments
    if ring in (3,6,8):poly.material_index=1
# Three shallow irregular mineral-like bands: material ridges, not symbols or glyphs.
def band(name,z,rx,ry,thickness,material,phase):
    cu=bpy.data.curves.new(name,"CURVE");cu.dimensions="3D";cu.bevel_depth=thickness;cu.bevel_resolution=2
    sp=cu.splines.new("POLY");sp.points.add(95)
    for i,p in enumerate(sp.points):
        a=2*math.pi*i/96
        wobble=1+.025*math.sin(3*a+phase)+.012*math.sin(7*a-phase)
        p.co=(rx*wobble*math.cos(a),ry*wobble*math.sin(a),z+.025*math.sin(2*a+phase),1)
    sp.use_cyclic_u=True
    obj=bpy.data.objects.new(name,cu);collection.objects.link(obj);obj["mw_generator"]=CREATURE;cu.materials.append(material)
band("GE_MineralBand_Lower",.62,.755,.755,.018,light,.2)
band("GE_MineralBand_Middle",.98,.755,.755,.016,dark,1.1)
band("GE_MineralBand_Upper",1.30,.635,.635,.014,light,2.0)
# Apply transforms and export selected blockout collection only.
for obj in list(collection.objects):
    if obj.type=="MESH":
        bpy.context.view_layer.objects.active=obj;obj.select_set(True)
        bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);obj.select_set(False)
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:obj.select_set(True)
bpy.context.view_layer.objects.active=egg
Path(EXPORT_PATH).parent.mkdir(parents=True, exist_ok=True)
bpy.ops.export_scene.gltf(filepath=EXPORT_PATH,export_format="GLB",use_selection=True)
print("Golden Egg blockout exported:",EXPORT_PATH)
print("BLOCKOUT ONLY: final topology, UV/GE_Albedo, GE_Normal, GE_MetallicSmoothness, GE_AO, LOD, GE_Reveal, AC_GoldenEgg, reveal VFX, prefab and Unity/device QA pending.")
