from pathlib import Path
import json
R=Path('.'); E=R/'docs/evidence/S16'
def read(name):return json.loads((E/name).read_text(encoding='utf-8-sig'))
rows=[json.loads(x) for x in (E/'edit-final.json').read_text(encoding='utf-8-sig').splitlines() if x.startswith('{')]
assert len(rows)==295 and all(x['status']=='Passed' for x in rows)
play=read('play-final.json');assert play['summary']['passed']==78 and play['summary']['failed']==0
native=read('native-save.json');cold=read('cold-load.json');scene=read('scene-final.json');meta=read('meta.json');console=read('console-final.json');long=read('long-run.json')
assert native['bankedGold']==7 and abs(native['rain']-.4)<1e-8 and cold['coldLoad'] and cold['stocks']==[2]*5
assert scene['qaOverride']==False and scene['missingScripts']==0 and scene['playing']==False and not scene['dirty']
assert meta['error_count']==meta['warning_count']==0
assert not console['entries'] and console['groundTruth']['consoleErrors']==console['groundTruth']['consoleWarnings']==0
assert long['events']==json.loads((R/'docs/evidence/S15/long-run-final.json').read_text(encoding='utf-8-sig'))['events']
summary={'task':'S16','status':'PC_DONE','next':'S17','date':'2026-11-23','rainRawHealthPerSecond':1,'tests':{'editPassed':295,'playPassed':78,'failed':0,'previousIncluded':'278Edit+74Play'},'redEvidence':{'rain':'rain-red-retry.json:3/9 failed with old rate','profile':'profile-red.json:8/13 failed before transactional Write','requiredFields':'required-red.json:4/4 failed before corruption detection fix'},'nativeSave':native,'coldLoadSeparatePlay':cold,'longRun':{k:v for k,v in long.items() if k!='events'},'sameS15HazardEvents':True,'meta':meta,'scene':scene,'review':{'freshReadOnlyReview':True,'importantFinding':'Missing required scalar fields silently defaulted','resolution':'Root required-field validation;4RED->GREEN cases;all295Edit+78Playgreen'},'console':{'newErrors':0,'newWarnings':0,'historyCleared':False,'cursor':console['cursor'],'groundTruth':console['groundTruth']},'editorFinal':{'play':False,'autoTick':False,'runInBackground':False,'gameView':[540,960],'sceneSaved':True},'open':['Physical phone/Android build/release/FPS','S17 shop','S18 Fan game flow','S19/S20 final art','S22 settings menu','S23 human balance'],'commitPush':False}
(E/'VERIFICATION_SUMMARY.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
report='''# S16 — kalıcı profil ve daha hafif yağmur

23 Kasım 2026 · PC tamamlandı · Sıradaki S17 mağaza.

## Kullanıcı değişikliği

Şemsiye yandayken açık üstten yağmur artık **saniyede 1 ham can** götürür. Kullanıcının 1–1,5 saniyede 1 can aralığından 1 saniye seçildi. 100 ve 200 kapasitede aynı ham kayıp geçerli. Sıçrama hasarı/menzili, doğru yan koruması, 5 saniye yan bütçesi ve son ıslanmadan sonra 6 saniye kuruma gecikmesi değişmedi. WeatherTimeline.ExposedLossPerSecond tek oran; EncounterSafety minibüs .5sn örnek savunma bütçesi 3 sıçrama + .5 yağmur = 3.5 can oldu. Eski S12–S15'teki 6/sn ve 6 can örnekleri tarihsel değerlerdir.

Gerçek sağ bar pointer'ıyla .2sn sağ → .1sn merkez → .2sn sol: toplam .4sn yan kullanım, **.40000000000000568 can yağmur**. Merkezde yağmur yok; karşı yana kesintisiz sürükleme ve ortak bütçe korunuyor. PlayMode forced-return testinde 10 saniyelik adımın yalnız ilk 5 saniyesi yağmur: 5 can.

## Kaydedilenler ve bağlar

PlayerProfile/ProfileStore altın, elmas, beş boost stoğu, seçili/açılmış görünüm kimlikleri, ses açık/kapalı, ses düzeyi ve titreşim tercihini saklar. Yeni profil: 0 altın, 3 deneme elması, her boosttan 3, default görünüm, ses/titreşim açık, ses düzeyi1. Koşu altını ayrı kalır; cüzdanın yeni toplamının farkı bir kez kalıcı birikime eklenir. Hazırlık kartı birikim ve elması gösterir; oyun HUD'ı mevcut koşunun altınını gösterir.

PlayerProfileController tek kayıt sahibidir; BoostController'dan önce yükler. Stok gate'i önce kalıcı kaydı yazar, sonra mevcut volatile debit → Running → bildirim sırasını sürdürür. Giriş/iptal/Atla/çift başlangıç fazladan stok tüketmez. Yazım hatasında başlangıç reddedilir ve sebep gösterilir. Yeni koşuya geçmeden önce son altın kaydı tamamlanır. Altın değişimi, stok/tercih işlemi ve pause/focus/quit çıkış noktalarında kayıt vardır; kare başına yazım yoktur.

Tek güncel RunId/mask/startCommitted/runGold/continueUsed ve monoton satın alma işlem numarası sınırlı işlem defteridir. Aynı başlangıç tekrar azalmaz; altın yüksekliği tekrar kredilenmez; eski satın alma veya aynı koşunun ikinci devamı reddedilir. S17 fiyat/ürün akışı ve S18 fan etkisi henüz yoktur; bu adımda yalnız veri işlemleri sınandı. Görünüm/ayar verisi kaydolur; tam mağaza, yeni model sunumu ve ayar menüsü sonraki görevlerdedir. Aktif koşunun konumu kaydedilip devam ettirilmez; yeniden açılış Ready/0 koşu altınıdır.

RunLoop ve PlayerProfileRoot.prefab bağlı; RunBoostController ve BoostPreparationView sahnede tek profile referans verir. Balance kaynak prefab içinde bağlıdır. Swipe, sağ alt bar, VisualRoot/fizik ayrımı ve geçici modeller değişmedi. s15-denser-v1 trafik ve 74FOV kamera korunuyor.

## Dosya ve kurtarma

Dosya `Application.persistentDataPath/StayDry/profile.json`; bu PC'de `C:/Users/LENOVO/AppData/LocalLow/DefaultCompany/StayDry/StayDry/profile.json`. Geçici dosya aynı klasörde yazılır, Flush(true), ardından File.Replace ile ana dosya ve önceki sağlam .bak tutulur. Başarısız yazım bellek profilini değiştirmez. Bozuk dosya silinmez, .corrupt-zaman-kimlik adıyla korunur; sağlam yedek kurtarılır. İkisi de bozuk/yoksa tutarlı varsayılanlar kullanılır. Sahipsiz .tmp tamamlanmış işlem sayılmaz. Şema0 geçişi sınandı; daha yeni şema salt okunur ve üzerine yazılmaz.

Bağımsız incelemede eksik gold/gems/runGold/startCommitted alanlarının geçerli varsayılabildiği bulundu. Dört vaka önce RED, kök JSON anahtarlarının zorunlu doğrulamasından sonra GREEN oldu; iç nesne veya değer metni zorunlu alan yerine geçmez. 295Edit+78Play tekrar geçti. Yedek önceki sağlam checkpoint olduğu için bozuk son kayıt kurtarılırken en son işlem geri alınabilir. Yerel JSON gerçek para güvenliği, sunucu doğrulaması veya hile koruması değildir.

## Gerçek doğrulama

- 295 EditMode + 78 PlayMode başarılı; önceki 278+74 dahil. Eksik dosya, bozuk ana/yedek, yarım .tmp, şema geçişi/yeni şema, dosya yazma hatası, tek tüketim, altın farkı, tekrar satın alma/devam, görünüm/ayar kopyaları, lifecycle ve eski sistemler sınandı. Yağmur 3 RED, temel kayıt işlemleri 8 RED, inceleme düzeltmesi 4 RED kaydı klasördedir; yeni dört runtime testi ilk çalıştırmada GREEN oldu.
- Kaydedilmiş RunLoop'ta girişte3, aktif başlangıçta2; iptal/tekrar ve stale stokta kısmi tüketim yok. 7 gerçek altın toplandı ve 7 birikime yazıldı. Ayrı Play oturumunda tekrar yükleme: 7 altın, 2 elmas (yalnız veri katmanında bir devam testi), her stok2, qa_blue görünüm kimliği, ses kapalı/.4/titreşim kapalı. Aynı işlemler tekrar harcatmadı. Bu fan oynanışı veya yeni görünüm modeli testi değildir.
- QA kayıtları `docs/evidence/S16/native-profile` altında ayrı dizindeydi; üretim sahnesinde directoryOverride boş, test bakiyesi aktarılmadı. Son üretim-dizin oturumunda dosya yokluğu 0altın/3elmas/3stok olarak açıldı. Son ekran SavedBalance.png bunu gösterir.
- 24.000×.05sn ortak adımla 1200 aktif saniye, 5253.75m, 20 origin değişimi, 162 plan/161 tamamlanan olay,179su,210altın. Tehlike olayları S15 ile birebir aynı; kayıt/yağmur değişikliği tehlike akışını değiştirmedi. Oluşturulan yol50/çevre18/su10/araç4/dalga2 bounded kaldı. Bu hızlandırılmış PC kontrolüdür, gerçek zaman telefon/FPS ölçümü değildir.
- 540×960,360×800,320×960,960×540: iki pointer, gesture başına tek komşu şerit, eski drag reddi, sağ alt bar/raycast, birikim metni/safeArea geçti. Screenshot Türkçe metin ve kart yerleşimini gösteriyor.
- 949 meta/kaynak kontrolünde 0 hata/0 uyarı; missing script0. Tek session/profile/health/boost/coin/traffic/director. Kayıtlı sahnede runtime pool çocukları0; QA override yok. Yeni console hata/uyarı0; geçmiş temizlenmedi. Play durmuş, 540×960, autoTick/background kapalı, commit/push yok.

Kanıtlar: `S16/VERIFICATION_SUMMARY.json`, `edit-final.json`, `play-final.json`, `native-save.json`, `cold-load.json`, `long-run.json`, `scene-final.json`, `meta.json`, `console-final.json` ve `SavedBalance.png`.

Telefon/Android build/release, cihaz performansı ve insan denge onayı açık; S01/S24 ve S19/S20 final sanat tamamlandı sayılmaz. Sonraki bağımsız görev S17: altınla stok/görünüm mağazası ve atomik harcama bağlantısı.
'''
(R/'docs/evidence/S16_KALICI_KAYIT.md').write_text(report,encoding='utf-8')
p=R/'PROJE_PLANI.md';s=p.read_text(encoding='utf-8').replace('active_task: S16','active_task: S17').replace('next_task: S16','next_task: S17').replace('last_completed_task: S15','last_completed_task: S16').replace('sanat ve S02-S15 dosyalari','sanat ve S02-S16 dosyalari');s=s.replace('`6 * aktifSaniye`','`1 * aktifSaniye` (S16 kullanıcı değişikliği)')
lines=s.splitlines();lines=[('last_session_summary: S16 PC tamamlandı: yağmur1ham/sn;kalıcıgold/gems/5stok/görünüm/ayar,atomikyazım+yedek/bozukkurtarma/şema/IOret/tekRunişlemdefteri.295Edit+78Play(önceki278+74dahil).Native7altın/3→2stok/ayrıPlaycoldload7altın2elmas/ayar;4oran/ikiPointer.5253.75m/162plan161tamamlanan/179su/210gold,S15exacttehlikereplay.949meta0/0,missing0,yeniconsole0/0;Playdurmuş/tickbackgroundkapalı,kayıtlı. SonrakiS17;telefonAndroid/release/finalsanataçık,commitpushyok.' if line.startswith('last_session_summary:') else line) for line in lines];s='\n'.join(lines)+'\n';s=s.replace('| S16 | Yerel kayıt, işlem tekrarı koruması ve yeniden açılış | IN_PROGRESS | docs/plans/S16_KALICI_KAYIT.md |','| S16 | Yerel kayıt, işlem tekrarı koruması ve yeniden açılış | DONE | docs/evidence/S16_KALICI_KAYIT.md;295Edit+78Play,ayrıPlaycoldload/7altın/3→2stok/yedek-IO-tekharcama,949meta0/0 |')
s+='''
### 23 Kasım 2026 — S16 kalıcı kayıt ve hafif yağmur tamamlandı

- Kullanıcı son isteğiyle yağmur 6→1ham can/sn oldu; kuruma6sn/1can,5s yan bütçe,koruma/hasar/menzil değişmedi. Native .4s yan=.4kaybı;100/200/forced5/ölüm ve önceki şemsiye lifecycle testleri geçti.
- ProfileStore+PlayerProfileController/PlayerProfileRoot tek kalıcı profil:gold/gems/5stok/görünüm/ayar. UTF8şema1,aynıklasörde tmp+flush+replace/bak,bozukkarantina,yedek/varsayılan,yenişemasaltokunur. GüncelRun/mask/commit/runGold/continue ve purchase highwater tekrarı engeller. Girişte3/aktifte2,kalıcıgateönceyazar/Runningöncesibildirimyok;IOhatasındastokharcamaz. Para farkı coinChanged'da,UIbirikimvekoşualtınıayrı.
- Nativegerçek7pickup7birikim,ayrıPlaycoldload7gold/2gems/5stok2/qa_blueid/sesfalsevolume.4/hapticsfalse;tekrareskişlemdebitret. QAelmasişlemi veri katmanında;fanvekozmetikgörünümüeklenmedi. QAoverride finalsource/sahnede boş;sonüretimdosyayokluğu0/3/3defaultlaaçıldı. SavedBalance.png yeniPCkartı.
-295Edit+78Play,önceki278+74dahil. Rain3RED/profile8RED/eksikalan4RED→GREEN;runtime4yenitestilkGREEN. TekbağımsızincelemeeksikskalerbozuklukP2buldu,zorunlukökalanlar+dörttestleonarılıptamtakımtekrar geçti. Dosyafailure/backup/corrupt/future/schema0/clone/idempotenceörnekleri gerçektempdosyalarla sınandı.
-1200aktifs/5253.75m/20origin/162plan161tamamlanan/179su/210gold,S15eventsbirebiraynı;boundedpoolkorundu.4PCoranıbar/swipe/ikiPointer/birikimmetnisığmageçti.949meta0/0,missing0,tekownerler/source/sahnebağlı,yeniconsole0/0,geçmişsilinmedi. Playdurmuş/540x960/tickbackgroundkapalı/kayıtlı/commitpushyok.
- Rapor docs/evidence/S16_KALICI_KAYIT.md ve S16/VERIFICATION_SUMMARY.json. YerelJSONgerçeködeme güvenliği değildir;backupöncekicheckpointtir. S16PCDONE,sonrakiS17mağaza. S18fanUI/S22ayarmenüsü/telefonAndroidreleaseFPS/insandenge/finalsanataçık.
''';p.write_text(s,encoding='utf-8')
p=R/'AGENTS.md';s=p.read_text(encoding='utf-8');section='''
## S16 sonrası güncel devam — önceki yağmur oranını geçersiz kılar

- S16 PC DONE; sıradaki S17 mağaza. PROJE_PLANI.md ve docs/evidence/S16_KALICI_KAYIT.md esas. Kullanıcı yeni isteği: açık üstten yağmur **1 ham can/sn**, eski6/sn tarihseldir. WeatherTimeline.ExposedLossPerSecond tek oran;kuruma6sn/1ham,5sn limit,sıçrama hasar/menzil değişmez. Swipe-only/sağaltbar/VisualRoot ve s15-denser-v1/74FOV korunur.
- PlayerProfileController tek kalıcı profil sahibi,Boost'tan önce yükler. ProfileStore Current clone;gold/gems/5stok/appearance/unlocked/sound-volume-haptics saklanır. Default0altın/3testelması/3stok/defaultgörünüm. RunCoinWallet koşu altınıdır;kalıcıgold yeni run-total yüksekliğinin farkıyla artar. KarebaşınaI/O yok;coin/stok/ayar olaylarıvepause-focus-quitflush. Aktif koşu pozisyonu coldresume edilmez.
- ProfileFileRepository Application.persistentDataPath/StayDry/profile.json;UTF8schema1,tmpFlush(true)+File.Replace/bak. Bozuk dosyayı karantinaya al,yedek veya varsayılan;orphan.tmp commit sayılmaz,yenişema üzerineyazılmaz. Zorunlu kök alanlarını kaldırma:JsonUtility missing economic scalars'ı sessizcevarsayılanayapar. Backup önceki checkpoint;yerelJSONgerçekpara güvenliği değildir.
- S15gate şimdi önceProfileStore.CommitStart disk,sonraInventory.TryCommit(false),Running,Publish sırasıdır. IOret stokdüşürmez. RunId/mask/startCommitted/runGold/continueUsed ve monotonpurchaseid boundedtekrarkorumasıdır. S17satınalma sonrası hemkalıcıstoğu hem runtimeinventoryyi tekgerçekişlemle eşitle;yanlızyüzeyi veyaikicüzdanıayrıayrıdeğiştirme. Görünümkimliği verisi hazır;S17UI/S18FanUI/S22ayar menüsü henüz yok.
-295Edit+78Play,önceki278+74dahil;native7altın/3→2stok/ayrıPlaycoldload7gold2gems/ayar,4oranikiPointergeçti.5253.75m/162plan161tamamlanan/179su/210gold,S15hazardeventsaynı.949meta0/0,missing0,yeniconsole0/0. RunLoop kayıtlı/Playdurmuş/540x960/tickbackgroundkapalı;QAoverrideboş,commitpushyok. Telefon/Android/release/FPS/S23insandenge/S19S20finalsanataçık.

''';s=s.replace('# Kuru Kal proje çalışma kuralları','# Kuru Kal proje çalışma kuralları\n'+section,1);p.write_text(s,encoding='utf-8')
p=R/'denge-ayarlari.json';d=json.loads(p.read_text(encoding='utf-8-sig'));d['status']='S16 PC complete: side rain1raw/s by latest user choice; persistent profile/atomic stock debit/coin bank/backup/replay guards;295Edit+78Play,next S17. Phone/Android/final art open.';d['proposedTuning']['localProfile']={'schema':1,'relativePath':'StayDry/profile.json','initialGold':0,'initialTestGems':3,'initialStockPerBoost':3,'defaultAppearance':'default','soundEnabled':True,'volume':1,'hapticsEnabled':True,'activeRunPositionResume':False,'atomicReplaceAndPreviousBackup':True,'futureSchemaReadOnly':True,'realMoneySecurity':False};p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
p=R/'docs/plans/S16_KALICI_KAYIT.md';s=p.read_text(encoding='utf-8').replace('- [ ]','- [x]').replace('Runtime lifecycle/IOret/coldload/aynırunreenable/güncelprofilUI testleri RED→GREEN.','Runtime lifecycle/IOret/coldload/aynırunreenable/güncelprofilUI testleri ilk çalıştırmada GREEN.');s+='''

Sonuç: PC_DONE,295Edit+78Play. Rain3RED/Profile8RED;reviewrequiredfields4RED→GREEN. Nativecold7altın/2elmas/5stok2/ayar,1200aktifsS15exacthazardreplay,4oran,949meta0/0. Ayrıntı docs/evidence/S16_KALICI_KAYIT.md. Ruling: incelemedeki eksik alan hatası için yalnız kök JSON anahtarlarını zorunlu say;varsayılan scalar kabul etme. Backup son işlemi geriye alabilir;bu sınırlama raporda. S17/S18/S22 UI eklenmedi. Playdurmuş/üretimQAoverrideboş/tickbackgroundkapalı;sonrakiS17.
''';p.write_text(s,encoding='utf-8')
p=R/'ArtSource/Production/DEVAM.md';s=p.read_text(encoding='utf-8');s='''# Güncel yön: S17

S16PC kalıcı profil tamamlandı;295Edit+78Play. Son kullanıcı kararıyla yağmur1ham/sn. Altın/elmas/stok/görünüm/ayar kaydolur;aynıişlemikinci kezharcamaz,yedek/bozukkurtarma vardır. Native7altın/3→2stok/ayrıPlaycoldloadve4oran geçti. Mevcut sanat/VisualRoot,swipe/sağbar/yoğuntrafik korunur. SonrakiS17mağaza;S18fanUI/telefonAndroid/finalsanataçık. PROJE_PLANI.md ve docs/evidence/S16_KALICI_KAYIT.md güncelkayıt;alttakinotlartarihseldir.

'''+s;p.write_text(s,encoding='utf-8')
p=R/'ArtSource/Production/STATUS.json';d=json.loads(p.read_text(encoding='utf-8-sig'));d['next']='S16 PC persistence complete;295Edit+78Play. User side rain now1raw/s. Native cold-load gold/gems/stocks/settings;stable art roots and swipe/lower-right bar retained. Next S17 shop. Phone/Android/final art remain open.';p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
p=R/'README.md';p.write_text('''# StayDry / Kuru Kal

Android hedefli, yağmurlu şehirde geçen tek oyunculu 3D sonsuz koşu demosu. S16 PC doğrulaması tamamlandı; sıradaki S17 mağaza. Android derleme/telefon ve final sanat doğrulaması açık.

## Projeyi açma

Unity Hub → Add project from disk → depodaki `StayDry` klasörü. Unity **6000.3.28f1**, URP **17.3.0**, Input System **1.20.1**, Pipeline **1.0.1**. Oyun sahnesi `StayDry/Assets/StayDry/Scenes/RunLoop.unity`.

Play ile hazırlık ekranı açılır. İstenen boostları seçip Koşuya başla'ya bas. Otomatik ileri koşu; sağ/sol swipe bir komşu şerit değiştirir. PC'de A/D veya sağ/sol oklar; şemsiye sağ alttaki sürükleme barı veya Q/E. Space duraklatır, R hazırlığı açar. İleri/geri controller yoktur.

Şemsiye yandayken yağmur saniyede1can götürür; toplam yan bütçe5sn. Altın, elmas, stok ve görünüm/ayar verileri `Application.persistentDataPath/StayDry/profile.json` içine kaydolur. Koşu altını ile toplam birikim ayrıdır. Girişte seçili stok harcanmaz, aktif koşuya geçerken birer düşer. Yerel kayıt gerçek ödeme güvenliği değildir.

## Proje belgeleri

- [Çalışma kuralları](AGENTS.md)
- [Şartname ve ilerleme](PROJE_PLANI.md)
- [S16 kayıt ve doğrulama raporu](docs/evidence/S16_KALICI_KAYIT.md)
- [Referans analizi](docs/REFERANS_ANALIZI.md)
- [Denge ayarları](denge-ayarlari.json)
- [Görsel/model rehberi](docs/GORSEL_MODEL_URETIM_REHBERI.md)

Mevcut karakter/araç/çevre sanatı geçicidir; davranış kökü ve VisualRoot ayrımıyla değiştirilebilir. Geliştirme ayrı ders programı yerine uygulama sırasında kısa açıklamalarla sürer.
''',encoding='utf-8')
print('S16 records updated and evidence assertions passed;295Edit+78Play,949meta,scene saved,console clean.')
