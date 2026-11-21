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
- Kullanıcı yeni Unity projesini C:/Users/LENOVO/Desktop/Stay Dry içinde oluşturacak. Bu oturumda proje/kod oluşturma. Sonraki aktif belge kökü Stay Dry; Downloads/KuruKal-Yeni-Proje güncellenmiş teslim kopyasıdır.
- Yeni kontrol: solda dört yönlü hareket controller'ı ve yine solda ayrı yatay sürüklemeli şemsiye barı. Geri hareket kısa mesafeyle sınırlı; eski swipe/yan basılı alanları ana kontrol olarak geri getirme. Kesin offset/hız/bar eşiği değerleri kullanıcı kararı değil test önerisidir.
- Sınırlı geri adımda aktif saat, trafik ve dalgalar geri sarılmaz. Skor en uzak ileri konumdur; aynı altın/dalga geri dönüşle tekrar işlenmez. Tüm hareket zarfında adalet denetlenir.
- İki kontrolün de solda oluşunu telefonda erişim/çoklu dokunma açısından doğrula. Kullanıcı kararını sessizce sağ tarafa taşıma. Gerekli açıklamaları yapılan işin yanında ver; ayrı ders programı oluşturma.
