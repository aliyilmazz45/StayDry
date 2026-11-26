# S18 — fanla tek devam, dikey ekran ve su hizası

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki S19: mevcut karakter/kıyafet/animasyon bağlantıları. Mevcut geçici sanat korunuyor.

## Kullanıcının ekran ve sıçrama düzeltmeleri

Oyun dikeydir. PlayerSettings Portrait/540×960; yatay otomatik dönüş kapalı. Editor/PortraitPreview aktif GameView grubunda 540×960 seçer ve RunLoop Play açılışında uygular. Menüden StayDry → Portrait Game Preview ile de seçilebilir. Yatay4K önizleme özellikle seçilip Play kapatılıp açıldı: **otomatik540×960** olarak döndü. 960×540 yalnız yardımcı UI kontrolü olarak kullanıldı; final önizleme portredir.

Üretilen birikintide karakter **yakın z kenarına**, aracın **ön tamponu uzak z kenarına** aynı zamanda gelir. Önceki merkez hizası bu isteğe göre değişti. PuddleCenterZ = gelecekteki oyuncu z +1.5m; VehicleStartZ = PuddleCenterZ+1.5+frontOffset+aynı süre araç hız integrali. Üretim TrafficController/EncounterKinematics/EncounterPlan EdgeAligned=true; araç sweep'i ön tampon koordinatıyla, zaman çözümü aynı analitik integralin offset eşlemesiyle işler. Hız/hasar/yan menzil tablosu değişmedi. Eski pure/helper varsayılanları legacy merkez davranışını izole testler için korur; üretim kaynak ve sahne yeni modda.

Front offsetleri kaynak modellerin ölçümüne göre yazarlık verisidir: motor1.04,otomobil1.83,minibüs2.31m. Kaynak z alt sınırları sırasıyla-1.038587/-1.829333/-2.308891m; birikinti görünümü yaklaşık[-1.509,1.491]. Runtime mesh veya çocuk adına göre hasar değiştirilmez. Yeni araç modeli takılırken VisualRoot poz/ölçeği bu sabit tampon sözleşmesine uyarlanır veya yazarlık verisi ve testleri birlikte güncellenir.

Gerçek üretilen ilk olayda karakter z31.35=yakın kenar, tampon z34.35=uzak kenar. Sapmalar yaklaşık2.84e-14/7.11e-15m; uzun koşuda da aynı ölçüm yapıldı. Karakter suyu terk ederken aracın daha yeni girmesi şeklindeki eski orta noktaya dayalı zamanlama kaldırıldı.

SplashWave görünümü artık tek uzayan blok yerine **12 ayrı su parçası** gösterir. Parçalar mevcut su materyaliyle havuzlanan kaynağın çocuklarıdır; kare başına Instantiate ve collider yoktur. Parça sayısı hasar sayısı değildir: tek wave/pass kimliği ve tek temas kaydı korunur. Su hızı8m/sn,dalga kalınlığı/menzil ve ham hasar aynıdır. Bu geçici efekt sunumudur; final su sanatı/ses ve cihaz bütçesi S20/S24'te kalır.

## Devam ve fan

İlk kayıpta açık kart: **1 elmas**, aynı koşu,100can/tam kuruma,başlangıç can bonusları yenilenmez,koşu başına en fazla1devam. Koşuyu bitirmek ücretsizdir. Yetersiz elmasla devam düğmesi pasiftir. ProfileStore.Continue güncel RunId için elması önce kalıcı olarak bir kez düşürür; sonra Fan başlar. Çift çağrı veya aynı işlemin tekrarı ikinci kez harcatmaz. Yazım hatası enjekte edildiğinde Lost'ta kalır;elmas/can değişmez.

RunContinueController mevcut RunSession phase saatini kullanır. Fan2.5sn sürer;mesafe,aktif saat,hız,zorluk,koşu altını ve RunId durur. Can kapasitesi100'e iner ve Fan ilerledikçe H0→100/W1→0 olur. İlk can bonusları yenilenmez. Şemsiye %80/%20 modları korunur; cooldown,eski pointer ve komutlar temizlenir. Başlangıç stoğu yeniden tüketilmez. Mevcut IT03_Fan modeli VisualSlot altında geçici sunumdur; yeni sanat üretilmedi.

Yakın araçlar,dalgalar ve encounter birikintileri kaldırılır;geçiş sayacı/Director kabul geçmişi/RNG sıfırlanmaz. Director mevcut daha geç güvenli takvimi koruyarak en erken aktif zaman+2.2'de yeni denemeye izin verir. Normal4sn uyarılı ilk dalga dönüşten en erken6.2sn sonra gelebilir;nefes arası veya mevcut takvim bunu geciktirebilir. İlk native yeni dalga +7.85sn ve4snuyarıyla geldi.

Fan sonrası **2 aktif saniye** geçici koruma tüm hasar/yağmur kaybını keser. Üstten yağmur normalde1hamcan/sn olarak kalır;bu oran değiştirilmedi. Koruma sınırını aşan adım yalnız koruma sonrası süreyi işler. Pause,fokus kaybı,uygulama arka planı ve komponentin Fan sırasında kapanması phase saatini dondurur;fokus geri gelince kendiliğinden açılmaz. İkinci kayıp otomatik Results olur;ikinci elmas veya boost harcaması yoktur. Yeni koşu başlatılırsa normal yeni RunId/başlangıç kuralları uygulanır.

## Doğrulama ve kanıt

- **305 EditMode +96 PlayMode** başarılı;önceki300+90dahil. Fan4 RED→GREEN,kenar hizası4 RED→GREEN. Salt okunur inceleme odak kaybı ve source prefab flag'i için2P2 buldu;birer RED testle tekrarlandı,onarılıp tam takım tekrar geçti. İlk unused-field stub uyarısı finalde yok;console geçmişi silinmedi.
- Native izole profilde3→2elmas,aynıRunId/10.55aktif sn/31.65m/7koşu altını korundu. Seçili beş stok2'de kaldı. Yakın araç/dalga/birikinti0;trafik sequence1 korundu. Fan yarısında C100/H50/W.5;tamamında100/100/0. Şemsiye koruma .8 kaldı ve cooldown0 oldu. Pause50s aktif/phase zamanı ilerletmedi.2s koruma ve sonrası hasar,ilk yeni uyarı ve ikinci kayıpta Results doğrulandı.
- Ayrı Play açılışında elmas2,beş stok2,toplam birikim217 (ilk7+uzun koşu210) yüklendi;eski ödenmiş RunId tekrar harcatmadı. Aktif koşu konumu devam ettirilmez: Ready/yeniRunIdboş. QA kayıtları `S18/native-profile` ve `native-profile-replay` dizinlerindedir;üretim kaydıyla karışmaz. Final directoryOverride boştur.
- Fan/kayıp kartı ve metinler540×960,360×800,320×960 ve yardımcı960×540oranlarında safeArea içinde. Önceki sağ alt bar/swipe/iki pointer/tekgesture tekşerit/eskidrag reddi tekrar geçti. Yatay4K→yenidenPlay→540×960 otomatik testi cold-profile.json içindedir.
- 24.000×.05sn ortak adımla1200aktif s,5253.75m,20origin,157plan/157tamamlanan olay,179dalga ve210altın. Oyuncu yakın-kenar hatası en çok1.22e-9m;tampon hata5.69e-13m;render örtüşme hatası7.22e-6m. Nesne üretimi yol50/çevre18/su10/araç4/dalga2 ile sınırlı kaldı. Yeni kenar/tampon zamanlaması rezervasyon bitişini etkilediğinden eski161 olayla birebir akış iddia edilmiyor;yoğunluk aralıkları değişmedi. Bu hızlandırılmış PC kontrolüdür,telefon FPS ölçümü değildir.
- İlk native uyarı probu planı yalnız1aktif sn bekleyip erken hata verdi;Director daha geç mevcut güvenli takvimi koruyordu. Oyun kodu değiştirilmeden probe bekleme sınırı düzeltildi ve bağımsız yeni QA profilde tüm native döngü yeniden geçti. QA_NATIVE_NOTE.md ilk başarısız probu başarı saymadan kaydeder.
-985meta/kaynak dosyasında0hata/0uyarı,missing0;tekFan/session/health/traffic/director/profile. KaynakTrafficRoot veRunLoop EdgeAligned=true,Wave12parça/collider0. Fan/UI/model kaynakları bağlı;eski shop/health/input/VisualRoot bağları korundu. Yeniconsolehata/uyarı0. Playdurmuş,sahnekayıtlı,540×960portre,autoTick/backgroundkapalı,commit/pushyok.

Özet `S18/VERIFICATION_SUMMARY.json`;ham kanıtlar edit-final/play-final,native-encounter/native-fan-half/native-fan-finish,cold-profile,long-run,scene-final,meta,console-final. Görseller FragmentedSplash.png,FanHalf.png,ContinueChoice.png. İnceleme REVIEW.md.

Telefon/Android/release/FPS,insan zorluk/ekonomi onayı ve final sanat/ses açıktır. S18 PC tamamlandı. Sonraki S19'da mevcut geçici sanatla karakter/kıyafet/animasyon bağlantıları incelenir;bu adım yeni final model üretmiş sayılmaz.
