# S05 — can, ıslanma ve yeniden koşu (PC)

22 Kasım 2026. Mevcut Unity6000.3.28f1, URP17.3.0, uGUI2.0.0 ve InputSystem1.20.1 korundu. Yeni paket ve sanat tasarımı yok.

## Uygulama

- HealthState temel C=H=100 ile başlar. Ham hasar H'den düşer; H sıfırın altına inmez. Wetness01=1-H/C; ikinci bir ıslanma sayacı yok. RunHealthController tek yazıcıdır, dışarıya IReadOnlyHealth sunar. Yalnız Running sırasında hasar kabul eder.
- H=0 olduğunda tek Lost geçişi ortak saati, hareketi ve girdiyi durdurur. Yeni koşu kimliği sağlık, ıslaklık, mesafe ve girdiyi sıfırlar. Aynı koşuda disable/enable sağlık kaybettirmez; kaçırılan yeni kimlik tekrar bağlanınca yakalanır.
- HealthHud.prefab sağlık, ıslaklık, mesafe, pause/restart ve modal kayıp/sonuç kartını gösterir. S03PreviewCanvas silinmeden kapatıldı. LossOverlay sıralama40 ile kontrollerin üstünde raycast engelidir.
- CharacterWetnessView yalnız görünümü koyulaştırıp parlaklığı artırır; MaterialPropertyBlock kullanır, sharedMaterial varlıklarını değiştirmez. VisualSlot değişiminde mevcut ıslaklık yeni modele uygulanır. Collider, kamera hedefi ve oyun durumu korunur.
- H/K ve sağ alttaki açıkça etiketli test düğmeleri yalnız geliştirme hasarıdır: -25 can / tamamen ıslat. Release sürümünde panel gizlenir ve test hasarı çalışmaz. Gerçek yağmur, trafik ve koruma henüz yok.

## Doğrulama

- EditMode: 58/58 başarılı (S02–S04 regresyonları dahil). İlk sağlık iskeletinde 15 testten12 beklenen başarısızlık kaydedildi.
- PlayMode: 14/14 başarılı. Fazlarda hasar reddi, tek kayıp, restart, hareket/saat durması, input temizliği, lifecycle ve materyal/görsel değişimi denetlendi.
- İlk görsel testi MaterialPropertyBlock'un MonoBehaviour alan başlatıcısında oluşturulmasını yakaladı; native nesne oluşturma Awake'e taşındı. Sonraki testte Unity renk saklama hassasiyeti nedeniyle sabit Color yerine materyalin SetColor sonrası gerçek başlangıç değeri karşılaştırıldı. Materyalin değişmeme iddiası hâlâ tam değer eşitliğiyle denetlenir. Son derleme 0 hata/0 uyarı.
- Gerçek RunLoop kareleri286→293 ilerledi. Sahnedeki gerçek Button.onClick kalıcı hedefleri çağrıldı: Restart→Damage25→Soak→ShowResults→LossRestart. Bu, donanımla fiziksel dokunma testi değildir.
- Hasar düğmesi: H75/C100, W.25, HUD `CAN 75 / 100`, `%25 ISLAK`, bar .75. Kayıp: H0/W1, Lost ve input kapalı. Aktif saat .9491794044 ve mesafe2.8475382132 daha sonraki okumada aynı kaldı. Sonuç aynı koşuyu korudu; LossRestart yeni kimlik, H100/W0, saat/skor0 verdi.
- Overlay açıldıktan sonraki karelerde hareket kontrolü noktasının ilk raycast hedefi LossOverlay oldu. Aktivasyonla aynı karede Canvas kayıtları henüz yenilenmediği için ilk ölçüm MovementController idi; Lost durumunda router zaten kapalıydı. Bu ara ölçüm gizlenmedi.
- Gerçek karakter görünümü yeniden yerleştirilince H75/W.25, sharedMaterial, collider ve kamera hedefi aynı kaldı; ıslak renk tekrar uygulandı. Temel RGB [.874509752,.6470588,.458823383], ıslak RGB [.8089215,.598529458,.4244116].
- 540x960,360x800,320x960,960x540: hareket ve şemsiye kontrolü solda, ayrı, safe area içinde; gerçek Canvas raycast hedefleri doğru. Son boyut540x960'a döndürüldü.
- Bağımsız salt okunur son incelemede kritik/önemli bulgu yok. Son canlı turda cursor329 sonrası yeni console error yok; groundTruth consoleErrors0. Eski kayıtlar silinmedi.

Ham sonuçlar `S05/` altında: tests-green.json, playmode-results.json, compile-final.json, guid-check.json, frames.json, live-*.json, layout-*.json ve scene-final.json. Health.png ve Lost.png görsel kanıtlardır. Meta taraması761 dosyada0 hata/0 uyarı. RunLoop kaydedilmiş, Play durmuş; geçici auto-tick/background override kapalı.

## Sınırlar ve sonraki görev

S05 PC kapsamı tamamlandı. Gerçek Android/iOS cihaz, çoklu parmak ergonomisi ve performans test edilmedi; S01/S24 açık. Otomatik yağmur/kuruma S12, başlangıç stok/bonus tüketimi S14, elmas/fan devamı S18 işidir. Test sokağı100m duraklama koruması S09'a kadar kalır. Sanat geçici; final rig/doku kalitesi tamamlanmış sayılmaz. Commit/push yapılmadı.

Sonraki S06: mevcut sol bar ve UmbrellaRoot üzerinde 5sn yan kullanım, yön değişiminde devam eden süre, zorunlu baş üstüne dönüş, merkezden yeniden giriş ve kullanım bazlı ortak bekleme. Görünümün sahibi mekanik durum olmalı; raw input'a ikinci koruma hesabı eklenmemeli.
