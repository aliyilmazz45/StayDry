# S11 — hız rampası, hizalı su/araç karşılaşmaları ve yeni kontroller

23 Kasım 2026. Mevcut Unity6000.3.28f1/URP17.3.0, RunLoop ve geçici sanat korundu. Kullanıcının yeni isteği eski sol controller/sol bar/geri adım kararının yerine geçti. Ayrı proje/paket/sanat üretimi veya commit/push yapılmadı. Önceki sahne ve AGENTS kopyası S11/before altında.

## Oyuncunun gördüğü değişiklik

Controller kaldırıldı; karakter otomatik ileri koşar. Sağa/sola swipe bir komşu şerit komutudur. Bir gesture eşik geçince bir kez çalışır; parmağı tutmak/ters tarafa sürüklemeye devam etmek tekrar hareket vermez. İki hızlı ayrı swipe iki komşu geçiş olarak işlenir. Dikey swipe/ileri/geri yoktur. PC'de A/D veya sol/sağ okların yeni basışı aynı ayrık komutu verir; Q/E şemsiyeyi denemek içindir.

Şemsiye barı sağ altta, ayrı pointer kanalıyla çalışır. Barın başlığı ve koyu okunabilir arka planı da taşındı. Hareket parmağı barı sahiplenemez, bar parmağı şerit değiştiremez. Pause/yeni koşu/focus/reset/disable/cancel eski hareket niyetini temizler; şemsiye pointer'ı yalnız hareket alanı kapatıldı diye silinmez. Eski controller/caption sahnede kapalıdır; legacy helper/testler yalnız geçmiş regresyon için saklanır. HealthTestPanel varsayılan sahne akışında kapalıdır; alt sağdaki barın üstüne test düğmeleri gelmez.

## Neden su ve karakter denk gelmiyordu?

S10 oyuncunun su üretimi anındaki z konumunu tahmin ediyordu. Ancak su yana4m/s yayılırken karakter ilerlemeyi sürdürüyordu. Minibüsün uzak şeridine ilk cephenin ulaşması yaklaşık.6325s alıyordu; tavan oyuncu hızında bu sırada2.846m ilerlemek, gövde paylı1.72m boyuna su aralığından çıkmak demekti. Uygun şeride kaçmaya bile gerek kalmadan otomatik koşu kurtarabiliyordu.

Üretim su hızı8m/s yapıldı. Aynı uzak şeride ilk temas.31625s; tavan4.5m/s'de1.423125m ilerleme,1.72m kapsama içinde kalır. Hasar ve yanal erişim tablosu değiştirilmedi. Motorun zarar vermediği iki şerit veya otomobilin uzak güvenli şeridi hâlâ kurtarır. “Denk gelmek” bütün şeritlerde zorunlu otomatik hasar değildir: her üretilmiş su, araç geçişiyle karakterin boyuna hizasında oluşur; zarar gören şeritte savunmasız kalınırsa artık isabet eder.

Bu teşhis hem eski4m/s dalganın uzak minibüsü kaçırdığı RED/yeniden üretim kontrolüyle hem yeni8m/s dalganın aynı gövdeyi vurduğu testle doğrulandı.0/15/90/180/1000aktif saniye noktalarında3araç×2taraf×3şerit olmak üzere90durum gerçek SplashWave.TryHit üzerinden sınandı; tablodaki sıfır/pozitif miktarlar korundu.

## S11 hız ve zaman hesabı

RunSpeedCurve aktif zamanda15s'ye kadar başlangıç hızını korur;15–180s arasında SmoothStep ile artar,180s'den sonra sabittir:

| Nesne | Başlangıç | Tavan |
|---|---:|---:|
| Oyuncu | 3m/s | 4.5m/s |
| Motor | 14m/s | 18m/s |
| Otomobil | 12m/s | 16m/s |
| Minibüs | 10m/s | 14m/s |

Mesafe her karede tek anlık hızla yaklaşık hesaplanmaz. Eğrinin analitik integrali kullanılır; aynı zaman aralığı farklı karelere bölününce mesafe değişmez. TrafficPass.PositionAt ve TimeAtPosition bu integral/ters mesafe hesabını kullanır. Birikintiye giriş zamanını lineer ara değerden almak yerine gerçek analitik araç geçişinden çözer.

Üretici4s sonraki oyuncu konumunu ve aracın o4s içinde alacağı mesafeyi aynı aktif saatten hesaplar. StartZ, CrossingZ, araç çıkışı, dalga ömrü ve rezervasyon/quiet bitişi birlikte güncellendi. Z origin'den bağımsız double mantıksal mesafedir. Suya girişte araç gövdesi birikintinin ön kenarında(CenterZ+1.5), karakter merkez hizasında olur; su zarar veren şeride yayılırken karakter kapsama içinde kalır. Anlık şerit/can/boost/cooldown gizli hedefleme girdisi değildir.

Pause ve fan durumundaki süre hız eğrisini büyütmez. Aynı koşuya dönüşte ulaşılan hız korunur, yeni RunId'de3m/s başlangıca dönülür. Bu fan durum geçişi testidir; S18'in elmas ödemesi/gerçek devam akışı uygulanmış sayılmaz.

## Doğrulama

- Son **231 EditMode +46 PlayMode** başarılı. Önceki202+42 kümesi dahil. Eğri uçları/tavan, integraller/tersleri, swipe/komşu geçiş/kuyruk, ivmeli araç/su zamanı, hız evrelerinde bütün hasar şeritleri, pause/fan/restart ve input iptalleri test edildi.
- İlk eğri11testte8fail/3pass, ilk swipe5testte5fail, ivmeli karşılaşma12testte5fail/7pass ve ilk gesture entegrasyonu RED oldu; uygulama sonrası GREEN. Focus/reset öncesi bekleyen swipe ve bağımsız incelemenin yakaladığı alan-disable kuyruğu ayrı RED→GREEN regresyonlarıyla kapatıldı. Disable iptali hareket kanalını temizlerken şemsiye parmağını korur. Reviewer düzeltmeyi kaynak düzeyinde tekrar doğruladı.
- Kullanıcının önceki adımları da kontrol isteğiyle gerçek sahnede5s şemsiye sınırı yeniden denendi.100×.05 hesabı4.99999999999999'da kalıp dönüşü sonraki kareye bırakıyordu. Yeni saf test RED oldu;1e-9tolerans ve UsedSeconds'i tam5'e sabitleme ile düzeltildi. Tam testler ve native5s/4.5sbekleme/pause/stale intent denetimi geçti. Koruma/hasar oranı değişmedi.
- Gerçek Play kareleri ilerledi. Son kodla24.000×.05s ortak saat adımı **1200aktif saniye /5253.75m /20origin kaydırması** verdi.126planın dalga zamanı gelmiş125'inin tamamında beklenen1veya2su geçişi oluştu;141benzersiz puddle/dalga vardı. Son plan henüz dalga zamanına gelmediğinden “kaçırılmış” sayılmadı.
- Karakterin planlanan su konumu hatası en çok1.21e-9m, araç giriş konumu hatası6.83e-13m, su üretim zaman farkı5.69e-14s oldu. Gerçek CharacterController konumundan yeniden kurulan giriş konumu farkı.0000151m'den küçüktü. Böylece yalnız planın matematiği değil, gerçek gövde/araç/su sahipleri birlikte ölçüldü.
- Bot148ayrık şerit komutu ve kısa temel şemsiye müdahaleleri verdi; sağlık açıktı, ölümsüzlük veya can ekleme yoktu.20minibüs uzak şerit isabetiyle can100→yaklaşık40 oldu. Önceki boşa giden minibüsler artık gerçekten hasar verirken doğru savunma kaybı azaltıyor. Bu bir insan zorluk dengesi onayı değildir.
- Ayrı aynı-seed gerçek sahne deneyi: soldan minibüste uzak sağ şeritte, WaveAt61.4s ve z188.93009m civarında korumasız10/H90; doğru bar yönüyle yaklaşık3/H97; yanlış yönle10/H90. Gerçek bar handler'ı kullanıldı. Ekran görüntüsü AlignedMinibus.png bu gerçek isabetten alınmıştır.
- 6525sakin pencere örneğinde araç0/dalga0 kaldı;240zemin raycast'i geçti. En çok5aktif su, oluşturulan50yol/18çevre/10su/4araç/2dalga sınırlı kaldı. Aynı seed126planı zaman/z/desenleriyle birebir tekrarladı. Model/mesh adları yeni hesapların sahibi olmadı.
- 540×960,360×800,320×960,960×540 PC Canvas'ında bar sağ altta/safeArea içinde, caption arka planı hizalı, controller kapalı; gerçek raycast SwipeArea/UmbrellaBar hedeflerine geldi.811/812sentetik pointer'larıyla eşzamanlı swipe+bar, tek gesture/tek şerit, eski drag reddi ve ileri/geri komutunun etkisizliği doğrulandı. Bu fiziksel telefon dokunması değildir.540×960'a dönüldü.
- Önceki native sağlık/ıslaklık, Lost'ta saat/hareketin durması, Results/restart, model swap'ta gövde/kamera/şemsiye pivotunun korunması,5s zorunlu dönüş, cooldown pause ve yeni koşu temizliği geçti. Ayrıntı S11_ONCEKI_ADIM_KONTROLU.md.

Kaynak/sahne son denetimi, meta ve console sonuçları S11/VERIFICATION_SUMMARY.json içindedir. Ham testler ve native ölçümler S11 klasöründedir.876dosyalık meta/script denetimi ve missingScript0 bağ denetimi yapıldı. Son sahne tek saat/tek trafik/tek üretici/tek swipe, rampa açık, ileri/geri kapalı ve su hızı8 olarak doğrulandı. Sahne kayıtlı/Play durmuş, geçici auto-tick/background kapalı; commit/push yok.

Son console cursor1156→1161 arasında yeni error/warning0; geçmiş kayıtlar silinmedi. Kaynak prefab bağlama aracının ilk denemesi, önceki routerın sahne nesnesi olmasına rağmen prefab var sandığı için durdu; yol/gerçek dosya kontrolüyle mevcut router kaynaklaştırıldı, ardından başarılı source/sahne denetimi yapıldı. Bu ilk deneme başarı diye kaydedilmedi.

## Sınırlar ve devam

Uzun koşu küçük sabit adımlarla gerçek saat tüketicilerini/CharacterController'ı yürütür;20dakika duvar saati, FPS veya telefon performansı değildir. İnsanların kaydırma hissi, fiziksel iki parmak/notch ve gerçek hızda okunabilirlik S01/S24'te açıktır. Genel denge S23'te ayarlanacaktır.

S11 PC tamamlandı; sonraki **S12 yağmur maliyeti ve kuruma**. Şu an can yalnız mevcut hasar kaynaklarıyla değişir; sakin pencerede otomatik iyileşme henüz yok. Para S13, stok S14, fan/ödeme S18, Android build/cihaz, release ve final sanat S19/S20 tamamlanmış sayılmaz. Mevcut modeller kullanıcı kararıyla geçicidir; daha sonra VisualRoot altından değiştirilebilir.
