# Gemini dalı — Çift şeritli yol, sabit şemsiye, arcade hız eğrisi ve çoklu birikinti görüşü (30 Kasım 2026)

Bu çalışma ana `main` dalına dokunmadan ayrı `gemini` dalında yapılmıştır. Mevcut karakter, kıyafet, araç, şemsiye, ev, fan, ses ve animasyon prefabları korunmuştur; yalnızca sokak/çevre kesiti 2 şeride genişletilmiş ve oynanış hız/yoğunluk/kural/kamera/görüş katmanları güncellenmiştir.

## 1. Referans oyun hız ve zorluk analizi (Subway Surfers, Temple Run / TR2, Minion Rush)

Kanıt sınırı (AGENTS.md ve `reverse-engineer-anything` kuralına uygun):
- Projede veya yerel cihazda bu üç ticari oyunun imzalı APK/IPA/ikili paketi bulunmadığından binary decompile yapılmadı; kapalı kaynak kodu çıkarılmış gibi sunulmaz.
- Aşağıdaki bulgular kamuya açık resmî açıklamalar ve topluluk kare/telemetri analizlerinden derlenmiş olup **Gözlem (G)**, **Çıkarım (Ç)** ve **Bilinmeyen (B)** ayrımıyla kaydedilmiştir:

| Oyun | Gözlem / Topluluk Ölçümü (G) | Çıkarım (Ç) | Bilinmeyen (B) |
|---|---|---|---|
| **Subway Surfers** | 3 paralel şerit; koşu hızı zamanla ~2,0–2,5 kat artarak ~175 sn civarında üst sınıra oturur (topluluk telemetri modeli ~13,6 → ~27,5 birim/sn); şerit geçişi ~0,15–0,20 sn; ileride 2–3 engel derinliği eşzamanlı okunur. | Yüksek başlangıç temposu, keskin şerit geçişi ve 2–3 engel ileri görüşü akış hissini ve refleks baskısını kurar. | Sunucu A/B ağırlıkları ve kapalı dahili şerit/engel üretim kodu. |
| **Temple Run / TR2** | Hızlanma sonsuz doğrusal değildir; başta hızlı ivmelenip tavan hıza asimptotik/yumuşak eğriyle yaklaşır (~2,1× oran); yüksek hızda hafif FOV genişlemesi hız hissini güçlendirir. | Başlangıçta 15 sn beklemek yerine erken ivmelenen, tavanda yumuşayan eğri oyunu ilk saniyelerden itibaren canlı tutar. | Güncel build'lerin dahili sabitleri ve kesin tavan katsayıları. |
| **Minion Rush** | 3 şerit hızlı swipe (~0,16–0,20 sn), ardışık sık engel zincirleri ile kısa nefes araları ("breath-hold" ritmi) dönüşümlü ilerler; toplanabilir diziler şerit kararını yönlendirir. | Sık karar pencereleri + kısa sakin nefes araları tekdüzeliği kırar; sürekli 0 riskli bekleyişi engeller. | Dahili engel havuzu ağırlıkları ve kapalı konum seviyesi katsayıları. |

### Kuru Kal (`gemini-arcade-v3`) uyarlaması

Kullanıcı geri bildirimiyle kasma/takılma, ekran kadrajı, uzun boş yol aralıkları ve duraklatmadan dönüş akışı ölçümlenerek 3. sürüm (`gemini-arcade-v3`) kuruldu:

- **REA (`reverse-engineer-anything`) durumu:** `C:\Users\LENOVO\.codex\tools\rea\runtime\node_modules\.bin\rea.cmd` yerel olarak bulundu; ancak bilgisayarda Subway Surfers, Temple Run veya Minion Rush'a ait hiçbir `.apk` / `.xapk` / `.ipa` paketi bulunmadığı (yalnız ilgisiz `XR4MCR` VR derlemeleri bulunduğu) doğrulandı. İkili dosya olmadan decompile iddia edilmez; aşağıdaki hız ve sürekli akış tasarımı kamuya açık telemetri/mimari bulguların (`TrackChunk` havuzlama + sürekli akış + ~175 sn tavan hız eğrisi) Kuru Kal'ın 1:1 metrik kaldırım ölçeğine (`1,1 m` şerit, `3 m` birikinti) uyarlamasıdır.
- **Oyuncu hızı (`RunSpeedProfiles.Player`):** **`4,5 → 11,5 m/sn`** (2,55× artış). İlk `8 sn` sakin `4,5 m/sn` başlar; `t = 8 sn → 180 sn` (3 dk, Subway Surfers ~175 sn tavan rampasına paralel) arasında `%50 doğrusal + %50 smoothstep` eğrisiyle kademeli ivmelenir ve `180 sn`'de sıfır eğimli tavana oturur (analitik integral ve ters mesafe hesabı tamdır). Örnek hızlar: `0–8 sn: 4,5`, `30 sn: 5,1`, `60 sn: 6,4`, `94 sn: 8,0`, `120 sn: 9,4`, `150 sn: 10,7`, `180 sn+: 11,5 m/sn`.
- **Şerit geçişi:** **`0,18 sn`** (`Player.prefab` ve `RunLoop.unity`); 2 şerit geçişi `0,36 sn`. Kapıdan çıkış koşusu `exitSpeed = 4,6 m/sn` (`RunEntryRoot.prefab` ve sahne).
- **Araç hızları:** Motor **`14,5 → 28 m/sn`**, Otomobil **`12,5 → 24,5 m/sn`**, Minibüs **`11 → 21,5 m/sn`** (aynı `8–180 sn` eğrisiyle).
- **Su dalgası hızı:** **`12 m/sn`** (`SplashWorld.prefab` + sahne); `FlightLead = min(0.2, 1.0 / WaveSpeed)` (`0,0833 sn`) ile `4,5` ve `11,5 m/sn` oyuncu hızlarının tümünde etkilenen her şeritte kesin isabet.
- **Sürekli karşılaşma akışı (`EncounterDirector.ContinuousFlow = true`):**
  - Eski 35–45 sn'de bir oluşan **8,3–9,3 sn'lik tamamen arabasız/susuz sessiz boşluklar** üretim `gemini` akışında kaldırıldı (`EncounterDirector(seed, continuousFlow: true)`).
  - `LeadBase = 3,05 sn`, eşzamanlı 4'e kadar önden görünür plan, dalga aralıkları `<20 sn: 1,95–2,50 sn` → `<55 sn: 1,50–2,00 sn` → `<110 sn: 1,18–1,60 sn` → `<165 sn: 0,96–1,30 sn` → `165 sn+: 0,82–1,12 sn`; her ~38–48 sn'de yalnızca kısa bir `2,4–2,75 sn` Subway Surfers / Minion Rush tipi nefes/altın aralığı verilir (bir sonraki birikinti ve araç ufukta zaten görünür; dış şerit akıcı trafiği hiç kesilmez). 120 sn ölçümünde `maxWaveGap`: **`9,30 sn → 2,75 sn`**, `≥ 3 sn` boşluk sayısı **`0`**.
- **Animasyon ve adım sesi:** Koşu klibi temposu hızla `1,45 → 2,45` döngü/sn arasında ölçeklenir; ayak sesi `0,28 → 0,19 sn` aralığında kalır.
- **Geniş 9:16 dikey kamera kadrajı (`RunnerCamera`):** `offset = (0; 8,8; -15,5)`, `lookAhead = 13,0`, `lateralFollow = 0,05`, `FOV = 76° → 81°` (+5° hız bonusu), `farClip = 220 m`, sis `55–195 m`, `EndlessWorld.behind = 30 m / ahead = 210 m`. Karakterin tam z hizasında 9:16 dikey ekranda ölçülen görünürlük: sol dış bordür `(-7,5 m) = 0,017`, sol dış şerit `(-6,1 m) = 0,106`, sağ dış şerit `(+6,1 m) = 0,887`, sağ dış bordür `(+7,5 m) = 0,976`, karakter `playerY = 0,319` — her iki yandaki dış şerit araçları, minibüsler ve birikintiler karakter hizasında **%100 ekran içinde** kalır.

## 1b. Kasma/takılma kök neden analizi ve tasarım desenleri (öncesi / sonrası)

Canlı 40 sn (2400 kare) Unity Editor profiliyle saptanan kasma nedenleri ve uygulanan mimari çözümler:

1. **Her altın toplamada ana iş parçacığında senkron disk `fsync` (15–24 ms takılma — 14 düşen kare):** `PlayerProfileController.BankCoins()` her tek altın için `ProfileFileRepository.Save()` (`Flush(true)` + `File.Replace`) çalıştırıyordu. **Çözüm (Write-Behind / Olay Sınırı Atomik Kayıt):** `ProfileStore.BankGold(id, total, persist: false)` koşu sırasında altınları bellekte 0 ms ile biriktirir; `Paused`, `Lost`, `Results`, `Ready`, `Fan`, mağaza, yeni koşu, odak kaybı ve çıkış anında **tek atomik yazım** ile diske yazar.
2. **Koşu ortasında tembel `Instantiate()` ve dinamik `new Mesh()` (5,7–11,6 ms takılma):** `PrefabPool` ilk araç/dalga/altın/birikintiyi koşu anında üretiyordu. **Çözüm (Pre-Allocated Object Pool):** `PrefabPool.Prewarm()` eklendi; `EndlessWorldController` (66 yol + 24 çevre + 14 birikinti), `TrafficController` (5 motor + 6 otomobil + 4 minibüs), `SplashWorldController` (6 dalga + 3'er dinamik su perdesi mesh'i `Prewarm()`), `RunCoinController` (7 altın) oyun başlangıcında önceden hazırlanır — koşu boyunca yeni üretim **`0`**.
3. **Her 4 m / 12 m'de `SetActive(false/true)` + gereksiz `Physics.SyncTransforms()`:** **Çözüm (Ring-Buffer / Konveyör Geri Dönüşümü):** `EndlessWorldController.Reconcile()` arkada kalan yol/bina bloklarını kapatıp açmadan doğrudan ön slota taşır; `Physics.SyncTransforms()` yalnızca origin kayması veya karaktere `< 16 m` yakın yol collider değişiminde çalışır.
4. **Kare başına UI Canvas yeniden çizimi, `ProfileStore.Current` klonlaması ve `GetComponent`:** `RunFlowController`, `HealthHudView`, `BoostPreparationView`, `RunShopView` ve `EncounterWarningView` içinde `Screen.safeArea`, `ProfileStore.Version`, gösterilen tam sayı/metinler ve `List<CanvasGroup>` önbelleğe alındı; `RunCoinController` ve `VehicleVisualRig` içindeki tekrarlı `GetComponent` / `GetComponentsInChildren` taramaları kaldırıldı; `StreamWindow.Around` dizi ayırması silindi.

| Ölçüm (40 sn / 2400 kare) | Öncesi | Sonrası (`gemini-arcade-v3`) |
|---|---|---|
| Ortalama adım süresi (`avg`) | `0,269 ms` | **`0,093 ms`** (2,9× hızlı) |
| `p95` / `p99` | `0,35 ms` / `1,93 ms` | **`0,17 ms` / `0,43 ms`** |
| En yüksek takılma (`max`) | `23,85 ms` | **`9,04 ms`** (yalnız ilk 2,6 sn soğuk kareler) |
| `≥ 16 ms` kare sayısı (60fps düşüş) | `14` | **`0`** |
| `≥ 10 ms` kare sayısı | `16` | **`0`** |
| Koşu içi yeni `Instantiate` | `15+` | **`0` (tüm havuzlar önceden hazır)** |
| 120 sn en uzun dalga boşluğu | `9,30 sn` | **`2,75 sn`** (`≥ 3 sn` boşluk: `0`) |

## 2. Çift şeritli yollar, dış şerit minibüs ve her zaman ≥ 1 güvenli şerit

- **Sokak kesiti (`StreetLayout.cs`, `BuildStreet.cs`, `BuildEnv.cs`):**
  - Orta yürüme yolu değişmedi: 3 × 1,1 m (`|x| ≤ 1,65`), bordür `1,65..1,90`.
  - Her iki yanda **aynı yönde (bize doğru) 2 araç şeridi**:
    - İç şerit (bordür yanı, `RoadLane = 0`): `1,90..4,70` (merkez `|x| = 3,30 m`) — Motor ve Otomobil.
    - Kesikli beyaz şerit çizgisi: `|x| = 4,70 m`.
    - Dış şerit ("en sol" / "en sağ", `RoadLane = 1`): `4,70..7,50` (merkez `|x| = 6,10 m`) — Minibüs + su sıçratmayan akıcı dış şerit trafiği.
  - Dış bordür, kaldırım, sokak lambaları, ağaçlar, bank/çöp ve bina cephe hattı (`Front = 10,2 m`) `+2,60 m` dışa taşındı; mevcut Kenney modelleri korundu.
- **Su sıçratma ve güvenli şerit garantisi (`SplashRules.cs`, `TrafficRules.SafeLaneMask`):**
  - **Motor (iç şerit):** 1 şerit sıçrama → yürüme şeridinde 1 şerit (`20 / 0 / 0`, `Reach = 1,1 m`), 2 güvenli şerit. Çift motor: orta şerit güvenli.
  - **Otomobil (iç şerit):** 2 şerit sıçrama → yürüme şeridinde 2 şerit (`20 / 10 / 0`, `Reach = 2,2 m`), uzak şerit güvenli.
  - **Minibüs (dış şerit — en sol / en sağ):** 3 şeritlik sıçrama (1 iç araç şeridi + 2 yürüme şeridi) → yürüme şeridinde `30 / 20 / 0` (`Reach = 2,2 m`), uzak yürüme şeridi **0 hasarlı güvenli şerit** olarak kalır. Görsel su yayı dış şerit tekerleğinden (`OuterLaunchBack = 3,55 m`) yükselip iç şeridi aşar ve güvenli şeride taşmadan iner.
  - `EncounterSafety.Prove`: her desende `SafeLaneMask != 0` ve `MaximumRouteRawDamage == 0` garanti eder.

## 3. Sabit şemsiye

- Kullanıcı kararı: yan şemsiye yatırma mekaniği ve sağ alt şemsiye barı kaldırıldı.
- `UmbrellaController.fixedOverhead = true` (`Player.prefab`, `Umbrella.prefab`, `RunLoop.unity`): şemsiye daima başın üstünde sabit (`VisualAxis = 0`, `BlocksRain = true`, üst yağmur kaybı `0`, sıçrama çarpanı `1,0`). Kaçış tamamen şerit değiştirerek yapılır.
- `RunControlsCanvas/SafeArea/RightUmbrellaControls` devre dışı bırakıldı ve `RunFlowController.gameplayGroups` listesinden çıkarıldı.
- Ana ekran alt başlığı ve oyun içi bağlamsal ipuçları yeni kurala göre güncellendi. Şemsiye açılış/kapanış animasyonu, IK tutuşu ve mağaza şemsiye görünümleri korundu.

## 4. Arka arkaya çoklu birikinti/araç görünürlüğü, dış şerit trafiği ve 100 elmas

- **Çoklu ön izleme hattı (`TrafficController.allowPipelinedTraffic = true`, `EncounterDirectorController`):**
  - `LeadBase = 3,15 sn`, dalgalar arası hedef aralık `2,30–2,95 sn` (ilk 25 sn) → `0,88–1,22 sn` (180 sn+); temiz toparlanma tabanı `EncounterSafety.RecoverySeconds = 0,65 sn`.
  - Aynı anda **2–3 ardışık birikinti ve yaklaşan araç** sahnede görünür; aynı `(Side, RoadLane)` üzerinde araç tampon aralığı denetlenerek çarpışma/iç içe geçme engellenir.
  - `EncounterWarningView` birincil geri sayımın altında `SONRAKİ: ...` satırıyla 2. tehdidi de gösterir; `Paused` / `Ready` / `Lost` / `Results` fazlarında uyarı gizlenir, `Resume` ile eşzamanlı geri gelir.
- **Dış şerit yoğunluğu (`TrafficController.ambientOuterTraffic = true`):**
  - Dış şeritte (`RoadLane = 1`) su sıçratmayan otomobil ve motosikletler akar; dış şeritte aktif minibüs birikintisi olan tarafa doğmaz, minibüslerle tampon boşluğunu korur ve sakin pencerelerde yolu boş bırakır.
- **Kamera ve sis görüş mesafesi:** `RunnerCamera` `(0; 5,2; -8,8)`, `lookAhead = 9,0`, `lateralFollow = 0,25`, `FOV = 68°→75°`, `farClip = 210 m`; sis `48–185 m`; `EndlessWorldController.ahead = 210 m` (havuz sınırları `road: 80, env: 32, puddle: 32`).
- **Elmas = 100:** `PlayerProfile.DefaultGems = 100` ve yerel kayıt `profile.json` (+ `.bak`) `gems: 100` olarak güncellendi.

## 5. Duraklatma → 3-2-1 geri sayım, "Yeni koşuya hazırlan" kapı önizlemesi ve temiz "Ana ekran" dönüşü

- **Duraklatmadan 3-2-1 geri sayımlı devam (`RunFlowController`, `RunnerKeyboardInput`, `RunFlow.prefab`):**
  - Duraklatma menüsünden **`Devam et`** (veya `II` / Boşluk) seçildiğinde duraklatma kartı kapanır, oyun saati ve trafik donuk kalarak sokak/araçlar tam görünür hâlde merkezde **`3` → `2` → `1`** (`HAZIR OL`) geri sayımı oynar; süre bitince koşu yumuşakça sürer. Geri sayım sırasında odak kaybı, `II`/Boşluk, Ayarlar veya Ana ekran geri sayımı güvenle iptal eder.
- **Kapı önünde canlı kıyafet önizlemesi ve Vazgeç ile tam geri dönüş:**
  - Duraklatma veya Sonuç ekranından **"Yeni koşuya hazırlan"** açıldığında (`boosts.IsOpen`), `RunEntryController` `EntryStage` evini yalnızca görsel olarak mevcut koşucu z'sine hizalar ve `visualRoot`/`umbrellaPivot` ofsetini kapı paspasına alır (oynanış kökleri/collider/trafik/saat hareket ettirilmez). `RunnerCamera` (`introBoosts` bağlantılı) önden ev kapısı açısına geçer; `CharacterPresentation` seçilen Yağmurluk / Çizme / Şapka kombinasyonunu `Idle` pozunda canlı gösterir.
  - **"Vazgeç"** tıklandığında ev gizlenir, görsel kökler ve kamera anında duraklatılmış koşunun tam pozisyonuna (`Snap`), orijinal kıyafetine ve açık şemsiyesine geri döner; **"Devam et"** ile koşu kaldığı noktadan sürer.
- **Temiz "Ana ekran" dönüşü (`RunSession.ReturnHome`):**
  - Duraklatma, Hazırlık veya Sonuç ekranından **"Ana ekran"** seçildiğinde kazanılan altınlar kaydedilir (`profile.Flush()`), aktif/duraklatılmış koşu temizce sonlandırılır (`RunState.Ready`), tüm araçlar/dalgalar/birikintiler/altınlar ve ıslaklık sıfırlanır, karakter kapı önüne döner ve ana ekrandaki ana düğme **`OYNA`** olarak açılır (`"DEVAM ET"` akışı kaldırıldı; `"OYNA"` doğrudan **"Koşuya hazırlan"** ekranını açar).

## 6. Doğrulama kanıtı (PC Editor, Unity 6000.3.28f1)

- **EditMode:** **354/354** geçti (`ContinuousFlowEliminatesLongEmptyRoadGapsWhileStayingFair` × 3 tohum, `TwoLaneSafeLaneTests`, `SpeedAlignmentTests`, `WaterFlightTests` dahil).
- **PlayMode:** **127/127** geçti (`ResumeFromPauseRunsThreeSecondCountdownAndCanBeCancelled`, `RunningCoinPickupsAccumulateInMemoryWithoutDiskHitchAndFlushOnPause`, `HomeFromPauseEndsRunCleanlyToReadyAndPlayOpensPreparation`, `PausePreparationCancelRestoresSamePausedRun` dahil).
- **Canlı sahne ve ekran görüntüleri (`540×960` dikey Game View):**
  - `00_Home_Final.png` – `04_LiveHUD_NoUmbrellaBar.png` (2 şerit, sabit şemsiye, 100 elmas).
  - `05_Pause_Prep_PorchGearPreview.png`, `06_CancelPrep_RestoredPausedRun.png`, `07_HomeFromPause_PorchOyna.png` (kapı önü kıyafet önizleme, vazgeç geri dönüşü, temiz Ana ekran `OYNA`).
  - `08_WideTwoLane_FullVisibility.png` (genişletilmiş kamera kadrajı: karakter hizasında `-7,5..+7,5 m` her iki dış şerit + dış bordürler tam görünür).
  - `09_PauseResume_Countdown321.png` (duraklatmadan `Devam et` sonrası sokak üzerinde canlı **`3 · HAZIR OL`** geri sayımı ve karakter hizasında iç şerit motor + dış şerit polis aracı tam kadrajda).
- **Varlık/Meta/Konsol:** `492/492` `.meta` eşleşmesi temiz (0 eksik, 0 yetim), konsol `0 error / 0 warning`, Play durmuş, `runInBackground` ve `auto_tick` kapalı.
- **Açık kalanlar:** Fiziksel telefon/Android build/FPS ölçümü ve insan oynanış hissiyatı testi (S01/S23/S24).
