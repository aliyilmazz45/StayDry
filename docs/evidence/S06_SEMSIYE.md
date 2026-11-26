# S06 — şemsiye yön, süre ve ortak bekleme (PC)

22 Kasım2026. Mevcut Unity6000.3.28f1/URP17.3.0/uGUI2.0.0/InputSystem1.20.1 korundu. Yeni paket veya sanat üretimi yok. Başlangıç sahne/prefab kopyaları S06/before altında saklandı; önceki yerel işler korunur.

## Çalışan davranış

- UmbrellaState tek mekanik sahibidir: Overhead, HeldLeft, HeldRight, Cooldown. Kullanılan aktif süre5s ile sınırlıdır; yön değiştirme sayacı sıfırlamaz. Bırakma/merkez veya zorunlu dönüş, kullanılan süreye göre ortak beklemeyi başlatır.
- Bekleme `clamp(.5+.8*t,.8,4.5)*(1-reduction)`.0.25/.5/1/2/5s kullanımlarında temel .8/.9/1.3/2.1/4.5s; %20 kısaltmayla .64/.72/1.04/1.68/3.6s. Büyük delta artanı beklemeye aktarır; aynı tick'te yeni yan kullanım başlatmaz.
- Eski basılı konum cooldown sonunda kendiliğinden açılmaz. Nötr veya bırakma ve ardından yeni yana giriş gerekir. Bekleme içinde nötrden tekrar yana gidilip basılı kalınırsa bu komut kuyruklanmaz. Bekleme bittiğinde zaten nötrse sonraki yeni yana giriş kabul edilir.
- UmbrellaController RunSessionController.Stepped/ActiveDeltaSeconds tüketir; bağımsız oyun saati yok. Pause/loss/focus/input reset tutuşu bitirir ve kullanılan sürenin beklemesini korur. Pause aktif saati dondurur; aynı koşuda tekrar açmak beklemeyi silmez. Yeni koşu ve kaçırılmış yeni kimlik resetlenir.
- IReadOnlyUmbrella tüketicilere yön/koruma/süre sunar. SplashMultiplier aynı tarafta temel .30, %80 koruma verisiyle .20; ters tarafta1. Overhead/cooldown normal yağmuru engeller. Partial açı yeni hasar yüzdesi yaratmaz.
- Mevcut eşikler/deadzone korunur. Görsel, controller.VisualAxis üzerinden sürekli0..±50derece eğilir. Koruma eşikle yönlü kalır. Bekleme/zorunlu dönüş nötr kilidinde görsel baş üstündedir. Bar thumb'u girdi niyetini gösterir; durum yazısı gerçek mekanik ve kalan süreyi gösterir: hazır, sol/sağ+süre, bekle+süre veya merkeze getir.
- Mevcut Umbrella/LeftControls prefabları ve RunLoop bağlantıları API ile düzenlendi. TiltPivot/VisualRoot/VisualSlot sabit; modelin çocuk adı veya mesh sırası mekanik sahibi değildir. Yazının açık renk yolda okunması için raycast almayan koyu arka plan eklendi.

## Testler ve düzeltmeler

- İlk26 saf durum testi24 başarısız/2 başarılı RED; uygulama sonrası tüm84 EditMode başarılı. Tablo10örnek,5s/yön/overshoot/neutral-kuyruk/koruma/boost verisi/geçersiz girişler kapsandı.
- İlk4 controller entegrasyon testi RED oldu, uygulama sonrası önce18/18 PlayMode geçti. Ek test input bileşeni kapalıyken aktif bekleme saatinin donduğunu yakaladı (.5 beklenirken .9); early return yerine nötr girdiyle aktif step devam ettirildi.
- Bağımsız salt okunur son inceleme bir P2 buldu: EffectiveSide'a doğrudan bağlanan görsel üç sabit açıya dönmüştü, şartname sürekli açı istiyordu. Regresyon önce .4bar/-20derece beklerken-50 buldu. VisualAxis ortak mekanik step'te sınırlandırıldı; .2/.4/1bar için10/20/50derece ve forced/cooldown/latch için0 doğrulandı. Koruma yüzdesi ayrık kaldı.
- Sonuç84/84 EditMode ve20/20 PlayMode başarılı. Eski sağlık, saat, hareket, kamera ve çift pointer regresyonları dahil. Son derleme0 hata/0 uyarı. Bağımsız incelemenin P2'si RED→GREEN ile giderildi; kritik bulgu yok.

## Gerçek sahne kanıtı

- Gerçek kare ilerlemesi `frames.json` ve `frames-caption.json` ile ölçüldü; yalnız Play'e girilmiş olması kanıt sayılmadı.
- ExecuteEvents ile gerçek sol barın pointerDown/drag/up handler yoluna602 pointer niyeti verildi; klavye sıfırları bu touch niyetini ezmedi. Bu fiziksel parmak/donanım testi değildir.
- Son döngüde HeldLeft kullanılan .809s→HeldRight2.422s; yön değişimi sayacı sıfırlamadı. Basılı sağ niyet sürerken UsedSeconds tam5'te Cooldown, gerçek açı0, yağmur koruması açık oldu.4.5s bekleme başlangıcı birim testinde tam; canlı örneklemede geçen karelerden sonra3.808s kaldı.
- Cooldown bitince Overhead, inputSide1, açı0 ve `MERKEZE GETİR` görüldü. Eski Drag aktive etmedi; Center→Right yeni kullanımı başlattı. Pause sırasında aktif saat19.22280091699 ve bekleme1.693276719 aynı kaldı; resume beklemeyi ilerletti. Yeni kimlik kullanılmış süre/beklemeyi0'a indirdi. Komutla aynı karede alınan caption bir önceki LateUpdate metnini içerebilir; ekran kanıtları sonraki gerçek karelerden alındı.
- Gerçek şemsiye VisualSlot görünümü tekrar yerleştirildi; controller/state nesnesi, run kimliği ve TiltPivot korundu. Yeni mesh/rig kalitesi veya farklı tasarım onayı anlamına gelmez.
- 540x960,360x800,320x960,960x540: iki kontrol solda, ayrı, safe area içinde, gerçek Canvas raycast hedefleri doğru. Kontrast arka planı sonrası son540x960 raycast tekrar geçti; arka plan raycastTarget=false. Son görünüm540x960.
- `UmbrellaHeld.png`, `UmbrellaCooldown.png`, `UmbrellaNeutral.png` gerçek sahne görüntüleridir. Son tur console cursor455 sonrası yeni error yok, groundTruth consoleErrors0. Eski kayıtlar silinmedi.
- Tam meta/script taraması772 dosyada0 hata/0 uyarı. Son API ile düzenlenen caption sonrası ayrıca RunLoop ve ilgili prefablar için missingScripts0 ve bağlar doğrulandı: tek controller, kaynak prefab içi view/controller ve sahne bar/session/input referansları doğru. RunLoop kayıtlı, Play durmuş, auto-tick/background override kapalı.

Ham test/derleme/konsol/layout/sahne ve canlı döngü sonuçları `S06/` altındadır. Uygulama planı `docs/plans/S06_SEMSIYE.md`; makine özeti S06/VERIFICATION_SUMMARY.json.

## Açık kapsam ve devam

S06 PC tamamlandı. Fiziksel iOS/Android parmak ergonomisi/notch/performans ve Android build yapılmadı; S01/S24 açık. H/K test hasarı ham geliştirme kaynağıdır, şemsiye filtresine bağlanmadı. Gerçek sıçrama/birikinti S07, trafik S08, yağmur/kuruma S12, stok/tüketim S14 ve fan/elmas S18 işidir. +%10 koruma/%20 bekleme verisi sınandı; envanter uygulanmış sayılmaz. Sanat geçici,100m test sokağı koruması S09'a kadar sürer. Commit/push yapılmadı.

Sonraki S07: aktif birikinti/araç zamanı/oyuncu alanı kesişiminden tek dalga ve tek hasar; kuru geçişte hasar yok. Şemsiye yönünü UmbrellaController.State.SplashMultiplier(kaynakTaraf) üzerinden okuyup sonucu RunHealthController.ApplyDamage'a ilet. Sağlık veya korumayı parçacık sayısına/model adına bağlama; aynı dalgayı geri adım/şerit geçişinde tekrar işleme.
