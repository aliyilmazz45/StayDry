# S00 — Referans analizi ve Kuru Kal algoritma önerisi

> S11 güncellemesi: Kullanıcı kontrolü swipe + sağ alt şemsiye olarak değiştirdi; ileri/geri/controller kaldırıldı. Kapalı referans oyunlarla ilgili gözlem/çıkarım/bilinmeyen sınırı değişmez. Üretim algoritmasının son hız integrali ve8m/s su hizalama uyarlaması docs/evidence/S11_HIZ_SWIPE.md içinde; eski kontrol önerileri tarihsel araştırma notudur.


Tarih: 22 Kasım 2026 (Europe/Istanbul). Durum: S00 belge araştırması tamamlandı; Unity uygulaması ve oynanış doğrulaması yapılmadı. Bu rapor ticari oyunların kaynak kodunu yeniden elde ettiğini iddia etmez.

## 1. Kanıt yöntemi ve sınır

**Gözlem (G):** Bu oturumda okunan resmî metinde açıkça yazan özellik. Buradaki gözlemler belge gözlemidir; oyun bizzat oynanmadı ve videoya kare/zaman damgası analizi yapılmadı. **Çıkarım (Ç):** Özelliğin olası tasarım işlevi; ölçülmüş nedensellik değildir. **Bilinmeyen (B):** Kaynağın açıklamadığı iç mekanizma veya sayısal değer. Güven yalnızca ilgili iddianın kanıtını anlatır.

`reverse-engineer-anything` becerisi okundu; mevcut REA araçları keşfedildi. İki yetkili proje kökünde dosya listesi/hedef uzantısı arandı: Stay Dry boştu; KuruKal-Yeni-Proje'de üç başlangıç belgesi vardı. Bu kapsamda APK/XAPK/APKS/IPA, ilgili oyun paketi veya çalışma zamanı kaydı bulunmadı. Bilgisayarın tamamı veya bağlı telefonlar taranmadı. REA ile açılabilecek uygun hedef olmadığı için binary analizi, decompile veya runtime ölçümü yapılmadı; Evidence kimliği üretilmedi. Araç kurulumunu tekrar yapmak bu eksik kanıtı çözmez.

Sonraki derin analiz için izinli kaynaktan sürümü belirli paket veya aynı sürümün başlangıçtan kayba ve devama kadar kesintisiz ekran kaydı gerekir. Paket varsa hash/platform/sürüm kaydedilip REA Android paket incelemesiyle başlanır; gerekirse DEX/native sağlayıcısının gerçekten hazır olduğu doğrulanır. Paket bulunması sunucu A/B ayarlarını açığa çıkarmayabilir. Bu eksik S00 belge araştırmasını engellemez.

## 2. Kaynak ve sürüm sicili

Tüm kaynaklara erişim: 2026-11-22. URL'ler aşağıdaki iddiaların kaynağıdır; yerel tam sayfa arşivi tutulmadı. Dinamik yardım sayfaları ileride değişebilir. Mağazadaki yorumlar teknik kanıt olarak kullanılmadı.

| ID | Oyun / platform ve sürüm sınırı | Resmî kaynak |
|---|---|---|
| T1 | Temple Run, Android; mağaza 12 Kasım 2026 güncellemesi diyor; ikili sürüm numarası doğrulanmadı | [Google Play — Imangi açıklaması](https://play.google.com/store/apps/details?id=com.imangi.templerun&hl=en) |
| T2 | Temple Run 2, Android; mağaza 10 Kasım 2026 güncellemesi diyor; ikili sürüm numarası doğrulanmadı | [Google Play — Imangi açıklaması](https://play.google.com/store/apps/details?id=com.imangi.templerun2&hl=en) |
| T3 | Temple Run 2 (2013) yardım arşivi; 24 Kasım 2021, v1.81 arayüzü bağlamı; 2026 build'ine eşitlenmez | [Objectives](https://templerun2.zendesk.com/hc/en-us/articles/1500009158462-Objectives) |
| S1 | Orijinal Subway Surfers mobil yardım merkezi; belirli build belirtilmiyor | [Gameplay dizini](https://sybo.helpshift.com/hc/en/5-subway-surfers/section/53-gameplay/) |
| S2 | Aynı ürün, mobil; yardım sayfası sürümü | [Hoverboards & their Powers](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/208-hoverboards-their-powers/) |
| S3 | Aynı ürün | [Power-Ups](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/209-power-ups/) |
| S4 | Aynı ürün | [Headstarts & Score Boosters](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/210-headstarts-score-boosters/) |
| S5 | Aynı ürün, iOS yardım görünümü; Android build eşitliği ölçülmedi | [Keys](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/148-keys/?p=ios) |
| S6 | Aynı ürün | [Top Run](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/207-top-run/) |
| M1 | Minion Rush, 3 Haziran 2025 Massive Update rehberi; mobil iOS/Android bağlamı; build numarası doğrulanmadı | [Massive Update Guide](https://minionrush.com/news/minion-rush-massive-update-guide) |
| M2 | Minion Rush, 20 Mayıs 2025 yeniden yapılanması | [Gameloft basın açıklaması](https://www.gameloft.com/newsroom/minion-rush-unity-update) |
| M3 | Minion Rush, 6 Ağustos 2025 geliştirici röportajı; güncel build kanıtı değildir | [Interview with the Dev Team](https://minionrush.com/news/interview-with-the-devteam) |

Subway Surfers City ve Subway Surfers+ farklı ürünlerdir; arama sonuçlarında çıkmış olmaları orijinal oyuna kanıt sayılmadı. Minion Rush'ın 2025 öncesi görev ağırlıklı sürümleri yeni Endless Run ile karıştırılmadı. Tarihli resmî tasarım bilgisi incelendi; tüm oyunların en son sürümleri oynandı iddiası yoktur.

## 3. Oyun bazında gözlem, çıkarım, bilinmeyen

### Temple Run / Temple Run 2

| Konu | Gözlem ve güven | Çıkarım | Bilinmeyen |
|---|---|---|---|
| Koşu ve üretim | T1/T2 sonsuz koşuyu, dönüş/zıplama/kaymayı ve engelleri açıklıyor (yüksek) | Az sayıda eylem farklı tehlike birleşimleriyle çeşitlilik sağlar | Parça havuzu, PRNG/seed, ağırlıklar, güvenli rota doğrulayıcısı |
| Zorluk ritmi | T2 farklı çevre ve hareket kesitleri anlatıyor (yüksek) | Eylem değişimi tekdüzeliği azaltabilir | Hız eğrisi, tavan, ilk hata süresi, nefes aralıkları; ölçüm yapılmadı |
| Ödül / boost | T1 para ve güçlendirme; T2 kalkan, mıknatıs, hız desteği açıklıyor (yüksek) | Para, koşu kararlarını sonraki açılımlara bağlar | Doğma sıklığı, para rotasının tehlikeyle bağı ve gerçek ekonomi |
| Devam | T3'te Save Me ve bir koşuda iki kez kullanım hedefi var (yüksek, tarihsel) | Kaybolacak rekor devamı değerli kılabilir | Güncel Save Me fiyatı/katlanması ve güvenlik süresi doğrulanmadı; TR1'in devam kuralı bu kaynaklarla belirlenmedi |
| Geri dönüş | T3 koşu içi/koşular arası hedef ve çarpan ilerlemesi anlatıyor (yüksek, tarihsel) | Kısa hedef ve birikim, başarısız koşunun da ilerleme hissi vermesini sağlayabilir | Bu sistemlerin D1/D7'ye nedensel etkisi |

Uyarlama: Bizde dönüş/zıplama/maden arabası eklemek yerine **konum + zaman + şemsiye yönü** birleşimini derinleştir. Rekor ve açık kozmetik hedefi al; hedef kuyruğu/çarpan sistemi ilk demoya taşınmasın. TR1 ile TR2'nin tüm boost/devam kurallarının aynı olduğunu varsayma.

### Subway Surfers (orijinal)

| Konu | Gözlem ve güven | Çıkarım | Bilinmeyen |
|---|---|---|---|
| Eylem / üretim | S1 sola-sağa hareket ve yukarı/aşağı eylemleri açıklıyor (yüksek) | Sınırlı eylem sözlüğü öğrenmeyi kolaylaştırabilir | Engellerin döşenme kodu, tekrar sınırı, rastgelelik dağılımı |
| Zorluk ritmi | S2 hoverboard için 30 saniye koruma ve farklı hareket güçleri açıklıyor (yüksek) | Geçici güç, normal koşu baskısını farklılaştırabilir | Hız artış formülü, korumadan sonra gerçek sakin süre, eşleştirme/DDA |
| Ödül / boost | S3 dört güçlendirmeyi; S4 tüketilebilir headstart/score booster ve edinme yollarını açıklıyor (yüksek) | Anlık toplama ile stok harcama ayrı kararlar oluşturur | Para dizilerinin tasarım kuralları ve sonraki sürümlerde eklenen güçlerin tam listesi |
| Devam | S5 anahtarla Save Me maliyetinin 1, 2, 4 olarak arttığını açıkça belirtiyor (yüksek, yardım sürümü) | İlerleyen devam maliyeti uzayan koşunun değerini harcama kararıyla bağlar | Tüm platformlarda reklam sırası ve kesin canlandırma sınırları |
| Geri dönüş | S6 kişisel rekor ve haftalık yarışmayı açıklıyor (yüksek) | Rekora kalan küçük mesafe yeniden deneme motivasyonu olabilir | Oyuncu başına tutma artışı ve deney sonuçları |

Uyarlama: Para, stok ve görünüm ayrımını görünür tut. Kalkanı kopyalamak yerine mevcut şemsiyenin yön/zaman becerisini koru. Katlanan devam bedeli ekleme: bizim kilitli kuralımız **koşuda bir kez, 1 elmas, 100 can**. Rekor ilk demoda yerel; haftalık lig sonraya kalır.

### Minion Rush (2025 yeniden yapılanması)

| Konu | Gözlem ve güven | Çıkarım | Bilinmeyen |
|---|---|---|---|
| Mod / üretim | M1 ana modu Endless Run diye tanımlar; engel çarpışması veya oyuncunun bitirmesiyle sonlanır. Konum seviyesi engel birleşimlerini etkiler (yüksek) | İçerik havuzunu aşamalı açmak öğrenilebilirliği destekleyebilir | İç seçim ağırlıkları, seed ve erişilebilirlik denetimi |
| Ödül / boost | M1 muz ilerlemesi, kostüm bonusları, geçici power-up ve koşu öncesi alınan sınırlı şarjlı gadget ayrımını açıklar (yüksek) | Kısa koşu ödülü ile kalıcı hedef birbirini besleyebilir | Net kazanım temposu ve optimal harcama |
| Devam | M1 reklam veya oyun içi para ile sınırlı canlandırma belirtir (yüksek) | Sonuç kaybını ertelemek ayrı bir karar noktasıdır | Kesin adet ve fiyat; rehber sayı vermiyor |
| İlk koşu / ritim | M1 ilk koşuda kısa öğretim olduğunu söyler (yüksek); M2 yeni güç/ilerleme sistemlerini doğrular | Tek eylemi güvenle deneyip sonra birleşime geçmek uygundur | İlk tehlike zamanı, hız eğrisi, nefes döngüsü |
| Geri dönüş | M3 ekip geri bildirim ve oynanış verisi kullandığını, koleksiyonla uzun hedef amaçladığını söylüyor (yüksek: beyan) | Deneyim iyileştirme için kullanıcı testi şarttır | Beyan bir D1/D7 artışı ölçümü veya anlık kişiselleştirme kanıtı değildir |

Uyarlama: Tek görünür kozmetik hedef ve anlaşılır ödül akışı yeterli. Kostümün kalıcı sayısal bonusunu kopyalamıyoruz: bizde görünüm kalıcı, +can stoğu tek koşuluk. Hall of Jam, koleksiyon ağacı, sezon, reklam ve görev sistemleri demo dışında.

## 4. Yeni kontrol kararı ve açık tasarım önerileri

**Kullanıcının yeni kararı:** solda sağ/sol/ileri/geri hareket controller'ı; geri hareket kısa mesafeyle sınırlı. Şemsiye için yine solda ayrı bir yatay bar; sağa-sola sürükleme şemsiyeyi o yöne yatırır. Eski ekran kaydırması/yan basılı alanlar ana giriş olmaktan çıkar.

**Bizim prototip önerimiz (henüz kullanıcı tarafından rakamları kilitlenmedi):** Otomatik ileri koşu korunur. Üç şerit hasar bölgeleri olarak kalır; controller yatayı şerit hedefini seçer, geçiş 0,28 sn; basılı tutuş her 0,28 sn'de en fazla bir komşu hedefe ilerler, uçtan uca atlama yok. İleri/geri ekseni koşu hattına göre küçük boyuna konum farkı verir. Serbest sürekli yatay hareket alternatifinde tüm hasar/rota hesabının yeniden tasarlanması gerekir; mevcut üç şerit kararını koruyan bu öneri daha küçük ve ölçülebilirdir.

Boyuna öneri: otomatik koşu hattı B(t), oyuncu Pz=B+o. `o` aralığı [-1,5 m, +1 m]. Yukarı/aşağı giriş offset hedefini seçer; nötrde 0'a döner. Geri offset değişimi en çok 6 m/sn, ileri/nötr dönüş en çok 2 m/sn. Başlangıç koşusu 3 m/sn iken geri komutuyla gerçek dünya hızı kısa süre -3 m/sn olabilir; sınırda otomatik ileri koşu sürer. Bu rakamlar yalnızca başlangıç adayıdır. Geri basmak koşu saatini, araçları, dalgaları veya geçmişi geri sarmaz; geride bekleyerek sonsuz oyalanma olamaz. Geri hamle hiçbir zorunlu karşılaşmanın tek çözümü olmaz.

Mesafe skoru `max(öncekiEnUzak, Pz - başlangıçZ)` olur; geri/ileri tekrarı skor üretmez. Yüksek hassasiyetli mantıksal dünya mesafesi origin kaydırmasından bağımsız tutulur. Havuzdan çıkan altın için koşu+segment+yerel kimlik, dalga için koşu+olay kimliği kullanılır; geri dönüş aynı altını veya isabeti tekrarlamaz. Arkadaki parçalar en az geri hareket zarfı + kamera/efekt payı kadar korunur.

Şemsiye barı önerisi: değer [-1,+1], merkez ölü bölge 0,15; görsel eğim sürekli, koruma eşik 0,35 ile sola/sağa geçer, 0,25 altına dönünce üst duruma gelir (titremeyi önleyen iki eşik). Yön seçilince mevcut %70/%80 koruma uygulanır; açıyla yeni hasar formülü eklenmez. Eşiklerin arasındaki görsel açı koruma varmış gibi gösterilmez; HUD mantıksal yönü de belirtir. Yan süre toplamı yön değişiminde sıfırlanmaz; 5 sn tavanı ve ortak bekleme korunur. Ölü bölgeye dönüş veya parmağı bırakma yan kullanımını bitirir. Merkezden yeniden yana hareket, hazırsa yeni giriş sayılır; zorunlu dönüş sonrası önce merkez/bırakma gerekir. Beklemede tutulan bar kendiliğinden aktive olmaz.

Hareket controller'ı sol altta, şemsiye barı onun üstünde ayrı hit alanı olarak önerilir; ikisi de soldadır. Dokunuş başlangıcındaki pointer sahibi değişmez; bir parmak tek alanı kullanır. Eşzamanlı hareket/şemsiye iki dokunuşla çalışır; aynı tarafta iki parmak erişimi gerçek telefonda risklidir. Mecburi eşzamanlı hareket gerektirmeyen geçerli rota bulunmalı. S04/S21/S24'te el erişimi ve ekranı örtme ölçülmeden düzen başarılı sayılmaz. Sağ tarafa taşıma kararı alınmadı.

## 5. Bizim üretici: kısıtları geçen ağırlıklı desen seçimi

Bu bölüm **Kuru Kal önerisidir**, referans oyunların elde edilmiş kodu değildir. Tamamen rastgele araçlar ucuz fakat adaleti denetlenmesi zordur. Tamamen sabit parkur okunur fakat çabuk ezberlenir. Önerilen yöntem, hazırlanmış kısa desenleri kurallarla eleyip ağırlıklı seçmektir; aynı seed ile hatayı tekrar üretebiliriz.

Desenler: LM/RM (sol/sağ motor), LC/RC (otomobil), LV/RV (minibüs), MM (iki motor). Quiet trafik deseni değil, ayrı sakin zaman penceresidir. MM'de orta şerit sıçramadan güvenlidir; otomobilde uzak şerit güvenli; minibüste uzak şerit bile 10 ham hasar alır. Minibüsü sıfır hasarlıymış gibi planlama.

| Aktif zaman | LM/RM ağırlığı (her biri) | LC/RC (her biri) | LV/RV (her biri) | MM | Hedef dalga başlangıcı aralığı |
|---|---:|---:|---:|---:|---|
| 0–15 sn | 1 | 0 | 0 | 0 | 8–12 sn; ilk olay >=6 sn |
| 15–45 sn | 3 | 1 | 0 | 1 | 8–12 sn |
| 45–90 sn | 3 | 2 | 1 | 1 | 6–10 sn |
| 90–180 sn | 2 | 2 | 1 | 2 | 5–8 sn |
| >=180 sn | 2 | 2 | 1 | 2 | 5–8 sn; hız tavanı sabit |

Ağırlıklar uygun adaylarda normalize edilir; gerçek çıkış yüzdeleri değildir. Başlangıçta ilk iki karşılaşma tek motor; tarafları değişir. İlk minibüs >=45 sn. Aynı tam desen en çok iki kez, aynı kaynak tarafı en çok üç kez; çift motor taraf tekrarını sıfırlamaz ve bir sonraki seçime iki tarafı da geçmiş olarak taşır. Son üç olayın en çok biri minibüs; böylece zorunlu küçük kayıp kümelenmez. İlk sakin pencere 35–45 sn'de başlar; sonraki başlangıç bir önceki başlangıç +35–45 sn olarak önceden seçilir; pencere 10–12 sn. Pencere başında önceki dalga tamamen bitmiş olmalı. Bu süreler oyun hissiyle doğrulanacak.

Zorluk `d=SmoothStep(clamp((aktifSaniye-15)/165,0,1))`; hızlar plandaki başlangıçtan tavana bu değerle yaklaşır. Desen evreleri ayrı tablodadır. Geri hareket d'yi azaltmaz. Fan/duraklama saati ilerletmez. Oyuncu stokları, harcaması, anlık canı veya gerçek şemsiye beklemesi gizlice seçim ağırlığını değiştirmez.

```text
RunStart(seed, configVersion):
  tehlike, ödül ve görsel için ayrı rastgele sayı akışları kur
  sakin pencereleri ve ilk motor öğretim sırasını belirle
  runId, dalga/isabet/toplama defterleri ve mesafe rekorunu sıfırla

Bir sonraki karşılaşmayı planla:
  aktif saat evresini ve sakin pencere sınırını oku
  en fazla 12 aday dene:
    evre ağırlıklarından aday seç
    tam desen / taraf / minibüs tekrar sınırını denetle
    aktif birikinti ve araç/dalga süresince yol rezervasyonu denetle
    oyuncunun ileri/geri zarfında çarpışma anını ve görünür uyarıyı hesapla
    merkezdeki tek noktayı değil tüm yasal başlangıç konumlarını denetle
    her başlangıç için en az bir ulaşılabilir makul savunma rotası ara
    minibüs için sıfır yerine sınırlı hasarlı rotayı değerlendir
    0,5 sn yan kullanım + ortak bekleme ile sonraki savunmaya yetişmeyi denetle
    sakin pencereye taşan dalgayı reddet
    uygunsa olay kimliğiyle yer ayır, kaydet, sonra ödül rotasını ekle ve çık
  aday yoksa zorla araç koyma; bu zaman dilimini sakin bırak ve nedeni kaydet

Aktif kare:
  kontrol hedefini ve sınırlı offset'i güncelle
  araç/birikinti/dalga geçişlerini önceki-yeni konum aralığında değerlendir
  aynı dalga aynı yaşamda en çok bir hasar verir; gerçek x/z kullan
  altın kimliği toplanmadıysa bir kez cüzdana ekle
  mesafeyi yalnızca şimdiye kadarki en uzak oyuncu konumuyla yükselt
```

Adalet ölçütü: her yasal başlangıç durumunda boostsuz makul bir yanıt bulunması; oyuncu yanlış yönü veya uzun tutuşu seçerse hasar alabilir. Varsayımsal oyuncu 0,35 sn algılama payı, iki geçiş için 0,56 sn, 0,15 sn pay ile ilk minimum 1,06 sn eder; 2,2 sn görünür ön uyarı bundan daha geniş başlangıç adayıdır. Ekran örtülmesi de bu zamanı tüketir. Geri offset kullanımı veya ardışık eylem ihtiyacı ek süre istiyorsa uyarı artırılır ya da aday reddedilir.

Uyarı mesafesi sabit doğma noktası değildir: en yüksek bağıl yaklaşma hızında `D >= v_rel_max * 2,2 + görüş/çarpışma payı`. Oyuncunun offset hareketinden kaynaklanan hız da v_rel_max'a eklenir; trafik yönü gerçek sahnede ölçülür. Örneğin 20 m/sn yalnızca otomatik koşu durumunun bağıl hızıysa, ileri offset 2 m/sn ile 22 olur ve pay hariç 48,4 m gerekir. Bunu her araç için aynı 44 m diye sabitleme.

Minibüs uzak şeritte 0,5 sn temel savunma: `10*0,30 + 6*0,5 = 6` can; koruma boostuyla 5 can. 12 sn temiz sakinlik yaklaşık 6 can geri verir (ilk 6 sn kuruma bekler). Bu eşitlik sonsuz hayatta kalmayı garanti etmez; diğer hatalar, pencere fazı ve karşılaşmalar birlikte ölçülür. Koruma gerektiren dalgalar arası ilk alt sınır 2 sn: 0,5 sn kullanım +0,9 sn bekleme +0,6 sn pay. Hasar/menzil/hız tavanı gizlice yükselmez.

## 6. Ödül, boost, devam ve yeniden koşu

Önerilen kısa oturum: stok seçimini açık gör → kapıdan çık → ilk tehlikeden önce kontrolü güvenle dene → motor/otomobil/minibüs kararını oku → para topla → uygun anda kuruma fırsatı bul → kayıpta tek devam ya da sonuç → mesafe/rekor farkı/net altını gör → seçilmiş görünüm hedefine yaklaş → yeniden başla.

İlk altın dizisi ilk tehlikeden önce güvenli merkezde 3–5 adet olabilir. Sonraki diziler 3–5 adet, sonraki hedefe ulaşılabilir aralıkta; riskli rota ek 2 altın adayı verir. Bu rakamlar ekonomi ölçümüyle ayarlanır. Önce tehlike, sonra rota seçilir. Ödül rotasının kontrol gereksinimi doğrulanmazsa ödül azaltılır/taşınır, tehlike gizlenmez. Geri hamle para çiftçiliğine dönüşmez; kaçırılan para için geriye gitmek zorunlu değildir.

Kayıpta sonuç kartı örneği: “420 m / rekor 450 m; bu koşu +28 altın; hedef görünüm için 12 altın kaldı.” Gerçek değerler gösterilir; sahte kıl payı kayıp yaratılmaz. Tek kısa neden: “Sağ minibüs dalgası; şemsiye soldaydı.” Oyuncu neyi farklı yapabileceğini anlar. Yeniden denemede mağazaya girme zorunluluğu yoktur. İkinci koşu için kontrolü tekrar okutma; kısa hatırlatma yeterli.

Beş boost ve tek koşuluk tüketim korunur; fiyat örneğinde tam set 90, referans koşu kazancı 30 ise set yaklaşık üç koşuluk gelir ister. Bu nedenle tam set her koşunun normu gibi sunulmaz. Tek ucuz ürün hedefi ve kalıcı görünüm hedefi, ücretsiz boostsuz oyunu gölgelememeli. Stok bitmesi oyunu kilitlemez. Görünüm ilk fiyatı henüz belirlenmedi; gerçek medyan kazançla karar verilecek.

Devam 1 elmas / bir kez / C=H=100; fan, eski dokunuş ve yakın tehlike temizliği korunur. Hız eğrisi ve toplanmış altın geri sarılmaz; offset nötre gelir. Koruma bitince yeni tehlikenin tüm 2,2 sn görünür uyarısı sağlanır. Normal koşudaki sınırlı geri adım, fanla devamın geçmişi geri sarması anlamına gelmez. Demo 3 test elması kullanır; gerçek tekrar elde etme ekonomisi bu aşamada doğrulanmaz.

Oyuncunun geri gelmesi için önerilen üç dayanak: **becerimde ilerliyorum**, **rekoruma yaklaşabiliyorum**, **istediğim görünüme birikim yapıyorum**. Bunlar test hipotezidir; bağımlılık veya retention garantisi değildir. Günlük giriş zorunluluğu, streak kaybı, reklam ve sezon yeni kapsam oluşturur; eklenmez.

## 7. Ölçüm ve kabul planı

Önce yerel, olay başına kayıt; bulut SDK şart değil. Ortak alanlar: runId, seed, configVersion, uygulama sürümü, aktif saat, en uzak mesafe, yükleme, devam kullanımı. Tehlike: patternId, taraf, plan/gerçek dalga zamanı, görünür uyarı süresi, başlangıç şerit/offset, reddedilme nedeni. Hasar: waveId, ham/korunmuş/yağmur kaybı ve şemsiye yönü. Her kare telemetri gönderilmez.

| Hipotez | Ölçüm / nasıl yorumlanır | İlgili görev |
|---|---|---|
| İlk tehdit okunuyor | İlk koşuda ilk hasara kadar süre + oyuncunun neden açıklaması; erken kayıp kontrol kaynaklı mı? | S04/S21/S23 |
| İki kontrolün solda olması yönetilebilir | Yanlış kontrol yakalama sayısı, kaçırılan bar ve örtülen tehdit; farklı ekran/ellerde deneme | S04/S24 |
| Geri hareket zamanlama seçimi sağlar | Kullanım sayısı/süresi, offset sınırında bekleme, yinelenen altın/hasar; son ikisi 0 olmalı | S03/S07/S13 |
| Desenler adil ve çeşitli | Aynı seed tekrarında aynı kararlar; yasak trafik çifti 0; uyarı ihlali 0; desen/yan dağılımı ve aday retleri | S10/S23 |
| Nefes kesiti toparlatır | Pencere öncesi/sonrası can, tam kuruma beklemesi, oyuncunun algıladığı rahatlama | S12/S23 |
| Hedef ve rekor yeniden denemeyi destekler | Sonuçtan sonraki 60 sn içinde yeni koşu / sonuç gören koşu; oturum ve oyuncu bazını ayrı say | S22 |
| Stok bitmesi ayrılmaya zorlamıyor | Stok 0 olduktan sonra boostsuz başlayan oyuncu oranı ve ayrılma; beceri/oturum süresi karıştırıcılarını yaz | S14/S17/S23 |
| Devam anlaşılır ve güvenli | Tek harcama, ilk yeni hasara kadar süre, ikinci kayıp sonrası yeni koşu oranı; kendi kendini seçen grubu nedensellik sayma | S18/S22 |
| Kalıcı geri dönüş oluşuyor | D1/D7 = ilk gün başlayan kohorttan yerel takvimde 1/7 gün sonra oynayan kişi / kohort; Europe/Istanbul sabit, aynı cihaz kimliği; veri toplanmadan oran yok | S22/S24 |

İlk 5–10 kullanıcı denemesi ergonomi/neden anlama için nitel sinyal verir; D1/D7 veya A/B sonucu ilan etmek için yeterli güç garantisi değildir. Önce aynı seed ile boostsuz/tam boost ve nötr/ileri/geri uç konumları karşılaştırılır. Sonra yeni oyuncu denemesi yapılır. Ölçüm yokken hedef yüzdeleri başarı ilanına dönüştürme.

## 8. Beraber kullanacağımız araçlar ve devam

Unity Hub editör/projeyi açar; Unity Editor sahne, kamera, prefab ve Play Mode'u yönetir. URP mobil 3D çizim için başlangıç tercihi; C# oyun davranışı için. Input System dokunuş kimliklerini iki kontrole ayıracak adaydır; kesin paket sürümü S01'de gerçek editörden okunur. uGUI iki dokunma kontrolü için ilk aday, TextMeshPro yazılar için; mevcut paketler görülmeden kurulum yapılmaz. Inspector değer/bağlantıları, ScriptableObject sabit tanımları, JSON yerel kayıt/denge aktarımını tutar. Git değişiklik geçmişi; Android cihaz gerçek dokunma/performance doğrulaması içindir. Kullanıcının ayrıca ders/kod ödevi yapması gerekmez; her adımın gerekçesi yapılan iş üzerinde açıklanır.

Bu oturumda kullanılanlar: dosya okuma/düzenleme, web üzerinden resmî kaynak araştırması ve belge/JSON tutarlılık kontrolü. Unity Hub/Editor açılmadı; paket kurulmadı, C# veya proje iskeleti üretilmedi. Kullanıcı yeni Unity projesini **C:/Users/LENOVO/Desktop/Stay Dry** içinde oluşturacak. Güncel belgelerin aynı kopyası bu köke taşınabilir bağlam olarak konur; Downloads paketi de güncellenir. İleride aktif kayıt Stay Dry'dır.

S00 kabulü: dört adla üç referans ailesi, kaynak/sürüm sınırları, G/Ç/B ayrımı, üretici sözde kodu/ağırlıklar/kısıtlar, ödül/boost/devam uyarlaması ve ölçüm planı mevcut. Kapalı algoritma ve cihaz oynanışı açık bilinmeyenlerdir. Sonraki iş **S01**: kullanıcının oluşturduğu projenin gerçek yolu, Editor sürümü, URP/paketleri ve Android modüllerini kontrol etmek; mevcut projeyi koruyarak devam etmek.
