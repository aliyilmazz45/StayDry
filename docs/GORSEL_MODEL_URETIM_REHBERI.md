# Kuru Kal çizim ve 3D model üretim rehberi

> S11 güncel UI: hareket controllerı aktif oyundan kaldırıldı; sağ/sol swipe görünmez tam ekran gesture alanıdır. Şemsiye barı sağ alttadır. Eski controller çizimleri arşivdir; mevcut karakter/araç/yol modellerinin VisualRoot ayrımı korunur.


**22 Kasım üretim durumu:** Kullanıcı sanat üretimini Codex'e devretti. İlk v01 model/görsel paketi üretildi; gerçek envanter ve kalite sınırları `../ArtSource/Production/TESLIM_NOTLARI.md`, önizlemeler `../ArtSource/INDEX.html` içinde. Ana karakter A v02 seçildi: kırmızı üst, daha bol lacivert pantolon. Aşağıdaki sipariş rehberinin eski "henüz seçilmedi/üretilmedi" ifadeleri hazırlık aşamasının kaydıdır; güncel ilerleme için ana plan ve teslim notları esas alınır. Final karakter/rig/oynanış entegrasyonu hâlâ tamamlanmadı.

Tarih: 22 Kasım 2026. Hedef: Unity 6000.3.28f1, URP 17.3.0, Android için arkadan kameralı stilize 3D sonsuz koşu. Mevcut geliştirme/test ortamı PC Editor. Bu belge çizim/model sipariş listesi ve teslim kurallarıdır; varlıkların üretilmiş veya oyuna aktarılmış olduğu anlamına gelmez.

## 1. Önce doğru üretim yolunu seç

Önerilen yol: **aynı tasarımı koruyan konsept çizimleri → bir nesnede 3D denemesi → Blender'da düzenleme/ölçü/UV/rig kontrolü → FBX ve dokular → Unity görsel prefabı → mevcut davranış prefabına bağlantı**. 3D üretim hizmeti önce GLB veriyorsa Blender'da açılıp kontrol/FBX aktarımı yapılabilir. Unity'nin mevcut projesine GLB'nin ek importer olmadan her durumda doğrudan gireceği varsayılmaz.

Güzel bir çizim, oynanabilir 3D model değildir. Resimden üretilen mesh'in arkası, el/parmakları, kıyafeti, kenarları veya yüzeyi hatalı olabilir. Hareketli karakterde ayrıca iskelet (rig), hareket sırasında mesh'in bu iskeleti takip etmesi (skinning), eklem çevresinde düzgün yüzey akışı ve animasyon gerekir. Gemini'ye “rigged/game-ready” yazmak bunların gerçekten oluştuğunu kanıtlamaz.

Önce tek şemsiye veya tek otomobilde **üret → dosyayı indir → Blender'da aç → Unity'de göster** denemesi yapalım. Çıktı formatı/indirme kotası uygun değilse tüm varlık listesini o araçta üretmeyelim. Yol ve kaldırım gibi ölçüsü kesin parçaları referansa bakarak basit geometriyle kurmak, onları resimden otomatik 3D'ye çevirmekten daha kontrollüdür. Kıyafetler de temel karakterin 3D gövdesi üzerinde uyarlanmalıdır.

## 2. Gemini ve ücretsiz seçenekler

22 Kasım 2026'da kontrol edilen resmî kaynaklara göre:

| Araç | Bu işte kullanımı | Ücretsiz kullanımın pratik sınırı |
|---|---|---|
| Gemini Apps | Konsept, referans görüntüleri ve aynı tasarımın düzenlemeleri | Görüntü üretme/düzenleme destekleniyor; model/hesap/bölgeye bağlı erişim var. Çizim üretimi, Unity için rig'li FBX teslim garantisi değil. [Görüntü yardım sayfası](https://support.google.com/gemini/answer/14286560?hl=en) |
| Gemini etkileşimli 3D görselleştirme | Fikir anlatan sohbet içi model/simülasyon | Google bu görselleştirmeleri duyurmuş durumda; bu sayfa oyun mesh'i/UV/iskelet/FBX dışa aktarımını doğrulamıyor. Dosya gerçekten indirilebiliyorsa ayrıca incelenir. [Resmî duyuru](https://blog.google/innovation-and-ai/products/gemini-app/3d-models-charts/) |
| Bu sohbette görsel üretimi | Konsept, ayrı nesne görseli ve referans varyantları | Uygun görsel aracıyla yapılabilir; hazır, rig'li 3D insan dosyası otomatik garanti edilmez. Basit çevre/aksesuar geometrisini ayrıca araçlarla oluşturabiliriz. |
| Blender | Modelleme, mevcut AI mesh'ini düzeltme, kıyafet uydurma, rig/animasyon, materyal ve aktarım | Ücretsiz/açık kaynaklı; kendi başına tek tık resimden karakter üretim hizmeti değildir. Bizim yönettiğimiz üretim/düzenleme aracı olabilir; kullanıcıya ayrı kurs ödevi verilmez. [Blender lisansı](https://www.blender.org/about/license/) |
| Meshy web ücretsiz planı | Resimden 3D için sınırlı deneme | Güncel fiyat sayfası 100 aylık kredi diyor. Yardım, ayda 10 **dokusuz Meshy 6 Lite** indirmesi olduğunu; dokulu veya diğer modellerde ödeme gerekebildiğini belirtiyor. Ücretsiz çıktı CC BY 4.0, atıf gerekiyor. [Fiyat](https://www.meshy.ai/pricing), [indirme sınırı](https://help.meshy.ai/en/articles/10421033-why-can-t-i-download-my-model), [plan/lisans](https://help.meshy.ai/en/articles/15696428-what-is-included-on-the-free-plan) |
| Tripo ücretsiz planı | Geometri/iş akışı denemesi | Fiyat sayfasında 200 aylık kredi, açık modeller ve **Non-Commercial Use** yazıyor. Başka resmî feature/blog sayfaları daha geniş haklar anlattığından belgeler çelişiyor; ücretsiz ticari oyun varlığı kaynağı olarak kesin uygun denmez. Hesaptaki güncel plan/lisans netleşmeden final kullanım seçilmez. [Fiyat sayfası](https://www.tripo3d.ai/pricing) |
| Microsoft TRELLIS (özgün resmî sürüm) | Yerel/açık kaynak resimden 3D alternatifi | Resmî depo MIT lisansını ve Linux/NVIDIA en az 16 GB GPU belleği gereksinimini bildiriyor; Windows yolu tam testli değil. Donanım kontrol edilmeden burada çalışır diye söz verilmez. Barındırılan demoların kotası ayrı. [Resmî depo](https://github.com/microsoft/TRELLIS) |

Blender temel ücretsiz düzenleme yoludur; Meshy sınırlı indirme denemesi olabilir. Ücretsiz bir web aracında “Generate” görünmesi sınırsız, dokulu, özel, animasyona hazır ve ticari kullanıma uygun çıktı demek değildir. Seçilen aracın dosya indirme ve kullanım koşulunu üretim tarihinde kaydedelim. Henüz ücretli abonelik, hesap açma veya araç kurulumu yapılmadı.

## 3. Tek bir görsel dil ve ana referans

Başlangıç yönü önerisi: özgün, stilize, mobilde okunabilen 3D şehir; basit ve hafif yuvarlatılmış formlar, belirgin siluetler, yağmurlu serin çevreye karşı ayrışan karakter/şemsiye. Fotogerçekçi yüzey, çok ince aksesuarlar ve dev dokular ilk demo için gerekli değil. Son renk paleti ve karakterin yüz/saç/beden tasarımı henüz seçilmedi; öneri kullanıcı kararı diye kilitlenmez.

Önce tek bir ana karakter ve kısa sokak stil görseli seçilir. Bundan sonraki her isteğe bu referanslar eklenir. Aynı karakterin her istekte yaşı, yüzü, vücut oranı, pantolonu veya ayakkabısı değişmemeli. Şapka veya yağmurluk çizimi için yeni karakter tasarlatmayalım.

Referanslar iki ayrı türde istenir:

- **Tasarım paftası:** ön/arka/sol/sağ görünüş, gerekiyorsa üst ve detay; modelleyenin tasarımı anlaması içindir. Görüşlerde aynı oran, renk ve parça sayısı korunur.
- **3D üreticiye giriş:** tek nesne, tek temiz üç çeyrek görünüş, tamamı kadrajda, başka nesne/çerçeve/etiket yok. Çoklu görünüş desteği varsa aynı nesnenin ayrı dosyaları kullanılır. Desteklemeyen araca dört panelli paftayı vermeyelim; dört nesne gibi yorumlayabilir.

Çizim teslimi: mümkünse 2048 px PNG, en az 1024 px; orijinal boyut korunur. Düz açık gri/beyaz fon veya araç destekliyorsa temiz alfa. Nesnenin etrafında boşluk, dengeli ışık, belirgin dış çizgi; dramatik gölge, balıkgözü, hareket bulanıklığı, yağmur/parçacık, zemin dekoru ve sonradan eklenecek yazı/logo üretim girişinde bulunmaz. Yansıyan birikinti, dramatik yağmur ve ıslaklık görünüşleri ayrı referans paftasıdır.

## 4. Tam varlık listesi

“İlk set” aynı anda üretilecek dev bir paket değildir. Aşağıdaki liste demo için gerekli aileleri tamamlar; önerilen adetler çeşitlilik için ilk hedeflerdir. Aynı geometri için renk/desen varyantı yeni mesh gerektirmez.

### A. Karakter ve giyilebilir parçalar

| ID | İstenen varlık | Çizim/model kuralı | İlk set |
|---|---|---|---|
| CH01 | Normal günlük kıyafetli temel karakter | Üst, pantolon, günlük ayakkabı; şapka/yağmurluk/çizme/şemsiye yok. Tek ana vücut/yüz/oran | 1 |
| CH02 | Temel karakter görünüş paftası | Ön, arka, iki yan ve üç çeyrek; aynı A-poz, avuç/el/ayak görünür | 1 pafta + ayrı görünümler |
| CH03 | Karakter baş/eller/ayakkabı detayları | Şemsiye tutuşu ve şapka uyumu için; ayrı oynanabilir kişi değil | Gereken yakın görünümler |
| CL01 | Yağmurluk | CH01 üstüne oturur; açık/kapalı model seçimi tutarlı; ilk aday şapkayı örtmeyen kapüşon aşağıda | 1 temel model |
| CL02 | Çizme çifti | Sol/sağ; günlük ayakkabı yerine geçer; paça ile uyumlu, ayak tabanı hizası aynı | 1 çift |
| CL03 | Şapka | Başa tam oturur; yüz/saçla çakışma çözülür | 1 |
| CL04 | Kıyafet renk/desen varyantları | Yağmurluk, çizme ve şapka için ayrı materyal bölgeleri | Her tür için 1 ek renk adayı |
| UM01 | Açık şemsiye | Kubbe, çubuk ve tutma yeri okunur; ele ve karakter boyuna uygun | 1 |
| UM02 | Kapalı şemsiye | UM01 ile aynı tasarım; girişte açılma görselinin kapalı hali | 1 uyumlu durum |
| UM03 | Şemsiye durum referansı | Baş üstü, sola/sağa yatık ve açılma görünüşleri | Durum paftası; üç ayrı karakter değil |
| UM04 | Şemsiye renk/desen varyantı | Aynı şekil ve tutma noktası; koruma yüzdesi model adından okunmaz | 1 ek görünüm adayı |
| CH04 | Sekiz kıyafet kombinasyonu | Aşağıdaki 8 kombinasyonun aynı karakterde prova çizimi | 8 önizleme; 8 ayrı gövde modeli değil |
| CH05 | Islaklık görünüş rehberi | 0/25/50/75/100; aynı karakter/poz/kamera ile materyal hedefi | Bölüm 6 |

Şapka, yağmurluk ve çizme için tüm kombinasyonlar:

1. Günlük kıyafet (ek ekipman yok).
2. Yalnız şapka.
3. Yalnız yağmurluk.
4. Yalnız çizme.
5. Şapka + yağmurluk.
6. Şapka + çizme.
7. Yağmurluk + çizme.
8. Şapka + yağmurluk + çizme.

Şemsiye ayrı ekipmandır, temel olarak bütün kombinasyonlarda bulunabilir. Koruma ve bekleme boostları yeni vücut/kıyafet kombinasyonu gerektirmez; gerekirse ikon veya şemsiye materyal farkıyla anlatılır. Aynı anda birden fazla şapka/çizme modeli üretme. Bot/ek ayakkabı türü eklenmez.

### B. Araçlar

| ID | İstenen varlık | Parça/görünüş kuralı | İlk set |
|---|---|---|---|
| VH01 | Otomobil | Ön/arka/yan/üç çeyrek, dört teker, net burun-kuyruk; markasız | 1 |
| VH02 | Minibüs | Otomobilden ayırt edilen uzun/yüksek siluet; ön/arka/yan/üç çeyrek | 1 |
| VH03 | Motosiklet | İki teker, gidon, koltuk; yan ve üç çeyrek özellikle açık | 1 |
| VH04 | Motosiklet sürücüsü görünümü | Basit kasklı dekoratif sürücü; motorla poz/ölçek uyumlu; oyuncu karakteri değildir | 1, gövde hareketi ilk aşamada şart değil |
| VH05 | Araç renk varyantları | Aynı tür ve ölçü, ayrı gövde materyali | Her tür için 1 ek renk adayı |

Tekerlekler dönecekse ayrı mesh/transform ve merkez pivot isteriz. Motosiklette gövde/tekerlek/sürücü ayrımı korunur; görüntüden tek kaynaşmış mesh çıkarsa sonradan düzenleme gerekir. Açılan araç kapısı, ayrıntılı motor, sürülebilir fizik ve tam iç mekân bu demoda gerekli değildir. Su sıçratma dalgası araç modelinin içine kalıcı geometri olarak gömülmez; oyun ayrı üretir.

### C. Yol, orta yaya yolu ve çevre

| ID | İstenen varlık | Modülerlik kuralı | İlk set |
|---|---|---|---|
| RD01 | Tam sokak kesiti tasarım referansı | Solda araç yolu + ortada 3 yürüme şeridi + sağda araç yolu; arkadan kamera görüşü | 1 tasarım paftası; final tek parça şehir mesh'i değil |
| RD02 | Asfalt düz yol parçası | Tekrarlanabilir, düz yüzey; dokuya koca perspektif çizilmez | 1 modül + doku |
| RD03 | Orta yaya yolu/kaldırım döşemesi | Üç şerit konumu okunur, fiziksel şerit duvarı yok | 1 modül + döşeme varyantı |
| RD04 | Yol–kaldırım sınır taşı/bordür | Kullanıcının tarif ettiği birleşim parçası; düz tekrar modülü | 1 |
| RD05 | Bordür iç/dış köşe ve uç parçası | Çevre birleşimleri için aynı kesit/yükseklik | 1 iç, 1 dış, 1 uç |
| RD06 | Yağmur oluğu/kenar şeridi | Yol-bordür birleşimine oturur; dekoratif | 1 kısa modül |
| RD07 | Izgara/yağmur gideri | Oluk/bordür ailesine aynı ölçüde oturur | 1 |
| RD08 | Kuru/ıslak asfalt, döşeme ve bordür materyalleri | Aynı geometri; tekrar eden yüzeyde dikişsiz doku | Her yüzey ailesi için uyumlu malzeme |
| RD09 | Su birikintisi görünüşü | Aralıklı kısa alan; yolun tamamını kaplayan kalıcı su değil | 2–3 sınır şekli/maske |

Köşe bordürü, oyuna dönüş/kavşak mekaniği eklemek anlamına gelmez. İlk koşu hattı düzdür; sokak virajı ve kavşak ayrı kapsam olmadan çizdirilip zorunlu üretime alınmaz. Ortadaki üç şeritli yürüyüş alanı korunur; karakter araç yolunda koşacak şekilde sahne tasarlatmayalım.

### D. Ev, dükkân ve sokak dekoru

| ID | İstenen varlık | Modülerlik kuralı | İlk set |
|---|---|---|---|
| EN01 | Ev/apartman cephe ailesi | Aynı zemin/kat ölçüsünde farklı renk, pencere ve çatı düzenleri | 2–3 cephe |
| EN02 | Dükkân cephe ailesi | Vitrin/kapı/tabela yuvası; ayrı tente desteklenebilir | 2 cephe |
| EN03 | Kapı/pencere/vitrin modülleri | Cephe yuvalarına takılır; gereksiz tam iç mekân yok | 1 kapı, 1 pencere, 1 vitrin seti |
| EN04 | Tente ve tabela levhası | Metni dokuda sabitlemek yerine mümkünse boş levha + ayrı yazı | 1–2 şekil |
| EN05 | Başlangıç kapısı ve eşik | Ev veya dükkândan yalnız biri; şemsiye açılışına alan bırakır | 1 |
| EN06 | Sokak lambası | Arka plan direği; yaklaşan suyu/arabayı kapatmaz | 1 |
| EN07 | Çöp kutusu / bank / saksı | Aynı stil ve karaktere göre ölçek; koşu alanına zorunlu engel eklemez | Her birinden 1 isteğe bağlı |
| EN08 | Uzak şehir silueti / bulutlu gökyüzü referansı | Hafif arka plan; bütün gökyüzünü yoğun 3D bina ile doldurmak gerekmez | 1 |

Ev/dükkânlar ilk demoda esas olarak cephe ve dekor olabilir. Her pencerenin arkası için oda, ev içi, trafik ışığı, yaya NPC, köprü, metro, seviye haritası ve yeni şehir gerekmiyor.

### E. Para, fan, yağmur ve efektler

| ID | İstenen varlık | Üretim şekli | İlk set |
|---|---|---|---|
| IT01 | Altın | Basit coin mesh'i ve ikon; para dizisi kodla yerleşir | 1 |
| IT02 | Elmas | Devam para birimi için mesh/ikon; koşu içinde yeni elmas toplama mekaniği eklenmez | 1 tasarım |
| IT03 | Portatif fan | Ön ızgara/gövde; görünür pervane ayrı dönebilsin | 1 |
| FX01 | Soldan/sağdan su sıçrama görünüşü | Yön/menzil referansı + parçacık/sprite/mesh efekt; bir kalıcı büyük su heykeli değil | 1 aile |
| FX02 | Düşen yağmur | Küçük damla çizgisi/sprite ve parçacık malzemesi | 1 |
| FX03 | Zemine düşen damla halkası/küçük sıçrama | Şeffaf sprite/flipbook veya basit mesh | 1 |
| FX04 | Kıyafetten damlama | Islaklık seviyesine göre sınırlı parçacık; ayrı kıyafet modeli değil | 1 |
| FX05 | Fan hava/kuruma görünüşü | Hafif rüzgâr çizgisi/parçacık, ıslaklık parametresi azalması | 1 |
| FX06 | Toplama ve şemsiye geri bildirimi | Küçük parıltı/halka; görüşü kapatmayan görsel | 1 ortak aile |

FX çizimleri davranışlı 3D model yerine efekt tasarım referansıdır. Sprite'lar tek başına can/hasar üretmez. Islaklık veya yağmur efekti kontrolü ve araç uyarısını gizlemez.

### F. Arayüzde gerekecek 2D görseller

| ID | İstenen varlık | Kural |
|---|---|---|
| UI01 | Beş boost ikonu | Yağmurluk, çizme, şapka, şemsiye koruması, şemsiye bekleme; birbirinden ayırt edilir |
| UI02 | Altın/elmas/fan ikonu | Oyun içi tasarımlarla aynı dil |
| UI03 | Islaklık/can, hazır/bekleme/yanda şemsiye işaretleri | Yalnız renkle değil şekil/durum göstergesiyle okunur |
| UI04 | Soldaki dört yönlü controller grafikleri | Taban ve hareketli parça ayrı; dokunma davranışı Unity'de |
| UI05 | Soldaki şemsiye barı | Arka kanal, sürüklenen tutamak ve merkez/sol/sağ işaretleri ayrı |
| UI06 | Başla/yeniden dene/devam/duraklat/ses/titreşim/mağaza işaretleri | Tekrarlanabilir sade ikon ailesi; düğme yazıları ayrı metin |
| UI07 | Mağaza ürün/görünüm önizlemeleri | Tercihen gerçek 3D prefabdan sonradan render; ayrı farklı karakter çizimleri değil |
| UI08 | Ana ekran/simge taslakları | İlk oynanış için zorunlu değil; uygulama simgesi teslim aşamasına kadar gerekir |

UI ikonları için 512 px şeffaf PNG başlangıç hedefi; kontrol grafikleri gerektiği kadar büyük olabilir. Sayı, can yüzdesi, stok adedi ve Türkçe düğme metinleri görsele gömülmez; Unity metni olarak değişir. AI'dan bütün menüyü tek resim halinde istemek etkileşimli arayüz sağlamaz.

### G. Unutulmaması gereken animasyon ve sesler

Animasyonlar resim değildir; çizimlerini hareket referansı olarak isteyebiliriz. Aynı rig üzerinde ilk ihtiyaçlar: bekleme, koşu, yana adım, kısa geri adım, ileri düzeltme, kapıdan çıkış/başlangıç, şemsiyeyi açıp tutma, sol/sağ eğilme veya kodla pivot dönüşü, hafif ıslanma tepkisi, kayıp ve fanla toparlanma. Her biri ayrı tam vücut klibi olmak zorunda değil; üst gövde tutuşu ile bacak koşusu birlikte çalışabilmeli. Bütün kıyafetler aynı hareketlerden yararlanır; her kombinasyona ayrı sekiz koşu animasyonu istenmez. Açılış kapalı/açık mesh geçişiyle basitleştirilebilir; gerçek kumaş fiziği şart değildir.

Sesler de ayrıca gerekecek: yağmur döngüsü, adım, motor/otomobil/minibüs geçişi, su sıçrama, şemsiye açılışı, altın, fan ve UI geri bildirimi. Gemini resim üretimi bunların yerine geçmez. Sesler daha sonra aynı lisans/kaynak kaydıyla seçilir; bu belge bir ses aracı kurulumu yapmaz.

## 5. Karakter ve kıyafetlerin tam oturması için teknik kurallar

1. Tek temel gövde, tek ortak iskelet, tek tutarlı referans poz seçilir. İlk öneri rahat A-poz; model/rig üretim aracı T-poz gerektirirse tüm parçalar birlikte ona çevrilir.
2. Yağmurluk ve çizme temel gövdenin **gerçek 3D yüzeyi** üzerinde uyarlanır. Yalnız ayrı çizimleri aynı promptla üretmek geometrik uyumu garanti etmez. Skinned parçalar aynı iskelet ve uyumlu bind pose/skin ağırlıklarına bağlanır.
3. Şapka baş kemiğine bağlanan rijit parça olabilir; yağmurluk vücutla bükülür; çizme ayak/ayak bileği hareketine uyar. Şemsiye tutma noktasına ve eğim pivotuna bağlanır.
4. Çizme takıldığında günlük ayakkabı kapatılır. Yağmurluk altında gerçekten görünmeyen gövde/giysi bölgeleri gerekirse gizlenir; görünen eller, yüz, paça veya yaka yanlışlıkla silinmez. Şapkada saç çakışması uygun saç maskesi/alternatif parça ile çözülür.
5. İlk demo önerisi kapüşon aşağıda tek yağmurluk; şapkayla çakışmayı ve yüz örtülmesini azaltır. Bu görünüş kararı çizim seçimi sırasında değiştirilebilir; oyun kuralı değildir.
6. Ayak tabanı, bel, baş ve el tutuşları aynı ölçek/konumda kalır. Kıyafet seçimi karakter boyunu, collider'ı, hızını veya kamera hedefini kendiliğinden değiştirmez.
7. Prova: sekiz kombinasyonda bekleme/koşu, bacak açılması, geri adım ve şemsiye tutuşu incelenir. Koltuk altı, dirsek, diz, çizme-paça ve şapka-saç kesişimleri özellikle kontrol edilir.

## 6. Islaklığın 0 25 50 75 100 görünüşleri

Her biri için aynı geometrinin materyali değişir. Oyundaki değer sürekli **Wetness01 = W/100** olur; H/C'den türetilen mevcut ıslanma hesabı korunur. Beş çizim bu sürekli geçişin örnek noktalarıdır; beş ayrı can sistemi veya beş mesh değildir.

| Seviye | Referansta istenen görünüş |
|---|---|
| %0 | Normal kuru kumaş, temel renk; damlama yok |
| %25 | Sınırlı ıslak alanlar ve küçük koyulaşma; temel tasarım hâlâ açık |
| %50 | Daha geniş koyu alanlar ve kontrollü yüzey parlaklığı |
| %75 | Belirgin ıslanma, daha birleşik koyu alanlar ve az damlama |
| %100 | Tam ıslak ama okunur renk/siluet; sınırlı damlama; aşırı siyaha dönüş veya şeffaf kıyafet yok |

Günlük kumaş, yağmurluk ve lastik çizme aynı şekilde parlamaz. Ayrı malzemeler aynı Wetness01'i kendi kuru/ıslak hedeflerine uygular; lastik/şemsiye kubbesi kumaş gibi renk değiştirmek zorunda değildir. Sıçramanın yönünü göstermek için gelecekte ayrı maske kullanılabilir; ilk demoda karmaşık bölgesel fizik gerekmez.

Çizim isteği iki paket olabilir:

- **Asgari referans:** günlük karakter ve tam set karakter için beşer görünüş (10 önizleme) + kıyafet başına küçük malzeme örnekleri.
- **Tam kontrol paftası:** sekiz kombinasyon × beş seviye = **40 önizleme**. Bunlar kalite karşılaştırmasıdır; 40 ayrı karakter modeli üretilmez. Önce kuru temel tasarım seçilip sabitlenir, sonra aynı tasarımdan görünüşler istenir.

Yağmurluk/çizme/şapka can kapasitesini artırır; ayrı çizimde daha ıslak görünmek yeni hasar çarpanı oluşturmaz. Fan aynı modelde Wetness01'i kuruya döndürür. Islaklık hızı/denetimi/görüşü bozmaz.

## 7. 3D dosya teslim şartnamesi

Bu bölüm çizim aracına yazılacak sihirli kelimeler değil; **dosyayı veren 3D araç/modelci için kontrol listesidir**. Üretilen dosyada gerçekten karşılandığı incelenir.

- Düzenlenebilir kaynak `.blend` veya aracın kaynak formatı; Unity için `.fbx`; ham üretici çıktısı varsa `.glb` de saklanır. Karakterde rig, skin ağırlıkları ve varsa ayrı animasyon klipleri teslim edilir. STL tek başına animasyon/UV/materyal paketinin yerine geçmez.
- Birimler metreye göre tutarlı; Unity'de 1 birim=1 m çalışma standardına dönüştürülür. Kesin karakter/şerit/araç ölçüleri S03/S08 bloklama çalışmasında sabitlenecek; Gemini'nin rastgele çizdiği oranı oyun ölçüsü diye kilitlemeyelim.
- Unity'de ileri +Z, yukarı +Y yönü hedeflenir. Blender kaynak eksenleri farklı olabilir; export ayarıyla dönüştürülür. Kök ölçek 1,1,1 ve başlangıç dönüşü tutarlı; düzeltme yalnız VisualRoot altında yapılır, fizik kökü rastgele ölçeklenmez.
- Karakter pivotu ayak tabanı merkezinde; araç pivotu sözleşmede belirlenen zemine göre merkezde; teker pivotu aks merkezinde; şemsiye tutuş/eğim noktaları ayrı; sokak uçları ortak modül sınırına oturur.
- Kıyafet/şemsiye/teker/tente gibi değiştirilmesi veya hareket etmesi gereken parçalar ayrıdır. Bir şehir veya tüm karakter+giysiler tek kaynaşmış mesh olarak teslim edilmez.
- UV ve materyal yuvaları düzenli; dokular ayrı dosyalarda. BaseColor, gerekiyorsa Normal ve metal/roughness verileri saklanır; URP'deki smoothness/metallic kanal düzenine dönüştürülür. “PBR” etiketi tek başına Unity uyumu değildir.
- Başlangıç doku hedefi: küçük prop/ikon 512, yaygın varlık 1024, yakın karakter için gerekirse 2048. Bunlar ölçülerek ayarlanır; her nesneye 4K/8K doku istemeyelim. Asfalt/döşeme dokuları dikişsiz tekrar edebilmeli.
- İlk görsel bütçe adayları: karakter+kıyafetler yaklaşık 10–25 bin üçgen toplam; otomobil/minibüs 3–8 bin; motor+sürücü 5–12 bin; küçük dekor 0,2–2 bin. Bunlar motor sınırı veya garanti değil, mobil için başlangıç önerisidir. AI yüksek yoğunluklu mesh verirse siluet/rig bozulmadan sadeleştirilir; eklem bölgelerinde yalnız rastgele decimate yeterli olmayabilir.
- Az materyal, mümkünse ortak doku atlası; tekrarlanan her nesnede ayrı dev materyal zinciri yok. Parlaklık/ıslaklık oyun ışığı altında ayarlanır; çizimdeki yansımayı renk dokusuna kalıcı boyamak yerine malzeme ile üretmek tercih edilir.
- Kaynak URL/araç/üretim tarihi/plan adı, lisans metni veya ekran kaydı ve gerekiyorsa atıf saklanır. Oluşturma promptu ve onaylanan ana referans dosyası kaybolmaz. API anahtarı/hesap şifresi bu dosyalara yazılmaz.

Dosya adları örneği: `CH_Base_A_v01_front.png`, `CL_Raincoat_A_v01.fbx`, `VH_Minibus_A_v01.fbx`, `RD_CurbStraight_A_v01.fbx`. `CH_Base_A_Wet050_preview.png` bir görünüş referansıdır; otomatik yeni mesh anlamına gelmez. Kaynak çizimler `ArtSource/References`, düzenlenebilir kaynak modeller `ArtSource/Models`, Unity'ye alınan seçilmiş dosyalar ilgili `Assets/.../Art` altında tutulabilir. Büyük dosyaları toplu yüklemeden Git LFS gereksinimi kontrol edilir; henüz bu klasörlere varlık eklenmedi.

## 8. Oyunda değiştirilebilir olması için prefab bağlantısı

Ana plandaki 15.1 sözleşmesi uygulanır. Davranış prefabı (Player, Vehicle, StreetSegment vb.) sabit; altındaki **VisualRoot** başka uyumlu görsel prefabı gösterebilir. Collider, hasar tablosu, trafik rezervasyonu, kimlik ve can hesabı görselin içinde kaybolmaz. Model isimlerinden/çocuk sırasından kural çıkarılmaz; referanslar Inspector'dan atanır.

Görünüm, tek koşuluk boost etkisi değildir. Bir yağmurluk görünümü açılması otomatik sınırsız +50 can vermez. Gövde/giysi materyali Wetness01'i alır. Sekiz kombinasyon aynı karakter/rig üzerinde açılıp kapanan parçalarla kurulabilir; kullanılan şapka/çizme modeli değişse bile durum/saat/kayıt mantığı aynı kalır.

Görsel değişiminden sonra kontrol: zemin/pivot/ölçek; collider ile görünüş uyumu; karakter kamera ve şemsiye tutuşu; rig/animasyon; ıslanma; araç dalga çıkış tarafı; segment boşluğu; eski prefab referansları. Görseli değiştirebilmek, bütün ölçüleri kontrol etmeden her modeli takabilmek anlamına gelmez.

## 9. Gemini'ye kopyalanabilecek istekler

### İlk ana tasarım seçimi

```text
Android için özgün, arkadan kameralı, stilize 3D bir yağmurlu şehir koşu oyunu yapıyoruz. Oyuncu iki araç yolunun arasındaki üç şeritli yaya alanında koşuyor; şemsiyesini yana yatırarak sıçrayan sudan korunuyor. Karakter ve trafik siluetleri küçük telefon ekranında okunmalı.

Önce üç farklı özgün ana karakter tasarım önerisini ayrı görseller olarak ver. Normal günlük üst, pantolon ve ayakkabı giyiyor; şapka, yağmurluk, çizme ve şemsiye henüz yok. Basit, hafif yuvarlatılmış stilize formlar; sonradan ek kıyafet takılabilecek temiz oranlar. Bunlar görünüş seçenekleri; henüz bütün paket için farklı karakterler üretme. Tek tasarımı seçtikten sonra aynı karakteri sabitleyeceğiz. Üçüncü taraf oyun karakteri, marka veya logo kullanma.
```

### Onaylanan karakterin referansları

```text
Eklediğim onaylı karakteri referans al. Yüzünü, saçını, gövde oranlarını, normal günlük kıyafetini ve renklerini koru. Yeni karakter tasarlama. Aynı karakterin ön, arka, sol, sağ ve üç çeyrek görünüşlerini ayrı PNG dosyaları olarak hazırla; ayrıca bir karşılaştırma paftası ver.

A-poz, eller gövdeden ayrık, kollar aşağıya doğru yaklaşık 30–45 derece açılı; bacaklar hafif ayrık. Ön/arka/yan görünümler mümkün olduğunca ortografik ve aynı ölçekte olsun. Tam boy, ayaklar kesilmesin; açık gri sade fon, dengeli ışık. Şapka/yağmurluk/çizme/şemsiye ekleme. Yazı/çerçeve/yağmur/efekt olmasın. Mümkünse 2048 px PNG.
```

### Kıyafet paketi

```text
Bu referanstaki tek karakter için bir yağmurluk, bir çift çizme ve bir şapka tasarla. Karakterin beden ölçülerini ve günlük kıyafetini değiştirme. Yağmurluk kapüşonu ilk taslakta aşağıda; şapkayı örtmesin. Çizmeler günlük ayakkabının yerine geçsin, paçaya otursun. Her parçayı ayrı göster; sonra aynı karakter üzerinde 8 kombinasyonun prova görsellerini ver: temel, yalnız şapka, yalnız yağmurluk, yalnız çizme, şapka+yağmurluk, şapka+çizme, yağmurluk+çizme, tam set.

Bunlar 3D modelleme için tasarım referansıdır. Ayrı resimlerin gerçek 3D rig/skin uyumu sağladığını iddia etme. Tam boy, aynı poz/ölçek, sade fon, aynı görsel stil. Önce kuru hallerini üret.
```

### Islaklık referansı

```text
Onayladığım aynı karakter ve aynı kıyafeti hiç değiştirmeden, aynı poz/kamera/ışık altında %0, %25, %50, %75, %100 ıslaklık görünüşlerini oluştur. %0 kuru, %25 küçük koyu alanlar, %50 daha geniş ıslak alan, %75 belirgin ıslanma/az damlama, %100 tam ıslak fakat rengi ve silueti okunur olsun. Kumaş, yağmurluk ve lastik çizme malzeme farkını koru. Kıyafeti şeffaflaştırma, karakterin yüzünü veya bedenini değiştirme.

Önce günlük kıyafetli karakter ve tam set için beşer görünüş ver. Bunlar tek 3D modelin materyalinde uygulanacak referans seviyeleridir; beş farklı karakter veya ayrı iskelet üretme. Tam kombinasyon paftasını daha sonra aynı referanslardan tamamlayacağız.
```

### Tek nesne veya araç çizimi

```text
Eklediğim oyunun onaylı karakter/stil referansıyla uyumlu [NESNE ADI] tasarla. Markasız, özgün, sade stilize 3D oyun varlığı görünüşü. Birincil çıktı: tek nesnenin tamamının göründüğü temiz üç çeyrek açı; açık gri fon; perspektif bozulması, yazı, çerçeve, zemin dekoru, yağmur ve su efekti yok. Ayrı dosyalarda ön/arka/yan görünüşlerini de hazırla; her açı aynı tasarım/ölçü/renk olsun. [HAREKETLİ PARÇALAR] birbirinden ayırt edilsin. Bu bir modelleme referansı; yalnız resim veriyorsan dosyanın rig'li FBX olduğunu söyleme.
```

NESNE örnekleri: açık şemsiye; kapalı aynı şemsiye; otomobil; minibüs; motosiklet; fan. HAREKETLİ PARÇALAR örnekleri: tekerlekler, fan pervanesi, şemsiye çubuğu/kubbesi.

### Sokak görünüşü

```text
Onaylı karakter/stil referansıyla aynı dünyaya ait yağmurlu şehir sokağı tasarla. Sıralama: sol araç yolu, arada 3 şerit konumu okunabilen geniş yaya alanı, sağ araç yolu. İki tarafta ev/dükkân cepheleri. Karakter arkadan görülüyor; araç ve birikinti görüşü açık. Tekrarlanabilir düz yol, döşeme, bordür, oluk ve cephe parçalarının ilişkisini göster. Bordür iç/dış köşe ve uç detayı için ayrı referans görseli ver; ana koşu hattına kavşak/viraj ekleme. Birleşmiş dev bir 3D şehir dosyası yerine sonradan ayrı modüller halinde kurulabilecek tasarım istiyorum.
```

### Gerçek 3D dosya veren araca/modelciye

```text
Bu onaylı görselden [VARLIK ID] için düzenlenebilir bir 3D mesh üret. Yalnız render değil, gerçekten indirilebilir dosya istiyorum. Kaynak dosya ile birlikte FBX veya GLB; UV, materyal ve doku dosyalarını ver. Hareketli/değiştirilebilir parçaları ayrı tut. Metre ölçeği ve tutarlı pivot kullan; Unity'de +Y yukarı, +Z ileri olacak export uyumunu koru. Karakterde ortak rig ve skinning, kıyafette aynı temel rig'e uyum gerekir; sağlamıyorsan açıkça belirt. Yüzey/mesh yoğunluğu mobil oyuna uygun düzenlenebilir olmalı. İndirme planı ve ticari kullanım/atıf koşulunu dosyayla birlikte belirt. Çıktı sınırlamasını karşılamış gibi gösterme.
```

## 10. Hangi sırayla isteyelim ve ne zaman kullanacağız

1. Şimdi: üç ana karakter/stil seçeneği → birini seç → temel kuru karakterin ayrı görünüşleri.
2. Seçimden sonra: üç kıyafet, şemsiye ve sekiz kombinasyon provası; ardından günlük/tam set ıslaklık örnekleri.
3. Paralel çizim hazırlığı olarak: birer araç ve kısa sokak tasarım referansı. Önce tek nesnede 3D dosya/indirme denemesi.
4. S03: gerçek veya basit geçici karakter, sokak ve cepheler kullanılmaya başlar. Görsel prefab bağlantısı burada kurulur.
5. S06/S08/S09: şemsiye, araç ve modüler çevre görselleri ilgili sistemlere bağlanır.
6. S19: seçilmiş final karakter/kıyafet/araç/çevre modelleri ve animasyonlar yerleştirilir; bu, o zamana kadar hiç görsel kullanılmayacak anlamına gelmez.
7. S20: ıslaklık, yağmur, sıçrama, fan ve sesler tamamlanır. S21 arayüz ikonları; S23/S24 denge ve cihaz performansına göre varlık bütçesi düzeltilir.

Kullanıcının görevi isterse tasarım seçeneklerini çizdirmek/seçmek ve dosyaları getirmektir; ayrı Blender/Unity kursu veya elle kod ödevi değildir. Biz gelen ilk küçük paketi inceleyip uygunluğu kanıtladıktan sonra kalanları aynı standarda göre tamamlarız. Bu listeyi bir kerede üretip bütün ücretsiz kotayı tüketmek gerekmez. Sıradaki bağımsız kodlama görevi hâlâ **S02**; bu oturumda ilerletilmedi.
