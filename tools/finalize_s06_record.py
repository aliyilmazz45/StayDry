"""Validate saved S06 results and advance the persistent records once."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
e=root/'docs/evidence/S06'
def read(name):return json.loads((e/name).read_text(encoding='utf-8-sig'))
edit=[json.loads(line) for line in (e/'editmode-green.json').read_text(encoding='utf-8-sig').splitlines() if line.startswith('{')]
assert len(edit)==84 and all(t['status']=='Passed' for t in edit)
play=read('playmode-results.json');assert play['summary']['passed']==20 and play['summary']['failed']==0
compile_result=read('compile-final.json');assert compile_result['success'] and not compile_result['data']['errors'] and not compile_result['data']['warnings']
guid=read('guid-check.json');assert guid['error_count']==guid['warning_count']==0
scene=read('scene-final.json');assert not scene['playing'] and not scene['dirty'] and scene['missingScripts']==0 and scene['controllerCount']==1 and scene['sceneLinks'] and scene['internalSourceLink'] and not scene['captionInterceptsPointer']
for size in ['540x960','360x800','320x960','960x540']:
    layout=read('layout-'+size+'.json');assert layout['left'] and layout['nonOverlapping'] and layout['insideSafeArea'] and layout['movementHit']=='MovementController' and layout['barHit']=='UmbrellaBar'
assert read('layout-caption-final.json')['barHit']=='UmbrellaBar'
cycle=read('live-cycle.json');assert cycle['forced']['used']==5 and cycle['forced']['side']==0 and cycle['forced']['inputSide']==1 and cycle['ready']['neutralRequired'] and cycle['fresh']['side']==1
assert cycle['paused']['activeSeconds']==cycle['pausedLater']['activeSeconds'] and cycle['paused']['cooldown']==cycle['pausedLater']['cooldown']
assert cycle['restart']['cooldown']==cycle['restart']['used']==0 and cycle['restart']['run']!=cycle['fresh']['run']
console=read('console-final.json');assert not console['entries'] and console['groundTruth']['consoleErrors']==0
summary={'task':'S06','status':'DONE_PC','date':'2026-11-22','next':'S07','editMode':{'passed':84,'failed':0},'playMode':play['summary'],'metaAudit':guid,'scene':scene,'actualFrames':read('frames-caption.json'),'liveCycle':cycle,'newConsoleErrors':0,'review':{'critical':0,'importantFound':1,'importantFixedWithRegression':1,'finding':'Continuous visual tilt restored through controller.VisualAxis'},'physicalDeviceTested':False,'androidBuildTested':False,'committedOrPushed':False,'scopeDeferred':['S07 puddle/wave damage','S08 traffic','S12 rain/drying','S14 stock consumption','S18 revive','S01/S24 physical device','S19/S20 final art']}
(e/'VERIFICATION_SUMMARY.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
plan=root/'docs/plans/S06_SEMSIYE.md';plan.write_text(plan.read_text(encoding='utf-8').replace('- [ ]','- [x]'),encoding='utf-8')
main=root/'PROJE_PLANI.md';text=main.read_text(encoding='utf-8')
text=text.replace('active_task: S06\nnext_task: S06\nlast_completed_task: S05','active_task: NONE\nnext_task: S07\nlast_completed_task: S06')
text=text.replace('sanat ve S02-S05 dosyalari','sanat ve S02-S06 dosyalari')
lines=text.splitlines()
for i,line in enumerate(lines):
    if line.startswith('last_session_summary:'):
        lines[i]='last_session_summary: S06 PC tamamlandı. Tek şemsiye sahibi5sn/yön değişimi/ortak bekleme/nötr yeniden giriş ve yönlü koruma verisini yönetir. Sürekli açı ve kalan süre UI mevcut bar/prefaba bağlandı.84 EditMode +20 PlayMode başarılı; gerçek pointer/saat/forced dönüş/rearm/pause/model swap ve4ekran oranı doğrulandı.772 dosyada meta hata/uyarı yok; final sahne/prefab missingScript0. RunLoop kayıtlı/Play durmuş, geçici override kapalı. Sonraki S07 birikinti/tek dalga/tek hasar. Cihaz ve final sanat açık.'
    if line.startswith('| S06 |'):
        lines[i]='| S06 | Şemsiye yönleri, 5 sn sınırı ve kullanım bazlı bekleme | DONE | docs/evidence/S06_SEMSIYE.md;84 EditMode +20 PlayMode, gerçek süre/forced dönüş/rearm/pause/model swap; cihaz testi açık |'
main.write_text('\n'.join(lines)+'\n',encoding='utf-8')
balance=root/'denge-ayarlari.json';data=json.loads(balance.read_text(encoding='utf-8-sig'))
data['version']='s06-pc-umbrella-2026-11-22';data['status']='S06 PC timed umbrella/protection query/continuous tilt verified. Next S07 puddle/wave damage. Real rain/traffic damage sources, stock, physical device and Android performance pending.'
balance.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
status=root/'ArtSource/Production/STATUS.json';data=json.loads(status.read_text(encoding='utf-8-sig'));data['next']='Art polish deferred. S06 PC timed umbrella complete; next S07 puddle/wave single damage. Physical phone tests remain open.';status.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
continuation=root/'ArtSource/Production/DEVAM.md';text=continuation.read_text(encoding='utf-8')
if not text.startswith('# Güncel yön: S07'):
    continuation.write_text('# Güncel yön: S07\n\nS06 PC şemsiye5sn/ortak bekleme/sürekli açı/merkezden yeni giriş tamamlandı. Sıradaki S07 aktif birikinti ve tek dalga/tek hasar. Sanat geçici kalır; görseli değiştirme/yeniden üretme. PROJE_PLANI.md ve docs/evidence/S06_SEMSIYE.md güncel kanıttır; aşağıdaki eski notlar tarihseldir.\n\n'+text,encoding='utf-8')
print(json.dumps({'editMode':84,'playMode':20,'metaFiles':guid['files_checked'],'next':'S07'},ensure_ascii=False))
