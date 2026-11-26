# S13 altın toplama ve koşu cüzdanı uygulama planı

> superpowers:executing-plans ile burada uygulanır; TDD ve sonunda tek bağımsız salt okunur inceleme. Şartname PROJE_PLANI.md S13 ve bölüm10'dur. Kullanıcı planın sırayla uygulanmasını yetkilendirdi; ayrı soru/onay akışı yok. Mevcut Unity6000.3.28f1,InputSystem1.20.1,URP17.3,uGUI2.0 ve sahne/model kökleri korunur. Commit/push yok.

Amaç: okunabilir altın dizileri, swept temasla bir kez kazanım, mesafeden ayrı çalışma anı bakiyesi ve HUD/sonuç gösterimi. Kalıcı kayıt S16'dır; mağaza/gerçek ödeme/boost bu görevde eklenmez.

Ruling: ilk güvenli girişte2–4.7aktif sn ve sonraki sakin pencerelerin+1.5–4.2sn aralığında7'li tek şerit dizileri — iki şerit geçişi için hazırlık bırakır, aktif suya para uğruna girmeyi gerektirmez. Riskli para yolları zorunlu değildir; başlangıç ekonomisi ölçümle S23'te ayarlanır. Tehlike üreticisinin IsQuiet mutasyonu çağrılmaz, yalnız mevcut QuietStart/QuietEnd okunur. Şerit seçimi ayrı seed/hash ile belirlenir; Unity Random veya tehlike RNG'sine dokunulmaz.

Ruling: koşu kimliği+artan dizi kimliği+0..6slot tek kazanımı belirler. Cüzdanda yalnız mevcut dizinin bit defteri tutulur; yeni dizi eski kimlikleri emekliye ayırır. Eski nesne/replay/run reddedilir, bellek koşu süresiyle büyümez. AynıRun disable/enable para sıfırlamaz ve geçmiş temasla kazanç yapmaz; yeniRun sıfırlar.

- [x] Saf RunCoinWallet: tek kredi,eskiRun/eskiDizi/slotret,bakiye-mesafe ayrımı ve bounded bitdefteri testleri RED→GREEN. CoinSequence: seedlişerit,7okunaklıkonum,quietiçigüvenliaralık,swepttemas/sıçrama-nohit,determinism.
- [x] RunCoinController PreparingStep'te yalnız yeni güvenli pencereyi hazırlar; CompletedStep'te sağlık çözümünden sonra canlı koşuda mevcut swept hareketle toplar. Coins ancak görseli oluşturulunca aktif olur. Geçmiş/catchup yok,originmutlakkonum,pause/Fan/Lost korunur. CoinPickupView davranış kökü+VisualSlot ve ençok14poolnesnesi. Lifecycle ve gerçek temas testleri RED→GREEN.
- [x] Kaynak CoinPickup/RunCoinRoot prefablarını oluştur ve mevcut coin sanatını kullan. RunLoop'ta session/runner/director/prefab bağla. Mevcut uGUIHUD'a raycast almayan altın satırı ve sonuç bakiyesi ekle; kontrol/swipe/bar/diğerHUD korunur.
- [x] Tam önceki240Edit+53Play regresyonu,gerçeksahnede7altın/dubletemas/pause/reenable/reset/loss/visualswap ve uzun origin/quiet/boundedpool/aynıseedtehlikeplanı kontrolü.882öncekidosyaya eklenenmeta/console/source/sahne kontrolü; bağımsız inceleme,rapor/denge/plan/AGENTS/devam kaydı. SonrakiS14.

Tamamlandı:252Edit+59Play,native7tek-kredi/210uzunkoşu/4oran,899meta0/0. Ek rulings: geçaçılışta geçmiş zaman işaretliintegralle hesaplanır ama geçmişslot oluşturulmaz;havuzpozu etkinleştirmeden önce atanır. İncelemeP2RED→GREEN ve yeniden okuma kapandı. Kanıt docs/evidence/S13_ALTIN_CUZDAN.md;sonrakiS14.
