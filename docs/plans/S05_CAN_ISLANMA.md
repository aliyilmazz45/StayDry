# S05 — can, ıslanma, HUD ve kayıp döngüsü

Yetki: kullanıcı sıradaki S05 ile devam istedi; PROJE_PLANI.md S05, bölüm7 ve15.1. Unity6000.3.28f1 / URP17.3.0 / mevcut uGUI ve InputSystem korunur. Yeni paket yok. Ayrı tasarım/onay turu gerekmiyor.

- [x] Saf HealthState: başlangıç C=H=100; ham hasar H'den düşer, [0,C] sınırı. Wetness01=1-H/C, ayrı ıslanma sayacı yok. 200 kapasite örneği yalnız oran/ham hasar testi; gerçek başlangıç boostları S14 işi. NaN/negatif/sonsuz miktar reddedilir; aşırı hasar0'a clamp edilir. RED→GREEN EditMode.
- [x] RunHealthController tek can yazıcısı: yalnız aktif Running durumunda hasar alır;0'a ilk düşüşte Session.Lose dünya/saat/girdiyi durdurur. RunStarted yeni kimlikte100 can/0 ıslaklık verir. Disable/enable aynı koşuda korur, arada kaçırılan yeni koşuyu kimlik ile eşitler. HUD/görsel/controller dışı kod canı ayrı hesaplamaz.
- [x] HealthHudView: mevcut veriyle health/wetness/mesafe, pause/restart; Lost/Results kartı ve yeniden koşu. Eski S03 test HUD'ı silinmeden kapatılır, yeni kompakt HUD kontrolleri örtmez. Yeni koşu mevcut preview başlangıcını kullanır; gerçek kapıdan giriş S15 işi.
- [x] CharacterWetnessView: Player.VisualSlot'a bağlı URP Lit _BaseColor/_Smoothness MaterialPropertyBlock sunumu. Ortak materyal varlıkları değiştirilmez; model değişiminde mevcut W yeniden uygulanır. Mesh adı/çocuk sırası sağlık verisinin sahibi değildir. Final ıslak doku/rig kalitesi S19/S20 işi.
- [x] HealthPreviewControls: yalnız Editor/development için etiketli test hasarı(-25 ham can ve tamamen ıslat), H/K klavyesi. Gerçek trafik/birikinti/yağmur kaynağı veya şemsiye koruması eklenmez. Hasar kaynağı daima RunHealthController.ApplyDamage çağırır. S07/S12 bu girişe bağlanacak.
- [x] Sahne/prefab/Inspector bağları ve testler: başlangıç/fraction/kapasite/hasar sınırı, pause/giriş/fan/lost/results hasar reddi, tek kayıp, restart sağlık+hız/girdi/skor sıfırlaması, disable/new-id. Gerçek HUD ve test düğmeleriyle baştan sona döngü; materyal/karakter swap ve ortak materyalin değişmemesi; kontrol raycast/ekran oranı regresyonu.
- [x] Derleme/GUID/konsol ve S02–S04 regresyonları, bağımsız son inceleme, kanıt/denge/ana plan/AGENTS güncelle. S05 DONE, sonraki S06. Fiziksel cihaz testi açık.

Kapsam dışı: otomatik yağmur/kuruma, trafik/dalga tekil hasar kimlikleri, envanter/başlangıç bonusu tüketimi, elmasla canlanma/fan işlemi,5sn şemsiye bekleme/koruması. Hasar ve yeniden koşu test döngüsü çalışır; kaynakları uygulanmış sayılmaz. Test sokağının100m koruması S09'a kadar korunur.
