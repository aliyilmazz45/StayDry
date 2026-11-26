# S15 — giriş, stok tüketimi ve kullanıcı düzeltmeleri

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki S16.

## Giriş ve tüketim

Başla artık doğrudan koşuyu açmaz. Mevcut kapı ve kapalı/açık şemsiye modelleriyle1,8sn kapı çıkışı→şemsiye açılışı→kontrol devri vardır. Bu geçici kapı sunumudur;tam dükkân içi veya final animasyon/sanat değildir. Yalnız VisualRoot ve şemsiye sunum pivotu hareket eder. Body/collider,kamera hedefi,skor ve aktif saat aynı yerde kalır. Girişte hasar/trafik/altın çalışmaz. Atla aynı geçişi kullanır;pausepozu korur,iptal hazırlığa döner.

BoostInventory yetkili güncelRunId veimmutablemask için tek Pending/Committed/Cancelled defteri tutar. Önce tüm seçili stoklar kontrol edilir,sonra hepsi birer azalır. Aktif başlangıçta3→2;seçim/giriş/iptalde3kalır. Aynı commit/skip/başlangıç tekrarı veyaFan ikinci harcama yapmaz. Stok giriş sırasında0olursa hiçbir başka stok düşmeden hazırlığa dönülür. Üretim yolu yalnız SessionController.CompleteEntry gate'ini kullanır. Stok bildirimi Running geçişinden sonra yayıldığı için bildirimin tetiklediği iptal yarım işlem bırakamaz. S16kalıcılık henüz yoktur.

## Şemsiye sürükleme

Kök neden: tek parmak sürüklemesi ortadan geçerken önceki SetInput(0) hareketi bitiripcooldown başlatıyordu. Artık sahipli pointer basılıyken sağ→orta→sol geçişi beklemeye girmez. İki yönde kullanılan yan süre aynı5sn bütçesinden düşer;ortada durmak bütçeyi yenilemez. Parmak bırakma veya5snforcedend beklemeyi başlatır. Varsayılan klavye/nötr ve pause/reset güvenlikleri korunur.

Kullanıcı açıkça yağmur maliyeti kalsın dedi.6ham can/sn kuralı değişmedi. Native sağda.2sn→ortada.1sn→solda.2sn testinde yalnız.4sn yan açıklık için2,4can kaybı oldu;ortada yağmur kaybı yoktu. Sağ ve sol koruma kesilmedi,kullanım.4sn kaldı;release sonrası cooldown.81sn (ilk.01sn ilerlemiş) görüldü. Normal tek sürükleme geçişi düzeldi;5snlimit/ortak bekleme kaldırılmadı.

## Trafik ve su görünürlüğü

Yeni konfigürasyon s15-denser-v1. İlk olayın eski8–12sn zamanlaması ve en erken6sn güvenliği kalır. Sonraki su olaylarının hedef aralıkları ilk45sn6–9,45–90sn4,5–6,5,sonrasında3,8–5,5sn'dir. Rezervasyon,önceki su sonrası2sn toparlanma,>=2,2sn uyarı,ilkminibüs>=45sn,tekrar sınırları ve35–45s/10–12s sakin aralıkları öncelikli kalır;geçersiz aday zorla üretilmez. Hasar ve menzil tablosu değişmedi.

Aynı1200aktif saniye/5253,75m testinde tamamlanan karşılaşmalar125→161 (+%28,8),planlar126→162,sular141→179 oldu. Planlanan motorlar84→103,otomobiller39→55,minibüsler20→22:üç türün sayısı da arttı. Bu konfigürasyon değiştiği için eski olay dizisiyle aynı olması beklenmez;iki yeni koşu aynı seed ile tüm162planı birebir tekrarladı. Ödül/sağlık RNG'yi yönlendirmez.

Eski52FOV/(0,4,-7)/lookAhead4 suyu kenara ve aşağı itiyordu. Son kamera74FOV/(0,5.5,-10.5)/lookAhead2.5;dalganın yalnız görsel yüksekliği.28→.8m,merkez yüksekliği.18→.42m oldu. Su hızı8m/sn,fizik/temas/hasar aynı. Sol/sağ su kenarı viewportx.115/.885→.334/.666,y.196→.391 oldu. Araç kaynak noktaları dax.064/.936ile görünür alana girdi. Uyarı kartı ayrıca sağdaki dalganın üstünü örtüyordu;altın satırının sağındaki üst alana taşındı. VisibleWater.png veVisibleWaterRight.png gerçek üretilen olayları gösterir. Daha geniş görüşte karakter daha küçük görünür;final kamera/insan oynanışı değerlendirmesi açıktır.

## Doğrulama ve sınırlar

-13stok/EntryPose testi RED→GREEN;2gesture testi RED→GREEN. İlk6entry testinin5'i RED,sonrasında tümü GREEN;pause testi durum/saat iddiasıyla güçlendirildi. Bildirim iptali ve destroyedvisual teardown regresyonları ayrı RED→GREEN kapandı. Son278EditMode+74PlayMode,önceki263+66dahil geçti. S14testleri yeni sözleşmeye göre girişte3/aktifte2 bekler;kapasite/koruma/reenable/iptal kontrolleri korunur.
- Gerçek düğüm/sahne:0giriş saati/skoru/hasarı/altını,200/tamset ve100/boostsuzbaşlangıç,atomikstale,nochargecancel,skip/çiftistek,stock3→2 ve gerçek sağbar pointer geçişi doğrulandı. Nativefinal girişin ortasında kapatma tekrarında yenierror/warn0,anlıkconsole0/0. Önceki gerçekStop hatası ve başarısızRED kayıtları silinmedi. UnityTestRunner'ın kendi test başlangıcı işlemleri dışında açıkConsole.Clear çağrısı yapılmadı.
-4PCoranında giriş kartı/metin ve sonrasında mevcut2pointer/swipe/sağbar kontrolleri geçti. Yeni yoğunlukla125yerine161tamamlanan olayın hepsi hizalı;179benzersizsu/6445boşsakinörnek/240zemin/20origin,50yol/18çevre/10puddle/4araç/2dalga ve7coin sınırları korundu.210altın,22minibüs teması veH100ile biten kusursuzbot insan zorluk/onay verisi değildir;1200s ortak küçük adımlar20dakika duvarsaati/FPS testi değildir.
-934dosyada meta/script0hata/uyarı,missingScript0;tekentry/boost/clock/health/traffic/director/coin,sahne/source bağları doğru. Bağımsız inceleme ve ekteardown kontrolü tamamlandı,açık önemli bulgu yok.

RunLoop kayıtlı/Play durmuş,540×960;tick/backgroundkapalı. Commit/push yok. S01Android/cihaz,S19/S20finalsanat,S23insandenge/S24ergonomi açıktır. SonrakiS16:altın/elmas/stok/görünüm/ayarların sürümlü yerel kaydı ve bozuk dosya kurtarma.
