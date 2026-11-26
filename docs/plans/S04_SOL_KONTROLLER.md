# S04 — sol controller ve sol şemsiye barı

Yetki/şartname: kullanıcı sıradaki S04 ile devam istedi. PROJE_PLANI.md S04, 5 ve 15.1. Yerleşim solda sabit; mevcut geçici sanat ve Unity6000.3.28f1 / InputSystem1.20.1 / uGUI2.0.0 korunur. Yeni paket yok.

- [x] Saf InputOwnershipState: hareket ve şemsiye ayrı pointer sahipliği; aynı pointer iki alanı sahiplenmez. Başka parmak mevcut sahibini değiştirmez. Basılı dokunma (merkezde bile) klavyeye öncelikli; boş klavye touch'ı sıfırlamaz. Öncelik her kanal için ayrı.
- [x] Ölçülebilir input eşikleri: hareket merkez ölü bölge .18; şemsiye merkez .15, yana giriş .35, merkeze dönüş .25. Yön tek signed değer; ters tarafa .3'e sürükleme eski yana koruma tutmaz. Bu bir input yönüdür, hasar/koruma hesabı değil.
- [x] Pause/RunStarted/phase geçişi/focus kaybı/disable/cancel temizliği. Eski pointer Drag ile yeniden sahiplenemez; yeni Down gerekir. Klavye nötre dönmeden reset sonrası yeniden kurulmaz. RED→GREEN EditMode.
- [x] RunInputRouter tek komut birleştirici, RunnerController.SetMoveInput tek hareket girişi. RunnerKeyboardInput hareketi router'a yollar; Q/E şemsiye, mevcut WASD/oklar ve pause/restart korunur. S03 test pistinin 100m koruması sürer.
- [x] uGUI pointer handler'ları ve safe-area Canvas prefabı: altta sol hareket tabanı, üstünde ayrı yatay bar. Görsel/parmak alanları çakışmaz, merkeze/dışa sürükleme sınırlanır; pointer Up ekran/kontrol dışında da bırakır. Eski swipe/yan basılı alan yok. Modülde çoklu touch, UI klavye navigasyonu kapalı.
- [x] UmbrellaRoot/TiltPivot/VisualRoot; mevcut UM01 modeli görsel slotta. Kontrol sınıfı mesh adına/çocuk sırasına bağlanmaz. Yalnız eğilme/signed yön sunulur; S06 limit/bekleme/koruma durum makinesi daha sonra eklenir.
- [x] PlayMode pointer olayları, aynı/ayrı pointer, ortada tutma, keyboard/touch karışımı, pause/restart/re-enable ve sürükle-bırak testleri. Gerçek Canvas raycast ve bar görseli/actor hareketi; farklı ekran oranı/safe area geometrisi ve ekran görüntüsü. Fiziksel telefon erişimi/doğal çoklu dokunma testi yapılamadıysa açıkça kaydet.
- [x] Derleme/meta/konsol ve önceki S02/S03 regresyonları; bağımsız son inceleme; ana plan/denge JSON/AGENTS/kanıt kayıtları. S04 DONE, sonraki S05.

Telefon olmadığı için fiziksel erişim/çoklu dokunma onayı verilmez. PC'de çoklu pointer EventSystem olayları sınanır; gerçek cihaz testi S01/S24 açık kontrolüdür. S04 bu nedenle uydurma telefon sonucu bekleyerek durdurulmaz.

Sonuç: 43 EditMode+10 PlayMode başarılı, 740 meta dosyasında0 hata. Dört çözünürlükte raycast ve sol geometri, sentetik çoklu pointer/gerçek actor ve tilt, dışarıda bırakma, şemsiye model değişimi doğrulandı. İnceleme P2 mouse button capture bulgusu RED→GREEN düzeltildi. Fiziksel telefon ergonomisi doğrulanmadı; S01/S24 açık. S04 PC DONE; sonraki S05.
