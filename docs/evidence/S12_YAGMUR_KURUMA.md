# S12 — yağmur, kuruma ve sakin aralıklar

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki görev S13.

Şemsiye yana açıkken saniyede6 ham can yağmur kaybı, baş üstündeyken yağmur koruması çalışır. Son pozitif yağmur/sıçrama kaybından6 aktif saniye sonra baş üstünde saniyede1 ham can geri gelir. Yeni pozitif kayıp gecikmeyi yeniler; sıfır kayıp yenilemez. Kapasite100/200 aynı ham oranları kullanır; üst sınır aşılmaz,0can kuruyarak dirilmez. Pause/intro/Fan/Lost/Results aktif saati ve hava hesabını ilerletmez. S14 gerçek ekipman/stok ve S18 devam ödemesi bu görevde eklenmedi.

## Uygulama

HealthState.Heal ve WeatherTimeline saf hesabı tek RunHealthController üzerinden kullanılır. Şemsiye Stepped'te o aralıktaki gerçek yan açıklık süresini örnekler;5s zorunlu dönüş büyük kareyi ikiye böler. Sıçramalar AfterStepped'te hit.Time'a göre sıralanır; her temastan önce o ana kadarki yağmur/kuruma işlenir. ResolvingHealth aralığın kalanını tamamlar, CompletedStep yeni karşılaşmayı ancak bundan sonra değerlendirebilir. Böylece yeniden açılan bileşende olay abonelik sırası ölümden önce üretim yaptıramaz. Aynı koşuda sağlık kapatılıp açılırsa gözlenmeyen süre geçmiş hasara veya bedava iyileşmeye dönmez; temiz gecikme açılış anından yeniden sayılır. Yeni RunId sağlık ve sayaçları sıfırlar.

RunLoop ve RunHealthRoot kaynak prefabında weatherEnabled=true; sahnede mevcut UmbrellaRoot bağlı. Eski izole fixture'ların varsayılan weather=false davranışı korunur. Tek sağlık/saat/trafik/üretici vardır. Swipe, sağ alt bar, analitik hız rampası, her birikinti hizası, collider/VisualRoot ve geçici modeller korunur. Sonradan görsel değişimi bu sağlık hesabına bağlı değildir.

## Doğrulama

- Yeni9 saf test önce9RED sonra9GREEN; yeni6Runtime önce6RED sonra6GREEN. İncelemenin abonelik sırası regresyonu da RED→GREEN. Son tam takım240EditMode+53PlayMode: önceki231+46 dahil,0başarısız.
- Gerçek RunLoop/sağ alt bar pointer handler'ı:0.5sn yan açıklık100→97;6sn üstte97;sonraki1sn98. Kapasite200'de197→197→198 veıslaklık.01. HUD CAN97/100→98/100, model property block rengi güncellendi.
- Tek10sn karede yalnız ilk5sn yağmur:30can; sonraki2sn üstte70→71. Pause, aynıRun disable/reenable, intro/Fan,Lost/Results, ölümden iyileşmeme ve yeniRun reset kontrol edildi. Native sayaçta eksik şemsiye örneği0.
- Üretilen ilk sol minibüs/uzak şerit: şemsiyeüstte10sıçrama+0yağmur=10kayıp/H90; doğruyan0.5sn≈3sıçrama+3yağmur=6/H94; yanlışyan10+3=13/H87. `RainAndSplash.png` H94/%6ıslak ve sağ alt barı gösterir.
- 24.000×.05s ortak adım:1200aktif saniye/5253.75m/20origin.126plandan tamamlanan125'i eksiksiz,141benzersizsu;6525sakin örnekte0araç/0dalga.240zemin kontrolü ve50yol/18çevre/10puddle/4araç/2dalga sınırı korundu. Gerçek gövde hizası hata<.000016m. S11 ile126planın tamamı birebir aynı: can/kuruma üreticinin RNG'sini değiştirmedi.
- Bot20uzakminibüs temasında≈60sıçrama+60yağmur aldı,≈120can kuruyarak geri aldı veH100 bitirdi. Bu kusursuz savunmalı otomasyon sonucudur; nihai zorluk veya insan oynanışı onayı değildir. S23 denge değerlendirmesine açık bulgudur;6/6/1 kuralları sessizce değiştirilmedi.
-882dosyada meta/script0hata/uyarı, missingScript0; sahne ve source bağları doğru. Console1161→1275 aralığında yenierror/warn0; UnityAI NoSubscription logları ve eski21error/23warn geçmişi silinmedi. Final anlık console0/0. Git diff --check içerik hatası vermedi; Windows satırsonu bildirimleri var.
- Bağımsız incelemenin P2'si düzeltildi ve tekrar okundu; açık önemli bulgu0. Kaynak `VERIFICATION_SUMMARY.json`,finaltestJSON'ları,scene/native/defense/long-run kanıtlarıdır.

## Sınırlar ve devam

Bu küçük ortak adımlı PC simülasyonudur;20dakika duvarsaati/FPS veya fiziksel telefon testi değildir. Android/release/S01 cihaz kontrolü ve S19/S20 final sanat açıktır. Görüntüde henüz final yağmur parçacıkları/sesi yok; S12 mekanik ve mevcut ıslaklık sunumunu kapsar. Bir native QA denemesinde kayan nokta eşiği yüzünden.45sn tutuş için.5sn beklenerek kontrol başarısız oldu; QA tetik eşiğine tolerans eklenip gerçek.5sn tekrar çalıştırıldı, başarılı sonuçlar finaldosyalara kaydedildi. Bazı CLI çağrıları domainreload sırasında geçici bağlantı yok/running döndü; bunlar başarı sayılmadı, final tamamlanmış sonuçlar okundu.

RunLoop kayıtlı/Playdurmuş;tick/backgroundkapalı. Commit/push yapılmadı. Sonraki S13: altın toplama ve çalışma anı cüzdanı; ödül akışı tehlike RNG'sinden ayrı tutulacak.
