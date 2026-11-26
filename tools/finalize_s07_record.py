"""Advance S07 records only after checking real saved evidence."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1];e=root/'docs/evidence/S07'
def read(name):return json.loads((e/name).read_text(encoding='utf-8-sig'))
edit=[json.loads(line) for line in (e/'editmode-green.json').read_text(encoding='utf-8-sig').splitlines() if line.startswith('{')]
assert len(edit)==116 and all(t['status']=='Passed' for t in edit)
play=read('playmode-results.json');assert play['summary']['passed']==25 and play['summary']['failed']==0
comp=read('compile-final.json');assert comp['success'] and not comp['data']['errors'] and not comp['data']['warnings']
guid=read('guid-check.json');assert guid['error_count']==guid['warning_count']==0
scene=read('scene-final.json');assert not scene['playing'] and not scene['dirty'] and scene['missingScripts']==0 and scene['worldCount']==1 and scene['puddleCount']==2 and scene['sceneLinks'] and scene['defaultPuddlesWet'] and scene['waterColliders']==0
cycle=read('live-cycle.json');assert (e/'live-cycle.json').stat().st_mtime >= (e/'compile-final.json').stat().st_mtime
assert cycle['baseline']['hits']==1 and abs(cycle['baseline']['health']-90)<.001
assert cycle['backtrack']['hits']==1 and abs(cycle['backtrack']['health']-90)<.001 and cycle['backtrack']['minimumBackZ']<cycle['baseline']['z']
assert cycle['pause']['time']==cycle['baseline']['time'] and cycle['pause']['health']==cycle['baseline']['health']
assert cycle['second']['hits']==2 and abs(cycle['second']['applied']-6)<.001
assert abs(cycle['protected']['health']-97)<.001 and abs(cycle['wrong']['health']-90)<.001
assert cycle['dry']['emitted']==cycle['dry']['hits']==0 and cycle['dry']['health']==100
console=read('console-final.json');assert not console['entries'] and console['groundTruth']['consoleErrors']==0
layout=read('layout-final.json');assert layout['movementHit']=='MovementController' and layout['barHit']=='UmbrellaBar'
summary={'task':'S07','status':'DONE_PC','date':'2026-11-22','next':'S08','editMode':{'passed':116,'failed':0},'playMode':play['summary'],'metaAudit':guid,'scene':scene,'frames':read('frames.json'),'liveCycle':cycle,'newConsoleErrors':0,'review':{'critical':0,'importantFound':1,'importantFixedWithRedGreen':1,'finding':'Inclusive swept damage reach prevents missed long-step contact'},'physicalDeviceTested':False,'androidBuildTested':False,'releaseBuildTested':False,'committedOrPushed':False,'deferred':['S08 traffic reservations','S09 endless/pooling','S12 rain/drying','S14 stock','S18 revive','S01/S24 device','S19/S20 final art']}
(e/'VERIFICATION_SUMMARY.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
plan=root/'docs/plans/S07_BIRIKINTI_DALGA.md';plan.write_text(plan.read_text(encoding='utf-8').replace('- [ ]','- [x]'),encoding='utf-8')
main=root/'PROJE_PLANI.md';text=main.read_text(encoding='utf-8').replace('active_task: S07\nnext_task: S07\nlast_completed_task: S06','active_task: NONE\nnext_task: S08\nlast_completed_task: S07').replace('sanat ve S02-S06 dosyalari','sanat ve S02-S07 dosyalari')
lines=text.splitlines()
for i,line in enumerate(lines):
    if line.startswith('last_session_summary:'):
        lines[i]='last_session_summary: S07 PC tamamlandı. Aktif birikinti/araç zaman kesişimi tek dalga, swept gövde teması tek hasar ve temas zamanındaki şemsiye korumasına bağlandı.116 EditMode +25 PlayMode başarılı. Gerçek sahnede otomobil10→10/3, yanlışyan10; minibüs20→6, geri adım tekrarsız, kuru geçiş0dalga ve pause/swap/reset doğrulandı.799 dosyada meta hata/uyarı0; final kaynak/sahne bağlı, Play durmuş. Sonraki S08 trafik ve rezervasyon; iki mevcut araç geçişi yalnız development fixture. Cihaz/final sanat açık.'
    if line.startswith('| S07 |'):
        lines[i]='| S07 | Araç–birikinti–dalga ve tekil hasar | DONE | docs/evidence/S07_BIRIKINTI_DALGA.md;116 EditMode +25 PlayMode, gerçek araç/birikinti/tek hasar/koruma/geri adım/kuru geçiş; cihaz açık |'
main.write_text('\n'.join(lines)+'\n',encoding='utf-8')
balance=root/'denge-ayarlari.json';data=json.loads(balance.read_text(encoding='utf-8-sig'));data['version']='s07-pc-splash-2026-11-22';data['status']='S07 PC puddle/wave/swept single damage verified. Next S08 traffic/reservations. Two current vehicles are a development fixture; real rain/drying, stock, physical device and Android performance pending.'
data['proposedTuning']['splashPrototype']={'walkHalfWidthMeters':1.65,'laneWidthMeters':1.1,'puddleHalfLengthMeters':1.5,'waveSpeedMetersPerSecond':4,'waveThicknessMeters':.6,'playerWidthSource':'CharacterController.radius * world scale','boundaryRule':'inclusive; one conservative source-nearest overlapping lane amount','prototypeOnly':True,'previewPuddleZ':[24,60],'previewCrossingSecondsApprox':[8,20]}
balance.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
status=root/'ArtSource/Production/STATUS.json';data=json.loads(status.read_text(encoding='utf-8-sig'));data['next']='Art polish deferred. S07 PC puddle/wave single damage complete; next S08 traffic/reservations. Current two vehicle crossings are a development fixture. Physical phone tests remain open.';status.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
continuation=root/'ArtSource/Production/DEVAM.md';text=continuation.read_text(encoding='utf-8')
if not text.startswith('# Güncel yön: S08'):
    continuation.write_text('# Güncel yön: S08\n\nS07 PC aktif birikinti/tek dalga/tek hasar ve şemsiye filtresi tamamlandı. Sıradaki S08 tek trafik yöneticisi ve yol/dalga rezervasyonu. Mevcut iki araç geçişi development fixture, trafik üreticisi değildir. Sanat geçici kalır; PROJE_PLANI.md ve docs/evidence/S07_BIRIKINTI_DALGA.md güncel kanıttır; aşağıdaki eski notlar tarihseldir.\n\n'+text,encoding='utf-8')
print(json.dumps({'editMode':116,'playMode':25,'metaFiles':guid['files_checked'],'next':'S08'},ensure_ascii=False))
