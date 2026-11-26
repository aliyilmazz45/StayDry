import bpy,sys,pathlib,json
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from modelkit import *
reset();raw=next((OUT.parent/'AI_Mesh_Trial_ShapeOnly').rglob('white_mesh.glb'));bpy.ops.import_scene.gltf(filepath=str(raw));objs=[o for o in bpy.context.scene.objects if o.type=='MESH'];mn,mx=bounds(objs);print('AI_MESH_BOUNDS',list(mn),list(mx),flush=True)
for o in objs:
 o.data.materials.clear();o.data.materials.append(mat('cream'))
dest=OUT.parent/'AI_Mesh_Trial_ShapeOnly';render(dest/'Geometry_preview.png',objs,resolution=768);bpy.ops.wm.save_as_mainfile(filepath=str(dest/'Geometry.blend'))
