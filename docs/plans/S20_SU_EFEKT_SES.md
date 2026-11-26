# S20 su hissi, efekt ve ses uygulama planı

Goal: mevcut sanatla sıçramayı okunur hale getir;yağmur/şemsiye/darbe/kuruma/fan/coin/araç seslerini ortak olaylara bağla. Kullanıcı rutin uygulama için devam yetkisi verdi;ayrı tasarım onayı isteme. Kaynak6000.3.28f1/URP17.3.0/Input1.20/Pipeline1.0.1;no package upgrade,no commit/push.

Spec: PROJE_PLANI S20 ve son kullanıcı isteği. Mevcut8outfit/74FOV/swipe/sağaltbar/yağmur1ham-sn/hasar8m-sn/0.20uçuş avansı korunur. Final sanat/cihaz bütçesi açık.

Diagnosis: SplashWaveView 12küçük sinüs damlası;motor(1.1+.6)/8=.2125sn sonra dünya view'u hemen havuza döndürüyor. Su perdesi/yükselme/çökme yok. Yalnız hızı düşürmek önceki temas adaletini bozar. Öneri: fiziksel cephe aynı hız,3ayrı kıvrımlı su perdesi +12balistikdamla ve .9–1.1sn görsel iniş/sönüm;kozmetik kuyruk yeni hasar vermez. Görsel ömrü temas kaydından ayrılır,sınırlı32havuz,reset/fan temizlenir. Bu görünüm seçimi uygulayıcı kararı;insanhissiyat kabulü S23'te açık.

- [x] T1 RED→GREEN SplashWaveView/SplashWorldController: endAftermath/3loblu superdesi/12damla/ani popyerine scale-sönüm;pause/reset/origin/pool teması değiştirmeden. Tests existing viewafterdamagewindow fails first;new retirement bounded check.
- [x] T2 RunFeedbackController: tek session CompletedStep/phase/RunStarted ile manual ParticleSystem rain/impact/shield/drying/fan/coin. Splash ContactResolved görsel olayını ekle,hasar yazıcısı değişmez. Mevcut11WAV tek8voice+rain/fanloop,AudioListener mevcut profil gain tek sahip;muted/pause/focus/reset/disable/eski olay tekrarları kontrol edilir. Sound olmayan görsel uyarı ve bar korunur. Ayrı frameclock/RNGhazard yok. Collider0;PS maxrain96,event24,fan32. Başlangıç/mağaza yeniden üretme.
- [x] T3 sourceprefab/sahne/clipimport/mat bağlantısı;native portre çokkare sıçrama/rain/impact/umbrella/fan/pause/gain/coin/drying;full329Edit100Playregresyon,longsim bounded/0meta/console. Taze saltokunur finalreview;P2bulguvarsa RED→GREENfullsuite. Görseller/hisses doğrulaması raporda kesin kalite onayı sayılmaz.
- [x] T4 PROJE_PLANI/AGENTS/denge/ArtSource/README ilerleme ve kanıt. PCentegrasyon tamamlanırsaS21 bağımsızilerle;S19/S20finalsanat/cihaz açık.

Review focus: fiziksel waves.EndTime/rezervasyon ayrıkozmetik end;poolview0leak;LateUpdate pausefreeze;originrebaseafterwave;reentrantLoss/Fanresetduringevent;disablemissedRun;audioProfilegainonewriter;pausedoneshotresume;rain/PSautoUpdateoff;FXeventhealthhasar kaynağı değil.

Ruling: önceki birikimli yerel değişiklikleri commit/worktree ile yeniden taşımıyoruz;Unity açık mevcut projede devam,kaynak dosyalar ve hamkanıt korunur. Ses kazanımı profil AudioListener tek katmanıdır;Mixerasset yok,bu görev için özel UIileMixer kurmuyoruz.

T1–T4 PC tamamlandı:329Edit+112Play,1023meta0/0. Finalreview2P2 ve nativeemissionbug RED→GREEN;rapor docs/evidence/S20_SU_EFEKT_SES.md. SonFX/ses/cihaz/insankabulü açık,S21 bağımsız devam.
