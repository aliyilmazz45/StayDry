import json
import re
from pathlib import Path

root=Path(__file__).resolve().parents[1]
ev=root/'docs/evidence/S11'
def read(name): return json.loads((ev/name).read_text(encoding='utf-8-sig'))
def write(path,obj): path.write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
edit=[json.loads(x) for x in (ev/'editmode-final.json').read_text(encoding='utf-8-sig').splitlines() if x.strip()]
play=read('playmode-final.json');long=read('long-run-final.json');replay=read('replay.json');prior=read('prior-live.json');scene=read('scene-final.json');meta=read('meta-final.json');console=read('console-final.json')
layouts=[read(f'controls-{w}x{h}.json') for w,h in [(540,960),(360,800),(320,960),(960,540)]]
defense=[read(f'defense-{i}.json') for i in range(3)]
assert len(edit)==231 and all(x['status']=='Passed' for x in edit)
assert play['summary']['passed']==46 and play['summary']['failed']==0
assert long['completed']==125 and long['plans']==126 and long['uniquePuddles']==long['waves']==141
assert long['maxRenderedOverlapError']<.001 and long['maxTimingError']<.0001 and long['distance']>5253 and long['speed']==4.5
assert long['events']==replay['events'] and long['quietSamples']==6525
assert all(prior.values()) and all(x['bottomRight'] and x['insideSafeArea'] and x['captionBackdropAligned'] and x['twoFingers'] and x['oneStepPerGesture'] and not x['joystickActive'] and not x['longitudinalInput'] for x in layouts)
assert all(abs(x['applied']-expected)<.0001 for x,expected in zip(defense,[10,3,10]))
assert not scene['playing'] and not scene['dirty'] and scene['missingScripts']==0 and scene['swipeOnly'] and not scene['forwardBack'] and scene['waveSpeed']==8
assert meta['error_count']==meta['warning_count']==0 and console['entries']==[]
summary=dict(task='S11',status='DONE_PC',date='2026-11-23',next='S12',editMode=dict(passed=231,failed=0),playMode=play['summary'],previousS02S10RegressionIncluded=True,
    longRun={k:v for k,v in long.items() if k!='events'},sameSeedExactReplay=True,defense=defense,priorNative=prior,layouts=layouts,scene=scene,meta=meta,console=console,
    review=dict(importantFindings=1,resolved=1,fixRecheckedReadOnly=True,remainingImportantFindings=0,regression='Swipe surface disable clears pending lane request, preserving umbrella pointer'),
    additionalPriorFix='100x.05 umbrella precision boundary: RED HeldRight at4.99999999999999, GREEN UsedSeconds5/Cooldown4.5 using1e-9 clamp',
    editor=dict(playing=False,autoTick=False,runInBackgroundOverride=False),commitPush=False,
    limits=['Fixed-step PC simulation, not20minute wall-time/FPS measurement','Phone/notch/human swipe feel and Android/release remain open','S12 rain/drying, S13 coins, S14 stock, S18 real revive and S19/S20 final art pending'])
write(ev/'VERIFICATION_SUMMARY.json',summary)

p=root/'PROJE_PLANI.md';s=p.read_text(encoding='utf-8-sig')
s=s.replace('Güncelleme: 22 Kasım 2026.','Güncelleme: 23 Kasım 2026.',1).replace('active_task: S11','active_task: S12').replace('next_task: S11','next_task: S12').replace('last_completed_task: S10','last_completed_task: S11').replace('last_document_verification: 2026-11-22','last_document_verification: 2026-11-23').replace('S02-S10 dosyalari yerelde','S02-S11 dosyalari yerelde')
session='S11 PC tamamlandı. Controller kaldırıldı; swipe başına komşu şerit/ileri-geri yok/sağ alt şemsiye.15–180sSmoothStep: oyuncu3→4.5,araç14→18/12→16/10→14; analitik integral/ters araç zamanı üreticiye bağlandı. Su4→8m/s: eski otomatik uzakşerit kaçışı düzeltildi.231Edit+46Play (önceki202+42dahil),5253.75m/20origin/125tamamlanan karşılaşmanın hepsi hizalı/141benzersizsu. Minibüs uzak şerit10/3/10;20isabetle idealbotH40.4PCoranı swipe+sağbar, nativeöncekiHUD/loss/reset/model/5s/cooldown geçti. Swipe-disableP2 ve şemsiye5s yuvarlamaRED→GREEN.876meta0/0,tek kaynaklar/bağlar doğru,finalconsole1156sonrasıerror/warn0. Playdurmuş; sonrakiS12yağmur/kuruma; telefon/Android/finalsanat açık.'
s='\n'.join('last_session_summary: '+session if x.startswith('last_session_summary: ') else x for x in s.splitlines())+'\n'
s=s.replace('| S11 | Hız eğrileri, hizalı karşılaşma ve swipe/sağ alt şemsiye | IN_PROGRESS | docs/plans/S11_HIZ_SWIPE.md |','| S11 | Hız eğrileri, hizalı karşılaşma ve swipe/sağ alt şemsiye | DONE | docs/evidence/S11_HIZ_SWIPE.md;231Edit+46Play,5253.75m/20origin/125hizalıolay,10/3/10savunma,4oran/öncekikontroller;876meta0/0 |')
# Replace the active control prose; session logs below remain historical.
match=re.search(r'(## 5\.[^\n]*\n)(.*?)(Şemsiye barı u=)',s,re.S)
if match:
    replacement='''
Güncel S11 kararı: oyuncu otomatik ileri koşar; sağ/sol swipe her gesture'da bir komşu şerit hedefi verir. İki şerit için iki ayrı swipe ve iki0.28sn geçiş gerekir. Tap/dikey sürükleme/sağ mouse hareket komutu değildir. İleri/geri ve boyuna offset yoktur; Pz aktif hız eğrisinin integralidir.

Şemsiye barı sağ alttadır. Swipe alanı diğer UI'nin altında tam ekrandır; pause/sonuç düğmeleri ve bar daha üst raycast sırasındadır. Hareket ve şemsiye farklı pointer sahipliğindedir, aynı parmak ikisini ele geçiremez. Pause/focus/yeni koşu/iptal/alan disable eski hareket niyetini temizler; hareket alanı iptali diğer şemsiye parmağını silmez. Fiziksel telefon/notch/iki parmak ergonomisi S24'te doğrulanacaktır.

'''
    s=s[:match.start(2)]+replacement+s[match.start(3):]
s=s.replace('Mesafe skoru ulaşılan en uzak mantıksal ileri noktadır; geri/ileri tekrarı para/skor çoğaltmaz. Dalga ve altın kimlikleri geri harekette tekrar işlenmez. Geri erişim + kamera payındaki yol/havuz nesneleri erken geri alınmaz. Karşılaşma adaleti tüm izinli boyuna offset ve hareket hızlarını kapsar; geri adım zorunlu tek çözüm olmaz. Ayrıntı: `docs/REFERANS_ANALIZI.md` bölüm 4–5.','Mesafe skoru ulaşılan en uzak mantıksal ileri noktadır ve origin kaydırmasından etkilenmez. İleri/geri artık aktif kontrol değildir; dalga/altın kimliğiyle tek işleme kuralı korunur. Kamera payındaki segmentler erken toplanmaz. Her karşılaşma güncel hız integraliyle oyuncu ve araç hizasında üretilir; zarar gören şeritte kalındığında su kendiliğinden geride kalmamalıdır. Doğru şeride swipe veya yönlü şemsiye savunması mümkündür. S00 referans önerilerinin son uygulama düzeltmesi S11 raporundadır.')
for heading,body in [
 ('### S03 Hareket', "Güncel S11 kontrolü otomatik ileri koşu ve komşu şeride ayrık swipe şeklindedir; eski ileri/geri offset artık aktif değildir.0–2şerit sınırı/iki komşu geçiş, root motion ayrımı, en uzak skor/origin ve arkadan kamera korunur. Player/StreetSegment davranış kökü, VisualRoot ve collider/uç sözleşmesi15.1'e göre sürer."),
 ('### S04 Girdi', 'Güncel S11 kontrolü: joystick yok; sağ/sol swipe ve sağ alt şemsiye barı vardır. Bir gesture bir komşu şerit, dikey/ilerigeri yok. İki farklı pointer birbirini ezmez; bar üzerinde başlayan parmak şerit komutu vermez. Pause/focus/reset/disable/cancel eski gesture veya bekleyen lane isteği üretmez; hareket iptali şemsiye kanalını korur.')]:
    # Match actual descriptive heading by prefix, without touching journal entries.
    pattern=re.compile(re.escape(heading)+r'[^\n]*\n\n.*?(?=\n### )',re.S)
    m=pattern.search(s)
    if m:s=s[:m.start()]+s[m.start():s.find('\n',m.start())]+'\n\n'+body+'\n'+s[m.end():]
s=s.replace('Tüm yasal ileri/geri offset ve göreli hız zarfında okunabilir uyarı, rezervasyon ve ulaşılabilir rota doğrulanır; yalnızca merkezdeki oyuncu kontrol edilmez.','Güncel otomatik ileri hız zarfı ve tüm yanal başlangıç şeritlerinde okunabilir uyarı, rezervasyon, zamanlı araç/birikinti hizası ve ulaşılabilir savunma rotası doğrulanır; yalnız tek şerit kontrol edilmez.')
if '### 2026-11-23 — S11 hız/swipe/hizalama' not in s:
    s+='''
### 2026-11-23 — S11 hız/swipe/hizalama ve önceki adımların kontrolü tamamlandı (PC)

- Kullanıcı her su birikintisinde araç/karakter hizası, controllerın kaldırılması, sağ/sol swipe ve sağ alt şemsiye istedi; sonra limit yenilenince önceki adımların da kontrolünü ekledi.22Kasım'da başlananS11 mevcut dosyalardan23Kasım'da tamamlandı. Eski sol controller/sol bar/geri offset kararı aktif şartnamede geçersiz kılındı; geçici sanat/paketler/proje baştan oluşturulmadı.
- RunSpeedCurve15–180aktif saniye SmoothStep integral/tersiyle oyuncu3→4.5,motor14→18,otomobil12→16,minibüs10→14 tavana çıkar. RunnerMotion/TrafficPass/üreticiStartZ/CrossingZ/EndAt/quiet hesabı birlikte bağlandı. Pause/fan hız saatini dondurur; aynı koşuda hız korunur, yeni koşu3'e döner. Fan ödemeS18yapılmış sayılmaz.
- Eski4m/s yanal su uzak minibüse ulaşmadan otomatik koşucu birikintiden çıkıyordu; yeniden üretim testi bunu gösterdi. Üretim8m/s ile tavan4.5m/s'de uzak şerit ilkteması.31625s/1.423125m,gövdepaylı1.72m içinde. Hasar/menzil tablosu değişmedi; doğru şerit/şemsiye savunması kalır. İvmeli araç birikinti giriş anı gerçek TimeAtPosition ile çözülür.
- SwipeGestureState/TouchSwipeControl bir gesture→bir komşu hedef; iki hızlı swipe iki geçiştir. Joystick/caption ve healthtestdüğmeleri kapalı; mevcutbar/caption/backdrop sağ alta taşındı. YeniRunInputRoot/RunControls/SwipeInput kaynakları mevcut bağlarla kaydedildi. KaynakTrafficRoot finite fixture'ı da kapalı. Player/araç/su sourceflags aktif üretimle aynı; görsel kökleri değişmedi.
- İlk eğri8/11fail,swipe5/5fail,ivmeli5/12fail ve yeni gestureentegrasyonuRED→GREEN. Input-reset bekleyen lane ve reviewerP2SwipeSurface-disable kuyruğu da RED→GREEN kapandı; hareket kanalı iptali şemsiye pointer'ını korur. Kullanıcının önceki adım kontrolü native5s sınırında4.99999999999999yuvarlamayı yakaladı; ek unitRED→GREEN,1e-9clampUsed5/Cooldown4.5 düzeltildi. Reviewer küçük düzeltmeleri yeniden okudu, açık önemli bulgu0.
- Son231EditMode+46PlayMode,önceki202+42dahil geçti.5hız evresinde3araç×2taraf×3şerit=90su hasar durumu,integral/inverse,tavan,pause/fan/restart ve inputgeçmişi doğrulandı. Bir devam testinde editör odağı/bekleyen test sahnesi nedeniyle CLIeval süre aşımı verdi; başarı sayılmadı. Unitypenceresi etkinleştirildi; final sonuçlar gerçek tamamlanmış çalıştırıcıdan okundu.
- Son kodla24.000×.05s/1200aktif saniye/5253.75m/20origin:126planın tamamlanmış125'i eksiksiz1/2su geçişi verdi;141benzersizpuddle/wave,plan/üretimzamanı hata<5.69e-14s,oyuncuzhat<1.21e-9m,araçkenarhat<6.83e-13m,gerçekgövdehizahat<.0000151m. Aynıseed126planexactreplay.6525quietörneğinde0araç/0wave,240zeminraycast'i ve50/18/10/4/2bounded nesne.
- Mevcut girdi sahiplerinden148ayrık lane ve kısa temel şemsiye kullanan bot20uzakminibüs isabetiyleH100→40 oldu; hasar açık, can ekleme yok. Ayrı gerçekbarhandler deneyi korumasız10/H90,doğruyan≈3/H97,yanlışyan10/H90 verdi. Bu otomatikkaçışhatasının kapanmasıdır; insan oynanışı/nihai denge onayı değildir.
-4PCoranında bar sağalt/safeArea,captionbackdrop hizası,SwipeArea/UmbrellaBar raycast'i,811/812pointer ayrımı,tekgesture/tekşerit,staleDrag veilerigeri reddi geçti. NativeHUD75/.25→Lost→Results→100/0restart,modelSwapbody/CameraTarget/UmbrellaPivot,5s/cooldown/pause de geçti.876meta/script0hata/uyarı,missingScript0,tekclock/traffic/director/swipe,aktifcontroller0,sourcebağlı. Finalconsole1156→1161yenierror/warn0; eski kayıtlar silinmedi.
- Kanıt docs/evidence/S11_HIZ_SWIPE.md,S11_ONCEKI_ADIM_KONTROLU.md,S11/VERIFICATION_SUMMARY.json ve AlignedMinibus.png. Sahne kayıtlı/Playdurmuş;540x960,tick/backgroundkapalı. S11PCDONE,sonrakiS12yağmur/kuruma. Android/telefon/release/humanfeel,S13para/S14stok/S18fanvefinalsanatS19/S20açık; commit/push yok. UzunQA sabit küçük ortak adımlardır,20dakika duvarsaati/FPS ölçümü değildir.
'''
p.write_text(s,encoding='utf-8')

p=root/'denge-ayarlari.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['version']='s11-pc-aligned-swipe-2026-11-23';j['status']='S11 PC complete: horizontal swipe/no joystick/no forward-back, lower-right umbrella, integrated speed ramps and every-puddle alignment.231 Edit+46 Play;5253.75m/125completed aligned encounters;next S12 rain/drying. Phone/Android/final art open.'
t=j['proposedTuning'];m=t['movement'];m.update(horizontalMode='One adjacent lane per horizontal swipe; no repeat within same gesture',heldHorizontalRepeatSeconds=0,automaticForwardRun=True,longitudinalModel='playerZ = integral(player speed over active time); no player-controlled offset',offsetMinimumMeters=0,offsetMaximumMeters=0,backwardOffsetSpeedMetersPerSecond=0,forwardOffsetSpeedMetersPerSecond=0,neutralOffsetReturnSpeedMetersPerSecond=0,canBrieflyMoveBackwardInWorld=False,retainBehindSegmentsForBackwardEnvelopeAndCamera=False,retainBehindSegmentsForCamera=True)
c=t['touchControls'];c.update(controllerLocation='removed',umbrellaBarLocation='lower right',physicalPhoneErgonomicsUnverified=True,swipeThresholdPixels='clamp(min(screenWidth,screenHeight)*0.08,24,64)',horizontalDominanceRatio=1.3,maximumLaneRequestsPerGesture=1,movementKeyboardRequiresFreshPressAfterReset=True,captionBackdropFollowsBar=True);c.pop('leftSideErgonomicsUnverified',None);c.pop('movementRadialDeadZone',None)
t['prototypeStreet'].update(forwardSpeedMetersPerSecond=3,maximumForwardSpeedMetersPerSecond=4.5,note='S11 active-time speed ramp15–180s, analytic integral; endless preview guard disabled; no forward/back input.')
t['splashPrototype']['waveSpeedMetersPerSecond']=8;t['splashPrototype']['alignmentRule']='Every generated active puddle meets vehicle entry and auto-run player baseline at the same active time; lateral front must reach affected lanes before player leaves longitudinal extent.'
t['trafficRuntime']['speedsAreConstantUntilS11']=False;t['trafficRuntime']['speedRampImplemented']=True;t['trafficRuntime']['passMovement']='Analytic speed integral and inverse entry/exit times; uses active seconds only'
t['encounters']['validateFullLongitudinalEnvelopeAndRelativeSpeed']=True;t['encounters']['activeLongitudinalOffsetRange']=[0,0];t['encounters']['runtimeImplementation'].update(configVersion='s11-aligned-v1',constantSpeedPredictionUntilS11=False,futurePositionsUseSpeedIntegral=True,vehicleEntryTimeUsesInverseDistance=True,productionWaveSpeedMetersPerSecond=8)
write(p,j)

p=root/'AGENTS.md';s=p.read_text(encoding='utf-8-sig').replace('S11 bu kontrol/timing düzeltmesi ve hız rampası için IN_PROGRESS.','S11 PC tamamlandı; sıradaki S12 yağmur/kuruma.');
if '## S11 sonrası güncel devam' not in s:
    s+='''
## S11 sonrası güncel devam

- S11 PC DONE; sıradakiS12yağmur/kuruma. docs/evidence/S11_HIZ_SWIPE.md ve S11_ONCEKI_ADIM_KONTROLU.md esas. Son kullanıcı kontrolü: joystick/ileri/geri yok; otomatik ileri + gesture başına komşu şeride swipe, şemsiye sağ altta. Tarihsel solcontroller/solbar/geri offset'i aktif sahneye geri getirme.
- RunSpeedCurve aktif15–180s SmoothStep ve analitik Distance/DurationForDistance kullanır. Oyuncu3→4.5,motor14→18,car12→16,minibüs10→14;180s sonrası tavan. RunnerMotion üretim rampası/TrafficPass eğrisi/EncounterPlan gelecekteki konum ve quiet süreleri aynı saattedir. Pause/fan süreyi büyütmez, yeni RunId resetler. S18gerçeködeme henüz yok.
- Her yeni encounter puddle z'si gelecekteki oyuncu integralidir; araçStartZ aynı sürede alacağı integralden seçilir. Puddle giriş zamanı pass.TimeAtPosition ile çözülür, lineer enterpolasyonu ivmeli araçlara geri getirme. Üretim su hızı8m/s; eski4m/s uzak şerit otomatik kaçışını geri getirir. Ham hasar/menzil aynı; etkilenen şeritte savunmasız kalınca isabet vardır, güvenli şeritte0 normaldir.
- RunLoop/Player source useSpeedRamp=true,allowLongitudinalInput=false; TrafficRootsource rampa açık/finitepreviewkapalı; SplashWorldwaveSpeed8. Legacyvarsayılanfalse/4 ve eski pureoffset helper yalnız izolasyon/regresyon içindir. RuntimegirdiSwipeMode,UI/RunControls ve UI/SwipeInput kaynakları kullanılmalı. ModeliVisualRootaltından değiştir; fizik/anchor/kimlik/yolucunu değiştirme.
- RunInputRouter.CancelSwipeInput hareket pointer'ı+pendinglane'i temizler, şemsiye kanalını korur. TouchSwipe OnDisable/OnCancel bunu kullanır; sadece pointerı silmek sonraki kare eski hareket P2'sini geri getirir. Genel inputreset de pendinglane'i iptal eder. Tekgesture ikinci hareket vermez; taze swipe gerekir.
- Şemsiyede100×.05=4.99999999999999 sınırı1e-9toleranslaUsed5'e sabitlenir veCooldown başlar. Bu bir extraFrame koruma uzatması değil yuvarlama düzeltmesidir; oran/süre/cooldown formülü değişmez.
- Son231Edit+46Play,önceki202+42dahil;5253.75m/20origin/125tamamlananolayınhepsihizalı/141su;20miniisabetH40,korumasız/doğru/yanlış10/3/10.4PCoranı gerçekCanvasgesture/raycast ve öncekiNativeHUD/loss/reset/model/UM5s kontrolü geçti.876meta0/0,missing0;Playdurmuş,tick/backgroundkapalı. Fizikseltelefon/Android/release/FPS/S23denge ve finalsanat açık; commit/push yok.
'''
p.write_text(s,encoding='utf-8')
prod=root/'ArtSource/Production';p=prod/'STATUS.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['next']='S11 PC complete: aligned every puddle with analytic speed ramps, swipe-only movement and lower-right umbrella.231 Edit+46 Play; next S12 rain/drying. Temporary art unchanged; physical phone/Android/release and final art remain open.';write(p,j)
p=prod/'DEVAM.md';s=p.read_text(encoding='utf-8-sig');
if not s.startswith('# Güncel yön: S12'):
    p.write_text('# Güncel yön: S12\n\nS11 PC tamamlandı: sağ/sol swipe, controller/ileri-geri yok, şemsiye sağ altta; aktif zaman hız rampası ve her su/araç/karakter hizası düzeltildi.231 Edit+46 Play,5253.75m/125hizalıtamamlananolay,10/3/10savunma ve önceki native mekanikler geçti. Sıradaki S12 yağmur/kuruma. Geçici sanat ve VisualRoot sözleşmesi korunur; PROJE_PLANI.md ve docs/evidence/S11_HIZ_SWIPE.md güncel kayıttır. Aşağıdaki eski kontrol/sabit hız notları tarihseldir.\n\n'+s,encoding='utf-8')
p=root/'docs/plans/S11_HIZ_SWIPE.md';s=p.read_text(encoding='utf-8-sig').replace('- [ ]','- [x]');
if 'Sonuç: DONE_PC' not in s:s+='\nSonuç: DONE_PC 2026-11-23.231Edit+46Play; her tamamlanan karşılaşma hizalı,5.253m/20origin,4PCoranı ve önceki nativekontroller. Reviewer swipe-disable P2 ve ek UM5sfloat sınırı RED→GREEN kapandı. KaynakScan876dosya0/0,console1156sonrasıyenierror/warn0. Sonraki S12.\n'
p.write_text(s,encoding='utf-8')
for name,note in [('docs/REFERANS_ANALIZI.md','S11 güncellemesi: Kullanıcı kontrolü swipe + sağ alt şemsiye olarak değiştirdi; ileri/geri/controller kaldırıldı. Kapalı referans oyunlarla ilgili gözlem/çıkarım/bilinmeyen sınırı değişmez. Üretim algoritmasının son hız integrali ve8m/s su hizalama uyarlaması docs/evidence/S11_HIZ_SWIPE.md içinde; eski kontrol önerileri tarihsel araştırma notudur.'),('docs/GORSEL_MODEL_URETIM_REHBERI.md','S11 güncel UI: hareket controllerı aktif oyundan kaldırıldı; sağ/sol swipe görünmez tam ekran gesture alanıdır. Şemsiye barı sağ alttadır. Eski controller çizimleri arşivdir; mevcut karakter/araç/yol modellerinin VisualRoot ayrımı korunur.')]:
    p=root/name;s=p.read_text(encoding='utf-8-sig');marker='> '+note+'\n\n';
    if marker not in s:
        pos=s.find('\n')+1;s=s[:pos]+'\n'+marker+s[pos:];p.write_text(s,encoding='utf-8')
for name in ['PROJE_PLANI.md','AGENTS.md','docs/evidence/S11_HIZ_SWIPE.md']:
    p=root/name;s=p.read_text(encoding='utf-8');p.write_text(re.sub(r'^-(?=\d)','- ',s,flags=re.M),encoding='utf-8')
print('S11 verified:231 Edit+46 Play; records updated; next S12.')
