"""Check S15 completion evidence, then update the permanent project ledger."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
ev=root/'docs/evidence/S15'
def read(name): return json.loads((ev/name).read_text(encoding='utf-8-sig'))
def write(path,j): path.write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
edit=[json.loads(x) for x in (ev/'edit-final.json').read_text(encoding='utf-8-sig').splitlines() if x.strip()]
play=read('play-final.json');native=read('native-final.json');scene=read('scene-final.json');meta=read('meta-final.json');console=read('final-cycle-console-after.json');run=read('long-run-final.json');replay=read('long-run-replay.json')
prior=json.loads((root/'docs/evidence/S14/long-run-final.json').read_text(encoding='utf-8-sig'))
layouts=[read(f'entry-{w}x{h}.json') for w,h in [(540,960),(360,800),(320,960),(960,540)]]
controls=[read(f'controls-{w}x{h}.json') for w,h in [(540,960),(360,800),(320,960),(960,540)]]
water=[read('water-view-left.json'),read('water-view-right.json')]
assert len(edit)==278 and all(x['status']=='Passed' for x in edit)
assert play['summary']['passed']==74 and play['summary']['failed']==0
assert native['stockBefore']==3 and native['stockAfter']==2 and native['cancelNoCharge'] and native['staleStockAtomic'] and native['duplicateNoCharge']
assert native['entryClock']==native['entryScore']==native['entryDamage']==native['entryGold']==0
assert native['gestureRightCenterLeft'] and abs(native['rain']-2.4)<1e-5 and native['gestureUsed']==.4
assert run['events']==replay['events'] and run['completed']==161 and run['waves']==run['uniquePuddles']==179
assert run['completed']>prior['completed']*1.2 and run['gold']==210 and run['createdCoins']==7 and run['missingExposure']==0
assert all(l['entryVisible'] and l['textFits'] and l['activeSeconds']==0 for l in layouts)
assert all(c['twoFingers'] and c['oneStepPerGesture'] and c['bottomRight'] for c in controls)
assert all(.15<w['newCurb'][0]<.85 and .05<w['vehicle'][0]<.95 and w['fov']==74 for w in water)
assert scene['entryLinks'] and scene['entryUI'] and scene['entryOwners']==1 and scene['cameraFov']==74 and not scene['playing'] and not scene['dirty'] and scene['missingScripts']==0
assert meta['error_count']==meta['warning_count']==0
assert not [x for x in console['entries'] if x['level']!='log'] and console['groundTruth']['consoleErrors']==console['groundTruth']['consoleWarnings']==0
assert read('final-cycle-pending-entry.json')['paused'] and not read('auto-tick-off.json')['enabled'] and not read('background-off.json')['runInBackground']
def vehicle_counts(j):
 p=j['patterns'];return dict(motorcycle=p['MotorcycleLeft']+p['MotorcycleRight']+2*p['MotorcyclePair'],car=p['CarLeft']+p['CarRight'],minibus=p['MinibusLeft']+p['MinibusRight'])
before,after=vehicle_counts(prior),vehicle_counts(run)
assert all(after[k]>before[k] for k in after)
summary=dict(task='S15',status='DONE_PC',date='2026-11-23',next='S16',editMode=dict(passed=278,failed=0),playMode=play['summary'],previousS02S14RegressionIncluded=True,native=native,
    traffic=dict(version='s15-denser-v1',priorCompleted=125,completed=161,increasePercent=(161/125-1)*100,priorPlannedVehicleCounts=before,plannedVehicleCounts=after,sameNewSeedReplay=True,physicsDamageAndSafetyUnchanged=True),
    longRun={k:v for k,v in run.items() if k!='events'},water=water,layouts=layouts,controls=controls,scene=scene,meta=meta,
    rain=dict(userExplicitlyKeptCost=True,rawPerExposedSecond=6,actualGestureSideSeconds=.4,verifiedLoss=2.4),
    console=dict(finalCycleStartCursor=read('final-cycle-console-before.json')['cursor'],endCursor=console['cursor'],newErrors=0,newWarnings=0,groundTruth=console['groundTruth'],retainedCounts=console['counts'],notes='Earlier PlayStop MissingReference and RED test failures retained in evidence; fixed and fresh active-entry PlayStop rechecked. No explicit Console.Clear.'),
    review=dict(importantFindings=1,resolved=1,remaining=0,readOnlyRechecked=True,regression='StockNotificationCannotCancelBeforeActivation; deferred notification after Running',extraRuntimeFix='Destroyed visual safe on entry teardown; RED then full GREEN and clean native PlayStop'),
    editor=dict(playing=False,autoTick=False,runInBackground=False,width=540,height=960),commitPush=False,
    limits=['Entry is a temporary door/umbrella visual presentation, not final shop interior/art','Inventory and wallet persistence remains S16','No physical phone/Android/release/FPS or human balance approval','More traffic is measured for this seed/config; safety/recovery and quiet windows retained'])
write(ev/'VERIFICATION_SUMMARY.json',summary)
(ev/'REVIEW.md').write_text('''# S15 bağımsız inceleme ve son çalışma zamanı düzeltmesi

Reviewer bir P2 buldu: stok Changed bildirimi Running öncesi geldiğinde abone giriş iptal edebiliyor,stok azalıp koşu Ready kalıyordu. StockNotificationCannotCancelBeforeActivation önce RED oldu. Üretim commit'i bildirimsiz yapılıyor,Session Running geçişinden sonra bildirimi tek kez gönderiyor;commit edilmiş giriş iptal edilemiyor. Reviewer dar düzeltmeyi tekrar okudu,açık önemli bulgu yok.

Son gerçek PlayStop'ta oyuncunun Transform'u giriş sahibinden önce yok edildi ve Restore MissingReferenceException verdi. DestroyedPlayerVisualIsSafeWhenEntryOwnerDisables önce RED oldu. Her Unity referansına ayrı null kontrolü ve Phase için Bound kontrolü eklendi. Reviewer bunu da tekrar okudu. Son278Edit+74Play ve girişin ortasında freshPlayStop yenierror/warn0 ile doğrulandı. Reviewer salt okunur çalıştı;Unity yürütmelerini ana ajan yaptı.
''',encoding='utf-8')
(root/'docs/evidence/S15_GIRIS_TUKETIM.md').write_text('''# S15 — giriş, stok tüketimi ve kullanıcı düzeltmeleri

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki S16.

## Giriş ve tüketim

Başla artık doğrudan koşuyu açmaz. Mevcut kapı ve kapalı/açık şemsiye modelleriyle1,8sn kapı çıkışı→şemsiye açılışı→kontrol devri vardır. Bu geçici kapı sunumudur;tam dükkân içi veya final animasyon/sanat değildir. Yalnız VisualRoot ve şemsiye sunum pivotu hareket eder. Body/collider,kamera hedefi,skor ve aktif saat aynı yerde kalır. Girişte hasar/trafik/altın çalışmaz. Atla aynı geçişi kullanır;pausepozu korur,iptal hazırlığa döner.

BoostInventory yetkili güncelRunId veimmutablemask için tek Pending/Committed/Cancelled defteri tutar. Önce tüm seçili stoklar kontrol edilir,sonra hepsi birer azalır. Aktif başlangıçta3→2;seçim/giriş/iptalde3kalır. Aynı commit/skip/başlangıç tekrarı veyaFan ikinci harcama yapmaz. Stok giriş sırasında0olursa hiçbir başka stok düşmeden hazırlığa dönülür. Üretim yolu yalnız SessionController.CompleteEntry gate'ini kullanır. Stok bildirimi Running geçişinden sonra yayıldığı için bildirimin tetiklediği iptal yarım işlem bırakamaz. S16kalıcılık henüz yoktur.

## Şemsiye sürükleme

Kök neden: tek parmak sürüklemesi ortadan geçerken önceki SetInput(0) hareketi bitiripcooldown başlatıyordu. Artık sahipli pointer basılıyken sağ→orta→sol geçişi beklemeye girmez. İki yönde kullanılan yan süre aynı5sn bütçesinden düşer;ortada durmak bütçeyi yenilemez. Parmak bırakma veya5snforcedend beklemeyi başlatır. Varsayılan klavye/nötr ve pause/reset güvenlikleri korunur.

Kullanıcı açıkça yağmur maliyeti kalsın dedi.6ham can/sn kuralı değişmedi. Native sağda.2sn→ortada.1sn→solda.2sn testinde yalnız.4sn yan açıklık için2,4can kaybı oldu;ortada yağmur kaybı yoktu. Sağ ve sol koruma kesilmedi,kullanım.4sn kaldı;release sonrası cooldown.81sn (ilk.01sn ilerlemiş) görüldü. Normal tek sürükleme geçişi düzeldi;5snlimit/ortak bekleme kaldırılmadı.

## Trafik ve su görünürlüğü

Yeni konfigürasyon s15-denser-v1. İlk olayın eski8–12sn zamanlaması ve en erken6sn güvenliği kalır. Sonraki su olaylarının hedef aralıkları ilk45sn6–9,45–90sn4,5–6,5,sonrasında3,8–5,5sn'dir. Rezervasyon,önceki su sonrası2sn toparlanma,>=2,2sn uyarı,ilkminibüs>=45sn,tekrar sınırları ve35–45s/10–12s sakin aralıkları öncelikli kalır;geçersiz aday zorla üretilmez. Hasar ve menzil tablosu değişmedi.

Aynı1200aktif saniye/5253,75m testinde tamamlanan karşılaşmalar125→161 (+%28,8),planlar126→162,sular141→179 oldu. Planlanan motorlar84→103,otomobiller39→55,minibüsler20→22:üç türün sayısı da arttı. Bu konfigürasyon değiştiği için eski olay dizisiyle aynı olması beklenmez;iki yeni koşu aynı seed ile tüm162planı birebir tekrarladı. Ödül/sağlık RNG'yi yönlendirmez.

Eski52FOV/(0,4,-7)/lookAhead4 suyu kenara ve aşağı itiyordu. Son kamera74FOV/(0,5.5,-10.5)/lookAhead2.5;dalganın yalnız görsel yüksekliği.28→.8m,merkez yüksekliği.18→.42m oldu. Su hızı8m/sn,fizik/temas/hasar aynı. Sol/sağ su kenarı viewportx.115/.885→.334/.666,y.196→.391 oldu. Araç kaynak noktaları dax.064/.936ile görünür alana girdi. Uyarı kartı ayrıca sağdaki dalganın üstünü örtüyordu;altın satırının sağındaki üst alana taşındı. VisibleWater.png veVisibleWaterRight.png gerçek üretilen olayları gösterir. Daha geniş görüşte karakter daha küçük görünür;final kamera/insan oynanışı değerlendirmesi açıktır.

## Doğrulama ve sınırlar

-13stok/EntryPose testi RED→GREEN;2gesture testi RED→GREEN. İlk6entry testinin5'i RED,sonrasında tümü GREEN;pause testi durum/saat iddiasıyla güçlendirildi. Bildirim iptali ve destroyedvisual teardown regresyonları ayrı RED→GREEN kapandı. Son278EditMode+74PlayMode,önceki263+66dahil geçti. S14testleri yeni sözleşmeye göre girişte3/aktifte2 bekler;kapasite/koruma/reenable/iptal kontrolleri korunur.
- Gerçek düğüm/sahne:0giriş saati/skoru/hasarı/altını,150/200başlangıç,atomikstale,nochargecancel,skip/çiftistek,stock3→2 ve gerçek sağbar pointer geçişi doğrulandı. Nativefinal girişin ortasında kapatma tekrarında yenierror/warn0,anlıkconsole0/0. Önceki gerçekStop hatası ve başarısızRED kayıtları silinmedi. UnityTestRunner'ın kendi test başlangıcı işlemleri dışında açıkConsole.Clear çağrısı yapılmadı.
-4PCoranında giriş kartı/metin ve sonrasında mevcut2pointer/swipe/sağbar kontrolleri geçti. Yeni yoğunlukla125yerine161tamamlanan olayın hepsi hizalı;179benzersizsu/6445boşsakinörnek/240zemin/20origin,50yol/18çevre/10puddle/4araç/2dalga ve7coin sınırları korundu.210altın,22minibüs teması veH100ile biten kusursuzbot insan zorluk/onay verisi değildir;1200s ortak küçük adımlar20dakika duvarsaati/FPS testi değildir.
-934dosyada meta/script0hata/uyarı,missingScript0;tekentry/boost/clock/health/traffic/director/coin,sahne/source bağları doğru. Bağımsız inceleme ve ekteardown kontrolü tamamlandı,açık önemli bulgu yok.

RunLoop kayıtlı/Play durmuş,540×960;tick/backgroundkapalı. Commit/push yok. S01Android/cihaz,S19/S20finalsanat,S23insandenge/S24ergonomi açıktır. SonrakiS16:altın/elmas/stok/görünüm/ayarların sürümlü yerel kaydı ve bozuk dosya kurtarma.
''',encoding='utf-8')
p=root/'PROJE_PLANI.md';s=p.read_text(encoding='utf-8-sig').replace('active_task: S15','active_task: S16').replace('next_task: S15','next_task: S16').replace('last_completed_task: S14','last_completed_task: S15').replace('S02-S14 dosyalari yerelde','S02-S15 dosyalari yerelde')
session='S15 PC tamamlandı:1.8s kapı/şemsiye girişi,0aktifoyun,girişte3/aktifbaşlangıçta2 stok,tekRunIdatomikcommit/iptal/skip/tekrarret.278Edit+74Play(önceki263+66dahil). Useryağmur6ham/snkorundu;heldgesture sağ-orta-sol kesilmez,5s bütçeortak;native.4syan=2.4kaybı. Yoğuntrafik125→161tamamlanan olay,motor84→103/car39→55/mini20→22;162planexactreplay/179su/210gold. Kamera74FOVveüstuyarı,suviewport.115/.885→.334/.666.934meta0/0,missing0;reentrantiptal/teardownRED→GREEN,freshPlayStop0/0. Playdurmuş,tickbackgroundkapalı;sonrakiS16kalıcılık. Telefon/Android/finalsanat açık.'
s='\n'.join('last_session_summary: '+session if line.startswith('last_session_summary:') else line for line in s.splitlines())+'\n'
s=s.replace('| S15 | Kapıdan çıkış, şemsiye açılışı ve başlangıç tüketimi | IN_PROGRESS | docs/plans/S15_GIRIS_TUKETIM.md |','| S15 | Kapıdan çıkış, şemsiye açılışı ve başlangıç tüketimi | DONE | docs/evidence/S15_GIRIS_TUKETIM.md;278Edit+74Play,3→2tekdebit/iptal/skip,gesture/sugörünümü,161hizalıolay,934meta0/0 |')
directive='''## 23 Kasım S15 güncel kullanıcı düzeltmeleri

Yağmur maliyeti kullanıcının açık yanıtıyla6ham/sn olarak kalır. Tek sahipli şemsiye sürüklemesinde merkezden karşı yana geçiş cooldown başlatmaz;merkezde durmak5sn toplamyan bütçesini yenilemez,release/forcedend beklemeyi başlatır. Trafik daha sık istenir;s15-denser-v1 ilk45sn6–9,45–90sn4.5–6.5,sonrası3.8–5.5sn hedef olay aralıklarını güvenlik/rezervasyonlara tabi kullanır. İlk olay8–12sn,ilkminibüs>=45sn,quiet ve hasar/menzil korunur. Kamera74FOV/(0,5.5,-10.5)/lookAhead2.5,uyarıüstsağ;su görseli.8m,fizik aynı. Tarihsel aralık/kamera/merkezde cooldown notları aktif kurala üstün değildir.

'''
s=s.replace('## 2. Oyun özeti ve hedef deneyim',directive+'## 2. Oyun özeti ve hedef deneyim',1)
s=s.replace('Başlangıç tehlike aralığı yaklaşık 8–12 sn, sonraki aday 5–8 sn;','İlk tehlike yaklaşık 8–12 aktif saniyededir. S15 kullanıcı isteğiyle sonraki olay hedef aralıkları ilk45sn6–9,45–90sn4.5–6.5,sonrası3.8–5.5sn oldu;')
s+='''
### 23 Kasım 2026 — S15 ve şemsiye/su/trafik düzeltmeleri tamamlandı

- LimitkesintisindekiInventory/EntryPose stub'ları gerçek uygulamaya çevrildi.1.8sn kapıdan çıkış/açılan şemsiye sunumu,Atla/Vazgeç/Pause,0aktifoyunve temizkontroldevri mevcut modellerle kuruldu. Stock pendingauthorization tekRunId/mask,atomikall-check/subtract,idempotentcommit,cancelretiredkimlik;girişte3/aktifte2. S16kayıt henüz yok.
- Kullanıcıyanmaliyet6ham/sn kalsın dedi. OrtadangeçişEndHoldhatası heldgesturebütçesiyle düzeltildi;sağ.2/orta.1/sol.2→2.4rain,tek5yan-sn;releaseforcedcooldownkorundu. KaynakHasPointerkeepsgesture;legacyklavyetestleri korunur.
- Dahaçoktrafikiçins15-denser-v1 aralıkları6–9/4.5–6.5/3.8–5.5;güvenliLead/ilkminibüs/quiet/hasar-menzilaynı. Aynı1200aktif s/5253.75m karşılaşma125→161,179su,210gold;motor84→103/car39→55/mini20→22. Yeni162planaynıseedteexactreplay.6445quiet/240zemin/20origin/boundedpoolkorundu.
- Kamera74FOV/(0,5.5,-10.5)/lookAhead2.5 ile sux.115/.885→.334/.666,y.196→.391;actorx.064/.936görünür. Suvisualheight.8,y.42,mekanikaynı. Dalganınüstünebinen uyarıaltınsatırınınsağüstünealındı. Daha genişaçıkarakteriküçültür;finalgörünüm/humanplaytestaçık.
-13saf/2gestureRED→GREEN,entryruntime5/6ilkREDsonraGREEN;reviewerbildirimiptaliP2 ve gerçekPlayStopdestroyedvisualP2ekregresyonRED→GREEN,tekrarokumaönemlibulgu0. Son278Edit+74Play,önceki263+66dahil. Nativegiriş0clock/score/damage/gold,stok3→2/iptal/skip/stale/dublegerçekpointer;4oranentry/2pointergeçti.934meta0/0,missing0;sahnesourcebağlı. SonfreshpendingEntryPlayStop0yenihata/uyarı;eski107hata/RED kayıtlarısilinmedi.
- Rapor docs/evidence/S15_GIRIS_TUKETIM.md ve S15/VERIFICATION_SUMMARY.json,EntryDoor/VisibleWater/VisibleWaterRight.png. RunLoop kayıtlı/Playdurmuş/540x960/tickbackgroundkapalı;commitpushyok. S15PCDONE,sonrakiS16kalıcılık. Android/telefon/release/insandenge/finalsanat açık.
''';p.write_text(s,encoding='utf-8')
p=root/'denge-ayarlari.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['version']='s15-entry-denser-gesture-2026-11-23';j['status']='S15 PC complete:1.8s entry,atomic active-start debit,cancel/skip;continuous held umbrella cross-center gesture,side rain6raw/s retained by explicit user choice;denser traffic and visible water.278Edit+74Play,next S16 persistence. Phone/Android/final art open.'
t=j['proposedTuning'];t['rain']['exposedHealthLossPerSecond']=6
t['umbrella'].update(heldGestureCrossesCenterWithoutCooldown=True,centerDoesNotResetSharedSideBudget=True,releaseOrForcedEndStartsCooldown=True)
for index,phase in enumerate(t['encounters']['phaseWeights']):phase['targetImpactGapSeconds']=[6,9] if index<2 else [4.5,6.5] if index==2 else [3.8,5.5]
t['encounters']['configVersion']='s15-denser-v1';t['encounters']['densityRequestedByUser']=True
t['boostPreparation'].update(activeStartSpendsStock=True,activeStartConsumptionTask='S15 DONE_PC',status='S15 entry authorizes pending RunId; atomic debit only at active handoff. S14 no-debit preview is historical.')
t['entry']=dict(durationSeconds=1.8,phaseClock='RunSession.StateSeconds',skipUsesSameCommitGate=True,cancelConsumesStock=False,ledger='One current RunId/mask/committed/cancelled; stock notifications only after Running',source='Assets/StayDry/Prefabs/RunEntryRoot.prefab',presentation='Existing door/closed/open umbrella; VisualRoot only, no interior/final art')
t['cameraComposition']=dict(offset=[0,5.5,-10.5],verticalFov=74,lookAhead=2.5,waterVisualHeight=.8,waterVisualCenterY=.42,warning='Upper right at top offsets174..246, separate from coin badge; no wave overlap',physicsOrDamageChanged=False)
write(p,j)
p=root/'AGENTS.md';s=p.read_text(encoding='utf-8-sig');s+='''
## S15 sonrası güncel devam

- S15PCDONE;sıradakiS16kalıcılık. PROJE_PLANI.md ve docs/evidence/S15_GIRIS_TUKETIM.md/S15VERIFICATION_SUMMARY esas. TarihselS14anındabaşlangıç/notüketimnotu aktifdeğil. Mevcutentry/stock/swipe/sağbar/sanatısürdür.
- StartSelected Enteringyetkilendirir;1.8sStateSeconds kapı/şemsiyeVisualRootsunumu,sabitbody/camera/scoring. RunSessionController.CompleteEntry→BoostOwner.TryCommit→Running→PublishStart sırası stokları tekRunId/mask ile birer düşer. Bildirimikomitöncesineçekme;reentrantiptalP2gerigelir. CancelEntry CancelStart başarısını denetler,committediptaledilemez;stale0stoktakısmi düşüşyok. Inventorytektransactiondefteri bounded;S16bunu kalıcı kayıtlauyumlandıracak,gerçekparagüvenliğideğil.
- EntryOnDisable görselreferanslarıoyuncudanöncesonrayokedilebilir;RestoreherUnityreferansınıayrınullkontrolüyleatlar,Phase BoundolmadanRenderçağırmaz. GerçekPlayStopP2veunitRED→GREENkapatıldı. EntrySkip/Cancel/Pauseaynıgate'i kullanır;ilkaktifstepgiriştengelenartandeltayısaymaz.
- Kullanıcıyanşemsiye6ham/sn yağmur kalsın dedi. Touchheldgesture sağ→orta→solcooldownbaşlatmaz;iki yandakitoplam5yan-snkorunur,merkezdebütçeresetlenmez;release/forcedendbeklemebaşlatır. Inputpointerownership/UMtekotoriteyi bozma,extraframekorumaekleme.
- Kullanıcının yoğuntrafikisteği:s15-denser-v1 wavegap6–9/<45,4.5–6.5/<90,3.8–5.5/sonrası. İlk8–12/ilkminibüs45/Lead2.2/quiet35–45ve10–12/rezervasyon/hasarmenzilaynı. Kamera74FOV/(0,5.5,-10.5)/lookAhead2.5,uyarıüstsağ(coinBadgeyanı),wavevisualheight.8/y.42;fizikaynı. Bunlarıeski52FOV/altuyarıilegeriçevirme.
- Son278Edit+74Play,önceki263+66dahil;nativeentry0oyunilerlemesi/stok3→2/iptal/stale/skip/duble/gesture.4syan2.4rain/4oranentryve2pointergeçti.1200aktif s/5253.75m/161tamamlananolay(vs125)/179su/210gold;motor103/car55/mini22,aynı162planexactreplay.934meta0/0,missing0,freshpendingEntryPlayStop0/0. Playdurmuş,tick/backgroundkapalı,540x960. Telefon/Android/release/insandenge/finalsanat veS16diskkayıt açık;commitpushyok.
''';p.write_text(s,encoding='utf-8')
p=root/'ArtSource/Production/STATUS.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['next']='S15 PC entry/atomic stock consumption complete;278Edit+74Play. Existing door/umbrella visuals and stable roots retained;continuous drag,denser traffic/visible water fixed. Next S16 persistence. Phone/final art remain open.';write(p,j)
p=root/'ArtSource/Production/DEVAM.md';p.write_text('# Güncel yön: S16\n\nS15PC1.8s giriş/aktifbaşlangıçtatektüketimtamamlandı;278Edit+74Play. Kullanıcıisteğiylecontinuousgesture/yoğuntrafik/sugörünürlüğüdüzeldi,yağmur6ham/snkorundu. Mevcutkapı/şemsiye ve VisualRootsanatıgeçici. SonrakiS16yerelkayıt;telefon/Android/finalsanataçık. PROJE_PLANI.md ve S15_GIRIS_TUKETIM.md güncelkayıt;alttakinotlartarihseldir.\n\n'+p.read_text(encoding='utf-8-sig'),encoding='utf-8')
p=root/'docs/plans/S15_GIRIS_TUKETIM.md';s=p.read_text(encoding='utf-8-sig').replace('- [ ]','- [x]');s+='\nFinal:278Edit+74Play,teardownRED→GREEN/freshpendingPlayStop0/0.934meta0/0. Tümkanıtlar S15_GIRIS_TUKETIM.md ve S15/VERIFICATION_SUMMARY.json ile kaydedildi;sonrakiS16. ÖncekiDevamnoktası tarihsel,kapatıldı.\n';p.write_text(s,encoding='utf-8')
print('S15 verified/recorded; next S16. Rain6 retained. No commit/push.')
