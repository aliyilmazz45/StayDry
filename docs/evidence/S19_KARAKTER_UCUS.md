# S19 — Karakter bağlantıları ve su uçuş zamanlaması

23 Kasım 2026. Unity 6000.3.28f1 / URP17.3.0 / Input System1.20.1 / Pipeline1.0.1. **PC entegrasyonu doğrulandı. S19 final sanat kabulü IN_PROGRESS; kullanıcı mevcut tasarımları geçici kullanmayı seçti.** Yeni sanat üretilmedi. Sonraki bağımsız uygulama S20 efekt ve ses bağlantılarıdır; final sanatın ertelenmesi bu uygulamaya belgelenmiş bağımlılık istisnasıdır.

## Kullanıcının zamanlama düzeltmesi

Araç suya **0,20 aktif saniye erken** girer. Eski iki kenara aynı anda giriş, su havadayken oyuncunun ilerlemesini hesaba katmıyordu. Üretim EncounterKinematics.CompensateWaterFlight=true: hedef varış spawn+4s, emisyon spawn+3,8s. Birikinti merkezi oyuncunun hedef varış anındaki hız integralinden +1,5m hesaplanır. Araç başlangıcı uzak kenar + ön tampon offseti + 3,8s araç integralidir. Motor/otomobil/minibüs ön offsetleri 1,04/1,83/2,31m kalır. Avans min(0,20,WalkHalfWidth/WaveSpeed). Hasar, erişim, hız8m/sn, dalga kalınlığı ve 12 görsel parça değişmedi. Gelecek olay aralığı plan.LeadSeconds üzerinden korunur; fan ertelemesine aynı avans eklenir, ilk dalga >=6,2s güvenlik sınırı korunur.

Gerçek sahnede ilk motor emisyonunda oyuncu z30,75, yakın kenar31,35; 0,20sn sonra oyuncu31,35. Ön tampon aynı emisyon anında uzak kenar34,35. Hiza hatası <0,000001m. Yakın şeritte savunmasız karakter tek isabette H100→80; merkez şeritte motor hasarsızdır. V3/4,5 ve üç araç için tüm etkilenen şeritler saf temas testiyle kontrol edildi. Daha erken emisyon otomatik ıskalama yaratmıyor. İnsan tarafından son hissiyat kabulü S23'te açık kalır; sayısal eşleşme bu kabul yerine geçmez.

## Karakter ve değiştirilebilir model

Sekiz mevcut CH04 kıyafet modeli RunnerOutfit0..7 görsel prefablarına bağlandı. Raincoat/boots/hat bitleri1/2/4, mask→prefab eşlemesi [0,2,3,6,1,4,5,7]. Hazırlık seçimi görünümü önizler; aktif koşuda giyilen birleşim koşu başında sabittir. Mağaza/paused seçim aktif kıyafeti veya istatistiği değiştirmez. Fan kıyafeti korur, can kapasitesini100'e döndürür.

Her prefab sekiz mevcut klibi taşır: Idle,Run,StepLeft,StepRight,DoorExit,WetReaction,Defeat,FanRecover. CharacterPresentation ortak koşu saatini/mesafesini örnekler; ikinci hareket saati yok. Animator root motion kapalı, klip örneklemesinden sonra model kökünün pozisyon/dönüş/ölçeği korunur. Duraklama kemikleri dondurur. Küçük yağmur kaybı her kare ıslanma tepkisi başlatmaz; >=2can darbe kısa tepki verir.

GripAnchor, şemsiyenin kalıcı TiltPivot'u altında ve görselden bağımsızdır. Sağ kol iki kemikli tutuş çözümüyle bu hedefi takip eder. Karakter kökü, collider, kamera hedefi, UmbrellaPivot ve hareket sahibi değişmez. Runtime kemik/mesh adı araması yok; CharacterVisualBindings açık kök/klip/kol/el referansları taşır. Islaklık CharacterWetnessView ile sağlık oranından MaterialPropertyBlock'a uygulanır; ortak materyal değiştirilmez.

**Yeni karakter modeli nasıl değiştirilir:** RunnerOutfit görsel prefabının iç modelini değiştir; ortak ölçüyü ve taban y=0 hizasını ayarla, CharacterVisualBindings.animationRoot/8clips/upperArm/forearm/hand referanslarını yeni rigden bağla. Player CharacterPresentation içindeki sekiz outfitPrefabs referansını gerektiğinde değiştir. Davranış kökü/collider/CameraTarget/UmbrellaPivot/GripAnchor sabit kalır. Sekiz modeli ayrı hareket sistemiyle çoğaltma. Araç/çevre modelleri mevcut VisualRoot sözleşmesiyle kalır; yeni araç sanatı tanımlı ön tampon sınırına uymalı veya ölçülüp offset verisi güncellenmelidir. S08/S09 araç ve çevre bağlantıları yeniden üretilmedi.

## Doğrulama

- 329 EditMode +100 PlayMode geçti; önceki305+96 regresyon dahil. Zamanlama, poz seçimi, model kökünü sabit tutma, ortak saatte pause, iki kemikli tutuş ve kaçırılmış yeni RunId testleri eklendi. RED kanıtları S19 klasöründe; final sonuçlar edit-final.json/play-final.json.
- Taze salt okunur incelemede bulunan P2: sunum kapalıyken yeni koşu açılınca önceki darbe süresi yeni koşuya taşınabiliyordu. RED testinden sonra observedRun ile sıfırlama uygulandı; final regresyon geçti. REVIEW.md.
- Sekiz outfit ×8klip,192poz örneği/1824skin bake; eksik materyal0/collider0/geçersiz geometri0. Teknik geometri kontrolü sanatsal kalite onayı değildir.
- Gerçek sahnede8maske doğru prefab, koşu kemik değişimi en az9,53°, pause dondurma, sol adım, ıslanma tepkisi, aktif outfit sabitliği, kök/kamera/pivot/collider korunması geçti. Normal tutuş en büyük hata0,00000023m. Fan ortası C100H50; model değişimiyle sağlık/ıslaklık/ortak materyal korunuyor, geri model tutuş hatası0,000067m.
- 24.000×0,05s ortak adımla1200aktif sn/5253,75m/20origin kayması;163plan ve163tamamlanmış karşılaşma/182su/210altın,21isabet,240zemin kontrolü. Hiza hatası oyuncu1,23e-9m/araç3,64e-12m/render1,51e-5m. Havuz50yol/18çevre/10puddle/4araç/2wave; geçmiş sınırlı. Bu20dakika gerçek zaman FPS testi değildir.
- 540×960,360×800,320×960,960×540 gerçek Canvas iki pointer/swipe/sağ alt bar testi geçti. Son oran portre540×960. Fiziksel telefon ergonomisi ölçülmedi.
- Source ve scene flight flagtrue/0,20; Player sunumu ve64klip referansı bağlı, Fan/12parçalısu bağları korundu. Missing script0,1013dosya meta taraması0hata/0uyarı. Console cursor243→248 yeni hata/uyarı0; geçmiş silinmedi. İki ilk QA betiği sırasıyla capture sonrası yanlış ekran beklentisi ve ömrü bitmiş pooled görünümü arama nedeniyle düzeltildi; bunlar oyun kaynak hatası değildi. Son betikler geçti.
- Sahne kayıtlı, Play durmuş, QA profil yolu boş, tick/background kapalı. QA8kombin/harcama gerçek profil yerine S19/native-profile içinde yapıldı. Commit/push yok.

## Açık işler

S19 final eklem/weight/bez kesişmesi, el/yüz/topoloji ve lisans/yayın kalite kabulü ertelenmiş durumdadır; önceki kaynak/lisans notları korunur. Android build/telefon/release/FPS ve S23 insan denge/hissiyat kontrolü yapılmış sayılmaz. Sonraki iş **S20**: mevcut yağmur/su/şemsiye/fan efekt ve seslerini ortak olaylara bağla; yeni sanat üretme veya mekanik hasarı efektlerden yönetme.

Görüntüler: S19/CharacterRun.png, CharacterFan.png, WaterFlight.png. Ayrıntılı ölçümler S19/VERIFICATION_SUMMARY.json ve aynı klasördeki ham sonuçlardır.
