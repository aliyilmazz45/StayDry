# S17 — stok ve görünüm mağazası

23 Kasım 2026 · PC tamamlandı · Sonraki S18: elmasla fan üzerinden devam.

## Oyuncu akışı

Hazırlık ekranındaki **Mağaza** düğmesi iki sekmeli mağazayı açar. **Tek koşuluk stok** bölümünde adet, fiyat ve mevcut stok görünür. Ürüne basınca toplam fiyatı ve etkisini gösteren ayrı satın alma penceresi açılır. Vazgeçmek veya hazırlığa dönmek para harcamaz. Başla alışveriş yapmaz; alınan stok ayrıca hazırlıkta Kullan ile seçilir.

| Ürün | Adet | Altın | Etki |
|---|---:|---:|---|
| Yağmurluk | 1 | 25 | Seçildiği koşuda +50 başlangıç canı |
| Çizme | 1 | 15 | Seçildiği koşuda +30 başlangıç canı |
| Şapka | 1 | 10 | Seçildiği koşuda +20 başlangıç canı |
| Yan koruma | 1 | 20 | Seçildiği koşuda %80 yan koruma |
| Kısa bekleme | 1 | 20 | Seçildiği koşuda %20 kısa bekleme |
| Sarı-beyaz şemsiye | Kalıcı | 60 | Yalnız görünüm; can/koruma aynı |

Stok fiyatları ana plandaki ilk çalışma değerleridir. Alternatif görünümün 60 altın fiyatı bu adımda seçilen test değeridir; insan ekonomi onayı değildir. **Kalıcı görünüm** bölümünde satın alma yalnız kilidi açar; Seç ile kullanılır. Ücretsiz kırmızı görünüm tekrar seçilebilir. Sende olan görünüm yeniden ücretlendirilmez. Mevcut UM01/UM02 _Alt açık/kapalı şemsiye prefablari kullanıldı; yeni sanat üretilmedi. Kayıt kimliği opak `mint_umbrella` olarak sabit; gerçek model sarı-beyaz görüldüğü için ekran adı buna göre düzeltildi.

Yetersiz altın pencerede açıkça belirtilir ve satın alma düğmesi pasiftir. Sıfır stok ve sıfır altınla boostsuz koşu ücretsiz başlar. Elmas satışı, gerçek ödeme, reklam veya yeni para birimi yoktur.

## Kayıt ve oyunla bağlantı

ShopCatalog ürün tanımlarını, RunShopController teklif/sekme/geri akışını, RunShopView mevcut uGUI sunumunu yönetir. İşlemin tek kalıcı sahibi ProfileStore'dur. Başarılı satın alma tek yazımda altını düşürür, stok veya görünüm kilidini verir ve lastPurchase numarasını ilerletir. Sonra PlayerProfileController runtime stoğunu kayıttan eşitler; bu eşitlemenin olayı ikinci kayıt veya eski stok iadesi yapmaz. Mevcut RunCoinWallet koşu altını ayrı kalır.

Tek teklif tek işlem numarasına sahiptir. Çift onay ve bildirim içinden tekrar onay ikinci harcamayı yapmaz. Yeni alışveriş için yeniden ürün seçip yeni teklifi onaylamak gerekir. İptal edilmiş teklif numarası aynı komponentte yeniden kullanılmaz: lastIssued ve kalıcı lastPurchase maksimumundan sonraki numara verilir. Cancel→başka ürün→eski onay regresyonu önce RED, düzeltmeden sonra GREEN oldu. Komponent kapatılınca bekleyen teklif geçersizdir. Kalıcı başlangıç/satın alma tekrar korumaları S16 ile ortak sınırlı defteri kullanır.

Kayıt yazma hatası enjekte edildiğinde para, stok, görünüm ve işlem numarası değişmedi; açık teklif açık tekrar denemeye izin verdi. Gerçek dosya kaydetme/yükleme native kontrolde sınandı; diskin fiziksel olarak doldurulduğu iddia edilmez. Yerel kayıt gerçek para güvenliği değildir; önceki checkpoint yedeğinin sınırları S16 raporundaki gibidir.

Mağaza yalnız hazırlık açıkken Ready/Lost/Results veya duraklatılmış Running'de kullanılabilir. Entering, Running ve duraklatılmış Fan ticareti reddeder. Shop açıkken klavye veya gizli Başla, seçim/iptal yolu koşuyu başlatamaz. Mağazadan dönüş aynı hazırlık seçimini ve duraklatılmış koşu kimliğini korur; aktif saat artmaz. Alışveriş geçmişi tehlike RNG'sine verilmez.

## Görünümün değiştirilebilirliği

UmbrellaAppearanceView yalnız açık ve kapalı şemsiyenin mevcut VisualSlot içeriğini değiştirir. TiltPivot, UmbrellaPivot, VisualRoot, fizik, can/koruma ve kimlikler sabit kalır. Aynı görünüm altın veya ayar bildirimi geldikçe yeniden üretilmez. Seçim, yeniden açılış ve dış model swap sonrası doğru sunum tekrar uygulanır. Daha sonra modeller değiştirildiğinde UmbrellaAppearanceRoot üzerindeki defaultOpen/defaultClosed/mintOpen/mintClosed varlık referansları güncellenir; çalışma anı model adına/çocuk sırasına bakmaz. Karakter/araç/sokak görsellerinin önceki VisualRoot sözleşmeleri korunur. Final sanat ve tutuş kalitesi S19/S20 kapsamındadır.

RunShopRoot.prefab, UI/Shop.prefab ve UmbrellaAppearanceRoot.prefab kaynakları RunLoop'a bağlandı. Hazırlık kaynak prefabında Mağaza düğmesi ve doğru OpenShop olayı kalıcıdır. Mağaza Canvas70, hazırlık60, giriş50 sırasındadır; satın alma modalı alttaki ürünleri ve oyun kontrolünü engeller.

## Doğrulama

- Son **300 EditMode + 90 PlayMode** testi başarılı; önceki 295+78 dahil. Yeni veri işlemlerinde 3 RED, mağaza akışında 8 RED, görünümde 2 RED ve eski teklif tekrarında 1 RED kaydı korunuyor. Son etiket değişikliği sonrası da tam takım tekrar geçti. Tek bağımsız salt okunur incelemede kritik/önemli bulgu yoktu.
- Gerçek kaydedilmiş RunLoop'ta izole QA hesabına 200 test altını verildi. Beş stok90 + görünüm60 = kalan50. Çift onay/iptal/eski teklif reddedildi. Her stok3→4 oldu; önceden seçili yağmurluk+şapka korunarak gerçek girişte yalnız bu ikisi4→3 düştü. Son stok [3,4,3,4,4], can170, yan koruma%70: görünüm bonus vermedi.
- Ayrı Play oturumunda gerçek dosyadan 50 altın,3elmas,[3,4,3,4,4] stok ve seçili alternatif açık/kapalı model yüklendi. Koşu yeni Ready durumundaydı; eski alışveriş tekrar harcatmadı. Varsayılan ve sahip olunan görünüm arasında geçiş ücretsizdi. QA dizinleri `S17/native-profile` ve `native-zero-profile`; üretim bakiyesine test altını aktarılmadı, final sahne override'ı boş.
- Ayrı 0altın/0stok profili: şapka işlemi reddedildi, buton pasif, bakiye/stok/sonişlem0 kaldı. İptal ve geri dönüşten sonra boostsuz giriş başarıyla Running'e geçti. Native prova sonucu Paused'a alınıp kaydedildi.
- 540×960,360×800,320×960,960×540 ekranlarda stok/görünüm/modal metinleri ve safeArea, ürün/onay raycast'i, alttaki ürünlerin engellenmesi geçti. Ardından sağ alt bar/iki pointer/gesture başına tek komşu şerit kontrolleri geçti. İlk aynı-kare QA probu render derinliği hazır olmadan kontrol etmişti; ayrı gerçek render kareleriyle düzeltildi, oyun kodu değiştirilmedi. QA_LAYOUT_NOTE.md ve probe-raycast2.json ayrıntıyı kaydeder.
- Uzun kontrol: 24.000×.05sn ortak adım,1200 aktif saniye,5253.75m,20origin,162plan/161tamamlanan olay,179su ve210altın. Tehlike olayları S16 ile birebir aynı. Oluşturulan yol50/çevre18/su10/araç4/dalga2 sınırlı kaldı. Bu hızlandırılmış PC kontrolüdür; cihaz FPS ölçümü değildir.
- 968 meta/kaynak dosyasında hata/uyarı0; missing script0. Tek shop/appearance/session/boost/health/coin/traffic/director, kaynak/sahne referansları bağlı. Kayıtlı sahnede runtime pool çocukları0, QA override yok; swipe-only/sağbar/1can-sn yağmur/s15-denser-v1/74FOV korunuyor. Yeni console hata/uyarı0, geçmiş temizlenmedi. Play durmuş,540×960,autoTick/background kapalı,commit/push yok.

Kanıt: `S17/VERIFICATION_SUMMARY.json`, `edit-final.json`, `play-final.json`, `native-shop.json`, `cold-load-final.json`, `zero-balance.json`, `zero-free-run.json`, `long-run.json`, dört `layout-*` evresi ve `controls-*`, `scene-final.json`, `meta.json`, `console-final.json`, `REVIEW.md`. Görseller: ShopStocks.png,ShopAppearances.png,InsufficientGold.png,MintInGame.png (dosya adı teknik kayıt; görüntü sarı-beyazdır).

Telefon/Android/release/FPS, insan ekonomi/denge onayı ve final sanat açık. S17 PC tamamlandı; sonraki görev **S18: bir elmasla tek devam, fan ve güvenli dönüş**. S18 fan oynanışı bu adımda eklenmedi.
