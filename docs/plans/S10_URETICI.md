# S10 — güvenli karşılaşma üreticisi uygulama planı

> Uygulama: superpowers:executing-plans, TDD ve sonunda tek bağımsız salt okunur inceleme.

Amaç: PROJE_PLANI S10 ve REFERANS_ANALIZI bölüm5'teki hazırlanmış desenleri ağırlık/tekrar/rota/uyarı/sakin pencere kısıtlarıyla seçmek. Unity6000.3.28f1, mevcut C#/uGUI/ortak saat/TrafficController sahipliği korunur. Kullanıcının devam yetkisiyle mevcut şartname uygulanır; ayrı tasarım onayı veya kurs yok. Mevcut açık kullanıcı projesi korunur; worktree'ye kopyalanmaz, commit/push yapılmaz.

Seçilen yaklaşım şartnamede kayıtlı ağırlıklı kısa desenlerdir. Tam rastgele araçlar adalet denetimini zorlaştırır; sabit parkur tekrarları ezberletir. Sayılar ayarlanabilir ilk adaylardır. Boost/can/gerçek cooldown seçiciye verilmez. S11 hız rampası, S12 yağmur/kuruma, S13 para ve S18 devam bu görev değildir.

- [x] Saf EncounterDirector: seed'li özel RNG, ilk iki ters motor,5 evre ağırlığı, en çok12aday,2aynı desen/3taraf/son3'te1minibüs. MM iki tarafın geçmişine işler.10–12sn sakin pencere,35–45sn başlangıçtan başlangıca. Başarısız aday sakin fallback; geçmiş/karar belleği sınırlı. Önce RED, sonra GREEN.
- [x] EncounterSafety: her yasal x/offset başlangıcı için en kötü iki şerit geçişi+.35algı+.15pay; en az2.2sn görünür uyarı ve (araç+6.5) bağıl hız mesafesi. Minibüs far rota10ham/.5sn temel yan savunmada6can bütçesi; önceki en geç su temasından en az2sn savunma payı. Lastwave/araç quiet'a taşamaz. Tüm offset aralığı ve hız uçları test edilir.
- [x] EncounterDirectorController mevcut CompletedStep'e bağlanır; tek kaynak kalır, finite TrafficSequencePreview kapanır. World seçilen mantıksal z'de açık encounter puddle kaydı kurar; eski aralıklı su dekoru üretim modunda kapanır. Tek TrafficController rezervasyon/spawn sahibi kalır, red kayda geçer. Pool ve origin sözleşmeleri korunur. Pause/disable/newrun/missedID ve büyük-frame geçmiş spawn tekrarını sınayan PlayMode testleri.
- [x] Mevcut uGUI stilinde raycast almayan ayrı okunur yön/araç hazırlık şeridi. Visible warning yalnız uzak mesh'in frustum'una güvenmez; SafeArea'da ölçülür. Warning sunumu yoksa yeni trafik yok; aktif hazırlıkta sunum kaybolursa ortak saat pause olur. Kaynak prefab ve sahne bağları,4ekran oranı doğrulanır.
- [x] Tüm önceki testler, birden çok seed/uzun simülasyon, gerçek sahnede trafik ritmi/quiet/koruma/rota/origin/pool/reset, görüntü ve console/meta denetimi. Ana plan/denge/AGENTS/devam raporu güncelle; S10 kabulünden sonra S11.

Ruling: S09'un sabit36m su aralığı3m/s hızda12sn dalga aralığına zorlar; S10'un5–8sn ritmiyle eşleşmez. Üretici seçilen zamanda oyuncunun baseline konumunda suyu aynı mevcut havuzdan açık kaydeder. Geri hareket su zamanını geri sarmaz; z, render origin'inden bağımsızdır. S09 modu testlerde/kapalı üreticide korunur.

Ruling: uzak araç mesh'i HUD arkasında kalabilir; uyarı garantisi için ayrı metinli sol/sağ araç hazırlık şeridi kullanılır. Bu uyarı, final sanat veya telefon okunabilirliği onayı değildir. UI/input/modal yokluğunda zorunlu trafik üretilmez.

Ruling: bağımsız incelemenin yakaladığı post-clock pause süre yutması BeforeAdvance guard ile düzeltildi.10s gecikme regresyonu RED6.45/16.45→GREEN; restore/resume dalgası işlendi.

Sonuç: DONE_PC.202 Edit+42 Play,858meta0/0,3600m/126olay/quiet temizliği/seed replay/4UIoranı. Kanıt docs/evidence/S10_URETICI.md. Sonraki S11; hız tahminlerini birlikte güncelle.
