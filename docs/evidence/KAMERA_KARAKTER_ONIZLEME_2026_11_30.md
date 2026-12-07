# 30 Kasım 2026 kamera, karakter ve hazırlık düzeltmeleri

S23 kapsamında uygulama tamamlandı. Güncel Unity Play Mode ve görsel kabulü IN_PROGRESS.

| Ayar | Üretim değeri |
|---|---|
| Koşudaki görsel ölçek | 1,50 |
| Kapı önü görsel ölçek | 1,10 |
| Büyüme geçişi | Girişin 1,10–1,80 saniyeleri arasında smoothstep |
| Şemsiye görsel yüksekliği | Koşuda +0,58 m, aynı geçişle |
| Şerit değiştirirken yatış | En çok 1 derece |
| Şerit değiştirirken yönelme | En çok 4 derece |
| Ana ekran bakış ofseti | (0, 0,45, 0) |

Boyut ve şemsiye ayarı CharacterPresentation üzerinden görsel köklere uygulanır. Kıyafet değişimi, duraklatma, hazırlığa geçiş, Vazgeç ve bileşenin yeniden etkinleşmesi aynı yazarlık ölçeğini kullanır. Hazırlık sırasında önceki koşunun yatış değeri korunur, iptalde tekrar gösterilir. Yeni koşu yatışı sıfırlar.

RunEntryController hazırlık açılışında eski koşunun su dalgası, birikinti, araç, altın ve parçacık Renderer bileşenlerini forceRenderingOff ile gizler. Yalnız bu işlem sırasında görünür olan Renderer bileşenleri geri yüklenir. Nesneler, parçacık durumu ve dalga kayıtları iptal dönüşü için bellekte tutulur. Yeni koşuya başlamak mevcut RunStarted sıfırlama zincirini kullanır. Sahnedeki SplashWorld, TrafficRoot, RunCoinRoot ve RunFeedbackRoot bağlantıları kaydedildi.

Ana ekran kamera bakışı, karakterin başlık ve cüzdan satırının altında, OYNA düğmesinin üstünde görünmesi için ayarlandı. Hazırlık ekranının kendi bakış ofseti kullanılmaya devam eder. ApplyGemini üreticisi yeni alanları ve sahne referanslarını tekrar kurabilecek şekilde güncellendi. Makine okunabilir ayarlar denge-ayarlari.json içinde.

Son kullanıcı testi ilk açılışta hatanın sürdüğünü gösterdi. Kök neden RunnerCamera içindeki hazırlık kadrajı seçimiydi. RunBoostController ilk açılışta IsOpen=true iken RunFlowController ana ekranı gösteriyor. Kamera gizli hazırlığı da açık saydığı için hazırlık bakış ofsetini seçiyordu. Home dönüşü CloseForHome bu bayrağı kapattığından iki açılış farklı görünüyordu. ShowingPreparation artık HomeOpen ve SettingsOpen durumlarını önce değerlendiriyor. İlk açılış ile hazırlıktan ana ekrana dönüş aynı ana ekran kadrajını kullanıyor.

Önceki ölçek ayarı kapı önünde 1,00 olduğu için açılış görüntüsünde karakter büyümüyordu. Şimdi kapı önü 1,10 ve koşu 1,20 olarak ayrı ayrı tanımlı. Beş görsel ayar Player.prefab kaynağına ve RunLoop sahne örneğine açıkça yazıldı. Bileşen devre dışı kaldığında yazarlık ölçeği geri yükleniyor.

Kullanıcının PlayerRoot ölçeğini elle büyütmesi çocuk kamera hedefini ve kapıdan çıkış ofsetini de ölçekledi. Diskteki kaynak kök hâlâ 1/1/1 olduğundan bu değişiklik açık editörün belleğindeydi. RunnerController artık normalizeRootScale alanı açıkken Awake içinde kök yerel ölçeğini 1/1/1 yapıyor. Üretim prefabı, sahne, üretici ve JSON bu davranışı açık tanımlıyor. Yeni regresyon kontrolü 2 kat kök ölçeğini, CameraTarget 1,25 m yüksekliğini, -7 m kapı ofsetini ve 1,20 görsel ölçeği birlikte denetliyor. Bu düzeltme yeni Play oturumu açılırken devreye girer.

## Doğrulama

- Unity 6000.3.28f1'in mevcut Roslyn yanıt dosyaları ve referanslarıyla Runtime, PlayMode test kodu, Editor kodu ve ArtKit/Gear/ApplyGemini birleşimi başarıyla derlendi.
- Blender 5.2.5 ile gerçek AnimatedHuman.fbx koşu klibi örneklendi. Her aday için 60 animasyon zamanı ve üç yatış yönü, toplam 180 poz kullanıldı. Önceki 1,12 ölçek ve 5/20 derece açılarda en büyük yatay yarı genişlik 0,5029 m idi. Seçilen 1,20 ölçek ve 3/16 derece açılarda 0,4893 m oldu. Yürüme şeridinin yarı genişliği 0,55 m. Bu ölçüm kaynak modelindir. Unity'de üretilen kıyafetler, tutuş IK'si ve gerçek render bu ölçümün kapsamı dışında kalır.
- Ana ekranın analitik kamera izdüşümü 9:16 ve 9:20 oranlarında kontrol edildi. Ayak ekran yüksekliği 0,2961, kapı önündeki büyütmeye karşılık gelen 1,98 m baş noktası 0,5348. Bu hesap gerçek ekran görüntüsü doğrulaması yerine geçmez.
- Yeni sahne referanslarının varlığı, beş açık sahne override değerinin prefab ve JSON değerleriyle eşleşmesi, dosya kimliklerinin tekilliği ve git diff boşluk kontrolü geçti. Güncel ayrıntılar Gemini/13_ColdHomeAndSizeReview.json içinde. Önceki ölçüm Gemini/12_PresentationReview.json içinde tarihsel kayıt.
- Üç PlayMode regresyon kontrolü eklendi. Eski su/birikinti/parçacık görünümünü gizleme ve Vazgeç ile aynı koşuyu geri getirme, boyut/şemsiye/yatışın hazırlıkta ve iptalde yönetimi, ana ekran karakter kadrajı kontrol ediliyor. Bu tur testler Unity Test Runner'da çalıştırılamadı.
- Ana ekran testi gerçek RunFlowController ve RunBoostController ile genişletildi. İlk karede HomeOpen=true ve IsOpen=true birlikte kuruluyor. Ardından OYNA, hazırlık ve Ana ekran dönüşünde ilk kadraja eşitlik aranıyor. Önceki yalnız kamera içeren test bu başlatma etkileşimini kapsamıyordu.

## Gerçek engel ve devam

Son kullanıcı kararıyla güncel koşu ölçeği 1,50. Şemsiye görsel yükseltmesi 0,58 m, yatış/yönelme 1/4 derece. Kaynak FBX'in 180 pozunda yarı genişlik 0,5197 m ölçüldü. Kaynak model şerit yarı genişliği olan 0,55 m içinde kaldı. Kıyafetler ve Unity tutuş IK'si bu ölçümün kapsamı dışında. Prefab, sahne override'ları, üretici ve JSON kontrolü Gemini/14_RunningScale150.json içinde. Yukarıdaki 1,20 ölçümleri önceki turun tarihsel kaydıdır.

Masaüstü kontrolünde native pipe bulunamadı. Unity CLI bağlantısı socket 10013 erişim hatası verdi. Açık projede batch denemesi proje kilidiyle durdu. Temp altındaki ayrı doğrulama kopyası mevcut yerel paketlerle başlatıldı, lisans istemcisi WMI erişim reddi nedeniyle başlayamadı ve 300 saniyede sonlandı. Önceki 358 EditMode ve 131 PlayMode geçişi önceki sürüme aittir.

Devam noktası S23. Açık Unity oturumuna erişim sağlandığında güncel üç regresyon kontrolü ve 540×960 gerçek sahnede sekiz kıyafet, dış şeritler, şemsiye tutuşu, duraklatılmış dalga sırasında Yeni koşuya hazırlan, Vazgeç ve ana ekran kadrajı doğrulanmalı. Sonraki görev S24 APK ve cihaz ölçümüdür.
