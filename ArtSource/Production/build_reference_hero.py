import sys,pathlib,bpy,math,shutil,json,array
from mathutils import Vector
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from modelkit import *
import character as ch
ch.make_character();rig=ch.RIG
for group,objs in ch.GROUPS.items():
 for o in objs:bpy.data.objects.remove(o,do_unlink=True)
raw=OUT.parent/'References/Character_A/SourceShape.glb'
if not raw.exists():raw=next((OUT.parent/'AI_Mesh_Trial_ShapeOnly').rglob('white_mesh.glb'))
bpy.ops.import_scene.gltf(filepath=str(raw));objs=[o for o in bpy.context.scene.objects if o.type=='MESH']
mn,mx=bounds(objs);height=mx.z-mn.z;factor=1.85/height
for o in objs:
 bpy.context.view_layer.objects.active=o;o.select_set(True);bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
 for v in o.data.vertices:v.co=(v.co-Vector(((mn.x+mx.x)/2,(mn.y+mx.y)/2,mn.z)))*factor
 mod=o.modifiers.new('MobileRetopologyFirstPass','DECIMATE');mod.ratio=min(1,24000/max(1,len(o.data.polygons)));bpy.ops.object.modifier_apply(modifier=mod.name)
 for poly in o.data.polygons:poly.use_smooth=True
dest=OUT/'CH_A_ReferenceHero';dest.mkdir(exist_ok=True);tex=dest/'Textures';tex.mkdir(exist_ok=True)
materials=[];pixels=[]
for direction in ['front','back','left','right']:
 src=OUT.parent/'References/Character_A'/('CH_Base_A_v02_'+direction+'.jpg');dst=tex/src.name;shutil.copy2(src,dst)
 m=bpy.data.materials.new('CH_A_Project_'+direction);m.use_nodes=True;p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Roughness'].default_value=.65
 node=m.node_tree.nodes.new('ShaderNodeTexImage');node.image=bpy.data.images.load(str(dst),check_existing=True);node.extension='EXTEND';m.node_tree.links.new(node.outputs['Color'],p.inputs['Base Color']);m['Source']='Approved reference projection; shading is baked in the reference';materials.append(m)
 pix=array.array('f',[0])*(len(node.image.pixels));node.image.pixels.foreach_get(pix);pixels.append((pix,int(node.image.size[0]),int(node.image.size[1])))
fallbacks=[mat('hair'),mat('red',True),mat('navy',True),mat('skin',True),mat('cream'),mat('red',True)]
for o in objs:
 o.name='CH_A_ReferenceMesh';o.data.materials.clear()
 for m in materials:o.data.materials.append(m)
 for m in fallbacks:o.data.materials.append(m)
 uv=o.data.uv_layers.new(name='ReferenceProjectionUV')
 for poly in o.data.polygons:
  # Front/back projection covers the body. Side references are used mainly on the head.
  normal=poly.normal;center=poly.center
  side=abs(normal.x)>abs(normal.y)*1.4 and center.z>1.38
  mi=(2 if normal.x<0 else 3) if side else (0 if normal.y<0 else 1);poly.material_index=mi
  for li in poly.loop_indices:
   v=o.data.vertices[o.data.loops[li].vertex_index].co
   if mi==0:u=(448+v.x/1.095*600)/896;vv=1-(1120-v.z/1.85*1030)/1200
   elif mi==1:u=(448-v.x/1.095*575)/896;vv=1-(1124-v.z/1.85*1034)/1200
   elif mi==2:u=(448+v.y/.35*176)/896;vv=1-(1126-v.z/1.85*1036)/1200
   else:u=(448-v.y/.35*176)/896;vv=1-(1126-v.z/1.85*1036)/1200
   uv.data[li].uv=(u,vv)
  # Do not project the reference's gray studio background onto the mesh silhouette.
  coord=sum((uv.data[li].uv for li in poly.loop_indices),Vector((0,0)))/len(poly.loop_indices)
  pix,width,height=pixels[mi];px=max(0,min(width-1,int(coord.x*width)));py=max(0,min(height-1,int(coord.y*height)));off=(py*width+px)*4;color=pix[off:off+3]
  background=max(color)-min(color)<.18 and max(color)>.45
  side_body=abs(normal.x)>.45 and center.z<1.39
  if center.z>1.71:poly.material_index=4
  elif center.z<.14:poly.material_index=8 if center.z<.055 else 9
  elif background or side_body:
   if center.z>1.39:poly.material_index=4 if center.y>.0 and center.z>1.59 else 7
   elif center.z>.92:poly.material_index=7 if abs(center.x)>.4 and center.z<1.10 else 5
   elif center.z>.14:poly.material_index=6
   else:poly.material_index=8 if center.z<.055 else 9
  # Clean, consistent garment colours avoid baking the photo background onto seams/hands.
  if center.z<1.49:
   if abs(center.x)>.43 and center.z<1.10:poly.material_index=7
   elif abs(center.x)>.38 and 1.04<center.z<1.11:poly.material_index=8
   elif center.z>1.42 and abs(center.x)<.10:poly.material_index=7
   elif center.z>.925:poly.material_index=5
   elif center.z>.885:poly.material_index=5
   elif center.z>.14:poly.material_index=6
   else:poly.material_index=8 if center.z<.055 else 9
 # Skin to the shared rig using distance-to-bone falloff; artist deformation review still required.
 bones=[b for b in rig.data.bones if b.name!='Root'];groups={b.name:o.vertex_groups.new(name=b.name) for b in bones}
 def distance(p,a,b):
  d=b-a;t=max(0,min(1,(p-a).dot(d)/max(1e-8,d.length_squared)));return (p-a-d*t).length
 for v in o.data.vertices:
  candidates=sorted([(distance(v.co,b.head_local,b.tail_local),b.name) for b in bones])[:3];weights=[1/(d+.015)**4 for d,n in candidates];total=sum(weights)
  for (d,n),w in zip(candidates,weights):groups[n].add([v.index],w/total,'REPLACE')
 mod=o.modifiers.new('SharedRig_InitialWeights','ARMATURE');mod.object=rig;o.parent=rig;o['Review']='Geometry from anonymous official Hunyuan3D demo, reference-projected textures, basic automated weights. Seams and deformation require review.'
ch.animations(rig)
bpy.ops.file.pack_all();export('CH_A_ReferenceHero',[rig]+objs,rig=True,notes='Image-derived geometry, four-reference projection, initial shared-rig weights. Material projection seams and deformation are not final art approval.')
# Store provenance separate from authored-native model claims.
(dest/'PROVENANCE.json').write_text(json.dumps({'geometry':'tencent/Hunyuan3D-2.1 official public demo, anonymous shape_generation','input':'user-approved CH_Base_A_v02_approval.jpg','textures':'Projection from user-supplied reference images; no generative repaint','rig':'StayDry authored skeleton and initial proximity weights','requiresReview':['Projection seams','Deformation','Clothing fitting','Provider output licence for release']},indent=2),encoding='utf-8')
print('REFERENCE_HERO_COMPLETE',flush=True)
