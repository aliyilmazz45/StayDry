"""Advance S14 only when the saved Unity test and scene evidence agrees."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
ev=root/'docs/evidence/S14'
def read(name): return json.loads((ev/name).read_text(encoding='utf-8-sig'))
def write(path,j): path.write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
edit=[json.loads(x) for x in (ev/'edit-final.json').read_text(encoding='utf-8-sig').splitlines() if x.strip()]
play=read('play-final.json');native=read('native-final.json');scene=read('scene-final.json');meta=read('meta-final.json');console=read('console-final.json');run=read('long-run-final.json');defense=read('defense-boosted.json');umbrella=read('umbrella-five-seconds.json')
layouts=[read(f'prep-{w}x{h}.json') for w,h in [(540,960),(360,800),(320,960),(960,540)]]
controls=[read(f'controls-{w}x{h}.json') for w,h in [(540,960),(360,800),(320,960),(960,540)]]
assert len(edit)==263 and all(x['status']=='Passed' for x in edit)
assert play['summary']['passed']==66 and play['summary']['failed']==0
assert native['allMask']==31 and native['noConsumption'] and native['zeroStockRejected'] and native['keyboardPauseGuard'] and native['sameRunCancel'] and native['appearanceUnchanged']
assert abs(defense['applied']-2)<1e-6 and abs(defense['rain']-3)<1e-6 and abs(defense['health']-195)<1e-6
assert umbrella['hold']==5 and abs(umbrella['cooldown']-3.6)<1e-6 and umbrella['health']==170 and umbrella['stock']==3
assert run['gold']==210 and run['completed']==125 and run['uniquePuddles']==141 and run['missingExposure']==0
prior=json.loads((root/'docs/evidence/S13/long-run-final.json').read_text(encoding='utf-8-sig'));assert run['events']==prior['events']
assert all(x['cardInsideSafeArea'] and x['allTextFits'] and x['blocksGameInput'] and x['minimumTextPixels']>=10 for x in layouts)
assert all(x['twoFingers'] and x['oneStepPerGesture'] and x['bottomRight'] and not x['joystickActive'] for x in controls)
assert scene['prepLinks'] and scene['prepBridge'] and scene['boostOwners']==1 and scene['prepCanvasOrder']==60
assert not scene['playing'] and not scene['dirty'] and scene['missingScripts']==0 and scene['coinPoolChildren']==0
assert meta['error_count']==meta['warning_count']==0
assert not console['entries'] and console['groundTruth']['consoleErrors']==console['groundTruth']['consoleWarnings']==0
assert not read('auto-tick-off.json')['enabled'] and not read('background-off.json')['runInBackground']
summary=dict(task='S14',status='DONE_PC',date='2026-11-23',next='S15',editMode=dict(passed=263,failed=0),playMode=play['summary'],previousS02S13RegressionIncluded=True,native=native,boostedDefense=defense,umbrella=umbrella,
    longRun={k:v for k,v in run.items() if k!='events'},sameTrafficPlansAsS13=True,layouts=layouts,controls=controls,scene=scene,meta=meta,
    console=dict(cursor=console['cursor'],finalNewErrors=0,finalNewWarnings=0,groundTruth=console['groundTruth'],retainedCounts=console['counts'],note='Three compiler warnings from RED-only scaffolds resolved in implementation; history retained, no explicit console clear'),
    review=dict(importantFindings=1,resolved=1,remaining=0,readOnlyRechecked=True,regression='PauseShortcutCannotResumeWorldBehindPreparation: RED Running, final GREEN Paused',minorResolved='Global Enter ignored while preparation is open; standard focused UI submit retained'),
    editor=dict(playing=False,autoTick=False,runInBackground=False,width=540,height=960),commitPush=False,
    limits=['S14 preview does not consume stock at start; S15 adds entry and atomic active-start debit','Stock is runtime only; persistence S16/store S17/paid revive S18 remain pending','No physical phone/Android/release/FPS verification; temporary art unchanged'])
write(ev/'VERIFICATION_SUMMARY.json',summary)
(ev/'REVIEW.md').write_text('''# S14 bağımsız salt okunur inceleme

Bir P2: hazırlık açıkken RunnerKeyboardInput.TogglePause aktif dünyayı menünün arkasında sürdürebiliyordu. Ek regresyon önce Running gördü (`pause-red.json`). Menü açıkken TogglePause erken dönüşü eklendi; final66Play içinde Paused ve0aktif saat doğrulandı.

Küçük PC klavye notu da kapatıldı: hazırlık açıkken global Enter bastırılır, odaklı UI düğmesinin standart Submit işlemiyle çakışmaz. Reviewer iki dar düzeltmeyi tekrar okuyup ek önemli bulgu olmadığını bildirdi. Snapshot/RunStarted sırası,stok0/deseçim,sameRunbonus,UIveS15sınırı uygun bulundu. Reviewer dosya değiştirmedi veya Unity çalıştırmadı; ana ajan gerçek yürütme kanıtını kaydetti.
''',encoding='utf-8')
(root/'docs/evidence/S14_BOOST_SECIMI.md').write_text('''# S14 — boost seçimi ve başlangıç değerleri

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki görev S15.

Artık oyun hazırlık ekranıyla açılır. Beş boost ayrı seçilir: yağmurluk +50 can, çizme +30 can, şapka +20 can, şemsiye yan koruması %70→%80 ve bekleme süresi %20 kısa. Her türden en fazla bir seçim vardır. Stok0 olan ürün seçilemez; boostsuz koşu ücretsizdir. Stok, seçili etkiler ve başlangıç özeti görünür. Yeni koşuda eski yükleme otomatik işaretlenmez. Görünüm modeli bu seçimlerle değişmez.

**Bu aşamanın sınırı:** her türde3 deneme stoğu vardır. S14 seçim/iptal ve test başlangıcı stok düşürmez. Gerçek giriş ve aktif başlangıçta tek RunId ile atomik tüketim S15'te eklenecek; kalıcı stok S16,mağaza S17'dir. S14 tüketim tamamlandı diye sunulmaz.

## Uygulama

BoostInventory stok verisini, BoostSelection anlık seçimi, immutable RunLoadout koşunun sayısal kopyasını tutar. Başlangıç snapshot'ı RunStarted öncesinde kurulur. Mevcut tek RunHealthController başlangıç kapasitesini; UmbrellaController yan koruma/bekleme azaltmasını reset sırasında okur. Seçimin veya stoğun sonradan değişmesi aktif snapshot'ı değiştirmez. Aynı koşuda health disable/enable bonusu yeniden doldurmaz. Legacy QA başlangıçları snapshot'ı temizleyerek Inspector tuning'ini korur.

RunBoostRoot ve UI/BoostPreparation kaynak prefabları RunLoop'a bağlandı. uGUI kartı safeArea içine ölçeklenir, overlay oyun kontrollerini bloke eder. Hazırlık sırasında dünya Ready/Paused'dır; mesafe,tehlike,yağmur ve altın ilerlemez. Mevcut HUD yeniden koş düğmesi ve PC köprüsü hazırlığa yönlendirildi. İptal eski koşu kimliği/canı ile geri döner; yeni koşu gerçekten başlatılana kadar seçili etkiler uygulanmaz. Space menünün arkasındaki dünyayı açamaz. Global Enter menüde bastırılarak standart odaklı düğme Submit davranışı korunur.

## Doğrulama

-11 yeni saf test önce11 RED sonra11 GREEN; testlerden biri32 yükleme kombinasyonunun tamamını karşılaştırır.6 runtime test önce6 RED sonra6 GREEN. Space/menü regresyonu da RED→GREEN. Son tam takım263EditMode+66PlayMode,önceki252+59dahil,0başarısız.
- Gerçek RunLoop ve gerçek Button pointer handler'ları: stok0 seçim/başlangıç reddi,stok sonradan0olunca seçimi kaldırabilme,tam set200can/%80koruma,çift başlangıç reddi,nocharge,iptalleaynıRun,health180'de reenablingile200'e geri dolmama,sonraki boostsuz100can ve otomatik reseçim olmaması geçti. Karakter görseli aynı nesne kaldı. Hazırlıkta20sn ortak adım0aktif saat/0altın verdi.
- Gerçek üretilen ilk minibüs/uzak şerit ve sağ alt bar: tam sette2sıçrama+3yağmur=5ham kayıp,H200→195. Beş saniye yan açıklık30ham yağmur,H200→170;zorunlu üst dönüş ve3,6sn cooldown doğrulandı. Tutuş limiti5sn ve şerit hızı değişmedi.
-540×960,360×800,320×960,960×540 PC oranlarında kart/metinler safeArea içinde sığdı;en küçük etkin font sırasıyla18/12,32/10,85/12,9px. Menü oyunun bar/swipe raycast'ini engeller; kapanınca mevcut iki pointer/tekgesture/tekşerit/staledrag/ilerigeriret kontrolleri tekrar geçti. `BoostPreparation.png` tam seçim önizlemesini gösterir; arkadaki mevcut koşu100can iken sonraki başlangıç özeti200 olabilir,bu seçim henüz uygulanmadığı içindir.
- Önceki native uzun koşu tekrar:24.000×.05s/1200aktif sn/5253,75m/20origin/210altın/ençok7coin/125tamamlanan hizalıolay/141su/6525sakinörnek.126trafik planı S13ile birebir aynı. Bu kusursuz bot/sabit ortak adım kanıtıdır;20dakika duvarsaati,FPS veya insan denge verisi değildir.
-918dosya meta/script0hata/uyarı,missingScript0;tekboost/clock/health/traffic/director/coin,source/sahne/UIveklavyebağları doğru. Final console1469sonrası yenierror/warn0 ve anlık0/0; REDiskeletlerinin3kullanılmayanalan/olayuyarısı finalde çözüldü. Eski21error/28warn geçmişi silinmedi.
-Bağımsız inceleme P2Spacekorumasını ve Enter düzeltmesini tekrar okudu,açık önemli bulgu0. Bir ekran probe'u overlay'ın açıldığı aynı karede raycast beklediği için başarısız oldu; ayrı açılış/render karesinden sonra dört oran tekrar geçti. Tanı dosyasında doğru sıra PreparationOverlay→UmbrellaBar→SwipeArea görüldü. İlk script yenilemesinde odaksız editör bağlantısı gelmedi; Unity penceresi öne alındı ve final sonuçlar gerçek editörden okundu. Bunlar başarı sayılmadan düzeltildi.

## Devam

RunLoop kayıtlı/Play durmuş,540×960;autoTick/backgroundkapalı. Commit/push yok. S15 giriş/tek tüketim,S16kayıt,S18gerçekdevam,telefon/Android/release ve S19/S20finalsanat açıktır. Sonraki S15: kapıdan çıkış/şemsiye açılışı/kontrol devri ve gerçek aktif başlangıçta seçili stokların tek işlemle düşmesi.
''',encoding='utf-8')
p=root/'PROJE_PLANI.md';s=p.read_text(encoding='utf-8-sig').replace('active_task: S14','active_task: S15').replace('next_task: S14','next_task: S15').replace('last_completed_task: S13','last_completed_task: S14').replace('S02-S13 dosyalari yerelde','S02-S14 dosyalari yerelde')
session='S14 PC tamamlandı:5boost/3denemestoğu/tekseçim/0stokreti,100–200can ve70–80%koruma/20%kısabekleme immutableRunLoadout,HazırlıkuGUI.263Edit+66Play(önceki252+59dahil),32kombinasyon/nativebuton/nocharge/iptal/reset/reeanble. Boostluminibüs2+3=5,H195;5syanH170/cooldown3.6.4oranmenüblokaj+ikiPointer;5253.75m/210altın/126planS13aynı.918meta0/0,missing0;Playdurmuş,tick/backgroundkapalı. S15giriş/atomiktüketimhenüzyok;sonrakiS15. Telefon/Android/kayıt/finalsanat açık.'
s='\n'.join('last_session_summary: '+session if line.startswith('last_session_summary:') else line for line in s.splitlines())+'\n'
s=s.replace('| S14 | Tek koşuluk boost envanteri ve başlangıç seçim ekranı | IN_PROGRESS | docs/plans/S14_BOOST_SECIMI.md |','| S14 | Tek koşuluk boost envanteri ve başlangıç seçim ekranı | DONE | docs/evidence/S14_BOOST_SECIMI.md;263Edit+66Play,32kombinasyon/0stok/native200/4oran,918meta0/0;S15tüketimbekliyor |')
s+='''
### 23 Kasım 2026 — S14 boost seçimi tamamlandı

- Beş türde3deneme stoğu;her türden bir seçim/stok0reti/boostsuzücretsiz,100–200başlangıçcanı,70→80%yan koruma/20%kısabekleme. BoostInventory/BoostSelection/immutableRunLoadout ayrıldı;görünüm modeli değişmedi. Snapshot RunStartedöncesi kurulur;Health/UMtek sahipleri reset'te okur. AynıRunreenablebonusyenidenvermez;legacyQAbaşlangıcı snapshot'ı temizler.
- RunBoostRoot/UIBoostPreparation source ve sahnebağları;stok/etki/özet/Kullan/Temizle/Başla/Vazgeç uGUI. MevcutHUDrestart/klavyeköprüsü hazırlığa yönlendi,autoStartfalse. MenüReady/Paused,girdi resetli;iptal aynıRun'a döner,yeniRunöncekiseçimiotomatikalmaz. S14seçim ve testbaşlangıcı tüketmez;S15gerçekgiriş/aktifbaşlangıç tekRunId atomik stokdüşümü hâlâbekler. S16kalıcılık/S17mağaza/S18gerçekdevam eklenmedi.
-11saf(32kombinasyondahil)+6runtimeRED→GREEN;SpaceilemenüarkasındaRunningP2ekregresyonRED→GREEN,TogglePausekoruması ve globalEnter/UIsubmitçakışmasıdüzeltildi. Reviewer tekrarokudu,açıkönemlibulgu0. Son263Edit+66Play,önceki252+59dahil geçti. Nativegerçekbuton0stok/staledeseçim/200/nocharge/çiftstart/iptal/180reenable/sonrakibase100/samevisual doğrulandı.
- Üretilenminibüsuzakşerit/gerçeksağbar:boostludoğruyan2sıçrama+3yağmur=5,H200→195;5syan30yağmur/H170,forcedend/cooldown3.6.4PCoranında menü/metinsığma/safeArea/oyuninputblokajıvekapandıktanikiPointer/swipe/sağbar tekrar geçti. Önceki5253.75m/210altın/20origin/125hizalıolay/141su/6525sakinörnek korundu;126planS13aynı,tehlikeRNGdeğişmedi.
-918meta0/0,missing0,tekboost/clock/health/traffic/director/coin;source/sahneklavyebağları doğru. Finalconsole1469sonrasıyenierror/warn0,eskikayıtlarsilinmedi;REDiskelet3uyarıfinaldeçözüldü. İlkEditorreloadodaksızbağlantıCUAöneasınarakgeri geldi;finaltestlergerçekeditördenokundu. MenüaçıldığıaynıkareQA-raycastbeklentisi ayrıaçılış/renderkaresisonrası4oranda geçti. Kayıtlı/Playdurmuş/540x960/tickbackgroundkapalı;commitpushyok.
- Kanıt docs/evidence/S14_BOOST_SECIMI.md ve S14/VERIFICATION_SUMMARY.json,BoostPreparation.png. S14PCDONE,sonrakiS15girişvetüketim. Telefon/Android/release/insandenge/finalsanat açık.
''';p.write_text(s,encoding='utf-8')
p=root/'denge-ayarlari.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['version']='s14-pc-boost-preparation-2026-11-23';j['status']='S14 PC complete: five-type selection/runtime stock and immutable100-200capacity/70-80%side protection/20%cooldown snapshot;263Edit+66Play,next S15 entry/atomic debit. S14 preview does not consume stock;phone/persistence/final art open.'
j['proposedTuning']['boostPreparation']=dict(starterStockPerType=3,maximumSelectedPerType=1,baseCapacity=100,fullGearCapacity=200,umbrellaBaseProtection=.7,umbrellaSelectedProtection=.8,selectedCooldownReduction=.2,selectionSpendsStock=False,s14StartSpendsStock=False,activeStartConsumptionTask='S15',persistenceTask='S16',automaticallyReselectPreviousRun=False,appearanceChangesStats=False,blocksGameplayInputWhileOpen=True,sourcePrefab='Assets/StayDry/Prefabs/UI/BoostPreparation.prefab',status='S14 PC verified; entry/atomic active-start consumption remains S15')
write(p,j)
p=root/'AGENTS.md';s=p.read_text(encoding='utf-8-sig');s+='''
## S14 sonrası güncel devam

- S14PCDONE;sıradakiS15giriş/aktifbaşlangıçstok tüketimi. PROJE_PLANI.md ve docs/evidence/S14_BOOST_SECIMI.md esas. MevcutBoostPreparation/RunBoostRoot/klavyeköprüsü/snapshot/Health/UM bağlarını kullan;sanat/swipe/sağbarıyenidenüretme.
-5tür/3denemestoğu/tekseçim/0stokret/ücretsizboostsuzhazır. Gear+50/+30/+20=100–200;şemsiye70→80%/20%kısabekleme/5slimitsabit. BoostSelectiongörünümdenayrıimmutableRunLoadout üretir,SessionController.RunStartedöncesindekurar;Health/UMresetokur. LegacyRestartRun/BeginRunloadoutnullileInspectorvarsayılanıkorur. RuntimebaşlangıçlarıControllerüzerindenyönlendir;Session.RestartRun'ıdoğrudançeviripsnapshot'ıbypassetme.
-S14StartSelectedhenüzstokazaltmazveCompleteEntry'yihemençağırır.BunuS15'tegerçekgiriş/kontrol devri ve aktifbaşlangıçta tekRunId atomik tüketimle değiştir. Seçim/iptal/çifttıklamagirişteharcamamalı,yalnızaktifbaşlangıçtatekkez;FanaynıRunyenidenboostharcamaz. Başlagizlicealışverişyapmaz. KalıcılıkS16/mağazaS17/devamS18ayrı.
-HazırlıkReady/Pausedveoverlay60girdiyiblokeeder;SpaceTogglePause açıkmenüdeerkendöner/globalEnterUIsubmitileçakışmaz. İptal eskiRun/can/altına döner;yenihazırlıkseçimleri temizdir. SameRunhealthreenable200bonusu yenidenvermez;görünümnesnesideğişmez.
-Son263Edit+66Play,önceki252+59dahil;32kombinasyon/native0stok/200/iptal/nocharge/çiftstart/180reenable/sonrakibase100geçti. Boostludoğrubarminibüs2+3=5/H195;5syanH170/cooldown3.6.4PCoranımenüblokajı/sonra2pointerkorundu.5253.75m/210altın/125hizalıolay/141su/126planS13aynı.
-918meta0/0,missing0;Playdurmuş,tick/backgroundkapalı,540x960. Consolefinal0/0,REDuyarılarıçözüldü/geçmişsilinmedi. Telefon/Android/release/kayıt/insandenge/finalsanat açık;commitpushyok.
''';p.write_text(s,encoding='utf-8')
p=root/'ArtSource/Production/STATUS.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['next']='S14 PC boost preparation complete:263Edit+66Play,immutable100-200capacity/80%protection/20%cooldown,existing visuals unchanged;next S15 entry/atomic stock consumption. S14 preview starts do not debit. Phone/persistence/final art remain open.';write(p,j)
p=root/'ArtSource/Production/DEVAM.md';p.write_text('# Güncel yön: S15\n\nS14 PC boost seçimi/stok kontrolü tamamlandı:263Edit+66Play,32kombinasyon/0stok/100–200can/şemsiye80%ve20%kısabekleme,4PCoranı. Mevcutgörünüm değişmedi;istatistikler immutable snapshot ile ayrıdır. SonrakiS15giriş/aktifbaşlangıçtaatomiktüketim;S14henüzstokdüşürmez. PROJE_PLANI.md ve docs/evidence/S14_BOOST_SECIMI.md güncelkaynak;telefon/Android/kayıt/finalsanat açık. Aşağıdaki notlar tarihseldir.\n\n'+p.read_text(encoding='utf-8-sig'),encoding='utf-8')
p=root/'docs/plans/S14_BOOST_SECIMI.md';s=p.read_text(encoding='utf-8-sig').replace('- [ ]','- [x]');s+='\nTamamlandı:263Edit+66Play,32kombinasyon/nativegerçekbuton/4oran/918meta0/0. Ek rulings: açıkhazırlıkSpaceileResumeedilemez;globalEnterstandartUIsubmitileçakışmaz. P2regresyonRED→GREENvebağımsıztekrarokumakapandı. Kanıt S14_BOOST_SECIMI.md ve S14/VERIFICATION_SUMMARY.json;sonrakiS15.\n';p.write_text(s,encoding='utf-8')
print('S14 verified and recorded; next S15. No commit/push.')
