# StayDry / Kuru Kal

Android hedefli, yağmurlu şehirde geçen tek oyunculu 3D sonsuz koşu demosu. S20 efekt ve ses bağlantıları PC üzerinde doğrulandı; sıradaki bağımsız iş S21 arayüz ve akış. Android derleme/telefon ve final sanat doğrulaması açık.

## Projeyi açma

Unity Hub → Add project from disk → depodaki `StayDry` klasörü. Unity **6000.3.28f1**, URP **17.3.0**, Input System **1.20.1**, Pipeline **1.0.1**. Oyun sahnesi `StayDry/Assets/StayDry/Scenes/RunLoop.unity`.

Play ile hazırlık ekranı açılır. İstenen boostları seçip Koşuya başla'ya bas. Otomatik ileri koşu; sağ/sol swipe bir komşu şerit değiştirir. PC'de A/D veya sağ/sol oklar; şemsiye sağ alttaki sürükleme barı veya Q/E. Space duraklatır, R hazırlığı açar. İleri/geri controller yoktur.

Hazırlıktaki **Mağaza** düğmesiyle tek koşuluk stok ve kalıcı görünüm alınır. Ürün fiyat/adedi ayrı onay penceresinde görünür. Stok almak boostu seçmez; görünüm satın alındıktan sonra Seç ile kullanılır. Varsayılan görünüm ücretsizdir.

Şemsiye yandayken yağmur saniyede1can götürür; toplam yan bütçe5sn. Altın, elmas, stok ve görünüm/ayar verileri `Application.persistentDataPath/StayDry/profile.json` içine kaydolur. Koşu altını ile toplam birikim ayrıdır. Girişte seçili stok harcanmaz, aktif koşuya geçerken birer düşer. Yerel kayıt gerçek ödeme güvenliği değildir.

## Proje belgeleri

- [Çalışma kuralları](AGENTS.md)
- [Şartname ve ilerleme](PROJE_PLANI.md)
- [S20 su hissi, efekt ve ses raporu](docs/evidence/S20_SU_EFEKT_SES.md)
- [S19 karakter ve su uçuş raporu](docs/evidence/S19_KARAKTER_UCUS.md)
- [S18 fan, dikey ekran ve su hizası raporu](docs/evidence/S18_FAN_DEVAM.md)
- [S17 mağaza ve doğrulama raporu](docs/evidence/S17_MAGAZA.md)
- [S16 kayıt raporu](docs/evidence/S16_KALICI_KAYIT.md)
- [Referans analizi](docs/REFERANS_ANALIZI.md)
- [Denge ayarları](denge-ayarlari.json)
- [Görsel/model rehberi](docs/GORSEL_MODEL_URETIM_REHBERI.md)

İlk kayıpta1elmasla aynı koşuya bir kez devam edilebilir:2,5snFan,100can ve2aktif snkoruma. İkinci kayıp sonuçtur. Game önizlemesi Play açılışında540×960portreye döner;gerekirse StayDry → Portrait Game Preview menüsüyle seç. Araç ön tamponu suya karakterin yakın kenar varışından0,20sn önce girer;su uçuş süresi hesaba katılır;su üç kıvrımlı perde ve12damlayla yükselip düşer, enaz0,9sn görünür. Son görsel iniş tekrar hasar vermez.

Mevcut karakter/araç/çevre sanatı geçicidir; davranış kökü ve VisualRoot ayrımıyla değiştirilebilir. Geliştirme ayrı ders programı yerine uygulama sırasında kısa açıklamalarla sürer.
