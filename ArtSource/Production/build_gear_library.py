import bpy,pathlib,sys
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
import character as ch
ch.make_character()
bpy.context.view_layer.update()
bpy.ops.wm.save_as_mainfile(filepath=str(pathlib.Path(__file__).resolve().parent/'NativeGearLibrary.blend'))
