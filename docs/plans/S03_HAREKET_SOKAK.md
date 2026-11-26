# S03 — hareket, sokak ve kamera uygulama planı

Şartname: PROJE_PLANI.md S03 ve 15.1. Kullanıcı sıradaki görevin uygulanmasını onayladı; mevcut sanat geçici, tekrar tasarlanmayacak. Unity 6000.3.28f1 / URP17.3.0 / Input System1.20.1 korunur.

- [x] Saf RunnerMotion: 3 komşu şerit, .28 sn geçiş; basılı tutma iki şeridi iki geçişle alır; dönüş esnasında hedef atlamaz. Aktif delta ile B+=3*dt; offset [-1.5,+1], geri hızı6, ileri/nötr2. Skor max(0,en uzak mutlak ileri konum), origin görsel kaydırması skoru etkilemez. RED→GREEN EditMode testleri.
- [x] RunnerController, RunSessionController.Stepped tek zaman kaynağına abone. CharacterController yalnız bu motor tarafından hareket eder; collider davranış kökünde; Animator root motion kapalı. RunStarted center/sayaç/offset/input reset. Kamera ve şemsiye için davranış kökünde sabit açık anchor referansları.
- [x] VisualSlot generic görünüm sahibi; prefab/yerel dönüşüm Inspector referansı. Yerine model atama davranış/collider/anchor/saati silmez. CameraFollow ayrı sabit CameraTarget'a bakar; model kemiği/çocuk adı bağımlılığı yok.
- [x] Player ve StreetSegment prefablarnı oluştur; 4m segment, 3.6m yaya yolu, şerit merkezleri -1.1/0/+1.1; iki yanda 3.2m araç yolu. Basit yer collider'ı ayrı; VisualRoot altına mevcut yol/bordür/cephe görselleri. Araç trafiği henüz yok.
- [x] RunLoop mevcut sahnesini koruyarak genişlet. S02 panelini silmeden kapat; daha küçük PC hareket bilgisi ve başlat/duraklat/yeniden başlat kontrolü. Geçici WASD/ok köprüsü SetMoveInput API'sine bağlanır; S04'te soldaki dokunmatik controller ve şemsiye barı aynı mantıksal komutlara bağlanacak. Otomatik kısa test başlangıcı giriş animasyonu değildir.
- [x] Kısa test sokağı sonundan düşmeyi önlemek için yalnız geliştirme sahnesinde 100m'de duraklama; bölüm/varış/ödül veya yeni oyun kuralı değil, S09 sonsuz yol geldiğinde kaldırılacak. Model sınırı/collider örnek ölçüleri tuning önerisidir.
- [x] EditMode ve PlayMode: pause/restart, gerçek geri adım/sınırda ileri koşu, origin/score, iki şerit, sahne collider/kamera bağları, gerçek iki farklı sanat prefabı değiştirme. Kamera/oynanış ekranını görüntüle, kök ve ayak hizasını düzelt. GUID/derleme/konsol kontrolü.
- [x] Plan/dengeler/kanıt/ilerleme güncelle; S03 DONE, sonraki S04. Android cihaz testi ertelenmiş, gerçek trafik/hasar/sonsuz üretim/S11 hızlanması bu işte uygulanmaz.

Kaynak: CharacterController.Move Unity6000.3 API hareket deltasını alır; yerçekimi otomatik uygulanmaz (https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/charactercontroller/move). Bu düz test sokakta aktif dt ile küçük aşağı yapışma deltasını motor verir; fizik/root motion ikinci konum sahibi değildir.

Geri dönüş: değişiklik öncesi kirli sahne kaydedildi; docs/evidence/S03/before/RunLoop.unity.txt kopyasında kullanıcı hali korundu. Önceki sanata ve başka sahnelere dokunma.

Sonuç: 31 EditMode +6 PlayMode başarılı; kamera reset regression RED→GREEN. Gerçek karakter/yol swap ve origin/backstep/score ölçüldü; GUID716/0 hata. Bağımsız inceleme temiz. S03 DONE, sonraki S04.
