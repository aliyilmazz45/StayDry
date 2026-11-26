# S11 sırasında önceki adımların yeniden kontrolü

23 Kasım 2026. Kullanıcı limit yenilenince yarım işi ve önceki adımları kontrol ederek devam etmemizi istedi. Mevcut proje/kayıt üzerinden sürdürüldü; araştırma, sanat veya sahne baştan üretilmedi.

| Alan | Bu tur doğrulanan | Açık sınır |
|---|---|---|
| S00 referans analizi | Kaynak/Gözlem/Çıkarım/Bilinmeyen ayrımı ve tamamlanmış kayıt korundu | Yerel referans oyun APK/çalışma zamanı yok; kapalı algoritma çözülmüş sayılmadı |
| S01 proje/araç | Unity6000.3.28f1 ve mevcut paketlerle aynı proje sürdürüldü | Android build/cihaz işi IN_PROGRESS; iOS telefon sahibi kullanıcıya Android cihaz varmış gibi davranılmadı |
| S02 durum/saat | Tam testler; native Lost ve Pause saat/mesafe dondurur, Results/restart yeni kimlik/reset verir | Tek RunSessionController; ikinci oyun saati eklenmedi |
| S03 hareket/kamera | Rampa integral/fizik konumu,20origin ve240zemin örneği; model swap gövde/CameraTarget/UmbrellaPivot korur | Eski ileri/geri davranışı kullanıcının S11 isteğiyle aktif oyundan kaldırıldı; legacy saf testler arşiv uyumu içindir |
| S04 girdi | Yeni swipe ve sağ alt bar4PCboyutunda raycast/pointer ayrımı/tek gesture/iptal/reset doğrulandı | Eski sol controller/sol bar kararı kasıtlı olarak geçersiz kılındı. Fiziksel telefon ergonomisi açık |
| S05 can/ıslaklık | Native100→75/.25→0/Lost→Results→yeni koşu100/0; Lost'ta hareket/saat sabit | Boost kapasitesi/stok S14 henüz yok |
| S06 şemsiye | Doğru yön10→3, yanlış yön10;5s forced dönüş/cooldown/pause/eski niyet reddi |100×.05 yuvarlama sınırı bu tur RED→GREEN düzeltildi; ordinary koruma oranı değişmedi |
| S07 su/tek hasar | Yeni hızla3araç/2taraf/3şerit×5evre; gerçek generated minibüs10/3/10 ve20tek isabetli uzun koşu | Hasar/menzil tablosu aynı; yeni üretim su yayılma hızı8m/s, legacy test varsayılanı4m/s arşiv içindir |
| S08 trafik/rezervasyon | Eski49desen çifti dahil tam regresyon; gerçek ivmeli geçiş ve son dalga/quiet süreleri | Tek trafik sahibi korunur, eski finite kaynak sahnede kapalı |
| S09 havuz/origin |5253.75m,20origin, bounded50/18/10/4/2 nesne, benzersiz141su geçişi | Telefon bellek/FPS ölçümü değildir |
| S10 üretici | Aynıseed126plan exact replay;125tamamlanan planın hepsi hizalı;6525quietörneği temiz | Tüm şeritlerde zorunlu hasar değil; doğru şerit/şemsiye savunması kalır. İnsan dengesi S23 açık |

Son tam regresyon231EditMode+46PlayMode başarılıdır; S10'un202+42 kümesi dahildir. Native ek sonuçlar S11/prior-live.json, controls-*.json, defense-*.json, long-run-final.json ve scene-final.json dosyalarındadır. Bir test çalıştırma denemesinde editör odağı/bekleyen test sahnesi nedeniyle komut süre aşımı verdi; bu başarı sayılmadı. Unity penceresi etkinleştirildi, testler tamamlandı ve sonuçlar yeniden okundu.

S19/S20 geçici sanat ve S01/S24 Android/telefon/release testleri açık kaldı. Gerçek para, yayın veya Git push yapılmadı. Sonraki görev S12; önceki tarihli sol controller/sol bar/geri offset notları aktif kurala geri çevrilmemelidir.
