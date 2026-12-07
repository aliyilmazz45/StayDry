# StayDry — Kuru Kal

**Yağmurlu şehirde geçen, Android için geliştirilen 3D sonsuz koşu oyunu.**

Şerit değiştir, araçların su birikintilerinden sıçrattığı sudan kaç ve mümkün olduğunca uzun süre kuru kal. Otomatik ilerleyen karakter, zamanla hızlanan koşu ve yaklaşan tehlikeleri okumaya dayalı bir oynanış sunar.

Unity 6 · URP · C# · Android · Tek oyunculu · Portre ekran

## Oynanış

- Ortadaki üç yürüme şeridi arasında sağa/sola kaydırarak geçiş yap.
- İki yandaki çift şeritli trafikte motor, otomobil ve minibüslerin oluşturduğu sıçramaları takip et. Tehlike desenleri en az bir güvenli yürüme şeridi bırakır.
- Su hasarı canı azaltır ve karakterin ıslaklık görünümünü değiştirir. Temiz geçen sürenin ardından kuruma başlar.
- Altın topla; mağazadan tek koşuluk ekipman stoğu ve kozmetik şemsiye görünümleri al.
- Hazırlık ekranında yağmurluk, çizme ve şapka seçerek başlangıç canını artır. Stok, aktif koşuya geçerken tüketilir.
- İlk kayıpta bir elmas karşılığında fan ile aynı koşuya bir kez devam edebilirsin.
- Duraklatma, 3–2–1 ile devam, ayarlar, rekor ve koşu sonuçları bulunur.

Güncel sahnede şemsiye sabit baş üstündedir; sudan kaçınma şerit değiştirerek yapılır. Eski geliştirme belgelerindeki yan şemsiye kontrolü güncel oynanışa ait değildir.

## Projeyi açma

| Gereksinim | Sürüm |
|---|---|
| Unity Editor | **6000.3.28f1** |
| Universal Render Pipeline | 17.3.0 |
| Input System | 1.20.1 |
| Unity Test Framework | 1.6.0 |

1. Repoyu klonla:

   ```bash
   git clone https://github.com/aliyilmazz45/StayDry.git
   ```

2. Unity Hub → **Add project from disk** ile reponun içindeki **`StayDry/`** klasörünü seç. Repo kökü Unity proje klasörü değildir.
3. Unity'nin paketleri ve varlıkları içe aktarmasını bekle. Paket sürümleri `Packages/manifest.json` ve `packages-lock.json` ile tutulur.
4. `Assets/StayDry/Scenes/RunLoop.unity` sahnesini aç.
5. **Play → OYNA → Koşuya başla** akışını kullan.

İlk içe aktarma sonraki açılışlardan uzun sürebilir. Portre önizlemesi için **StayDry → Portrait Game Preview** menüsü kullanılabilir.

## Kontroller

| İşlem | Android | Unity Editor / klavye |
|---|---|---|
| Şerit değiştir | Sağa/sola kaydır | A/D veya ←/→ |
| Duraklat / devam et | Sağ üstteki duraklatma düğmesi | Space |
| Yeni koşuya hazırlan | Duraklatma menüsü | R |
| Koşuya başla | Hazırlık ekranındaki düğme | Düğme; uygun durumda Enter |

Karakter otomatik ileri koşar. Yeni koşu hazırlığı mevcut koşudan ayrı bir önizlemedir; iptal edildiğinde duraklatılmış koşu korunur.

## Android APK üretimi

Unity Hub'da bu Editor sürümü için **Android Build Support**, **Android SDK & NDK Tools** ve **OpenJDK** modüllerini kur.

1. **File → Build Profiles** üzerinden Android'i etkinleştir ve Play Mode'u kapat.
2. **StayDry → Build Android Test APK** menüsünü çalıştır.
3. Çıktı repo kökündeki `Builds/KuruKal-Test-<sürüm>.apk` dosyasıdır. `build-result.json` ve `unity-build-summary.txt` aynı klasöre yazılır.

| Son doğrulanmış test paketi | Değer |
|---|---|
| Sürüm | 0.1.1, versionCode 2 |
| Paket kimliği | `com.staydry.kurukal` |
| Mimari / backend | ARM64 / IL2CPP |
| Minimum Android | Android 7.1, API 25 |
| Hedef SDK | 36 |
| Ekran | Portre |

APK tek dosyadır; Android telefona kurmak için bu dosyanın paylaşılması yeterlidir. APK'lar kaynak kod deposunda tutulmaz. Test paketi debug sertifikasıyla imzalanmıştır; mağaza yayını için ayrı imzalama ve dağıtım hazırlığı gerekir.

## Testler ve son doğrulama

Unity'de **Window → General → Test Runner** üzerinden `EditMode` ve `PlayMode` testlerini çalıştırabilirsin. Kaynaklar `Assets/StayDry/Tests/` altında bulunur.

0.1.1 için kayıtlı doğrulama:

- **358 EditMode + 136 PlayMode testi geçti.**
- Android derlemesi 0 hata ile tamamlandı; mevcut shader/build uyarıları ayrıca raporlandı.
- BlueStacks Pie64 üzerinde APK kurulumu, koşu animasyonu, görünür ayak tabanları, sağ/sol kaydırma ve duraklatma kontrol edildi.
- İki kısa kare sunum ölçümünde yaklaşık **58–60 FPS** görüldü. Bu ölçüm uzun süreli veya tüm telefonları kapsayan bir performans garantisi değildir.

Bunlar kayıtlı 0.1.1 sonuçlarıdır; her commit için otomatik çalışan bir CI sonucu değildir. Fiziksel telefonlarda uzun süreli performans, dokunma ergonomisi ve son oyun dengesi testleri sürmektedir. Ayrıntılar: [Android animasyon ve taban düzeltmesi](docs/evidence/S25_ANDROID_ANIMATION_011.md).

## Klasörler ve mimari

| Konum | İçerik |
|---|---|
| `StayDry/Assets/StayDry/Runtime/` | Koşu, trafik, sıçrama, can, ekipman, kayıt ve sunum sistemleri |
| `StayDry/Assets/StayDry/Scenes/RunLoop.unity` | Ana oyun sahnesi |
| `StayDry/Assets/StayDry/Prefabs/` | Oyuncu, çevre, trafik ve arayüz prefabları |
| `StayDry/Assets/StayDry/Tests/` | EditMode / PlayMode testleri |
| `StayDry/Assets/StayDry/Editor/` | Android build ve Editor yardımcıları |
| `StayDry/AgentScripts/` | Varlık üretimi, sahne düzenleme ve ölçüm araçları; oyunu açmak için çalıştırmak gerekmez |
| `docs/` | Tasarım, geliştirme planları ve doğrulama kayıtları |
| `ArtSource/` | Sanat kaynakları ve üçüncü taraf lisansları |
| `denge-ayarlari.json` | Denge ve sunum ayarlarının dokümantasyonu |

Koşu sistemleri ortak bir aktif oyun saati kullanır. Trafik, su ve ödüller nesne havuzlarıyla geri dönüştürülür. Görsel model, hareket/çarpışma kökünden ayrıdır; karakterin görsel boyutu fizik ölçülerini değiştirmez. Koşu sırasında altın birikimi bellekte tutulur ve uygun akış sınırlarında kaydedilir.

Kayıt dosyası cihazda `Application.persistentDataPath/StayDry/profile.json` altında tutulur. Rekor, oyun içi para, stok, görünüm ve ayarlar yereldir; gerçek para veya sunucu tarafı ekonomi sistemi bulunmaz. Test telemetrisi de yerel dosyalara yazılır.

## Belgeler

- [Proje planı ve ilerleme](PROJE_PLANI.md)
- [Güncel arcade oynanış kararları](docs/evidence/GEMINI_ARCADE_2SERIT.md)
- [Android 0.1.1 düzeltme ve test raporu](docs/evidence/S25_ANDROID_ANIMATION_011.md)
- [Kamera ve karakter incelemesi](docs/evidence/KAMERA_KARAKTER_ONIZLEME_2026_11_30.md)
- [Referans analizi](docs/REFERANS_ANALIZI.md)
- [Görsel/model üretim rehberi](docs/GORSEL_MODEL_URETIM_REHBERI.md)

## Varlıklar ve lisanslar

Kenney ve Quaternius kaynaklı ilgili çevre, araç ve karakter varlıklarının CC0 lisansları varlık klasörlerinde korunur. Lilita One yazı tipi SIL Open Font License ile kullanılır. Kaynaklar için [üçüncü taraf varlık kaydı](StayDry/Assets/StayDry/ThirdParty/README_TR.md) ve [sanat lisansları](ArtSource/Licenses/README_TR.md) incelenebilir.

Depodaki tüm dosyaların aynı lisansa sahip olduğu varsayılmamalıdır. Projenin özgün kodu için henüz ayrı bir açık kaynak lisansı tanımlanmamıştır. Oyun, aktif geliştirme ve arkadaşlarla test aşamasındadır; son sanat, cihaz optimizasyonu ve mağaza yayını tamamlanmış sayılmaz.
