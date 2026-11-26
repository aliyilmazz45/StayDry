import bpy,math,random
from modelkit import *
def wheel(x,y,z,r=.33,width=.20):
 tire=torus('Wheel_Tire',(x,y,z),r*.74,r*.26,mat('tire'),rot=(0,math.pi/2,0))
 cyl('Wheel_Hub',(x-width*.53,y,z),(x+width*.53,y,z),r*.58,mat('cream'),vertices=24)
 cyl('Wheel_AxleCap',(x-width*.59,y,z),(x+width*.59,y,z),r*.2,mat('chrome',metal=.7),vertices=20)
 for o in [tire]:o['RotateAxis']='local X';o['Pivot']='wheel axle'
def car(bus=False):
 reset();body=mat('yellow' if bus else 'teal',True,rough=.3);cream=mat('cream');glass=mat('glass',rough=.2);dark=mat('navy')
 if bus:
  box('MinibusLowerBody',(0,0,.92),(1.9,5.1,1.18),body,.24)
  box('MinibusCabin',(0,.06,1.87),(1.85,4.9,1.35),body,.22)
  box('MinibusRoof',(0,.1,2.58),(1.82,4.75,.14),cream,.09)
  box('Windshield',(0,-2.405,2.04),(1.57,.033,.76),glass,.09)
  box('FrontCreamPanel',(0,-2.56,1.03),(1.83,.075,.6),cream,.06)
  for s in [-1,1]:
   for j in range(5):box('SideWindow_%s_%s'%(s,j),(s*.934,-1.85+j*.9,2.04),(.025,.76,.72),glass,.065)
   for y in [-1.57,1.57]:wheel(s*.96,y,.41,.4,.24)
   cyl('Headlight',(s*.65,-2.6,1.11),(s*.65,-2.64,1.11),.15,mat('gold'),vertices=24)
   box('Mirror',(s*1.03,-2.16,1.93),(.22,.17,.32),body,.07)
   box('RearLight',(s*.7,2.56,.92),(.18,.033,.35),mat('red'),.04)
   box('LowerStripe',(s*.956,.15,.72),(.02,4.1,.13),mat('teal'),.012)
  box('RearWindow',(0,2.52,2.06),(1.45,.03,.7),glass,.08)
  box('FrontBumper',(0,-2.65,.49),(1.83,.13,.18),dark,.06)
  box('FrontGrille',(0,-2.61,.86),(.72,.026,.2),dark,.025)
  for x in [-.4,.4]:curve('Wiper',[(x,-2.43,1.72),(x+.22,-2.44,1.9)],.012,dark)
 else:
  box('CarLowerBody',(0,0,.68),(1.65,3.3,.64),body,.22)
  vs=[(-.68,-.8,.92),(.68,-.8,.92),(.68,1.10,.92),(-.68,1.10,.92),(-.53,-.40,1.52),(.53,-.40,1.52),(.53,.7,1.52),(-.53,.7,1.52)]
  mesh('CarCabin',vs,[(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7),(4,5,6,7)],body)
  box('CreamRoof',(0,.15,1.535),(1.10,1.2,.10),cream,.05)
  mesh('Windshield',[(-.59,-.769,1.01),(.59,-.769,1.01),(.48,-.415,1.47),(-.48,-.415,1.47)],[(0,1,2,3)],glass)
  for s in [-1,1]:
   mesh('FrontSideWindow_'+str(s),[(s*.67,-.70,1.01),(s*.67,.03,1.01),(s*.532,.03,1.46),(s*.532,-.35,1.46)],[(0,1,2,3)],glass)
   mesh('RearSideWindow_'+str(s),[(s*.67,.12,1.01),(s*.67,.98,1.01),(s*.532,.64,1.46),(s*.532,.12,1.46)],[(0,1,2,3)],glass)
   for y in [-1.04,1.06]:wheel(s*.85,y,.34)
   ell('Headlight_'+str(s),(s*.55,-1.64,.79),(.18,.035,.16),mat('gold'))
   box('Mirror_'+str(s),(s*.79,-.65,1.14),(.19,.16,.12),body,.05)
   box('DoorHandle_'+str(s),(s*.838,.33,.91),(.026,.22,.045),cream,.012)
   box('RearLight_'+str(s),(s*.59,1.64,.77),(.2,.04,.19),mat('red'),.06)
  box('FrontBumper',(0,-1.66,.49),(1.53,.11,.16),cream,.045)
  box('Grille',(0,-1.696,.73),(.6,.025,.22),dark,.045)
  mesh('RearWindow',[(-.60,1.077,1.01),(.6,1.077,1.01),(.48,.727,1.46),(-.48,.727,1.46)],[(0,1,2,3)],glass)
 objs=list(bpy.context.scene.objects)
 for o in objs:o['VehicleType']='Minibus' if bus else 'Car'
 return objs
def motorcycle():
 reset();red=mat('red',True);dark=mat('navy');chrome=mat('chrome',metal=.6)
 for y in [-.62,.64]:wheel(0,y,.29,.29,.14)
 curve('MotorFrame',[(0,-.56,.35),(0,-.25,.73),(0,.4,.64),(0,.62,.32),(0,-.1,.3),(0,-.56,.35)],.045,dark)
 ell('FuelTank',(0,-.10,.74),(.18,.27,.15),red);box('Seat',(0,.23,.84),(.32,.52,.10),dark,.045)
 box('Engine',(0,.0,.47),(.30,.35,.27),chrome,.05)
 for x in [-.11,.11]:
  cyl('FrontFork',(x,-.64,.30),(x,-.47,.92),.025,chrome)
  cyl('BackSpring',(x,.57,.32),(x,.34,.72),.02,chrome)
 cyl('Handlebar',(-.32,-.45,.99),(.32,-.45,.99),.025,dark)
 cyl('Headlight',(0,-.56,.88),(0,-.64,.88),.105,mat('gold'))
 ell('RearFender',(0,.55,.59),(.18,.22,.07),red)
 cyl('Exhaust',(.19,.11,.34),(.19,.72,.34),.037,chrome)
 # Rider is decorative, not an independent gameplay actor.
 box('RiderJacket',(0,.18,1.14),(.37,.23,.42),mat('yellow',True),.10)
 ell('Helmet',(0,.10,1.48),(.185,.18,.2),mat('navy'))
 ell('HelmetVisor',(0,-.035,1.49),(.16,.05,.085),mat('glass',rough=.2))
 for s in [-1,1]:
  curve('RiderArm_'+str(s),[(s*.17,.14,1.28),(s*.24,-.08,1.10),(s*.28,-.45,1.0)],.055,mat('yellow',True))
  ell('RiderGlove_'+str(s),(s*.28,-.45,1.0),(.055,.065,.045),dark)
  curve('RiderLeg_'+str(s),[(s*.12,.2,.96),(s*.24,.27,.66),(s*.17,-.03,.47)],.07,mat('navy'))
  ell('RiderBoot_'+str(s),(s*.17,-.06,.43),(.065,.13,.055),dark)
 return list(bpy.context.scene.objects)
def fan():
 reset();cream=mat('cream');teal=mat('teal');dark=mat('navy');chrome=mat('chrome',metal=.5)
 box('FanBase',(0,.08,.045),(.52,.34,.09),cream,.04);box('FanStand',(0,.08,.3),(.09,.1,.5),teal,.03)
 cyl('FanHousing',(0,.06,.66),(0,.20,.66),.31,teal,vertices=48)
 torus('FrontRim',(0,-.02,.66),.32,.022,cream,rot=(math.pi/2,0,0))
 for i in range(12):
  a=i*math.tau/12;curve('GrilleSpoke_'+str(i),[(0,-.06,.66),(.30*math.cos(a),-.035,.66+.30*math.sin(a))],.005,chrome)
 for r in [.10,.19,.27]:torus('GrilleRing',(0,-.045,.66),r,.005,chrome,rot=(math.pi/2,0,0))
 for i in range(3):
  a=i*math.tau/3;o=ell('FanBlade_'+str(i),(.12*math.cos(a),-.004,.66+.12*math.sin(a)),(.09,.012,.18),cream);o.rotation_euler.y=-a
 ell('FanHub',(0,-.072,.66),(.058,.026,.058),dark);box('FanSwitch',(.15,-.09,.095),(.06,.04,.04),mat('red'),.01)
 return list(bpy.context.scene.objects)
def coin():
 reset();gold=mat('gold',metal=.65,rough=.25);cyl('CoinDisc',(0,.025,.23),(0,-.025,.23),.22,gold,vertices=48);torus('CoinRim',(0,-.028,.23),.19,.015,gold,rot=(math.pi/2,0,0))
 # A simple embossed raindrop, original icon motif.
 curve('CoinDrop',[(0,-.047,.36),(-.075,-.047,.23),(0,-.047,.16),(.075,-.047,.23),(0,-.047,.36)],.012,mat('cream'))
 return list(bpy.context.scene.objects)
def gem():
 reset();vs=[(0,0,.02)];n=8
 for z,r in [(.23,.20),(.34,.13)]:vs.extend([(r*math.cos(i*math.tau/n),r*math.sin(i*math.tau/n),z) for i in range(n)])
 fs=[]
 for i in range(n):a=1+i;b=1+(i+1)%n;fs.extend([(0,b,a),(a,b,b+n,a+n)])
 fs.append(tuple(range(9,17)));o=mesh('Diamond',vs,fs,mat('teal',metal=.25,rough=.15))
 for p in o.data.polygons:p.use_smooth=False
 return [o]
def road(kind):
 reset();stone=mat('stone',True);pave=mat('paving',True);dark=mat('asphalt',True)
 if kind=='Asphalt':
  box('RoadSurface',(0,0,-.055),(3.2,4,.11),dark,.01)
  for y in [-1,1]:box('LaneMark',(0,y,.004),(.07,.8,.008),mat('cream'),.002)
 elif kind=='Walkway':
  box('WalkwayBase',(0,0,-.08),(3.6,4,.16),stone,.008)
  for x in range(6):
   for y in range(8):box('Paver_%s_%s'%(x,y),(-1.5+x*.6,-1.75+y*.5,.012),(.584,.484,.035),pave if (x+y)%4 else stone,.01)
 elif kind in ['CurbStraight','CurbEnd']:
  box(kind,(0,0,.09),(.22,1,.18),stone,.025)
 elif kind in ['CurbInner','CurbOuter']:
  sign=1 if kind=='CurbOuter' else -1
  box('CurbLegA',(.39,0,.09),(1,.22,.18),stone,.025);box('CurbLegB',(0,sign*.39,.09),(.22,1,.18),stone,.025)
 elif kind=='Gutter':box('Gutter',(0,0,-.015),(.25,1,.04),mat('asphalt',True),.01)
 elif kind=='Drain':
  box('DrainFrame',(0,0,.015),(.48,.7,.06),mat('navy'),.02)
  for i in range(7):box('DrainSlat_'+str(i),(0,-.28+i*.093,.052),(.40,.035,.035),mat('chrome',metal=.5),.008)
 elif kind.startswith('Puddle'):
  rnd=random.Random(int(kind[-1]));n=36;vs=[(0,0,.004)]+[(math.cos(i*math.tau/n)*(.7+rnd.random()*.18),math.sin(i*math.tau/n)*(1+rnd.random()*.14),.005) for i in range(n)]
  o=mesh('PuddleSurface',vs,[(0,1+i,1+(i+1)%n) for i in range(n)],mat('water',metal=.35,rough=.12));o['VisualOnly']=True
 return list(bpy.context.scene.objects)
def window(x,y,z,w=.7,h=1.05):
 box('WindowTrim',(x,y,z),(w+.13,.13,h+.13),mat('cream'),.025);box('WindowGlass',(x,y-.073,z),(w,.025,h),mat('glass'),.015)
 box('WindowMullion',(x,y-.1,z),(.04,.025,h),mat('cream'),.008);box('WindowCrossbar',(x,y-.1,z),(w,.025,.035),mat('cream'),.006)
 box('WindowSill',(x,y-.14,z-h/2),(.95*w,.25,.07),mat('cream'),.018)
def building(style=0,shop=False):
 reset();w=3.8;h=5.6 if shop else 7.2;body=mat(['brick','sage','blue'][style%3],True)
 box('FacadeBody',(0,.7,h/2),(w,1.4,h),body,.045)
 for z in [0.13,3.0,h-.14]:box('FacadeCornice',(0,-.05,z),(w+.14,.3,.18),mat('cream'),.025)
 for side in [-1,1]:box('CornerPilaster',(side*(w/2-.15),-.03,h/2),(.22,.14,h),mat('cream'),.02)
 for z in ([4.2] if shop else [4.4,6.1]):
  for x in [-1.0,1.0]:window(x,-.035,z)
 if shop:
  box('ShopDoor',(1.05,-.08,1.1),(.82,.12,2.1),mat('wood'),.035);box('ShopDoorGlass',(1.05,-.153,1.35),(.58,.025,1.1),mat('glass'),.02)
  window(-.55,-.065,1.45,1.6,1.6)
  box('BlankShopSign',(0,-.23,2.78),(2.9,.16,.47),mat('navy'),.07)
  for j in range(10):
   o=box('AwningPanel_'+str(j),(-1.53+j*.34,-.5,2.43),(.34,1.02,.07),mat('teal') if j%2==0 else mat('cream'),.012);o.rotation_euler.x=.15
   box('AwningValance_'+str(j),(-1.53+j*.34,-1.0,2.26),(.34,.055,.22),mat('teal') if j%2==0 else mat('cream'),.025)
 else:
  box('HouseDoor',(0,-.08,1.13),(.92,.12,2.2),mat('wood'),.035)
  for x in [-1.0,1.0]:window(x,-.035,1.65,.65,1.25)
 cyl('DoorHandle',(.29,-.17,1.13),(.29,-.21,1.13),.035,mat('gold'),vertices=16)
 box('RoofTrim',(0,.63,h+.05),(4.0,1.75,.22),mat('navy'),.05)
 return list(bpy.context.scene.objects)
def prop(kind):
 reset();wood=mat('wood');dark=mat('navy');cream=mat('cream')
 if kind=='Lamp':
  cyl('LampPole',(0,0,.08),(0,0,2.65),.045,dark);cyl('LampFoot',(0,0,0),(0,0,.12),.17,dark)
  box('Lantern',(0,0,2.76),(.34,.34,.48),mat('gold'),.035)
  for x in [-.17,.17]:
   for y in [-.17,.17]:cyl('LanternCorner',(x,y,2.51),(x,y,3.0),.018,dark)
  bpy.ops.mesh.primitive_cone_add(vertices=4,radius1=.31,radius2=.015,depth=.24,location=(0,0,3.11));finish(bpy.context.object,'LanternRoof',dark)
 elif kind=='Bench':
  for j in range(4):box('SeatSlat_'+str(j),(0,-.20+j*.13,.46),(1.6,.10,.065),wood,.016)
  for z in [.7,.86,1.02]:box('BackSlat',(0,.28,z),(1.6,.055,.12),wood,.018)
  for x in [-.62,.62]:
   for y in [-.2,.24]:box('BenchLeg',(x,y,.23),(.055,.055,.46),dark,.012)
   cyl('BackSupport',(x,.29,.2),(x,.29,1.1),.025,dark)
 elif kind=='Bin':
  lathe('BinBody',[(0,.21,.21,0),(.07,.23,.23,0),(.57,.25,.25,0),(.64,.26,.26,0)],mat('teal'))
  torus('BinRim',(0,0,.64),.25,.025,dark);cyl('BinLid',(0,0,.67),(0,0,.72),.27,dark)
 elif kind=='Planter':
  lathe('Pot',[(0,.17,.17,0),(.03,.18,.18,0),(.38,.26,.26,0),(.42,.27,.27,0)],mat('brick'));cyl('Soil',(0,0,.4),(0,0,.41),.24,mat('hair'))
  for z,r in [(.6,.25),(.84,.2),(1.03,.13)]:ell('Topiary',(0,0,z),(r,r,r),mat('green'))
 elif kind=='Door':
  box('DoorFrame',(0,.04,1.18),(1.25,.22,2.36),cream,.045);box('DoorLeaf',(0,-.09,1.15),(1.04,.12,2.24),mat('wood'),.035)
  box('DoorWindow',(0,-.16,1.62),(.72,.02,.88),mat('glass'),.025);cyl('DoorKnob',(.36,-.17,1.02),(.36,-.23,1.02),.04,mat('gold'));box('Threshold',(0,-.16,.045),(1.4,.55,.09),mat('stone'),.02)
 elif kind=='Window':window(0,0,.8,.9,1.3)
 elif kind=='Sign':box('BlankSign',(0,0,.3),(1.8,.12,.6),dark,.06)
 elif kind=='Awning':
  for i in range(8):box('AwningStripe_'+str(i),(-.875+i*.25,0,.4),(.25,.9,.07),mat('teal') if i%2==0 else cream,.012)
 return list(bpy.context.scene.objects)
def wave():
 reset();water=mat('water',rough=.15)
 for j in range(5):
  pts=[(-.8+i*.16,j*.13,.03+(i/10)**1.8*(.65+j*.07)) for i in range(11)];curve('SplashRibbon_'+str(j),pts,.025+j*.003,water)
 for i in range(10):ell('SplashDrop_'+str(i),(.55+.06*(i%4),.12*(i//4),.45+.09*i),(.025,.025,.06),water,12,8)
 return list(bpy.context.scene.objects)
