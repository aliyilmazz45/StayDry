"""Inventory actual exports; do not infer playability from file existence."""
import pathlib,json,struct,wave,hashlib,html
ROOT=pathlib.Path(__file__).resolve().parents[2];ART=ROOT/'ArtSource';MODELS=ART/'Models_v01'
records=[]
for folder in sorted(MODELS.iterdir()):
 if not folder.is_dir():continue
 name=folder.name;files=[folder/(name+x) for x in ['.blend','.fbx','.glb','_preview.png']]
 for p in files:assert p.is_file() and p.stat().st_size>50,str(p)
 b=files[2].read_bytes();magic,version,size=struct.unpack_from('<III',b);assert magic==0x46546c67 and version==2 and size==len(b)
 n,typ=struct.unpack_from('<II',b,12);d=json.loads(b[20:20+n]);assert d.get('meshes')
 assert files[1].read_bytes().startswith(b'Kaydara FBX Binary')
 rows={'id':name,'meshes':len(d['meshes']),'skins':len(d.get('skins',[])),'animations':len(d.get('animations',[])), 'files':{p.name:{'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in files}}
 if name.startswith('CH'):assert rows['skins'] and rows['animations']==10
 if name.startswith('CH04'):assert len(list(folder.glob('*_Wet*.png')))==4
 records.append(rows)
assert len(records)==45,len(records)
audio=[]
for p in sorted((ART/'Audio_v01').glob('*.wav')):
 with wave.open(str(p),'rb') as w:
  assert w.getnchannels()==1 and w.getsampwidth()==2 and w.getframerate()==22050
  values=struct.unpack('<'+'h'*w.getnframes(),w.readframes(w.getnframes()));peak=max(abs(v) for v in values)
  assert 0<peak<32767
  audio.append({'file':p.name,'duration':len(values)/22050,'peak':peak})
assert len(audio)==11
ui=len(list((ART/'UI_v01').glob('*.png')));fx=len(list((ART/'FX_v01').glob('*.png')));assert ui==24 and fx==6
report={'scope':'File integrity and imported asset inventory; not a mobile/gameplay certification','models':records,'modelFamilies':len(records),'riggedFamilies':sum(bool(r['skins']) for r in records),'uiIcons':ui,'fxSprites':fx,'audio':audio}
for filename in ['unity-art-import-result.json','unity-art-variants-result.json']:
 p=ART/'Production'/filename
 if p.exists():report[filename]=json.loads(p.read_text(encoding='utf-8-sig'))
if 'unity-art-import-result.json' in report:
 imp=report['unity-art-import-result.json'];assert imp['modelCount']==45
 assert all(r['visualRoot'] and r['missingMaterials']==0 for r in imp['assets'])
(ART/'Production/VALIDATION_v01.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
(MODELS/'manifest.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
cards=[]
for r in records:
 name=r['id'];base='Models_v01/'+name+'/'+name
 links=' · '.join('<a href="'+base+ext+'">'+ext[1:].upper()+'</a>' for ext in ['.blend','.fbx','.glb'])
 wet=''.join('<a href="'+base+'_Wet%03d.png">%%%d</a> '%(w,w) for w in [25,50,75,100]) if name.startswith('CH04') else ''
 cards.append('<article><img loading="lazy" src="'+base+'_preview.png"><h2>'+html.escape(name)+'</h2><p>'+links+'</p><p>'+wet+'</p><small>'+str(r['meshes'])+' mesh · '+str(r['animations'])+' başlangıç hareketi</small></article>')
icons=''.join('<article><img loading="lazy" src="UI_v01/'+p.name+'"><p>'+html.escape(p.stem)+'</p><a href="UI_v01/'+p.stem+'.svg">SVG kaynak</a></article>' for p in sorted((ART/'UI_v01').glob('*.png')))
sounds=''.join('<p>'+a['file']+' <audio controls preload="none" src="Audio_v01/'+a['file']+'"></audio></p>' for a in audio)
page='''<!doctype html><html lang="tr"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>Kuru Kal varlık kataloğu</title><style>body{font:16px system-ui;background:#16212d;color:#eee;margin:24px;max-width:1500px}a{color:#6de1e4}h1{font-size:34px}.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(220px,1fr));gap:18px}article{background:#263644;border-radius:12px;padding:12px}img{width:100%;border-radius:8px}h2{font-size:18px}small{color:#c1cbd3}audio{vertical-align:middle;max-width:100%}</style><h1>Kuru Kal — gerçek model dosyaları</h1><p>v01 üretim geçişi: düzenlenebilir kaynaklar ve Unity importları. Karakter eklem/kıyafet uyumu ve son sanat kalitesi henüz onaylı değildir. Görseller aşağıdaki gerçek modellerden alınmıştır; konsept çizimleri değildir.</p><p>Dosyalar Blender ile açılır; FBX Unity içindir. GLB için uyumlu 3D görüntüleyici gerekir. Kataloğun kendisi internete veya hesaba bağlanmaz.</p><p><a href="Production/TESLIM_NOTLARI.md">Teslim ve devam notları</a> · <a href="Production/VALIDATION_v01.json">Doğrulama kaydı</a></p><h2>45 model ailesi</h2><div class="grid">'''+''.join(cards)+'''</div><h2>24 arayüz görseli</h2><div class="grid">'''+icons+'''</div><h2>11 başlangıç sesi</h2>'''+sounds+'</html>'
(ART/'INDEX.html').write_text(page,encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k in ['modelFamilies','riggedFamilies','uiIcons','fxSprites']}));print('VALIDATION_AND_CATALOG_SAVED')
