# S11 — hız eğrisi, her birikintide hizalı karşılaşma, swipe

> superpowers:executing-plans + TDD + son tek bağımsız salt okunur inceleme. Kullanıcı bu değişiklikleri doğrudan istedi; eski sol controller/sol bar/geri adım kararını geçersiz kılar. Mevcut açık proje/sanat korunur, commit/push yok.

Amaç:15–180aktif saniye SmoothStep ile oyuncu3→4.5, motor14→18,otomobil12→16,minibüs10→14m/s ve sonra sabit tavan. Karakter otomatik ilerler; ekran sağ/sol swipe bir komşu şerit komutu verir; ileri/geri yok. Şemsiye barı sağ altta, ayrı pointer sahipliğiyle çalışır.

Kök neden: S10'da3m/s otomatik hareket,4m/s yanal su ve1.5m yarı uzunlukta minibüsün uzak şerit cephesi gelmeden oyuncu sudan çıkabiliyordu. S11 üretim su hızı8m/s olacak; tavan4.5m/s'de en uzak zarar gören şeride ilk temas.31625sn/1.423125m, gövde paylı1.72m z aralığının içinde. Hasar/menzil tablosu değişmez. Üretici oyuncu/araç mesafesini hızın integraliyle hesaplar; her kabul edilen birikinti geçişi oyuncunun z'siyle aynı ortak saatte örtüşür. Desen/yan oyuncunun anlık şeridini gizlice takip etmez; güvenli şeride kaçış mümkün kalır.

- [x] RunSpeedCurve saf Value/Distance/DurationForDistance,15/180s sınırları, adım boyundan bağımsızlık, tavan ve pause/newrun. RunnerMotion üretim rampası ve ayrık komşu şerit hedefleri; legacy saf test API'si korunur ancak eski boyuna hareket sahnede kapalıdır. RED→GREEN.
- [x] TrafficPass analitik ivmeli mesafe ve TimeAtPosition; EncounterPlan/Director gelecekteki oyuncu/araç integraliyle StartZ/CrossingZ/LeaseEndAt hesaplar. Puddle giriş zamanı lineer yaklaşım yerine pass çözümünü kullanır. Üretim8m/s su, her araç/etkilenen şerit/aktif zaman/rampa uçlarında gerçek TryHit ve her birikintide z örtüşme denetimi. Hasar/menzil/rezervasyon değişmez.
- [x] SwipeGestureState + TouchSwipeControl; her gesture bir adım, çapraz/dikey/tap/sağmouse/cancel/stale parmak reddi; hareketle şemsiye farklı pointer. Discrete keyboard A/D/oklar da aynı komut sahibi. Pause/reset/disable kuyruğu temizler; tekrar eden tutuş şerit atlamaz.
- [x] Sahne/prefab: hareket controller/caption kapalı; fullscreen swipe alanı düşük Canvas sıralı; mevcut bar/caption sağ alt safeArea'ya taşınır, uyarı ve development butonlarıyla çakışmaz. Gerekirse development hasar paneli normal akışta kapatılır.4PCoranı raycast/gerçek gesture ve pause/restart doğrulaması.
- [x] Tüm regresyonlar, gerçek sahnede her kabul edilmiş suyun trafik/z/gerçek dalga zamanı; nötr oyuncuda otomobil/minibüs artık isabet, doğru kaçış ve şemsiye koruması; tavan/çoklu origin/pool/seed/quiet kontrolü. Son inceleme/console/meta ve rapor/ilerleme/denge/AGENTS/devam güncellemesi. Telefon testi açık kalır, sonrakiS12.

Ruling: eski input/motion saf yardımcıları ve testleri geriye dönük regresyon için kalabilir; RunLoop ve aktif kaynak prefablarda swipe-only ve rampa açık, ileri/geri kapalıdır. Sprite/mesh/rig değişimi davranış köklerini değiştirmez. Şemsiye5sn/ortak cooldown aynıdır.

Sonuç: DONE_PC 2026-11-23.231Edit+46Play; her tamamlanan karşılaşma hizalı,5.253m/20origin,4PCoranı ve önceki nativekontroller. Reviewer swipe-disable P2 ve ek UM5sfloat sınırı RED→GREEN kapandı. KaynakScan876dosya0/0,console1156sonrasıyenierror/warn0. Sonraki S12.
