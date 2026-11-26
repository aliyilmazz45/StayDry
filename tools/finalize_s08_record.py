"""Verify saved S08 and prior-step evidence, then advance durable project records."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1];e=root/'docs/evidence/S08'
def read(name):return json.loads((e/name).read_text(encoding='utf-8-sig'))
edit=[json.loads(line) for line in (e/'editmode-green.json').read_text(encoding='utf-8-sig').splitlines() if line.startswith('{')]
assert len(edit)==176 and all(t['status']=='Passed' for t in edit)
play=read('playmode-results.json');assert play['summary']['passed']==31 and play['summary']['failed']==0
prior_edit=[t for t in edit if not t['fullName'].startswith('StayDry.Tests.TrafficTests.')]
prior_play=[t for t in play['results'] if not t['fullName'].startswith('StayDry.Tests.TrafficControllerTests.')]
assert len(prior_edit)==116 and len(prior_play)==25 and all(t['status']=='Passed' for t in prior_play)
comp=read('compile-final.json');assert comp['success'] and not comp['data']['errors'] and not comp['data']['warnings']
guid=read('guid-check.json');assert guid['error_count']==guid['warning_count']==0
scene=read('scene-final.json');assert not scene['playing'] and not scene['dirty'] and scene['missingScripts']==0 and scene['managerCount']==1 and scene['sceneLinks'] and scene['internalSourceLink'] and scene['oldS07FixtureInactive'] and scene['puddleCount']==5 and scene['puddlesValid'] and scene['vehicleModels']==3 and scene['vehicleColliders']==0 and scene['defaultSequenceEnabled']
cycle=read('live-cycle.json');assert cycle['normalFinished']['spawned']==3 and cycle['normalFinished']['rejected']==0 and abs(cycle['normalFinished']['health']-90)<.001
assert cycle['waterOnly']['vehicles']==0 and cycle['waterOnly']['roads']=='Both' and cycle['waterOnly']['waves']
assert cycle['blocked']['requestAccepted'] is False and cycle['free']['roads']=='None' and cycle['accepted']['requestAccepted'] is True and cycle['accepted']['roads']=='Right'
assert cycle['pair']['vehicles']==2 and cycle['pair']['roads']=='Both' and len({v['id'] for v in cycle['pair']['views']})==2 and cycle['pairBlocked']['requestAccepted'] is False
assert cycle['pairFinished']['vehicles']==0 and cycle['pairFinished']['roads']=='None'
assert cycle['pause']['time']==cycle['normal']['time'] and cycle['pause']['views'][0]['z']==cycle['normal']['views'][0]['z']
assert cycle['swap']['views'][0]['id']==cycle['normal']['views'][0]['id'] and cycle['swap']['roads']==cycle['normal']['roads'] and cycle['swap']['health']==cycle['normal']['health']
assert len(cycle['profiles'])==7 and all(v['result']['trafficRunMatches'] and all(x['inCamera'] and x['renderers']>0 for x in v['result']['views']) for v in cycle['profiles'])
binding=read('prior-check/scene-bindings.json');assert binding['links'] and binding['anchors'] and binding['missingScripts']==0 and binding['sessionCount']==1
damage=read('prior-check/health-Damage25.json');assert damage['health']==75 and damage['wetness']==.25
lost=read('prior-check/health-lost.json');later=read('prior-check/health-lost-later.json');assert lost['state']=='Lost' and lost['health']==0 and lost['wetness']==1 and lost['overlay'] and not lost['inputActive'] and lost['time']==later['time'] and lost['distance']==later['distance']
results=read('prior-check/health-ShowResults.json');restart=read('prior-check/health-RestartRun.json');soak=read('prior-check/health-Soak.json');assert results['state']=='Results' and restart['health']==100 and restart['wetness']==0 and restart['score']==0 and restart['id']!=soak['id']
umb=read('prior-check/S06/live-cycle.json')
# The umbrella probe stores the common time as activeSeconds.
assert umb['forced']['used']==5 and umb['forced']['side']==0 and umb['ready']['neutralRequired'] and umb['fresh']['side']==1
assert umb['paused']['activeSeconds']==umb['pausedLater']['activeSeconds'] and umb['paused']['cooldown']==umb['pausedLater']['cooldown'] and umb['restart']['cooldown']==0
pointer=read('prior-check/two-pointers.json');assert pointer['moveX']==-1 and pointer['side']==1 and pointer['movementOwned'] and pointer['umbrellaOwned']
for size in ['540x960','360x800','320x960','960x540']:
    layout=read('prior-check/layout-'+size+'.json');assert layout['left'] and layout['nonOverlapping'] and layout['insideSafeArea'] and layout['movementHit']=='MovementController' and layout['barHit']=='UmbrellaBar'
console=read('console-final.json');warnings=read('console-warnings.json');assert not console['entries'] and not warnings['entries'] and console['groundTruth']['consoleErrors']==0
prior={'scope':'S00 record boundaries, S01 deferred status, S02-S07 current PC regression','priorEditMode':{'passed':116,'failed':0},'priorPlayMode':{'passed':25,'failed':0},'sceneBindings':binding,'actualHudHealthLossRestart':True,'actualUmbrellaClockRearmPauseSwap':True,'actualTwoPointers':pointer,'fourCanvasProfilesPassed':True,'physicalDeviceTested':False,'newRegressionsFound':0}
(e/'prior-check/VERIFICATION_SUMMARY.json').write_text(json.dumps(prior,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
summary={'task':'S08','status':'DONE_PC','date':'2026-11-22','next':'S09','editMode':{'passed':176,'failed':0},'playMode':play['summary'],'priorSteps':prior,'metaAudit':guid,'scene':scene,'liveCycle':cycle,'frames':read('frames.json'),'newConsoleErrors':0,'newConsoleWarnings':0,'independentReadOnlyReview':'Completed after limit reset; no Critical/Important findings','physicalDeviceTested':False,'androidBuildTested':False,'releaseBuildTested':False,'committedOrPushed':False,'deferred':['S09 endless/pooling/origin','S10 comprehensive generator/fairness','S11 speed ramp','S12 rain/drying','S14 stock','S18 revive','S01/S24 device','S19/S20 final art']}
(e/'VERIFICATION_SUMMARY.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
plan=root/'docs/plans/S08_TRAFIK_REZERVASYON.md';plan.write_text(plan.read_text(encoding='utf-8').replace('- [ ]','- [x]'),encoding='utf-8')
main=root/'PROJE_PLANI.md';text=main.read_text(encoding='utf-8').replace('active_task: S08\nnext_task: S08\nlast_completed_task: S07','active_task: NONE\nnext_task: S09\nlast_completed_task: S08').replace('sanat ve S02-S07 dosyalari','sanat ve S02-S08 dosyalari')
lines=text.splitlines()
for i,line in enumerate(lines):
    if line.startswith('last_session_summary:'):
        lines[i]='last_session_summary: S08 PC tamamlandı. Tek trafik sahibi3araç/6yön/motorçifti ve araç+son dalga bitimine kadar yol rezervasyonu kurdu.176 EditMode +31 PlayMode yeniden geçti; önceki116+25 regresyon, gerçek HUD/şemsiye/iki pointer/4oran tekrar doğrulandı. Gerçek sahnede dalga kalınca0araç/Both/karşı istek red, dalga bitinceRight kabul;7profil görünür.822dosyada meta hata/uyarı0, sahne/source bağlı, eskiS07fixture kapalı. Play durmuş; sonraki S09 sonsuz yol/pool/origin. Sonlu preview var, S10üretici/cihaz/final sanat açık.'
    if line.startswith('| S08 |'):
        lines[i]='| S08 | Üç araç profili ve iki yol rezervasyonu | DONE | docs/evidence/S08_TRAFIK_REZERVASYON.md;176 EditMode +31 PlayMode,49ikili kombinasyon, gerçek7profil/pair/araç sonrası wavekilidi/model swap; önceki adımlar yeniden doğrulandı |'
main.write_text('\n'.join(lines)+'\n',encoding='utf-8')
balance=root/'denge-ayarlari.json';data=json.loads(balance.read_text(encoding='utf-8-sig'));data['version']='s08-pc-traffic-2026-11-22';data['status']='S08 PC three vehicle profiles/two-road reservations verified. Prior S02-S07 regressions rechecked. Next S09 endless/pooling/origin. Finite development sequence only; S10 generator, device/Android performance and final art pending.'
data['proposedTuning']['trafficRuntime']={'roadCenterXMeters':4.25,'minimumVisiblePreparationSeconds':2.2,'maximumPlayerForwardSpeedForWarning':6.5,'retirementBehindCrossingMeters':6,'approachFromCameraFrontOnly':True,'releaseRequiresAllVehiclesGoneAndLastWavePassed':True,'motorPairReservationAtomic':True,'rejectedRequestsNotQueued':True,'speedsAreConstantUntilS11':True,'previewRequests':[{'at':4,'z':24,'pattern':'MotorcycleLeft'},{'at':16,'z':60,'pattern':'MotorcycleRight'},{'at':24,'z':84,'pattern':'CarLeft'}]}
balance.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
status=root/'ArtSource/Production/STATUS.json';data=json.loads(status.read_text(encoding='utf-8-sig'));data['next']='Art polish deferred. S08 PC traffic/reservations and prior-step checks complete; next S09 endless/pooling/origin. S10 pattern generator and physical phone tests remain open.';status.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
continuation=root/'ArtSource/Production/DEVAM.md';text=continuation.read_text(encoding='utf-8')
if not text.startswith('# Güncel yön: S09'):
    continuation.write_text('# Güncel yön: S09\n\nS08 PC trafik/iki yol rezervasyonu ve önceki adımların ek kontrolü tamamlandı. Sıradaki S09 sonsuz yol/pool/origin. Geçici sanat korunur; PROJE_PLANI.md, docs/evidence/S08_TRAFIK_REZERVASYON.md ve S08_ONCEKI_ADIM_KONTROLU.md güncel kayıttır. Sonlu preview S10 üreticisi sayılmaz; aşağıdaki eski notlar tarihseldir.\n\n'+text,encoding='utf-8')
print(json.dumps({'editMode':176,'playMode':31,'priorEditMode':116,'priorPlayMode':25,'metaFiles':guid['files_checked'],'next':'S09'},ensure_ascii=False))
