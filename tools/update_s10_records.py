import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / 'docs/evidence/S10'
def read(name):
    return json.loads((evidence / name).read_text(encoding='utf-8-sig'))
def write(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

edit = [json.loads(x) for x in (evidence / 'editmode-final.json').read_text(encoding='utf-8-sig').splitlines() if x.strip()]
play = read('playmode-final.json')
run = read('long-run-final.json')
replay = read('replay-final.json')
alternate = read('seed42-final.json')
layouts = [read(f'layout-{w}x{h}.json') for w, h in [(540,960),(360,800),(320,960),(960,540)]]
controls = [read(f'controls-{w}x{h}.json') for w, h in [(540,960),(360,800),(320,960),(960,540)]]
scene, meta, console, damage = read('scene-final.json'), read('meta-final.json'), read('console-final.json'), read('generated-car-hit.json')
assert len(edit) == 202 and all(x['status'] == 'Passed' for x in edit)
assert play['summary']['passed'] == 42 and play['summary']['failed'] == 0
assert run['events'] == replay['events'] and run['events'] != alternate['events']
assert run['accepted'] == 126 and run['quietSamples'] == 6525 and run['maxEmissionError'] == 0
assert all(x['warning'] and x['textFits'] and x['raycastFree'] and x['controlsUnobstructed'] for x in layouts)
assert all(x['left'] and x['nonOverlapping'] and x['insideSafeArea'] for x in controls)
assert scene['missingScripts'] == meta['error_count'] == meta['warning_count'] == 0 and not scene['finiteSourceEnabled']
assert console['entries'] == [] and damage['before'] - damage['after'] == 10
summary = dict(task='S10', status='DONE_PC', date='2026-11-22', next='S11', editMode=dict(passed=202,failed=0), playMode=play['summary'],
    previousS02S09RegressionIncluded=True, longRun={k:v for k,v in run.items() if k != 'events'},
    seedComparison=read('seed-comparison.json'), seed42={k:v for k,v in alternate.items() if k != 'events'},
    generatedCarDamage=damage, warningLayouts=layouts, leftControls=controls, scene=scene, meta=meta, console=console,
    review=dict(importantFindings=1, resolved=1, regression='WarningLossFreezesClockAndCannotSkipSweepOnResumeAfterDelayedFrame: RED6.45vs16.45; GREEN clock frozen and wave emitted after resume', fixRecheckedReadOnly=True, remainingImportantFindings=0),
    editor=dict(playing=False,autoTick=False,runInBackgroundOverride=False), commitPush=False,
    limits=['Fixed-step PC simulation, not realtime20minute/device performance','Warning/response values require human phone testing','S11 speed ramp/future integration pending','S12 rain/drying; S13 coins; S14 stock; S18 fan not implemented','S01/S24 Android/phone/release build and S19/S20 final art remain open'])
write(evidence / 'VERIFICATION_SUMMARY.json', summary)

plan_path = root / 'PROJE_PLANI.md'
plan = plan_path.read_text(encoding='utf-8-sig').replace('active_task: S10','active_task: S11').replace('next_task: S10','next_task: S11').replace('last_completed_task: S09','last_completed_task: S10').replace('S02-S09 dosyalari yerelde','S02-S10 dosyalari yerelde')
session = 'S10 PC tamamlandı. Seedli evre ağırlıkları/ilk2tersmotor/tekrar ve minibüs sınırları/10–12s sakin pencereler/uyarı ve tüm offset zarfı savunma denetimi bağlandı.202 EditMode +42 PlayMode geçti; önceki183+35 dahil. Son kodla3600m/1200aktif saniye/14origin/126olay/6525boşquietörneği; aynı seed126olayı birebir tekrarladı,seed42farklı. Üretilen sağ otomobil80→70/tek10hasar.4PCoranı uyarı+solkontrol/raycast geçti;858meta0/0; tek üretici/eski finite kapalı. Reviewer post-clock pause P2sini BeforeAdvance ile RED→GREEN kapattı. Finalconsole961sonrası yeni error/warn0. Play durmuş; sonraki S11 hız rampası. Telefon/Android/insan oynanışı/final sanat açık.'
plan = '\n'.join('last_session_summary: '+session if x.startswith('last_session_summary: ') else x for x in plan.splitlines())+'\n'
plan = plan.replace('| S10 | Desen seçici, hazırlık süresi ve adil karşılaşma üretimi | IN_PROGRESS | docs/plans/S10_URETICI.md; saf19test geçti, sahne entegrasyonu sürüyor |', '| S10 | Desen seçici, hazırlık süresi ve adil karşılaşma üretimi | DONE | docs/evidence/S10_URETICI.md;202 EditMode +42 PlayMode,3600m/126olay/14origin/quiet0ihlâl; seed replay,4oran,858meta0/0; cihaz/insan oynanışı açık |')
if '### 2026-11-22 — S10 seedli güvenli karşılaşma üreticisi tamamlandı' not in plan:
    plan += '''
### 2026-11-22 — S10 seedli güvenli karşılaşma üreticisi tamamlandı (PC)

- Kullanıcı sonraki adımı istedi; S09 kanıtı/gerçek sahne incelenerek S10 uygulandı. Mevcut Unity6000.3.28f1/URP17.3.0/paketler, tek saat/trafik/splash/sağlık sahipleri ve geçici sanat korundu. Sahne S10/before yedeği alındı; commit/push yok.
- EncounterDirector seedli özel tehlike RNG'siyle5evre ağırlığını uygular. İlk2ters tek motor/ilkdalga>=6s/ilkminibüs>=45s;2aynıdesen/3taraf/son3'te1minibüs/ençok12aday sınırı vardır. MM iki taraf geçmişine işler. Son3desen/64karar belleği bounded; can/boost/gerçek cooldown seçim girdisi değildir.
- Sakin pencereler10–12s,başlangıçtan başlangıca35–45s. Araç ve sonwave sınır önünde bitmeli; uygunsuz aday sakin fallback olur. S09sabit36m su ritmiyle5–8s hedef eşleşmediğinden seçilen mutlak z'ye mevcut havuzdan karşılaşma suyu kaydı eklendi. Eski finiteTrafficSequencePreview kapatıldı; tek EncounterDirectorController mevcut TrafficController'a istek yollar. Model adı/renderer fizik sahibi olmadı.
- EncounterSafety tüm x başlangıçlarını en kötü2şerit+.35algı+.15pay=1.06s ile, boyuna zarfı öndeki+1offset/6.5m/s yaklaşma/2m pay ve>=2.2s uyarıyla kapsar. Nominal4s hazırlık uygulanır. Minibüs uzak rota10ham/.5s temel yan koruma+gelecekyağmur6can bütçesi; önceki engeçdalga temasından>=2s pay doğrulanır. S12yağmur bu görevde uygulanmadı.
- EncounterWarning sağ HUD boşluğunda taraf/tür/suya giriş sayacı gösterir; iki kontrol solda kalır, kart raycast almaz. SafeArea/font/metin/ancestoralpha denetlenir; uyarı yoksa trafik yok. Görünürlük kaybında BeforeAdvance ortak saatten önce pause eder, analitik geçiş süresi atlanmaz.
-19saf test ilk17fail/2passRED→GREEN; ilk4entegrasyonRED→GREEN. Ek2 görünürlük regresyonu şeffaf üst grup üzerinden trafik ve guard zamanlamasını yakaladı. Bağımsız inceleme1P2buldu: post-clock pause aktif zamanı ilerletip aralığı yutuyordu.10sgecikme testi6.45beklerken16.45gerçekRED; BeforeAdvance sonrası clock/mesafe sabit, resume'da aynı wave üretimiGREEN. Reviewer düzeltmeyi tekrar okudu, açık önemli bulgu0. Son202EditMode+42PlayMode, önceki183+35dahil geçti.
- Gerçek sahne kareleri447→458ilerledi.24.000x.05s ortak adım1200aktif saniye/3600m/14origin,126olay/141wave;7desen gözlendi.6525quietörneğinde araç0/dalga0;240zemin raycast'i;waveüretimzamanı farkı0. Oluşturulan50yol/18çevre/10su/4araç/2dalga büyümedi,aktif5su/2pass,karar64/desen3/tokengeçmiş0 kaldı.
- Aynıseed20261122yeni koşuda126olayı zaman/z/desenleriyle birebir tekrarladı;seed42farklı126olay/6449quietörneği verdi. QA botu uygun şerit/şemsiye girdisini mevcut sahiplerden verdi, sağlık açıkH100 kaldı; hasar kapatılmadı. Ayrı nötr/korumasız akışta üretilmiş sağotomobilH80→70/tek10hamhasar verdi. Bu ölçüm gerçek20dakika duvar saati/telefon performansı veya insan becerisi iddiası değildir.
- DörtPCboyutunda uyarı/metin/safeArea/noRaycast, solkontrollerin ayrı/sol/safeArea/raycast'i geçti.540x960'a dönüldü.858meta/script0hata/uyarı; tek saat/trafik/üretici ve source/sahne bağları,eski finitekapalı,missingScript0,kayıtlıworldchild0. Finalconsole961→966yenierror/warn0. Play açılışındaki kısa domain reload bağlantı aralığı başarı sayılmadan ready/frame yeniden doğrulandı. Sahne kayıtlı/Playdurmuş,tick/backgroundkapalı.
- Kanıt docs/evidence/S10_URETICI.md,S10/VERIFICATION_SUMMARY.json ve EncounterWarning.png. S10PCDONE,sonrakiS11hızrampası. Planın4s sabit mevcut hız tahmini S11gelecek baseline/araç entegrasyonu/quiet ve uyarı tahminiyle birlikte güncellenecek. S12yağmur/kuruma,S13altın,S14stok,S18fan,S01/S24Android/telefon/release ve S19/S20finalsanat açık.
'''
plan_path.write_text(plan, encoding='utf-8')

balance_path = root / 'denge-ayarlari.json'
balance = json.loads(balance_path.read_text(encoding='utf-8-sig'))
balance['version'] = 's10-pc-director-2026-11-22'
balance['status'] = 'S10 PC seeded encounter director/quiet windows/visible warning/route envelope verified:202 Edit+42 Play,3600m/126events/14rebases and exact same-seed replay. Next S11 speed ramp; phone/human readability and final art open.'
encounters = balance['proposedTuning']['encounters']
encounters['runtimeImplementation'] = dict(configVersion='s10-v1',seed=20261122,nominalLeadSeconds=4,perceptionSeconds=.35,twoLaneTransitionSeconds=.56,extraResponseMarginSeconds=.15,warningDistanceMarginMeters=2,
    warningUsesSeparateReadableHud=True,warningLossPausesBeforeClockAdvances=True,finitePreviewSourceEnabled=False,encounterPuddlesPreparedAtLogicalCrossing=True,retainedPatterns=3,retainedDecisions=64,
    constantSpeedPredictionUntilS11=True,physicalPhoneReadabilityVerified=False)
balance['proposedTuning']['streamingPrototype']['placementIsS10Generator'] = True
balance['proposedTuning']['streamingPrototype']['s09FixedWetLayoutDisabledWithDirector'] = True
write(balance_path,balance)

agents_path = root / 'AGENTS.md'
agents = agents_path.read_text(encoding='utf-8-sig')
if '## S10 sonrası güncel devam' not in agents:
    agents += '''
## S10 sonrası güncel devam

- S10 PC DONE; sıradaki S11 koşu/araç hız rampası. docs/evidence/S10_URETICI.md ve ana planı oku. Mevcut üretici/su/havuz/UI veya modelleri baştan üretme. Eski finite TrafficSequencePreview artık kapalıdır; ikinci kaynak olarak açma.
- EncounterDirector özel seedli tehlike RNG'si/5evre ağırlığı/ilk2ters tek motor/tekrar sınırları/35–45sstart-to-start,10–12squiet ile çalışır. İlkminibüs>=45s/MMiki taraf geçmişi/son3'te1minibüs/ençok12aday ve sakinfallback korunur. Gerçek can/boost/harcama/cooldown seçime verilmez. Ödül/görsel RNG tehlike akışından ayrı kurulmalı.
- EncounterDirectorController CompletedStep'te tek TrafficController'a istek verir. World.UseEncounterPuddles sabitS09ıslak haritasını kapatır; TryPrepareEncounter mevcuthavuzda yeni ID'li açık kayıt kurar. Mutlak z kullanılır; VisualRoot/collider/uç ayrımı ve aktifwavepin korunur. Retired su tekrar kiralanınca eski geçiş kimliği taşınmaz.
- EncounterSafety en kötü2şerit/algı/pay,öndeki+1offset ve6.5m/s bağıl zarfı,>=2.2s hazırlığı,öncekisu sonu+2s vequiettemizliğini doğrular. Minibüs uzak rota10ham/.5s temel savunma6can bütçesi sıfırhasar garantisi değildir; yağmurS12henüz yok.
- Önemli S11 bağımlılığı: plan şu an4s boyunca mevcut oyuncu/araç hızını sabit varsayar; gelecektekiCrossingZ=baseline+v*4 ve wave/retirement/quiet zamanları buna göre hesaplanır. İvme eklenince gerçek gelecekteki baseline/analitik araç integralini bu tahminlere birlikte bağla; sabit hız varsayımını gizlice bırakma. Uyarı zarfı6.5m/s üst sınırına ve gerçek güncel tuning'e göre yeniden sınanmalı; hasar/menzil değişmez.
- RunSessionController.BeforeAdvance uyarı guard'ının saati ilerletmeden pause etmesini sağlar. Bunu post-clock PreparingStep/CompletedStep'e taşıma;10s gecikmede görünmeyen dalga aralığını yutan P2geri gelir. Uyarı geri geldiğinde aynı araç/saat/mesafe devam eder. Diğer oyun tüketicileri aynı Stepped/AfterStepped saatindedir.
- EncounterWarning sağdaki boş HUD alanındadır; iki kontrol solda kalır. Warning raycast almaz; gizli/şeffaf/font yok/safeArea dışı sunum trafik yetkilendiremez. Bu PCgörünürlük kontrolüdür; fizikseltelefon/ergonomi hâlâS01/S24açık.
- Son202EditMode+42PlayMode; önceki183+35dahil geçti. Gerçek ortak küçük adımlarla3600m/14origin/126olay/6525quietörneği,aynıseedtamreplay/farklıseed ve üretilenotomobiltek10hasar doğrulandı. DörtPCoranı uyarı+solkontrol/raycast geçti;858meta0/0,source/sahnebağlı,Playdurmuş,tick/backgroundkapalı. S11rampa/S12yağmur/S13para/S14stok/S18fan/finalsanat/Android/telefon yapılmış sayılmaz. Commit/push yok.
'''
agents_path.write_text(agents, encoding='utf-8')

prod = root / 'ArtSource/Production'
status = json.loads((prod / 'STATUS.json').read_text(encoding='utf-8-sig'))
status['next'] = 'Art polish deferred. S10 PC seeded encounter director/warnings/quiet windows verified (202 Edit+42 Play,3600m/126events). Next S11 player/vehicle speed curves, integrating future positions with director timing. Phone/Android testing remains open.'
write(prod / 'STATUS.json',status)
devam=prod/'DEVAM.md';text=devam.read_text(encoding='utf-8-sig')
if not text.startswith('# Güncel yön: S11'):
    devam.write_text('# Güncel yön: S11\n\nS10 PC seedli karşılaşma üreticisi/uyarı/quiet/rota denetimi tamamlandı; eski finite kaynak kapalı.202 EditMode +42 PlayMode,3600m/126olay/14origin ve aynıseed replay geçti. Sıradaki S11 hız rampası; gelecekteki baseline/araç hareketi üretici tahminleriyle birlikte güncellenecek. Geçici sanat/VisualRoot sözleşmesi korunur. Güncel kayıt PROJE_PLANI.md ve docs/evidence/S10_URETICI.md; aşağıdaki notlar tarihseldir.\n\n'+text,encoding='utf-8')

implementation_plan=root/'docs/plans/S10_URETICI.md'
text=implementation_plan.read_text(encoding='utf-8-sig').replace('- [ ]','- [x]')
if 'Sonuç: DONE_PC' not in text:
    text+='\nRuling: bağımsız incelemenin yakaladığı post-clock pause süre yutması BeforeAdvance guard ile düzeltildi.10s gecikme regresyonu RED6.45/16.45→GREEN; restore/resume dalgası işlendi.\n\nSonuç: DONE_PC.202 Edit+42 Play,858meta0/0,3600m/126olay/quiet temizliği/seed replay/4UIoranı. Kanıt docs/evidence/S10_URETICI.md. Sonraki S11; hız tahminlerini birlikte güncelle.\n'
implementation_plan.write_text(text,encoding='utf-8')
for name in ['PROJE_PLANI.md','AGENTS.md','docs/evidence/S10_URETICI.md']:
    f=root/name;text=f.read_text(encoding='utf-8');f.write_text(re.sub(r'^-(?=\d)','- ',text,flags=re.M),encoding='utf-8')
print('S10 records verified and updated; next S11.')
