# Kuru Kal sonsuz koşu oyunu proje şartnamesi ve uygulama sırası

Güncelleme: 22 Kasım 2026. Çalışma adı: Kuru Kal; marka uygunluğu henüz araştırılmadı. Hedef: Android, tek oyunculu, arkadan kameralı, stilize 3D sonsuz koşu demosu. Geliştirme biçimi: AI kodu, sahne/prefab bağlantılarını ve testleri uygular; kullanıcı gerekli noktaları yapım sırasında anlar. Ayrı kurs, haftalık ders veya elle kod yazma ödevi bu projenin iş akışı değildir.

Bu dosya yeni projede kalıcı bağlam ve görev kaydıdır. Aktif belge kökü ve kullanıcının oluşturacağı yeni Unity proje konumu `C:/Users/LENOVO/Desktop/Stay Dry` olacaktır. `C:/Users/LENOVO/Downloads/KuruKal-Yeni-Proje` güncellenmiş teslim kopyasıdır; sonraki oturumlar Stay Dry içindeki kayıttan devam eder. Kullanıcı projeyi oluşturdu; gerçek Unity kökü `Stay Dry/StayDry` alt klasörüdür. Bu kökteki mevcut proje korunur. `AGENTS.md` ile aynı proje köküne konur. Unity projesi bu kökte veya bir alt dizinde olabilir; gerçek konumu aşağıdaki ilerleme kaydına yazılır. Önceki sohbet veya eski öğrenme planı bu dosyayı okumak için gerekli değildir.

## 1. Mevcut durum ve devam noktası

```yaml
project_status: SETUP_IN_PROGRESS
active_task: S01
next_task: S02
last_completed_task: S00
unity_project_path: C:/Users/LENOVO/Desktop/Stay Dry/StayDry
planned_unity_project_path: C:/Users/LENOVO/Desktop/Stay Dry/StayDry
active_document_root: C:/Users/LENOVO/Desktop/Stay Dry
last_document_verification: 2026-11-22
unity_editor_version: 6000.3.28f1
last_verified_build: NONE
last_verified_commit: f3f03d2 (bu oturum oncesi GitHub ile esit temel kayit)
active_blocker: NONE
last_session_summary: Unity Codex eklentisi 0.1.10-beta kuruldu. PC Play Mode kare ilerlemesi ve hatasız konsol doğrulandı. Kullanıcı iOS telefon kullandığı için Android cihaz işi ertelendi; S01 açık kalır, bağımsız S02 ile devam edilebilir.
```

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

## 2. Oyun özeti ve hedef deneyim

Oyuncu yağmurlu bir şehirde, iki araç yolunun arasındaki üç şeritli yaya yolunda ileri koşar. Karakteri arkasından görürüz. Birikintiler bütün yol boyunca değil, aralıklı kısa kesitlerde bulunur. Araç birikintiye girdiğinde kaldırıma su sıçrar; oyuncu o an suyun eriştiği konumdaysa ıslanır.

Oyuncu soldaki dört yönlü controller ile konumunu değiştirir; ileri/geri zamanlama düzeltmesi yapabilir fakat geri hareket kısa mesafeyle sınırlıdır. Soldaki ayrı şemsiye barını sağa/sola sürükleyerek şemsiyeyi o yöne yatırır. Önceden şerit değiştirerek tehlikeden kaçabilir veya hesap tutmazsa şemsiyeyle korunabilir. Yana koruma sıçramayı azaltırken üstten yağmur almaya neden olur. Şemsiyenin en fazla 5 sn yana tutulması ve kullanıma bağlı beklemesi, kısa ve doğru müdahaleyi değerli kılar.

Ana döngü: Başlangıç boostlarını seç -> kapıdan çıkıp şemsiyeyi aç -> koş, araç/birikinti ilişkisini oku, şerit değiştir ve korun -> altın topla -> can bitince bir kez elmasla devam et veya sonucu al -> stok/görünüm edin -> yeniden koş.

Hedef his: Okunabilir tehlike, son anda toparlanma, ıslaklığı görme, küçük hedefe yaklaşma ve bir sonraki koşuda daha iyi yapma isteği. Sadece mağaza veya yüksek hız, iyi bir temel koşunun yerine geçmez.

## 3. Kilitli kararlar ve ayarlanabilir başlangıç değerleri

### Kullanıcının belirlediği temel kurallar

- İlk ürün yalnızca sonsuz koşu demosudur. Bölüm ve varış görevleri sonraki kapsamdır.
- Arkadan kamera, ileri doğru koşu, üç yürüme şeridi ve iki yanda araç yolu.
- Su birikintileri aralıklı; kuru yoldaki her araç hasar vermez.
- Solda sağ/sol/ileri/geri controller bulunur. Geri hareket kısa mesafeyle sınırlıdır. Solda ayrı yatay şemsiye barı vardır; sağa/sola sürüklemek şemsiyeyi o yöne yatırır. Eski kaydırma/yan basılı alan kontrolü bununla değiştirilmiştir. Sayısal hareket modeli aşağıdaki prototip önerisidir.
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
- Temel yandan şemsiye koruması %70. Koruma boostu +10 yüzde puan ile %80, bekleme boostu %20 kısaltma.
- Şerit geçişi yaklaşık 0,28 sn. İki şerit için iki geçiş gerekir.
- Açık üstten yağmur saniyede 6 ham can götürür. Normal baş üstü koruma yağmuru tamamen keser.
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

22 Kasım kullanıcı kararı: solda dört yönlü hareket controller'ı; yine solda sağa/sola sürüklenen ayrı şemsiye barı. Otomatik ileri koşu, üç yaya şeridi ve kısa geri hareket birlikte korunur. Temel komutlar Move(x,y), UmbrellaAxis(u), Release ve Pause; klavye testi aynı mantıksal komutlara bağlanır. Can veya trafik üretimi dokunma koduna gömülmez.

Prototip önerisi: yatay controller komşu şerit hedefini seçer; geçiş 0,28 sn, basılı tutmada bu aralıkta en çok bir komşu hedef, iki şerit için iki geçiş. İleri/geri otomatik koşu hattı B(t) çevresinde sınırlı offset o değiştirir: Pz=B+o. İlk aday o=[-1,5 m,+1 m], geri offset hızı en çok 6 m/sn, ileri/nötr dönüş en çok 2 m/sn. Nötr hedef 0; geri sınırda karakter otomatik ileri koşmayı sürdürür. Kısa gerçek geri adım mümkündür; dünya/araç/dalga/aktif saat geri sarılmaz. Kesin metre/hız ve şerit hedefleme hissi kullanıcı tarafından kilitlenmiş rakamlar değildir; S03/S04/S23'te denenir. Serbest sürekli yatay hareket henüz seçilmedi.

Sol altta controller, üstünde ayrı şemsiye barı başlangıç yerleşim önerisidir. İki alan üst üste gelmez; pointer başlangıçta yakaladığı alanda kalır. Aynı parmak iki alanı aynı anda kullanmaz. Eşzamanlı komut iki dokunuşla çalışır; ikisinin solda olması telefonda erişim/tehdidi örtme riski olarak test edilir. Kullanıcının isteği olmadan kontrol sağ tarafa taşınmaz.

Şemsiye barı u=[-1,+1]; merkez 0,15 ölü bölge; ilk koruma açılma eşiği |u|>=0,35, merkeze dönme eşiği |u|<=0,25 adayıdır. Görsel açı sürekli, mantıksal yan koruma eşikle yönlüdür; kısmi açıda yeni hasar yüzdesi eklenmez. Bırakmak/merkeze dönmek üst konuma getirir. Merkezden yeni yana sürükleme, hazırsa yeni komuttur. Tek seferde tek yan koruma vardır; sol-sağ geçiş toplam kullanım sayacını sıfırlamaz. Bekleme/zorunlu dönüş sonrası eski bar konumu otomatik aktive olmaz; önce merkez veya bırakma, sonra yeni yana giriş gerekir.

Mesafe skoru ulaşılan en uzak mantıksal ileri noktadır; geri/ileri tekrarı para/skor çoğaltmaz. Dalga ve altın kimlikleri geri harekette tekrar işlenmez. Geri erişim + kamera payındaki yol/havuz nesneleri erken geri alınmaz. Karşılaşma adaleti tüm izinli boyuna offset ve hareket hızlarını kapsar; geri adım zorunlu tek çözüm olmaz. Ayrıntı: `docs/REFERANS_ANALIZI.md` bölüm 4–5.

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

Sıçrama kaybı `hamHasar * (1 - dogruYandakiKoruma)`. Baş üstünde veya yanlış yandaysa o dalga için koruma 0. Yana tutuş sırasında üstten yağmur kaybı ayrıca `6 * aktifSaniye` olarak eklenir. Yağmur ve sıçrama tek hesap içinde takip edilir; aynı olay iki kez işlenmez.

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

Başlangıç tehlike aralığı yaklaşık 8–12 sn, sonraki aday 5–8 sn; trafik rezervasyonu ve gerekli hazırlık her zaman önceliklidir. Görünür hazırlık yaklaşık 2,2 sn adaydır. Oyuncu ve araç bağıl hızı 20 m/sn ise olay yaklaşık 44 metre önceden gerçekten okunmalıdır; yalnızca doğma mesafesi yetmez. Yeni controller ile ileri offset hızı da bağıl hız hesabına katılır: 20+2 m/sn örneğinde pay hariç 48,4 m. Bütün izinli offsetlerde 2,2 sn görünür uyarı korunur.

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
| S02 | Koşu durumları ve aktif oyun saati | TODO | S01 PC tabanı doğrulandı; ertelenen Android cihaz kontrolünden bağımsız ilerlenebilir |
| S03 | Sokak, kamera, üç şerit ve sınırlı ileri/geri hareket | TODO | |
| S04 | Sol controller ve sol sürüklemeli şemsiye barı | TODO | |
| S05 | Can, ıslanma, temel HUD, kayıp ve yeniden başlatma | TODO | |
| S06 | Şemsiye yönleri, 5 sn sınırı ve kullanım bazlı bekleme | TODO | |
| S07 | Araç–birikinti–dalga ve tekil hasar | TODO | |
| S08 | Üç araç profili ve iki yol rezervasyonu | TODO | |
| S09 | Sonsuz yol, yeniden kullanım ve uzun koşu kimlikleri | TODO | |
| S10 | Desen seçici, hazırlık süresi ve adil karşılaşma üretimi | TODO | |
| S11 | Koşu/araç hız eğrileri ve sabit üst sınır | TODO | |
| S12 | Yağmur maliyeti, kuruma ve nefes araları | TODO | |
| S13 | Altın toplama ve çalışma anı cüzdanı | TODO | |
| S14 | Tek koşuluk boost envanteri ve başlangıç seçim ekranı | TODO | |
| S15 | Kapıdan çıkış, şemsiye açılışı ve başlangıç tüketimi | TODO | |
| S16 | Yerel kayıt, işlem tekrarı koruması ve yeniden açılış | TODO | |
| S17 | Altınla stok/görünüm satın alma ve sade mağaza | TODO | |
| S18 | Elmasla devam, fan ve güvenli dönüş | TODO | |
| S19 | Özgün karakter, kıyafetler, araç modelleri ve animasyon | TODO | |
| S20 | Yağmur/su efektleri, ıslak materyal ve ses | TODO | |
| S21 | Menü, HUD, dokunma alanları, kısa öğretim ve ayarlar | TODO | |
| S22 | Demo içi geri dönüş döngüsü ve yerel ölçüm olayları | TODO | |
| S23 | Denge ve başlangıç/tam boost karşılaştırması | TODO | |
| S24 | Android uzun koşu, performans ve kullanıcı testi | TODO | |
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

Tek oyuncu otomatik ileri koşar; soldaki controller komutuyla sınırlı boyuna offset ve kısa gerçek geri adım çalışır. Nötrde offset 0, geri sınırda sürekli geri kaçış yoktur. 0–2 şerit sınırı korunur, bir uçtan öbürüne iki geçiş gerekir. En uzak nokta skoru ileri/geri tekrarından artmaz; origin kaydırması skoru bozmaz. Arkadan kamera ve görünür yollar çalışır. Kontrolün tek hareket sahibi vardır; root motion ve fizik aynı anda konumu iki kez ilerletmez. Basit geçici modeller bu aşamada kabul edilir; Player prefabı/VisualRoot ayrımı ve değiştirme bağlantıları 15.1 bölümüne göre kurulur. Kısa sokakta yol/kaldırım ve basit cephelerle ölçek okunur olmalı.

### S04 Girdi

Klavye test ve telefon eylemleri aynı komutları kullanır. Sol controller ve sol şemsiye barı ayrı pointer sahipliğiyle çalışır; iki dokunuş birbirine karışmaz. Yatay şerit hedefi, ileri/geri/nötr ve bar merkez/eşik durumları doğru; eski kaydırma alanları ana kontrol olarak kalmaz. Ekran dışı bırakma, duraklama ve yeni koşu basılı kalmış komut üretmez. İki yöne aynı anda koruma yoktur.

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

S00 önerileri kilitli hasar/rezervasyonla uyumlu desen seçiciye çevrilmiş. Tüm yasal ileri/geri offset ve göreli hız zarfında okunabilir uyarı, rezervasyon ve ulaşılabilir rota doğrulanır; yalnızca merkezdeki oyuncu kontrol edilmez. Görünür hazırlık, iki şerit geçişi, makul şemsiye yeniden hazır olma, tekrar sınırı ve sakin aralık denetleniyor. Kurala uymayan olay daha güvenli alternatifle değiştiriliyor. Ücretli yükleme gizli zorluk artışı yaratmıyor.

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

Kullanıcı gereksinimi: karakter, kıyafet, şemsiye, otomobil, minibüs, motosiklet, yol, kaldırım, ev ve dükkân görselleri prefab bağlantıları üzerinden değiştirilebilmeli. Oyun mantığı belirli bir modelin mesh adına veya çocuk sırasına bağlanmamalı. Bu bölüm tasarım kuralıdır; henüz prefab oluşturulduğu veya model değişim testinin yapıldığı anlamına gelmez.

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
