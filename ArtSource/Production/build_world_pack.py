import sys,pathlib,json,bpy
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from modelkit import *
import world_assets as wa
for bus,name in [(False,'VH01_Car'),(True,'VH02_Minibus')]:export(name,wa.car(bus),notes='Stylized authored first-pass vehicle. Separate wheel transforms; visual only, no gameplay script.')
export('VH03_Motorcycle_Rider',wa.motorcycle(),notes='Motorcycle plus separate decorative rider pieces; no rider rig.')
for fun,name in [(wa.fan,'IT03_Fan'),(wa.coin,'IT01_Coin'),(wa.gem,'IT02_Diamond')]:export(name,fun())
for kind in ['Asphalt','Walkway','CurbStraight','CurbInner','CurbOuter','CurbEnd','Gutter','Drain','Puddle1','Puddle2','Puddle3']:
 export('RD_'+kind,wa.road(kind),notes='Visual module. Collider and spawn rules are attached to parent prefab later.',angle=(3,-5,4))
for i in range(3):export('EN_House_%02d'%(i+1),wa.building(i),angle=(3,-6,3))
for i in range(2):export('EN_Shop_%02d'%(i+1),wa.building(i+1,True),angle=(3,-6,3))
for kind in ['Lamp','Bench','Bin','Planter','Door','Window','Sign','Awning']:export('EN_'+kind,wa.prop(kind))
export('FX_SplashSculpt',wa.wave(),notes='Editable visual splash motif; not a validated particle system or hitbox.')
(OUT/'world_manifest.json').write_text(json.dumps(MANIFEST,ensure_ascii=False,indent=2),encoding='utf-8');print('WORLD_PACK_COMPLETE',flush=True)
