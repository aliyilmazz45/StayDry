"""Native Blender asset construction; coordinates: metres, Z up, -Y forward."""
import bpy, math, json, pathlib
from mathutils import Vector
OUT=pathlib.Path(__file__).resolve().parents[1]/'Models_v01'
OUT.mkdir(parents=True,exist_ok=True)
MANIFEST=[]; M={}; WET=[]
PAL={'red':'B92940','cream':'F5E7CD','navy':'26354C','yellow':'EAAE27','teal':'35B3BC','skin':'DFA575','skinlight':'EAB98C','hair':'613B2A','hairlight':'7E4A32','white':'FAF5E8','black':'1B2330','glass':'415A71','chrome':'B7C8CE','tire':'242D37','asphalt':'414B5A','stone':'B0B4B2','paving':'C5BCA8','brick':'B77557','sage':'799B93','blue':'6D91AE','green':'47786A','gold':'F7C548','wood':'9A6745','water':'43CED7'}
def rgb(h):
 v=[int(h[i:i+2],16)/255 for i in (0,2,4)]
 return tuple(x/12.92 if x<=.04045 else ((x+.055)/1.055)**2.4 for x in v)
def mat(key,wet=False,metal=0,rough=.55):
 name=('Wet_' if wet else '')+key
 if name in M:return M[name]
 m=bpy.data.materials.new(name); m.use_nodes=True; col=rgb(PAL.get(key,key)); m.diffuse_color=(*col,1)
 p=m.node_tree.nodes.get('Principled BSDF'); p.inputs['Base Color'].default_value=(*col,1);p.inputs['Roughness'].default_value=rough;p.inputs['Metallic'].default_value=metal
 m['BaseRGB']=list(col);m['BaseRoughness']=rough;m['Wetness01']=0.0
 if wet:WET.append(m)
 M[name]=m;return m
def wetness(w):
 for m in WET:
  p=m.node_tree.nodes.get('Principled BSDF');c=m['BaseRGB'];p.inputs['Base Color'].default_value=(*(x*(1-.42*w) for x in c),1);p.inputs['Roughness'].default_value=max(.13,m['BaseRoughness']-.36*w);p.inputs['Coat Weight'].default_value=.32*w;m['Wetness01']=w
def reset():
 bpy.ops.object.mode_set(mode='OBJECT') if bpy.context.object and bpy.context.object.mode!='OBJECT' else None
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def finish(o,name,material):
 o.name=name
 if material:o.data.materials.append(material)
 if o.type=='MESH':
  for p in o.data.polygons:p.use_smooth=True
 o['AssetSource']='StayDry procedural authored v01';return o
def box(name,loc,scale,material,bevel=.04):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc);o=bpy.context.object;o.scale=scale;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 if bevel:
  mod=o.modifiers.new('RoundedEdges','BEVEL');mod.width=min(bevel,min(scale)*.32);mod.segments=3
  bpy.context.view_layer.objects.active=o;bpy.ops.object.modifier_apply(modifier=mod.name)
  mod=o.modifiers.new('WeightedNormals','WEIGHTED_NORMAL')
 return finish(o,name,material)
def ell(name,loc,scale,material,segments=24,rings=12):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=segments,ring_count=rings,radius=1,location=loc);o=bpy.context.object;o.scale=scale;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return finish(o,name,material)
def cyl(name,a,b,r,material,r2=None,vertices=20):
 a,b=Vector(a),Vector(b);d=b-a
 bpy.ops.mesh.primitive_cone_add(vertices=vertices,radius1=r,radius2=r if r2 is None else r2,depth=d.length,location=(a+b)/2);o=bpy.context.object;o.rotation_mode='QUATERNION';o.rotation_quaternion=d.to_track_quat('Z','Y');return finish(o,name,material)
def curve(name,pts,bevel,material):
 cu=bpy.data.curves.new(name,'CURVE');cu.dimensions='3D';cu.resolution_u=12;cu.bevel_depth=bevel;cu.bevel_resolution=3;s=cu.splines.new('BEZIER');s.bezier_points.add(len(pts)-1)
 for b,p in zip(s.bezier_points,pts):b.co=p;b.handle_left_type='AUTO';b.handle_right_type='AUTO'
 o=bpy.data.objects.new(name,cu);bpy.context.collection.objects.link(o);o.data.materials.append(material)
 bpy.ops.object.select_all(action='DESELECT');o.select_set(True);bpy.context.view_layer.objects.active=o;bpy.ops.object.convert(target='MESH');return bpy.context.object
def lathe(name,rings,material,n=32):
 # rings: z, x-radius, y-radius, y-centre
 vs=[];fs=[]
 for z,rx,ry,cy in rings:
  vs.extend([(rx*math.cos(i*2*math.pi/n),cy+ry*math.sin(i*2*math.pi/n),z) for i in range(n)])
 for j in range(len(rings)-1):
  for i in range(n):a=j*n+i;b=j*n+(i+1)%n;fs.append((a,b,b+n,a+n))
 fs.extend([tuple(range(n-1,-1,-1)),tuple((len(rings)-1)*n+i for i in range(n))])
 me=bpy.data.meshes.new(name);me.from_pydata(vs,[],fs);me.update();o=bpy.data.objects.new(name,me);bpy.context.collection.objects.link(o);return finish(o,name,material)
def torus(name,loc,major,minor,material,rot=(0,0,0),scale=(1,1,1)):
 bpy.ops.mesh.primitive_torus_add(major_radius=major,minor_radius=minor,major_segments=32,minor_segments=8,location=loc,rotation=rot);o=bpy.context.object;o.scale=scale;return finish(o,name,material)
def mesh(name,verts,faces,material):
 me=bpy.data.meshes.new(name);me.from_pydata(verts,[],faces);me.update();o=bpy.data.objects.new(name,me);bpy.context.collection.objects.link(o);return finish(o,name,material)
def bounds(objects):
 pts=[o.matrix_world@Vector(p) for o in objects if o.type=='MESH' for p in o.bound_box]
 if not pts:return Vector((0,0,0)),Vector((1,1,1))
 return Vector(tuple(min(p[i] for p in pts) for i in range(3))),Vector(tuple(max(p[i] for p in pts) for i in range(3)))
def render(path,objects=None,angle=(3,-5,3),resolution=640,engine='BLENDER_EEVEE_NEXT',target=None,transparent=False):
 sc=bpy.context.scene;sc.render.engine=engine;sc.render.resolution_x=resolution;sc.render.resolution_y=resolution;sc.render.resolution_percentage=100
 sc.render.image_settings.file_format='PNG';sc.render.film_transparent=transparent;sc.world.color=(.18,.18,.18)
 world=sc.world;world.use_nodes=True;world.node_tree.nodes['Background'].inputs[0].default_value=(.35,.4,.48,1);world.node_tree.nodes['Background'].inputs[1].default_value=.5
 objs=objects or [o for o in sc.objects if o.type=='MESH' and not o.hide_render]
 mn,mx=bounds(objs);center=(mn+mx)/2 if target is None else Vector(target);diag=(mx-mn).length
 bpy.ops.object.camera_add();cam=bpy.context.object;cam.name='PreviewCamera';cam.location=center+Vector(angle).normalized()*max(3,diag*1.6);cam.rotation_euler=(center-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=max(mx.z-mn.z,(mx.x-mn.x)*.85,(mx.y-mn.y)*.7)*1.35+.12;sc.camera=cam
 lights=[]
 for pos,power,size in [((4,-5,7),900,5),((-4,-2,4),650,4),((1,4,6),1000,4)]:
  bpy.ops.object.light_add(type='AREA',location=center+Vector(pos));l=bpy.context.object;l.data.energy=power;l.data.shape='DISK';l.data.size=size;l.rotation_euler=(center-l.location).to_track_quat('-Z','Y').to_euler();lights.append(l)
 sc.view_settings.view_transform='AgX';sc.render.filepath=str(path);pathlib.Path(path).parent.mkdir(parents=True,exist_ok=True);bpy.ops.render.render(write_still=True)
 for o in [cam]+lights:bpy.data.objects.remove(o,do_unlink=True)
def export(name,objects,preview=True,notes='',rig=False,angle=(3,-5,3)):
 dest=OUT/name;dest.mkdir(parents=True,exist_ok=True)
 bpy.ops.object.select_all(action='DESELECT')
 for o in objects:o.hide_set(False);o.select_set(True)
 active=next((o for o in objects if o.type=='ARMATURE'),objects[0]);bpy.context.view_layer.objects.active=active
 bpy.ops.wm.save_as_mainfile(filepath=str(dest/(name+'.blend')))
 bpy.ops.export_scene.fbx(filepath=str(dest/(name+'.fbx')),use_selection=True,add_leaf_bones=False,bake_anim=rig,bake_anim_use_all_actions=rig,bake_anim_use_nla_strips=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,mesh_smooth_type='FACE',use_mesh_modifiers=True)
 bpy.ops.export_scene.gltf(filepath=str(dest/(name+'.glb')),export_format='GLB',use_selection=True,export_apply=False,export_animations=rig,export_extras=True)
 if preview:render(dest/(name+'_preview.png'),[o for o in objects if o.type=='MESH' and not o.hide_render],angle=angle)
 meshes=[o for o in objects if o.type=='MESH'];tri=sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in meshes)
 mn,mx=bounds(meshes);record={'id':name,'files':[str(p.relative_to(OUT.parent)) for p in dest.iterdir() if p.is_file()],'meshObjects':len(meshes),'triangles':tri,'dimensionsMeters':list(mx-mn),'rigged':rig,'stage':'MODELED_V01','notes':notes};MANIFEST.append(record)
 (OUT/'manifest.json').write_text(json.dumps(MANIFEST,ensure_ascii=False,indent=2),encoding='utf-8');print('ASSET_SAVED '+name,flush=True);return dest
def objects_since(before):return [o for o in bpy.context.scene.objects if o not in before]
