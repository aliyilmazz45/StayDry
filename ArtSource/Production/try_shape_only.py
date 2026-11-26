"""One anonymous request to the official public Hunyuan3D demo. No account/token."""
import os,sys,json,pathlib
os.environ['HF_HUB_DISABLE_IMPLICIT_TOKEN']='1'
sys.path.insert(0,r'C:\Users\LENOVO\.codex\tools\staydry-python')
from gradio_client import Client,handle_file
base=pathlib.Path(__file__).resolve().parents[1];out=base/'AI_Mesh_Trial_ShapeOnly';out.mkdir(exist_ok=True)
record={'provider':'Official tencent/Hunyuan3D-2.1 public demo','authentication':'anonymous, implicit token disabled','reference':'CH_Base_A_v02_approval.jpg','status':'STARTED','note':'Optional fidelity experiment; separate from authored rig. No paid API.'}
(out/'STATUS.json').write_text(json.dumps(record,indent=2))
try:
 c=Client('tencent/Hunyuan3D-2.1',token=None,verbose=False,analytics_enabled=False,download_files=str(out/'Downloads'))
 result=c.predict(image=handle_file(str(base/'References/Character_A/CH_Base_A_v02_approval.jpg')),mv_image_front=None,mv_image_back=None,mv_image_left=None,mv_image_right=None,steps=20,guidance_scale=5.0,seed=221126,octree_resolution=256,check_box_rembg=True,num_chunks=8000,randomize_seed=False,api_name='/shape_generation')
 files=[str(p.relative_to(out)) for p in out.rglob('*') if p.is_file() and p.suffix.lower() in ['.glb','.obj','.ply','.png','.jpg']]
 record.update(status='RETURNED',files=files);print(json.dumps({'status':'RETURNED','files':files}),flush=True)
except Exception as e:
 record.update(status='UNAVAILABLE',errorType=type(e).__name__,error=str(e)[:700]);print(json.dumps(record),flush=True)
(out/'STATUS.json').write_text(json.dumps(record,ensure_ascii=False,indent=2),encoding='utf-8')
