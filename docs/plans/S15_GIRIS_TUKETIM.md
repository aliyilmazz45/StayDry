# S15 giriş, tek tüketim ve kullanıcı düzeltmeleri uygulama planı

> superpowers:executing-plans/TDD/sonunda tek bağımsız salt okunur inceleme. Spec PROJE_PLANI.md bölüm4/8/S15 ve güncel kullanıcı isteği. Unity6000.3.28f1/paketler/RunLoop/swipe/sağbar/VisualRoot ve mevcut sanat korunur;commit/push yok. Rutin uygulama yetkili.

Amaç: kapıdan çıkış→şemsiye açılışı→kontrol devri;girişte0aktif saat/mesafe/hasar/altın. Stok gerçek aktifbaşlangıçta tekRunId ile atomik düşer;iptal/çiftistek/Fan fazladan harcamaz. Ek kullanıcı isteği: sürekli sağ-orta-sol sürükleme,okunabilir su ve daha yoğun trafik. Kullanıcı yağmur maliyeti6ham/sn kalsın diye cevapladı.

Ruling: mevcut EN_Door ve UM02/UM01 ile1.8s giriş;tam içmekân/final sanat yok. EntryPose ortakStateSeconds'ten hesaplanır;yalnız görsel kök/pivot hareket eder,body/camera/scoring durur. Pausepozu korur,Atla aynıkapıyı kullanır,eksikbağ/disable otomatikaktifleşmez.

Ruling: BoostInventory tek yetkiliRunId/mask ve Pending/Committed/Cancelled tutar. Önce tüm stoklar doğrulanır,hepsi düşer. Üretim bildirimleri Running geçişinden sonra gönderilir;reentrantiptal harcayıpReady bırakamaz. S16kalıcı kayıt ayrı;gerçek para güvenliği iddiası yok.

Ruling: StartSelected Entering'de bırakır. Controller.CompleteEntry ownergate'i gerekir. İptalReady/hazırlık,stok0giriş değişiminde kısmitüketimsizret. S14test sözleşmesi artık girişte3/aktifte2dir;diğerregresyonlar korunur.

Ruling: tek heldgesture merkezden geçerken cooldown başlatmaz;iki yönde aynı5sideSeconds bütçesi vardır,merkezdeki süre bütçeyi yenilemez. Release/forcedend bekleme başlatır. Yağmur yalnız gerçeksidearalığında aynı6ham/sn'dir.

Ruling: trafik s15-denser-v1 aralıkları6–9/4.5–6.5/3.8–5.5s;uyarı>=2.2s,ilkhasar>=6s,ilkminibüs>=45s,quiet35–45/10–12 vehasar/menzil korunur. Kamera74FOV/(0,5.5,-10.5)/lookAhead2.5,uyarıüstsağ;dalga görseli.8yükseklik,mekanik değişmez.

- [x] Saf stok/EntryPose13RED→GREEN;gesture2RED→GREEN.
- [x] Giriş/stok/cancel/skip/pause/disable veS14sözleşme;278Edit+73Play geçti. ReviewerreentrantbildirimP2RED→GREEN/tekrarokuma kapandı.
- [x] EntryRoot/UI kaynak ve sahnebağları;native3→2/nochargecancel/stale/gerçekbar sağ-orta-sol/2.4rain;4PCoranı/2pointer. Su sol/sağviewport.33/.67,uyarı örtmez.1200s161olay/179su/210gold,aynıseedreplay;önceki125olaydan artış,motor/otomobil/minibüs103/55/22.
- [x] SonPlayStop teardown hatası için DestroyedPlayerVisualIsSafeWhenEntryOwnerDisables RED→GREEN,Restore Unitynullguard;278Edit+74Play ve freshPlayStop/console.934meta0/0 mevcut. Rapor/denge/ana plan/AGENTS/devam final kaydı;sonrakiS16.

Teardown bulgusu kapatıldı: Console107'deki destroyedTransform hatası için regresyon önceRED, sonrafinal74Play içindeGREEN. Restore nullguard ve freshpendingEntryPlayStop0/0 doğrulandı.

Final:278Edit+74Play,teardownRED→GREEN/freshpendingPlayStop0/0.934meta0/0. Tümkanıtlar S15_GIRIS_TUKETIM.md ve S15/VERIFICATION_SUMMARY.json ile kaydedildi;sonrakiS16. ÖncekiDevamnoktası tarihsel,kapatıldı.
