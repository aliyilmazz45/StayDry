# S07 — aktif birikinti, dalga ve tek isabet (PC)

22 Kasım2026. Mevcut Unity6000.3.28f1, URP17.3.0 ve paketler korundu. Sanat yeniden üretilmedi; RD_Puddle1, FX_SplashSculpt, VH01_Car ve VH02_Minibus mevcut teslimden kullanıldı. RunLoop başlangıç yedeği S07/before altında. Commit/push yok.

## Uygulama ve kurallar

- Puddle yalnız aktif/same-side birikintinin boyuna aralığını hareket ederek kesen araç segmentinden dalga üretir. Araç pass kimliği aynı birikintide bir kez işlenir. Kuru yol, yanlış taraf, durma veya alan dışı geçiş dalga çıkarmaz. Yeni koşuda kayıtlar temizlenir; geç/yabancı koşu olayları kabul edilmez.
- SplashWave, enine ilerleyen sınırlı su bandı ve birikinti hizasında3m boyuna alan olarak modellenir. Oyuncunun iki gerçek fiziksel konumu ile dalganın aynı zaman aralığındaki hareketi birlikte kesilir. İki uç noktada temas yokken arada olan çarpışma da yakalanır; farklı zamanlardaki mekânsal kesişimler yanlışlıkla birleştirilmez.
- Araç/şerit ham hasar tablosu18 örneğin tamamında korunur. Motor1, otomobil2, minibüs3 şeride ulaşır; minibüsün uzak şeridi10'dur. Gerçek x ve CharacterController yarıçapı kullanılır. Gövde iki hasar bölgesine değerse kaynak tarafa yakın yüksek tek miktar alınır, toplam veya boşluk oluşmaz. Geometrik sınırda teğet de aynı kapsayıcı kurala uyar.
- Her wave yalnız bir kez tüketilir. Aynı dalgadan50 ayrı tekrar çağrısı veya geri hareket/şerit geçişi ikinci hasar vermez. Parçacık/model/renderer sayısı sağlık hesaplamaz. Dalga süresi bitene kadar veri tutulur; S08 rezervasyon bunu okuyabilecek.
- RunSessionController.AfterStepped aynı ortak tick'in hareket ve şemsiye hesaplarından sonra teması çözer. Runner önceki gerçek x/z mantıksal örneğini saklar; origin kayması bu örneği bozmaz. Yeni bağımsız aktif oyun saati yok.
- Şemsiye SplashMultiplierAt(temasZamanı,kaynakTaraf) ile filtrelenir. Aynı büyük tick'te5sn sona erse de daha önce gelen su korumalıdır, sonraki su korumasızdır. Son kayıp yalnız RunHealthController.ApplyDamage'a gider. Yağmur/kuruma henüz yok; bu sonuçlar yalnız sıçrama içindir.

## Sahne ve değiştirilebilir görünüm

- Puddle.prefab, SplashWave.prefab, SplashWorld.prefab ve S07PreviewScenario.prefab kaydedildi; RunLoop Inspector referansları bağlı. Tek SplashWorld, iki birikinti, mevcut session/runner/health/umbrella sahipleri var.
- Mantık kökü ve görsel VisualRoot/VisualSlot ayrı. Dalga sunumu shapeRoot altında ölçeklenir, temas/damage callback'i yoktur. Puddle ve dalga görünümü tekrar yerleştirilirken wave kimliği/consumed kaydı ve sağlık korundu. Bu, final sanat/retopoloji onayı değildir.
- Solda24m birikintide yaklaşık8s otomobil; sağda60m birikintide yaklaşık20s minibüs kontrollü geçer. Aynı anda karşı yolda başka araç yok. Bu yalnız development fixture'dır; S08 trafik üreticisi ve rezervasyon uygulanmış sayılmaz. Release kod yolu fixture'ı kapatır; release build çalıştırılmadı.
- Su hızı4m/s, kalınlığı.6m, birikinti boyu3m ve yerleşimler test önerisidir. Fiziksel sıvı simülasyonu yok; mevcut su heykeli geçici bant sunumudur. Yalnız yaya alanındaki dalga ilerlemesi modellenir. Son sanat/VFX S19/S20'dedir.

## Doğrulama ve inceleme

- İlk30 saf testte21 beklenen başarısız/9pass; uygulama sonrası114 EditMode geçti. İlk5 yeni entegrasyon testi başarısızken20 eski test geçti; uygulama sonrası25/25 PlayMode başarılı oldu. İlk dar OR filtresi0 test bulduğu için tam küme çalıştırıldı;0 test başarı sayılmadı.
- Bağımsız salt okunur inceleme bir P2 yakaladı: otomobilin dış erişim sınırında ilk geometrik temas Floor ile0 hasara atanıp aynı büyük step'teki sonraki10 hasar kaçıyordu. İki regresyon RED oldu: tek büyük step/küçük stepler eşitliği ve tam menzil teğeti. Hasar aralıkları wave clipping gibi kapsayıcı yapıldı; kaynak taraftaki tek miktar ve1e-9 tolerans kullanıldı. Menzil/hasar tablosu değiştirilmedi.
- Son116/116 EditMode ve25/25 PlayMode başarılı. Faz/pause/disable/yanlış run/reset, aynı dalga tekrarı, sağlık ve şemsiye alt-kare sınırı ile eski saat/hareket/kamera/input regresyonları dahil. Son derleme0 hata/uyarı. Kritik bulgu yok, P2 regresyonla giderildi.
- Gerçek sahne ortak saati/kareleri ilerledi. Doğal8s geçişinde orta şerit otomobil ham10→10, H90; doğru sol bar korumasıyla10→yaklaşık3, H97; yanlış sağ korumayla10→10, H90. Sonraki sağ minibüste20→yaklaşık6 oldu; önceki90 can yaklaşık84'e indi. Farklar float .7 katsayısının1e-7 mertebesinde saklanmasından; HUD düzgün yuvarlar.
- İlk isabetten sonra gerçek sol hareket kontrolüyle geri gidildi; minimum mantıksal z ilk temas konumundan daha düşük oldu. H90 ve isabet sayısı1 kaldı. Pause aktif saati ve sağlığı sabit tuttu. Birikinti kuru yapılınca araç geçmesine rağmen0dalga/0isabet/H100 görüldü. Yeni koşularda sayaçlar resetlendi.
- Sahne kanıtı araç/oyuncu konumunu ışınlamadan üretildi. QA script'i doğru zamanda gerçek bar/move ExecuteEvents handler yoluna sentetik pointer gönderdi ve ilk isabetten sonra fotoğraf için pause yaptı. Pause barı bırakır; korumalı görüntü pause sonrası şemsiyeyi üstte gösterebilir. Bu fiziksel telefon/dokunma testi değildir.
- SplashCar.png, SplashMinibus.png ve SplashProtected.png gerçek sahne görüntüleridir. Tam meta/script taraması799 dosyada0 hata/0 uyarı. Final sahne/prefab bağları, varsayılan ıslak iki birikinti ve su görsellerinde collider0 denetlendi. Sol kontrollerin540x960 gerçek Canvas raycast'i geçti. Yeni console error yok; eski loglar silinmedi. Sahne kayıtlı, Play durmuş; auto-tick/background override kapalı.

Ham test/derleme/scene/live-cycle/konsol sonuçları S07/ altında, makine özeti S07/VERIFICATION_SUMMARY.json. Uygulama planı docs/plans/S07_BIRIKINTI_DALGA.md.

## Sınırlar ve sonraki iş

S07 PC tamamlandı. Telefon/iOS/Android ergonomisi ve Android build/performance yapılmadı; S01/S24 açık. Gerçek trafik üretimi/rezervasyon S08, sonsuz segment/pool/origin otomasyonu S09, yağmur/kuruma S12, stok/tüketim S14, fan/elmas S18 ve final sanat/VFX sonraki kapsamdır.100m test sokağı koruması kalır. Su bandı ve kapsülün tick içinde doğrusal hareket varsayımı kullanılır; kare süreleri ve son görsel okunabilirlik cihazda ayrıca ayarlanacak.

Sonraki S08, development fixture'ın yerine tek trafik yöneticisi kurar. Otomobil/minibüs iki yolu; motor kendi yolunu, motor çifti iki yolu birlikte rezerve eder. Araç geçse bile dalga bitmeden rezervasyon serbest kalmaz. Araç hareketi world.SubmitVehicleSweep(runId,passId,kind,side,öncekiZ,yeniZ,öncekiAktifSaat,yeniAktifSaat) üzerinden mevcut dalga üretimine bağlanır. Tek hasar ve kapalı/kuru birikinti kuralları korunur.
