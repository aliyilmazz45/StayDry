# S13 — altın toplama ve koşu cüzdanı

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki S14 boost seçimi.

Altınlar artık koşuda toplanıyor; HUD ve kayıp/sonuç ekranı koşu bakiyesini gösteriyor. Mesafe skoru ayrı kalır. Her altın1 birim kazandırır. İlk güvenli2–4,7 aktif saniyede7 altın, sonraki sakin pencerelerde başlangıçtan1,5–4,2 saniye sonra7 altın yerleşir. Tek şeritli çizgi, iki şerit geçişi için pay bırakır; aktif suya girmeyi gerektirmez. Bu ilk ayardır; nihai ekonomi S23 ölçümüyle değerlendirilir. Kalıcı kayıt S16,stok S14–S15,mağaza/harcama sonraki görevlerdir.

## Uygulama

`RunCoinWallet` koşu kimliği+artan dizi kimliği+0..6 slot ile tek kazanım sağlar. Mevcut dizinin7 bitlik defteri ve son dizi kimliği tutulur; eski dizi/koşu ve tekrar çağrı reddedilir. Bellek koşu süresiyle büyümez. Aynı koşuda disable/reenable bakiyeyi korur; yeni koşu sıfırlar. Fan ve duraklama altın üretmez, mevcut bakiye korunur.

`CoinSequence` şeridi ayrı73191seed/hash ile seçer. Tehlike RNG'sini/UnityRandom'ı tüketmez, Director.IsQuiet mutasyonunu çağırmaz; yalnız mevcut QuietStart/QuietEnd değerlerini okur. Altın konumu aynı oyuncu hız integralinden hesaplanır. Gerçek süpürülmüş x/z teması tünellemeyi önler; origin kayması mutlak konumu değiştirmez. Toplama CompletedStep'te sağlık çözümünden sonra yalnız Running durumunda yapılır. O karede kayıp oluşmuşsa yeni kredi yoktur. Önceden görünmeyen altın ilk yaratıldığı karede geçmiş hareketle toplanmaz; atlanmış geçmiş slotlar yeniden üretilmez.

Yeni CoinPickup davranış kökü ve VisualSlot/VisualRoot, mevcut IT01_Coin sanatını kullanır. Görsel değiştirmek mantıksal kimliği/teması değiştirmez. RunCoinRoot mevcut saat/oyuncu/üreticiye bağlıdır. Havuz kapak14, bu koşuda en çok7 nesne oluşturuldu. Pose etkinleştirmeden önce atanır. Kaynak HealthHud prefabına raycast almayan ALTIN satırı eklendi; sonuç gövdesi üçüncü satır için86px yüksekliğe açıldı. Swipe/sağ alt bar/diğer HUD ve mevcut modeller korundu.

## Kanıt

-12 yeni saf test önce12 RED sonra12 GREEN.5 ilk runtime test önce5 RED sonra5 GREEN. Geç açılış için ek regresyon da RED→GREEN; son tam takım252EditMode+59PlayMode,önceki240+53dahil,0başarısız.
- Gerçek RunLoop:7 altın/tek kazanım; duble kimlik reddi; ALTIN7; kayıp/sonuçta7; aynı koşuda kapatma/açma ve pause bakiyeyi korur; kaçırılmış yeniRun resetler. Görsel swap aynı davranış kökü/kimliği korudu. `native-final.json` ve `CoinsInRun.png` (3toplanmış/4aktif) kanıttır.
-24.000×.05s ortak adım/1200aktif sn/5253,75m/20origin:210 altın,210 gerçek kredi,aktif/oluşturulan altın en çok7,bitmask127. Kredi anları ilk güvenli giriş veya gerçekten0araç/0dalgalı sakin aralık içinde kaldı. Bu1200s sanal aktif zamanlı kusursuz bot verisidir; insan kazancı veya20dakika duvarsaati/FPS ölçümü değildir.
-126 trafik planı S12ile birebir aynı; tamamlanan125olay/141benzersizsu,6525boşsakinörnek,240zemin kontrolü ve önceki havuz sınırları korundu.208ayrık şerit isteği,20minibüs teması,60yağmur/120kuruma veH100; altın uğruna zorunlu ek hasar oluşmadı.
-540×960,360×800,320×960,960×540 PC oranlarında ALTIN/sonuç metni safeArea içinde ve sığıyor; yeni satır raycast almıyor. Mevcut swipe/sağbar ayrı811/812pointer,tekgesture/tekşerit,staledrag/ilerigeri reddi tekrar geçti. Sonuç3satırın tercih yüksekliği71px,alan86px. `CoinsInResults.png` gerçek0can/%100ıslak ve210altın gösterir; görüntü için kayıp sağlık yazıcısından QAhasarıyla tetiklendi, botun doğal kaybı değildir.
-899dosya meta/script0hata/uyarı,missingScript0; tekcoin/clock/health/traffic/director,source/sahne/UIbağları doğru. Sahne kayıtlı,çocukruntimepool0. Son consolecursor1374sonrası yenierror/warn0,anlıkconsole0/0; REDiskeletindeki iki kullanılmayanalan/olay derleyici uyarısı finalde çözüldü,eski21error/25warn geçmişi silinmedi.
-Bağımsız incelemenin P2geçaçılış hesabı düzeltildi ve tekrar okundu; açık önemli bulgu0. Bir UIprobe kayıp overlay'ı açıkken bar raycast'i bekledi ve başarısız oldu; QAbaşlangıcı yeniRun'a alınarak dört oranda tekrar geçti. Bu hata başarılı test gibi sayılmadı. Bazı domainreload çağrıları geçici bağlantıyok/running döndü; final tamamlanmış sonuçlar okundu.

## Devam

RunLoop kayıtlı/Play durmuş,540×960;autoTick/backgroundkapalı. Commit/push yok. Telefon/Android/release ve S19/S20finalsanat açık. Bellekteki koşu bakiyesi uygulama kapanınca henüz kaydedilmez; S16bunu uygulayacak. Sonraki S14: beş boost türü,seçim,stok0 ve100–200başlangıç kapasitesi; seçim sırasında tüketim yapılmayacak.
