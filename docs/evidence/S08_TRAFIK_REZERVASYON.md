# S08 — üç araç profili ve iki yol rezervasyonu (PC)

22 Kasım2026. Mevcut Unity6000.3.28f1/URP17.3.0 ve paketler korundu. S07 sahne/world prefab yedeği S08/before altında. Yeni sanat/hesap/paket yok; commit/push yapılmadı.

## Çalışan sistem

- TrafficController tek runtime trafik sahibidir. TrafficReservations, iki bağımsız motor veya atomik motor çifti dışında iki yolun birlikte kullanımını reddeder. Otomobil/minibüs her iki yolu, tek motor kendi yolunu, çift motor iki yolu birlikte rezerve eder. Aynı tarafta araç yığını yoktur.
- Bir rezervasyonun canlı araç tarafları ve son ilişkili wave.EndTime'ı ayrı tutulur. Araçların hepsi gitmiş ve son dalga zamanı geçmiş olmalıdır. Dalganın tam son anında kilit hâlâ kapalıdır. Dalga erken bitse bile araç varsa açılmaz. Kuru geçişte araç bitişi yeterlidir. Reddedilen istek otomatik kuyruklanmaz.
- Her kabul yeni grup ve geçiş kimliği üretir. Motor çifti iki farklı pass kimliğiyle tek grup alır; yarım rezervasyon oluşmaz. SplashWave.PassId, gerçek Puddle üretiminden manager'a taşınır. Model adıyla eşleştirme yapılmaz; bir araç farklı birikintileri geçince grubun son dalga süresi uzar.
- Araçlar Stepped ortak aktif saatiyle analitik segment gönderir; S07 AfterStepped temas çözümü korunur. Yüksek hız/büyük delta, arada geçilen suyu kaçırmaz. Trafik ve su/sağlık için ikinci saat veya yeni hasar callback'i kurulmadı.
- Motor14/otomobil12/minibüs10m/s sabit başlangıç hızlarıdır; S11 rampası henüz yok. Araçlar kamera önünden oyuncuya yaklaşır. İstek en az2.2s hazırlık ve6.5m/s aday maksimum oyuncu ileri hızıyla bağıl mesafe denetiminden geçer. Kamera/rota/offset zarfının kapsamlı adaleti S10/S23'te kalır; yalnız spawn mesafesi ölçümünü nihai okunabilirlik saymıyoruz.
- Pause/loss aktif ilerlemeyi durdurur. SameRun enable/disable dalga rezervasyonunu ücretsiz silmez. Disable, henüz gelen araçları iptal eder; tekrar açınca görünmeyen geçmiş hareket hasar olarak oynatılmaz. Yeni/missed RunId actor/token/counter temizler.

## Prefab ve sahne

VehicleMotorcycle, VehicleCar, VehicleMinibus davranış prefabları mevcut VH03/VH01/VH02 modellerini VisualSlot/VisualRoot altında kullanır. TrafficPass kimlik/hız/taraf/konum sahibidir; TrafficVehicleView yalnız sunumu ve animasyonun pause hâlini izler. Modellerde fizik collider'ı yok; görsel değiştirme pass/kind/rezervasyon/can verisini değiştirmez.

TrafficRoot.prefab ve sahne session/runner/splash referansları bağlı. Eski S07DevelopmentScenario silinmeden kapatıldı. Tek sonlu development istek kaynağı TrafficSequencePreview var: yaklaşık4s/24m soldan motor,16s/60m sağdan motor,24s/84m soldan otomobil. İlk iki olay ters taraflı tek motordur.24/60m'de iki taraflı,84m'de sol olmak üzere5 aralıklı birikinti var. Bu sıra S10 rastgele/desen seçicisi veya sonsuz üretim değildir; minibüs/motorçifti API ile ayrıca doğrulandı.

## Doğrulama

- İlk60 saf testin tamamı RED oldu;49'u7 desenin bütün sıralı ikililerini kapsar. Uygulama sonrası tüm176 EditMode başarılı. Altı S08 entegrasyon testinin ilkinde5fail/1pass vardı; ardından31/31 PlayMode başarılı oldu. Kullanıcının ek isteğiyle176+31 kümesi yeniden çalıştırıldı ve yine geçti.
- Araç gittikten sonra su kilidi, dalga erken biterken araç kilidi, motor çifti atomikliği, son wave max zamanı, yanlış/tekrar exit, token yeniden kullanımı, boş/NaN/geri saat, kuru geçiş, pause/disable/reset ve yüksek hız test edildi.100m/s test aracı tek büyük adımda birikintiyi atlamadı; ham10 kayıp doğru sağlık sahibine ulaştı.
- Bağımsız salt okunur inceleme kod/source/scene audit'ini tamamladı; kritik/önemli bulgu yok. Testleri reviewer değil root çalıştırdı. İlk reviewer denemesi kota nedeniyle yarım kaldı; kullanıcı limit sıfırlayınca aynı inceleme tamamlandı.
- Gerçek normal akış:30 aktif saniyede3 grup kabul edildi,0 red, son durumda0 araç/yol açık, H90. Geçişler toplam4 farklı puddle-wave üretti; su başına tek hit kuralı sürdü. Motor, minibüs, otomobil ve çift motor gerçek GameView'da görüntülendi.
- Minibüs QA akışında t≈4.7504s'te0 araç varken1 rezervasyon/Both ve aktif dalga vardı. Karşı motor isteği false oldu. t≈4.9790s'te dalga bitince None; yeni sağ motor isteği true ve Right oldu. QA için bu manuel erken geçiş player'ı hedef puddle hizasında tutmadığından hasar0 olması beklenir; bu akış rezervasyonu sınar, zorunlu hasar üretmez. Normal finite car akışı gerçek oyuncuya10 hasar verdi.
- Motor çiftinde2 ayrı pass/iki motor ve Both görüldü; otomobil isteği reddedildi. İkisi ve dalgaları bitince0 araç/None oldu. Altı tek yönlü profil ve motor çifti toplam7 profil gerçek sahnede doğru road mask,1/2 araç ve kamera frustum'unda Renderer ile ölçüldü. Sonuçlar live-cycle.json içindeki profiles alanındadır.
- Duraklatmada saat ve araç z sabit. Canlı motorun modeli otomobil modeliyle değiştirilip geri alındı; pass ID/kind, rezervasyon ve can aynı kaldı. Source modellerde renderer var/collider0. Bu, final sanat veya farklı rig uyumu onayı değildir.
- Tam meta/script taraması822 dosyada0 hata/uyarı. Son derleme güncel/0 hata/uyarı; tam testler gerçek yeniden koştu. Scene/source kontrolleri1manager,5 benzersiz ıslak puddle,3 model,0vehicleCollider,0missingScript ve kapalı eski fixture doğruladı. Son console cursor616 sonrası yeni error/warning yok.540x960'a dönüldü; sahne kayıtlı, Play durmuş, auto-tick/background kapalı.

TrafficMotorcycle.png, TrafficCar.png, TrafficMinibus.png, TrafficMotorPair.png ve WaveReservation.png gerçek Play görüntüleridir. QA görünüm için aktif saatte pause eden geçici runtime hook ve açık API istekleri kullanır; bu hook'lar sahneye kaydedilmedi. Fiziksel telefon testi değildir. Makine özeti S08/VERIFICATION_SUMMARY.json; önceki adımların ek kontrolü S08_ONCEKI_ADIM_KONTROLU.md.

## Devam ve sınırlar

S08 PC tamamlandı. S09 sonsuz yol/pool/origin otomasyonu, S10 kapsamlı desen/görünürlük/rota adaleti, S11 hız rampası, S12 yağmur/kuruma, S14 stok ve S18 fan devamı bekliyor. Test sokağının100m koruması henüz kaldırılmadı. S01/S24 cihaz/Android ve S19/S20 final sanat açık. Release build/donanım performansı ölçülmedi. Sonlu preview source release'te kapanır; gerçek S10 üreticisi yapılmış sayılmaz.

Sonraki S09: yol/çevre/puddle ve araç/dalga havuzlarını, geri erişim+kamera payıyla güvenli geri almayı kur; sınırlı aktif nesne sayısı ve origin kaydırma doğrula. Pass/grup/wave kimliği ve rezervasyon, görsel veya pool yeniden kullanımı yüzünden sıfırlanmamalı. Puddle.Definition şu an önbelleklenir; yeni mantıksal segment için yeniden yapılandırma ve benzersiz kimlik açık API ile yapılmalı.
