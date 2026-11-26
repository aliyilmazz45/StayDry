# S17 mağaza uygulama planı

> Uygulama: superpowers:executing-plans, TDD; sonunda tek yeni bağlamlı salt okunur inceleme. Kullanıcı rutin kararlar için tekrar onay istemiyor; PROJE_PLANI.md S17 bağlayıcıdır.

**Amaç:** altınla beş tek koşuluk boost stoğu ve bir kalıcı alternatif şemsiye görünümü edinmek; ayrı satınalma/seçme, bakiye-ret, tekrarret, geri dönüş ve kalıcı kayıt.
**Mimari:** ShopCatalog sabit immutable ürün verisi; RunShopController yalnız hazırlık açıkken ticaret; ProfileStore atomik altın+ürün+işlemnumarası, ProfileController runtime stoklarını ve bildirimi tek sonuçtan eşitler. ShopView mevcut uGUI ile ayrı overlay; AppearanceView mevcut açık/kapalı VisualSlot altında prefab değiştirir.
**Teknoloji:** mevcut Unity6000.3.28f1/URP17.3/InputSystem1.20.1/uGUI2.0/Pipeline1.0.1; yeni paket yok.
**Şartname:** PROJE_PLANI.md §11/S17, AGENTS.md S16, docs/evidence/S16_KALICI_KAYIT.md.

## Kararlar ve sınırlar

- Kullanıcı tercihleri zaten belirli; sıradaki görevi uygulama yetkisi var. Plan/görev kapsamı için yeniden soru veya tasarım onayı yok. Mevcut çalışma dizini korunur: büyük yerel S02–S16 değişiklikleri taşınmaz,commit/push yok.
- Beş stok ürünü adet1: yağmurluk25,çizme15,şapka10,şemsiye koruma20,bekleme20altın. Altın kaynağı mevcut kalıcı birikim; gerçek ödeme/elmas satışı/bedava para eklenmez.
- Kalıcı ürün mint_umbrella (ekran adı Sarı-beyaz şemsiye): mevcut AlternateColours/UM01_UmbrellaOpen_Alt ve UM02_UmbrellaClosed_Alt kaynakları. Deneme fiyatı60altın benim çalışma kararımdır,nihai ekonomi değildir; default kırmızı ücretsiz ve yeniden seçilebilir. Satın alma kilidi açar; Seç görünümü uygular. Stats/snapshot değişmez.
- Hazırlık kartındaki Mağaza düğmesi mağazayı açar. İki sekme: Stok/Görünüm. Satır seçimi açık fiyat/adet/etkiyle bir teklif gösterir; ayrı satınalma onayı tek op numarasını tüketir. Çift onay/yeniden çağrı ikinci kez harcamaz; yeni alışveriş yeni açık teklif ister. Vazgeç/Geri hiçbir şey harcamaz; hazırlık seçimi ve duraklatılmış aynı koşu korunur.
- Mağaza açıkken Başla/klavye arkadan koşu başlatamaz. Running/Entering/Fan'da ticaret yok. Shop aktif saat sahibi değildir. Altın/hp/boost ile tehlike RNG'si değişmez.
- Kalıcı işlemler önce diske yazılır. Disk hatasında altın/stok/unlock/sonişlem değişmez; hata görünür. Runtime stok ve profil bildirimi başarılı tek işlemden sonra; ara eşitleme veya eski bildirim stok iade etmez.
- AppearanceView yalnız open/closed VisualSlot.Replace yapar; TiltPivot/UmbrellaPivot/body/collider/hitbox/ID değişmez. Aynı görünüm profil altın bildirimiyle yeniden üretilmez; yeni model/slot swap veya reload görünümü yeniden uygular. Final sanat S19/S20'de kalır.
- S16 şema1 korunur; mevcut lastPurchase iki ürün türünde ortak monoton defter. Yerel JSON gerçek para güvenliği değildir. Satınalmada app kapanışı/backup sınırlaması S16 ile aynıdır.

## Uygulama adımları

- [x] 1. Saf katalog + PurchaseAppearance atomik işlem: EditMode RED→GREEN. Fiyat/adet/type, yetersizaltın/owned/tekrar/oldop/IOhata/reload sınanır.
- [x] 2. ProfileController satınalma/eşitleme ve ShopController teklif/sekme/geri/stategate: runtime testleri. Reentrantdoubleconfirm,stok başlangıcında doğru tüketim,IOret,aynırunpause/selection,disabled/reload sınanır.
- [x] 3. ShopView + AppearanceView ve kaynak prefab/RunLoop bağları. Gerçek eski sanattan kırmızı/alternatif açık-kapalı görünüm; stats ve kök sabit. Hazırlığa Mağaza düğmesi,overlaygate.
- [x] 4. Önceki295Edit+78Play dahil takım,gerçekRunLoop 0bakiye/stockbuy/ownedselect/default/confirmcancel/replay/IO/coldload ve dört ekranoranı+iki pointer. Meta/source/scene/console/inceleme. PC durumunu açık cihaz sınırlarıyla kaydet;sonrakiS18.

## Doğrulama ve devam defteri

Başlangıç: S16 kanıt295Edit+78Play/949meta;Unityready. Öncelik veri işlemiRED,sonraRuntime/UI. Her test çıktısı docs/evidence/S17 altında;QA kayıt dizini üretimden ayrı ve finaloverrideboş. Kullanıcı dosyası silinmez;eski console geçmişi korunur.

Ruling: iptal edilmiş teklif numarası aynı komponentte yeniden kullanılmaz;lastIssued ile diskteki lastPurchase yüksekliğinin maksimumu+1 alınır. Cancel→başkaürün→eskiConfirm regresyonuREDoldu,bu düzeltme ile GREEN oldu.

Görsel kontrol kararı: mevcut _Alt kaynak Unity renderında sarı-beyazdır. Yanlış Mint ekran etiketi Sarı-beyaz şemsiye olarak düzeltildi;opak kayıt/ürün kimliği korunur,model ve mekanik değişmez.


Sonuç: S17 PC_DONE.300Edit+90Play;native200→50/coldload/0bakiyeücretsizRunStart,4oran/ikiPointer,968meta0/0. Final kaynak ve sahne kayıtlı,QAoverrideboş,Playdurmuş,tickbackgroundkapalı. Ayrıntı docs/evidence/S17_MAGAZA.md ve S17/VERIFICATION_SUMMARY.json. İnceleme somut kritik/önemli bulgu0. SonrakiS18;cihaz/finalsanat/insandenge açık.
