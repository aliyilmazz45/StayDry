import bpy,pathlib,sys
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from modelkit import *
bpy.ops.wm.open_mainfile(filepath=str(OUT/'CH04_08/CH04_08.blend'))
bpy.context.view_layer.update()
for o in bpy.context.scene.objects:
 if o.get('EquipmentGroup') in ['coat','boots','cap']:
  a,b=bounds([o]);print('GEAR',o.name,'loc',list(o.location),'world',list(o.matrix_world.translation),'bounds',list(a),list(b),'parent',o.parent.name if o.parent else '')
