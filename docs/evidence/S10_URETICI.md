# S10 — güvenli karşılaşma üreticisi (PC)

22 Kasım 2026. S10 mevcut RunLoop'a uygulandı. Unity6000.3.28f1/URP17.3.0 ve geçici modeller korundu; yeni paket/servis yok. S10 öncesi sahne S10/before altında. Commit/push yapılmadı.

## Nasıl karar veriyor?

EncounterDirector kendi seed'li sayı akışını kullanır; UnityEngine.Random veya görsel değişiklikleri tehlike dizisini etkilemez. İlk iki kabul edilmiş karşılaşma ters taraflardan tek motordur; ilk dalga6s'den önce gelmez. Sonra REFERANS_ANALIZI bölüm5'teki0–15/15–45/45–90/90–180/180+ saniye ağırlıkları uygulanır. Hızlar hâlâ S08'in sabit14/12/10m/s araç ve3m/s oyuncu değerleridir; S11 rampası değildir.

Her seçim en çok12 aday dener. Aynı tam desen en çok2 kez, aynı kaynak tarafı en çok3 olay art arda gelir. Motor çifti her iki tarafın geçmişine işler; geçmişi sıfırlamaz. Son3 olayın en çok1'i minibüstür ve ilk minibüs45s'den önce gelemez. Kabul edilmeyen adaydan sonra zorla araç oluşturulmaz; kısa sakin alternatif bırakılır. Yol rezervasyonu veya havuz/yüklenmiş zemin uygun değilse açık red nedeni kaydedilir, kuyruk veya geçmiş olayları topluca oluşturma yoktur.

Sakin pencereler10–12sn sürer; başlangıçlar arası35–45sn'dir. Hem aracın bitişi hem son su dalgasının son anı bir sonraki pencerenin önünde olmalıdır. Seçici bu sınırı geçen olayı reddeder. Pencere sırasında yeni karşılaşma yoktur. S12 henüz kurulmadığından bu boş zaman şu an can yenilemez; kuruma için uygun boşluğu sağlar.

Can, envanter, boost, harcama veya gerçek şemsiye beklemesi seçiciye verilmez. Varsayımsal boostsuz makul savunmayı doğrular. Son3 desen ve son64 karar dışında büyüyen runtime geçmişi yoktur. Kararlar runId, seed, configVersion, aktif zaman, desen/olay index'i, hedef su zamanı/z ve deneme/red nedeni taşır. Ödül/görsel RNG'leri S13 ve sonraki işlerde bu tehlike akışından ayrı kurulmalıdır.

## Uyarı ve rota denetimi

EncounterSafety en kötü iki komşu şerit geçişi(.56s),.35s algı ve.15s payı kullanır; toplam1.06s'dir. Tüm sürekli yanal başlangıçlar bu üst sınırla kapsanır. Boyuna offset aralığında en öndeki+1m konum ve maksimum6.5m/s ileri hız uyarı mesafesinin en kötü durumudur; daha gerideki[-1.5,+1] başlangıçlar daha az uyarı vermez. Araç hızıyla bağıl yaklaşma ve2m mesafe payı ayrıca denetlenir. En az2.2s hazırlık zorunludur; mevcut üretim nominal4s suya giriş hazırlığı kullanır.

Tek motor/otomobil için uzak şerit, motor çifti için orta şerit makul sıfır sıçrama rotasıdır. Minibüste uzak şerit ham10 üst sınırı taşır; sıfır hasar varsayılmaz. Temel.5s yan koruma ve sonraki ortak bekleme için önceki dalganın en geç temasından en az2s boşluk doğrulanır. Minibüs bütçesi10*.30+6*.5=6 can olarak gelecekteki S12 yağmur maliyetini de hesaba katan öneridir. Bu, şu an6 hasar uygulandığı anlamına gelmez: mevcut doğru zamanlı/konumlu kaçış sıçramayı tamamen de önleyebilir ve yağmur henüz yoktur. Algı süreleri/okunabilirlik sayıları telefon ve insan oynanışıyla ayarlanacak ilk adaylardır.

Uzak araç HUD'ın arkasında kalabileceği için tek uyarı kanıtı araç mesh'inin frustum içinde oluşu değildir. EncounterWarning.prefab sağdaki boş HUD alanında taraf, araç türü ve suya giriş geri sayımını sunar. İki gerçek kontrol solda kalır. Kart/yazı raycast almaz; dokunmayı sahiplenmez. SafeArea/geometri/font boyutu, görünür yazı ve üst CanvasGroup şeffaflığı denetlenir. Uyarı sunulamıyorsa yeni trafik oluşturulmaz.

Aktif uyarı kaybolursa RunSessionController.BeforeAdvance ortak saati ilerletmeden duraklatır; hareket/trafik/temas aralığı atlanmaz. Yeniden görünür olup devam edildiğinde aynı geçiş kalan süresini işler. Bu kullanılabilirlik koruması ikinci oyun saati değildir.

## Su, sahne ve değiştirilebilir modeller

S09'un sabit36m su aralığı3m/s oyuncuda12s aralık dayatıyordu; S10'un5–8s hedef ritmiyle eşleşmiyordu. EncounterDirectorController artık planlanan anda oyuncunun mevcut baseline hızına göre4s sonraki mutlak z'de suyu aynı Puddle havuzundan açıkça hazırlar. Yalnız kaynak yol tarafları ıslanır. Eski aralıklı yerleşim üretim modunda kapanır; kapalı üreticili S09 test modu korunur. Geçmiş su arka pencereyi geçince ve dalgası bitince havuza döner; yeni kullanım yeni mantıksal kimlik alır.

Tek TrafficController hâlâ rezervasyon/spawn/geçiş sahibidir; tek SplashWorld temas/hasar çözüm sahibidir. Yeni üretici bunları çağırır, alternatif fizik/hasar döngüsü oluşturmaz. Mantıksal z origin'den bağımsızdır. Renderer ve model isimlerine bağımlılık eklenmedi; VisualRoot/VisualSlot ve sabit collider/segment uçları korunur.

RunLoop'ta EncounterDirector.prefab ve EncounterWarning.prefab bağlıdır; eski TrafficSequencePreview component'i kapatıldı. Yeni kaynakla aynı anda ikinci sonlu istek kaynağı çalışmaz. Sahne/source Inspector bağları, tek saat/tek trafik/tek üretici, eksik script0, seed20261122 ve kayıtlı dünyada0runtime pooled child doğrulandı.

## Doğrulama ve bulgular

- 19 yeni saf testte başlangıç17fail/2pass RED, sonra tamamı GREEN. Birden çok seed'de binlerce olay; tüm7 desen, tekrar/minibüs sınırları, pencere sınırları/cadence, evre ağırlıkları, maksimum hız/offset mesafesi, makul savunma ve geç karede geçmişi topluca oluşturmama kontrol edildi.
- İlk4 entegrasyon testi RED→GREEN. Ek2 görünürlük testi şeffaf üst grup üzerinden trafik üretilmesini ve guard'ın geç çalışmasını yakaladı; şeffaflık/yazı kontrolü ve tüketicilerden önce guard eklendi.
- Bağımsız salt okunur inceleme1P2 buldu: post-clock guard duraklatırken aktif süre ilerlemiş kalıyordu. Yeni10sn gecikme regresyonu6.45beklerken16.45gerçek ile RED oldu. BeforeAdvance düzeltmesiyle saat ve fizik aynı anda donar; görünürlük geri geldiğinde aynı araç dalgasını üretir. Reviewer düzeltmeyi tekrar okuyup bulguyu kapattı; açık önemli bulgu yok.
- Son tam küme202 EditMode +42 PlayMode başarılı. Önceki183+35 regresyonun tamamı dahil. Derleme0hata/uyarı;858dosyada meta/script0hata/uyarı. Test sonuçları ham JSON olarak S10 klasöründe.
- Gerçek Play kareleri447→458 ilerledi. Son kodla24.000x.05s ortak saat adımı:1200aktif saniye/3600m/14origin kaydırması. Seed20261122'de126karşılaşma,141üretilmiş dalga; ilk ikisi solmotor/sağmotor. Tüm7 desen gözlendi. Su üretimi ile planlanan zaman farkı0. Son kabul edilmiş geçişler henüz tamamlanmadan ölçüm bittiğinden toplam kabul ile dalga sayısı birebir eşit olmak zorunda değildir.
- 6525ayrı adım(326.25aktif saniye) sakin pencere içinde kontrol edildi; araç0/dalga0 ihlali yok.240zemin raycast'i geçti. Aktif en çok5puddle/2pass; oluşturulan50yol/18çevre/10puddle/4araç/2dalga kaldı. Karar geçmişi64/desen geçmişi3/runtime tarihsel trafik token0; nesne sayıları büyümedi.
- Aynı seed yeni koşuda tüm126 olayın desen/z/spawn/dalga/quiet zamanlarıyla birebir tekrarlandı. Seed42 farklı bir diziyle126 olay ve6449sakin örneği verdi. Hız/hasar hilesi veya can kapatma kullanılmadı; QA botu mevcut girdi sahiplerinden uygun şerit ve kısa şemsiye müdahalesi verdi. İki uzun kontrolde H100 kaldı. Bu belirli ideal rota denetimidir; insan oynanışı veya sonsuz hayatta kalma garantisi değildir.
- Ayrı nötr/korumasız gerçek sahne akışında minibüs H100→80 yaptı; sonraki üretilmiş sağ otomobil H80→70 ile tek10ham/uygulanmış hasar verdi. Uyarı ekran görüntüsü bu gerçek otomobilin suya girişinden3s önce alınmıştır. Böylece uzun QA botunun H100 sonucu hasarın kapatılmasına bağlı değildir.
- 540x960/360x800/320x960/960x540 gerçek Canvas geometrisinde uyarı SafeArea içinde, metin sığar, fiziksel font13.4–18px ve raycast almıyor. Soldaki hareket/bar ayrı/sol/safeArea içinde ve doğru gerçek Canvas raycast hedefindedir. Telefon notch/ergonomi/çoklu parmak donanım testi değildir.540x960'a dönüldü.
- Finalconsole cursor961→966 yeni error/warning0; geçmiş test/AI Assistant kayıtları silinmedi. Play açılışında domain reload aralığındaki kısa EDITOR_NOT_RUNNING araç cevabı başarı sayılmadı; hazır editör ve ilerleyen kareler tekrar doğrulandı. RunLoop kaydedilmiş/açık, Play durmuş; auto-tick/background override kapalı.

Makine özeti: S10/VERIFICATION_SUMMARY.json. Görüntü: S10/EncounterWarning.png. Uygulama araçları tools/unity/BuildS10Director.cs, VerifyS10Run.cs, S10Shot.cs, VerifyS10Layout.cs ve VerifyS10Scene.cs.

## Sıradaki iş ve sınırlar

S10 PC DONE; sonraki S11 koşu/araç hız rampası ve sabit üst sınırdır. EncounterPlan şu an4s boyunca sabit mevcut hız varsayar; S11 ivme/gelecek baseline hesabını, analitik geçiş sürelerini, uyarı mesafesini ve quiet tahminini birlikte güncellemelidir. Hasar/menzil/boost kuralları sessizce değiştirilmemelidir.

Uzun QA küçük sabit adımlarla gerçek saat tüketicileri/CharacterController/zemini yürütür;20dakika duvar saati veya telefon performansı ölçümü değildir. Gerçek yağmur/kuruma S12, altın S13, stok S14, fan S18 ve final sanat S19/S20 henüz tamamlanmadı. S01/S24 Android/telefon/release build, S23 kapsamlı denge ve gerçek okunabilirlik kontrolleri açık kalır.
