from pathlib import Path
import json
R=Path('.');E=R/'docs/evidence/S17'
def load(name):return json.loads((E/name).read_text(encoding='utf-8-sig'))
rows=[json.loads(line) for line in (E/'edit-final.json').read_text(encoding='utf-8-sig').splitlines() if line.startswith('{')]
assert len(rows)==300 and all(row['status']=='Passed' for row in rows)
play=load('play-final.json');assert play['summary']['passed']==90 and play['summary']['failed']==0
native=load('native-shop.json');cold=load('cold-load-final.json');zero=load('zero-balance.json');free=load('zero-free-run.json');long=load('long-run.json');meta=load('meta.json');scene=load('scene-final.json');prior=load('scene-previous.json');console=load('console-final.json')
assert native['gold']==cold['gold']==50 and cold['stocks']==[3,4,3,4,4] and cold['appearance']=='mint_umbrella'
assert native['duplicatesRejected'] and native['stableVisualRoot'] and native['preparationSelectionPreserved'] and native['paidStockConsumedOnce']
assert zero['gold']==zero['stock']==zero['operation']==0 and free['freeRun'] and free['gold']==0
assert meta['files_checked']==968 and meta['error_count']==meta['warning_count']==0
assert scene['qaOverride']==False and scene['missingScripts']==0 and not scene['playing'] and not scene['dirty'] and prior['poolChildren']==0
assert not console['entries'] and console['groundTruth']['consoleErrors']==console['groundTruth']['consoleWarnings']==0
assert long['events']==json.loads((R/'docs/evidence/S16/long-run.json').read_text(encoding='utf-8-sig'))['events']
layouts=[]
for size in ['540x960','360x800','320x960','960x540']:
 phases=[load('layout-'+size+'-'+str(phase)+'.json') for phase in [1,2,3]]
 controls=load('controls-'+size+'.json');assert all(x['textFits'] for x in phases) and phases[0]['productRaycast'] and phases[1]['confirmRaycast'] and phases[1]['modalBlocksUnderlyingRows'] and controls['twoFingers'] and controls['oneStepPerGesture'];layouts.append({'size':size,'phases':phases,'controls':controls})
summary={'task':'S17','status':'PC_DONE','next':'S18','date':'2026-11-23','tests':{'editPassed':300,'playPassed':90,'failed':0,'previousIncluded':'295Edit+78Play'},'redEvidence':{'data':'3/5 failed before PurchaseAppearance','runtime':'8/8 failed before shop implementation','appearance':'2/10 failed before VisualSlot presentation','staleQuote':'1/1 failed when cancelled operation reused'},'products':{'stockCosts':{'raincoat':25,'boots':15,'hat':10,'protection':20,'cooldown':20},'stockQuantity':1,'appearance':{'id':'mint_umbrella','title':'Sarı-beyaz şemsiye','cost':60,'permanent':True,'changesStats':False,'asset':'Existing UM01/UM02 _Alt prefabs'},'defaultAppearanceFree':True,'realPayments':False},'native':native,'coldLoad':cold,'zeroBalance':zero,'freeRun':free,'longRun':{k:v for k,v in long.items() if k!='events'},'sameS16HazardEvents':True,'layouts':layouts,'meta':meta,'scene':scene,'previousScene':prior,'review':{'freshReadOnly':True,'criticalImportantFindings':0,'reviewerRanTests':False},'console':{'newErrors':0,'newWarnings':0,'historyCleared':False,'cursor':console['cursor'],'groundTruth':console['groundTruth']},'editorFinal':{'play':False,'autoTick':False,'runInBackground':False,'gameView':[540,960],'sceneSaved':True,'qaOverride':False},'open':['S18 Fan gameplay flow','Physical phone/Android/release/FPS','S19/S20 final art','S22 complete menus/settings','S23 human economy and difficulty balance'],'commitPush':False}
(E/'VERIFICATION_SUMMARY.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
(E/'REVIEW.md').write_text('''# S17 bağımsız salt okunur inceleme

Yeni bağlamlı inceleme S17 veri/akış/VisualSlot/UI bağlantılarıyla sınırlandı; önceki S02–S16 yerel değişikliklerine dokunulmadı. Somut kritik/önemli hata bulunmadı. İnceleyici test çalıştırmadı veya dosya değiştirmedi; doğrulama ana ajan tarafından yapıldı.

Kontrol: atomik altın+stok/unlock, ortak işlem numarası, iptal edilmiş teklifin tekrar kullanılması, çift/reentrant onay, disk hatasında değişmezlik, hazırlık/Paused/Fan kapıları, ayrı görünüm seçimi, VisualRoot korunması ve kaydedilmiş sahne/prefab bağlantıları. Kaynak buton olayları doğru view metotlarına, profil/shop/boost/açık-kapalı slot bağları doğru nesnelere bağlı.

İncelemeden önce ana ajan iptal edilen teklif numarasının yeniden kullanılmasını 1 RED testle yakaladı. lastIssued düzeltmesi ile yeşile döndü; son takım 300Edit+90Play başarılı. Görsel kontrolde mevcut _Alt model sarı-beyaz olduğundan ekran etiketi düzeltildi; kayıt kimliği sabit kaldı.
''',encoding='utf-8')
(R/'docs/evidence/S17_MAGAZA.md').write_text('''# S17 — stok ve görünüm mağazası

23 Kasım 2026 · PC tamamlandı · Sonraki S18: elmasla fan üzerinden devam.

## Oyuncu akışı

Hazırlık ekranındaki **Mağaza** düğmesi iki sekmeli mağazayı açar. **Tek koşuluk stok** bölümünde adet, fiyat ve mevcut stok görünür. Ürüne basınca toplam fiyatı ve etkisini gösteren ayrı satın alma penceresi açılır. Vazgeçmek veya hazırlığa dönmek para harcamaz. Başla alışveriş yapmaz; alınan stok ayrıca hazırlıkta Kullan ile seçilir.

| Ürün | Adet | Altın | Etki |
|---|---:|---:|---|
| Yağmurluk | 1 | 25 | Seçildiği koşuda +50 başlangıç canı |
| Çizme | 1 | 15 | Seçildiği koşuda +30 başlangıç canı |
| Şapka | 1 | 10 | Seçildiği koşuda +20 başlangıç canı |
| Yan koruma | 1 | 20 | Seçildiği koşuda %80 yan koruma |
| Kısa bekleme | 1 | 20 | Seçildiği koşuda %20 kısa bekleme |
| Sarı-beyaz şemsiye | Kalıcı | 60 | Yalnız görünüm; can/koruma aynı |

Stok fiyatları ana plandaki ilk çalışma değerleridir. Alternatif görünümün 60 altın fiyatı bu adımda seçilen test değeridir; insan ekonomi onayı değildir. **Kalıcı görünüm** bölümünde satın alma yalnız kilidi açar; Seç ile kullanılır. Ücretsiz kırmızı görünüm tekrar seçilebilir. Sende olan görünüm yeniden ücretlendirilmez. Mevcut UM01/UM02 _Alt açık/kapalı şemsiye prefablari kullanıldı; yeni sanat üretilmedi. Kayıt kimliği opak `mint_umbrella` olarak sabit; gerçek model sarı-beyaz görüldüğü için ekran adı buna göre düzeltildi.

Yetersiz altın pencerede açıkça belirtilir ve satın alma düğmesi pasiftir. Sıfır stok ve sıfır altınla boostsuz koşu ücretsiz başlar. Elmas satışı, gerçek ödeme, reklam veya yeni para birimi yoktur.

## Kayıt ve oyunla bağlantı

ShopCatalog ürün tanımlarını, RunShopController teklif/sekme/geri akışını, RunShopView mevcut uGUI sunumunu yönetir. İşlemin tek kalıcı sahibi ProfileStore'dur. Başarılı satın alma tek yazımda altını düşürür, stok veya görünüm kilidini verir ve lastPurchase numarasını ilerletir. Sonra PlayerProfileController runtime stoğunu kayıttan eşitler; bu eşitlemenin olayı ikinci kayıt veya eski stok iadesi yapmaz. Mevcut RunCoinWallet koşu altını ayrı kalır.

Tek teklif tek işlem numarasına sahiptir. Çift onay ve bildirim içinden tekrar onay ikinci harcamayı yapmaz. Yeni alışveriş için yeniden ürün seçip yeni teklifi onaylamak gerekir. İptal edilmiş teklif numarası aynı komponentte yeniden kullanılmaz: lastIssued ve kalıcı lastPurchase maksimumundan sonraki numara verilir. Cancel→başka ürün→eski onay regresyonu önce RED, düzeltmeden sonra GREEN oldu. Komponent kapatılınca bekleyen teklif geçersizdir. Kalıcı başlangıç/satın alma tekrar korumaları S16 ile ortak sınırlı defteri kullanır.

Kayıt yazma hatası enjekte edildiğinde para, stok, görünüm ve işlem numarası değişmedi; açık teklif açık tekrar denemeye izin verdi. Gerçek dosya kaydetme/yükleme native kontrolde sınandı; diskin fiziksel olarak doldurulduğu iddia edilmez. Yerel kayıt gerçek para güvenliği değildir; önceki checkpoint yedeğinin sınırları S16 raporundaki gibidir.

Mağaza yalnız hazırlık açıkken Ready/Lost/Results veya duraklatılmış Running'de kullanılabilir. Entering, Running ve duraklatılmış Fan ticareti reddeder. Shop açıkken klavye veya gizli Başla, seçim/iptal yolu koşuyu başlatamaz. Mağazadan dönüş aynı hazırlık seçimini ve duraklatılmış koşu kimliğini korur; aktif saat artmaz. Alışveriş geçmişi tehlike RNG'sine verilmez.

## Görünümün değiştirilebilirliği

UmbrellaAppearanceView yalnız açık ve kapalı şemsiyenin mevcut VisualSlot içeriğini değiştirir. TiltPivot, UmbrellaPivot, VisualRoot, fizik, can/koruma ve kimlikler sabit kalır. Aynı görünüm altın veya ayar bildirimi geldikçe yeniden üretilmez. Seçim, yeniden açılış ve dış model swap sonrası doğru sunum tekrar uygulanır. Daha sonra modeller değiştirildiğinde UmbrellaAppearanceRoot üzerindeki defaultOpen/defaultClosed/mintOpen/mintClosed varlık referansları güncellenir; çalışma anı model adına/çocuk sırasına bakmaz. Karakter/araç/sokak görsellerinin önceki VisualRoot sözleşmeleri korunur. Final sanat ve tutuş kalitesi S19/S20 kapsamındadır.

RunShopRoot.prefab, UI/Shop.prefab ve UmbrellaAppearanceRoot.prefab kaynakları RunLoop'a bağlandı. Hazırlık kaynak prefabında Mağaza düğmesi ve doğru OpenShop olayı kalıcıdır. Mağaza Canvas70, hazırlık60, giriş50 sırasındadır; satın alma modalı alttaki ürünleri ve oyun kontrolünü engeller.

## Doğrulama

- Son **300 EditMode + 90 PlayMode** testi başarılı; önceki 295+78 dahil. Yeni veri işlemlerinde 3 RED, mağaza akışında 8 RED, görünümde 2 RED ve eski teklif tekrarında 1 RED kaydı korunuyor. Son etiket değişikliği sonrası da tam takım tekrar geçti. Tek bağımsız salt okunur incelemede kritik/önemli bulgu yoktu.
- Gerçek kaydedilmiş RunLoop'ta izole QA hesabına 200 test altını verildi. Beş stok90 + görünüm60 = kalan50. Çift onay/iptal/eski teklif reddedildi. Her stok3→4 oldu; önceden seçili yağmurluk+şapka korunarak gerçek girişte yalnız bu ikisi4→3 düştü. Son stok [3,4,3,4,4], can170, yan koruma%70: görünüm bonus vermedi.
- Ayrı Play oturumunda gerçek dosyadan 50 altın,3elmas,[3,4,3,4,4] stok ve seçili alternatif açık/kapalı model yüklendi. Koşu yeni Ready durumundaydı; eski alışveriş tekrar harcatmadı. Varsayılan ve sahip olunan görünüm arasında geçiş ücretsizdi. QA dizinleri `S17/native-profile` ve `native-zero-profile`; üretim bakiyesine test altını aktarılmadı, final sahne override'ı boş.
- Ayrı 0altın/0stok profili: şapka işlemi reddedildi, buton pasif, bakiye/stok/sonişlem0 kaldı. İptal ve geri dönüşten sonra boostsuz giriş başarıyla Running'e geçti. Native prova sonucu Paused'a alınıp kaydedildi.
- 540×960,360×800,320×960,960×540 ekranlarda stok/görünüm/modal metinleri ve safeArea, ürün/onay raycast'i, alttaki ürünlerin engellenmesi geçti. Ardından sağ alt bar/iki pointer/gesture başına tek komşu şerit kontrolleri geçti. İlk aynı-kare QA probu render derinliği hazır olmadan kontrol etmişti; ayrı gerçek render kareleriyle düzeltildi, oyun kodu değiştirilmedi. QA_LAYOUT_NOTE.md ve probe-raycast2.json ayrıntıyı kaydeder.
- Uzun kontrol: 24.000×.05sn ortak adım,1200 aktif saniye,5253.75m,20origin,162plan/161tamamlanan olay,179su ve210altın. Tehlike olayları S16 ile birebir aynı. Oluşturulan yol50/çevre18/su10/araç4/dalga2 sınırlı kaldı. Bu hızlandırılmış PC kontrolüdür; cihaz FPS ölçümü değildir.
- 968 meta/kaynak dosyasında hata/uyarı0; missing script0. Tek shop/appearance/session/boost/health/coin/traffic/director, kaynak/sahne referansları bağlı. Kayıtlı sahnede runtime pool çocukları0, QA override yok; swipe-only/sağbar/1can-sn yağmur/s15-denser-v1/74FOV korunuyor. Yeni console hata/uyarı0, geçmiş temizlenmedi. Play durmuş,540×960,autoTick/background kapalı,commit/push yok.

Kanıt: `S17/VERIFICATION_SUMMARY.json`, `edit-final.json`, `play-final.json`, `native-shop.json`, `cold-load-final.json`, `zero-balance.json`, `zero-free-run.json`, `long-run.json`, dört `layout-*` evresi ve `controls-*`, `scene-final.json`, `meta.json`, `console-final.json`, `REVIEW.md`. Görseller: ShopStocks.png,ShopAppearances.png,InsufficientGold.png,MintInGame.png (dosya adı teknik kayıt; görüntü sarı-beyazdır).

Telefon/Android/release/FPS, insan ekonomi/denge onayı ve final sanat açık. S17 PC tamamlandı; sonraki görev **S18: bir elmasla tek devam, fan ve güvenli dönüş**. S18 fan oynanışı bu adımda eklenmedi.
''',encoding='utf-8')
p=R/'PROJE_PLANI.md';s=p.read_text(encoding='utf-8').replace('active_task: S17','active_task: S18').replace('next_task: S17','next_task: S18').replace('last_completed_task: S16','last_completed_task: S17').replace('sanat ve S02-S16 dosyalari','sanat ve S02-S17 dosyalari');lines=s.splitlines();out=[]
for line in lines:
 if line.startswith('last_session_summary:'):line='last_session_summary: S17 PC tamamlandı: hazırlıktan stok/görünüm mağazası,tek onay/atomik altın+ürün,iptal/eski teklif/çift onay/IOret.300Edit+90Play(önceki295+78dahil).Native200→50altın,stok3→4/seçilenler4→3,can170/koruma70;ayrıPlaycoldload ve0altın0stokücretsizkoşu geçti.4oran/ikiPointer/5253.75m/162plan161tamamlanan/179su/210gold,S16exactreplay.968meta0/0,missing0,yeniconsole0/0,kayıtlı/Playdurmuş/tickbackgroundkapalı. SonrakiS18;telefonAndroid/release/finalsanataçık,commitpushyok.'
 if line.startswith('| S17 |'):line='| S17 | Altınla stok/görünüm satın alma ve sade mağaza | DONE | docs/evidence/S17_MAGAZA.md;300Edit+90Play,native200→50/coldload/0bakiye/tekharcama/4oran,968meta0/0 |'
 out.append(line)
s='\n'.join(out)+'\n';s=s.replace('Altın dizileri güvenli veya daha riskli rotaya davet edebilir.','S17 uygulama kararı: ilk kalıcı ürün mevcut sarı-beyaz alternatif şemsiye görünümü,60altın test fiyatıyla sunulur. Satın alma kilidi açar; ayrı Seç ile kullanılır ve can/koruma değişmez. Varsayılan kırmızı görünüm ücretsiz seçilebilir. Final fiyat/insan ekonomi onayı S23’te kalır.\n\nAltın dizileri güvenli veya daha riskli rotaya davet edebilir.',1)
s+='''
### 23 Kasım 2026 — S17 mağaza tamamlandı

- Hazırlığa Mağaza düğmesi,stok/görünüm sekmeleri,fiyat/adet/etki gösteren onay penceresi eklendi. Beş stok25/15/10/20/20altın;kalıcı sarı-beyaz alternatif şemsiye60testaltını,default kırmızı ücretsiz. Satın alma Kullan/Seç yerine geçmez; Başla otomatik alışveriş yapmaz.
- ProfileStore tek atomik gold+stok/unlock+lastPurchase yazıcısı. Runtime stok başarılı kayıttan eşitlenir;çift/reentrant onay,eski operation,IOhatası kısmi harcama yapmaz. İptal edilen teklifin aynı numarayla yeniden kullanılması1REDile yakalanıp lastIssued maksimumuyla düzeltildi. PausedFan/Entering/Running ticareti ve Shop açıkken arka Başla engellenir;aynı pausedRun ve hazırlık seçimi korunur.
- UmbrellaAppearanceView mevcut açık/kapalı VisualSlot kaynaklarını değiştirir;root/fizik/istatistikler sabit ve altın bildiriminde yenidenüretim yok. Gerçek renderde _Alt model sarı-beyaz olduğundan ekran etiketi düzeltildi;opak kayıt kimliği mint_umbrella kaldı. Sonraki sanat değişiminde AppearanceRoot varlık referansları güncellenir.
-300Edit+90Play,önceki295+78dahil.3data/8runtime/2appearance/1stalequoteRED→GREEN. Tek saltokunur finalinceleme kritik/önemlibulgu0. Nativeizole200altın→50,5stok3→4;seçiliyağmurluk+şapka4→3,can170/koruma70. AyrıPlaycoldload50altın3elmas/[3,4,3,4,4]/alternatifmodel geçti.0altın0stok profilinde satınalma reddi ve ücretsizboostsuzRunStart başarılı.
-4PCoranında mağaza/modal/safeArea/raycast/ikiPointer/swipe geçti. AynıkareQAdepthprobu gerçekrenderkaresiayrımıyla düzeltildi;oyunkodudeğişmedi.1200aktif s/5253.75m/20origin/162plan161tamamlanan/179su/210gold,S16hazardevents birebiraynı,boundedpoolkorundu.968meta0/0,missing0,tekownerler/source/sahnebağlı,yeniconsole0/0,geçmişsilinmedi.
- Rapor docs/evidence/S17_MAGAZA.md ve S17/VERIFICATION_SUMMARY.json;ShopStocks/ShopAppearances/InsufficientGold/MintInGame görselleri. QAoverrideboş,sahnekayıtlı/Playdurmuş/540x960/tickbackgroundkapalı/commitpushyok. S17PCDONE,sonrakiS18Fan/tekdevam/güvenlidönüş. Android/telefon/release/FPS/insandenge/finalsanataçık.
''';p.write_text(s,encoding='utf-8')
p=R/'AGENTS.md';s=p.read_text(encoding='utf-8');section='''
## S17 sonrası güncel devam

- S17 PC DONE; sıradaki S18 elmas/fan/tek devam/güvenli dönüş. PROJE_PLANI.md ve docs/evidence/S17_MAGAZA.md esas. Yeni sanat veya başlangıç/mağaza yeniden üretme. Swipe-only,sağ alt bar,yağmur1ham/sn,s15-denser-v1/74FOV/VisualRoot korunur.
- RunShopController/RunShopView/ShopCatalog ve kaynak RunShopRoot/UI-Shop/UmbrellaAppearanceRoot RunLoop'a bağlı. Mağaza hazırlık açıkken ticaret yapar;RunSession.CanTrade yalnızReady/Lost/Results/PausedRunning kabul eder,PausedFan/Entering/Running reddeder. Shop açıkken arka Başla/seçim/iptal eski koşuyu değiştiremez. Geri seçimleri ve aynı pausedRun'ı korur.
- Stock fiyatları25/15/10/20/20,adet1. Alternatif sarı-beyaz açık/kapalı şemsiye60testaltını;id mint_umbrella opaktır,ekran adı modelin gerçek rengidir. Satınalma kilidi açar,Seç ayrı ve ücretsiz;default kırmızı yeniden seçilir,stats değişmez. Yeni model için AppearanceRoot'un dört prefab referansını değiştir;root/fizik/anchor aynı kalır.
- ProfileStore PurchaseBoost/PurchaseAppearance ortak lastPurchase defteriyle gold+ürünü tek dosya yazımında değiştirir. ProfileController.BuyProduct sonra runtime stoğu applying korumasıyla eşitler. lastIssued yerel teklif sayacını iptalde sıfırlama:eski teklif numarası yeniürünüonaylayabilir. Çift/reentrant onay veya IOret ikinci/kısmi harcamaz. İşlem fiyatını UI/cüzdanlardan ayrı ayrı yazma;kalıcıprofil tek kaynak.
- S18'de önceLost/tekdevam/bakiye/aynıRunId denetle,ProfileStore.Continue ile1elmasıbirkez yaz,sonra Fan/güvenli dönüşü uygula. Shop pausedFan'a açılmamalı;aynıRun devamında yeniBoostAuthorize/RunStarted veya stok tüketimi yok. C=H=100,üst bonuslar yenilenmez;UMboostları/mesafe/zorluk/altın korunur. S16 veri işlemi var diye fan tamamlandı sayma.
-300Edit+90Play,önceki295+78dahil;native200→50/coldload/[3,4,3,4,4]/0altın0stokücretsizRunStart ve4oran ikiPointer geçti.5253.75m/162plan161tamamlanan/179su/210gold,S16hazardeventsaynı.968meta0/0,missing0,yeniconsole0/0;RunLoopkayıtlı/Playdurmuş/540x960/tickbackgroundkapalı,QAoverrideboş. TelefonAndroid/release/FPS/S23insandenge/S19S20finalsanataçık,commitpushyok.

''';s=s.replace('# Kuru Kal proje çalışma kuralları','# Kuru Kal proje çalışma kuralları\n'+section,1);p.write_text(s,encoding='utf-8')
p=R/'denge-ayarlari.json';d=json.loads(p.read_text(encoding='utf-8-sig'));d['version']='s17-shop-2026-11-23';d['status']='S17 PC shop complete: stock and permanent appearance separate,atomic purchase/sync/cancel/replay/IO guards;300Edit+90Play,next S18 Fan. Rain1raw/s,phone/Android/final art remain open.';d['proposedTuning']['shop']={'stockQuantity':1,'stockCostsCoins':{'raincoat':25,'boots':15,'hat':10,'umbrellaProtection':20,'umbrellaCooldown':20},'appearance':{'id':'mint_umbrella','title':'Sarı-beyaz şemsiye','costCoins':60,'permanent':True,'autoEquipOnPurchase':False,'changesStats':False,'sourceOpen':'Assets/StayDryArt_v01/Prefabs/AlternateColours/UM01_UmbrellaOpen_Alt.prefab','sourceClosed':'Assets/StayDryArt_v01/Prefabs/AlternateColours/UM02_UmbrellaClosed_Alt.prefab'},'defaultAppearanceFree':True,'purchaseRequiresSeparateConfirmation':True,'startAutomaticallyPurchases':False,'tradeAllowed':'Ready/Lost/Results/PausedRunning with preparation open','oneCurrentOfferMonotonicOperation':True,'realPayments':False,'humanEconomyValidated':False};p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
p=R/'docs/plans/S17_MAGAZA.md';s=p.read_text(encoding='utf-8').replace('- [ ]','- [x]').replace('bu düzeltme ile GREEN bekleniyor.','bu düzeltme ile GREEN oldu.');s+='''

Sonuç: S17 PC_DONE.300Edit+90Play;native200→50/coldload/0bakiyeücretsizRunStart,4oran/ikiPointer,968meta0/0. Final kaynak ve sahne kayıtlı,QAoverrideboş,Playdurmuş,tickbackgroundkapalı. Ayrıntı docs/evidence/S17_MAGAZA.md ve S17/VERIFICATION_SUMMARY.json. İnceleme somut kritik/önemli bulgu0. SonrakiS18;cihaz/finalsanat/insandenge açık.
''';p.write_text(s,encoding='utf-8')
p=R/'ArtSource/Production/DEVAM.md';s=p.read_text(encoding='utf-8');p.write_text('''# Güncel yön: S18

S17 PC stok/görünüm mağazası tamamlandı;300Edit+90Play. Mevcut sarı-beyaz alternatif açık/kapalı şemsiye60testaltınıyla kalıcı seçilebilir;VisualRoot/fizik/stats değişmez. Yeni sanat üretilmedi. Native200→50/coldload/0bakiyeücretsizRunStart/4oran geçti. SonrakiS18elmas/fan/tekdevam;telefonAndroid/release/finalsanat/insandenge açık. PROJE_PLANI.md ve docs/evidence/S17_MAGAZA.md güncelkayıt,alttakiler tarihseldir.

'''+s,encoding='utf-8')
p=R/'ArtSource/Production/STATUS.json';d=json.loads(p.read_text(encoding='utf-8-sig'));d['next']='S17 PC stock/appearance shop complete;300Edit+90Play,native purchases/coldload/zero-balance free run. Existing alternate umbrella art via stable VisualSlots;new art not produced. Next S18 Fan/one continuation/safe reentry. Phone/Android/final art/human economy remain open.';p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
p=R/'README.md';s=p.read_text(encoding='utf-8').replace('S16 PC doğrulaması tamamlandı; sıradaki S17 mağaza.','S17 PC doğrulaması tamamlandı; sıradaki S18 elmasla fan üzerinden devam.').replace('- [S16 kayıt ve doğrulama raporu](docs/evidence/S16_KALICI_KAYIT.md)','- [S17 mağaza ve doğrulama raporu](docs/evidence/S17_MAGAZA.md)\n- [S16 kayıt raporu](docs/evidence/S16_KALICI_KAYIT.md)');s=s.replace('Şemsiye yandayken yağmur','Hazırlıktaki **Mağaza** düğmesiyle tek koşuluk stok ve kalıcı görünüm alınır. Ürün fiyat/adedi ayrı onay penceresinde görünür. Stok almak boostu seçmez; görünüm satın alındıktan sonra Seç ile kullanılır. Varsayılan görünüm ücretsizdir.\n\nŞemsiye yandayken yağmur');p.write_text(s,encoding='utf-8')
print('S17 evidence assertions passed. Records updated: PC_DONE,300Edit+90Play,968meta,nextS18.')
