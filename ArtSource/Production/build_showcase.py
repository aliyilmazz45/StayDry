import sys,pathlib,bpy,math,json
from mathutils import Vector
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from modelkit import *
reset();sc=bpy.context.scene
def append(name,loc=(0,0,0),rz=0,scale=1):
 source=OUT/name/(name+'.blend')
 with bpy.data.libraries.load(str(source),link=False) as (a,b):b.objects=list(a.objects)
 obs=[o for o in b.objects if o]
 for o in obs:bpy.context.collection.objects.link(o)
 anchor=bpy.data.objects.new(name+'_Instance',None);bpy.context.collection.objects.link(anchor)
 for o in obs:
  if o.parent is None:o.parent=anchor
 anchor.location=loc;anchor.rotation_euler.z=rz;anchor.scale=(scale,scale,scale)
 return obs
for j in range(7):
 y=8-j*4;append('RD_Walkway',(0,y,0))
 for s in [-1,1]:
  append('RD_Asphalt',(s*3.51,y,-.16))
  for i in range(4):append('RD_CurbStraight',(s*1.91,y-1.5+i,-.08))
  append('RD_Walkway',(s*6.0,y,0),scale=.55)
for j in range(5):
 y=7-j*4
 for s in [-1,1]:
  append(('EN_Shop_%02d'%(j%2+1)) if j%2==0 else ('EN_House_%02d'%(j%3+1)),(s*7.15,y,0),rz=-s*math.pi/2)
  append('EN_Lamp',(s*5.5,y-1.7,0),scale=.85)
  if j%2==0:append('EN_Planter',(s*5.6,y+.9,0),scale=.75)
append('VH02_Minibus',(-3.51,-1,-.09));append('RD_Puddle1',(-2.7,-3,-.1));append('RD_Puddle2',(3.3,-6,-.1))
char=append('CH04_08',(0,5,.04));append('UM01_UmbrellaOpen',(.43,4.93,1.1))
for x in [-.2,.2]:
 for j in range(3):append('IT01_Coin',(x,1-j*.8,.25),scale=.6)
sc.render.engine='CYCLES';sc.cycles.samples=24;sc.cycles.use_denoising=True;sc.render.resolution_x=1000;sc.render.resolution_y=1250;sc.render.resolution_percentage=100
sc.world.use_nodes=True;sc.world.node_tree.nodes['Background'].inputs[0].default_value=(.24,.32,.43,1);sc.world.node_tree.nodes['Background'].inputs[1].default_value=.55
for pos,power,size in [((0,0,16),2400,14),((-10,-2,10),1400,8),((6,4,9),1700,8)]:
 bpy.ops.object.light_add(type='AREA',location=pos);l=bpy.context.object;l.data.energy=power;l.data.shape='DISK';l.data.size=size;l.rotation_euler=(Vector((0,-2,0))-l.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(7.5,16,11));cam=bpy.context.object;cam.rotation_euler=(Vector((0,-4,1.0))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='PERSP';cam.data.lens=42;sc.camera=cam
dest=OUT.parent/'Showcase';dest.mkdir(exist_ok=True);sc.render.filepath=str(dest/'Street_3D_Showcase_v01.png');bpy.ops.wm.save_as_mainfile(filepath=str(dest/'Street_3D_Showcase_v01.blend'));bpy.ops.render.render(write_still=True)
print('SHOWCASE_COMPLETE',flush=True)
