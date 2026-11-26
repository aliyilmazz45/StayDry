"""Validate S13 evidence before advancing the persistent project ledger."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
ev=root/'docs/evidence/S13'
def read(name): return json.loads((ev/name).read_text(encoding='utf-8-sig'))
def write(path,j): path.write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
edit=[json.loads(x) for x in (ev/'edit-final.json').read_text(encoding='utf-8-sig').splitlines() if x.strip()]
play=read('play-final.json');native=read('native-final.json');run=read('long-run-final.json');scene=read('scene-final.json');meta=read('meta-final.json');console=read('console-final.json')
controls=[read(f'controls-{w}x{h}.json') for w,h in [(540,960),(360,800),(320,960),(960,540)]]
hud=[read(f'hud-{w}x{h}.json') for w,h in [(540,960),(360,800),(320,960),(960,540)]]
assert len(edit)==252 and all(t['status']=='Passed' for t in edit)
assert play['summary']['passed']==59 and play['summary']['failed']==0
assert native['collected']==7 and native['duplicateRejected'] and native['visualSwap'] and native['newRunReset']
assert run['gold']==run['coinAwards']==210 and run['createdCoins']==run['maxCoins']==7 and run['claimedMask']==127
assert run['completed']==125 and run['uniquePuddles']==141 and run['quietSamples']==6525 and run['missingExposure']==0
prior=json.loads((root/'docs/evidence/S12/long-run-final.json').read_text(encoding='utf-8-sig'))
assert prior['events']==run['events']
assert all(c['twoFingers'] and c['bottomRight'] and c['oneStepPerGesture'] and not c['joystickActive'] for c in controls)
assert all(h['coinTextFits'] and h['resultTextFits'] and h['nonBlocking'] for h in hud)
assert scene['coinLinks'] and scene['coinHud'] and scene['coinVisual'] and scene['coinOwners']==1 and scene['coinPoolChildren']==0
assert not scene['playing'] and not scene['dirty'] and scene['missingScripts']==0
assert meta['error_count']==meta['warning_count']==0 and not console['entries']
assert console['groundTruth']['consoleErrors']==console['groundTruth']['consoleWarnings']==0
assert not read('auto-tick-off.json')['enabled'] and not read('background-off.json')['runInBackground']
summary=dict(task='S13',status='DONE_PC',date='2026-11-23',next='S14',editMode=dict(passed=252,failed=0),playMode=play['summary'],previousS02S12RegressionIncluded=True,native=native,
    longRun={k:v for k,v in run.items() if k!='events'},sameTrafficPlansAsS12=True,controls=controls,hud=hud,scene=scene,meta=meta,
    console=dict(cursor=console['cursor'],finalNewErrors=0,finalNewWarnings=0,groundTruth=console['groundTruth'],retainedCounts=console['counts'],developmentNotes='Two compiler warnings in RED-only scaffold (unused event/seed) resolved in implementation; history retained, no explicit console clear.'),
    review=dict(importantFindings=1,resolved=1,remaining=0,readOnlyRechecked=True,regression='FirstEnableMidSequenceCannotCatchUpMissedCoins: RED argument exception; GREEN in final59',minorResolved='Initial pooled world pose before activation'),
    editor=dict(playing=False,autoTick=False,runInBackground=False,width=540,height=960),commitPush=False,
    limits=['Runtime run wallet only; persistence S16 and spending/store later','Initial7 +7 per quiet line is provisional economy;210gold/1200active seconds is perfect-bot evidence, not human retention data','No physical phone/Android/release/FPS verification','Existing temporary art retained; final art still open'])
write(ev/'VERIFICATION_SUMMARY.json',summary)
(ev/'REVIEW.md').write_text('''# S13 bağımsız salt okunur inceleme

Bir P2 bulundu/doğrulandı: ilk kez3. saniyede açılan altın üreticisi geçmiş slot zamanlarını sıfır süreye sıkıştırıyor, aynı konum doğrulamasında hata veriyordu. FirstEnableMidSequenceCannotCatchUpMissedCoins önce hata verdi (`gap-red.json`). İşaretli hız integraliyle geçmiş konum hesaplanıyor; geçmiş slot yeniden oluşturulmuyor. Test son59Play içinde geçti. Reviewer değişikliği tekrar okuyup ek önemli bulgu olmadığını bildirdi.

Küçük havuz sırası düzeltmesi: konum artık SetActive(true) öncesinde atanıyor. Kimlik/bit defteri, RNG ayrımı, sakin pencere, origin ve sağlık sonrası kazanım sırası uygun bulundu. Reviewer Unity komutu çalıştırmadı; ana ajan yürütme kanıtını kaydetti.
''',encoding='utf-8')
(root/'docs/evidence/S13_ALTIN_CUZDAN.md').write_text('''# S13 — altın toplama ve koşu cüzdanı

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki S14 boost seçimi.

Altınlar artık koşuda toplanıyor; HUD ve kayıp/sonuç ekranı koşu bakiyesini gösteriyor. Mesafe skoru ayrı kalır. Her altın1 birim kazandırır. İlk güvenli2–4,7 aktif saniyede7 altın, sonraki sakin pencerelerde başlangıçtan1,5–4,2 saniye sonra7 altın yerleşir. Tek şeritli çizgi, iki şerit geçişi için pay bırakır; aktif suya girmeyi gerektirmez. Bu ilk ayardır; nihai ekonomi S23 ölçümüyle değerlendirilir. Kalıcı kayıt S16,stok S14–S15,mağaza/harcama sonraki görevlerdir.

## Uygulama

`RunCoinWallet` koşu kimliği+artan dizi kimliği+0..6 slot ile tek kazanım sağlar. Mevcut dizinin7 bitlik defteri ve son dizi kimliği tutulur; eski dizi/koşu ve tekrar çağrı reddedilir. Bellek koşu süresiyle büyümez. Aynı koşuda disable/reenable bakiyeyi korur; yeni koşu sıfırlar. Fan ve duraklama altın üretmez, mevcut bakiye korunur.

`CoinSequence` şeridi ayrı73191seed/hash ile seçer. Tehlike RNG'sini/UnityRandom'ı tüketmez, Director.IsQuiet mutasyonunu çağırmaz; yalnız mevcut QuietStart/QuietEnd değerlerini okur. Altın konumu aynı oyuncu hız integralinden hesaplanır. Gerçek süpürülmüş x/z teması tünellemeyi önler; origin kayması mutlak konumu değiştirmez. Toplama CompletedStep'te sağlık çözümünden sonra yalnız Running durumunda yapılır. O karede kayıp oluşmuşsa yeni kredi yoktur. Önceden görünmeyen altın ilk yaratıldığı karede geçmiş hareketle toplanmaz; atlanmış geçmiş slotlar yeniden üretilmez.

Yeni CoinPickup davranış kökü ve VisualSlot/VisualRoot, mevcut IT01_Coin sanatını kullanır. Görsel değiştirmek mantıksal kimliği/teması değiştirmez. RunCoinRoot mevcut saat/oyuncu/üreticiye bağlıdır. Havuz kapak14, bu koşuda en çok7 nesne oluşturuldu. Pose etkinleştirmeden önce atanır. Kaynak HealthHud prefabına raycast almayan ALTIN satırı eklendi; sonuç gövdesi üçüncü satır için86px yüksekliğe açıldı. Swipe/sağ alt bar/diğer HUD ve mevcut modeller korundu.

## Kanıt

-12 yeni saf test önce12 RED sonra12 GREEN.5 ilk runtime test önce5 RED sonra5 GREEN. Geç açılış için ek regresyon da RED→GREEN; son tam takım252EditMode+59PlayMode,önceki240+53dahil,0başarısız.
- Gerçek RunLoop:7 altın/tek kazanım; duble kimlik reddi; ALTIN7; kayıp/sonuçta7; aynı koşuda kapatma/açma ve pause bakiyeyi korur; kaçırılmış yeniRun resetler. Görsel swap aynı davranış kökü/kimliği korudu. `native-final.json` ve `CoinsInRun.png` (3toplanmış/4aktif) kanıttır.
-24.000×.05s ortak adım/1200aktif sn/5253,75m/20origin:210 altın,210 gerçek kredi,aktif/oluşturulan altın en çok7,bitmask127. Kredi anları ilk güvenli giriş veya gerçekten0araç/0dalgalı sakin aralık içinde kaldı. Bu1200s sanal aktif zamanlı kusursuz bot verisidir; insan kazancı veya20dakika duvarsaati/FPS ölçümü değildir.
-126 trafik planı S12ile birebir aynı; tamamlanan125olay/141benzersizsu,6525boşsakinörnek,240zemin kontrolü ve önceki havuz sınırları korundu.208ayrık şerit isteği,20minibüs teması,60yağmur/120kuruma veH100; altın uğruna zorunlu ek hasar oluşmadı.
-540×960,360×800,320×960,960×540 PC oranlarında ALTIN/sonuç metni safeArea içinde ve sığıyor; yeni satır raycast almıyor. Mevcut swipe/sağbar ayrı811/812pointer,tekgesture/tekşerit,staledrag/ilerigeri reddi tekrar geçti. Sonuç3satırın tercih yüksekliği71px,alan86px. `CoinsInResults.png` gerçek0can/%100ıslak ve210altın gösterir; görüntü için kayıp sağlık yazıcısından QAhasarıyla tetiklendi, botun doğal kaybı değildir.
-899dosya meta/script0hata/uyarı,missingScript0; tekcoin/clock/health/traffic/director,source/sahne/UIbağları doğru. Sahne kayıtlı,çocukruntimepool0. Son consolecursor1374sonrası yenierror/warn0,anlıkconsole0/0; REDiskeletindeki iki kullanılmayanalan/olay derleyici uyarısı finalde çözüldü,eski21error/25warn geçmişi silinmedi.
-Bağımsız incelemenin P2geçaçılış hesabı düzeltildi ve tekrar okundu; açık önemli bulgu0. Bir UIprobe kayıp overlay'ı açıkken bar raycast'i bekledi ve başarısız oldu; QAbaşlangıcı yeniRun'a alınarak dört oranda tekrar geçti. Bu hata başarılı test gibi sayılmadı. Bazı domainreload çağrıları geçici bağlantıyok/running döndü; final tamamlanmış sonuçlar okundu.

## Devam

RunLoop kayıtlı/Play durmuş,540×960;autoTick/backgroundkapalı. Commit/push yok. Telefon/Android/release ve S19/S20finalsanat açık. Bellekteki koşu bakiyesi uygulama kapanınca henüz kaydedilmez; S16bunu uygulayacak. Sonraki S14: beş boost türü,seçim,stok0 ve100–200başlangıç kapasitesi; seçim sırasında tüketim yapılmayacak.
''',encoding='utf-8')
p=root/'PROJE_PLANI.md';s=p.read_text(encoding='utf-8-sig').replace('active_task: S13','active_task: S14').replace('next_task: S13','next_task: S14').replace('last_completed_task: S12','last_completed_task: S13').replace('S02-S12 dosyalari yerelde','S02-S13 dosyalari yerelde')
session='S13 PC tamamlandı:7li güvenli altın çizgileri,ayrı ödülhash/tehlikeRNGdeğişmez,bounded7bit tek-kredi defteri,koşu cüzdanı/HUD/sonuç.252Edit+59Play(önceki240+53dahil);native7tek/duble-ret/pause/reenable/reset/swap.5253.75m/210altın/ençok7coin/20origin/125hizalıolay/141su;126planS12aynı.4PCoranıHUDmetin veikiPointergeçti;899meta0/0,missing0;Playdurmuş,tick/backgroundkapalı. GeçaçılışP2RED→GREEN;sonrakiS14boostseçimi. S16kalıcılık,telefon/Android/finalsanat açık.'
s='\n'.join('last_session_summary: '+session if line.startswith('last_session_summary:') else line for line in s.splitlines())+'\n'
s=s.replace('| S13 | Altın toplama ve çalışma anı cüzdanı | IN_PROGRESS | docs/plans/S13_ALTIN_CUZDAN.md |','| S13 | Altın toplama ve çalışma anı cüzdanı | DONE | docs/evidence/S13_ALTIN_CUZDAN.md;252Edit+59Play,7tek-kredi,5253.75m/210altın/ençok7nesne,4oran,899meta0/0 |')
s+='''
### 23 Kasım 2026 — S13 altın ve koşu cüzdanı tamamlandı

- İlk güvenli giriş2–4.7sn ve sakin pencere+1.5–4.2sn içinde7li tekşerit altın dizisi.1altın=1birim;ilk ekonomi önerisidir,S23nihai onayı değil. Ayrı73191ödül hash'i/yalnızQuietStart-End okuma,tehlike RNG'sine dokunmaz. Runner hız integraline bağlı mutlak z ve sweptx/z temas kullanılır. Görünmeden geçmişe para/catchup yok; sağlık çözüldükten sonra yalnız Running'de kredi.
- RunCoinWallet koşu+dizi+slot kimlik defteri yalnız mevcut7bitmask/sonsequence tutar. Aynı/eskikimlik ikinci para vermez,eskiRunret,bounded bellek;aynıRunreenablepara korunur/yeniRunresetler. Kalıcıdosya S16,stok/harcama/gerçeködeme eklenmedi. CoinPickup/RunCoinRoot source ve mevcutIT01_Coin sanatı VisualRoot ayrımıyla RunLoop'a bağlandı;model değişimi teması/kimliği değiştirmez. HUD ALTINsatırı/sonuçbakiyesi/raycastfalse ve86pxsonuçgövdesi eklendi.
-12saf+5runtime RED→GREEN;geçaçılışta geçmişz'ninclampnedeniyleaynılaşmasıP2ekregresyonRED→GREEN. İşaretliintegral/yalnızgelecekslot oluşturma veSetActiveöncesipoz düzeltildi. Reviewer yeniden okudu,açık önemli bulgu0. Son252Edit+59Play,önceki240+53dahil geçti. Native7tek/duble-ret,mesafeayrımı,Hud/sonuç7,pause/sameRun/missedRun/görselswap geçti.
-1200aktif sn/5253.75m/20origin:210gerçekkredi/ençok7coin ve7bit127;ödüller güvenligiriş veya0araç/0wavesakinpencerede.126planS12ilebirebiraynı,125tamamlananhizalıolay/141su/6525sakintest ve240zemin korundu. Bu20dakika duvarsaati/FPS/insanekonomisi verisi değildir.
-4PCoranındaHUD/sonuçsığma/safeArea/noRaycast;swipe/sağbar2pointer/tekgesture/ilerigeriret tekrar geçti.899meta0/0,missing0;tekcoin/clock/health/traffic/director ve sourcebağları doğru. Finalconsole1374sonrasıyenierror/warn0;REDiskelet2derleyiciuyarısıfinaldeçözüldü,eski21/25geçmişsilinmedi. Kayıtlı/Playdurmuş/540x960/tickbackgroundkapalı;commitpushyok. Kanıt S13_ALTIN_CUZDAN.md ve S13/VERIFICATION_SUMMARY.json. S13PCDONE,sonrakiS14boostseçimi;S16kayıt/telefon/Android/finalsanat açık.
''';p.write_text(s,encoding='utf-8')
p=root/'denge-ayarlari.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['version']='s13-pc-coins-wallet-2026-11-23';j['status']='S13 PC complete: safe coin lines, idempotent bounded run wallet/HUD/results;252Edit+59Play,210gold/1200active seconds perfect bot,next S14 boosts. Runtime only; S16 persistence and phone/Android/final art open.'
j['proposedTuning']['coins']=dict(valuePerCoin=1,coinsPerLine=7,timeSpacingSeconds=.45,initialLineStartsAtActiveSeconds=2,quietLineStartsAfterQuietSeconds=1.5,lookaheadBeforeQuietSeconds=2.5,pickupAddedRadiusMeters=.35,displayHeightMeters=.9,poolCapacity=14,rewardSeed=73191,placement='Only first safe entry and existing quiet windows; read schedule without consuming hazard RNG',identity='RunId + increasing sequence + slot; one current7-bit claim ledger; retired sequences rejected',wallet='Run-only, resets on new RunId; persistence S16',status='S13 verified; initial economy proposal, S23 human measurement pending')
write(p,j)
p=root/'AGENTS.md';s=p.read_text(encoding='utf-8-sig');s+='''
## S13 sonrası güncel devam

- S13PCDONE;sıradakiS14boostseçimi. PROJE_PLANI.md ve docs/evidence/S13_ALTIN_CUZDAN.md esas. Mevcut swipe/sağaltbar/VisualRoot ve sanatı koru. CoinPickup/RunCoinRoot/HealthHudsourcebağlıdır.
- Altınlar ilk2–4.7aktif sn ve sakin pencere+1.5–4.2sn içinde7li çizgi. AyrırewardSeed73191hash;Director.IsQuiet çağrısıyla RNG'yi ilerletme,yalnızQuietStart/End oku. Konum oyuncu hız integralinden;geçaçılışta geçmiş zamanı0süreyeclampleme,işaretliintegral kullan. Geçmişslotları yeniden yaratma;ilk görünme karesinde geçmişsweep kredi vermez. SağlıkResolvingHealthsonrasıCompletedStep'te Runningaltın toplar.
- RunCoinWallet mevcutRun+dizi+0..6slot kimliğiyle tek kredi;bir current7bitmask/sonsequence,bounded bellek. Eski dizi/Runret,aynıRunreenablepara korunur,yeniRunreset. Fan/pausepara üretmez. S16kalıcıcüzdan,S17harcama veS18devam eklenmedi;S14seçim sırasında stokharcama yok.
- CoinPickup rootkimlik/temas modelden ayrı;VisualSlotaltından görünümüdeğiştir. HavuzTryRentkapalıdöner,pozuSetActiveöncesiatama sözleşmesini koru. UIcoinText raycastfalse;HealthHud.lossBody3satırı86pxalanda gösterir.
- Son252Edit+59Play,önceki240+53dahil;native7tek/duble-ret/HUD/sonuç/pause/reenable/newRun/swapgeçti.5253.75m/210kredi/ençok7coin/20origin/125hizalıolay/141su;126planS12aynı,ödültehlikeRNG'sinideğiştirmedi.4PCoranıHUDsığma+2pointerkontrolgeçti. Bu kusursuzbot kazancı/nihaiS23ekonomi onayı değil.
-899meta0/0,missing0;Playdurmuş,tick/backgroundkapalı,540x960. Sonconsoleyenihata/uyarı0;REDiskeletuyarılarıçözüldü/eskigeçmişsilinmedi. S16kayıt/telefon/Android/release/FPS/finalsanat açık;commitpushyok.
''';p.write_text(s,encoding='utf-8')
p=root/'ArtSource/Production/STATUS.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['next']='S13 PC coins/run-wallet complete:252Edit+59Play,7pickup pool,existing IT01_Coin VisualRoot integration;next S14 boost selection. Runtime wallet persistence S16. Temporary art/phone/Android/release remain open.';write(p,j)
p=root/'ArtSource/Production/DEVAM.md';p.write_text('# Güncel yön: S14\n\nS13 PC altın/koşu cüzdanı tamamlandı:252Edit+59Play,7li güvenli çizgiler/tek kredi/HUD ve sonuç,210altın/5253.75m/ençok7nesne. MevcutIT01_Coin modeli VisualRoot ile bağlandı;swipe/sağbar/model değiştirme sözleşmesi korundu. SıradakiS14boostseçimi;kalıcıcüzdanS16. PROJE_PLANI.md ve docs/evidence/S13_ALTIN_CUZDAN.md güncel kayıttır;telefon/Android/finalsanat açık. Aşağıdaki notlar tarihseldir.\n\n'+p.read_text(encoding='utf-8-sig'),encoding='utf-8')
p=root/'docs/plans/S13_ALTIN_CUZDAN.md';s=p.read_text(encoding='utf-8-sig').replace('- [ ]','- [x]');s+='\nTamamlandı:252Edit+59Play,native7tek-kredi/210uzunkoşu/4oran,899meta0/0. Ek rulings: geçaçılışta geçmiş zaman işaretliintegralle hesaplanır ama geçmişslot oluşturulmaz;havuzpozu etkinleştirmeden önce atanır. İncelemeP2RED→GREEN ve yeniden okuma kapandı. Kanıt docs/evidence/S13_ALTIN_CUZDAN.md;sonrakiS14.\n';p.write_text(s,encoding='utf-8')
print('S13 verified/recorded; next S14. No commit/push.')
