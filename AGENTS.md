# Kuru Kal proje çalışma kuralları

- Bu projede kullanıcı AI yardımıyla oyunu üretir. Ayrı ders programı, kurs veya kullanıcının elle kod yazması gereken ödevler verme. Gerekli kodu, sahneyi ve ayarları uygula; yapılanı kısa ve anlaşılır açıkla.
- Her yeni oturumda önce `PROJE_PLANI.md` dosyasını oku. Oyun şartnamesi, görev sırası ve kalıcı ilerleme kaydı oradadır.
- “Sırada ne var?”, “devam” ve “sonraki adım” isteklerinde ilerleme kaydını ve gerçek proje dosyalarını kontrol et; bağımlılıkları tamamlanmış ilk bitmemiş görevi ele al. Kullanıcı sadece bilgi isterse uygulama yapma.
- İlk görev S00'dır: Temple Run, Subway Surfers ve Minion Rush için kanıta dayalı tersine mühendislik ve oyuncu geri dönüşü analizi. Ayrıntılı araştırma talimatı ana plandadır.
- Uygun hedef dosyası veya çalışma zamanı kanıtı bulunduğunda kurulu `reverse-engineer-anything` becerisini kullan. Kaynak, APK veya araç yokken kapalı algoritmayı çıkarmış gibi konuşma; gözlem, çıkarım ve bilinmeyeni ayır.
- Unity işi öncesinde mevcut Unity beceri indeksini ve ilgili rehberi kullan. Gerçek editör ve paket sürümünü oku; tahminle sürüm yükseltme.
- Mevcut Unity projesi varsa onu sürdür. Yoksa S01'de uygun proje kur. Kullanıcının başka projesini, dosyalarını veya ayarlarını üzerine yazma.
- Kilitli oyun kararlarını ana plandan uygula. Demo yalnızca sonsuz koşudur; bölüm, challenge, multiplayer veya gerçek ödeme sistemi ekleme.
- `denge-ayarlari.json` ilk ayarların makine okunabilir kopyasıdır. Kural değişikliği olursa ana planla birlikte güncelle. Sayısal önerileri ölçümle ayarla; kilitli kuralları sessizce değiştirme.
- Kod, Inspector bağlantısı, sahne ve prefab birlikte çalışan sonuç oluşturmalı. Derlemeden veya gerçekten koşmadan test edildiğini söyleme.
- Davranışa uygun anlamlı kontrolleri tamamla. Yapılmayan cihaz/oynanış testini başarılı diye yazma; gerçek engeli kaydet.
- Rutin ve geri alınabilir uygulama için tekrar izin isteme. Hesap/lisans, gerçek para, kamuya yayın veya kullanıcının yapması gereken fiziksel işlem gerekiyorsa somut ihtiyacı açıkla.
- Her tamamlanan görevden sonra ana plandaki görev durumu, kanıt, sonraki görev ve oturum günlüğünü güncelle. Yalnızca plan yazılmış olması görevin uygulandığı anlamına gelmez.
- Yarım kalan işi `IN_PROGRESS` bırak; gerçek engeli ve devam noktasını yaz. Sırayı hafızadan tahmin etme. Dosya ile gerçek proje çelişirse durumu uzlaştır ve kaydet.
- Yanıt sonunda kısaca yapılan iş, doğrulama, kalan engel ve sonraki görev kimliğini belirt. Kullanıcıya yapılmamış işlemi olmuş gibi sunma.

## 22 Kasım 2026 güncel devam kuralları

- S00 tamamlandı; önce docs/REFERANS_ANALIZI.md ve ana plandaki gerçek ilerlemeyi oku. Sıradaki görev S01; araştırmayı veya başlangıç dosyalarını baştan üretme.
- Kullanıcı Unity projesini C:/Users/LENOVO/Desktop/Stay Dry/StayDry içinde oluşturdu; mevcut projeyi sürdür. S00 sırasında proje/kod oluşturulmamıştı; gelecekteki görevlerde ana planın ilerleme kaydını izle. Sonraki aktif belge kökü Stay Dry; Downloads/KuruKal-Yeni-Proje güncellenmiş teslim kopyasıdır.
- Yeni kontrol: solda dört yönlü hareket controller'ı ve yine solda ayrı yatay sürüklemeli şemsiye barı. Geri hareket kısa mesafeyle sınırlı; eski swipe/yan basılı alanları ana kontrol olarak geri getirme. Kesin offset/hız/bar eşiği değerleri kullanıcı kararı değil test önerisidir.
- Sınırlı geri adımda aktif saat, trafik ve dalgalar geri sarılmaz. Skor en uzak ileri konumdur; aynı altın/dalga geri dönüşle tekrar işlenmez. Tüm hareket zarfında adalet denetlenir.
- İki kontrolün de solda oluşunu telefonda erişim/çoklu dokunma açısından doğrula. Kullanıcı kararını sessizce sağ tarafa taşıma. Gerekli açıklamaları yapılan işin yanında ver; ayrı ders programı oluşturma.

- S01 devam ediyor: özel GitHub reposu https://github.com/aliyilmazz45/StayDry.git bağlı, Git kökü üst Stay Dry, Unity kökü StayDry alt klasörü. Android build/cihaz doğrulaması yapılmadan S01 tamamlandı sayılmaz. Kanıt: docs/evidence/S01_PROJE_REPO.md.

- 22 Kasım devam düzeltmesi: Kullanıcı iOS telefon kullandığını ve PC'de test istediğini belirtti. PC Play Mode başlangıç kontrolü geçti. S01 Android build/cihaz kontrolü ertelenmiş IN_PROGRESS işidir; belgelenmiş bağımlılık istisnasıyla sıradaki bağımsız uygulama S02'dir. Android kontrolünü tamamlandı sayma veya cihaz yokluğunda her devam isteğini aynı noktada durdurma. Kanıt: docs/evidence/S01_CODEX_PC.md.
- Unity CLI'nin önerdiği resmi Codex entegrasyonu unity@unity-agent-plugin 0.1.10-beta kullanıcı isteğiyle kuruldu; her oturum yeniden kurma. Yeni kurulum sonraki Codex oturumunda yüklenir. Unity içindeki AI Assistant ayrı araçtır.

- Model/prefab kuralı: PROJE_PLANI.md 15.1 bölümünü uygula. Davranış/fizik kökü ve VisualRoot ayrımı ilk prefablardan itibaren kurulmalı; karakter, kıyafet, araç ve modüler çevre görselleri sonra değiştirilebilmeli. Bu yapı henüz uygulanmadı; S03/S06/S08/S09 ilgili temel prefablarda, S19/S20 final sanatında doğrulanır.

- Görsel üretim siparişleri için docs/GORSEL_MODEL_URETIM_REHBERI.md kullan. Sekiz kıyafet kombinasyonu ortak karakter/rig parçalarından oluşur; 0/25/50/75/100 ıslaklık çizimleri aynı modelin materyal referanslarıdır, ayrı mesh gerektirmez. Gelen AI çizim/3D dosyası rig/UV/pivot/lisans ve Unity uyumu incelenmeden hazır varlık sayılmaz. İlk seti doğrulamadan büyük üretim isteme.
