# S16 — kalıcı profil ve daha hafif yağmur

23 Kasım 2026 · PC tamamlandı · Sıradaki S17 mağaza.

## Kullanıcı değişikliği

Şemsiye yandayken açık üstten yağmur artık **saniyede 1 ham can** götürür. Kullanıcının 1–1,5 saniyede 1 can aralığından 1 saniye seçildi. 100 ve 200 kapasitede aynı ham kayıp geçerli. Sıçrama hasarı/menzili, doğru yan koruması, 5 saniye yan bütçesi ve son ıslanmadan sonra 6 saniye kuruma gecikmesi değişmedi. WeatherTimeline.ExposedLossPerSecond tek oran; EncounterSafety minibüs .5sn örnek savunma bütçesi 3 sıçrama + .5 yağmur = 3.5 can oldu. Eski S12–S15'teki 6/sn ve 6 can örnekleri tarihsel değerlerdir.

Gerçek sağ bar pointer'ıyla .2sn sağ → .1sn merkez → .2sn sol: toplam .4sn yan kullanım, **.40000000000000568 can yağmur**. Merkezde yağmur yok; karşı yana kesintisiz sürükleme ve ortak bütçe korunuyor. PlayMode forced-return testinde 10 saniyelik adımın yalnız ilk 5 saniyesi yağmur: 5 can.

## Kaydedilenler ve bağlar

PlayerProfile/ProfileStore altın, elmas, beş boost stoğu, seçili/açılmış görünüm kimlikleri, ses açık/kapalı, ses düzeyi ve titreşim tercihini saklar. Yeni profil: 0 altın, 3 deneme elması, her boosttan 3, default görünüm, ses/titreşim açık, ses düzeyi1. Koşu altını ayrı kalır; cüzdanın yeni toplamının farkı bir kez kalıcı birikime eklenir. Hazırlık kartı birikim ve elması gösterir; oyun HUD'ı mevcut koşunun altınını gösterir.

PlayerProfileController tek kayıt sahibidir; BoostController'dan önce yükler. Stok gate'i önce kalıcı kaydı yazar, sonra mevcut volatile debit → Running → bildirim sırasını sürdürür. Giriş/iptal/Atla/çift başlangıç fazladan stok tüketmez. Yazım hatasında başlangıç reddedilir ve sebep gösterilir. Yeni koşuya geçmeden önce son altın kaydı tamamlanır. Altın değişimi, stok/tercih işlemi ve pause/focus/quit çıkış noktalarında kayıt vardır; kare başına yazım yoktur.

Tek güncel RunId/mask/startCommitted/runGold/continueUsed ve monoton satın alma işlem numarası sınırlı işlem defteridir. Aynı başlangıç tekrar azalmaz; altın yüksekliği tekrar kredilenmez; eski satın alma veya aynı koşunun ikinci devamı reddedilir. S17 fiyat/ürün akışı ve S18 fan etkisi henüz yoktur; bu adımda yalnız veri işlemleri sınandı. Görünüm/ayar verisi kaydolur; tam mağaza, yeni model sunumu ve ayar menüsü sonraki görevlerdedir. Aktif koşunun konumu kaydedilip devam ettirilmez; yeniden açılış Ready/0 koşu altınıdır.

RunLoop ve PlayerProfileRoot.prefab bağlı; RunBoostController ve BoostPreparationView sahnede tek profile referans verir. Balance kaynak prefab içinde bağlıdır. Swipe, sağ alt bar, VisualRoot/fizik ayrımı ve geçici modeller değişmedi. s15-denser-v1 trafik ve 74FOV kamera korunuyor.

## Dosya ve kurtarma

Dosya `Application.persistentDataPath/StayDry/profile.json`; bu PC'de `C:/Users/LENOVO/AppData/LocalLow/DefaultCompany/StayDry/StayDry/profile.json`. Geçici dosya aynı klasörde yazılır, Flush(true), ardından File.Replace ile ana dosya ve önceki sağlam .bak tutulur. Başarısız yazım bellek profilini değiştirmez. Bozuk dosya silinmez, .corrupt-zaman-kimlik adıyla korunur; sağlam yedek kurtarılır. İkisi de bozuk/yoksa tutarlı varsayılanlar kullanılır. Sahipsiz .tmp tamamlanmış işlem sayılmaz. Şema0 geçişi sınandı; daha yeni şema salt okunur ve üzerine yazılmaz.

Bağımsız incelemede eksik gold/gems/runGold/startCommitted alanlarının geçerli varsayılabildiği bulundu. Dört vaka önce RED, kök JSON anahtarlarının zorunlu doğrulamasından sonra GREEN oldu; iç nesne veya değer metni zorunlu alan yerine geçmez. 295Edit+78Play tekrar geçti. Yedek önceki sağlam checkpoint olduğu için bozuk son kayıt kurtarılırken en son işlem geri alınabilir. Yerel JSON gerçek para güvenliği, sunucu doğrulaması veya hile koruması değildir.

## Gerçek doğrulama

- 295 EditMode + 78 PlayMode başarılı; önceki 278+74 dahil. Eksik dosya, bozuk ana/yedek, yarım .tmp, şema geçişi/yeni şema, dosya yazma hatası, tek tüketim, altın farkı, tekrar satın alma/devam, görünüm/ayar kopyaları, lifecycle ve eski sistemler sınandı. Yağmur 3 RED, temel kayıt işlemleri 8 RED, inceleme düzeltmesi 4 RED kaydı klasördedir; yeni dört runtime testi ilk çalıştırmada GREEN oldu.
- Kaydedilmiş RunLoop'ta girişte3, aktif başlangıçta2; iptal/tekrar ve stale stokta kısmi tüketim yok. 7 gerçek altın toplandı ve 7 birikime yazıldı. Ayrı Play oturumunda tekrar yükleme: 7 altın, 2 elmas (yalnız veri katmanında bir devam testi), her stok2, qa_blue görünüm kimliği, ses kapalı/.4/titreşim kapalı. Aynı işlemler tekrar harcatmadı. Bu fan oynanışı veya yeni görünüm modeli testi değildir.
- QA kayıtları `docs/evidence/S16/native-profile` altında ayrı dizindeydi; üretim sahnesinde directoryOverride boş, test bakiyesi aktarılmadı. Son üretim-dizin oturumunda dosya yokluğu 0altın/3elmas/3stok olarak açıldı. Son ekran SavedBalance.png bunu gösterir.
- 24.000×.05sn ortak adımla 1200 aktif saniye, 5253.75m, 20 origin değişimi, 162 plan/161 tamamlanan olay,179su,210altın. Tehlike olayları S15 ile birebir aynı; kayıt/yağmur değişikliği tehlike akışını değiştirmedi. Oluşturulan yol50/çevre18/su10/araç4/dalga2 bounded kaldı. Bu hızlandırılmış PC kontrolüdür, gerçek zaman telefon/FPS ölçümü değildir.
- 540×960,360×800,320×960,960×540: iki pointer, gesture başına tek komşu şerit, eski drag reddi, sağ alt bar/raycast, birikim metni/safeArea geçti. Screenshot Türkçe metin ve kart yerleşimini gösteriyor.
- 949 meta/kaynak kontrolünde 0 hata/0 uyarı; missing script0. Tek session/profile/health/boost/coin/traffic/director. Kayıtlı sahnede runtime pool çocukları0; QA override yok. Yeni console hata/uyarı0; geçmiş temizlenmedi. Play durmuş, 540×960, autoTick/background kapalı, commit/push yok.

Kanıtlar: `S16/VERIFICATION_SUMMARY.json`, `edit-final.json`, `play-final.json`, `native-save.json`, `cold-load.json`, `long-run.json`, `scene-final.json`, `meta.json`, `console-final.json` ve `SavedBalance.png`.

Telefon/Android build/release, cihaz performansı ve insan denge onayı açık; S01/S24 ve S19/S20 final sanat tamamlandı sayılmaz. Sonraki bağımsız görev S17: altınla stok/görünüm mağazası ve atomik harcama bağlantısı.
