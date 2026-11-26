import bpy,math
from mathutils import Vector
from modelkit import *
GROUPS={}; RIG=None
def part(o,group,bone=None):
 GROUPS.setdefault(group,[]).append(o)
 if bone:
  o['BindBone']=bone
 return o
def make_character():
 global RIG
 reset();GROUPS.clear()
 skin=mat('skin',True); cream=mat('cream',True);red=mat('red',True);navy=mat('navy',True);hair=mat('hair');yellow=mat('yellow',True,rough=.4)
 # Torso and continuous loose trousers.
 part(lathe('Sweatshirt',[(.86,.155,.10,0),(.9,.18,.115,0),(1.15,.165,.11,0),(1.35,.205,.105,0),(1.4,.17,.095,0)],red),'base','Chest')
 part(lathe('Sweatshirt_Hem',[(.855,.158,.103,0),(.9,.176,.112,0)],cream),'base','Hips')
 part(torus('Crewneck',(0,0,1.405),.079,.014,cream,scale=(1,.8,1)),'base','Chest')
 part(ell('TrouserHip',(0,0,.87),(.181,.112,.13),navy),'base','Hips')
 for sign,suffix in [(-1,'L'),(1,'R')]:
  x=sign*.097
  leg=lathe('LooseTrouser_'+suffix,[(.14,.077,.079,-.005),(.2,.075,.075,0),(.49,.081,.082,0),(.58,.085,.085,0),(.84,.095,.10,0),(.92,.085,.09,0)],navy)
  leg.location.x=x;part(leg,'base','Leg.'+suffix)
  part(torus('TrouserCuff_'+suffix,(x,0,.17),.075,.011,navy,scale=(1,1,1.2)),'base','Leg.'+suffix)
  part(ell('SneakerSole_'+suffix,(x,-.047,.045),(.088,.16,.043),mat('cream')),'shoes','Foot.'+suffix)
  part(ell('Sneaker_'+suffix,(x,-.033,.089),(.082,.147,.061),mat('red',True)),'shoes','Foot.'+suffix)
  part(ell('SneakerToe_'+suffix,(x,-.137,.074),(.083,.065,.047),cream),'shoes','Foot.'+suffix)
  for dz in range(2):part(box('SneakerStrap_'+suffix+str(dz),(x,-.088+dz*.043,.139),(.117,.024,.012),cream,.004),'shoes','Foot.'+suffix)
  shoulder=(sign*.183,0,1.34);elbow=(sign*.345,0,1.12);wrist=(sign*.48,-.015,.91)
  part(ell('ShoulderRound_'+suffix,shoulder,(.087,.085,.09),red),'base','UpperArm.'+suffix)
  part(cyl('SleeveUpper_'+suffix,shoulder,elbow,.082,red,r2=.072),'base','UpperArm.'+suffix)
  part(ell('SleeveElbow_'+suffix,elbow,(.074,.074,.078),red),'base','Forearm.'+suffix)
  part(cyl('SleeveLower_'+suffix,elbow,wrist,.073,red,r2=.056),'base','Forearm.'+suffix)
  part(cyl('CreamCuff_'+suffix,Vector(wrist)+(Vector(elbow)-Vector(wrist)).normalized()*.025,Vector(wrist)-(Vector(elbow)-Vector(wrist)).normalized()*.022,.058,cream),'base','Forearm.'+suffix)
  palm=Vector(wrist)+Vector((sign*.03,-.008,-.064));part(ell('Palm_'+suffix,palm,(.047,.029,.069),skin),'skin','Hand.'+suffix)
  for i in range(4):
   a=palm+Vector((sign*(-.031+i*.02),-.005,-.035));b=a+Vector((sign*.012,0,-(.071-abs(i-1.2)*.009)))
   part(cyl('Finger_'+suffix+str(i),a,b,.011,skin,r2=.009,vertices=12),'skin','Hand.'+suffix);part(ell('FingerTip_'+suffix+str(i),b,(.009,.009,.012),skin,12,8),'skin','Hand.'+suffix)
  part(ell('Thumb_'+suffix,palm+Vector((-sign*.041,-.009,.005)),(.02,.024,.041),skin,16,8),'skin','Hand.'+suffix)
  # Boots are a separate skinned equipment group, same sole plane.
  part(lathe('BootShaft_'+suffix,[(.05,.083,.095,-.012),(.12,.083,.09,0),(.37,.075,.072,0),(.4,.081,.077,0)],navy),'boots','Foot.'+suffix);GROUPS['boots'][-1].location.x=x
  part(ell('BootToe_'+suffix,(x,-.085,.088),(.09,.157,.074),navy),'boots','Foot.'+suffix)
  part(ell('BootSole_'+suffix,(x,-.065,.034),(.095,.174,.035),cream),'boots','Foot.'+suffix)
  part(torus('BootYellowBand_'+suffix,(x,0,.382),.077,.016,yellow,scale=(1,1,1.3)),'boots','Foot.'+suffix)
  # Raincoat sleeves follow the same arm bones.
  part(ell('CoatShoulder_'+suffix,shoulder,(.10,.096,.102),yellow),'coat','UpperArm.'+suffix)
  part(cyl('CoatUpper_'+suffix,shoulder,elbow,.094,yellow,r2=.086),'coat','UpperArm.'+suffix)
  part(ell('CoatElbow_'+suffix,elbow,(.087,.087,.087),yellow),'coat','Forearm.'+suffix)
  part(cyl('CoatLower_'+suffix,elbow,Vector(wrist)+Vector((0,0,.015)),.087,yellow,r2=.069),'coat','Forearm.'+suffix)
  part(box('CoatPocket_'+suffix,(sign*.116,-.13,.91),(.105,.027,.115),yellow,.018),'coat','Hips')
 # Neck/head with readable sculpted facial forms, attached to Head.
 part(cyl('Neck',(0,0,1.35),(0,0,1.5),.061,skin),'skin','Neck')
 part(ell('Head',(0,-.008,1.63),(.163,.141,.208),skin),'skin','Head')
 part(ell('Jaw',(0,-.033,1.525),(.115,.105,.083),skin),'skin','Head')
 for sign,suffix in [(-1,'L'),(1,'R')]:
  part(ell('Ear_'+suffix,(sign*.16,.003,1.63),(.031,.029,.048),skin),'skin','Head')
  part(ell('EyeWhite_'+suffix,(sign*.065,-.133,1.665),(.037,.012,.049),mat('white')),'skin','Head')
  part(ell('Iris_'+suffix,(sign*.063,-.146,1.665),(.022,.005,.031),mat('hair')),'skin','Head')
  part(ell('Pupil_'+suffix,(sign*.061,-.151,1.665),(.010,.003,.020),mat('black')),'skin','Head')
  part(ell('EyeGlint_'+suffix,(sign*.061-.005,-.155,1.677),(.005,.002,.007),mat('white'),12,8),'skin','Head')
  part(curve('Eyebrow_'+suffix,[(sign*.026,-.137,1.727),(sign*.065,-.148,1.742),(sign*.105,-.129,1.728)],.010,hair),'skin','Head')
 part(ell('Nose',(0,-.150,1.606),(.027,.030,.035),skin),'skin','Head')
 part(curve('Smile',[(-.052,-.124,1.545),(0,-.144,1.535),(.052,-.124,1.545)],.0035,mat('hair')),'skin','Head')
 part(ell('HairBack',(0,.045,1.737),(.168,.12,.119),hair),'hair','Head')
 part(ell('HairScalp',(0,.006,1.785),(.169,.144,.105),hair),'hair','Head')
 for i in range(9):
  a=i*2.399; x=.126*math.cos(a);y=.09*math.sin(a);z=1.793+.04*math.cos(a*.7)
  o=ell('HairWave_'+str(i),(x,y-.01,z),(.060,.085,.038),hair);o.rotation_euler=(.15*math.sin(a),.25*math.cos(a),a*.3);part(o,'hair','Head')
 for i in range(4):
  o=ell('ForeheadWave_'+str(i),(-.105+i*.055,-.102,1.79),(.042,.055,.044),hair);o.rotation_euler[1]=-.35;part(o,'hair','Head')
 part(lathe('RaincoatBody',[(.76,.19,.128,0),(.81,.204,.133,0),(1.16,.183,.125,0),(1.34,.222,.12,0),(1.4,.18,.105,0)],yellow),'coat','Chest')
 part(torus('HoodDown',(0,.04,1.385),.095,.039,yellow,scale=(1.25,1,.62)),'coat','Chest')
 part(box('CoatStormFlap',(0,-.134,1.09),(.024,.014,.61),yellow,.009),'coat','Chest')
 for z in [.84,1.03,1.23,1.36]:part(ell('CoatSnap',(0,-.147,z),(.009,.005,.009),mat('gold'),12,8),'coat','Chest')
 # Cap shell uses hemispherical rings, preserves side hair when equipped.
 part(lathe('CapCrown',[(1.76,.175,.15,.005),(1.80,.172,.147,.006),(1.87,.115,.105,.012),(1.9,.02,.02,.012)],navy),'cap','Head')
 part(ell('CapVisor',(0,-.15,1.765),(.18,.12,.017),navy),'cap','Head')
 part(curve('CapPiping',[(-.16,-.18,1.76),(-.09,-.255,1.758),(0,-.27,1.755),(.09,-.255,1.758),(.16,-.18,1.76)],.004,cream),'cap','Head')
 part(ell('CapButton',(0,.01,1.905),(.013,.013,.009),navy),'cap','Head')
 # Unify garment and hair volumes before skinning so joints do not have open rims.
 for group,material,name,voxel in [('base',red,'Sweatshirt_Smooth',.010),('coat',yellow,'Raincoat_Smooth',.010),('hair',hair,'Hair_Sculpt',.006),('skin',skin,'Skin_Sculpt',.006)]:
  selected=[o for o in GROUPS[group] if o.type=='MESH' and len(o.data.materials) and o.data.materials[0]==material]
  if len(selected)<2:continue
  bpy.ops.object.select_all(action='DESELECT')
  for o in selected:o.select_set(True);GROUPS[group].remove(o)
  bpy.context.view_layer.objects.active=selected[0];bpy.ops.object.join();o=bpy.context.object;o.name=name
  bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
  o.data.remesh_voxel_size=voxel;bpy.ops.object.voxel_remesh()
  smooth=o.modifiers.new('SurfaceRelax','SMOOTH');smooth.factor=.7;smooth.iterations=3;bpy.ops.object.modifier_apply(modifier=smooth.name)
  dec=o.modifiers.new('MobileMeshBudget','DECIMATE');dec.ratio=.5;bpy.ops.object.modifier_apply(modifier=dec.name)
  for p in o.data.polygons:p.use_smooth=True
  o['SpatialSkin']=True;o['BindBone']='Head' if group=='hair' else 'Chest';GROUPS[group].append(o)
 # Standard named humanoid skeleton; modular mesh objects share it.
 arm=bpy.data.armatures.new('StayDry_Humanoid');rig=bpy.data.objects.new('CH_A_Rig',arm);bpy.context.collection.objects.link(rig);bpy.context.view_layer.objects.active=rig;rig.select_set(True);bpy.ops.object.mode_set(mode='EDIT')
 bones=[('Root',(0,0,0),(0,0,.18),None),('Hips',(0,0,.88),(0,0,1.01),'Root'),('Spine',(0,0,1.01),(0,0,1.19),'Hips'),('Chest',(0,0,1.19),(0,0,1.39),'Spine'),('Neck',(0,0,1.39),(0,0,1.49),'Chest'),('Head',(0,0,1.49),(0,0,1.81),'Neck')]
 for sign,suffix in [(-1,'L'),(1,'R')]:
  bones.extend([('UpperLeg.'+suffix,(sign*.097,0,.89),(sign*.097,0,.53),'Hips'),('LowerLeg.'+suffix,(sign*.097,0,.53),(sign*.097,0,.12),'UpperLeg.'+suffix),('Foot.'+suffix,(sign*.097,0,.12),(sign*.097,-.16,.06),'LowerLeg.'+suffix),('UpperArm.'+suffix,(sign*.183,0,1.34),(sign*.345,0,1.12),'Chest'),('Forearm.'+suffix,(sign*.345,0,1.12),(sign*.48,-.015,.91),'UpperArm.'+suffix),('Hand.'+suffix,(sign*.48,-.015,.91),(sign*.52,-.02,.80),'Forearm.'+suffix)])
 for name,a,b,parent in bones:
  bone=arm.edit_bones.new(name);bone.head=a;bone.tail=b
  if parent:bone.parent=arm.edit_bones[parent]
 bpy.ops.object.mode_set(mode='OBJECT');rig['RigStage']='Authored common rig, basic weights and starter actions; deformation polish pending'
 for group,objects in GROUPS.items():
  for o in objects:
   bind=o.get('BindBone','Chest');o['EquipmentGroup']=group
   if o.get('SpatialSkin'):
    names=['Hips','Chest','Neck','Head','UpperArm.L','Forearm.L','Hand.L','UpperArm.R','Forearm.R','Hand.R'];groups={n:o.vertex_groups.new(name=n) for n in names}
    for v in o.data.vertices:
     pos=o.matrix_world@v.co;x,y,z=pos;ax=abs(x);suf='L' if x<0 else 'R'
     if group=='hair':weights={'Head':1}
     elif group=='skin' and z>1.45:weights={'Head':1}
     elif group=='skin' and z>1.35 and ax<.10:weights={'Neck':1}
     elif ax>.20 and z<1.45:
      fore=max(0,min(1,(1.20-z)/.14));arm=max(0,min(1,(ax-.18)/.10))
      weights={'Chest':1-arm,'UpperArm.'+suf:arm*(1-fore),'Forearm.'+suf:arm*fore}
      if z<.95:weights={'Hand.'+suf:1}
     else:
      chest=max(0,min(1,(z-.88)/.22));weights={'Hips':1-chest,'Chest':chest}
     for n,w in weights.items():
      if w>0:groups[n].add([v.index],w,'REPLACE')
   elif bind.startswith('Leg.'):
    suffix=bind[-1];upper=o.vertex_groups.new(name='UpperLeg.'+suffix);lower=o.vertex_groups.new(name='LowerLeg.'+suffix)
    for v in o.data.vertices:
     z=(o.matrix_world@v.co).z;w=max(0,min(1,(z-.46)/.16));upper.add([v.index],w,'REPLACE');lower.add([v.index],1-w,'REPLACE')
   else:o.vertex_groups.new(name=bind).add(list(range(len(o.data.vertices))),1,'REPLACE')
   mod=o.modifiers.new('SharedCharacterRig','ARMATURE');mod.object=rig;o.parent=rig
 RIG=rig;return rig
def combination(hat=False,coat=False,boots=False):
 for group,objs in GROUPS.items():
  visible=group in ['skin','base'] or group=='hair' or group=='shoes' and not boots or group=='coat' and coat or group=='cap' and hat or group=='boots' and boots
  if coat and group=='base':visible=True # sweater remains below the larger shell
  for o in objs:o.hide_render=not visible;o.hide_set(not visible)
 return [RIG]+[o for objs in GROUPS.values() for o in objs if not o.hide_render]
def animations(rig):
 rig.animation_data_create()
 for name,mode in [('Idle',0),('Run',1),('StepLeft',2),('StepRight',3),('ShortBackstep',4),('ForwardAdjust',5),('WetReaction',6),('Defeat',7),('FanRecover',8),('DoorExit',9)]:
  action=bpy.data.actions.new(name);rig.animation_data.action=action
  for f in range(1,26,2):
   t=(f-1)/24*math.tau
   for b in rig.pose.bones:b.rotation_mode='XYZ';b.rotation_euler=(0,0,0);b.location=(0,0,0)
   if mode in [1,4,5,9]:
    for sign,suf in [(-1,'L'),(1,'R')]:
     q=math.sin(t)*sign;rig.pose.bones['UpperLeg.'+suf].rotation_euler.x=q*.45;rig.pose.bones['LowerLeg.'+suf].rotation_euler.x=max(0,-q)*.6;rig.pose.bones['UpperArm.'+suf].rotation_euler.x=-q*.25
    rig.pose.bones['Hips'].location.z=.012*abs(math.sin(t))
   elif mode in [2,3]:rig.pose.bones['Hips'].location.x=(1 if mode==3 else -1)*.08*math.sin(t/2);rig.pose.bones['Chest'].rotation_euler.y=.08*math.sin(t)
   elif mode==7:rig.pose.bones['Chest'].rotation_euler.x=.2*(1-math.cos(t/2));rig.pose.bones['Head'].rotation_euler.x=.12
   elif mode==6:rig.pose.bones['Chest'].rotation_euler.y=.12*math.sin(t)
   else:rig.pose.bones['Chest'].scale=(1,1,1+.008*math.sin(t))
   for b in rig.pose.bones:b.keyframe_insert(data_path='rotation_euler',frame=f,group=b.name);b.keyframe_insert(data_path='location',frame=f,group=b.name)
  action.use_fake_user=True
 rig.animation_data.action=None
 for b in rig.pose.bones:b.rotation_euler=(0,0,0);b.location=(0,0,0);b.scale=(1,1,1)
 bpy.context.scene.frame_set(1)
def umbrella(closed=False):
 before=set(bpy.context.scene.objects);teal=mat('teal',True);cream=mat('cream',True);shaft=mat('chrome',metal=.65,rough=.25)
 if closed:
  for i in range(8):
   a=i*math.tau/8;cyl('FoldedPanel_'+str(i),(.026*math.cos(a),.026*math.sin(a),.40),(.011*math.cos(a),.011*math.sin(a),1.02),.019,teal if i%2==0 else cream,r2=.007)
  torus('TieStrap',(0,0,.66),.044,.008,mat('navy'))
 else:
  for i in range(8):
   vs=[];fs=[];n=5
   for j in range(7):
    r=.64*j/6
    for k in range(n+1):
     a=(i+k/n)*math.tau/8;z=1.06-.31*(r/.64)**1.6-.025*math.sin(k/n*math.pi)*(r/.64)**2;vs.append((r*math.cos(a),r*math.sin(a),z))
   for j in range(6):
    for k in range(n):a=j*(n+1)+k;fs.append((a,a+1,a+n+2,a+n+1))
   o=mesh('CanopyPanel_'+str(i),vs,fs,teal if i%2==0 else cream);solid=o.modifiers.new('FabricThickness','SOLIDIFY');solid.thickness=.003
   a=i*math.tau/8;pts=[(.64*j/6*math.cos(a),.64*j/6*math.sin(a),1.055-.31*(j/6)**1.6) for j in range(7)];curve('CanopyRib_'+str(i),pts,.004,mat('navy'))
   ell('RibTip_'+str(i),pts[-1],(.01,.01,.01),mat('wood'),12,8)
 cyl('UmbrellaShaft',(0,0,.16),(0,0,1.075),.011,shaft,vertices=16);ell('TopFerrule',(0,0,1.084),(.016,.016,.024),mat('wood'),16,8)
 curve('J_Handle',[(0,0,.23),(0,0,.11),(.035,0,.06),(.085,0,.095),(.085,0,.15)],.018,mat('wood'))
 objs=objects_since(before)
 for o in objs:o['EquipmentGroup']='umbrella';o['GripPointMeters']=[0,0,.19]
 return objs
