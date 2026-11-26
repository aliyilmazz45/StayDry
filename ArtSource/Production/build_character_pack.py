import sys,pathlib,json,bpy
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from modelkit import *
import character as ch
ch.make_character();ch.animations(ch.RIG)
order=[(False,False,False),(True,False,False),(False,True,False),(False,False,True),(True,True,False),(True,False,True),(False,True,True),(True,True,True)]
for i,flags in enumerate(order,1):
 objs=ch.combination(*flags);wetness(0)
 dest=export('CH04_%02d'%i,objs,notes='Shared-rig modular stylized first-pass character. Authored geometry; not exact image reconstruction.',rig=True)
 # Five material states are previews of the same meshes, not five separate rigs.
 for w in [.25,.5,.75,1]:
  wetness(w);render(dest/('CH04_%02d_Wet%03d.png'%(i,int(w*100))),[o for o in objs if o.type=='MESH'],resolution=512)
 wetness(0)
 # Save checkpoint after every completed outfit.
 (OUT.parent/'Production/CHARACTER_PROGRESS.json').write_text(json.dumps({'lastCompletedOutfit':i,'totalOutfits':8,'wetnessStates':[0,25,50,75,100]},indent=2))
ch.combination(False,False,False)
for group,name in [('coat','CL01_Raincoat'),('boots','CL02_Boots'),('cap','CL03_Cap')]:
 for objs in ch.GROUPS.values():
  for o in objs:o.hide_render=True;o.hide_set(True)
 for o in ch.GROUPS[group]:o.hide_render=False;o.hide_set(False)
 export(name,[ch.RIG]+ch.GROUPS[group],rig=True,notes='Shares CH_A rig and bind positions. Independently replaceable equipment.')
for closed,name in [(False,'UM01_UmbrellaOpen'),(True,'UM02_UmbrellaClosed')]:
 reset();objs=ch.umbrella(closed);export(name,objs,notes='Separate canopy, shaft and handle. Grip point retained as custom metadata.')
(OUT/'character_manifest.json').write_text(json.dumps(MANIFEST,ensure_ascii=False,indent=2),encoding='utf-8')
print('CHARACTER_PACK_COMPLETE',flush=True)
