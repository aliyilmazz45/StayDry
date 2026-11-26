# S03 hareket, sokak ve kamera

22 Kasım 2026 — Unity 6000.3.28f1, URP17.3.0, Input System1.20.1. Paket/Editor sürümü değiştirilmedi; mevcut sanat geçici olarak kullanıldı.

## Çalışan yapı

- `RunnerMotion`: Unity'den bağımsız mantıksal mesafe; aktif delta ile 3m/sn otomatik ileri temel çizgi. 0–2 şerit indeksi, 1.1m merkez aralığı, komşu şeride .28sn geçiş. Bir uçtan diğerine iki tam geçiş gerekir; devam eden geçişte hedef atlatılmaz. İleri/geri offset [-1.5,+1]m; geri6m/sn, ileri/nötr2m/sn. Bunlar test başlangıç değerleri.
- Geri komutunda kısa gerçek geri adım oluşur; offset sınırında otomatik ileri koşu sürer. Puan en uzak ileri konumdur, gidip gelinen toplam yol değil. Mantıksal mesafe double tutulur; görsel origin değişimi mesafeyi/skoru sıfırlamaz. Dünya/aktif saat geri sarılmaz.
- `RunnerController`: RunSessionController.Stepped olayından tek hareket sahibi. CharacterController davranış kökünde; root motion kapalı. Kamera hedefi ve şemsiye pivotu model kemiğinin/çocuk sırasının parçası değil. Restart hareket/offset/input/skoru sıfırlar.
- `VisualSlot`: davranış kökünün altında ayrı VisualRoot ve Inspector prefab/yerel dönüşüm referansları. Çocuk görseli değiştirmek CharacterController, kamera hedefi, şemsiye pivotu, koşu kimliği ve skoru silmez. Animator yalnız görünüm sunar. Yeni modelin rig/tutuş/ölçek/yüzey hizası yine kontrol edilir.
- `StreetSegment`: 4m giriş/çıkış, 3.6m orta yaya yolu, iki yanda 3.2m araç yolu. Entry/Exit ve yürünebilir BoxCollider kalıcı kökte. Kaplama `StreetArt.prefab` üzerinden değişir. Kaynak `StreetArtSource.prefab` nested modelleri düzenlenebilir tutar; ortak strip meshleri materyal başına birleştirilerek yalnız 4 yüzey renderer'ı kullanılır. Bu S09 pooling/sonsuz üretim değildir.
- `Player.prefab`, `StreetSegment.prefab`, `TemporaryCharacter.prefab`, kamera ve 30 kısa sokak parçası RunLoop sahnesine bağlandı. 28 cephe mevcut ev/dükkân modellerinden; yüzleri sokağa bakar. Ayak/yer yüzeyi y=0 ölçü sözleşmesine göre ayarlandı.
- `RunnerCamera`: sabit CameraTarget'a arkadan LateUpdate takibi; görsele bağımlı değil. Restartta actor reset abonelik sırasını bekleyip sonraki LateUpdate'da snap yapar. `ApplyOriginShift` koordinat kaydırma girişidir; otomatik büyük mesafe kaydırması S09'da yapılacak.

## Deneme

RunLoop açıkken Play: otomatik test koşusu. WASD/oklar: sağ/sol/ileri/geri. Boşluk: duraklat/devam. R: yeni koşu. Üstteki üç düğme de aynı test komutlarına bağlıdır. S02 kontrol paneli silinmedi, kapatıldı. Soldaki gerçek dokunmatik controller ve şemsiye barı **S04** kapsamıdır; eski swipe/yan basılı alan eklenmedi.

Bu kısa geliştirme sokağı 100m'de duraklatır; sonsuz oyun için bölüm/varış/ödül kuralı değildir. S09 sonsuz segment sistemi gelince test koruması kaldırılacak. S11 hızlanması, araç trafiği, hasar/altın, şemsiye koruması ve Android performansı bu görevde uygulanmadı.

## Kanıt

- 14 yeni hareket EditMode testi önce boş API ile 12 beklenen başarısız / 2 başarılı; uygulama sonrası S02 ile birlikte **31/31 geçti**.
- Kamera reset sırası için ayrı regression test önce eski hedefe 20m uzakta kalmayı yakaladı; pending-snap düzeltmesiyle tüm **6/6 PlayMode testi geçti**. Kare bazlı fizik/pause/reset/origin ve S02 regresyonları dahildir.
- Gerçek sahnede geri adım: z40.236805 → minimum39.4936256 →39.9462929; offset -1.5m; skor40.236805 sabit; karakter grounded=true. Yürünebilir yüzeyde gerçek hareket ölçüldü.
- Gerçek CH04_01 → CH04_08 prefab değişimi: aynı koşu, skor, collider, kamera hedefi, şemsiye pivotu ve kök konumu korundu (`model-swap.json`).
- Geçici Run klibinin Animator konumu gerçek FBX köküne bağlandı; rig binding yolları ayrıca denetlendi. Kamera/karakter/cephe yönleri gerçek Play Mode görüntüsünden incelendi.
- Otomatik test hazırlığı kirli sahneyi kaydetme modalında kaldı. Bilgisayar kullanımıyla Save seçilip değişiklikler korundu, ardından testler yeniden çalıştırıldı; ilk zaman aşımı tamamlanmış test sayılmadı. Kullanıcı sahnesinin önceki hali `before/RunLoop.unity.txt` içinde korundu.

Son kontroller: 19 animasyon binding yolu çözümlendi, root motion kapalı. Gerçek sahnede origin 50m kaydırılıp geri alındı; mantıksal mesafe/skor aynı kaldı. Yol görünümü de değiştirildi; collider ve Entry/Exit/ölçüler korundu. Son GUID/script denetimi **716 dosyada 0 hata/0 uyarı**; sahnede bir SessionRoot, 30 segment ve eksik script=0. Son konsolda cursor137 sonrası yeni hata yok. Bağımsız salt okunur S03 incelemesi kritik/önemli bulgu bulmadı.

Ham sonuçlar ve VERIFICATION_SUMMARY.json `docs/evidence/S03/` içinde; `Street.png` gerçek Play Mode görüntüsüdür. Otomatik tick/background geçici ayarları kapatıldı; sahne kaydedilmiş, Play Mode durmuş halde bırakıldı. Sonraki görev S04; S19 sanat düzeltmesi kullanıcının kararıyla ertelendi, S01 Android cihaz kontrolü hâlâ açık. Bu turda commit/push yapılmadı.
