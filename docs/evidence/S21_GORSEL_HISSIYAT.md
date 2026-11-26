# S21 görsel / hissiyat yenilemesi — 26 Kasım 2026

Kullanıcı isteği: yollar tek şeritli olsun (ekran verimi), kaldırım 3 şerit ve şeritler belli olsun (sağ-sol aynı renk, orta farklı), karakter yürüyüşü/şemsiye tutuşu, arayüz, su sıçraması, araç hareketi, yağmur, kaldırım, evler/dükkânlar iyileşsin; oyun evden çıkışla başlasın, kamera başta önden baksın, dokununca karakterin arkasına geçsin; gerekiyorsa ücretsiz varlık kullanılsın.

Oyun kuralları (hasar/menzil tablosu, su hızı 8 m/sn, 0,20 sn avans, tek dalga/tek hasar, şemsiye 5 sn/bekleme, yağmur 1 ham/sn, rezervasyon, ekonomi, kayıt) **değiştirilmedi**. Su fiziği hâlâ kaldırım kenarından (`SplashRules.WalkHalfWidth=1,65`) başlar; yeni yol genişliği yalnız görseldir.

## Yapılanlar

| Alan | Uygulama | Dosyalar |
|---|---|---|
| Sokak kesiti | 3 × 1,1 m yürüme şeridi: dış şeritler terrakota tuğla (aynı renk), orta şerit açık taş; şerit çizgileri, bordür 1,65–1,90, **tek şeritli yol** 1,90–4,90 (merkez x=3,4, yüzey y=−0,12), yağmur oluğu, kenar çizgileri, dış kaldırım, cephe hattı x=7,6. Metrik UV'li prosedürel doku/mesh. | `Prefabs/Visuals/StreetArtV2.prefab`, `Runtime/World/StreetLayout.cs`, `Art/Generated/*` |
| Araç/birikinti konumu | `TrafficVehicleView`, `EndlessWorldController`, `SplashPreviewScenario` sabit 4,25 yerine `StreetLayout.RoadCenterX/RoadSurfaceY/PuddleY` kullanır. | Runtime |
| Çevre | Kenney City Kit (Commercial/Suburban) dükkân ve evleri, 8 varyantlı cephe (havuzdan her alınışta `RandomVariant`), sokak lambası (ışıyan), ağaç/saksı, bank, çöp kutusu, tente. | `Prefabs/Visuals/EnvironmentArtV2.prefab`, `Runtime/Presentation/RandomVariant.cs` |
| Araçlar | Kenney sedan/taksi/SUV/hatchback/polis/spor/van (otomobil, rastgele gövde), delivery (minibüs), prosedürel motosiklet + Quaternius sürücü (kask). Far/stop ışıkları, yola düşen far huzmesi, tekerlek dönüşü ve gövde salınımı (`VehicleVisualRig`, yalnız görsel). | `CarArtV2/MinibusArtV2/MotorcycleArtV2.prefab`, `Runtime/Presentation/VehicleVisualRig.cs` |
| Karakter | Quaternius "Animated Human" (CC0): gerçek **Run** (0,63 sn), Idle, Death klipleri. 8 kıyafet kombinasyonu: yağmurluk = sarı parlak üst doku, çizme = yeşil lastik çizme, şapka = sarı yağmur şapkası; çizmesizken spor ayakkabı. Koşu döngüsü 2,3 m/klip (`runCycleMetres`), şerit değişiminde yumuşak yatma/dönme (`leanRoot`), sağ el şemsiye sapını IK ile tutar. | `RunnerOutfitV2_0..7.prefab`, `CharacterVisualBindings.cs`, `CharacterPresentation.cs` |
| Şemsiye | 8 panelli kubbeli kanopi (kırmızı-beyaz varsayılan / sarı-beyaz alternatif), sap, J kulp; kapalı hali bastonu gibi aşağı sarkar. | `UmbrellaV2_*.prefab`, `UmbrellaAppearanceRoot.prefab` |
| Evden çıkış | `EntryStage` üzerinde iki katlı ev: kapı boşluğu ve sıcak ışıklı iç mekân, pencereler (bazıları ışıklı), kiremit çatı/baca, kapı üstü tente, kapı lambaları, sundurma, saksılar. Ready: karakter başlangıç çizgisinin 7 m gerisinde kapının önünde bekler. Başla: 0,35 sn hızlanıp 4,6 m/sn ile koşarak çizgiye gelir, kapı kapanır, şemsiye açılır. Yalnız VisualRoot ofseti; gövde/kamera hedefi/skor değişmez. | `RunEntryRoot.prefab`, `RunEntryController.cs` (`stageInReady`, `exitDistance`, `exitSpeed`) |
| Kamera | Ready'de önden (ev + karakter), Başla'da 1,7 sn boyunca yandan yay çizerek arkaya geçer ve tam takip pozunda biter; boost sayfası açıkken karakter sayfanın üstünde kalacak şekilde kadraj yükselir. Takip: (0;4,3;−7,4), FOV 66, lookAhead 3,5. | `RunnerCamera.cs` (`introOrbit` vb.) |
| Atmosfer | Yağmurlu akşam: koyu mavi-gri sis 22–88 m, üç tonlu ortam ışığı, daha sönük güneş; ıslak asfalt/taş parlaklığı; görünür eğik yağmur çizgileri (700 parça, ortak manuel saat korunur). | `RunLoop.unity`, `M_RainStreak` |
| Su | Birikinti: yumuşak kenarlı koyu yansıtıcı su + ortak saatle ilerleyen yağmur halkaları (`PuddleRipples`). Sıçrama perdesi ve damlalar saydam beyaz-mavi. | `PuddleArtV2.prefab`, `PuddleRipples.cs`, `WaterCurtain.mat` |
| Arayüz | Lilita One (OFL) yazı tipi, yuvarlatılmış panel/hap düğmeler, sarı ana düğmeler. Ana ekran saydam (ev ve karakter görünür), büyük OYNA. Boost seçimi alt sayfa (karakter önizlemesi üstte). Kompakt HUD: can çubuğu, mesafe, yuvarlak duraklat, altın rozeti; menülerde HUD gizlenir. Devam kartı arkadaki kayıp kartını kapatır. | `BuildUI.cs` stil geçişi, `RunFlowController.cs` (`gameplayGroups`, `preparationGroup`), `HealthHudView.cs`, `BoostPreparationView.cs` |
| S21 açık testleri | Önceki oturumun RED bıraktığı 4 test: ayarlar açıkken eski giriş/hazırlık iptali reddi, yeniden etkinleşmede ayar kilidi, sakin pencere altınlarının en kısa 3 sn temiz pencereye sığması (başlangıç QuietStart+0,42). | `RunFlowController.cs`, `RunBoostController.cs`, `RunCoinController.cs` |

## Üçüncü taraf varlıklar (hepsi CC0, OFL yazı tipi)

`StayDry/Assets/StayDry/ThirdParty/README_TR.md` ve her klasördeki `License.txt`. Kaynak arşivler `ArtSource/ThirdParty/` altında (Unity dışı). Yazı tipi: Lilita One, SIL OFL 1.1 (`Art/Fonts/OFL_LilitaOne.txt`).

## Tekrar üretim

Görsel üreticiler `StayDry/AgentScripts/` altındadır (Assets dışı, derleme tetiklemez): `ArtKit.cs` + `BuildStreet / BuildEnv / BuildVehicles / BuildCharacter / BuildUmbrella / BuildHouse / BuildFX / BuildUI`. Çalıştırma: `AgentScripts/run.sh BuildStreet.cs BuildStreet.Street` (Unity editörü açık, unity-pipeline bağlı). Sahne içindeki prefab örneklerine bileşen düzeyi değişiklikte `PrefabUtility.RecordPrefabInstancePropertyModifications` gerekir; aksi halde yalnız RectTransform kaydedilir.

## Doğrulama (PC Editor, Unity 6000.3.28f1)

- EditMode **343/343**, PlayMode **120/120** geçti (önceki 4 S21 RED testi dahil).
- Konsol: 0 hata / 0 uyarı.
- Gerçek sahne soak: girdisiz 100,9 aktif sn koşu → can 0 → Lost/devam kartı; yol 50/50, çevre 17/18, birikinti 4/10 havuzda sınırlı, 1 origin kayması, 0 hata.
- Ekran görüntüleri (540×960): `docs/evidence/S21G/01..06`.

## Açık kalanlar

- Fiziksel Android/iOS telefon, release build, FPS ölçümü (S01/S24) yapılmadı.
- İnsan oynanış/his onayı (S23) yapılmadı; kamera/çıkış hızı değerleri öneridir.
- Motosiklet tamamen prosedürel + oturan Quaternius sürücüdür; final model değil.
- Karakter Quaternius "Animated Human" low-poly modelidir; yağmurluk doku renk değişimi + basit ek parçalar (çizme/şapka) final kıyafet modeli değildir.
- Ses tarafına yeni klip eklenmedi (S20'deki 11 WAV aynı).
- Commit/push yapılmadı.

## Ek düzeltme — 26 Kasım (2. tur)

- **Scene görünümü:** `StreetRoot` (EditorOnly önizleme) eski sanatın açılmış (unpacked) kopyalarından oluşuyordu; prefab güncellemeleri ona yansımıyordu. Yeni `StreetSegment` (34) ve `EnvironmentSegment` (10, farklı cephe varyantları) prefab örnekleriyle yeniden kuruldu, önizleme collider'ları kapalı; çalışma anında `EndlessWorldController` yine gizler. Ev (`EntryStage`) edit modunda görünür. Scene görünümünde UI katmanı gizlendi (büyük siyah tuval). `EnvironmentArtV2`/`CarArtV2` prefablarında yalnız ilk varyant açık; çalışma anında `RandomVariant` seçer. (`AgentScripts/FixPreview.cs`)
- **Kıyafetler yeniden tasarlandı:** Yağmurluk, kapüşon, çizme ve spor ayakkabı karakterin kendi skinned mesh'inden bölge seçilip normal yönünde şişirilen ve aynı kemiklere bağlı "kabuk" mesh'ler; animasyonla birlikte bükülür. Yağmurluk: sarı parlak, uyluk ortasına kadar etek açılımı, yansıtıcı gri bant ve kol manşetleri, şapka yokken kapüşon. Çizme: kırmızı lastik, krem kıvrık konç, koyu taban. Ayakkabı: beyaz üst, turkuaz taban, koyu şerit. Şapka: arkası uzun ve sarkık sou'wester, koyu bant (çift yüzlü materyal). (`AgentScripts/Gear.cs`, `BuildCharacter.cs`)
- **Şemsiye boostları kaldırıldı (kullanıcı kararı):** `BoostSelection.IsOffered` yalnız yağmurluk/çizme/şapka; şemsiye yan koruma/kısa bekleme seçilemez, hazırlık sayfasında 3 satır, mağazadan iki stok ürünü kaldırıldı. Şemsiye artık her koşuda temel %70 koruma ve normal bekleme kullanır. Kayıt şeması (5 stok alanı) geriye uyumluluk için korunur; eski şemsiye stokları yok sayılır. İlgili testler yeni kurala göre güncellendi.
- Doğrulama: EditMode 343/343, PlayMode 120/120. Ekranlar `S21G/07_Kiyafet_OnArka.png`, `08_UcBoost_Kosu.png`, `09_SceneOnizleme.png`.

## 3. tur — zorluk, su, şemsiye, kamera, performans (26 Kasım)

| Konu | Değişiklik |
|---|---|
| Su rengi | Birikinti `M_PuddleWater` koyu griden ölçülü maviye (0,17/0,33/0,50 + hafif emisyon); sıçrama perdesi ve damlalar mavi-beyaz. |
| Şemsiye V3 | Kumaşı kaburgalar arasında sarkan kubbe, dalgalı kenar, beyaz kenar biyesi, koyu iç yüz, görünen kaburga/gergi telleri, uç süsü ve bükülmüş ahşap J sap; kapalı hâli yıldız kesitli katlı kumaş. Tek mesh'e birleştirildi. |
| Şerit değişimi | Kayma yerine: karakter yeni şeride doğru ~28° döner (çapraz koşu), ~8° yatar ve 0,28 sn içinde 7,5 cm sıçrar (yalnız görsel `leanRoot`). |
| Kamera | `RunnerCamera.lateralFollow=0.3`: kamera oyuncunun yan konumunun yalnız %30'unu izler; sol/sağ şeritteyken karşı yol görünür. FOV 68, uzak düzlem 95 m. |
| Su yayı | `SplashWaveView` dikey perde yerine eğik atış yayı: tekerlekten (kaldırımdan 0,75 m dışarıdan) çıkar, yürüme yolu üstünde tepe yapar, menzilin 0,9 m ötesine düşer; ön kenar fiziksel temas cephesiyle aynı hızda (hasar anı aynı). Damlalar kendi yaylarında uçup düşer. |
| Zorluk (`s22-dense-v1`) | Araç uyarı/varış süresi 4,0→3,15 sn (2,2 sn görünür uyarı kuralı korunur), olay aralıkları <45 sn 2,8–3,6 / <90 sn 2,2–2,9 / sonrası 1,8–2,4 sn, iki dalga arası temiz süre 2,0→1,5 sn (`EncounterSafety.RecoverySeconds`), ilk olay 6,5–9 sn. Önceki su bittikten sonra karşı yolda motosiklet bekletilmeden gelebilir. Ölçüm (20 dk iz): 226→~291 olay; dakikada ilk 45 sn 8→12–15, sonra 11,5→14,7. Girdisiz oyuncu 101→69 sn'de ıslanıyor. Hasar/menzil/rezervasyon/ilk minibüs ≥45 sn/sakin pencere aynı. |
| Altın | `RunCoinController.roadLines`: sakin pencereler dışında her 3,5–6 sn'de 7'li altın dizisi; yaklaşan bir dalga varsa dizi o dalgadan kaçılan şeride konur (yol gösterir). 45 sn'de 6 dizi (önce 1–2). Ödül hash'i tehlike RNG'sine dokunmaz. |
| Performans | Sokak yüzeyi 4 m davranış parçasından 12 m çevre parçasına taşındı ve tek mesh'e birleşti (renkli parçalar tek palet materyali); cephe varyantları/props tek mesh; bina gölgeleri kapalı (oyuncu/props açık); motosiklet ve şemsiye parçaları birleşti; damlalar 8 üçgenli mesh, gölgesiz; gölge mesafesi 50→30 m; yağmur 700→480 parça; karakter SMR `updateWhenOffscreen` kapalı. Editör ölçümü: ~996 → ~576 batch. |

Doğrulama: EditMode 343/343, PlayMode 120/120 (yoğunluk/uyarı/varış süresi testleri yeni sabitlere bağlandı), konsol 0/0, 70 sn soak 17 olay / 0 uyarı kaybı / 0 hata. Ekranlar `S21G/10_*.png`, `11_*.png`. Telefonda FPS ölçümü hâlâ yapılmadı.

## 4. tur — su menzili düzeltmesi ve fanla kurutma (26 Kasım)

| Konu | Değişiklik |
|---|---|
| Su menzili | Kullanıcı: "zorluk araç sıklığı olmalıydı, su sıçratma mesafesi değişmiş". Fiziksel menzil/hasar tablosu hiç değişmemişti (motor 1,1 m, otomobil 2,2 m, minibüs 3,3 m); ama 3. turdaki eğik atış yayı suyu **görsel olarak** menzilin 0,9 m ötesine düşürüyordu (motor suyu orta şeride uzanıyor gibi görünüyordu). `SplashWaveView` artık tam fiziksel menzil sınırında yere iner (Overshoot kaldırıldı, damla yayları ≤ menzil, tepe yüksekliği kısa yaylarda sınırlandı). Yeni PlayMode testi `DropletsNeverLandBeyondThePhysicalReach` eski hâlde kırmızı, şimdi yeşil. |
| Araç sıklığı | 3. turdaki artış korunuyor: 20 dk izde 4 tohumda 291–295 olay, **dakikada ~17 araç** (motor çifti 2 sayılır), 154–179 otomobil/minibüs. Engel ölçümü: avgLease 3,5 sn ve en büyük bekleme nedeni `RoadsBusy`; otomobil/minibüs iki yolu araç çıkana + dalga bitene kadar rezerve ettiği için (kilitli adalet kuralı) tek tek olaylarla yaklaşık 3,5 sn/olay tavanına yakınız. Daha fazlası için rezervasyon kuralını gevşetmek veya desen ağırlıklarını değiştirmek gerekir; kullanıcı onayı olmadan yapılmadı. |
| Fan | `FanPresentation` ~2,2 kat büyüdü (≈1,5 m, rotor merkezi ≈1,3 m), pervane+göbek `Rotor` pivotuna alındı ve faz saatiyle döner (`FanRig.Pose`, duraklatınca durur). Fan karakterin **önünde** (sağ-ön, `FanRig.Offset=(1,05;0;1,7)`, şemsiye kapatmasın diye hafif sağda) ve yüzü karaktere dönük. Rüzgâr parçacığı fan başından karaktere eser (açık mavi rüzgâr çizgileri), karakterin üstünden geriye su damlaları uçar. Fan paneli karakteri kapatmasın diye üstte. |
| Kurutma animasyonu | Fan süresince görsel kök (`leanRoot`) ~10 cm yükselir (0,5 sn yumuşak çıkış, hafif ±1,2 cm salınım, bitişten 0,05 sn önce yere iner). Oyuncu kökü/collider/kamera hedefi/şemsiye pivotu hareket etmez. EditMode testi: tepe 9,8–11,5 cm, başta ve sonda 0. |

Doğrulama: EditMode 345/345, PlayMode 121/121, konsol 0/0. Fan ekranı `S21G/12_fan_onden_kurutma.png` (elmas harcamadan saf Fan durumuyla PC önizleme). Gerçek elmasla devam akışı mevcut ContinueRuntime testleriyle doğrulandı; telefonda görülmedi.
