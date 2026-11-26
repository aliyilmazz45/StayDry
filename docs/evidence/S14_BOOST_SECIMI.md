# S14 — boost seçimi ve başlangıç değerleri

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki görev S15.

Artık oyun hazırlık ekranıyla açılır. Beş boost ayrı seçilir: yağmurluk +50 can, çizme +30 can, şapka +20 can, şemsiye yan koruması %70→%80 ve bekleme süresi %20 kısa. Her türden en fazla bir seçim vardır. Stok0 olan ürün seçilemez; boostsuz koşu ücretsizdir. Stok, seçili etkiler ve başlangıç özeti görünür. Yeni koşuda eski yükleme otomatik işaretlenmez. Görünüm modeli bu seçimlerle değişmez.

**Bu aşamanın sınırı:** her türde3 deneme stoğu vardır. S14 seçim/iptal ve test başlangıcı stok düşürmez. Gerçek giriş ve aktif başlangıçta tek RunId ile atomik tüketim S15'te eklenecek; kalıcı stok S16,mağaza S17'dir. S14 tüketim tamamlandı diye sunulmaz.

## Uygulama

BoostInventory stok verisini, BoostSelection anlık seçimi, immutable RunLoadout koşunun sayısal kopyasını tutar. Başlangıç snapshot'ı RunStarted öncesinde kurulur. Mevcut tek RunHealthController başlangıç kapasitesini; UmbrellaController yan koruma/bekleme azaltmasını reset sırasında okur. Seçimin veya stoğun sonradan değişmesi aktif snapshot'ı değiştirmez. Aynı koşuda health disable/enable bonusu yeniden doldurmaz. Legacy QA başlangıçları snapshot'ı temizleyerek Inspector tuning'ini korur.

RunBoostRoot ve UI/BoostPreparation kaynak prefabları RunLoop'a bağlandı. uGUI kartı safeArea içine ölçeklenir, overlay oyun kontrollerini bloke eder. Hazırlık sırasında dünya Ready/Paused'dır; mesafe,tehlike,yağmur ve altın ilerlemez. Mevcut HUD yeniden koş düğmesi ve PC köprüsü hazırlığa yönlendirildi. İptal eski koşu kimliği/canı ile geri döner; yeni koşu gerçekten başlatılana kadar seçili etkiler uygulanmaz. Space menünün arkasındaki dünyayı açamaz. Global Enter menüde bastırılarak standart odaklı düğme Submit davranışı korunur.

## Doğrulama

-11 yeni saf test önce11 RED sonra11 GREEN; testlerden biri32 yükleme kombinasyonunun tamamını karşılaştırır.6 runtime test önce6 RED sonra6 GREEN. Space/menü regresyonu da RED→GREEN. Son tam takım263EditMode+66PlayMode,önceki252+59dahil,0başarısız.
- Gerçek RunLoop ve gerçek Button pointer handler'ları: stok0 seçim/başlangıç reddi,stok sonradan0olunca seçimi kaldırabilme,tam set200can/%80koruma,çift başlangıç reddi,nocharge,iptalleaynıRun,health180'de reenablingile200'e geri dolmama,sonraki boostsuz100can ve otomatik reseçim olmaması geçti. Karakter görseli aynı nesne kaldı. Hazırlıkta20sn ortak adım0aktif saat/0altın verdi.
- Gerçek üretilen ilk minibüs/uzak şerit ve sağ alt bar: tam sette2sıçrama+3yağmur=5ham kayıp,H200→195. Beş saniye yan açıklık30ham yağmur,H200→170;zorunlu üst dönüş ve3,6sn cooldown doğrulandı. Tutuş limiti5sn ve şerit hızı değişmedi.
-540×960,360×800,320×960,960×540 PC oranlarında kart/metinler safeArea içinde sığdı;en küçük etkin font sırasıyla18/12,32/10,85/12,9px. Menü oyunun bar/swipe raycast'ini engeller; kapanınca mevcut iki pointer/tekgesture/tekşerit/staledrag/ilerigeriret kontrolleri tekrar geçti. `BoostPreparation.png` tam seçim önizlemesini gösterir; arkadaki mevcut koşu100can iken sonraki başlangıç özeti200 olabilir,bu seçim henüz uygulanmadığı içindir.
- Önceki native uzun koşu tekrar:24.000×.05s/1200aktif sn/5253,75m/20origin/210altın/ençok7coin/125tamamlanan hizalıolay/141su/6525sakinörnek.126trafik planı S13ile birebir aynı. Bu kusursuz bot/sabit ortak adım kanıtıdır;20dakika duvarsaati,FPS veya insan denge verisi değildir.
-918dosya meta/script0hata/uyarı,missingScript0;tekboost/clock/health/traffic/director/coin,source/sahne/UIveklavyebağları doğru. Final console1469sonrası yenierror/warn0 ve anlık0/0; REDiskeletlerinin3kullanılmayanalan/olayuyarısı finalde çözüldü. Eski21error/28warn geçmişi silinmedi.
-Bağımsız inceleme P2Spacekorumasını ve Enter düzeltmesini tekrar okudu,açık önemli bulgu0. Bir ekran probe'u overlay'ın açıldığı aynı karede raycast beklediği için başarısız oldu; ayrı açılış/render karesinden sonra dört oran tekrar geçti. Tanı dosyasında doğru sıra PreparationOverlay→UmbrellaBar→SwipeArea görüldü. İlk script yenilemesinde odaksız editör bağlantısı gelmedi; Unity penceresi öne alındı ve final sonuçlar gerçek editörden okundu. Bunlar başarı sayılmadan düzeltildi.

## Devam

RunLoop kayıtlı/Play durmuş,540×960;autoTick/backgroundkapalı. Commit/push yok. S15 giriş/tek tüketim,S16kayıt,S18gerçekdevam,telefon/Android/release ve S19/S20finalsanat açıktır. Sonraki S15: kapıdan çıkış/şemsiye açılışı/kontrol devri ve gerçek aktif başlangıçta seçili stokların tek işlemle düşmesi.
