"""Update S05 records from saved verification outputs, never fabricate results."""
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / 'docs/evidence/S05'
def read(name):
    return json.loads((evidence / name).read_text(encoding='utf-8-sig'))
edit = [json.loads(line) for line in (evidence/'tests-green.json').read_text(encoding='utf-8-sig').splitlines() if line.startswith('{')]
assert len(edit) == 58 and all(t['status']=='Passed' for t in edit)
play = read('playmode-results.json')
assert play['summary']['passed']==14 and play['summary']['failed']==0
guid = read('guid-check.json')
assert guid['error_count']==0 and guid['warning_count']==0
scene = read('scene-final.json')
assert not scene['playing'] and not scene['dirty'] and scene['missingScripts']==0
assert scene['health']==scene['input']==scene['sessions']==1
for size in ('540x960','360x800','320x960','960x540'):
    layout=read('layout-'+size+'.json')
    assert layout['left'] and layout['nonOverlapping'] and layout['insideSafeArea']
lost=read('live-hud-lost.json'); later=read('live-hud-lost-later.json')
assert lost['time']==later['time'] and lost['distance']==later['distance'] and not later['inputActive']
assert read('live-modal-raycast.json')['movementHit']=='LossOverlay'
assert read('live-restart-after-loss.json')['health']==100
console=read('console-final-play.json')
assert not console['entries'] and console['groundTruth']['consoleErrors']==0
summary={
    'task':'S05','status':'DONE_PC','date':'2026-11-22','next':'S06',
    'editMode':{'passed':58,'failed':0},'playMode':play['summary'],
    'metaAudit':guid,'scene':scene,
    'actualFrames':read('frames.json'),
    'uiButtonCycle':['RestartRun','Damage25','Soak','ShowResults','LossRestart'],
    'partialHealth':read('live-hud-partial.json'),
    'lossClockAndPositionFrozen':True,'modalRaycastBlocksMovement':True,
    'visualSwap':read('live-swap.json'),
    'layoutProfiles':['540x960','360x800','320x960','960x540'],
    'newConsoleErrors':0,'independentReadOnlyReview':'No critical/important findings',
    'physicalDeviceTested':False,'androidBuildTested':False,
    'releaseBuildTested':False,'committedOrPushed':False,
    'deferred':['S01 Android/device','S06 umbrella timing/protection','S12 rain/drying','S14 stock/boost consumption','S18 revive','S19/S20 final art'],
}
(evidence/'VERIFICATION_SUMMARY.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
plan=root/'docs/plans/S05_CAN_ISLANMA.md'
plan.write_text(plan.read_text(encoding='utf-8').replace('- [ ]','- [x]'),encoding='utf-8')
status_path=root/'ArtSource/Production/STATUS.json'
status=json.loads(status_path.read_text(encoding='utf-8-sig'))
status['next']='Art polish deferred. S05 PC health/wetness/HUD/loss/restart complete; next S06 umbrella timing/cooldown. Physical phone tests remain open.'
status_path.write_text(json.dumps(status,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
continuation=root/'ArtSource/Production/DEVAM.md'
text=continuation.read_text(encoding='utf-8')
prefix='# Güncel yön: S06\n\nS05 PC can/ıslanma/HUD/kayıp/yeniden koşu tamamlandı. Sıradaki S06 şemsiye5sn sınırı ve kullanım bazlı bekleme. Mevcut geçici sanat korunur; güncel kanıt docs/evidence/S05_CAN_ISLANMA.md. Aşağıdaki eski notlar tarihsel kayıttır; PROJE_PLANI.md esas.\n\n'
if not text.startswith('# Güncel yön: S06'):
    continuation.write_text(prefix+text,encoding='utf-8')
print(json.dumps({'editMode':58,'playMode':14,'metaFiles':guid['files_checked'],'next':'S06'},ensure_ascii=False))
