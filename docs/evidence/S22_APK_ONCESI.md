# Kuru Kal APK öncesi kayıt

30 Kasım 2026 · `gemini` · `gemini-arcade-v4` · Unity `6000.3.28f1`, URP `17.3.0`

## Açılış ve takip kamerası

### 30 Kasım yakın takip ve Scene görünümü

Kullanıcının yatay çizgisi karakter hizasındaki yol kesiti olarak uygulandı. Kamera konumu `4,8 m` yukarı ve `11,4 m` geride, bakış payı `18 m`. 97° temel dikey açı ve dar ekran uyarlamasıyla `x=±7,5 m` kesiti üç şeritte de görünür. Eski çatı yayı konumu korunup bu kadraja 0,42 sn'de geçiliyor. 540×960 canlı koşuda araç, su ve karakter birlikte görüldü. 358 EditMode + 131 PlayMode geçti. Kamera testi 9:16, 9:20 ve 9:21 oranlarında üç şerit konumunu kontrol ediyor.

Screen Space Canvas'lar yalnızca Scene görünümünde gizleniyor. `StayDry > Show UI in Scene View` ile geri açılabilirler. Prefab ve sahne varsayılanları düzenlendiği için Play kapalı Game önizlemesinde yalnız ana ekran görünür. Play sırasında hazırlık, ayarlar ve koşu HUD'u kendi durumlarıyla açılıyor. Sıradaki görev S24 APK ve cihaz ölçümü.

Önceki açılış yayı, takip kamerasının 15,5 m geriye alınan konumunu yanal yarıçap için de kullanıyordu. Mevcut sahne değerlerinin geometrik örneklemesinde kamera `x=11,31 m`'ye çıktı. Bina cepheleri `x=10,2 m`'den başlıyor. Yeni yayda en büyük yanal konum `6,95 m`. Kamera çatının yüksekliğini geçtikten sonra yüksekliğini ev kapanana kadar koruyor ve koşu kadrajına iniyor. Ev kapısı önündeki ilk kadraj ve 1,8 sn giriş akışı yerinde.

Ev ve çatı dış sınırlarını kullanan geometrik kontrol 361 zaman örneğinde karakterin görüş hattı için en az yaklaşık `0,50 m` açıklık verdi. 9:16, 9:19,5, 9:20 ve 9:21 için karakter hizasındaki iki dış yol kenarı izdüşümde ekran içinde. 20:9 otomatik Unity PlayMode kamera testi geçti. 540×960 canlı açılış ve arka takip görüntüsü kontrol edildi. Takipte ileri konum doğrudan ortak hareketi izliyor. Yumuşatma yanal harekette, açılış yüksekliğinde ve FOV geçişinde uygulanıyor.

## Referans oyunlar ve uygulanan ritim

| Referans | Açık kanıt | Açık soru |
|---|---|---|
| Subway Surfers | Çıkış dönemi incelemesi koşu ilerledikçe hız ve tehdidin arttığını anlatıyor. Resmî web dağıtımında Las Vegas başlangıç ekranı görüldü. Poki, kendi sürümünde ilk yarım dakika civarında belirgin tempodan söz ediyor. [Pocket Gamer](https://www.pocketgamer.com/subway-surfers/review/) · [Poki](https://poki.com/tr/g/subway-surfers) | Rampa katsayısı, tavan zamanı ve engel ağırlıkları. |
| Subway Surfers City | “Subway Surfers 2” için ayrı devam oyunu incelendi. Classic Endless hızlanıyor. SYBO, katmanlı ve varyasyon kurallı parkur parçalarını, engel önizlemesini, parça ömrünü ve havuzlamayı açıklıyor. [App Store](https://apps.apple.com/us/story/id1789570918) · [Unity / SYBO](https://unity.com/resources/sybo-subway-surfers-city) | Parça seçim ağırlıkları ve hız fonksiyonu. |
| Temple Run ve Temple Run 2 | İmangi ilk oyunun düz ve dik açılı parkurunu, devam oyununun eğim ve kıvrımlarını anlatıyor. App Store, ikinci oyunda hız arttıkça tepki süresinin kısaldığını açıklıyor. [İmangi röportajı](https://gamesbeat.com/developer-explains-what-makes-temple-run-2-different/) · [App Store](https://apps.apple.com/us/iphone/story/id1633122767) | Her iki oyunun kesin rampa denklemi ve engel aralığı. |
| Minion Rush | Gameloft'un 2025 rehberinde engel türleri ve birleşimleri konum seviyesine bağlı. [Gameloft](https://minionrush.com/news/minion-rush-massive-update-guide) | Koşu içi ivme ve rastgele seçim algoritması. |
| Canabalt ve Chromium Dino | Açık kodda hız sınırı, hıza göre mekânsal engel aralığı ve uygun olmayan veya tekrar eden engellerin elenmesi görülebiliyor. [Canabalt Player](https://github.com/ericjohnson/canabalt-ios/blob/master/src/Player.m#L138-L151) · [Canabalt Sequence](https://github.com/ericjohnson/canabalt-ios/blob/master/src/Sequence.m#L382-L478) · [Chromium Dino](https://chromium.googlesource.com/chromium/src/+/refs/heads/main/components/neterror/resources/dino_game/) | Bu açık uygulamalar kendi oyunlarının verisi. |

Yerel proje ve İndirilenler taramasında hedef oyun paketleri bulunmadı. REA ADB sağlayıcısı çalıştırılabilir dosya bulamadı. Unity ile gelen ADB sürüm döndürdü, bu oturumda arka plan sunucusunu başlatamadı. Web dağıtımındaki oyun iframe'i giriş etkileşimini kabul etmedi ve canlı koşu ölçülemedi. Ticari oyunlardan binary çözümleme, kesin hız katsayısı veya oyun içi zaman ölçümü elde edilmedi. Önceki v3 kaydındaki benzerlik ve zaman tahminleri Kuru Kal'ın kendi ayarları için tarihsel tasarım notlarıdır.

Kuru Kal oyuncu hızı `4,5 → 11,5 m/sn`, rampa `8–180 sn`. Bu oyunun dalga aralığı `12, 45, 90, 145, 180 sn` eşikleri arasında kademeli daralıyor. Her desenin ağırlığı hesaplanmadan önce tekrar ve taraf kuralları uygulanıyor. Seçim dalganın geleceği aktif zamana göre yapılıyor. İlk iki dalga karşılıklı motor, kısa nefes arası `2,40–2,75 sn`, en az bir güvenli yürüme şeridi var. Fiziksel araç, birikinti ve oyuncu hizası ortak hız integraliyle hesaplanıyor. Hız eğrisinin sabit kesitlerinde ters mesafe hesabı doğrudan bölmeyle çözümleniyor.

## S22 ve Android hazırlığı

- Mevcut kişisel rekor, şemsiye kozmetik hedefi, son darbe, sonuç navigasyonu ve kaldırılmış orta ipucu sahne bağlantıları yerinde. Son darbe önce yayınlanıyor, sonra koşu `Lost` durumuna geçiyor. Fan sırasında duraklatıp açmak yeni bir devam olayı yazmıyor. Dosya atomik olarak yenileniyor ve `256 KiB` içinde kalıyor.
- Android sahne listesi `RunLoop`. `com.staydry.kurukal`, portre, API 25+, IL2CPP, ARM64, `0.1.0`, yerleşik frame pacing ve 60 FPS hedefi. Modül, OpenJDK `17.0.18`, SDK 36 ve build-tools 36.0.0, NDK `27.2.12479018` kurulu. Unity'de Android aktif, platform geçişi sonrası `UNITY_ANDROID` derlemesi geçti ve Build düğmesi hazır. App Bundle seçeneği kapalı. Gerçek Android grafik performansı açık.
- Kullanıcı isteğine göre APK üretilmedi. Bir sonraki işlem `File > Build Profiles > Build` ile `Builds/StayDry.apk` üretmek. Mevcut CLI karşılığı, Unity projesi kökünde `unity command script run --file AgentScripts/BuildAndroidApk.cs --entry BuildAndroidApk.Build`.

## Doğrulama ve devam

| Kontrol | Sonuç |
|---|---|
| C# derlemesi | Runtime, EditMode test kodu, PlayMode test kodu ve APK yardımcı aracı Unity 6000.3.28f1'in mevcut referanslarıyla Roslyn üzerinden derlendi. |
| Saf trafik planlayıcısı | Üretim hız değerleriyle 120 deterministik tohum × 240 sn, toplam 22.110 plan. Her planda güvenli şerit. En uzun planlanan dalga aralığı 2,749 sn, en kısa uyarı 2,967 sn, dalgalar arası en kısa temiz süre 0,670 sn. Sahne, araç kiralama ve render bu ölçümün kapsamında değil. |
| Ters mesafe ve yerel telemetri | 35 hız integrali ters çözümü. 4.800 telemetri olayı, dosya sınırı ve son olayın korunması, 1.090 geçerli JSON satırı. |
| Unity Test Runner | 358/358 EditMode ve 131/131 PlayMode geçti. Yeni portre yayı, fan telemetrisi ve ölümcül darbe sırası testleri yeşil. Açık masaüstü oturumu, bağımsız batch başlatmadaki WMI/IPC ve CLI `10013` kısıtını aştı. |
| 540×960 gerçek RunLoop | Hazırlık, kapı çıkış yayı, çift yol kadrajı, arka arkaya trafik, duraklama, geri sayım ve ana ekrana dönüş kontrol edildi. Boostsuz merkez koşusu 46,45 sn ve 230,06 m sürdü. Yerel PC profili 14 altın ve yeni rekor kaydetti. Sonuç ekranında `Sol minibüs dalgası` gösterildi ve telemetri son darbeyi toplam 10 isabete dahil etti. |

Sıradaki görev **S24 APK ve cihaz ölçümü**. S23 için tam boost insan oynanışı karşılaştırması açık.
