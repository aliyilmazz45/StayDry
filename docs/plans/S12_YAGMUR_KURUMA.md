# S12 — yağmur ve kuruma uygulama planı

> superpowers:executing-plans + TDD + sonunda tek bağımsız salt okunur inceleme. Mevcut şartname/başlangıç değerleri kullanıcı tarafından yetkilidir; rutin uygulama için yeni onay yok. Unity6000.3.28f1 ve mevcut paketler/sahne/sanat korunur. Commit/push yok.

Amaç: yana açık şemsiyede6ham can/sn yağmur; son pozitif yağmur/sıçrama hasarından6aktif saniye sonra baş üstünde1ham can/sn kuruma. Kapasite100/200 aynı ham oran;0can geri doğmaz. Cooldown üst konumda yağmurdan korur. Swipe/sağ alt bar/hız integrali/tek trafik/hizalama aynı kalır. S20final yağmur sanatı/sesi bu mekanik görevin kapsamında değildir.

- [x] HealthState.Heal ve saf WeatherTimeline: ardışık aktif aralıklar, yağmur6/sn, temiz6sn gecikme/1ham iyileşme/kapasite, yeni pozitif hasarda reset,0hasarda reset yok/ölümden can dönüşü yok.100/200 kapasite, küçük/büyük adım eşitliği ve lifecycle zaman atlaması RED→GREEN.
- [x] UmbrellaController mevcut örneklenmiş step'ten gerçek yan açık aralığı sunar;5sn forced-end ile büyük delta içinde yağmur yalnız açık kısma uygulanır. RunHealthController sağlık tek yazıcısı olarak WeatherTimeline'ı ilerletir; dalga hasarı hit.Time'da, kalan hava ResolvingHealth fazında işlenir. Side/overhead parçaları ayrı işlenir; tick sonu durumuyla geçmiş yağmuru tahmin etme.
- [x] SplashWorld temaslarını hit.Time'a göre sırala, ApplyDamageAt ile her temastan önce hava hesabını ilerlet. Aynı karede erken yağmur ölümü/geç dalga ve kuruma/yeniden hasar sırası korunur. Legacy weather=false izolasyon testleri korunur; üretim health source weather=true ve umbrella bağlıdır.
- [x] OnDisable/aynıRun reenable geçmiş hasarı/iyileşmeyi patlatmaz; sağlık korunur ve bilinmeyen atlanan aralık sonrası temiz süre reenable anından yeniden sayılır. Yeni/missedRun resetler. Pause/intro/fan/Lost/Results aktif saat ilerletmez. PlayMode büyük step/forced sınır/iki dalga ters ekleme/disable/newrun/ölüm kontrolleri RED→GREEN;100/200hamoran saf ve nativeQA ile doğrulandı.
- [x] RunLoop ve RunHealthRoot kaynak prefabına bağla. Tüm önceki231Edit+46Play regresyonları; gerçek sağ alt barla.5sn yağmur=3can/üstte6snsonra1can,10/3sıçrama+yağmur birlikte,quietkuruması,reset/pause,can/wetnessHUD ve model görünümü. Meta/console/scene/bağımsız inceleme ve rapor/plan/denge/AGENTS/devam güncelle. SonrakiS13.

Ruling: girdi/şemsiye hareketi Stepped'te örneklenir, dalgalar AfterStepped'te kronolojik çözülür, sağlık ResolvingHealth fazında aralığın kalanını tamamlar; bundan sonra CompletedStep üreticiyi çağırır. Disable/reenable olay abonelik sırasını değiştirse bile bu açık faz sırası korunur; son yağmur kaybı Lost yaparsa yeni karşılaşma üretilmez. Sağlık müdahalesi her zaman tek RunHealthController üzerinden olur.

Ruling: devre dışı sağlık yazıcısının görmediği süre için geçmişte yağmur veya bedava iyileşme uygulanmaz; reenable'da temiz süre konservatif olarak baştan sayılır. Bu normal hasar kuralını değiştirmez; eksik gözlenen lifecycle aralığının kararıdır.

Tamamlandı:240Edit+53Play ve native kanıtlar docs/evidence/S12_YAGMUR_KURUMA.md, S12/VERIFICATION_SUMMARY.json. SonrakiS13.
