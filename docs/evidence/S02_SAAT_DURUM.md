# S02 — Koşu durumları ve ortak aktif saat

Tarih: 22 Kasım 2026. Unity 6000.3.28f1, URP 17.3.0, Input System 1.20.1, Test Framework 1.6.0. Sürümler/paketler değiştirilmedi.

## Yapılan iş

- `Assets/StayDry/Runtime/Run/RunSession.cs`: Unity ve model bağımlılığı olmayan durum/saat sahibi. Ready → Entering → Running; Running → Lost → Fan → Running veya Lost → Results. Entering/Running/Fan duraklatılıp aynı aşamadan sürdürülür.
- Yalnız Running aktif koşu saatini ilerletir. Giriş ve fanın ayrı durum süresi vardır; duraklama ikisini de dondurur. Kayıp ve sonuçta aktif zaman işlemez. S18'in para/can işlemi henüz yok; BeginFan öncesi ödeme doğrulaması o görevde bağlanacak. Tek koşuda ikinci fan geçişi reddedilir.
- Yeni koşuda yeni Guid, sıfır süreler ve kullanılmamış devam bayrağı; RunStarted olayı gelecekte mesafe/karşılaşma/cüzdan gibi koşu verilerini tek noktadan sıfırlatır. Fan aynı koşu kimliğini korur.
- `RunSessionController`: tek Update sahibi; `RunStep` olayındaki ActiveDeltaSeconds, hareket/trafik/zorluk/hasarın kullanacağı tek ilerleme girdisidir. PhaseDeltaSeconds yalnız giriş/fan sunumu için kullanılabilir. Hiçbiri modele, mesh adına, çocuk sırasına veya Animator'a bağlı değildir. Time.timeScale değiştirilmez.
- `Assets/StayDry/Prefabs/SessionRoot.prefab` ve `Assets/StayDry/Scenes/RunLoop.unity`: bağlı servis ve 9 düğmeli geçici uGUI kontrol ekranı. Yeni Input System UI modülü kullanılır. Bu ekran final menü/mağaza veya oynanabilir koşu değildir. Örnek sahne ve ArtGallery korunur. Yeni sahne build listesine zorunlu olarak eklenmedi.

## Görsel değişimi sözleşmesi

SessionRoot ortak oyunu yönetir ve görünüm içermez. S03/S06/S08/S09'da oluşturulacak Player/Umbrella/Vehicle/StreetSegment davranış kökleri SessionRoot referansı taşır; model yalnız kendi VisualRoot altına atanır. Collider, hareket yönü, kamera hedefi, giriş/çıkış ve şemsiye pivotları görselin çocuk sırası/isimlerinden bulunmaz. Görsel prefab ve gerekiyorsa yerel ölçü/offset değişir; koşu kimliği/saat/skor sıfırlanmaz.

Farklı karakterin rig/animasyon/kıyafet uyumu, araç uzunluğu ve yol birleşim ölçüsü ayrıca doğrulanır. Her rastgele mesh'in otomatik uyumlu olacağı söylenmez. Bu görev gerçek araç/yol davranış prefablarnı henüz kurmaz; ilgili görevlerde aynı ayrım uygulanacak. Bugünkü dosyalarda bu sistemleri modele bağlayan kod yoktur.

## Doğrulama

- API iskeletiyle ilk koşuda 17 EditMode testi: 16 beklenen başarısız, 1 başarılı. Uygulamadan sonra **17/17 başarılı**. Giriş/fan zaman ayrımı, duraklama ve aşamaya dönme, tek devam, restart/kimlik/sayaç sıfırlama, geçersiz geçişler ve NaN/negatif/sonsuz zaman girdileri sınandı.
- **3/3 PlayMode testi:** gerçek karelerde tek saat, pause sırasında test mesafe/hasar tüketicilerinin durması, VisualRoot alt nesnesi değiştirilince koşunun korunması, yeni koşu olayında tüketici sıfırlama. Testlerdeki mesafe ve hasar tüketicileri kontrol amaçlıdır; S03/S05 oyun sistemleri uygulanmış sayılmaz.
- Gerçek RunLoop sahnesinde 9 düğmenin kalıcı hedefleri doğrulandı; Yeni koşu/Girişi bitir/Devam/Yeniden başlat bağlantıları çalıştırıldı. Frame wait: 2058 → 2074, met=true. Pause sırasında 3587 → 5484 kareleri arasında aktif süre tam olarak 12.983637892641127 sn kaldı. Fanda da aktif süre değişmedi; restart süreleri 0, yeni Guid ve kullanılmamış devam bayrağı verdi.
- Derleme hatası/uyarısı yok. Son konsolda bu işin kırmızı test aşamasından sonraki cursor 41'den itibaren yeni hata yok. Testler sonrası otomatik tick ve background override kapatıldı. RunLoop sahnesi açık, Play Mode durdurulmuş halde bırakıldı.
- Tam proje meta/script denetimi: **665 dosya, 0 hata, 0 uyarı** (`guid-check.json`). İlk geçiş mevcut DefaultVolumeProfile içindeki dört eksik GUID'yi gösterdi. Eski Git kaydında da bulunan, profile bağlanmayan toplam 9 eksik-script alt nesnesi Unity'nin `AssetDatabase.RemoveScriptableObjectsWithMissingScript` API'siyle temizlendi. Önce profil/metası yedeklendi; 19 geçerli bileşenin JSON ayarları ve profil GUID'si önce/sonra aynı kaldı (`profile-cleanup.json`, `profile-backup/`). Kullanılan efekt ayarları değiştirilmedi.
- Ham kayıtlar `docs/evidence/S02/` içinde; ekran görüntüsü `RunLoop.png`. Kontrol ekranı dikey 540×960 Game View'da incelendi. Paket/Editor sürümü yükseltilmedi.

Sıradaki görev **S03**: geçici mevcut modellerle kısa sokak, Player/VisualRoot, kamera hedefi, otomatik ileri hareket, üç şerit ve sınırlı ileri/geri offset. Sanat iyileştirmesi kullanıcı kararıyla ertelendi. Android derleme/cihaz testi yapılmadı; S01'in açık kısmı korunur.
