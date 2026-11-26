# Kuru Kal v01 — model, görsel ve ses paketi

22 Kasım 2026. Bu dosya üretilmiş dosyaları ve gerçek devam noktasını açıklar.

## Nereden açılır?

- `ArtSource/INDEX.html`: bütün model önizlemeleri, kıyafet ıslaklıkları, düzenlenebilir SVG ikonlar ve dinlenebilir sesler. İnternet/hesap gerekmez.
- `ArtSource/Models_v01`: 45 ayrı model ailesi; her birinde `.blend`, `.fbx`, `.glb` ve gerçek modelden PNG. Blender kaynağı düzenlenebilir. FBX Unity içindir; GLB için ek bir Unity paketi kurulmadı.
- `StayDry/Assets/StayDryArt_v01/Scenes/ArtGallery.unity`: Unity içinde modellerin dizildiği ayrı inceleme sahnesi. Çalışan oyun sahnesi değildir.
- `StayDry/Assets/StayDryArt_v01/Prefabs`: 45 temel görsel prefab, 36 ıslaklık varyantı, 8 alternatif renk ve 6 parçacık efekti prefabı; toplam 95.
- `Deliverables/KuruKal_ArtPack_v01.zip`: kaynaklar, görseller, sesler, raporlar ve Unity varlıkları. İlk ara teslim ZIP'i ayrıca korunur.
- `Deliverables/KuruKal_ArtPack_v01.unitypackage`: aynı Unity varlıklarını GUID bağlantılarıyla başka projeye almak için. Mevcut projeye zaten eklenmiştir; tekrar import etmek gerekmez.

## İçerik

| Aile | Üretilen içerik |
|---|---|
| Karakter | Seçilen kırmızı üstlü A karakterinin 3D gövde adayı; ortak iskelet; 8 şapka/yağmurluk/çizme kombinasyonu |
| Giyilebilir | Ayrı yağmurluk, çizme çifti, şapka; materyal bölgeleri; açık ve kapalı şemsiye |
| Islaklık | Kuru temel durum + %25/50/75/100 materyal varyantları; 8 kombinasyonda toplam 40 önizleme |
| Hareket | 10 başlangıç klibi: Idle, Run, StepLeft, StepRight, ShortBackstep, ForwardAdjust, WetReaction, Defeat, FanRecover, DoorExit |
| Araçlar | Otomobil, minibüs, motosiklet ve sürücü; ayrı teker/parça nesneleri |
| Yol | Asfalt, üç şeritli orta yaya yolu, düz/iç/dış/uç bordür, oluk, gider, üç birikinti şekli |
| Çevre | Üç ev cephesi, iki dükkân, kapı, pencere, tabela, tente, lamba, bank, çöp kutusu, saksı |
| Eşyalar | Altın, elmas, ayrı pervaneli fan |
| Efekt | Sıçrama mesh taslağı; yağmur, damla, halka, sıçrama, rüzgâr, parıltı PNG ve parçacık prefabları |
| UI | 24 şeffaf PNG + SVG kaynak; boostlar, para, fan, düğmeler, controller ve şemsiye barı parçaları |
| Ses | 11 sentezlenmiş başlangıç WAV; yağmur/fan döngüsü, araçlar, adım, sıçrama, şemsiye, altın ve UI |
| Tasarım | Tam ekipmanlı karakter, üç araç ve sokak için 5 konsept PNG; onaylı karakter görünüşleri korunur |

## Değiştirilebilirlik

Temel prefab kökü model kimliğini tutar; görüntü `VisualRoot` altındadır. Davranış, can ve hasar kodu modele gömülmedi. İskeletli kıyafetler aynı kemik adlarıyla hazırlanmıştır. Unity'deki mevcut birleşik görseller görünüm adaylarıdır; final oynanış prefabında tek gövde/ortak rig ve ekipman slotları kullanılacak. Sekiz kombinasyon sekiz farklı kişi değildir.

Islaklık kopya insan modeli gerektirmez: materyaller koyulaşıp parlaklaşır; geometrinin kimliği korunur. Varyant prefabları bu görünümleri incelemeyi kolaylaştırır. Islaklık parametresinin can ve fanla çalışma anında sürülmesi S05/S18/S19 bağlantılarında yapılacaktır. Kontroller solda kalır; bu üretim UI kontrol kodu eklemez.

## Doğrulama ve kalite sınırı

`VALIDATION_v01.json` dosya başlıklarını, GLB mesh/skin/animasyon kayıtlarını, ses biçimini ve Unity import envanterini kaydeder. Unity temel prefablarında eksik materyal yoktur. İçe aktarılmış hareket klibi sayısı gerçekten okunmuştur; klip sayısı hareketlerin sanatsal olarak onaylandığı anlamına gelmez.

Bu **ilk üretim geçişidir**. Karakter referansla birebir aynı final kaliteye ulaşmadı. Özellikle el/parmak topolojisi, boyun ve çizme sınırı, rig ağırlıkları, hareket sırasında kıyafet delinmesi, şemsiye el tutuşu ve animasyonların akıcılığı ayrıca düzeltilmelidir. Araç/çevre modelleri de sade başlangıç varlıklarıdır. Şehir önizlemesi gerçek 3D kaynaktan render edilmiştir; oynanış ekran görüntüsü değildir.

Efektler ve sesler başlangıç varlıklarıdır; hasar, trafik, controller veya yeniden doğma sistemine bağlanmış değildir. Yağmur/fan seslerinin döngü hissi ve telefondaki ses/efekt bütçesi oynanarak denenmedi. Android derlemesi ve cihaz performans testi bu pakette yapılmadı. Görsel prefablar henüz collider/pooling/LOD bütçesi onayı almadı; özellikle döşeme ve cepheler birleştirme/instancing geçişi ister.

Karakter gövdesinin Hunyuan kaynak ve bölge lisansı kaydı `ArtSource/Licenses/README_TR.md` içindedir. Dünya çapında yayın için sınırsız lisanslı final model olduğu varsayılmaz. Paket yerel çalışma dosyasıdır, kamuya yayınlanmadı.

## Sonraki çalışma

Aktif sanat alt işi S19: önce karakterin temiz renk/yüzey ve eklem/kıyafet uyumu; sonra koşu, yan adım ve şemsiye tutuşunu animasyon karelerinde doğrulama. Görsel adayları final kabul edilmeden S19 DONE yapılmaz. Normal oyun uygulamasında ilk bağımsız görev S02'dir. S01'in ertelenmiş Android kontrolü hâlâ açık; kullanıcının telefonu iOS olduğundan PC'deki çalışma sürer.
