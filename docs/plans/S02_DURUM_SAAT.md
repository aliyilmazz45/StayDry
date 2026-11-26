# S02 uygulama planı

Şartname: PROJE_PLANI.md S02 ve 15.1. Kullanıcı mevcut sanatın geçici kullanımını ve S02'ye devamı onayladı. Ek tasarım/onay turu gerekmiyor.

Amaç: görünümden bağımsız koşu durumu ve tek aktif saat. Unity 6000.3.28f1, mevcut paketler korunur. Runtime C#, testler Unity Test Framework 1.6.0, test paneli uGUI 2.0.0.

- [x] Assets/StayDry/Runtime/Run: saf RunSession + RunState; Ready/Entering/Running/Paused/Lost/Fan/Results. Yalnız Running aktif saati ilerletir; giriş/fan kendi durum süresini ilerletir; pause ikisini de dondurur. Pause girilen duruma döner; fan zamanı aktif saate yazılmaz. Yeni koşu kimliği, saat ve tek-devam bayrağı sıfırlanır. Geçersiz komut yan etkisizdir.
- [x] Ayrı runtime/test asmdef ve davranış testleri; önce boş API ile kırmızı test kanıtı, sonra uygulama ve yeşil test kanıtı.
- [x] RunSessionController tek Update sahibidir; dış sistemlere bir RunStep olayı verir (ActiveDelta=0 duraklama/giriş/fan/kayıp/sonuç). Tüketiciler trafik/hasar/zorluk için bu saati kullanır. Tick sırasına bağlı birden çok sayaç kurulmaz. Core içinde mesh/prefab/Animator/asset yolu bulunmaz.
- [x] SessionRoot prefabı ve ayrı S02_SessionCheck test sahnesi. UGUI test paneli düğmeleri yalnız durumları sınar; final menü/HUD veya para harcayan devam sistemi değildir. SampleScene ve ArtGallery korunur. S03 gerçek Player, VisualRoot, kamera ve sokak davranış köklerini kurar.
- [x] Editor testleri, Play Mode'da gerçek kare ilerlemesi/aktif saat, pause ve yeniden başlatma; GUID/script denetimi. Sonuçları docs/evidence/S02 altında kaydet.
- [x] Ana planı S02 DONE / sıradaki S03 yap; sanat iyileştirmesi ertelendi. ArtSource devam notunu düzelt.

Ruling: Görselleri şimdi yeniden üretme; kullanıcı geçici kullanım seçti. Model adı/alt nesne indeksiyle Find yapılmaz. Yeni karakter rig/tutuşu ve yol ölçüsü daha sonra ilgili sözleşmeye uyarlanır; farklı boyuttaki her model kendiliğinden uyumlu kabul edilmez.

Kapsam dışı: gerçek hareket, hasar, trafik, fanın can/cüzdan işlemi, controller, final sanat, Android build. Mevcut değişiklikler ve sanat dosyaları korunur; Git geri dönüşü dc16a5a ve yerel ara teslimler, bu görevde yalnız yeni StayDry runtime/test/scene dosyaları eklenir.

Son inceleme: 17 EditMode + 3 PlayMode, gerçek sahne ve 665 dosyalık GUID denetimi geçti. Bağımsız inceleme kritik/önemli kusur bulmadı. Profildeki 9 eski eksik-script alt nesnesi yedekle temizlendi; geçerli ayarlar aynı. S02 tamamlandı; sonraki S03.
