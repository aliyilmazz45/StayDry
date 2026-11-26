import sys,pathlib,bpy,json,bmesh,shutil,tempfile
from mathutils import Vector
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from modelkit import *
old=json.loads((OUT/'character_manifest.json').read_text(encoding='utf-8'))
bpy.ops.wm.open_mainfile(filepath=str(OUT/'CH_A_ReferenceHero/CH_A_ReferenceHero.blend'))
rig=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE');source=next(o for o in bpy.context.scene.objects if o.type=='MESH')
gear_library=pathlib.Path(tempfile.gettempdir())/'staydry_gear_library.blend'
shutil.copy2(pathlib.Path(__file__).resolve().parent/'NativeGearLibrary.blend',gear_library)
with bpy.data.libraries.load(str(gear_library),link=False) as (a,b):b.objects=list(a.objects)
gear={'coat':[],'boots':[],'cap':[]}
loaded=[o for o in b.objects if o]
for o in loaded:bpy.context.collection.objects.link(o)
bpy.context.view_layer.update()
for o in loaded:
 group=o.get('EquipmentGroup','')
 if group in gear:
  world=o.matrix_world.copy();o.parent=rig;o.matrix_world=world
  if group=='coat':o.location.z+=.06
  for mod in o.modifiers:
   if mod.type=='ARMATURE':mod.object=rig
  gear[group].append(o)
for o in loaded:
 if o.get('EquipmentGroup','') not in gear:bpy.data.objects.remove(o,do_unlink=True)
for m in bpy.data.materials:
 if m.get('BaseRGB') and m.name.startswith('Wet_'):WET.append(m)
def projected_wet(w):
 wetness(w)
 for m in bpy.data.materials:
  if not m.name.startswith('CH_A_Project_'):continue
  p=m.node_tree.nodes.get('Principled BSDF');tex=next((n for n in m.node_tree.nodes if n.type=='TEX_IMAGE'),None)
  if not tex:continue
  mix=m.node_tree.nodes.get('WetnessTint')
  if not mix:
   mix=m.node_tree.nodes.new('ShaderNodeHueSaturation');mix.name='WetnessTint';m.node_tree.links.new(tex.outputs['Color'],mix.inputs['Color']);m.node_tree.links.new(mix.outputs['Color'],p.inputs['Base Color'])
  m.node_tree.links.new(tex.outputs['Color'] if w==0 else mix.outputs['Color'],p.inputs['Base Color'])
  mix.inputs['Value'].default_value=1-.32*w;p.inputs['Roughness'].default_value=.65-.42*w;p.inputs['Coat Weight'].default_value=.22*w
configs=[(False,False,False),(True,False,False),(False,True,False),(False,False,True),(True,True,False),(True,False,True),(False,True,True),(True,True,True)]
template=source.data.copy();bpy.data.objects.remove(source,do_unlink=True)
for i,(hat,coat,boots) in enumerate(configs,1):
 for k,objs in gear.items():
  visible={'cap':hat,'coat':coat,'boots':boots}[k]
  for o in objs:o.hide_render=not visible;o.hide_set(not visible)
 body=bpy.data.objects.new('CH_A_ReferenceBody',template.copy());bpy.context.collection.objects.link(body);body.parent=rig
 # Copy the template's shared-rig vertex groups from its source geometry export.
 # Group membership is stored on vertices, but names live on the object.
 names=[b.name for b in rig.data.bones if b.name!='Root']
 for name in names:body.vertex_groups.new(name=name)
 # Recompute explicit proximity weights to avoid relying on library group indices.
 def dist(p,a,b):
  d=b-a;t=max(0,min(1,(p-a).dot(d)/max(1e-8,d.length_squared)));return (p-a-d*t).length
 bones=[b for b in rig.data.bones if b.name!='Root']
 for v in body.data.vertices:
  near=sorted([(dist(v.co,b.head_local,b.tail_local),b.name) for b in bones])[:3];weights=[1/(d+.015)**4 for d,n in near];total=sum(weights)
  for (d,n),w in zip(near,weights):body.vertex_groups[n].add([v.index],w/total,'REPLACE')
 if hat or coat or boots:
  bm=bmesh.new();bm.from_mesh(body.data);remove=[]
  for f in bm.faces:
   center=f.calc_center_median();x,y,z=center
   covered=(boots and z<.32) or (hat and z>1.76) or (coat and .83<z<1.43 and not (abs(x)>.43 and z<1.10))
   if covered:remove.append(f)
  bmesh.ops.delete(bm,geom=remove,context='FACES');bm.to_mesh(body.data);bm.free();body.data.update()
 mod=body.modifiers.new('SharedRig','ARMATURE');mod.object=rig
 objects=[rig,body]+[o for objs in gear.values() for o in objs if not o.hide_render]
 projected_wet(0);dest=export('CH04_%02d'%i,objects,rig=True,notes='Image-derived body plus authored separate garments; shared rig, basic weights. Projection and cloth fit still first-pass.')
 for w in [.25,.5,.75,1]:projected_wet(w);render(dest/('CH04_%02d_Wet%03d.png'%(i,int(w*100))),[o for o in objects if o.type=='MESH'],resolution=512)
 projected_wet(0);bpy.data.objects.remove(body,do_unlink=True)
(OUT/'character_manifest.json').write_text(json.dumps([r for r in old if not r['id'].startswith('CH04_')]+MANIFEST,ensure_ascii=False,indent=2),encoding='utf-8');print('HYBRID_OUTFITS_COMPLETE',flush=True)
