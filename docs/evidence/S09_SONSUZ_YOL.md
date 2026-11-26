# S09 — sonsuz yol, nesne havuzları ve origin (PC)

22 Kasım 2026. S09 PC uygulaması tamamlandı. Mevcut Unity6000.3.28f1, URP17.3.0 ve sanat korundu; yeni paket/hesap yok. Sahne yedeği S09/before altında. Yerel dosyalara uygulandı; commit/push yapılmadı.

## Uygulanan davranış

EndlessWorldController oyuncunun arkasında36m, önünde160m pencere tutar. Yol4m, çevre/su bölgesi12m uzunluktadır. Segment Entry/Exit uçları aynı mantıksal koordinata yerleşir; collider görünümden ayrıdır. İlk ıslak bölgeler24/60/84m'de korunur; sonraki aralıklı su yerleşimi seed20261122 ile belirlenir. Bu, S10 karşılaşma üreticisi veya nihai zorluk ritmi değildir.

PrefabPool yol/çevre/puddle/araç/dalga nesnelerini yeniden kullanır. Kaynak başına kapaklar sırasıyla64/24/24/2/32'dir; trafik üç kaynak prefab kullanır. İlk üretim inactive staging parent altında yapılır. TryRent etkisiz nesne döndürür; sahibi, kimliği ve konumu bağlanıp açıkça etkinleştirilir. Return görünümü temizleyip kapatır. Kaynak prefablar ve davranış kökleri korunur; görsel değişiminde collider, segment uçları ve oyun kimliği değişmez.

RunSessionController.PreparingStep zemini hareketten önce hazırlar; CompletedStep temastan sonra koordinat kaydırmayı yapar. Render z256m'ye erişince128m katları oyuncu, kamera ve dünya görünümünden düşülür. Mantıksal mesafe/skor double olarak mutlak kalır. Aktif saat, trafik rezervasyonu ve dalga tüketimi sıfırlanmaz. Kamera aynı miktarda taşınır.

Dinamik puddle yeni kullanımda açık Configure/register alır. Aynı aktif kayıt yeniden yapılandırılamaz. Aktif dalganın bağlı olduğu su erken toplanmaz. TrafficController istenen yolculuğun yüklenmiş zemine ve6.5m/s ileri oyuncu zarfına sığmasını doğrular; uymayan isteği reddeder. S10 buna güvenli alternatif ve sakin aralık ekleyecek.

Araç pass'i run kimliği+monoton sıra+tarafla ayrılır. Sonsuz koşuda geçmiş GUID'leri sınırsız kümede tutmaz. SplashWorld yalnız tek trafik sahibinin canlı geçişlerini kabul eder. Geçiş kapanınca puddle'ın geçiş geçmişi bırakılır; eski pass tekrar gönderilse de kabul edilmez. Havuzdaki görünüm yeni pass/wave/puddle kimliği alır; eski dalganın Consumed durumu tekrar açılmaz. Para sistemi S13 henüz yoktur; para çoğaltma kontrolü yapılmış sayılmaz.

## Sahne ve düzenlenebilir görünüm

RunLoop'a EndlessWorld.prefab bağlandı. EnvironmentSegment ve Visuals/EnvironmentArtSource mevcut iki bina/lamba modelini kullanır. StreetSegment, Puddle, araç ve SplashWave kaynakları devam eder. StreetRoot eski kısa sokak editörde görülebilsin diye EditorOnly etiketiyle korunur; Play'de kapanır. Eski5 sabit puddle da runtime kapanır, dinamik kayıtlar kullanılır. Kaydedilmiş sahnede runtime pooled nesne yoktur.

100m geliştirme duraklaması uzun koşu kanıtından sonra RunnerKeyboardInput varsayılanında ve sahne alanında0 yapıldı. S08 TrafficSequencePreview sonlu development kaynağı olarak korunur; ilk üç trafik isteğinden sonra henüz S10 sonsuz karşılaşmalar gelmez. S10 kurulduğunda ikinci kaynak olarak açık bırakılmamalıdır. S07 eski fixture kapalıdır.

## Test ve gerçek sahne kanıtı

- Son183/183 EditMode ve35/35 PlayMode geçti. Önceki S02–S08'in176+31 testi dahil. Pencere/sınırlar/100km indeks denetimi, havuz kapasitesi ve reuse,10.000 sıra token'ında geçmişin0 kalması, su kimliği/pin/replay ve lifecycle kontrolü eklendi.
- İlk saf testler RED oldu. Bağımsız inceleme, etkin prefabın ilk Instantiate'ında bağlantılar kurulmadan OnEnable çalışmasını P2 buldu. Yeni test0beklerken1 ile RED oldu; inactive staging düzeltmesiyle açık aktivasyondan önce0, sonra1, reuse aktivasyonunda2 görüldü. Tam testler yeşil kaldı. MonoBehaviour probe doğru isimli ayrı dosyaya alındı.
- Gerçek RunLoop Play kareleri1→2 ilerledi. Long-run QA20.000x.05sn küçük ortak saat adımıyla CharacterController ve gerçek streamed collider'ları yürüttü:1000aktif saniye,3000m,11origin kaydırması.6kaydırmada araç,2kaydırmada dalga aktifti. Mantıksal/render mesafe farkı en çok.0000123m; kamera relatif farkı normal.15m hareket adımını aşmadı.
- 1000ayrı örnekte oyuncu altında zemin raycast'i ve tüm aktif yol Entry uçları doğrulandı. Oluşturulan nesneler50yol/18çevre/14puddle/4araç/2dalga olarak kaldı; aktif en çok2pass/2wave vardı.12puddle,4araç ve2dalga instance'ı birden fazla yeni kimlikle kullanıldı. Runtime tarihsel token sayısı0; kapanmış pass replay'i reddedildi.
- Uzun koşunun QA kaynağı9sn aralıkla motorçifti/solotomobil/sağminibüs istedi;112/112 kabul edildi. Su oyuncunun en az36m önünde seçildiği için H100 kaldı. Bu, hasar/rota adaletinin nihai ölçümü değildir. S10 kaynağı sahneye eklenmedi; QA kaynak değişiklikleri yalnız Play oturumundaydı.
- 3000m'de geri adım2999.55m'ye ulaştı, skor azalmadı; offset-1.5m sınırı korundu. Pause saati/konumu dondurdu. Karakter/yol/araç görsel değişimi collider, CameraTarget, UmbrellaPivot, uçlar, skor ve pass'i korudu. Yeni koşu origin/score/araç/dalga ve puddle kimliklerini temizledi. Ardından pooled otomobilin suyu tek10ham hasar/H90 verdi; geri hareket aynı dalgayı tekrar işlemedi.
- Son kaynak/sahne denetimi tekworld/tektraffic, tüm Inspector referansları bağlı, eksik script0, preview limit0, EditorOnly eski sokak, kapalı S07 fixture ve kaydedilmiş sahnede0runtime child doğruladı.842dosyada meta/script0hata/0uyarı. Son derleme0hata/uyarı. Final console cursor800→805 arasında yeni error/warning yok; eski test/AI Assistant kayıtları silinmedi.

Endless3000m.png gerçek GameView görüntüsüdür. Makine özeti [S09/VERIFICATION_SUMMARY.json](S09/VERIFICATION_SUMMARY.json); ham sonuçlar aynı klasördedir. Otomasyon araçları tools/unity/BuildS09World.cs, VerifyS09LongRun.cs, VerifyS09State.cs ve VerifyS09Scene.cs dosyalarıdır.

## Ölçüm sınırları ve devam

Uzun koşu testi ortak saatin gerçek tüketicilerini küçük sabit adımlarla yürütür; gerçek zamanlı17dakikalık oynanış veya donanım performans testi değildir. Başlangıç test çalıştırıcısı kaydedilmemiş sahnede süre aşımına uğradı; bu başarı sayılmadı. Sahne kaydedilip tamamlanan test sonuçları alındı. QA raycast'i önce oyuncunun kendi CharacterController'ına çarptı; sorgudan kendi gövdesi çıkarıldı. Merkez şerit hasarı dalga yanal olarak ulaşmadan ölçülmüştü; ölçüm8.25sn'den8.5sn'ye uzatıldı, oyun kuralı değiştirilmedi.

RunLoop kayıtlı/açık ve Play durmuş; geçici auto-tick/background override kapalı. Sonraki görev S10: görünür uyarı, tüm ileri/geri zarfı, ulaşılabilir rota, tekrar sınırı ve sakin aralıkla desen seçimi. S11 hız rampası, S12 yağmur/kuruma, S13 para, S14 stok, S18 fan, S19/S20 final sanat ve S01/S24 Android/telefon/performans kontrolleri açık. Devasa tek-kare duraklama stresi ve release build doğrulanmadı.
