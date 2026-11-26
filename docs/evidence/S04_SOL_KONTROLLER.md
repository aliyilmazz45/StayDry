# S04 — soldaki iki kontrol ve şemsiye yön girdisi

22 Kasım 2026. Mevcut Unity6000.3.28f1, uGUI2.0.0 ve Input System1.20.1 kullanıldı; paket/sürüm yükseltilmedi. Önceki sahne docs/evidence/S04/before içinde korunur.

## Uygulanan yapı

- `InputOwnershipState`: Unity bağımlılığı olmayan hareket/şemsiye pointer sahipliği ve kaynak önceliği. İki ayrı parmak eşzamanlı kullanılabilir; bir pointer iki alanı ele geçiremez. Başka parmak mevcut sahibini değiştiremez. Her kanalda basılı dokunma klavyeden önceliklidir; merkezde tutulan dokunma da önceliğini korur. Boş klavye touch'ı sıfırlamaz.
- Hareket ölü bölgesi .18. Şemsiye ekseni [-1,+1], merkez .15, yana giriş .35 ve merkeze dönüş .25 eşikleri; ters tarafa .3'e geçilirse eski yan yön korunmaz. Görsel açı sürekli, signed yan yön tektir. Bunlar başlangıç tuning değerleri, hasar yüzdesi formülü değildir.
- `RunInputRouter` kaynakları tek komutta birleştirip mevcut `RunnerController.SetMoveInput` girişine verir; ikinci hareket/oyun saati eklenmedi. Klavye köprüsü artık doğrudan oyuncuya yazmaz. WASD/oklar hareket, Q/E şemsiye; mevcut pause/restart komutları korunur.
- Pause, koşu aşaması değişimi, restart, focus kaybı, disable/cancel sahiplikleri temizler. Eski Drag yeniden sahiplenemez; yeni Down gerekir. Klavye reset/kaynak disable sonrası fiziksel nötr görmeden yeniden kurulmaz. Kontrol dışına/ekran dışına bırakma Up olayı sahibini temizler. Focus kaybında uygulamanın otomatik ileri koşusunu ayrıca durdurma kuralı eklenmedi; S02 uygulama pause olayı kendi pause'unu yönetir, yön girdileri temizlenir.
- `TouchMovementControl` ve `TouchUmbrellaControl`: uGUI pointer olayları. Hareket alanı sol altta, yatay şemsiye barı onun üstündedir. Her biri yalnız başlangıçta aldığı pointer'ı işler. Alan dışına sürükleme clamp edilir. Taban/track, thumb ve metin görselleri davranıştan ayrıdır.
- `LeftControls.prefab`: SafeAreaControls ile güvenli alana yerleşim ve dar ekranda ölçek. 540x960 adayında hareket hit alanı x26/y38/156x156; bar x22/y251/208x82. Alanlar ayrı ve ekranın sol yarısındadır. InputSystemUIInputModule installed enum `SingleMouseOrPenButMultiTouchAndTrack` ile çoklu touch açık, UI klavye navigasyonu kapalıdır.
- `Umbrella.prefab`: sabit UmbrellaRoot/TiltPivot/VisualRoot ve mevcut UM01 görseli. Grip offset -.19m; input görünümü ±50° z eğimi verir. Görsel kapalı UM02 ile değiştirilirken pivot/koşu/yön/grip offset korunmuştur. Model adı/çocuk sırası runtime bağlantısı değildir.

## Sınır

Bu görev şemsiye **girdisini ve eğilme görünümünü** kurar. Beş saniyelik yan tutuş, kullanım bazlı bekleme ve yönlü koruma/hasar **S06** durum makinesinde bağlanacaktır; şu anda yapılmış sayılmaz. Can/ıslaklık HUD döngüsü sıradaki S05'tir. Şemsiye el tutuşunun final animasyon uyumu S19 işi olarak kalır.

## Kontrol kanıtları

- İlk11 saf input testinde9 beklenen başarısız görüldü; uygulama sonrası geçti. Klavye kaynağı disable/yeniden enable için ek regression önce eski held komutu yakaladı, explicit disarm ile düzeltildi. S02/S03 ile birlikte43 EditMode testi geçti.
- Önceki6 ve yeni4 PlayMode pointer testiyle toplam10/10 geçti: iki parmak, yanlış ID, boş keyboard, merkez önceliği, dışarıda Up, pause/resume/restart, cancel/disable, focus kaybı ve aynı ID'li mouse button ayrımı.
- Gerçek RunLoop Canvas'ında iki sentetik EventSystem pointer'ı (101/102) hareket x=-1 ve şemsiye axis=+1 verdi. Klavye sıfır gönderirken sahiplikler korundu. Gerçek oyuncu lane0/x=-1.1 oldu, şemsiye TiltPivot z=310° (sağa50°) eğildi. Dışarıda bırakınca iki sahiplik ve eksen temizlendi. Bunlar gerçek telefon dokunması değildir.
- Gerçek Canvas raycast ve geometri kontrolleri: 540x960, 360x800, 320x960, 960x540. Hepsinde iki hit alanı solda, ayrı ve mevcut Screen.safeArea içinde; raycast doğru MovementController/UmbrellaBar hedeflerine geldi. Bu, oyunun yatay desteğinin tamamlandığı iddiası değildir; dar/alçak görünüm sınaması yapıldı. Dikey540x960 görünüm geri getirildi.
- Bağımsız inceleme PC'de aynı pointer ID'sini kullanan sağ tuşun Up/Drag olayının sol tuş capture'ını bozabildiğini buldu. Ek regression önce başarısız oldu; iki handler'a Drag/Up sol button filtresi eklendi ve tüm10 PlayMode testi geçti. Başka önemli bulgu bildirilmedi. Test eklenirken bu Unity'nin NUnit sürümünde olmayan Assert.Multiple kullanımı standart Assert API'sine çevrildi; son derlemede hata yoktur.

Fiziksel telefonda sol el erişimi, gerçek iki parmak ergonomisi, notch/device safe area ve donanım çoklu dokunma **doğrulanmadı**. Kullanıcının Android cihazı yok; PC geliştirme istisnasıyla ilerlenir, cihaz kontrolü S01/S24 açık kalır. `leftSideErgonomicsUnverified` true kalır. Kontroller kullanıcının kararı olmadan sağa taşınmadı.

Ham kanıtlar docs/evidence/S04 klasöründe; Controls.png Play Mode görüntüsüdür. VERIFICATION_SUMMARY.json:43 EditMode,10 PlayMode,740 meta/script dosyasında0 hata/0 uyarı. Son sahnede tek inputRouter, iki kontrol ve eksik script=0; Play Mode durmuş, sahne kaydedilmiş. Geçici auto-tick/background ayarları kapatıldı. Son kontrol turunda yeni konsol hatası yok; önceki geçici derleme kaydı silinmedi. Bu turda commit/push yapılmadı. S04 PC işi DONE, sonraki S05.
