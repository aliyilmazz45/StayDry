# S20 — Daha okunur su sıçraması, efekt ve ses

23 Kasım 2026. **PC efekt/ses entegrasyonu doğrulandı.** Son görsel/ses kalitesi, insan hissiyatı ve cihaz bütçesi açık; S20 IN_PROGRESS final kabulü korunur. Kullanıcının geçici sanatla devam kararı kapsamında sonraki bağımsız görev S21 arayüz ve akıştır. Yeni karakter/araç/şehir sanatı veya paket kurulmadı; mevcut efekt görselleri ve11WAV kullanıldı.

## Suyun hissi nasıl değişti?

Eski motor suyu(1,1+0,6)/8=0,2125sn içinde bitiyordu.12 küçük sinüs damlası vardı; dünya hasar dalgası bitince görünümü hemen havuza alıyordu. Görüntü çok kısa, kopuk ve aniden kayboluyordu.

Şimdi **üç ayrı kıvrımlı su perdesi ve12damla** var. İlk0,10sn yükselir, görünür tepe sonrası düşer, son%45ömründe küçülerek söner. Her kozmetik görünümün ömrü max(0,9sn,fiziksel ömür+0,55sn): motor0,9sn,otomobil0,9sn,minibüs1,0375sn. Perde tabanı kameradan görünmesi için en çok0,95m genişler; hasar kapsama alanına yeni bir collider eklenmez. Ekran görüntüsünde düz kenar gibi kalan ilk0,35m taslak genişliği bu nedenle artırıldı. Görseller CarRise.png/CarFall.png/RainReadable.png.

Fiziksel su cephesi **8m/sn**,0,20sn araç avansı/3,8sn emisyon/4sn oyuncu varışı, hasar/şerit/menzil/tek isabet kuralları aynıdır. Kozmetik su yere inerken artık tekrar hasar vermez. Mantıksal wave.EndTime ve trafik rezervasyonları uzatılmaz. Görsel ayrı kayıtla kısa süre daha yaşar,32nesne sınırındaki mevcut havuza geri döner. Yeni koşu/Fan temizliği iki kaydı da temizler; origin değişiminde mantıksal merkezden çizilir.

## S20 bağlantıları

RunFeedbackController sahnede tek sunum/ses köprüsüdür. CompletedStep aktif saatini, Fan için phase deltasını kullanır; bağımsız Update/süre/RNG kurmaz. ParticleSystem'lar otomatik karelerde çalışmaz: Play/Pause ile başlatılıp ortak adımda Simulate edilir. Gerçek parçaların üretildiği ve duraklamada yaşlanmadığı kontrol edildi.

- Yağmur:96parça sınırı; görünür ama görüşü örtmeyen ince çizgiler. Oyun kamerasında çok küçük kalan0,18m taslak boyut yerine0,65–0,95m,alfa0,6. Yana eğilme maliyeti hâlâ1ham can/sn.
- Gerçek su teması: savunmasız ıslanma damlaları veya şemsiye/güvenli dönüş korumasında dağılan turkuaz parçalar. Hasar yazıcısı RunHealthController değişmedi. Koruma bilgisi hasardan önce kaydedilir; düşük canın kaybı sınırlandırması sahte koruma sayılmaz.
- Şemsiye yana/merkeze dönüş ve bekleme: kısa ses, merkeze dönüşte küçük damla dağılımı. Hazır/bekleme/yön barı ve yazılı trafik uyarısı sessizde korunur.
- Kuruma: gerçek sağlık artışında en çok aktif saniyede bir küçük açık yeşil parıltı; can hesaplamaz. Fan sırasında rüzgâr, tamamlanınca temizlenme parıltısı ve kısa tamamlanma sesi; Fan çıkışında rüzgâr0parça.
- Altın: gerçek cüzdan artışında küçük sarı parıltı/coin sesi; yeniden enable eski altını tekrar çalmaz. Mevcut UI düğmelerine click sesi bağlandı.
- Araç: motor/otomobil/minibüs için mevcut farklı geçiş sesleri, su çıkış/temas sesi; kaynak tarafına hafif stereo yön. Adım, şemsiye, yağmur ve fan mevcutWAV'ları kullanır. Yeni müzik/AssetStore/harici ses hizmeti yok.

Kaynak RunFeedbackRoot.prefab:6ParticleSystem,toplam üst sınır224parça;8tek-seferlik ses kaynağı+2loop=10AudioSource. Kısa sesler mono/DecompressOnLoad; dalga görseli başına3küçük mesh tekrar kullanılır,Framebaşına mesh/nesne üretimi yok. Shadows kapalı su perdeleri. Her kare profil/disk yazımı yok. Mevcut PlayerProfileController AudioListener.volume **tek genel ses kazanımıdır**; kaynak ses seviyeleri bunun üstüne çarpılır. İkinci globalgain veya profil sahibi eklenmedi; Mixer authoring bu yerel işte yapılmadı. Telefon/hoparlör üzerinde dinleme ve ses dengesi kabulü açık.

## Doğrulama ve sınırlar

- **329EditMode +112PlayMode geçti**, önceki329+100dahil. İlk görünüm testinde2/3 RED; ilk köprü4/4 RED; nativeyağmur/iki inceleme hatası RED→GREEN. Detay REVIEW.md ve ham sonuçlarda.
- Motor/otomobilde üç perde,12damla,collider0 ve korunmuş hiza; otomobil oyuncu hedef hatası2,84e-14m/ön tampon0m,erken0,20sn. Hasar dalgası bitince görsel devam ediyor. Saf testte wave0/visual1,sonrasında visual0/havuz1.
- Native34/68yağmur parçacığı,gerçek14şemsiye parçacığı;pause PS.time/sayaç dondu,audio.isPlaying false/resume true. Profil mute0 vevolume0,4 tek katmanlı uygulandı. Gerçek korumalı motor6ham sonrası yağmur payıyla H93,7. Kuruma parıltısı ve coin olayları işlendi.11klip referansı/uzunlukları ve ses kaynağı liveness kontrol edildi; insan tarafından dinleme testi yapılmadı.
- Gerçek Fan1,25sn:16rüzgâr parçacığı,loopçalıyor,C100H50. Pause donar;devamı Running/H100/W0/rüzgâr0/fanloopkapalı. YarımFan stok/yenikoşu tüketimi oluşturmadı; S18regresyonu da geçti.
- 24.000×0,05sn ortak küçük adım:1200aktif sn/5253,75m/163tamamlanan karşılaşma/182su/210altın/21isabet/20origin. S19 tehlike olayları/hasar ve tüm hiza metrikleri aynı. Ençok2canlıkozmetik/88parçacık;6PS/10seskaynağı sabit. Havuz50yol18çevre10puddle4araç2wave. Bu20dakika duvar saati veya gerçekFPS ölçümü değildir.
-540×960/360×800/320×960/960×540 iki pointer/swipe/bar/raycast/safeArea geçti;son önizleme540×960portre. YeniFX UI üstüne çizilmez. Sessiz durumda yazılı uyarı ve bar korunur. Gerçek cihazergonomisi ölçülmedi.
-1023meta0hata/0uyarı;missing script0;source64karakterklibi/11ses/6PS/224bütçe/10audio bağlı,QAoverrideboş,scene saved/Playstopped/tickbackgroundoff. Console317→412 yeni hata/uyarı0,geçmiş silinmedi. QA profili ayrı S20/native-profile;gerçek oyuncu profiliyle test harcaması yapılmadı. Commit/push yok.

İlk nativeyardımcı, director disable işleminin güvenlik gereği koşuyu pause etmesini hesaba katmadığı için yağmur ilerletmedi; kurulum sırası düzeltildi. Pause sonrası klavye köprüsü taze nötr gerektirdiği için yardımcı nötr adımı eklendi. Bunlar runtime hatası diye sayılmadı. Runtime stoppedPS emisyonu ve inceleme hataları ayrı testlerle düzeltildi.

## Sıradaki iş ve model değişimi

**S21:** mevcut hazırlık/mağaza/kayıp/Fan/HUD üzerine tutarlı ana ekran,sonuç ve ayar akışı; yeni sistem/sanat baştan üretilmez. S19son model/weight/cloth/lisans kabulü ve S20sonFX/ses görselkalitesi kullanıcı kararıyla ertelenmiş IN_PROGRESS kalır. S01/S24Android/telefon/release/FPS ve S23insanhissiyat açık.

Model değişiminde davranış kökü,VisualRoot,CameraTarget,UmbrellaPivot/GripAnchor korunur. RunFeedbackController referansları görsel çocuk adına değil mevcut runner/şemsiye sabit hedeflerine bağlıdır;PSmaterial/11clip/kurulum kaynağındaki referanslar değiştirilebilir. Su perdeleri yalnız sunumdur;artçı görüntüden yeni fizik/hasar çıkarma.

## Başvurulan teknik kaynaklar

Mevcut proje şartnamesi/S19kanıtları; craft-game-floors vfx.md,game-audio.md,game-feel.md; UnityCLI playmode-verification-loop.md; Unity C# rehberi.
[Unity6000.3 ParticleSystem.Simulate](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystem/simulate),[AudioSource.Pause](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/audiosource/pause),[Mesh.SetVertices](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/mesh/setvertices). Yerel sürüm korunur.

Kapsamlı sanat puanı veya bitmiş oyun kabulü verilmedi. Bu oturumda su okunurluğu ve olaygeri bildirimi kameradan önce/sonra incelendi;görsel3aşama/ölçülüömrü ve okunuryağmur,asıltehdityazısını kapatmayan efektlerle teknikPC kabulü geçti. Son hisse kullanıcı karar verir.

Kapsama özel kamera değerlendirmesi (uygulayıcı yorumu): feedback visibility: 3/5 — CarRise/CarFall aşamalarında üç parçalı perde/düşen damlalar okunuyor; ilk ince taslak2/5 idi. Yağmurun ilk taslak boyutu artırıldı. Karakter/ışık/UI stil eksenleri bu efekt düzeltmesinde yeniden puanlanmadı; final sanat ertelenmiş. Bitmiş oyun/playerbuild kabulü verilmedi.
