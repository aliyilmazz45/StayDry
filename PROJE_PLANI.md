# Kuru Kal sonsuz koşu oyunu proje şartnamesi ve uygulama sırası

Güncelleme: 23 Kasım 2026. Çalışma adı: Kuru Kal; marka uygunluğu henüz araştırılmadı. Hedef: Android, tek oyunculu, arkadan kameralı, stilize 3D sonsuz koşu demosu. Geliştirme biçimi: AI kodu, sahne/prefab bağlantılarını ve testleri uygular; kullanıcı gerekli noktaları yapım sırasında anlar. Ayrı kurs, haftalık ders veya elle kod yazma ödevi bu projenin iş akışı değildir.

Bu dosya yeni projede kalıcı bağlam ve görev kaydıdır. Aktif belge kökü ve kullanıcının oluşturacağı yeni Unity proje konumu `C:/Users/LENOVO/Desktop/Stay Dry` olacaktır. `C:/Users/LENOVO/Downloads/KuruKal-Yeni-Proje` güncellenmiş teslim kopyasıdır; sonraki oturumlar Stay Dry içindeki kayıttan devam eder. Kullanıcı projeyi oluşturdu; gerçek Unity kökü `Stay Dry/StayDry` alt klasörüdür. Bu kökteki mevcut proje korunur. `AGENTS.md` ile aynı proje köküne konur. Unity projesi bu kökte veya bir alt dizinde olabilir; gerçek konumu aşağıdaki ilerleme kaydına yazılır. Önceki sohbet veya eski öğrenme planı bu dosyayı okumak için gerekli değildir.

## 1. Mevcut durum ve devam noktası

```yaml
project_status: APK_BUILD_PENDING
active_task: S24
next_task: S24
last_completed_task: S22
unity_project_path: C:/Users/LENOVO/Desktop/Stay Dry/StayDry
planned_unity_project_path: C:/Users/LENOVO/Desktop/Stay Dry/StayDry
active_document_root: C:/Users/LENOVO/Desktop/Stay Dry
last_document_verification: 2026-11-30
unity_editor_version: 6000.3.28f1
last_verified_build: NONE
last_verified_commit: 7f4e667 (gemini v3 için önceki canlı doğrulama, v4 değişiklikleri çalışma ağacında)
active_blocker: NONE (APK bu tur kullanıcı isteğiyle ertelendi; Android cihaz kabulü açık)
last_session_summary: 2026-11-30 gemini-arcade-v4. S22 telemetri ve kayıt sırası düzeltildi, portre kamera ve kademeli dalga aralığı uygulandı. 358 EditMode + 131 PlayMode geçti, canlı 540×960 koşu 230,06 m ve 46,45 sn sürdü. S24 APK ve Android cihaz ölçümü sırada. Kanıt docs/evidence/S22_APK_ONCESI.md.
```

`gemini` dalının 30 Kasım güncel uygulaması `gemini-arcade-v4` ve `docs/evidence/S22_APK_ONCESI.md` kaydındadır. Aktif 2 şerit, sabit şemsiye ve sürekli trafik kuralları için bu kaydı ve `denge-ayarlari.json` içindeki dal ayarlarını esas al. Önceki görevlerin tek şerit ve yana yatan şemsiye açıklamaları tarihsel kayıttır.

30 Kasım takip düzeltmesi: oynanış kamerası `(0; 4,8; −11,4)`, 97° referans dikey FOV ve +2° hız bonusu kullanır. Karakter hizasında iki dış yol kenarı portre kadrajında kalır. Açılış yayı eski güvenli çatı pozunda tamamlanır ve 0,42 sn içinde yeni çekime geçer. Scene görünümü ekran Canvas'larını varsayılan olarak gizler, Game görünümü menüleri oyun durumuna göre gösterir. 358 EditMode + 131 PlayMode ve canlı 540×960 geçti.

REA'nın bu bilgisayardaki kurulum durumu 16. bölümde yer alır. Kurulum yapılmış olması, bu üç oyunun analiz edildiği veya oyunun kodlandığı anlamına gelmez.

### Sırada ne var protokolü

1. Bu kaydı, görev tablosunu ve ilgili görev açıklamasını oku; gerçek dosya, commit ve test sonuçlarıyla karşılaştır.
2. Gerekli önceki görevler tamamlanmışsa ilk bitmemiş görevi seç. Sadece `next_task` alanına güvenme; kayıt tutarsızsa kanıtla düzelt.
3. Görevi `IN_PROGRESS` yap. Kullanıcının isteği bir görevle sınırlıysa o sınırda çalış; birden fazla görevi kapsıyorsa bağımlılık sırasını koru.
4. Kod/sahne/veri ve gerekli kontrolleri tamamla. Kabul ölçütü karşılanmadan `DONE` yazma.
5. Görev tablosunu, yukarıdaki durum kaydını ve 19. bölümdeki günlüğü güncelle. Dosya yolları, test/build kanıtı ve sonraki işi kaydet.
6. Engel varsa `BLOCKED` veya `IN_PROGRESS` olarak gerçek sebebi, deneneni ve bir sonraki işlemi yaz. Bağımsız ilerlenebilen iş varsa sürdürülebilir; engelli görev tamamlanmış sayılmaz.
7. Kullanıcı “sadece sıradaki işi söyle” diyorsa dosya değiştirmeden durumu bildir. Genel “devam” isteğinde rutin uygulamayı gereksiz onaylarla kesme.

Geçerli görev durumları: `TODO`, `IN_PROGRESS`, `DONE`, `BLOCKED`. Bir görevin kabul ölçütü sonradan bozulursa regresyonu kaydet ve ileriye gitmeden onar. Yeni sohbet açmak görevleri sıfırlamaz.

## 26 Kasım S21 görsel ve hissiyat kararı (önceki görsel notların yerine geçer)

Kullanıcı mevcut modelleri/yolları/arayüzü beğenmedi ve ücretsiz varlık kullanımına izin verdi. Aktif görsel düzen: iki yanda **tek şeritli** araç yolu (x 1,90–4,90, araç/birikinti merkezi 3,4), ortada üç yürüme şeridi; dış iki şerit aynı renk (terrakota tuğla), orta şerit farklı (açık taş), şerit çizgileri görünür. Oyun evden çıkışla başlar: hazırlıkta kamera önden karakteri ve evi gösterir, Başla'ya dokununca karakter kapıdan koşarak çıkar ve kamera yandan yay çizip arkaya geçer. Karakter/araç/çevre Kenney ve Quaternius CC0 varlıklarıyla, arayüz Lilita One (OFL) ve yuvarlak düğmelerle yenilendi. Hasar/menzil, su hızı ve fiziği (kaldırım kenarı 1,65'ten başlar), şemsiye, yağmur, ekonomi ve kayıt kuralları değişmedi. Aynı gün ikinci düzeltme: şemsiye yan koruma ve kısa bekleme boostları **oyundan kaldırıldı** (yalnız yağmurluk/çizme/şapka seçilir ve satılır; şemsiye her koşuda %70 temel koruma ve normal bekleme kullanır; kayıttaki eski şemsiye stokları yok sayılır). Kıyafetler karakter mesh’inden üretilen, animasyonla bükülen yağmurluk/kapüşon/çizme/ayakkabı ve sou’wester şapkayla yenilendi; Scene önizlemesi yeni prefablarla kuruldu. Ayrıntı: `docs/evidence/S21_GORSEL_HISSIYAT.md`.

## 23 Kasım S18 güncel kullanıcı düzeltmeleri

Dikey oyun/540×960 önizleme korunur;4K yatay GameView seçimi Play açılışında portreye alınır. S19 güncellemesiyle aracın ön tamponu uzak kenara karakterin yakın kenar varışından0,20sn önce gelir;su uçuş payı hesaba katılır. S18 aynı anda kenar girişi artık tarihseldir;önceki merkez-hiza açıklamaları üretim için tarihseldir. Her ikisi aynı aktif hız integralini kullanır. S20su sunumu3ayrı kıvrımlıperde+12damla ve enaz0,9sn kozmetik iniş/sönümdür;fizikselEndTime uzamaz,tekdalga/tekhasar ve hasar/menzil tablosu değişmez.1elmas/2.5snFan/100can/2aktif snkoruma akışı uygulandı;ikinci kayıpResults. Fan sonrası boost stokları tekrar tüketilmez.

## Güncel kullanıcı değişikliği — S11 kontrol ve karşılaşma düzeltmesi

Kullanıcı controllerı kaldırdı: otomatik ileri sonsuz koşu + sağ/sol swipe, her swipe bir komşu şerit; ileri/geri yok. Şemsiye barı sağ altta. Her üretilen aktif birikintiye araç geçişi ve karakterin boyuna hizası aynı ortak saatten hesaplanır; su zarar gören şeride ulaşmadan karakter kendiliğinden kaçmış olmamalıdır. Doğru şeride swipe veya doğru yöne şemsiye ile kurtulmak mümkündür; denk gelme zorunlu otomatik hasar değildir. Aşağıdaki eski sol controller/sol bar/geri offset kayıtları tarihsel karardır ve aktif kurala üstün değildir. S11 bu değişikliği hız rampasıyla birlikte uygular.

## 23 Kasım S16 güncel yağmur ve kayıt kararı

Kullanıcının yeni isteğiyle açık üstten yağmur kaybı **1 ham can/sn** oldu (1–1.5 saniyede 1 can aralığından 1 saniye seçildi). Önceki S12–S15 kayıtlarındaki 6 ham/sn tarihsel değerdir. Sıçrama hasar/menzil, 5 sn yan kullanım ve 6 sn kuruma gecikmesi değişmez. Kalıcı profil altın/elmas/stok/görünüm/ayar verilerini saklar; aktif koşu konumu kaldığı yerden sürdürülmez.

## 23 Kasım S15 güncel kullanıcı düzeltmeleri

Yağmur maliyeti kullanıcının açık yanıtıyla6ham/sn olarak kalır. Tek sahipli şemsiye sürüklemesinde merkezden karşı yana geçiş cooldown başlatmaz;merkezde durmak5sn toplamyan bütçesini yenilemez,release/forcedend beklemeyi başlatır. Trafik daha sık istenir;s15-denser-v1 ilk45sn6–9,45–90sn4.5–6.5,sonrası3.8–5.5sn hedef olay aralıklarını güvenlik/rezervasyonlara tabi kullanır. İlk olay8–12sn,ilkminibüs>=45sn,quiet ve hasar/menzil korunur. Kamera74FOV/(0,5.5,-10.5)/lookAhead2.5,uyarıüstsağ;su görseli.8m,fizik aynı. Tarihsel aralık/kamera/merkezde cooldown notları aktif kurala üstün değildir.

## 2. Oyun özeti ve hedef deneyim

Oyuncu yağmurlu bir şehirde, iki araç yolunun arasındaki üç şeritli yaya yolunda ileri koşar. Karakteri arkasından görürüz. Birikintiler bütün yol boyunca değil, aralıklı kısa kesitlerde bulunur. Araç birikintiye girdiğinde kaldırıma su sıçrar; oyuncu o an suyun eriştiği konumdaysa ıslanır.

Oyuncu otomatik ileri koşar; sağ/sol swipe ile komşu şeride geçer, ileri/geri hareket yoktur. Sağ alttaki ayrı şemsiye barını sağa/sola sürükleyerek şemsiyeyi o yöne yatırır. Önceden şerit değiştirerek tehlikeden kaçabilir veya hesap tutmazsa şemsiyeyle korunabilir. Yana koruma sıçramayı azaltırken üstten yağmur almaya neden olur. Şemsiyenin en fazla 5 sn yana tutulması ve kullanıma bağlı beklemesi, kısa ve doğru müdahaleyi değerli kılar.

Ana döngü: Başlangıç boostlarını seç -> kapıdan çıkıp şemsiyeyi aç -> koş, araç/birikinti ilişkisini oku, şerit değiştir ve korun -> altın topla -> can bitince bir kez elmasla devam et veya sonucu al -> stok/görünüm edin -> yeniden koş.

Hedef his: Okunabilir tehlike, son anda toparlanma, ıslaklığı görme, küçük hedefe yaklaşma ve bir sonraki koşuda daha iyi yapma isteği. Sadece mağaza veya yüksek hız, iyi bir temel koşunun yerine geçmez.

## 3. Kilitli kararlar ve ayarlanabilir başlangıç değerleri

### Kullanıcının belirlediği temel kurallar

- İlk ürün yalnızca sonsuz koşu demosudur. Bölüm ve varış görevleri sonraki kapsamdır.
- Arkadan kamera, ileri doğru koşu, üç yürüme şeridi ve iki yanda araç yolu.
- Su birikintileri aralıklı; kuru yoldaki her araç hasar vermez.
- Güncel S11 kararı: controller yok; otomatik ileri koşu ve sağ/sol swipe ile komşu şerit geçişi vardır. İleri/geri yok. Şemsiye barı sağ altta ayrı yatay sürüklemedir; hareket swipe parmağından bağımsızdır.
- Şemsiye en fazla 5 sn yanda kalır; bar yanda tutulsa bile süre dolunca baş üstüne döner.
- Kullanılan süreye bağlı tekrar kullanım beklemesi vardır.
- Temel can 100; yağmurluk +50, çizme +30, şapka +20. Bot yoktur. Tam başlangıç seti 200 can verir.
- Başlangıç boostları tek koşuluktur ve stoktan düşer. Oyuncu başlangıçta Kullan seçimi yapar.
- Motor/otomobil/minibüs hasarları ve iki yol kullanım kuralları 6. bölümdeki gibidir.
- Koşu ve araçlar ölçülü hızlanır, sonra üst hızda sabitlenir.
- Elmasla aynı koşuya 100 canla devam; fanla kuruma görseli.
- Kıyafetlerde ıslanma görünür. Altınla stok ve farklı tasarımlar alınabilir.

### İlk uygulamada kullanılacak çalışma değerleri

Bunlar önceki değerlendirmelerden gelen ayarlanabilir başlangıç önerileridir; oynanarak doğrulanmış rakamlar değildir. Her birini yeniden sorarak işi durdurma. Konfigürasyona koy, ölç ve kilitli kuralları koruyarak düzelt; değişikliği kaydet.

- Dikey Android ekran; yatay desteği ilk demonun şartı değil.
- Temel yandan şemsiye koruması %70. (26 Kasım kullanıcı kararı: şemsiye koruma ve bekleme boostları oyundan kaldırıldı; aşağıdaki boost cümlesi tarihseldir.) Koruma boostu +10 yüzde puan ile %80, bekleme boostu %20 kısaltma.
- Şerit geçişi yaklaşık 0,28 sn. İki şerit için iki geçiş gerekir.
- Açık üstten yağmur saniyede 1 ham can götürür (S16 kullanıcı değişikliği). Normal baş üstü koruma yağmuru tamamen keser.
- Son ıslanmadan 6 sn sonra, şemsiye üstteyse saniyede 1 ham can kuruma.
- Bekleme: `clamp(0.5 + 0.8 * yanKullanimSaniyesi, 0.8, 4.5) * (1 - beklemeAzaltma)`.
- Devam: koşu başına en fazla 1 kez, maliyet 1 elmas; yaklaşık 2,5 sn fan ve sonrasında yaklaşık 2 sn koruma.
- Fan sonrası yeni can kapasitesi 100 olur; başlangıç +50/+30/+20 tekrar verilmez. Şemsiye boostları koşu sonuna kadar sürebilir.
- Ana skor ulaşılan en uzak ileri mesafedir; geri/ileri tekrarları skoru artırmaz, altın ayrı kaynaktır. İlk demo yerel rekor tutar.

## 4. Karakter kamera çevre ve başlangıç

Tek özgün, stilize karakter yeterli. Yüzü kameraya dönük koşmaz; sırtı bize dönük, sahnenin derinine ilerler. Kamera biraz geride ve yüksekte, karakter alt orta bölgede olur. Şemsiye kıyafetin tamamını ve yaklaşan tehlikeyi kapatmamalı. Serbest kamera veya kamera döndürme gerekmez.

Yaya yolu geniş bir yaya adası/iki yol arasındaki yürüyüş alanı gibi kurgulanabilir. Üç şerit fiziksel duvarla ayrılmaz; döşeme ve konumla okunur. Solda ve sağda araç yolları, aralıklı aktif birikintiler, sınırlı dekor bulunur. İlk demo bir sokak görünümü kullanır; sonsuz içerik dekor sayısından çok karşılaşma sırasından gelir.

Başla akışı: Seçili boostların kontrolü -> ev veya dükkân kapısından çıkış -> şemsiye açma -> yaya yoluna yerleşme -> aktif koşu. Başlangıç için tek mekân seç ve uygula; tam bina içi üretme. İlk giriş yaklaşık 1,5–2 sn olabilir, tekrarlarda hızlı geçilebilir.

Girişte hasar, skor ve zorluk saati çalışmaz. Seçili boostlar gerçek aktif koşu başlangıcında tek işlemle düşer. İlk tehlike başlangıçta yaklaşık altıncı saniyeden önce gelmez.

Trafik yönü kamerayla birlikte çözülür. Arkadan yaklaşan araç görünmeden hasar veremez; gerekirse yönü açık erken görsel uyarı kullanılır. Sadece motor sesiyle uyarı yeterli değildir. Yağmur, far veya su efektleri birikinti ve araç okumayı örtmemeli.

## 5. Kontrol ve şemsiye durum makinesi

Güncel S11 kararı: oyuncu otomatik ileri koşar; sağ/sol swipe her gesture'da bir komşu şerit hedefi verir. İki şerit için iki ayrı swipe ve iki0.28sn geçiş gerekir. Tap/dikey sürükleme/sağ mouse hareket komutu değildir. İleri/geri ve boyuna offset yoktur; Pz aktif hız eğrisinin integralidir.

Şemsiye barı sağ alttadır. Swipe alanı diğer UI'nin altında tam ekrandır; pause/sonuç düğmeleri ve bar daha üst raycast sırasındadır. Hareket ve şemsiye farklı pointer sahipliğindedir, aynı parmak ikisini ele geçiremez. Pause/focus/yeni koşu/iptal/alan disable eski hareket niyetini temizler; hareket alanı iptali diğer şemsiye parmağını silmez. Fiziksel telefon/notch/iki parmak ergonomisi S24'te doğrulanacaktır.

Şemsiye barı u=[-1,+1]; merkez 0,15 ölü bölge; ilk koruma açılma eşiği |u|>=0,35, merkeze dönme eşiği |u|<=0,25 adayıdır. Görsel açı sürekli, mantıksal yan koruma eşikle yönlüdür; kısmi açıda yeni hasar yüzdesi eklenmez. Bırakmak/merkeze dönmek üst konuma getirir. Merkezden yeni yana sürükleme, hazırsa yeni komuttur. Tek seferde tek yan koruma vardır; sol-sağ geçiş toplam kullanım sayacını sıfırlamaz. Bekleme/zorunlu dönüş sonrası eski bar konumu otomatik aktive olmaz; önce merkez veya bırakma, sonra yeni yana giriş gerekir.

Mesafe skoru ulaşılan en uzak mantıksal ileri noktadır ve origin kaydırmasından etkilenmez. İleri/geri artık aktif kontrol değildir; dalga/altın kimliğiyle tek işleme kuralı korunur. Kamera payındaki segmentler erken toplanmaz. Her karşılaşma güncel hız integraliyle oyuncu ve araç hizasında üretilir; zarar gören şeritte kalındığında su kendiliğinden geride kalmamalıdır. Doğru şeride swipe veya yönlü şemsiye savunması mümkündür. S00 referans önerilerinin son uygulama düzeltmesi S11 raporundadır.

Şemsiye durumları: `Overhead`, `HeldLeft`, `HeldRight`, `Cooldown`. Ek olarak zorunlu dönüş sonrası yeni merkezden yana giriş gereksinimi tutulur. Görsel model açısı ve mantıksal koruma birbiriyle tutarlı olmalı.

Yana tutuşta geçen süre gerçek aktif oyun süresidir. Parmak erken kalkarsa veya bar merkeze dönerse üst konuma dönülür ve kullanılan süreden bekleme hesaplanır. Beş saniye sonunda zorunlu dönüş olur. Parmak basılı kalmışsa, bekleme dolunca kendiliğinden tekrar yan koruma başlamaz; merkeze getirip veya bırakıp yeni yana sürükleme gerekir. Sol–sağ değiştirmek süreyi sıfırlamaz. İki yön aynı beklemeyi paylaşır.

Beklemede şemsiye baş üstündedir ve normal yağmurdan korur. Bekleme sırasında gelen dokunuşlar hazır olur olmaz otomatik çalışacak kuyruk oluşturmaz. UI hazır/yanda/bekliyor durumlarını ve kalan süreyi gösterir.

| Yan kullanım | Temel bekleme | %20 kısaltmayla |
|---|---:|---:|
| 0,25 sn | 0,80 sn | 0,64 sn |
| 0,50 sn | 0,90 sn | 0,72 sn |
| 1 sn | 1,30 sn | 1,04 sn |
| 2 sn | 2,10 sn | 1,68 sn |
| 5 sn | 4,50 sn | 3,60 sn |

Beş saniye üst sınırdır. Normal dalgalar çoğunlukla yaklaşık 0,3–0,7 sn korunmayla karşılanabilecek şekilde denenir. Önceki sohbetlerde tartışılan ayrı perfect parry/savuşturma gücü bu demoya eklenmez.

## 6. Araçlar su hasarı ve trafik rezervasyonu

Şeritler soldan sağa 1–2–3. Aşağıdaki değerler şemsiye uygulanmadan önceki ham can kaybıdır; yüzde değildir.

| Araç | Sol şerit | Orta şerit | Sağ şerit |
|---|---:|---:|---:|
| Soldan motor | 20 | 0 | 0 |
| Sağdan motor | 0 | 0 | 20 |
| Soldan otomobil | 20 | 10 | 0 |
| Sağdan otomobil | 0 | 10 | 20 |
| Soldan minibüs | 30 | 20 | 10 |
| Sağdan minibüs | 10 | 20 | 30 |

Motor yalnızca en yakın yürüme şeridini, otomobil iki şeridi, minibüs üçünü de etkiler. Su yalnızca aktif birikintinin hizası ve dalganın erişim zamanında etkilidir. Araba görmek, birikintiye basmak veya bütün yol boyunca aracın yanında koşmak kendiliğinden hasar vermez.

İki yolda aynı anda yalnızca motor olabilir; çift motor zorunlu değildir. Otomobil veya minibüs geçerken karşı yol tamamen boş kalır. İlk demoda aynı tarafta da basit bir karşılaşma düzeni yeterli; araç yığınları eklenmez.

Tek trafik yöneticisi yer ayırır. Otomobil/minibüs iki tarafı, tek motor kendi tarafını, motor çifti iki tarafı birlikte rezerve eder. Araç gitse bile aktif dalga bitmeden yer serbest bırakılmaz. Karşı yoldaki dekoratif araçlar da kuralı bozmamalı.

Dalga başına tek isabet kaydı vardır. Birçok parçacık birçok hasar üretmez. Şerit geçişi sırasında oyuncunun gerçek konumu bir kez değerlendirilir; iki komşu şeritten çift hasar veya şerit çizgisinde hasarsız boşluk oluşmaz. Hızlı araçların küçük tetikleyiciyi atlaması, zaman/mesafe geçiş kontrolüyle önlenir.

Minibüsün en uzak şeridi de 10 vurur; sıfır hasarlı kaçış yoktur. Uzağa geçip kısa doğru korunma en iyi kaybı verir. Kalan küçük hasar kuruma ve nefes aralarıyla dengelenir. Bu kuralı çözmek için menzili sessizce iki şeride düşürme.

## 7. Can ıslanma kuruma ve görsel karşılık

Başlangıç kapasitesi `C = 100 + 50*Yagmurluk + 30*Cizme + 20*Sapka`; seçimler 0 veya 1'dir. Başlangıç canı H=C. Tam set 200'dür. Ham hasar H'den düşer, H sıfırsa kayıp başlar. Görsel ıslanma `W = 100 * (1 - H/C)` olarak 0–100 aralığına sıkıştırılır.

Sıçrama kaybı `hamHasar * (1 - dogruYandakiKoruma)`. Baş üstünde veya yanlış yandaysa o dalga için koruma 0. Yana tutuş sırasında üstten yağmur kaybı ayrıca `1 * aktifSaniye` (S16 kullanıcı değişikliği) olarak eklenir. Yağmur ve sıçrama tek hesap içinde takip edilir; aynı olay iki kez işlenmez.

Örnek: 0,4 sn doğru yan korunmayla uzak şeritte minibüs, temel %70 şemsiyede `10*0,30 + 6*0,4 = 5,4` ham can götürür. %80 koruma boostuyla 4,4 olur. 200 can kapasitesi hasarı yeniden yüzdeyle azaltmaz; yalnızca aynı kaybın çubuğu ne kadar doldurduğunu değiştirir.

Kuruma: Son yağmur/sıçrama kaybından sonra 6 aktif saniye geçsin, şemsiye üstteyse saniyede 1 ham can iyileşsin. Yeni hasar beklemeyi sıfırlar. Can kapasitesini aşmaz; duraklama, giriş, fan ve kayıp menüsünde işlemez. Can 0'a düşünce sonraki kuruma kaybı geri alamaz.

Sabit yüzde iyileşme kullanma: 200 canlı oyuncunun saniyede iki kat iyileşmesi istenmiyor. Her 35–45 aktif saniyede yaklaşık 10–12 sn sıçramasız nefes aralığı bir başlangıç önerisidir. Yağmur devam eder; üstteki şemsiye korur. On iki saniye temiz kalmak yaklaşık 6 ham can toparlatır.

Kıyafette kuru, hafif ıslak, belirgin ıslak, sırılsıklam aşamaları 0–1 materyal parametresiyle yumuşak değişir. Koyulaşma/parlaklık ve sınırlı damlama kullanılır. Islanma ayrıca hızı, kontrolü veya görüşü bozmaz. Fan aynı parametreyi kuruya indirir. Pahalı fiziksel su/giysi simülasyonu gerekmez.

## 8. Başlangıç boostları envanter ve görünümler

Beş sayısal boost: yağmurluk +50 can, çizme +30 can, şapka +20 can, şemsiye koruma %70 -> %80, şemsiye bekleme %20 daha kısa. Hepsi başlangıçta seçilebilen tek koşuluk stoktur. Temel şemsiye her zaman vardır ve normal kullanımda stok tüketmez.

Her türden en fazla bir adet seçilir. Stok yoksa o boost seçilemez ama boostsuz koşu daima ücretsizdir. Seçim/mağazaya bakma stok azaltmaz. Aktif koşu başlangıcında beş seçimin stoğu tek koşu kimliğiyle birer azalır. Çift tıklama veya tekrar gelen olay ikinci kez tüketmez. Elmasla devam yeni boost tüketimi değildir.

Yeni koşuda bir önceki yüklemeyi haber vermeden otomatik harcama. Seçili etkiler, stok adetleri ve başlangıç canı açık görünür. Yalnızca şemsiye kapalı alanda açılınca değil, gerçek RunStart anı tüketim sınırıdır; giriş iptalinde tüketim oluşmamalı.

Bot yoktur. Kıyafetler ayrı vücut hasarı simüle etmez; ortak başlangıç dayanımı verir. Şemsiye boostu maksimum 5 sn tutuşu ve şerit hızını değiştirmez. İlerideki üst sınır adayları %85 yan koruma ve %25 bekleme azaltmadır; ilk demoda çok sayıda seviye yoktur.

Tasarımlar/görünümler kalıcı açılabilir; sayısal stok tek koşuluktur. Bunlar farklı ürünlerdir. Bir görünümü almak otomatik olarak sınırsız +50 can vermemeli; UI neyin alındığını açıklamalı. İlk içerik bir karakter, temel kıyafet modelleri ve az sayıda renk/desendir.

## 9. Sonsuz üretim hız tavanı ve adil karşılaşma

Sonsuz yol modüler parçalardan kurulur, arkada kalanlar yeniden kullanılır. Araç ve efektler uygun havuzlardan alınır. Uzun koşuda nesne sayısı ve dünya koordinatları sınırsız büyümemeli. Mesafe, tehlike ve toplama kimlikleri tekrar oluşmamalı.

Üretici salt rastgele araç fırlatmaz. Birikinti bölgesi -> geçerli trafik rezervasyonu -> araç/çift motor deseni -> olay zamanı -> görünürlük/erişilebilirlik kontrolü -> kabul veya sakin alternatif sırasını izler. En az yedi temel araç deseni vardır. Aynı desenin arka arkaya aşırı tekrarı konfigürasyonla sınırlandırılır; ilk ağırlıklar, evreler ve tekrar sınırları S00 raporu bölüm 5 ile denge-ayarlari.json içindedir; S23 oynanışıyla ayarlanır. İlk iki olay ters taraflı tek motor, ilk minibüs >=45 sn, aynı desen en çok iki, kaynak tarafı en çok üç, son üç olayda en çok bir minibüs başlangıç önerileridir. Üretici en fazla 12 aday dener; geçerli aday yoksa sakin kesit bırakır. Sakin pencere başlangıçları 35–45 sn arayla önceden seçilir; 10–12 sn boyunca eski dalga da bulunmaz. Bunlar ticari oyunlardan çıkarılmış gizli sayılar değildir.

İlk otomatik koşu hattı hızları: oyuncu 3 -> 4,5 m/sn (controller offset hızı buna kısa süreli eklenir; toplam göreli hız adalet kontrolüne girer), motor 14 -> 18, otomobil 12 -> 16, minibüs 10 -> 14. Bunlar prototip dünya ölçeği değerleridir. İlk 15 sn düşük hız, 15–180 sn yumuşak artış, 180 sn sonrasında sabit tavan denenir. Şerit geçiş süresi, hasar ve menzil hızla gizlice değişmez.

İlk tehlike yaklaşık 8–12 aktif saniyededir. S15 kullanıcı isteğiyle sonraki olay hedef aralıkları ilk45sn6–9,45–90sn4.5–6.5,sonrası3.8–5.5sn oldu; trafik rezervasyonu ve gerekli hazırlık her zaman önceliklidir. Görünür hazırlık yaklaşık 2,2 sn adaydır. Oyuncu ve araç bağıl hızı 20 m/sn ise olay yaklaşık 44 metre önceden gerçekten okunmalıdır; yalnızca doğma mesafesi yetmez. Yeni controller ile ileri offset hızı da bağıl hız hesabına katılır: 20+2 m/sn örneğinde pay hariç 48,4 m. Bütün izinli offsetlerde 2,2 sn görünür uyarı korunur.

Minibüs dizileri temel %70 şemsiye ve yaklaşık 0,5 sn makul savunma ile doğrulanır; gerekli yan koruma anları arasında yaklaşık 2 sn ilk kontrol aralığıdır. Oyuncu gereksiz 5 sn tutup uzun bekleme oluşturursa kendi hatasının maliyeti olabilir. Oyuncunun anlık beklemesini izleyip sürekli minibüsleri silerek girdiyle üretici sömürülür hale getirme.

Aynı seed ve konfigürasyon aynı tehlike kararlarını üretsin. Görsel rastgelelik üreticinin dizisini bozmasın. Boost satın alındı diye gizlice daha zor olay, daha fazla minibüs veya daha az para üretilmez. İyi oynayan oyuncunun uzun koşabilmesi kabul edilir; onu bitirmek için sınırsız hız eklenmez.

## 10. Elmasla devam fan ve koşu durumları

Koşu durumları en az giriş, aktif koşu, duraklama, kayıp seçimi, fan, güvenli dönüş ve sonuç olarak ayrılır. Aktif koşu saati hızlanma ve zamanlı tehlikeleri ilerletir. Otomatik koşu hattının ilerlemesi bu saatle hesaplanır; mesafe skoru ise karakterin ulaştığı en uzak mantıksal ileri noktadır. Geri adım saati veya skoru geri sarmaz. Menüde/fanda ilerlemez.

Can 0 -> dünya durur -> 1 elmasla 100 can veya koşuyu bitir -> elmas bir kez düşer -> yaklaşık 2,5 sn fan -> güvenli dönüş. İlk demo bir koşuda en fazla bir devam içerir. Bu sınır kullanıcıya görünürdür.

100 can ve tam kuruma için çalışma kuralı: Başlangıç kıyafet bonusları ilk cana bir kez verilmiş ve kayıpta harcanmıştır. Fan sonrası C=100, H=100, W=0. +50/+30/+20 tekrar verilmez. Kıyafet görünümü kalabilir. Şemsiye modifikasyonları o koşunun sonuna kadar sürer. Bu davranış devam kartında yazılır.

Yakın araç/dalgalar temizlenir; şemsiye beklemesi ve eski dokunuşlar temizlenir; controller boyuna offset nötre döner; yaklaşık 2 sn geçici koruma olur. Koruma sonrası ilk yeni dalga en az 2,2 sn görünür uyarıyla gelir; yalnızca 2 sn koruma verildi diye anlık dalga başlatılmaz. Mesafe, kazanılmış altın ve zorluk saati korunur. Para tekrar doğmaz, koşu geriye sarılmaz. İkinci kayıpta sonuç ekranına gidilir.

Fan portatif küçük bir cihaz/efekt olabilir; yeni bir sahne veya ev dönüşü gerekmez. Can kapasitesi 200 tutulup yalnızca 100 doldurulursa karakter yarı ıslak olur; bu plan bunu yapmaz. Tam kapasiteye dönüş gibi alternatifler sonradan ayrı tasarım değişikliğidir.

## 11. Para mağaza ve demo ekonomisi

Altın koşuda toplanır, boost stokları ve kalıcı tasarımlarda kullanılır. Elmas devam içindir. Üçüncü para, enerji bileti, tamir, ganimet kutusu veya battle pass yoktur.

İlk test fiyatları: Şapka 10, çizme 15, yağmurluk 25, şemsiye koruma 20, şemsiye bekleme 20 altın; tam set 90. Bunlar bir örnek koşu yaklaşık 30 altın veriyorsa denenecek çalışma değerleridir. Gerçek kazanç ölçülmeden nihai ekonomi sayılmaz. Sürekli stok harcamak koşuya giriş ücreti gibi hissettirmemeli.

S17 uygulama kararı: ilk kalıcı ürün mevcut sarı-beyaz alternatif şemsiye görünümü,60altın test fiyatıyla sunulur. Satın alma kilidi açar; ayrı Seç ile kullanılır ve can/koruma değişmez. Varsayılan kırmızı görünüm ücretsiz seçilebilir. Final fiyat/insan ekonomi onayı S23’te kalır.

Altın dizileri güvenli veya daha riskli rotaya davet edebilir. Para toplamak oyuncuyu imkânsız hasara zorlamaz. Tuşa basmak, menüde beklemek, fan animasyonu veya aynı nesneyi tekrar göstermek altın üretmez. Para toplanması bir kez işlenir.

Demo gerçek ödeme almaz. Yerel cüzdan, sanal satın alma ve test stoklarıyla akış tamamlanır. Başlangıç için cömert deneme stoğu ve 3 test elması kullanılabilir. Bunlar gerçek gelir/elde tutma ekonomisi verisi değildir.

Gerçek IAP, reklam, makbuz doğrulama, iade ve güvenli para cüzdanı demo sonrası ayrı kapsamdır. Yerel JSON gerçek para güvenliği sağlamaz. Demo bitmeden hesap/Cloud Save/mağaza SDK'ları sırf hazır olsun diye eklenmez.

## 12. İlk görev araştırma talimatı ve ilk prompt

Yeni projenin ilk işi **S00**'dır. Amaç Temple Run/Temple Run 2, Subway Surfers ve Minion Rush'ın koşu üretimi ve oyuncunun geri gelme nedenlerini kanıtlarla inceleyip bu oyuna uygulanabilir bir algoritma tasarlamak.

Araştırma başlıkları:

1. İlk koşu, ilk başarı, ilk hata ve yeniden deneme akışı.
2. Yol/parça/desen üretimi, güvenli rota, tekrar sınırı ve rastgelelik.
3. Hız eğrisi, tepki süresi, yoğunlaşma ve nefes aralığı.
4. Para dizilerinin rota seçimine etkisi ve risk/ödül ilişkisi.
5. Koşu öncesi stoklu boostlar, kalıcı gelişim ve görünüm ayrımı.
6. Devam/canlanma akışı, fiyatı ve koşu sonucuna etkisi.
7. Kişisel rekor, kısa hedef, koleksiyon ve görsel/ses geri bildirimi.
8. Günlük/haftalık/mission gibi meta sistemlerin etkisi; bunları demoya otomatik eklemeden sonraki kapsam olarak ayır.
9. Gözlenebilen uyarlanabilir zorluk işaretleri; kanıt olmadan ödeme/kişiselleştirme algoritması varsayma.
10. Hangi tasarımın hangi ölçümle test edileceği: tekrar koşma, D1/D7, boost kullanımı, stok bitince ayrılma, devam sonrası dönüş.

Her oyun için tam ad, sürüm/platform, kaynak ve tarih belirt. Minion Rush'ın incelenen sürümünün modunu doğrula; yalnızca isminden sonsuz koşu davranışı varsayma. Eski sürüm videosunu güncel uygulamaymış gibi kullanma.

Kanıt yöntemi: Önce resmî yardım/mağaza/geliştirici açıklamaları, sonra tarih/sürümü belirli oynanış kaydı. Uygun yerel APK/uygulama dosyası veya çalışma zamanı kaydı varsa kurulu REA becerisi ve mevcut araçlarla hedefe yönelik analiz yap. Dosya yoksa REA ile decompile yapılmış gibi raporlama. İnceleme için hedef gerektiğinde neyin eksik olduğunu yaz; kamuya açık gözlemle yanıtlanabilen işi sürdür.

Kapalı sunucu tarafı kişiselleştirme, A/B test veya saklı ağırlıklar gözlemle tam çıkarılamayabilir. Her bulguyu **gözlendi**, **çıkarım**, **bilinmiyor** olarak ayır; güven düzeyi ve kaynak/zaman damgası veya REA Evidence kimliği ver. Aynısını yapan makul bir algoritma önerilebilir, ancak özgün oyunun birebir kodu diye sunulmaz. Üçüncü taraf karakter/varlık/marka yerine bu oyunun özgün yağmur temasına uygulanır.

S00 çıktısı `docs/REFERANS_ANALIZI.md` ve gerekiyorsa `docs/evidence/` dizinidir. Raporda üç oyun karşılaştırması, gözlem/çıkarım tablosu, bizim desen seçicimizin sözde kodu, ağırlık/kısıt önerileri, kısa oturum döngüsü, demo kapsamındaki geri dönüş araçları ve test hipotezleri bulunur. Kaynak dosyası olmadığı için kapalı algoritma doğrulanamaması, rapor bunu dürüstçe sınırladığı sürece bütün projeyi süresiz durdurmaz.

### Yeni projeye gönderilecek ilk prompt

```text
AGENTS.md ve PROJE_PLANI.md dosyalarını oku. Bu proje Unity ile Android için
özgün bir yağmurlu sonsuz koşu demosudur. Ayrı öğrenme/kurs planı istemiyorum;
uygulamayı sen yap, gerekli açıklamaları yaptığın işin yanında kısa ver.

İlk görevimiz S00. Kurulu reverse-engineer-anything becerisini uygun hedef
kanıtı olduğunda kullanarak Temple Run/Temple Run 2, Subway Surfers ve
Minion Rush'ın koşu üretimi, zorluk ritmi, para rotası, boost, devam ve
oyuncuyu geri getiren döngülerini kanıta dayalı tersine mühendislikle incele.
Tam görev ve kanıt kuralları PROJE_PLANI.md bölüm 12'de.

Kaynak/APK/runtime kanıtı olmadan gizli algoritmayı çıkarmış gibi davranma.
Gözlem, çıkarım ve bilinmeyeni ayır. Erişilebilen resmî kaynak ve oynanıştan
faydalı analizi tamamla; gerekiyorsa binary incelemenin eksik hedefini belirt.
Sonucu docs/REFERANS_ANALIZI.md dosyasına yaz ve özgün oyunumuzun adil
karşılaşma/ödül algoritmasına somut öneri ve sözde kod olarak uyarla.

Henüz Unity koduna geçme. S00 çıktısını ve kabul ölçütlerini tamamladıktan
sonra PROJE_PLANI.md ilerleme kaydını güncelle; sıradaki görev kimliğini yaz.
Sonraki “sırada ne var” isteğimde bu kayıttan devam et.
```

## 13. Uygulama görev tablosu

Başlangıç durumu kasıtlı olarak bütün üretim görevlerinde TODO'dur. Bu dosyanın hazırlanması veya aracın kurulması görevleri tamamlamaz. S00 için 22 Kasım araştırma kanıtı aşağıda işlendi; diğer görevler henüz uygulanmadı. Normal bağımlılık bir önceki görevin tamamlanmasıdır; gerçek değişiklik/engel varsa gerekçesi ilerleme kaydına yazılır.

| Kimlik | Görev | Durum | Kanıt veya kısa not |
|---|---|---|---|
| S00 | Referans tersine mühendisliği ve geri dönüş algoritması | DONE | 2026-11-22 docs/REFERANS_ANALIZI.md; resmî belge araştırması, sürüm sınırı, G/Ç/B, algoritma ve ölçüm planı; yerel hedef yok |
| S01 | Mevcut proje kontrolü veya Unity kurulumu/proje başlangıcı | IN_PROGRESS | docs/evidence/S01_PROJE_REPO.md ve S01_CODEX_PC.md; PC temel kontrolü geçti, Android build/cihaz ertelendi; S02 için bağımlılık istisnası var |
| S02 | Koşu durumları ve aktif oyun saati | DONE | docs/evidence/S02_SAAT_DURUM.md; 17 EditMode + 3 PlayMode geçti, gerçek kare/pause/restart/UI hedefleri, 665 dosyada meta/script hatası yok; RunLoop.unity + SessionRoot.prefab bağlı |
| S03 | Sokak, kamera, üç şerit ve sınırlı ileri/geri hareket | DONE | docs/evidence/S03_HAREKET_SOKAK.md; Player/StreetSegment/VisualSlot, kamera, 3 şerit, bounded offset, score/origin; 31 EditMode + 6 PlayMode geçti. Geçici 100m test koruması S09'da kaldırılacak |
| S04 | Sol controller ve sol sürüklemeli şemsiye barı | DONE | docs/evidence/S04_SOL_KONTROLLER.md; PC 43 EditMode +10 PlayMode, iki sentetik EventSystem pointer, 4 ekran oranı/raycast; fiziksel telefon ergonomisi/çoklu touch S01/S24 açık. S06 süre/koruma henüz yok |
| S05 | Can, ıslanma, temel HUD, kayıp ve yeniden başlatma | DONE | docs/evidence/S05_CAN_ISLANMA.md; 58 EditMode +14 PlayMode; gerçek HUD düğmeleri/kayıp/restart/model swap ve dört ekran oranı; cihaz testi açık |
| S06 | Şemsiye yönleri, 5 sn sınırı ve kullanım bazlı bekleme | DONE | docs/evidence/S06_SEMSIYE.md;84 EditMode +20 PlayMode, gerçek süre/forced dönüş/rearm/pause/model swap; cihaz testi açık |
| S07 | Araç–birikinti–dalga ve tekil hasar | DONE | docs/evidence/S07_BIRIKINTI_DALGA.md;116 EditMode +25 PlayMode, gerçek araç/birikinti/tek hasar/koruma/geri adım/kuru geçiş; cihaz açık |
| S08 | Üç araç profili ve iki yol rezervasyonu | DONE | docs/evidence/S08_TRAFIK_REZERVASYON.md;176 EditMode +31 PlayMode,49ikili kombinasyon, gerçek7profil/pair/araç sonrası wavekilidi/model swap; önceki adımlar yeniden doğrulandı |
| S09 | Sonsuz yol, yeniden kullanım ve uzun koşu kimlikleri | DONE | docs/evidence/S09_SONSUZ_YOL.md;183 EditMode +35 PlayMode,3000m/11origin/112grup; bounded pools,100m guard0, meta842/0hata/0uyarı |
| S10 | Desen seçici, hazırlık süresi ve adil karşılaşma üretimi | DONE | docs/evidence/S10_URETICI.md;202 EditMode +42 PlayMode,3600m/126olay/14origin/quiet0ihlâl; seed replay,4oran,858meta0/0; cihaz/insan oynanışı açık |
| S11 | Hız eğrileri, hizalı karşılaşma ve swipe/sağ alt şemsiye | DONE | docs/evidence/S11_HIZ_SWIPE.md;231Edit+46Play,5253.75m/20origin/125hizalıolay,10/3/10savunma,4oran/öncekikontroller;876meta0/0 |
| S12 | Yağmur maliyeti, kuruma ve nefes araları | DONE | docs/evidence/S12_YAGMUR_KURUMA.md;240Edit+53Play,100/200hamoran,gerçekbar10/6/13toplam,5253.75m/125hizalıolay,882meta0/0 |
| S13 | Altın toplama ve çalışma anı cüzdanı | DONE | docs/evidence/S13_ALTIN_CUZDAN.md;252Edit+59Play,7tek-kredi,5253.75m/210altın/ençok7nesne,4oran,899meta0/0 |
| S14 | Tek koşuluk boost envanteri ve başlangıç seçim ekranı | DONE | docs/evidence/S14_BOOST_SECIMI.md;263Edit+66Play,32kombinasyon/0stok/native200/4oran,918meta0/0;S15tüketimbekliyor |
| S15 | Kapıdan çıkış, şemsiye açılışı ve başlangıç tüketimi | DONE | docs/evidence/S15_GIRIS_TUKETIM.md;278Edit+74Play,3→2tekdebit/iptal/skip,gesture/sugörünümü,161hizalıolay,934meta0/0 |
| S16 | Yerel kayıt, işlem tekrarı koruması ve yeniden açılış | DONE | docs/evidence/S16_KALICI_KAYIT.md;295Edit+78Play,ayrıPlaycoldload/7altın/3→2stok/yedek-IO-tekharcama,949meta0/0 |
| S17 | Altınla stok/görünüm satın alma ve sade mağaza | DONE | docs/evidence/S17_MAGAZA.md;300Edit+90Play,native200→50/coldload/0bakiye/tekharcama/4oran,968meta0/0 |
| S18 | Elmasla devam, fan ve güvenli dönüş | DONE | docs/evidence/S18_FAN_DEVAM.md;305Edit+96Play,nativeFan/tekdebit/koruma/Results,portre/kenarhizası/12parça,985meta0/0 |
| S19 | Özgün karakter, kıyafetler, araç modelleri ve animasyon | IN_PROGRESS | Kullanıcı sanat üretimini öne aldı. ArtSource/Production/TESLIM_NOTLARI.md; 45 model ailesi ve Unity görsel prefabları, 10 başlangıç hareketi. S19 PC bağlantıları doğrulandı:8outfit/8clip/ortak saat/grip/model swap; docs/evidence/S19_KARAKTER_UCUS.md. Final eklem/kıyafet/lisans/sanat kabulü ertelendi; S20 bağımsız ilerleme istisnası |
| S20 | Yağmur/su efektleri, ıslak materyal ve ses | IN_PROGRESS | PC entegrasyonu doğrulandı:3su perdesi/12damla/.9snkozmetik,yağmur/impact/şemsiye/kuruma/Fan/coin/UI ve11WAV. docs/evidence/S20_SU_EFEKT_SES.md. FinalFX/ses/insan ve cihaz kabulü açık;S21 bağımsız ilerleme istisnası |
| S21 | Menü, HUD, dokunma alanları, kısa öğretim ve ayarlar | IN_PROGRESS | 2026-11-26 görsel/hissiyat yenilemesi: ana ekran/ayarlar/duraklat/boost alt sayfası/HUD/devam kartı yeniden tasarlandı, menülerde HUD gizli, ayarlar arkasında eski iptal/devam reddi, bağlamsal ipucu. Ayrıca sokak 1+3+1, CC0 çevre/araç/karakter, evden çıkış+kamera yayı (S19/S20 sanatının yerini geçici olarak alır). docs/evidence/S21_GORSEL_HISSIYAT.md; 345Edit+121Play (4. tur: su menzili görseli, fan). Telefon güvenli alan/dokunma/ses-titreşim cihaz kontrolü açık |
| S22 | Demo içi geri dönüş döngüsü ve yerel ölçüm olayları | DONE | 358 EditMode + 131 PlayMode geçti. Canlı 540×960 sonuç, son darbe, rekor, altın ve yerel JSONL doğrulandı. |
| S23 | Denge ve başlangıç/tam boost karşılaştırması | IN_PROGRESS | `gemini-arcade-v4` ritmi, 120 tohumlu planlayıcı ve canlı boostsuz merkez koşusu doğrulandı. Tam boost insan oynanışı kabulü açık. APK ve cihaz ölçümü kullanıcı isteğiyle S24'te ilerler. |
| S24 | Android uzun koşu, performans ve kullanıcı testi | IN_PROGRESS | `RunLoop` Android derlemesine tanımlı, Android modülü mevcut. APK ve cihaz performans testi açık. |
| S25 | Paylaşılabilir demo çıktısı ve teslim kontrolü | TODO | |

## 14. Görev kabul ölçütleri

### S00 Referans analizi

Üç oyun için kaynak/sürüm sınırı, gözlem/çıkarım ayrımı ve uygulanabilir desen/ödül önerisi var. Yerel hedef varsa gerçek REA kanıtı kaydedilmiş; yoksa bu sınır açık. Araştırma raporu ve sonraki görev kaydedilmiş. Henüz Unity sistemi geliştirilmiş sayılmıyor.

### S01 Proje başlangıcı

Önce mevcut klasörler, `ProjectVersion.txt`, paketler ve sahneler kontrol edilir. Proje varsa korunur; yoksa desteklenen kararlı Unity/URP 3D kurulumu uygun konumda yapılır. Git/.gitignore ve .meta korunur. Android modülleri doğrulanır ve basit telefon çıktısı erken denenir. Gerekli hesap/lisans işlemi gerçek kullanıcı sınırıdır; kod ödevi değildir.

### S01 için 22 Kasım PC geliştirme istisnası

Kullanıcının telefonu iOS; mevcut hedef Android kalır. Erken Android build/cihaz kontrolü araç zinciri sorunlarını önceden yakalamak içindi. Fiziksel Android bulunmadığı için bu bölüm ertelendi. PC Editor Play Mode'un gerçek kare ilerlemesi ve hatasız konsolu doğrulandı (docs/evidence/S01_CODEX_PC.md). S01 tamamlandı sayılmaz; ancak PC'de bağımsız kurulabilen S02 ve takip eden mekanik çalışmaları için başlangıç bağımlılığı karşılanmış kabul edilir. Sıradaki uygulama S02; Android işi geri dönülecek açık kontrol olarak S01/S24/S25'te korunur. Bu istisna Android performansı veya dokunmanın PC'de doğrulandığı iddiası değildir.

### S02 Durum ve saat

Giriş/aktif/duraklama/kayıp/fan/sonuç durumları ve aktif saat ayrıdır. Duraklama mesafe, zorluk ve hasarı ilerletmez. Yeniden koşu tüm koşu verisini doğru sıfırlar. Başka sistemler kendi başına ayrı, çelişen saatler üretmez.

### S03 Hareket ve kamera

Güncel S11 kontrolü otomatik ileri koşu ve komşu şeride ayrık swipe şeklindedir; eski ileri/geri offset artık aktif değildir.0–2şerit sınırı/iki komşu geçiş, root motion ayrımı, en uzak skor/origin ve arkadan kamera korunur. Player/StreetSegment davranış kökü, VisualRoot ve collider/uç sözleşmesi15.1'e göre sürer.

### S04 Girdi

Güncel S11 kontrolü: joystick yok; sağ/sol swipe ve sağ alt şemsiye barı vardır. Bir gesture bir komşu şerit, dikey/ilerigeri yok. İki farklı pointer birbirini ezmez; bar üzerinde başlayan parmak şerit komutu vermez. Pause/focus/reset/disable/cancel eski gesture veya bekleyen lane isteği üretmez; hareket iptali şemsiye kanalını korur.

### S05 Temel döngü

100 can, tek kaynaklı ıslanma, kayıp ve yeniden başlatma çalışır. Can sınırları ve yüzde doğru; HUD esas veriyi gösterir. Bir baştan sona küçük oynanış döngüsü vardır; henüz final sanat gerekmez.

### S06 Şemsiye

Bar yönü, merkez/bırakma, zorunlu 5 sn dönüş, yeni merkezden yana giriş gereksinimi ve ortak bekleme doğru. Yön değişimi süreyi sıfırlamaz. Tablodaki bekleme örnekleri doğru, bekleme üst yağmuru korur. Koruma boostu için veri noktası vardır; stok sistemi henüz şart değildir.

### S07 Birikinti ve dalga

Kuru yoldan geçen araç hasar oluşturmaz. Aktif birikinti, araç zamanı ve oyuncu alanı kesişince tek dalga/tek hasar olur. Parçacık sayısı hasarı artırmaz. Şerit geçişi çift vuruş veya boşluk üretmez.

### S08 Trafik

Altı yönlü hasar satırı ve motor çifti doğru. Otomobil/minibüs karşı yolu dalga bitene kadar kilitler. Yüksek hızda temas atlanmaz. Geçerli/geçersiz ikili kombinasyonlar anlamlı kontrollerle doğrulanır.

### S09 Sonsuz yol

Yol parçaları arasında boşluk/üst üste binme yok, havuz/aktif nesne sayısı sınırsız artmıyor. Uzun koşuda konum ve kimlik tekrarları hasar veya para çoğaltmıyor. Aynı hatayı üretmeye yetecek seed ve olay kimliği bulunuyor.

### S10 Üretici

S00 önerileri kilitli hasar/rezervasyonla uyumlu desen seçiciye çevrilmiş. Güncel otomatik ileri hız zarfı ve tüm yanal başlangıç şeritlerinde okunabilir uyarı, rezervasyon, zamanlı araç/birikinti hizası ve ulaşılabilir savunma rotası doğrulanır; yalnız tek şerit kontrol edilmez. Görünür hazırlık, iki şerit geçişi, makul şemsiye yeniden hazır olma, tekrar sınırı ve sakin aralık denetleniyor. Kurala uymayan olay daha güvenli alternatifle değiştiriliyor. Ücretli yükleme gizli zorluk artışı yaratmıyor.

### S11 Hız

Oyuncu ve araçlar yumuşak biçimde belirlenen tavana çıkar, sonra sabit kalır. Duraklama/fan saati büyütmez, devam hızı sıfırlamaz. Hasar ve menzil aynı kalır; en yüksek hızda uyarı okunur.

### S12 Kuruma

6 sn temiz süre, üst durumunda 1 ham can/sn, yeni hasarda sıfırlama ve kapasite sınırı doğru. 100 ve 200 can örnekleri karşılaştırılmış. Sakin kesitler anlamlı küçük toparlanma sağlar; can sıfırdan geri doğmaz.

### S13 Altın

Okunabilir para dizileri bir kez toplanır. Mesafe skoru ile cüzdan ayrıdır. Para yolu imkânsız hasara zorlamaz. Geri adımla aynı altına dönülmesi kimlik defteri sayesinde ikinci kazanç üretmez. Yeniden kullanılan nesne veya tekrar çağrı cüzdanı iki kez artırmaz.

### S14 Boost seçimi

Beş boost türü, stok 0 kontrolü, birer seçim ve 100–200 başlangıç canı doğru. Seçim henüz harcamaz. Görsel seçimden bağımsız çalışma anı istatistiği oluşturulur. Boostsuz koşu ücretsizdir.

### S15 Giriş ve tüketim

Kapıdan çıkış/şemsiye açma/kontrol devri çalışır. Girişte hasar/mesafe yok. Gerçek RunStart'ta seçili stok bir kez düşer; iptal ve çift tıklama fazladan harcamaz. İlk tehlike güvenli hazırlık payına uyar.

### S16 Kayıt

Altın, elmas, stok, görünüm ve ayarlar uygulama kapanıp açılınca korunur. Dosya yok/bozuk durumunda tutarlı varsayılan ve kurtarma var. Yinelenen başlangıç/devam/satın alma işlemi çift harcatmaz. Yerel kayıt gerçek ödeme güvenliği diye sunulmaz.

### S17 Mağaza

Altınla stok ve görünüm farklı ürünler olarak alınır. Yetersiz bakiye, tekrar tıklama ve geri dönüş doğru. Ürün etkisi/adedi/fiyatı görünür; Başla otomatik satın alma yapmaz. Gerçek para bağlantısı eklenmez.

### S18 Fanla devam

Bir elmas bir kez harcanır, aynı koşuda tekrar boost tüketilmez. C=H=100 ve W=0'a dönülür, ilk can bonusları yenilenmez. Şemsiye modları, mesafe, zorluk ve kazanılmış altın korunur. Yakın tehlikeler/komutlar temiz, güvenli dönüş var. İkinci kayıp sonuçtur.

### S19 Karakter ve animasyon

Tek tutarlı karakter, yağmurluk/çizme/şapka/şemsiye ve üç araç türü sahne ölçeğine uygun. 15.1 sözleşmesine göre hareket bileşenleri değişmeden görsel model yerleşmiş; animasyon ikinci hareket kaynağı değil. Bir görsel model değişim denemesiyle prefab referansları, rig/kıyafet/tutuş, collider ölçüsü ve ıslaklık uyumu doğrulanır. Kaynak/lisans kaydı mevcut. Çok sayıda karakter veya kombin gerekmiyor.

### S20 Efekt ve ses

Su yönü, yağmur maliyeti, şemsiye, dolum ve fan okunur. Islaklık materyali H/C ile tutarlı ve fanla kuruyor. Sessizde kritik uyarı anlaşılır. Ekran efekti tehdit görüşünü kapatmıyor; pahalı gerçek su simülasyonu eklenmemiş.

### S21 Arayüz ve akış

Ana ekran, boost seçimi, koşu HUD'u, kayıp/devam, sonuç ve mağaza anlaşılır. Kısa bağlamsal işaretler kontrolü öğretir; uzun zorunlu eğitim veya yeni bölüm modu yok. Telefon oranları, güvenli alan, ses/titreşim/duraklama kontrol edilmiş.

### S22 Geri dönüş ve ölçüm

S00 raporundan demo kapsamına uyan kişisel rekor, görünür kozmetik hedefi, okunaklı ödül ve hızlı yeniden deneme akışı uygulanır. Yeni görev/season sistemi eklenmez. Yerel veya mevcut araçlarla run_start/end, yükleme, hasar kaynağı, şemsiye kullanımı, altın ve devam olayları ölçülebilir. Her kare olay gönderilmez.

### S23 Denge

Boostsuz ve tam boostlu koşu, minibüs minimum kaybı, uzun tutuş spamı, sadece merkezde durma ve stok tüketimi incelenmiş. Ham hasar/yüzde karışmıyor. Değiştirilen ayar ve gerekçesi kaydedilmiş. Gerçek kullanıcı/oynanış ölçümü yoksa bunu sonuç diye sunma.

### S24 Android kontrolü

Gerçek cihazda uzun koşu, arka plana geçiş, yeniden açılış, çoklu dokunma, kayıt ve fan denemeleri yapılır. Profil ölçümüne göre yağmur/gölge/nesne yükü ayarlanır. Başlangıç hedefi orta cihazda 60 fps, uygun düşük cihazda tutarlı 30 fps seçeneğidir; ölçülmeden garanti verilmez.

### S25 Demo teslimi

Tekrar üretilebilir Android çıktı, build yolu/sürüm notu, bilinen eksikler, kontrol açıklaması, ayar kaynağı ve son ilerleme kaydı vardır. Yerel demo çıktısı kamuya yayın değildir. Gerçek IAP/reklam veya Play Store yayını ayrı istek olmadan yapılmaz. Şartnamedeki demo sistemleri doğrulanmış veya kalan açıklar net biçimde kaydedilmiştir.

## 15. Teknik uygulama ilkeleri

Unity'nin desteklenen kararlı sürümü, URP 3D ve C# başlangıç tercihidir. Gerçek proje varsa editör/paket sürümleri korunur. Yeni projede uygun LTS sürümü seçilir; yalnızca bir videoya uymak için sürüm değiştirilmez. Android ilk aşamalarda cihazda denenir.

Hareket, girdi, şemsiye, can/kuruma, trafik, dalga, yol, cüzdan/stock, kayıt ve görünüm sorumlulukları ayrılır. Gerekmediği halde ECS, ağır miras ağacı, servis altyapısı veya çok sayıda yeni paket eklenmez. Script, Inspector ve prefab/sahne bağlantıları beraber tamamlanır.

ScriptableObject tasarım tanımları için; normal çalışma anı verisi stok/can/cüzdan için kullanılır. Ortak tanım varlığını oyuncunun değişken stoğu haline getirme. Yerel kayıt sürümlenebilir basit JSON olabilir. .meta/GUID ilişkileri ve sürüm kontrolü korunur.

Bir sistemin sahibi tek olsun: aynı hareketi root motion ve kod iki kez yapmasın; aynı canı UI ve dalga scripti ayrı ayrı yönetmesin; aynı trafiği her araç kendi başına üretmesin. Hata veya sınır durumuna uygun anlamlı test kullan; uygulanmamış davranış için test geçti denmez.

### 15.1. Değiştirilebilir modeller ve prefab düzeni — 22 Kasım 2026

Tam çizim/model listesi, sekiz kıyafet kombinasyonu, beş ıslaklık referansı, ücretsiz araç sınırları ve kopyalanabilir üretim istekleri `docs/GORSEL_MODEL_URETIM_REHBERI.md` içindedir. Görsel referansları şimdi hazırlanabilir; nihai modele dönüşüm ve Unity uyumu ayrıca doğrulanır.

Kullanıcı gereksinimi: karakter, kıyafet, şemsiye, otomobil, minibüs, motosiklet, yol, kaldırım, ev ve dükkân görselleri prefab bağlantıları üzerinden değiştirilebilmeli. Oyun mantığı belirli bir modelin mesh adına veya çocuk sırasına bağlanmamalı. S03'te Player ve StreetSegment davranış prefabları ile VisualSlot uygulandı; gerçek karakter/yol görünüm değişimi kök/collider/kamera/pivot/segment uçlarını ve koşu verisini korudu. Araç/şemsiye/dalga davranış kökleri kendi görevlerinde aynı sözleşmeyle kurulacak.

Model, nesnenin görünüşünü oluşturan mesh/rig/materyal varlıklarıdır. Prefab, modelle beraber gerekli bileşenleri, bağlantıları ve alt nesneleri tekrar kullanılabilir halde tutar. Kaynak: [Unity 6000.3 Prefabs](https://docs.unity3d.com/6000.3/Documentation/Manual/Prefabs.html) ve [Prefab Variants](https://docs.unity3d.com/6000.3/Documentation/Manual/PrefabVariants.html). Karar, Unity craft-game-floors/placeholder-assets rehberiyle birlikte değerlendirilmiştir.

Uygulama önerisi: Önce ölçüsü/tarzı tutarlı basit modeller, sonra aynı sözleşmeyi koruyan final görseller. Bütün final sanatını başta üretmek ölçü/oynanış değişiminde yeniden iş çıkarabilir; tüm görselleri sona bırakmak okunabilirlik ve kamerayı geç sınamaya yol açar. İlk prefab yapısı kurulurken basit ama anlaşılır siluet ve renkler kullanılır. S19 final model/animasyon yerleştirmesidir; görsel ayrımı S19'a ertelenmez.

| Prefab ailesi | Kalıcı davranış / bağlantı | Değiştirilebilir görsel |
|---|---|---|
| Player | Hareket, fizik/çarpışma, can referansı ve kamera hedefi | VisualRoot altındaki karakter rig'i, Animator ve kıyafet görselleri |
| Umbrella | Eğilme pivotu, mantıksal yön/süre/koruma ve bağlantı noktası | VisualRoot altındaki şemsiye modeli ve materyali |
| Vehicle | Trafik hareketi, tür/hasar tanımı, birikinti-dalga olayı ve sabit ölçü sözleşmesi | Motor/otomobil/minibüs için ayrı görsel prefablar; uygun yerde varyant |
| StreetSegment | Segment boyu/genişliği, giriş/çıkış uçları, üç şerit, iki yol, collider ve üretim noktaları | Yol/orta yaya yolu/kaldırım kaplaması, cephe ve dekor yerleşimleri |
| Building / Shop | Segmente bağlanma noktası ve gerekiyorsa basit sınır | Ev/dükkân cephesi, tabela, tente ve renk/desen varyantları |
| Puddle / Wave / Coin | Karşılaşma veya toplama kimliği, etki alanı ve olay sahipliği | Materyal, mesh, parçacık ve toplama görünüşü |

Her davranış prefabının sabit kökü ve ayrı bir VisualRoot alt nesnesi bulunur. Hareket/hasar kimliği ve collider'lar görsel değiştirilirken silinmez. Görselin altındaki Animator yalnızca görünümü yönetir; root motion ikinci hareket kaynağı olmaz. Sabit bağlantılar Inspector alanlarından atanır; model adıyla Find veya çocuk indeksi kullanılarak aranmamalı. Şemsiye tutma, kamera hedefi, su/efekt çıkışı gibi gerekli noktalar açık referanslardır; model değişince bu referansların uyumu doğrulanır.

Prefablarda ortak davranış için sığ bir temel prefab/varyant yapısı kullanılabilir; sırf renk değişti diye davranış kodu kopyalanmaz. Görsel alt prefablara veya tür tanımlarına Inspector üzerinden referans verilir. Üretici katalogdaki prefab referansını seçer; sahnenin içine dağınık sabit model yolları yazılmaz. Gereksiz genel asset yönetim altyapısı/uzak içerik sistemi eklenmez. Hangi referansın hangi ScriptableObject tanımında duracağı ilgili görevde belirlenir.

Kıyafet değişimi için iki durum ayrılır: renk/desen materyal ile değişebilir; yağmurluk/çizme/şapka modelinin değişmesi ise rig'e uygun modüler parça gerektirir. Herhangi bir kıyafet mesh'i her karaktere kendiliğinden uymaz. Uyumlu iskelet/ölçek/poz, şemsiye tutuşu ve gerekiyorsa skin ağırlıkları kontrol edilir. İlk demo için tek ortak karakter iskeleti önerilir. +50/+30/+20 etkileri görsel mesh'in isminden çıkarılmaz; mevcut tek koşuluk yükleme verisinden gelir. Yeni görünüm ıslanma parametresini desteklemeli; materyal değişimi canı veya stok tüketimini değiştirmemeli.

Yol/çevre parçalarının birleşme uçları, ölçüsü ve yürünebilir yüzey yüksekliği ortak sözleşmeye uyar. Yeni kaldırım modeli yüksekliği değiştiriyorsa sadece görünümü sürükleyip bırakmak yeterli olmayabilir; collider ve geçiş uyumu ayrıca düzenlenir. Bina cepheleri ilk demoda dekor olabilir; tam bina içi yapılmaz. Temel karakter ayak hizası, araç boyu, ileri yönü ve pivot standardı S03/S08'de ölçülerek belirlenir; burada kilitli metre değeri icat edilmez.

Uygulama sırası:

1. S02: koşu durumları/aktif saat; final model gerektirmez.
2. S03: Player prefabı, VisualRoot, kamera hedefi ve kısa sokak; basit karakter, yol/kaldırım ve birkaç ev/dükkân cephesiyle ölçek kontrolü. Model kaynak listesi/görsel yön taslağı bu noktada açılır.
3. S04/S06: controller ve şemsiye kontrolü; şemsiye pivotu/tutuş referansı görselden bağımsız kurulur.
4. S07/S08: üç aracın ayrı prefabları, tür tanımları, dalga/efekt noktaları; basit ayırt edilebilir araç görselleri.
5. S09: ortak birleşme uçlarına sahip modüler sokak parçaları, dekor yuvaları ve havuzlama.
6. S19/S20: final karakter/kıyafet/araç/çevre görselleri, animasyonlar ve ıslaklık materyalleri; davranış bağlantıları korunarak yer değiştirme.

Model değiştirme kabulü: Player, bir araç ve bir sokak dekoru için görsel alt prefab başka bir uygun örnekle değiştirilir. Hareket, kamera hedefi, hasar/menzil, dalga kimliği, para tekilleştirme, segment ek yerleri ve prefab referansları bozulmamalı. Kıyafette rig/tutuş ve ıslanma ayrıca kontrol edilir. Salt sürükleyip bırakmanın tüm modellerde ayarsız çalışacağı vaat edilmez. Sanatın kaynağı/lisansı kaydedilir; hazır paket veya dış model kaynağı seçimi henüz yapılmadı.

## 16. REA kurulum bağlamı

İlgili araç: [morluto/rea — Reverse Engineer Anything](https://github.com/morluto/rea). Beceri adı `reverse-engineer-anything`. Bu bilgisayara beceri kurulumu, bu dosyayı hazırlayan oturumda açık kullanıcı isteğiyle yapıldı. REA becerisi tek başına analiz motoru veya MCP bağlantısı değildir; yeni oturum gerçek araç listesini kontrol etmelidir.

21 Kasım 2026 kurulum kaydı:

- Beceri sürümü 63, resmî `morluto/rea` deposunun `909d4702f22c2976e96bcac309043de02aeba62e` anlık sürümünden kuruldu. Konum: `C:/Users/LENOVO/.codex/skills/reverse-engineer-anything`.
- REA çalışma paketi `rea-agents` 6.10.1; bu araca özel Node 24.22.1 kullanır. Mevcut sistem Node kurulumu değiştirilmedi.
- Codex MCP bağlantısı resmî REA setup ile eklendi. `C:/Users/LENOVO/.codex/config.toml` düzenlemesinden önce `config.toml.rea.backup` oluşturuldu; diğer yapılandırmanın korunduğu karşılaştırıldı.
- Setup sonucu `ready`. Ayrı stdio initialize ve tools/list kontrolü başarılı: sunucu 6.10.1, 263 araç bildirildi. Bu, bağlantı/araç listesi doğrulamasıdır; herhangi bir oyun paketi henüz analiz edilmedi.
- Codex'i yeniden başlatıp yeni oturumda gerçek REA araçlarını kontrol et. Beceri yeni oturumda yüklenir; bu dosya araçların her projede bağlı olduğunu varsaymaz.
- JADX/Ghidra/IDA gibi derin analiz sağlayıcıları bu kurulumda yapılandırılmadı veya oyun hedefiyle doğrulanmadı. Bunlar gerçek hedefin gereksinimine göre ele alınır; MCP araç listesinde isim görünmesi o motorun hazır olduğunu tek başına kanıtlamaz.

Araç yoksa her seferinde rastgele yeniden kurma; kayıt ve gerçek hata üzerinden mevcut REA kurtarma rehberini kullan. Hedef olmadan bütün analiz motorlarını yüklemek bu projenin ilk görevi değildir.

Bir araç kurulmuş olması sunucu tarafındaki gizli kullanıcı tutma algoritmalarına otomatik erişim sağlamaz. İnceleme için gerçek hedef ve uygun kanıt gerekir. Kamuya açık gözlemlerle başlayan S00, bunların sınırlarını raporuna yazar.

## 17. Sonraya bırakılan kapsam

Challenge ve seviyeli koşular; evden markete, okul/iş/toplantıya yolculuklar; varışa göre kombin; günlük/haftalık görevler; sezonlar; yeni şehirler; multiplayer; küresel sıralama; Cloud Save; gerçek IAP/reklam ve tam mağaza yayını bu demo sırasının parçası değildir.

Referans oyunlarda bunlar bulunması demoya otomatik ekleme izni değildir. Araştırma raporunda sonraki sürüm önerisi olarak tutulur. Demo bitince ayrı karar alınır.

## 18. Değişiklik ve doğrulama kaydı

| Tarih | Karar veya ayar | Gerekçe/kanıt |
|---|---|---|
| 2026-11-21 | AI uygulama odaklı çalışma, ayrı ders programı yok | Kullanıcının açık düzeltmesi |
| 2026-11-21 | İlk görev S00 referans tersine mühendisliği | Kullanıcının ilk prompt isteği |
| 2026-11-21 | Mevcut sonsuz koşu kuralları bu dosyada toplandı | Önceki konuşmadaki son oyun kapsamı |
| 2026-11-22 | Sol controller, sınırlı geri hareket, solda şemsiye sürükleme barı | Kullanıcının yeni kararı; sayısal offset/eşikler test önerisi |
| 2026-11-22 | S00 araştırması, üretim/ödül hipotezleri ve Stay Dry devam kökü | docs/REFERANS_ANALIZI.md; resmî belgeler, binary hedefi yok; Unity henüz oluşturulmadı |

Sonraki değişikliklerde kural mı, ayar mı, hata düzeltmesi mi olduğu yazılır. Kilitli kurala aykırı değişiklik geçmiş öneri sessizce uygulanarak yapılamaz.

## 19. Oturum günlüğü

İlk kayıt (2026-11-21): Şartname hazırlandı; üretim başlamamıştı. Güncel devam kaydı bölüm 1 ve aşağıdaki oturumdur.

Her oturum sonunda şu kısa kaydı ekle:

```text
Tarih:
Görev kimliği ve sonuç:
Değişen dosyalar:
Derleme/test/oynanış kanıtı:
Yapılmayan veya başarısız kalan kontrol:
Engel ve tam devam noktası:
Sonraki görev:
```

Çok uzarsa eski günlükler `docs/SESSION_HISTORY.md` içine taşınabilir; aktif görev, son doğrulama ve sonraki iş bu dosyada kalır. Aynı işi yeniden yapmamak için rapor, commit ve kanıt yollarını koru.


### 2026-11-22 — S00 tamamlandı, kontrol tasarımı güncellendi

- Sonuç: Temple Run/TR2, orijinal Subway Surfers ve Minion Rush 2025 referans ailesi resmî belgelerle incelendi. Gözlem/çıkarım/bilinmeyen, sürüm sınırları ve kaynaklar `docs/REFERANS_ANALIZI.md` içindedir. Üretim ağırlıkları, sözde kod, ödül/devam ve ölçüm hipotezleri yazıldı.
- Kullanıcı kararı: sol dört yönlü controller, kısa geri hareket ve yine solda sürüklemeli şemsiye barı. Metre/hız/eşikler test önerisidir. 5 sn, bekleme, hasar ve stok kuralları korunur.
- Değişen dosyalar: AGENTS.md, PROJE_PLANI.md, denge-ayarlari.json, docs/REFERANS_ANALIZI.md. Downloads teslim paketi ile Stay Dry başlangıç belgeleri eşlendi; sonraki aktif kök Stay Dry.
- Doğrulama: resmî sayfalar okundu; JSON sözdizimi/kurallar, eski kontrol kalıntıları ve iki kökteki dosyaların byte eşitliği yerel komutla kontrol edildi; sonuç docs/evidence/S00_DOGRULAMA.md içindedir.
- Yapılmayan: Unity oluşturma/açma, C# yazma, derleme, oyun/video kare analizi ve cihaz denemesi. Yetkili iki kökte oyun paketi/runtime kaydı yoktu; kapalı algoritma doğrulanmadı. REA becerisi okundu, araçları görüldü; uygun hedef olmadığı için binary çağrısı/Evidence yok.
- Engel: S00 için yok. S01'de kullanıcının Stay Dry içinde oluşturacağı Unity projesinin gerçek dosyaları beklenecek; hesap/lisans veya Editor sürümü varsayılmayacak.
- Sonraki görev: S01. Ayrı ders programı yok; yapım sırasında araç ve kararlar kısa açıklanacak.

## 20. S00 tasarım bağlantısı ve beraber yapım biçimi

Araştırma raporu: `docs/REFERANS_ANALIZI.md`. Üretim algoritması için bölüm 5, kontrol modeli için bölüm 4, geri dönüş/ekonomi için bölüm 6, ölçüm için bölüm 7 temel alınır. Bu belge güncellemesi çalışan oyun değildir. Unity Hub/Editor/URP/C#, dokunma için Input System adayı, UI için uGUI adayı, ScriptableObject/JSON ve Git kullanım amaçları rapor bölüm 8'de açıklanmıştır. S01 gerçek sürümleri doğrular; gereksiz paket kurulmaz. Her görevde önce görünür sonuç, sonra kısa gerekçe ve gerçek doğrulama paylaşılır; kod ödevi verilmez.


### 2026-11-22 — S01 proje kontrolü ve GitHub bağlantısı

- Kullanıcı Universal 3D projesini StayDry alt klasöründe oluşturdu. Editor 6000.3.28f1, URP 17.3.0, Input System 1.20.1, AI Assistant 2.22.0-pre.1 ve Pipeline 1.0.1 okundu; sürüm/paket değiştirilmedi.
- Üst Stay Dry klasörü Git kökü yapıldı; planlar ve Unity birlikte mevcut özel https://github.com/aliyilmazz45/StayDry reposuna gönderildi. İlk commit 1f449a8; main, origin/main izliyor. README, kök/Unity .gitignore ve .gitattributes eklendi. Dosya taşıma/silme veya oyun kodu yazma yok.
- Kanıt: docs/evidence/S01_PROJE_REPO.md. İlk 70 dosyanın önbellek dışlama ve .meta eşleri kontrol edildi. Unity console status error=0 ve compilationFailed=false. İlk yüklenme beklemesi sonrası Pipeline bağlantısı erişilebilir oldu.
- AndroidPlayer/SDK/NDK/OpenJDK klasörleri mevcut; henüz APK build veya gerçek cihaz testi yok. S01 bu nedenle IN_PROGRESS; S02 başlamadı. Bu oturum yalnızca proje/repo bağlantısını kapsar.
- Aktif kayıt Stay Dry içindedir. Downloads S00 teslim kopyası geçmiş teslim olarak bırakıldı. Sonraki adım S01'in Android araç zinciri ve erken cihaz çıktısı doğrulamasıdır.


### 2026-11-22 — S01 Codex entegrasyonu ve PC başlangıç testi

- Kullanıcının isteğiyle resmi Unity Codex eklentisi unity@unity-agent-plugin 0.1.10-beta kullanıcı kapsamında kuruldu. Unity CLI setup başarılı; sonraki dry-run alreadyInstalled=true. Yeni plugin kaydı sonraki Codex oturumunda yüklenir; mevcut oturum CLI ile çalıştı.
- Kullanıcı iOS telefon kullandığını belirtti. ADB listesi boş. APK yalnızca dry-run ile doğrulandı; derleme/telefon yüklemesi yok. Android araç zinciri testi erken kurulum sorunlarını bulmak içindir; oyun içeriğinin hazır olması gerekmez. Kullanıcının PC'de test isteğiyle cihaz kontrolü ertelendi.
- PC Play Mode testi: örnek sahne çalıştırıldı; frameCount 1810 -> 1826, met=true, playerLoopTicking=true, test süresinde error=0. Oturum kapatıldı; geçici background/auto-tick ayarları geri alındı. Sahne, oyun kodu ve proje paketleri değiştirilmedi.
- Kanıt: docs/evidence/S01_CODEX_PC.md. S01 Android kabulü eksik olduğundan IN_PROGRESS; S02'ye bağımlılık istisnası yazıldı. S02 kodu henüz uygulanmadı. Sonraki görev S02; Android açılış/performance ve gerçek dokunma sonraya açık iş olarak korunur.


### 2026-11-22 — Model ve prefab değiştirilebilirliği

- Kullanıcı, karakter/kıyafet/araç/yol/kaldırım/ev/dükkân görsellerinin sonradan değiştirilmesini istedi. Planın 15.1 bölümüne sabit davranış kökü + VisualRoot, tür tanımları, rig/tutuş bağlantıları ve modüler çevre kuralları eklendi; S03/S19 kabulü netleştirildi.
- Önerilen sıra: ilk basit ama okunabilir görseller ilgili mekanik prefabla birlikte; final sanat S19/S20'de. Hazır model kaynağı veya final sanat stili seçilmedi. Bu oturumda Unity prefab/model/kod oluşturulmadı veya değiştirilmedi.
- Doğrulama: mevcut planın S03/S08/S09/S19 görevleri ve Unity 6000.3 prefab/varyant belgeleri kontrol edildi; belge farkı, görev durumları ve kaynak bağlantıları kontrol edildi. Model değiştirme veya oyun testi henüz yapılmadı.
- Sonraki bağımsız uygulama S02; S01 Android işi ertelenmiş açık kontrol olarak kalır. S03 başladığında bu prefab sözleşmesi uygulanır.


### 2026-11-22 — Çizim ve 3D model üretim listesi

- Kullanıcı Gemini ile çizim hazırlayıp bunları 3D modele çevirmek için tam varlık listesi ve değiştirilebilirlik kuralları istedi. docs/GORSEL_MODEL_URETIM_REHBERI.md oluşturuldu: karakter/kıyafet/şemsiye, üç araç, modüler çevre, para/fan, efekt/UI, animasyon ve ses ihtiyaçları; kopyalanabilir istekler ve 3D teslim kontrolü.
- Ayrım: tek temel karakter/ortak rig; şapka/yağmurluk/çizme için sekiz kombinasyonun prova görselleri, ayrı sekiz gövde değil. 0/25/50/75/100 ıslaklık referansları, aynı modelde sürekli Wetness01 materyal parametresi; 40 kombinasyon önizlemesi 40 karakter modeli anlamına gelmez. Mevcut can/boost kuralları değişmedi.
- 22 Kasım resmî kaynak kontrolü: Gemini görüntü ve sohbet içi 3D görselleştirme yetenekleri, Blender, Meshy/Tripo ücretsiz plan/indirme sınırları ve TRELLIS donanım gereksinimi incelendi. Ücretsiz araç/atıf/indirme sınırları rehberde kaynaklarıyla yazıldı; araçların aynı şartları sonsuza kadar koruyacağı varsayılmaz.
- Bu oturumda görüntü/model/prefab üretilmedi, paket/uygulama kurulmadı veya oyun kodu yazılmadı. Görsel stil, kesin beden/çevre ölçüleri ve final model kaynağı henüz seçilmedi. İlk küçük pakette dosya/Unity uyumu kontrol edilecek. Sayısal görsel bütçeler öneridir; denge-ayarlari.json değiştirilmedi.
- Belge kontrolü: liste aileleri, sekiz kombinasyon, beş ıslaklık seviyesi, dosya/rig/prefab kuralları ve yerel bağlantılar kontrol edildi. Görev durumları korunur: sonraki bağımsız uygulama S02; S01 Android kontrolü ertelenmiş açık iş.


### 2026-11-22 — Kullanıcının önceliğiyle tam sanat üretimi, v01 teslim

- Gemini'deki seçilmiş A v02 referansları korunarak sanat üretimi devralındı. Kırmızı üst, lacivert bol pantolon ve ayrı kıyafet sistemi temel alındı. Görev sırası istisnası kullanıcının açık isteğidir; S02 uygulanmış sayılmaz.
- ArtSource/Models_v01 içinde 45 model ailesi (.blend/.fbx/.glb); 8 kıyafet kombinasyonu, 40 ıslaklık önizlemesi, ortak rig ve 10 başlangıç hareketi üretildi. Araç/şemsiye/çevre/eşya modelleri ve 5 konsept kaydedildi. Şekil gövde kaynağı ve lisans sınırı ayrıca belgeli; final karakter kalitesi onaylanmadı.
- Unity Assets/StayDryArt_v01: 45 temel VisualRoot prefabı, 36 ıslaklık, 8 renk ve 6 efekt prefabı; 24 UI ikonu, 6 efekt PNG ve 11 başlangıç WAV. ArtGallery.unity ayrı inceleme sahnesi. Oyun davranışı veya kontrol kodu eklenmedi.
- Kontroller: 45 GLB başlık/mesh, FBX dosya başlığı, 12 rig'li aile, karakterlerde 10 klip, 11 WAV biçim/genlik kontrolü. Unity importunda eksik materyal yok. Çıplak/tam ekipmanlı iki görünümde 20 klibin toplam 60 örnek karesinde skinning sonlu ve ölçek sınırı makul; sanatsal deformasyon onayı değildir. Konsol hata kaydı ArtSource/Production/unity-console-check.json.
- Teslim: ArtSource/INDEX.html, Production/TESLIM_NOTLARI.md, VALIDATION_v01.json; Deliverables/KuruKal_ArtPack_v01.zip ve .unitypackage. İlk ara teslim korunur. Mobil test, final retopoloji/eklem/kıyafet uyumu, gerçek şemsiye tutuşu, davranış/pooling/LOD ve runtime efekt-ses bağlantıları yapılmadı. S19/S20 IN_PROGRESS.
- Sonraki sanat alt işi S19_ART_REFINEMENT; net devam kaydı Production/DEVAM.md. Normal oyun sırası S02 TODO; S01'in Android kontrolü ertelenmiş durumda. Bu turda GitHub'a commit/push veya kamuya yayın yapılmadı; oyun denge kuralları değişmedi.

### 2026-11-22 — S02 tamamlandı, geçici görsellerle oyun uygulamasına dönüldü

- Kullanıcı mevcut tasarımları şimdilik kullanıp karakter/araç/yol/çevre sanatını daha sonra değiştirmeyi seçti. S19 sanat düzeltmesi sonraya bırakıldı; sıradaki bağımsız S02 uygulandı. Gelecekteki model değişiminde davranış/VisualRoot ayrımının korunması tekrar istendi.
- Assets/StayDry/Runtime/Run altında saf RunSession/RunState, ortak RunStep ve tek Update sahibi RunSessionController eklendi. Yalnız Running aktif saat ilerletir; giriş/fan durum saatleri ayrı, pause bütün ilerlemeyi durdurur. Restart kimlik/süre/tek-devam bayrağını sıfırlar, RunStarted tüketicilere sıfırlama sinyali verir. Görsel/model/Animator yoluna bağımlılık yok.
- SessionRoot.prefab ve RunLoop.unity oluşturuldu, Inspector/UI hedefleri bağlandı. Dokuz düğmeli uGUI panel yalnız S02 geliştirme kontrolüdür; gerçek hareket/hasar/para/fan can işlemleri sonraki görevlerde. ArtGallery ve SampleScene korunur.
- Doğrulama: ilk API iskeletinde 16/17 beklenen test başarısız; uygulama sonrası 17/17 EditMode, 3/3 PlayMode başarılı. Gerçek kare ilerlemesi 2058 -> 2074; pause boyunca 1897 kare ilerlerken aktif saat sabit. Can/mesafe test tüketicileri durdu; görsel alt nesnesi değiştirilince kimlik/saat korundu. Düğmelerin tek doğru controller hedefi, fan/yeniden başlatma akışı ve sahnede eksik script=0 doğrulandı.
- Tam proje meta denetiminde başlangıçtan kalan DefaultVolumeProfile içindeki eksik test alt nesneleri görüldü. Profil/metası yedeklenip Unity API ile 9 eksik-script alt nesnesi temizlendi; 19 geçerli bileşen ayarı ve profil GUID'si aynı kaldı. Son denetim 665 dosyada 0 hata/0 uyarı. Bağımsız son kod incelemesinde kritik/önemli bulgu yok.
- Kanıt: docs/evidence/S02_SAAT_DURUM.md ve docs/evidence/S02/*.json, RunLoop.png; uygulama planı docs/plans/S02_DURUM_SAAT.md. Son derleme hatasız; konsolda cursor 41 sonrası yeni hata yok. Otomatik tick ve background override kapatıldı; RunLoop sahnesi kaydedilmiş ve Play Mode durmuş halde bırakıldı.
- S02 DONE, sonraki S03. Android build/cihaz testi yapılmadı, S01 ertelenmiş kontrolü açık. Denge parametreleri ve paket sürümleri değiştirilmedi. Yeni dosyalar yerelde; commit/push yapılmadı.

### 2026-11-22 — S03 hareket, sokak ve kamera tamamlandı

- Kullanıcı sıradaki görevle devamı istedi. Mevcut sahnenin kirli hali önce kaydedilip yedeklendi; RunLoop sahnesi korundu ve genişletildi. Geçici sanat yeniden tasarlanmadı.
- RunnerMotion saf mesafe/şerit/offset/score modeli, ortak saat abonesi RunnerController ve CharacterController hareket sahibi kuruldu. Üç şerit .28sn komşu geçiş, sınırlı [-1.5,+1]m ileri/geri, kısa gerçek geri adım ve en uzak ileri nokta skoru çalışır. Hız şimdilik sabit3m/sn; hız rampası S11 işi.
- Player ve StreetSegment prefabları; collider, CameraTarget, UmbrellaPivot ve Entry/Exit kalıcı kökte, görünüm VisualSlot/VisualRoot altında. 30x4m kısa sokak, iki araç yolu, 28 cephe ve arkadan kamera kuruldu. Düzenlenebilir sokak kaynağı ve materyal başına4 meshli ortak görsel ayrı saklandı. Eski S02 paneli kapalı korundu; geçici WASD/ok/boşluk/R ve üç düğme test köprüsü eklendi.
- 100m'de duraklama yalnız kısa test sokağı korumasıdır; sonsuz oyun için yeni bitiş/ödül kuralı eklenmedi. S09'da sonsuz segmentler geldiğinde kaldırılacak. S04 gerçek sol controller/sol şemsiye barı henüz yok.
- Testler: hareket API'si önce14 testte12 beklenen başarısız; sonra S02 ile31/31 EditMode başarılı. Kamera reset abonelik sırası regression testi önce20m hata yakaladı; pending-snap düzeltmesiyle toplam6/6 PlayMode başarılı. Can/mesafe clock regresyonları da geçti.
- Gerçek sahne: z40.236805 ->min39.4936256 ->39.9462929, offset-1.5m, grounded=true ve skor40.236805 sabit. CH04_01/08 görsel değişimi koşu/skor/collider/kamera/pivot/konumu korudu. Yol görünüm değişimi collider/uçları korudu. Origin50m kaydırılıp geri alındığında mantıksal skor/mesafe aynı kaldı. 19 animasyon binding yolu çözümlendi; root motion kapalı. Kamera ve bina cephe yönleri Play Mode görüntüsünden düzeltildi.
- Kanıt: docs/evidence/S03_HAREKET_SOKAK.md, S03/VERIFICATION_SUMMARY.json ve Street.png. Tam meta/script denetimi716 dosyada0 hata/0 uyarı; bağımsız inceleme kritik/önemli bulgu bulmadı. Son konsol hatasız; tek SessionRoot,30 segment, eksik script0. Test çalıştırıcısının kaydetme modalı Save ile aşıldı; zaman aşımı tamamlanmış test sayılmadı.
- S03 DONE, sonraki S04. Sahne açık/kaydedilmiş, Play Mode durmuş; auto-tick ve background override kapalı. Denge JSON'a yalnız mevcut test ölçüleri/durum eklendi; kilitli can/hasar/boost kuralları değişmedi. Android testi ve final sanat ertelenmiş. Bu turda Git commit/push yapılmadı.

### 2026-11-22 — S04 sol controller ve şemsiye barı tamamlandı (PC)

- Kullanıcının sıradaki görev isteğiyle S04 uygulandı. Solda altta hareket controllerı, üstünde ayrı yatay şemsiye barı kuruldu; sağa taşınmadı. Mevcut uGUI2.0.0/InputSystem1.20.1 ve geçici sanat kullanıldı, yeni paket yok.
- Saf InputOwnershipState + RunInputRouter iki kanalı/pointer'ı ayırır; bir pointer iki alanı ele geçiremez. Kanal başına touch keyboard'dan önceliklidir. Klavye köprüsü artık doğrudan oyuncuya yazmaz; WASD/oklar ve Q/E aynı komut sahibine bağlıdır. Pause/aşama/restart/focus/disable/cancel temizliği, eski Drag'ı reddetme ve keyboard nötrden rearm kuruldu.
- LeftControls.prefab SafeAreaControls ile yerleşir. Umbrella.prefab mevcut oyuncu pivotuna TiltPivot/VisualRoot/VisualSlot üzerinden bağlandı; modelden bağımsız ±50derece eğim ve signed yön vardır. Süre/bekleme/koruma S06'dadır, bu görevde yapıldığı iddia edilmez.
- Testler: ilk11 input testinde9 beklenen başarısız, sonra keyboard-source disable regression RED→GREEN; S02/S03 ile toplam43 EditMode başarılı. Bağımsız inceleme InputSystem'in aynı pointerId'li sağ mouse Up/Drag olayını buldu; regression önce başarısız, Left filtresiyle tüm10 PlayMode başarılı. NUnit'teki geçici Assert.Multiple API uyumsuzluğu standart Assert ile düzeltildi; son derleme hatasız.
- Gerçek RunLoop Canvas'ında sentetik101/102 pointer'ları keyboard sıfır gönderirken hareket-1 ve bar+1 verdi; actor lane0/x-1.1, şemsiye z310derece oldu. Ekran dışındaki Up iki sahipliği temizledi. Açık/kapalı şemsiye görseli değişirken pivot/koşu/yön/grip offset-.19m korundu.
- 540x960,360x800,320x960,960x540 boyutlarında iki kontrol solda, ayrı, Screen.safeArea içinde ve gerçek Canvas raycast'i doğru hedeflere geldi. Gerçek telefon ergonomisi/notch/iki parmak donanım testi yapılmadı; S01/S24 açık. leftSideErgonomicsUnverified true kaldı.
- Kanıt: docs/evidence/S04_SOL_KONTROLLER.md, S04/VERIFICATION_SUMMARY.json ve Controls.png.740 meta/script dosyasında0 hata/0 uyarı. Sahne kaydedilmiş, tek inputRouter/iki kontrol/eksik script0, Play Mode durmuş. Geçici auto-tick/background kapalı, son kontrol turunda yeni console error yok; eski geçici derleme kaydı silinmedi.
- S04 PC DONE; sonraki S05. Denge JSON'a uygulanan input tuning/PC kanıtı eklendi; kilitli can/hasar/boost kuralları değişmedi. Android testi/final sanat ertelenmiş, bu turda Git commit/push yapılmadı.

### 2026-11-22 — S05 can, ıslanma, HUD ve kayıp döngüsü tamamlandı (PC)

- Kullanıcının devam isteğiyle mevcut S05 sürdürüldü; limit sıfırlanınca kayıtlı testlerden devam edildi, proje veya sanat baştan üretilmedi. HealthState100 can, RunHealthController tek yazıcı ve IReadOnlyHealth tüketici sözleşmesi kuruldu. Islaklık1-H/C, ham hasar ve kapasite ayrımı korundu; hız/karakter kontrolü ıslaklıktan etkilenmez.
- RunHealthRoot.prefab ve HealthHud.prefab RunLoop'a bağlandı. Can0 Lost, sonuç kartı ve yeni koşu düğmeleri mevcut session/router ile birlikte çalışır. S03 test paneli silinmeden kapatıldı. H/K ve sağ alt test düğmeleri development kaynaklarıdır; gerçek yağmur/trafik henüz yok.
- CharacterWetnessView MaterialPropertyBlock ile görünüm sunar; ortak materyale yazmaz. VisualSlot değişiminde mevcut sağlık ve ıslaklık yeni görsele uygulanır; collider/kamera hedefi korunur. Native MPB oluşturma alan başlatıcısından Awake'e taşındı. Materyal değişmezlik testindeki renk hassasiyeti materyalin gerçek başlangıç değeriyle çözüldü.
- Testler: ilk sağlık iskeleti12/15 beklenen başarısız; sonra58/58 EditMode ve14/14 PlayMode başarılı. Fazlarda hasar reddi, tek kayıp, restart/lifecycle/saat/hareket/girdi, sharedMaterial ve model swap regresyonları geçti. Bağımsız salt okunur incelemede kritik/önemli bulgu yok.
- Gerçek sahne kareleri286→293 ilerledi. Kalıcı Button.onClick hedefleriyle75can/%25/bar.75,0can/%100/Lost,Results ve LossRestart doğrulandı. Kayıpta saat.9491794044 ve mesafe2.8475382132 sabit; restart yeni kimlik,100can,0ıslaklık/score/time verdi. İlk aktivasyon karesinden sonra LossOverlay gerçek raycast engeli oldu; input Lost'ta zaten kapalıydı.
- Geçici karakter modeli yeniden yerleştirilince75can/.25ıslaklık, materyal, collider ve kamera hedefi korundu. Dört PC oranında kontroller solda/ayrı/safeArea içinde; Canvas raycast doğru.540x960'a dönüldü. Ekran görüntüleri gerçek Play Mode'dan Health.png/Lost.png; fiziksel dokunma testi yapılmadı.
- Kanıt docs/evidence/S05_CAN_ISLANMA.md ve S05/VERIFICATION_SUMMARY.json. Son derleme0 hata/uyarı, meta denetimi761 dosyada0 hata/uyarı; canlı turda cursor329 sonrası yeni console error yok. RunLoop kaydedilmiş, Play durmuş; auto-tick/background kapalı.
- S05 PC DONE; sonraki S06 şemsiye5sn sınırı ve kullanım bazlı bekleme. S01 Android/cihaz ve final sanat açık. Yağmur/kuruma S12, stok bonusları S14, elmas/fan S18 işi. Denge kuralları ve paket sürümleri değişmedi. Commit/push yapılmadı.

### 2026-11-22 — S06 şemsiye5sn, ortak bekleme ve yönlü koruma tamamlandı (PC)

- Kullanıcı sıradaki adımı uygulamayı istedi. Mevcut RunLoop/Umbrella/LeftControls prefabları sürdürülüp yedeklendi; yeni proje, sanat veya paket oluşturulmadı. Saf UmbrellaState + IReadOnlyUmbrella ve ortak RunStep abonesi UmbrellaController eklendi.5sn yan bütçe, yön değişiminde süreyi koruma, clamp formüllü ortak bekleme, zorunlu dönüş ve yeni nötrden giriş uygulandı. Bekleme sırasında yan niyet kuyruklanmaz.
- Pause/loss/focus/input reset ve disable mevcut tutuşu kullanılan süreden beklemeye çevirir; ücretsiz süre sıfırlamaz. Bekleme yalnız aktif ortak saatte ilerler; yeni koşu kimliğinde temizlenir. Aynı koşu enable/missed-new-run ayrımı korundu. Koruma sorgusu aynı taraf .30, .80 koruma verisinde .20, ters taraf1; overhead/cooldown yağmuru korur. S07/S12 hasar kaynakları henüz yok.
- Mevcut sol bar gerçek durum ve kalan süreyi gösterir; koyu raycast almayan caption arka planı eklendi. Sürekli açı controller.VisualAxis üzerinden yönetilir; mekanik cooldown/nötr kilidinde0. TiltPivot/VisualRoot/VisualSlot modeli değiştirilebilir yapıda kaldı. Kaynak prefab içi ve sahne session/input/bar bağlantıları gerçek API ile doğrulandı.
- Testler:26 saf durum testinde ilk24 beklenen başarısız/2pass; sonra tüm84 EditMode başarılı. İlk4 entegrasyon RED→GREEN; input-disabled bekleme donması ek testi .5 yerine .9 bularak RED oldu, nötr girdiyle clock devamı düzeltildi. Bağımsız inceleme bir P2 buldu: EffectiveSide görseli üç açıya basamaklıyordu. Yeni test .4bar için-20 beklerken-50 ile RED; VisualAxis düzeltmesi .2/.4/1bar10/20/50derece, forced/latch0 ve ayrık korumayı doğruladı. Son20/20 PlayMode ve84/84 EditMode geçti; derleme0 hata/uyarı.
- Gerçek sahnede pointer602 bar handler yolunu kullandı; sol .809s→sağ2.422s kullanımı korudu. Tam5s'te basılı sağ niyet sürerken cooldown/açı0 oluştu. Bekleme sonunda Overhead+MERKEZE GETİR görüldü, stale Drag çalışmadı; Center→Right yeni kullanım başlattı. Pause saati19.22280091699/bekleme1.693276719 sabit tuttu. Görsel replace mekanik state/kimlik/pivotu korudu; yeni koşu süre/beklemeyi0'a indirdi.
- Dört PC oranında kontrol safeArea/raycast geçti; caption düzeltmesi sonrası540x960 tekrar doğrulandı. Ekran kanıtları UmbrellaHeld/Cooldown/Neutral.png; son console cursor455 sonrası yeni error yok.772 dosyada meta/script hata/uyarı0; son sahne ve ilgili prefab missingScripts0, tek controller ve bağlı referanslar. RunLoop kaydedilmiş/Play durmuş; auto-tick/background kapalı.
- Kanıt docs/evidence/S06_SEMSIYE.md, S06/VERIFICATION_SUMMARY.json; uygulama planı docs/plans/S06_SEMSIYE.md. S06 PC DONE, sonraki S07 aktif birikinti/tek dalga/tek hasar. Telefon/Android ve final sanat açık, stok/fan uygulanmış sayılmaz. Kilitli denge/paket sürümleri aynı; JSON'da ilerleme durumu güncellendi. Commit/push yapılmadı.

### 2026-11-22 — S07 aktif birikinti, swept dalga ve tek hasar tamamlandı (PC)

- Kullanıcının sıradaki görev isteğiyle mevcut projede S07 uygulandı. Puddle, SplashWave/WaveHit ve SplashRules saf modelleri araç/şerit tablosunu, aktif birikintiyle araç segmentinin zamanlı kesişimini ve pass başına tek yayılmayı kurdu. Bir dalga tek tüketim kaydıyla parçacık/geri hareket/şerit geçişinde tekrarlanmaz. Gerçek gövde x/z ve yarıçapı kullanılır; sınırda yüksek tek örtüşen hasar, toplam/boşluk yok.
- RunSession.AfterStepped ortak tick'in hareket/şemsiye sonuçlarından sonra temas çözer. Runner önceki fiziksel mantıksal konumu sunar; Umbrella.SplashMultiplierAt temas anında5sn bütçesini korur. Büyük kare iki uçta temas yokken aradaki geçişi yakalar; farklı zamanlarda mekânsal örtüşme sahte hasar vermez. Son kayıp tek RunHealth.ApplyDamage'a gider; yağmur/kuruma uygulanmadı.
- Puddle/SplashWave/SplashWorld/S07PreviewScenario prefabları ve RunLoop Inspector bağları kaydedildi. Mevcut su/otomobil/minibüs sanatı VisualRoot/VisualSlot ile kullanıldı. Solda24m/t≈8s otomobil ve sağda60m/t≈20s minibüs yalnız development geçiş fixture'ıdır; S08 trafik üreticisi sayılmaz.100m test koruması kalır.
- İlk30 saf test21fail/9pass RED, sonra114 EditMode geçti. Beş yeni entegrasyon RED (20eski pass), sonra25/25 PlayMode başarılı. Bağımsız inceleme büyük step'te dış erişim teğetinin0 sayılıp sonraki10can temasının kaçmasını P2 buldu. İki regresyon RED→GREEN; hasar aralıkları geometrik erişimle kapsayıcı uzlaştırıldı, tablo/menzil aynı kaldı. Son116 EditMode +25 PlayMode ve derleme0 hata/uyarı.
- Gerçek sahne final kareleri931→947 ilerledi. Otomobil orta şeritte10→10/H90, doğru sol koruma10→3/H97, yanlış sağ koruma10→10/H90 verdi. Sonraki sağ minibüste20→6/H≈84; kuru birikintide araç geçmesine rağmen0dalga/0isabet/H100 oldu. Gerçek sol hareket kontrolüyle geriye erişildi, aynı wave tekrar vurmadı. Pause saat/sağlığı sabit tuttu, wave/puddle görünüm değişimi kimlik/sağlığı korudu; yeni koşularda kayıtlar temizlendi.
- Kanıt docs/evidence/S07_BIRIKINTI_DALGA.md ve S07/VERIFICATION_SUMMARY.json; SplashCar/Minibus/Protected.png gerçek Play görüntüleridir. QA otomatik fotoğraf pause'u ve sentetik pointer kullanır, fiziksel telefon testi değildir.799 dosyada meta/script0 hata/uyarı, final sahne/prefab eksik script0, tekWorld/ikiıslakPuddle/suCollider0 ve540x960 kontrol raycast'i geçti. Yeni console error yok; eski kayıtlar silinmedi. RunLoop kaydedilmiş/Play durmuş, auto-tick/background kapalı.
- S07 PC DONE; sonraki S08 tek trafik yöneticisi ve dalga sonuna kadar yol rezervasyonu. S01/cihaz/Android ve final sanat açık, S12 yağmur/kuruma/S14stok/S18fan yapılmış sayılmaz. Denge JSON'a yalnız ölçülebilir prototip dalga ayarları ve ilerleme eklendi; kilitli tablo/paketler korunur. Commit/push yapılmadı.

### 2026-11-22 — S08 trafik/rezervasyon ve önceki adımların yeniden kontrolü tamamlandı (PC)

- Kullanıcı S08 ile devamı istedi; sonra limit sıfırlandığında önceki adımların doğruluğunun da kontrolünü ekledi. Kayıt ve gerçek projeden devam edildi, hiçbir sistem/sanat baştan üretilmedi. Sahne/world prefab yedeklendi. Unity/paketler aynı kaldı, commit/push yok.
- TrafficReservations/TrafficPattern/TrafficPass ve tek TrafficController kuruldu.49 sıralı desen ikilisi, atomik motor çifti, araçlar+son dalga bitene kadar yol kilidi, pass/grup/wave kimliği ve açık red/kuyruksuz istek yolu çalışır. Aktif ortak saat, pause/disable/newRun/missedID ve yüksek hızlı swept su bağlantısı korundu. SplashWave.PassId gerçek üretimden rezervasyona taşınır.
- Üç araç davranış prefabı VisualSlot/VisualRoot ile mevcut modelleri kullanır. Eski S07 fixture kapatıldı; TrafficRoot tek finite development source ile ilk iki ters taraflı motor ve sonra otomobil ister.24/60 çift taraf ve84 sol toplam5 aralıklı birikinti var. Minibüs/çift motor manuel API QA ile sınandı; S10 rastgele üretici/hız rampası yapılmış sayılmaz.
- İlk60 saf testin tamamı RED; sonra176 EditMode geçti. Yeni6 entegrasyonda ilk5fail/1pass, sonra31/31 PlayMode geçti. Kullanıcının ek isteğiyle tüm176+31 yeniden çalıştırıldı; önceki116+25 testin tamamı başarılı. Bağımsız inceleme kota yüzünden yarım kalan noktadan tamamlandı; kritik/önemli bulgu yok.
- Gerçek normal akış30 aktif saniyede3grup/0red/H90/sonunda0araç ve None verdi. Minibüs gittikten sonra t4.7504'te0araç/Both/aktif su varken karşı motor isteği reddedildi; t4.9790'da dalga sonrası Right kabul edildi. Motorçifti2ayrı pass/Both, otomobil red ve sonunda None verdi.7profil doğru taraf/maske/1–2araç ve kamera içinde Renderer ile ölçüldü. Pause saat/z'yi sabit tuttu; model swap pass/kind/kilit/canı korudu.
- Önceki mekanikler gerçek sahnede de tekrar kontrol edildi: HUD100→75/.25→Lost0/1→Results→yeni kimlik100/0/sıfır skor; kayıpta saat/girdi sabit. Şemsiyede5sn/forced dönüş/cooldown/nötr rearm/pause/swap tekrar geçti. İki pointer hareket-1/şemsiye+1 verdi;540x960/360x800/320x960/960x540 sol safeArea/raycast geçti. S00 kanıt sınırı ve S01/cihaz/sanat açık durumları korunmuş bulundu.
- Kanıt docs/evidence/S08_TRAFIK_REZERVASYON.md, S08_ONCEKI_ADIM_KONTROLU.md ve S08/VERIFICATION_SUMMARY.json.822dosyada meta/script0 hata/uyarı; final1manager/5benzersizıslakpuddle/3model/collider0/missingScript0 ve source/sahne bağları doğru. Yeniden devam sonrası cursor616'dan beri yeni console error/warning yok. RunLoop kayıtlı/Play durmuş, geçici tick/background kapalı.
- S08 PC DONE; sonraki S09 sonsuz yol/pool/origin.100m test koruması hâlâ var, S10 üretici/S11rampa/S12yağmur/S14stok/S18fan ile Android/telefon/final sanat açık. Denge JSON'a uygulanan trafik test ayarları/ilerleme eklendi; kilitli hasar/rezervasyon kuralları değişmedi.

### 2026-11-22 — S09 sonsuz yol, havuz ve origin tamamlandı (PC)

- Kullanıcı devamı istedi; mevcut S08 kaynakları/sahnesi ve geçici sanat korundu. S09 öncesi RunLoop yedeği S09/before altında. Unity6000.3.28f1 ve paketler değişmedi; commit/push yok.
- StreamWindow4m yol/12m çevre ve su bölgesi,36m arka160m ön pencere;64/24/24/32/profilbaşına2 havuz kapakları kuruldu. İlk24/60/84m suyu korunur; sonrası seed20261122 ile aralıklı test yerleşimidir, S10 desen üreticisi değildir. Eski StreetRoot EditorOnly önizleme olarak editörde görünür; Play'de kapanır ve pooled geometri kullanılır. Kaynak prefablar/VisualSlot kalıcı fizik/uç köklerinden ayrıdır.
- PreparingStep zemini hareketten önce hazırlar; CompletedStep temastan sonra oyuncu/kamera origin'ini256m eşiğinde128m katlarıyla kaydırır. Mantıksal double mesafe/skor ve aktif saat/ID aynı kalır. Aktif suya bağlı puddle erken toplanmaz; kabul edilen araç yolculuğu yüklenmiş ve6.5m/s ileri tahmin zarfına sığar.
- Araç/dalga görünümleri tekrar kullanılır. Runtime trafik token'ları run+monoton sıra taşır, tarihsel GUID kümesi büyümez. World tek trafik sahibinin canlı pass kaydını doğrular; geçiş kapanınca puddle dedup geçmişi bırakılır, eski pass yeniden kabul edilmez. Yeni pooled su açık Configure/register/unregister ile yeni mantıksal kimlik alır; aktif kayıt yeniden yapılandırılamaz.
- Saf testler RED→GREEN; son183 EditMode ve35 PlayMode başarılı. Önceki176+31 regresyonun tamamı dahil. Bağımsız inceleme ilk Instantiate'ta OnEnable'in erken çalışabildiğini P2 buldu; yeni lifecycle testi0beklerken1 ile RED, inactive staging parent ve açık aktivasyonla GREEN oldu. Probe ayrı doğru isimli dosyaya alınarak meta uyarısı giderildi. İlk test komutu kaydedilmemiş sahne kaynaklı süre aşımı verdi; sahne kaydedilip gerçek tamamlanan sonuçlar kullanıldı.
- Gerçek RunLoop'ta20.000 ortak saat adımıx.05s ile1000aktif saniye/3000m/11rebase görüldü.112/112 QA trafik isteği kabul;1000zemin raycast'i ve tüm aktif segment uçları doğrulandı. Maksimum render/mantıksal hata.0000123m;6rebase araç,2rebase dalga etkinken yapıldı. Kamera relatif farkı bir normal.15m adımı aşmadı. Oluşturulan50yol/18çevre/14puddle/4araç/2dalga sayıları büyümedi; görünüm instance'ları farklı yeni pass/wave/puddle kimlikleriyle tekrar kullanıldı, runtime geçmiş token0. Kapalı pass replay reddedildi.
- 3000m'den gerçek bounded geri adım2999.55m'ye erişti; skor düşmedi, offset-1.5m sınırında kaldı. Pause saat/konumu dondurdu. Karakter/yol/araç model değişimi collider/anchor/pass/score'u korudu; yeni koşu origin/score/wave/traffic/puddle ID'lerini temizledi. Yeni pooled otomobil dalgası tek10hasar/H90 verdi, geri adım tekrarlamadı. QA ilk ölçümünde raycast kendi CharacterController'ına çarptığı için filtre düzeltildi; dalga ölçümü merkez şeride varacağı zamana uzatıldı, oyun kuralı değiştirilmedi.
- Uzun koşu kanıtından sonra100m test duraklaması sahnede ve varsayılanda0 yapıldı.842dosya meta/script0hata/0uyarı, source/sahne missingScript0, tekworld/traffic ve tüm bağlar doğru. Final cursor800→805 yeni error/warning0; geçmiş test/AI Assistant kayıtları silinmedi. RunLoop kayıtlı, Play durmuş, auto-tick/background kapalı.
- Kanıt docs/evidence/S09_SONSUZ_YOL.md, S09/VERIFICATION_SUMMARY.json ve Endless3000m.png. Bu QA küçük sabit adımlarla gerçek saat tüketicileri/CharacterController/zemini yürütür; gerçek zamanlı17dakika veya telefon performansı değildir. S09 PC DONE, sonraki S10. Sonlu TrafficSequencePreview korunur; rastgele karşılaşma/rota adaleti, hız rampası, yağmur/kuruma, para/fan, Android/telefon ve final sanat sonraki görevlerdir.


### 2026-11-22 — S10 seedli güvenli karşılaşma üreticisi tamamlandı (PC)

- Kullanıcı sonraki adımı istedi; S09 kanıtı/gerçek sahne incelenerek S10 uygulandı. Mevcut Unity6000.3.28f1/URP17.3.0/paketler, tek saat/trafik/splash/sağlık sahipleri ve geçici sanat korundu. Sahne S10/before yedeği alındı; commit/push yok.
- EncounterDirector seedli özel tehlike RNG'siyle5evre ağırlığını uygular. İlk2ters tek motor/ilkdalga>=6s/ilkminibüs>=45s;2aynıdesen/3taraf/son3'te1minibüs/ençok12aday sınırı vardır. MM iki taraf geçmişine işler. Son3desen/64karar belleği bounded; can/boost/gerçek cooldown seçim girdisi değildir.
- Sakin pencereler10–12s,başlangıçtan başlangıca35–45s. Araç ve sonwave sınır önünde bitmeli; uygunsuz aday sakin fallback olur. S09sabit36m su ritmiyle5–8s hedef eşleşmediğinden seçilen mutlak z'ye mevcut havuzdan karşılaşma suyu kaydı eklendi. Eski finiteTrafficSequencePreview kapatıldı; tek EncounterDirectorController mevcut TrafficController'a istek yollar. Model adı/renderer fizik sahibi olmadı.
- EncounterSafety tüm x başlangıçlarını en kötü2şerit+.35algı+.15pay=1.06s ile, boyuna zarfı öndeki+1offset/6.5m/s yaklaşma/2m pay ve>=2.2s uyarıyla kapsar. Nominal4s hazırlık uygulanır. Minibüs uzak rota10ham/.5s temel yan koruma+gelecekyağmur6can bütçesi; önceki engeçdalga temasından>=2s pay doğrulanır. S12yağmur bu görevde uygulanmadı.
- EncounterWarning sağ HUD boşluğunda taraf/tür/suya giriş sayacı gösterir; iki kontrol solda kalır, kart raycast almaz. SafeArea/font/metin/ancestoralpha denetlenir; uyarı yoksa trafik yok. Görünürlük kaybında BeforeAdvance ortak saatten önce pause eder, analitik geçiş süresi atlanmaz.
- 19saf test ilk17fail/2passRED→GREEN; ilk4entegrasyonRED→GREEN. Ek2 görünürlük regresyonu şeffaf üst grup üzerinden trafik ve guard zamanlamasını yakaladı. Bağımsız inceleme1P2buldu: post-clock pause aktif zamanı ilerletip aralığı yutuyordu.10sgecikme testi6.45beklerken16.45gerçekRED; BeforeAdvance sonrası clock/mesafe sabit, resume'da aynı wave üretimiGREEN. Reviewer düzeltmeyi tekrar okudu, açık önemli bulgu0. Son202EditMode+42PlayMode, önceki183+35dahil geçti.
- Gerçek sahne kareleri447→458ilerledi.24.000x.05s ortak adım1200aktif saniye/3600m/14origin,126olay/141wave;7desen gözlendi.6525quietörneğinde araç0/dalga0;240zemin raycast'i;waveüretimzamanı farkı0. Oluşturulan50yol/18çevre/10su/4araç/2dalga büyümedi,aktif5su/2pass,karar64/desen3/tokengeçmiş0 kaldı.
- Aynıseed20261122yeni koşuda126olayı zaman/z/desenleriyle birebir tekrarladı;seed42farklı126olay/6449quietörneği verdi. QA botu uygun şerit/şemsiye girdisini mevcut sahiplerden verdi, sağlık açıkH100 kaldı; hasar kapatılmadı. Ayrı nötr/korumasız akışta üretilmiş sağotomobilH80→70/tek10hamhasar verdi. Bu ölçüm gerçek20dakika duvar saati/telefon performansı veya insan becerisi iddiası değildir.
- DörtPCboyutunda uyarı/metin/safeArea/noRaycast, solkontrollerin ayrı/sol/safeArea/raycast'i geçti.540x960'a dönüldü.858meta/script0hata/uyarı; tek saat/trafik/üretici ve source/sahne bağları,eski finitekapalı,missingScript0,kayıtlıworldchild0. Finalconsole961→966yenierror/warn0. Play açılışındaki kısa domain reload bağlantı aralığı başarı sayılmadan ready/frame yeniden doğrulandı. Sahne kayıtlı/Playdurmuş,tick/backgroundkapalı.
- Kanıt docs/evidence/S10_URETICI.md,S10/VERIFICATION_SUMMARY.json ve EncounterWarning.png. S10PCDONE,sonrakiS11hızrampası. Planın4s sabit mevcut hız tahmini S11gelecek baseline/araç entegrasyonu/quiet ve uyarı tahminiyle birlikte güncellenecek. S12yağmur/kuruma,S13altın,S14stok,S18fan,S01/S24Android/telefon/release ve S19/S20finalsanat açık.

### 2026-11-23 — S11 hız/swipe/hizalama ve önceki adımların kontrolü tamamlandı (PC)

- Kullanıcı her su birikintisinde araç/karakter hizası, controllerın kaldırılması, sağ/sol swipe ve sağ alt şemsiye istedi; sonra limit yenilenince önceki adımların da kontrolünü ekledi.22Kasım'da başlananS11 mevcut dosyalardan23Kasım'da tamamlandı. Eski sol controller/sol bar/geri offset kararı aktif şartnamede geçersiz kılındı; geçici sanat/paketler/proje baştan oluşturulmadı.
- RunSpeedCurve15–180aktif saniye SmoothStep integral/tersiyle oyuncu3→4.5,motor14→18,otomobil12→16,minibüs10→14 tavana çıkar. RunnerMotion/TrafficPass/üreticiStartZ/CrossingZ/EndAt/quiet hesabı birlikte bağlandı. Pause/fan hız saatini dondurur; aynı koşuda hız korunur, yeni koşu3'e döner. Fan ödemeS18yapılmış sayılmaz.
- Eski4m/s yanal su uzak minibüse ulaşmadan otomatik koşucu birikintiden çıkıyordu; yeniden üretim testi bunu gösterdi. Üretim8m/s ile tavan4.5m/s'de uzak şerit ilkteması.31625s/1.423125m,gövdepaylı1.72m içinde. Hasar/menzil tablosu değişmedi; doğru şerit/şemsiye savunması kalır. İvmeli araç birikinti giriş anı gerçek TimeAtPosition ile çözülür.
- SwipeGestureState/TouchSwipeControl bir gesture→bir komşu hedef; iki hızlı swipe iki geçiştir. Joystick/caption ve healthtestdüğmeleri kapalı; mevcutbar/caption/backdrop sağ alta taşındı. YeniRunInputRoot/RunControls/SwipeInput kaynakları mevcut bağlarla kaydedildi. KaynakTrafficRoot finite fixture'ı da kapalı. Player/araç/su sourceflags aktif üretimle aynı; görsel kökleri değişmedi.
- İlk eğri8/11fail,swipe5/5fail,ivmeli5/12fail ve yeni gestureentegrasyonuRED→GREEN. Input-reset bekleyen lane ve reviewerP2SwipeSurface-disable kuyruğu da RED→GREEN kapandı; hareket kanalı iptali şemsiye pointer'ını korur. Kullanıcının önceki adım kontrolü native5s sınırında4.99999999999999yuvarlamayı yakaladı; ek unitRED→GREEN,1e-9clampUsed5/Cooldown4.5 düzeltildi. Reviewer küçük düzeltmeleri yeniden okudu, açık önemli bulgu0.
- Son231EditMode+46PlayMode,önceki202+42dahil geçti.5hız evresinde3araç×2taraf×3şerit=90su hasar durumu,integral/inverse,tavan,pause/fan/restart ve inputgeçmişi doğrulandı. Bir devam testinde editör odağı/bekleyen test sahnesi nedeniyle CLIeval süre aşımı verdi; başarı sayılmadı. Unitypenceresi etkinleştirildi; final sonuçlar gerçek tamamlanmış çalıştırıcıdan okundu.
- Son kodla24.000×.05s/1200aktif saniye/5253.75m/20origin:126planın tamamlanmış125'i eksiksiz1/2su geçişi verdi;141benzersizpuddle/wave,plan/üretimzamanı hata<5.69e-14s,oyuncuzhat<1.21e-9m,araçkenarhat<6.83e-13m,gerçekgövdehizahat<.0000151m. Aynıseed126planexactreplay.6525quietörneğinde0araç/0wave,240zeminraycast'i ve50/18/10/4/2bounded nesne.
- Mevcut girdi sahiplerinden148ayrık lane ve kısa temel şemsiye kullanan bot20uzakminibüs isabetiyleH100→40 oldu; hasar açık, can ekleme yok. Ayrı gerçekbarhandler deneyi korumasız10/H90,doğruyan≈3/H97,yanlışyan10/H90 verdi. Bu otomatikkaçışhatasının kapanmasıdır; insan oynanışı/nihai denge onayı değildir.
- 4PCoranında bar sağalt/safeArea,captionbackdrop hizası,SwipeArea/UmbrellaBar raycast'i,811/812pointer ayrımı,tekgesture/tekşerit,staleDrag veilerigeri reddi geçti. NativeHUD75/.25→Lost→Results→100/0restart,modelSwapbody/CameraTarget/UmbrellaPivot,5s/cooldown/pause de geçti.876meta/script0hata/uyarı,missingScript0,tekclock/traffic/director/swipe,aktifcontroller0,sourcebağlı. Finalconsole1156→1161yenierror/warn0; eski kayıtlar silinmedi.
- Kanıt docs/evidence/S11_HIZ_SWIPE.md,S11_ONCEKI_ADIM_KONTROLU.md,S11/VERIFICATION_SUMMARY.json ve AlignedMinibus.png. Sahne kayıtlı/Playdurmuş;540x960,tick/backgroundkapalı. S11PCDONE,sonrakiS12yağmur/kuruma. Android/telefon/release/humanfeel,S13para/S14stok/S18fanvefinalsanatS19/S20açık; commit/push yok. UzunQA sabit küçük ortak adımlardır,20dakika duvarsaati/FPS ölçümü değildir.

### 23 Kasım 2026 — S12 yağmur/kuruma tamamlandı

- Yana6hamcan/sn; son pozitif kayıptan6aktif saniye sonra baş üstünde1hamcan/sn kuruma uygulandı. HealthState/WeatherTimeline tek sağlık yazıcısına bağlı;100/200kapasite aynı ham oran,canüst sınırı ve0canın dirilmemesi korunur. Dalga hit.Time'a göre sıralı;5sforced-return sonrası geçmiş yağmur hesaplanmaz. Cooldown baş üstü korur.
- Bağımsız incelemede aynıRun disable/reenable CompletedStep abonelik sırası P2 bulundu. Regresyon Running gördü(RED); AfterStepped→ResolvingHealth→CompletedStep açık sırası ile Lost gördü(GREEN). Reviewer tekrar okudu,açık önemli bulgu0. Sağlık kapalı aralıkta catchup yapılmaz,reenable anında temiz gecikme yeniden sayılır. Pause/intro/Fan/Lost/Results saatleri durur;S18ödeme/gerçekrevive yok.
- Son240Edit+53Play(önceki231+46dahil),native0.5syağmur3/6sgecikme/1siyileşme1,100/200veforced5s,HUD/model,pause/lifecycle/ölüm/restart geçti. Gerçekminibüs uzakşerit üstte10kayıp/H90,doğruyan3+3=6/H94,yanlışyan10+3=13/H87. Native200kapasite QA ayarıdır,S14stok/boostuygulaması sayılmaz.
- 1200aktif sn/5253.75m/20origin/125tamamlananhizalıolay/141benzersizsu/6525boşsakinörnek,240zemin ve bounded havuzlar tekrar geçti.126planS11ilebirebiraynı,tehlikeRNG'si sağlıkla değişmedi. Bot20minibüs isabetinde60sıçrama+60yağmur ve120kuruma ileH100bitirdi;kusursuzsavunma,insan/nihaiS23dengeonayı değil.
- Kaynakprefab+RunLoopsahnesi weatherEnabledtrue/umbrella bağlı;tekhealth/clock/traffic/director,swipeonly/sağaltbar/modelVisualRoot korundu.882meta0/0,missing0;console1161→1275yenihata/uyarı0,eskikayıtlar silinmedi. Kayıtlı/Playdurmuş/tickbackgroundkapalı. Kanıt docs/evidence/S12_YAGMUR_KURUMA.md ve S12/VERIFICATION_SUMMARY.json. Commit/push yok. S12PCDONE,sonrakiS13altın/cüzdan. Telefon/Android/release/finalsanat açık.

### 23 Kasım 2026 — S13 altın ve koşu cüzdanı tamamlandı

- İlk güvenli giriş2–4.7sn ve sakin pencere+1.5–4.2sn içinde7li tekşerit altın dizisi.1altın=1birim;ilk ekonomi önerisidir,S23nihai onayı değil. Ayrı73191ödül hash'i/yalnızQuietStart-End okuma,tehlike RNG'sine dokunmaz. Runner hız integraline bağlı mutlak z ve sweptx/z temas kullanılır. Görünmeden geçmişe para/catchup yok; sağlık çözüldükten sonra yalnız Running'de kredi.
- RunCoinWallet koşu+dizi+slot kimlik defteri yalnız mevcut7bitmask/sonsequence tutar. Aynı/eskikimlik ikinci para vermez,eskiRunret,bounded bellek;aynıRunreenablepara korunur/yeniRunresetler. Kalıcıdosya S16,stok/harcama/gerçeködeme eklenmedi. CoinPickup/RunCoinRoot source ve mevcutIT01_Coin sanatı VisualRoot ayrımıyla RunLoop'a bağlandı;model değişimi teması/kimliği değiştirmez. HUD ALTINsatırı/sonuçbakiyesi/raycastfalse ve86pxsonuçgövdesi eklendi.
-12saf+5runtime RED→GREEN;geçaçılışta geçmişz'ninclampnedeniyleaynılaşmasıP2ekregresyonRED→GREEN. İşaretliintegral/yalnızgelecekslot oluşturma veSetActiveöncesipoz düzeltildi. Reviewer yeniden okudu,açık önemli bulgu0. Son252Edit+59Play,önceki240+53dahil geçti. Native7tek/duble-ret,mesafeayrımı,Hud/sonuç7,pause/sameRun/missedRun/görselswap geçti.
-1200aktif sn/5253.75m/20origin:210gerçekkredi/ençok7coin ve7bit127;ödüller güvenligiriş veya0araç/0wavesakinpencerede.126planS12ilebirebiraynı,125tamamlananhizalıolay/141su/6525sakintest ve240zemin korundu. Bu20dakika duvarsaati/FPS/insanekonomisi verisi değildir.
-4PCoranındaHUD/sonuçsığma/safeArea/noRaycast;swipe/sağbar2pointer/tekgesture/ilerigeriret tekrar geçti.899meta0/0,missing0;tekcoin/clock/health/traffic/director ve sourcebağları doğru. Finalconsole1374sonrasıyenierror/warn0;REDiskelet2derleyiciuyarısıfinaldeçözüldü,eski21/25geçmişsilinmedi. Kayıtlı/Playdurmuş/540x960/tickbackgroundkapalı;commitpushyok. Kanıt S13_ALTIN_CUZDAN.md ve S13/VERIFICATION_SUMMARY.json. S13PCDONE,sonrakiS14boostseçimi;S16kayıt/telefon/Android/finalsanat açık.

### 23 Kasım 2026 — S14 boost seçimi tamamlandı

- Beş türde3deneme stoğu;her türden bir seçim/stok0reti/boostsuzücretsiz,100–200başlangıçcanı,70→80%yan koruma/20%kısabekleme. BoostInventory/BoostSelection/immutableRunLoadout ayrıldı;görünüm modeli değişmedi. Snapshot RunStartedöncesi kurulur;Health/UMtek sahipleri reset'te okur. AynıRunreenablebonusyenidenvermez;legacyQAbaşlangıcı snapshot'ı temizler.
- RunBoostRoot/UIBoostPreparation source ve sahnebağları;stok/etki/özet/Kullan/Temizle/Başla/Vazgeç uGUI. MevcutHUDrestart/klavyeköprüsü hazırlığa yönlendi,autoStartfalse. MenüReady/Paused,girdi resetli;iptal aynıRun'a döner,yeniRunöncekiseçimiotomatikalmaz. S14seçim ve testbaşlangıcı tüketmez;S15gerçekgiriş/aktifbaşlangıç tekRunId atomik stokdüşümü hâlâbekler. S16kalıcılık/S17mağaza/S18gerçekdevam eklenmedi.
-11saf(32kombinasyondahil)+6runtimeRED→GREEN;SpaceilemenüarkasındaRunningP2ekregresyonRED→GREEN,TogglePausekoruması ve globalEnter/UIsubmitçakışmasıdüzeltildi. Reviewer tekrarokudu,açıkönemlibulgu0. Son263Edit+66Play,önceki252+59dahil geçti. Nativegerçekbuton0stok/staledeseçim/200/nocharge/çiftstart/iptal/180reenable/sonrakibase100/samevisual doğrulandı.
- Üretilenminibüsuzakşerit/gerçeksağbar:boostludoğruyan2sıçrama+3yağmur=5,H200→195;5syan30yağmur/H170,forcedend/cooldown3.6.4PCoranında menü/metinsığma/safeArea/oyuninputblokajıvekapandıktanikiPointer/swipe/sağbar tekrar geçti. Önceki5253.75m/210altın/20origin/125hizalıolay/141su/6525sakinörnek korundu;126planS13aynı,tehlikeRNGdeğişmedi.
-918meta0/0,missing0,tekboost/clock/health/traffic/director/coin;source/sahneklavyebağları doğru. Finalconsole1469sonrasıyenierror/warn0,eskikayıtlarsilinmedi;REDiskelet3uyarıfinaldeçözüldü. İlkEditorreloadodaksızbağlantıCUAöneasınarakgeri geldi;finaltestlergerçekeditördenokundu. MenüaçıldığıaynıkareQA-raycastbeklentisi ayrıaçılış/renderkaresisonrası4oranda geçti. Kayıtlı/Playdurmuş/540x960/tickbackgroundkapalı;commitpushyok.
- Kanıt docs/evidence/S14_BOOST_SECIMI.md ve S14/VERIFICATION_SUMMARY.json,BoostPreparation.png. S14PCDONE,sonrakiS15girişvetüketim. Telefon/Android/release/insandenge/finalsanat açık.

### 23 Kasım 2026 — S15 ve şemsiye/su/trafik düzeltmeleri tamamlandı

- LimitkesintisindekiInventory/EntryPose stub'ları gerçek uygulamaya çevrildi.1.8sn kapıdan çıkış/açılan şemsiye sunumu,Atla/Vazgeç/Pause,0aktifoyunve temizkontroldevri mevcut modellerle kuruldu. Stock pendingauthorization tekRunId/mask,atomikall-check/subtract,idempotentcommit,cancelretiredkimlik;girişte3/aktifte2. S16kayıt henüz yok.
- Kullanıcıyanmaliyet6ham/sn kalsın dedi. OrtadangeçişEndHoldhatası heldgesturebütçesiyle düzeltildi;sağ.2/orta.1/sol.2→2.4rain,tek5yan-sn;releaseforcedcooldownkorundu. KaynakHasPointerkeepsgesture;legacyklavyetestleri korunur.
- Dahaçoktrafikiçins15-denser-v1 aralıkları6–9/4.5–6.5/3.8–5.5;güvenliLead/ilkminibüs/quiet/hasar-menzilaynı. Aynı1200aktif s/5253.75m karşılaşma125→161,179su,210gold;motor84→103/car39→55/mini20→22. Yeni162planaynıseedteexactreplay.6445quiet/240zemin/20origin/boundedpoolkorundu.
- Kamera74FOV/(0,5.5,-10.5)/lookAhead2.5 ile sux.115/.885→.334/.666,y.196→.391;actorx.064/.936görünür. Suvisualheight.8,y.42,mekanikaynı. Dalganınüstünebinen uyarıaltınsatırınınsağüstünealındı. Daha genişaçıkarakteriküçültür;finalgörünüm/humanplaytestaçık.
-13saf/2gestureRED→GREEN,entryruntime5/6ilkREDsonraGREEN;reviewerbildirimiptaliP2 ve gerçekPlayStopdestroyedvisualP2ekregresyonRED→GREEN,tekrarokumaönemlibulgu0. Son278Edit+74Play,önceki263+66dahil. Nativegiriş0clock/score/damage/gold,stok3→2/iptal/skip/stale/dublegerçekpointer;4oranentry/2pointergeçti.934meta0/0,missing0;sahnesourcebağlı. SonfreshpendingEntryPlayStop0yenihata/uyarı;eski107hata/RED kayıtlarısilinmedi.
- Rapor docs/evidence/S15_GIRIS_TUKETIM.md ve S15/VERIFICATION_SUMMARY.json,EntryDoor/VisibleWater/VisibleWaterRight.png. RunLoop kayıtlı/Playdurmuş/540x960/tickbackgroundkapalı;commitpushyok. S15PCDONE,sonrakiS16kalıcılık. Android/telefon/release/insandenge/finalsanat açık.

### 23 Kasım 2026 — S16 kalıcı kayıt ve hafif yağmur tamamlandı

- Kullanıcı son isteğiyle yağmur 6→1ham can/sn oldu; kuruma6sn/1can,5s yan bütçe,koruma/hasar/menzil değişmedi. Native .4s yan=.4kaybı;100/200/forced5/ölüm ve önceki şemsiye lifecycle testleri geçti.
- ProfileStore+PlayerProfileController/PlayerProfileRoot tek kalıcı profil:gold/gems/5stok/görünüm/ayar. UTF8şema1,aynıklasörde tmp+flush+replace/bak,bozukkarantina,yedek/varsayılan,yenişemasaltokunur. GüncelRun/mask/commit/runGold/continue ve purchase highwater tekrarı engeller. Girişte3/aktifte2,kalıcıgateönceyazar/Runningöncesibildirimyok;IOhatasındastokharcamaz. Para farkı coinChanged'da,UIbirikimvekoşualtınıayrı.
- Nativegerçek7pickup7birikim,ayrıPlaycoldload7gold/2gems/5stok2/qa_blueid/sesfalsevolume.4/hapticsfalse;tekrareskişlemdebitret. QAelmasişlemi veri katmanında;fanvekozmetikgörünümüeklenmedi. QAoverride finalsource/sahnede boş;sonüretimdosyayokluğu0/3/3defaultlaaçıldı. SavedBalance.png yeniPCkartı.
-295Edit+78Play,önceki278+74dahil. Rain3RED/profile8RED/eksikalan4RED→GREEN;runtime4yenitestilkGREEN. TekbağımsızincelemeeksikskalerbozuklukP2buldu,zorunlukökalanlar+dörttestleonarılıptamtakımtekrar geçti. Dosyafailure/backup/corrupt/future/schema0/clone/idempotenceörnekleri gerçektempdosyalarla sınandı.
-1200aktifs/5253.75m/20origin/162plan161tamamlanan/179su/210gold,S15eventsbirebiraynı;boundedpoolkorundu.4PCoranıbar/swipe/ikiPointer/birikimmetnisığmageçti.949meta0/0,missing0,tekownerler/source/sahnebağlı,yeniconsole0/0,geçmişsilinmedi. Playdurmuş/540x960/tickbackgroundkapalı/kayıtlı/commitpushyok.
- Rapor docs/evidence/S16_KALICI_KAYIT.md ve S16/VERIFICATION_SUMMARY.json. YerelJSONgerçeködeme güvenliği değildir;backupöncekicheckpointtir. S16PCDONE,sonrakiS17mağaza. S18fanUI/S22ayarmenüsü/telefonAndroidreleaseFPS/insandenge/finalsanataçık.

### 23 Kasım 2026 — S17 mağaza tamamlandı

- Hazırlığa Mağaza düğmesi,stok/görünüm sekmeleri,fiyat/adet/etki gösteren onay penceresi eklendi. Beş stok25/15/10/20/20altın;kalıcı sarı-beyaz alternatif şemsiye60testaltını,default kırmızı ücretsiz. Satın alma Kullan/Seç yerine geçmez; Başla otomatik alışveriş yapmaz.
- ProfileStore tek atomik gold+stok/unlock+lastPurchase yazıcısı. Runtime stok başarılı kayıttan eşitlenir;çift/reentrant onay,eski operation,IOhatası kısmi harcama yapmaz. İptal edilen teklifin aynı numarayla yeniden kullanılması1REDile yakalanıp lastIssued maksimumuyla düzeltildi. PausedFan/Entering/Running ticareti ve Shop açıkken arka Başla engellenir;aynı pausedRun ve hazırlık seçimi korunur.
- UmbrellaAppearanceView mevcut açık/kapalı VisualSlot kaynaklarını değiştirir;root/fizik/istatistikler sabit ve altın bildiriminde yenidenüretim yok. Gerçek renderde _Alt model sarı-beyaz olduğundan ekran etiketi düzeltildi;opak kayıt kimliği mint_umbrella kaldı. Sonraki sanat değişiminde AppearanceRoot varlık referansları güncellenir.
-300Edit+90Play,önceki295+78dahil.3data/8runtime/2appearance/1stalequoteRED→GREEN. Tek saltokunur finalinceleme kritik/önemlibulgu0. Nativeizole200altın→50,5stok3→4;seçiliyağmurluk+şapka4→3,can170/koruma70. AyrıPlaycoldload50altın3elmas/[3,4,3,4,4]/alternatifmodel geçti.0altın0stok profilinde satınalma reddi ve ücretsizboostsuzRunStart başarılı.
-4PCoranında mağaza/modal/safeArea/raycast/ikiPointer/swipe geçti. AynıkareQAdepthprobu gerçekrenderkaresiayrımıyla düzeltildi;oyunkodudeğişmedi.1200aktif s/5253.75m/20origin/162plan161tamamlanan/179su/210gold,S16hazardevents birebiraynı,boundedpoolkorundu.968meta0/0,missing0,tekownerler/source/sahnebağlı,yeniconsole0/0,geçmişsilinmedi.
- Rapor docs/evidence/S17_MAGAZA.md ve S17/VERIFICATION_SUMMARY.json;ShopStocks/ShopAppearances/InsufficientGold/MintInGame görselleri. QAoverrideboş,sahnekayıtlı/Playdurmuş/540x960/tickbackgroundkapalı/commitpushyok. S17PCDONE,sonrakiS18Fan/tekdevam/güvenlidönüş. Android/telefon/release/FPS/insandenge/finalsanataçık.

### 23 Kasım 2026 — S18 ve son ekran/su düzeltmeleri tamamlandı

- RunContinueController+View,RunContinueRoot/UIContinue/FanPresentation mevcut IT03_Fan ile bağlı. İlkLost1elmas/tekdevam,kalıcıödemeönce,Fan2.5ortakphase saati,C100/H0→100/W1→0;ilkbonusyenilenmez,UMboostları/mesafe/aktifzorluk/gold/RunIdkorunur. Cooldown/input/yakınpass-wave-puddletemizlenir;sequence/RNGgeçmişisıfırlanmaz.2aktif snkoruma ve4snuyarılıilkdalga,enaz6.2snsonra;native7.85sn.İkinciLossResults,stoktekraryok.
- Kullanıcıyatayekran/karakterçıkarkenaraçgirişi/tekparçasuyuitirazetti. PlayerSettingsPortrait,EditorPortraitPreviewonPlayaktifgrup540×960;4KUHDrestarttestiportreyedöndü. ÜretimEdgeAligned:playernearEdge=predZ,puddlecenter=predZ+1.5,bumperFarEdgeileaynıWaveAt. Motor/car/miniFrontOffset1.04/1.83/2.31;legacydefaultisolationkorundu. Sıçrama12ayrıSphere,c0,tekdamage/ID/menzil/hızaynı. Yeniartüretilmedi.
-305Edit+96Play,önceki300+90dahil;4fan/4edgeRED→GREEN. İnceleme2P2focuspause/sourceFlagbuldu,herbiri1RED→GREEN,FanSourceexplicitSave. Native3→2elmas,H50/C100yarıFan,100/100tam,clear0,aynı10.55aktifs/31.65m/7gold/UM.8/stok2korundu. Coldgems2/5stok2/gold217/eskiPaidRunret/Readyve4K→portregeçti.0gems/IOret/pause/disable/focus/sınırkoruma unitleri başarılı.
-4orankart/metinsafeArea ve öncekiikiPointer/swipe/sağbar geçti.1200aktifs/5253.75m/20origin/157tamamlanan olay/179wave/210gold,bounded50/18/10/4/2. Kenarhizaerror<=1.23e-9,tampon<=5.69e-13;yenizamanlama/eski161eventsbirebiriddiasıyok. İlkQAuyarıprobuerkenbekledisonrabenzerbağımsızprofildetümtesttekrarlandı;QA_NATIVE_NOTE kayıtlı.
-985meta0/0,missing0;source/sahneFlagtrue,Wave12parça0collider,Fanbağları/oldshop/clockhealthworldsahipleri doğru. Yeniconsole0/0,geçmişsilinmedi;portre540x960/kayıtlı/Playdurmuş/tickbackgroundkapalı/QAoverrideboş,commitpushyok. Rapor docs/evidence/S18_FAN_DEVAM.md ve S18/VERIFICATION_SUMMARY.json. S18PCDONE;sonrakiS19mevcutkarakter/kıyafet/animasyonbağları. TelefonAndroid/release/FPS/insandenge/S19S20finalsanataçık.

### 23 Kasım 2026 — S19 başlatıldı

Kullanıcı araç girişine su uçuşunu karşılayacak avans ve S19 devamını istedi. docs/plans/S19_KARAKTER_UCUS.md uygulama planı;sonraki doğrulama bekliyor. Mevcut sanat korunur.

### 23 Kasım 2026 — S19 PC karakter entegrasyonu ve su uçuş avansı

- Araç emisyonu0,20aktif sn öne alındı: hedef varış4sn/emisyon3,8sn. Ortak oyuncu/araç integralleri,plan aralığı,Fan ertelemesi birlikte güncellendi;hasar/menzil/hız8/12parça korunur. Native yakın motor şeridi tek20ham isabet,karakter hedefi ve ön tampon uzak kenarı doğrulandı.
- Mevcut8outfit ortak ölçü/rig/8klip ile Player VisualSlot'a bağlandı. CharacterPresentation/CharacterVisualBindings ortak saat poz örnekler,kök hareketini geri alır;kalıcı GripAnchor sağkol tutuşu,ıslaklık ve Fan model swap çalışır. Davranış/collider/kamera/pivot sabit. Yeni sanat üretilmedi.
-329Edit+100Play (önceki305+96dahil);reviewer P2 kaçırılmışRunId darbe pozu RED→GREEN.192poz/1824skin bake/8nativeoutfit/kemikrunpause/step/wetreaction/FanC100H50/swap passed.5253,75m/163karşılaşma/182su/210gold/20origin;4oran iki pointer geçti.1013meta0/0,missing0,yeniconsole0/0.
- Kanıt docs/evidence/S19_KARAKTER_UCUS.md ve S19/VERIFICATION_SUMMARY.json. Sahne kayıtlı/Playdurmuş/540×960/tickbackgroundkapalı/QAoverrideboş;commitpushyok. S19finalsanat kabulü IN_PROGRESS kalır; kullanıcı geçici tasarımları kullanmayı seçtiği için sıradaki bağımsız **S20 mevcut efekt ve ses bağlantıları**. Bu istisna S19'un final sanatı bitti anlamına gelmez. Android/telefon/release/FPS/S23insanhissiyat açık.

### 23 Kasım 2026 — S20 su hissi, efekt ve ses bağlantıları

- Eski0,2125snmotor/ani viewretirement yerine3kıvrımlısu perdesi12damla,max(.9,physical+.55)görselömür,yükselme/düşme/küçülme. Yeni kozmetik viewkaydı fizikselwave/rezervasyondan bağımsız32havuzda yaşar;hasar/menzil/hız8/.20avans/quiet aynı. Kameradan0.95mperdetabanı ve0.65–.95myagmur okunurluğu kontrol edildi.
- RunFeedbackController6PS/224bütçe,10AudioSource/11mevcutWAV;yağmur,gerçekimpact/şemsiye,Fan/kuruma/coin/araç/footstep/UI bağlı. Manuel sharedclockPS,tekprofil AudioListenergain,pause/focus/reset/modelanchors korunur. Yeni sanat/paket veya ödeme yok.
-329Edit+112Play,önceki329+100dahil. ReviewP2lethalcapfalse-shield ve fanfrozenwind;nativeStoppedPSemission RED→GREEN.34/68rain14shield16Fan→0parça;audioPauseResume/mute0/volume.4/FanC100H50→100 geçti.5253.75m/163karşılaşma/182su/210gold/21hit/S19aynı;2view/88parçacık/6PS/10audio bounded,20origin.4oran2pointer,1023meta0/0,missing0,yeniconsole0/0.
- Rapor docs/evidence/S20_SU_EFEKT_SES.md, S20/VERIFICATION_SUMMARY.json ve CarRise/CarFall/RainReadable.png. Kayıtlı/Playdurmuş/540×960/tickbackgroundkapalı/QAoverrideboş;commitpushyok. S20PCbağlantılarıhazır;sonFX/ses/cihaz/insanhissiyat kabulü IN_PROGRESSertelenmiştir. S19finalsanat daertelenmiş; kullanıcı geçici sanat kararıyla sıradaki bağımsız **S21 arayüz ve akış**. Android/telefon/release/FPS açık.

### 2026-11-26 — S21 görsel/hissiyat yenilemesi (Claude Code)

- Kullanıcı isteği: tek şeritli yollar, 3 belirgin yürüme şeridi (dış aynı/orta farklı renk), daha iyi karakter yürüyüşü ve şemsiye tutuşu, arayüz, su/yağmur/araç/çevre görselleri, evden çıkış + önden→arkaya kamera, gerekirse ücretsiz varlık.
- Uygulandı: StreetArtV2 (1+3+1 kesit, StreetLayout sabitleri), EnvironmentArtV2 (Kenney dükkan/ev, 8 varyant, lamba/ağaç/bank), Car/Minibus/MotorcycleArtV2 (far, huzme, tekerlek dönüşü), RunnerOutfitV2_0..7 (Quaternius Animated Human, gerçek Run klibi, yağmurluk/çizme/şapka, şerit yatması), UmbrellaV2, evden çıkış (RunEntryController stageInReady/exitDistance/exitSpeed), RunnerCamera introOrbit, yağmurlu akşam ışığı/sis/yağmur çizgileri, PuddleArtV2 + PuddleRipples, BuildUI stil geçişi (Lilita One, saydam ana ekran, alt boost sayfası, kompakt HUD, menüde HUD gizleme).
- Önceki oturumun RED bıraktığı 4 S21 testi (ayar kilidi/eski iptal reddi/sakin pencere altını) tamamlandı.
- Doğrulama: 343 EditMode + 120 PlayMode geçti; konsol 0/0; 100,9 sn gerçek sahne soak (Lost'a kadar) havuzlar sınırlı. Ekranlar docs/evidence/S21G.
- Kalan: telefon/Android/release/FPS (S01/S24), insan hissiyat (S23), final motosiklet/kıyafet modeli, yeni ses yok. Commit/push yapılmadı.
- Sonraki: S21'in cihaz kontrolleri telefonda yapılabildiğinde kapanır; bağımsız sıradaki görev S22 (yerel rekor/ölçüm olayları).
- 2. tur (aynı gün): Scene önizlemesi yeni prefablarla yeniden kuruldu; kıyafetler skinned kabuk mesh + sou'wester olarak yeniden tasarlandı; şemsiye koruma/bekleme boostları kullanıcı kararıyla kaldırıldı (3 boost, mağazada 3 stok ürünü). 343 Edit + 120 Play geçti.
- 3. tur (aynı gün): kullanıcı isteğiyle zorluk artırıldı (`s22-dense-v1`: varış 3,15 sn, aralık 1,8–3,6 sn, temiz süre 1,5 sn, ilk olay 6,5–9 sn; ~+28–80% olay), yol boyu altın dizileri (`roadLines`, güvenli şeride yönlendirme), mavi birikinti, şemsiye V3, eğik atış su yayı, şerit değişiminde dönüş+sıçrama, kamera yan takibi %30, mobil için mesh birleştirme/gölge kısma (~996→576 batch). 343 Edit + 120 Play geçti.
- 4. tur (aynı gün): kullanıcı "zorluk araç sıklığıyla olmalıydı, su mesafesi değişmiş" dedi. Fiziksel menzil hiç değişmemişti; 3. turdaki su yayı görsel olarak menzilin 0,9 m ötesine düşüyordu → `SplashWaveView` artık tam menzil sınırında iner (yeni PlayMode testi). Araç sıklığı 3. turdaki gibi korunur (~17 araç/dk, 291–295 olay/20 dk); iki yol rezervasyonu nedeniyle tek tek olaylarla tavana yakın, rezervasyon kuralı değiştirilmedi. Devam fanı ~2,2 kat büyüdü, karakterin önünde (sağ-ön) durup ona döner, pervanesi faz saatiyle döner, rüzgâr fandan karaktere eser, damlalar geriye uçar; karakter görsel olarak ~10 cm yükselip yere iner (`CharacterPresentation.FanLift`, `FanRig`). 345 Edit + 121 Play geçti, konsol 0/0. Commit/push yok.

### 2026-11-30 — `gemini` dalı: çift şeritli yol, sabit şemsiye, kademeli arcade hız eğrisi, kapı önizlemesi/temiz ana ekran ve 100 elmas

- Kullanıcı kararı (`gemini` dalı): iki yanda aynı yönde (bize doğru) **çift şeritli** araç yolu (iç şerit `|x|=3,30` motor/otomobil, kesikli çizgi `|x|=4,70`, dış şerit `|x|=6,10` minibüs + su sıçratmayan akıcı dış trafik; binalar/dekorlar `Front=10,2` dışına alındı), **sabit baş üstü şemsiye** (`UmbrellaController.fixedOverhead=true`, sağ alt şemsiye barı kaldırıldı), **her zaman ≥ 1 güvenli yürüme şeridi** (minibüs dış şeritten 3 şerit sıçratır = iç yol + 2 yürüme şeridi → `30/20/0`, uzak şerit güvenli), **arka arkaya 2–3 birikinti ve yaklaşan araç görünürlüğü** (`allowPipelinedTraffic=true`, `LeadBase=3,15 sn`, `RecoverySeconds=0,65 sn`, `ahead=210 m`, sis `48–185 m`, iki satırlı `SONRAKİ:` uyarı) ve **100 elmas** (`PlayerProfile.DefaultGems=100` + yerel `profile.json`). Mevcut modeller, karakter, kıyafet, prefab ve animasyonlar korundu.
- 2. tur kullanıcı geri bildirimi (`gemini-arcade-v2`): ilk hız eğrisi (`7,5→17,5 m/sn`) fazla sert bulunduğu için Subway Surfers / Temple Run / Minion Rush referanslı 1:1 metrik **yavaş başlangıçlı kademeli hızlanma** kuruldu (`Player 4,2→10,5 m/sn`, 10–210 sn arası `%50 doğrusal + %50 smoothstep`, şerit geçişi `0,19 sn`, kapı çıkışı `4,4 m/sn`, Motor `14→26` / Otomobil `12→23` / Minibüs `10,5→20`, dalga hızı `12 m/sn`, dinamik kamera FOV `68°→75°`). Duraklatma/Sonuç üzerinden `Yeni koşuya hazırlan` açıldığında ev kapısı önünde canlı kıyafet önizlemesi ve uyarı bandının gizlenmesi, `Vazgeç` ile duraklatılmış koşunun tam geri yüklenmesi; `Ana ekran` düğmesinin koşuyu temizce `Ready`'ye sonlandırıp daima **`OYNA`** düğmesiyle açılması eklendi.
- 3. tur kullanıcı geri bildirimi (`gemini-arcade-v3`): canlı 40 sn profiliyle kasma kök nedenleri saptanıp giderildi — koşu içi her altın toplamada çalışan 15–24 ms'lik senkron disk `fsync` yazımı bellek birikimi + duraklatma/kayıp/sonuç/ana ekranda tek atomik flush'a alındı; `PrefabPool.Prewarm` ile yol/çevre/birikinti/araç/su dalgası/altın havuzları başlangıçta önceden hazırlanıp koşu içi `Instantiate` sayısı `0`'a indirildi; `EndlessWorldController` konveyör/ring-buffer geri dönüşümüne geçirildi ve UI Canvas'ın her kare kirlenmesi önlendi (`avg 0,269→0,093 ms`, `≥16 ms` kare `14→0`). `EncounterDirector.ContinuousFlow=true` ile 8–9 sn'lik arabasız/susuz boşluklar kaldırıldı (`maxWaveGap 9,30→2,75 sn`, hız `4,5→11,5 m/sn`, 8–180 sn). Kamera `(0;8,8;-15,5)`, `lookAhead=13`, `FOV 76°→81°`, `lateralFollow=0,05` yapılarak karakter hizasında `-7,5..+7,5 m` iki dış şerit 9:16 dikey ekranda %100 görünür kılındı. Duraklatmadan `Devam et` için `3→2→1 (HAZIR OL)` geri sayımı eklendi (`RunFlow.prefab` + `RunLoop.unity`).
- Doğrulama: **354 EditMode + 127 PlayMode** geçti, canlı 40 sn performans profili ve 540×960 ekran görüntüleri (`00`–`09`) doğrulandı, `492/492` `.meta` eşleşmesi temiz, konsol `0 error / 0 warning`. Kanıt: `docs/evidence/GEMINI_ARCADE_2SERIT.md` ve `docs/evidence/Gemini/*.png`.
- Kalan: telefon/Android/release/FPS (S01/S24), insan hissiyatı (S23), bağımsız sıradaki plan görevi S22.

### 2026-11-30 - APK öncesi devralma ve gemini-arcade-v4

- S22 kişisel rekor, kozmetik hedef, son darbe ve yerel ölçüm bağlantıları devralındı. Ölümcül dalga sonuç aşamasından önce bildirilir. Fan duraklatıp devam ettirilince ikinci ölçüm oluşmaz. Etkin koşuda dosyaya yazmadan JSONL 256 KiB sınırında ve atomik sonlandırılır.
- Evden çıkış yayı bina cephesine taşmadan çatıyı geçer. Ev kapanınca kamera takip yüksekliğine iner. Dar portrede iki dış şerit için görüş açısı uyarlanır. Sürekli trafikte hedef dalga aralığı evreler arasında kesintisiz değişir. Uygun desenler ağırlıklı çekilişten önce filtrelenir.
- Unity 6000.3.28f1 açık masaüstü oturumunda 358 EditMode + 131 PlayMode geçti. 540×960 canlı hazırlık, giriş, koşu, duraklatma, geri sayım, 230,06 m kayıp/sonuç, son darbe ve ana ekran doğrulandı. 20:9 kadrajı otomatik kamera testiyle denendi.
- Android için RunLoop, portre, IL2CPP/ARM64, API 25+, paket kimliği ve 60 FPS hedefi hazırlandı. APK isteğe göre bu tur üretilmedi. Bir sonraki işlem S24 yerel APK üretimidir. Ayrıntı: docs/evidence/S22_APK_ONCESI.md.

### 2026-11-30 akşam — S23 karakter boyutu ve temiz hazırlık önizlemesi

- Kullanıcının son geri bildirimiyle koşu görsel ölçeği 1,12, şerit değişimi yatışı 5 derece, yönelmesi 20 derece seçildi. Şemsiye görseli +0,14 m yükselir. Kapı önünde ölçek 1,00, girişte 1,10–1,80 saniye arasında yumuşak geçiş var. Kaynak FBX koşu animasyonunun 180 pozunda yarı genişlik 0,5029 m ölçüldü. Şerit yarı genişliği 0,55 m. Unity kıyafet/IK/render kabulü bekliyor.
- Duraklatılmış koşudan hazırlık açılınca eski su, birikinti, trafik, altın ve parçacık renderleri gizlenir. Vazgeç aynı koşunun görünümünü ve boyutunu geri yükler. Önizlemenin yatışı sıfırlayıp iptal dönüşünü değiştirmesi de düzeltildi. Ana ekran bakış ofseti (0;0,45;0), sahne/prefab/üretici/JSON bağlantıları güncel.
- Runtime, PlayMode test kodu, Editor ve üretici Roslyn derlemesi geçti. Üç regresyon kontrolü eklendi. Güncel Unity Test Runner ve gerçek ekran doğrulaması native pipe/socket 10013 ve ayrı batch kopyasındaki WMI/lisans erişimi nedeniyle çalıştırılamadı. Önceki 358+131 sonucu bu değişiklikleri kapsamıyor.
- Durum S23 IN_PROGRESS, devam noktası güncel testler ve 540×960 sekiz kıyafet/üç şerit/temiz hazırlık/iptal/ana ekran kontrolü. Sonrasında S24 APK ve cihaz ölçümü. Kanıt docs/evidence/KAMERA_KARAKTER_ONIZLEME_2026_11_30.md ve docs/evidence/Gemini/12_PresentationReview.json.

### 2026-11-30 — ilk açılış ve görünür büyütme geri bildirimi

- Kullanıcı gerçek testinde ilk açılışın hâlâ hazırlık kadrajında olduğunu bildirdi. Kök neden kameranın HomeOpen=true arkasında açık olan Boost.IsOpen bayrağına öncelik vermesiydi. ShowingPreparation artık ana ekran ve ayarlar görünürlüğünü önce değerlendiriyor. Home dönüşünde Boost bayrağının kapanmasıyla oluşan kadraj farkı giderildi.
- Kapı önünde daha önce büyütme uygulanmıyordu. Güncel değerler kapı önünde 1,10, koşuda 1,20; şemsiye görsel yükseltmesi 0,23 m, yatış/yönelme 3/16 derece. Değerler kaynak prefab, açık sahne override'ları, üretici ve JSON içinde eşlendi. Kaynak FBX'in 180 pozunda en geniş yarı genişlik 0,4893 m. Şerit sınırı 0,55 m.
- Başlangıç regresyon testi gerçek Flow ve Boost başlatma durumlarıyla genişletildi. Kod ve test derlemesi başarılı; canlı Unity doğrulaması socket 10013 ve masaüstü bağlantısı nedeniyle açık. Kanıt Gemini/13_ColdHomeAndSizeReview.json ve KAMERA_KARAKTER_ONIZLEME_2026_11_30.md. S23 IN_PROGRESS, sonrasında S24.

### 2026-11-30 — elle büyütülen PlayerRoot için ölçek düzeltmesi

- Kullanıcı açık editörde PlayerRoot ölçeğini değiştirdi, karakter kapı önü kadrajından kayboldu. Diskte kaynak kök hâlâ 1/1/1. Kökün ölçeklenmesi çocuk CameraTarget yüksekliğini ve kapı önü VisualRoot yerel -7 m ofsetini birlikte büyütüyor.
- RunnerController.normalizeRootScale, Awake içinde üretim kökünü 1/1/1 yapar. Player.prefab ve sahne bu alanı açık tutar. Karakter büyütmesi CharacterPresentation alanlarında, kapıda 1,10 ve koşuda 1,20. Üretici ve JSON güncellendi.
- İki kat elle büyütülen kökün kamera hedefi ve kapı ofsetiyle birlikte birim ölçüye dönmesini, görsel 1,20 ölçeğini korumasını kapsayan regresyon kontrolü eklendi. Kod derlemesi başarılı, native Play Mode erişimi hâlâ engelli. Düzeltme Awake sırasında uygulanır, açık Play oturumunun durdurulup yeniden başlatılması gerekir. S23 IN_PROGRESS, sonrasında S24.

### 2026-11-30 — kullanıcının koşuda yüzde 50 büyütme kararı

- Koşudaki görsel ölçek kullanıcının açık isteğiyle 1,50 yapıldı. Şemsiye görsel yükseltmesi 0,58 m, şerit değişimi yatış/yönelme açıları 1/4 derece. Kaynak FBX koşu animasyonunun 180 pozunda yarı genişlik 0,5197 m, şerit yarı genişliği 0,55 m. Unity kıyafet/IK/render kabulü açık.
- Player.prefab, RunLoop sahne override'ları, ApplyGemini ve denge-ayarlari.json eşleşiyor. Boyut regresyon kontrolünün koşu ve şemsiye beklentileri güncellendi. Kanıt docs/evidence/Gemini/14_RunningScale150.json. S23 IN_PROGRESS, sonrasında S24.

### 2026-11-30 — S24 arkadaşlarla Android testi için APK üretimi

- Kullanıcı APK üretimini ve arkadaşlarına gönderebileceği dosyanın teslimini açıkça istedi. S24 IN_PROGRESS. Açık Android Unity editöründe AndroidTestBuild aracıyla gerçek BuildPipeline.BuildPlayer başladı. BuildOptions.None, IL2CPP/ARM64, portre, tek RunLoop sahnesi, tek APK, com.staydry.kurukal ve 0.1.0.
- Üretim ilerlemesi Builds/build-result.json ve Unity Editor.log üzerinden izleniyor. Hedef Builds/KuruKal-Test-0.1.0.apk. Derleme tamamlanınca APK imzası, manifest, native kitaplıklar ve dosya özeti doğrulanacak. Telefon oynanışı bu aşamada açık.

- Tamamlandı. Gerçek Unity Android derlemesi 948,5 saniyede başarılı, 0 hata ve 971 uyarı. Uyarı kayıtlarında AI Inference/Sentis shader varyantları yoğunlukta. Builds/KuruKal-Test-0.1.0.apk 46.239.072 bayt. aapt paket/API/ARM64/portre kontrolü, APK v2 imzası, zipalign ve native kitaplık/boot.config kontrolü geçti. SHA-256 ve kontroller docs/evidence/Gemini/15_APK_Verification.json içinde.
- APK libfile_5c972b9ea7288191845bc3fc0b421fcb kimliğiyle kullanıcıya indirilebilir olarak teslim edildi. Kanıt docs/evidence/S24_APK_TEST.md. S24 APK üretim alt adımı DONE. S23 insan hissiyatı ve S24 gerçek Android oynanış/FPS ölçümü IN_PROGRESS.

### 0.1.1 Android animasyon, taban ve akıcılık düzeltmesi
- Generic kliplerin APK'da Animator eksikliğinden donduğu BlueStacks logcat ile doğrulandı ve giderildi. Sekiz kıyafette Animator korundu; 120 Idle + 120 Run pozu üzerinden taban payı ölçüldü (3,4 / 3,8 cm). Koşu ölçeği 1,50, fizik kökü ve şeritler korundu.
- 358 EditMode / 136 PlayMode testi geçti. Android APK derlemesi 236 sn, 0 hata. BlueStacks'te yeni APK kuruldu; koşu adımları, şerit değişimi, görünür tabanlar ve duraklatma doğrulandı. İki kısa sunum penceresi 58–60 FPS; animasyon hatası / E Unity / fatal hata 0. Uzun telefon testi açık.
- Builds/KuruKal-Test-0.1.1.apk (versionCode 2), 46.236.588 bayt. İmza ve 16 KiB hizalama geçti. Teslim: libfile_41939b429e0c8191a371154848346767. Ayrıntı docs/evidence/S25_ANDROID_ANIMATION_011.md.
