import pathlib,zipfile,hashlib,json,tarfile
R=pathlib.Path(__file__).resolve().parents[2];dest=R/'Deliverables';dest.mkdir(exist_ok=True)
out=dest/'KuruKal_ArtPack_v01.zip'
files=[]
for p in (R/'ArtSource').rglob('*'):
 if not p.is_file():continue
 rel=p.relative_to(R)
 if any(s in ['__pycache__','AI_Mesh_Trial','AI_Mesh_Trial_ShapeOnly'] for s in rel.parts):continue
 if p.suffix in ['.log','.blend1','.blend2','.pyc'] or p.name=='NativeGearLibrary.blend':continue
 files.append(p)
assetRoot=R/'StayDry/Assets/StayDryArt_v01';files.extend(p for p in assetRoot.rglob('*') if p.is_file());files.append(assetRoot.with_suffix('.meta'))
files.extend([R/'PROJE_PLANI.md',R/'docs/GORSEL_MODEL_URETIM_REHBERI.md'])
with zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED,compresslevel=5) as z:
 for p in sorted(set(files)):z.write(p,str(p.relative_to(R)).replace('\\','/'))
with zipfile.ZipFile(out) as z:
 bad=z.testzip();assert bad is None,bad
 assert 'ArtSource/INDEX.html' in z.namelist()
 assert sum(n.endswith('.fbx') for n in z.namelist())==90
 assert sum(n.endswith('.prefab') for n in z.namelist())==95
report={'zip':{'path':str(out),'bytes':out.stat().st_size,'sha256':hashlib.sha256(out.read_bytes()).hexdigest(),'crcCheck':'PASS','fileCount':len(set(files))}}
unity=dest/'KuruKal_ArtPack_v01.unitypackage'
if unity.exists():
 with tarfile.open(unity,'r:gz') as t:
  names=t.getnames();paths=[t.extractfile(m).read().decode('utf-8-sig') for m in t.getmembers() if m.name.endswith('/pathname')]
  assert sum(s.endswith('.prefab') for s in paths)==95
  assert sum(s.endswith('.fbx') for s in paths)==45
 report['unitypackage']={'bytes':unity.stat().st_size,'sha256':hashlib.sha256(unity.read_bytes()).hexdigest(),'pathnames':len(paths),'prefabs':95,'models':45,'gzipTarRead':'PASS'}
(dest/'TESLIM_DOGRULAMA.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(report,ensure_ascii=False))
