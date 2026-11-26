# S16 kalıcı kayıt ve hafif yağmur uygulama planı

> superpowers:executing-plans/TDD ve sonunda tek bağımsız salt okunur inceleme. Şartname PROJE_PLANI.md S16 ve güncel kullanıcı isteği. Unity6000.3.28f1/paketler/RunLoop/entry/swipe/sağbar/yoğuntrafik korunur;commit/push yok.

Amaç: altın/elmas/stok/görünüm/ayarlar kapanıp açılınca korunur;eksik/bozuk kayıt kurtarılır,yinelenen başlangıç/devam/satınalma çift harcatmaz. Yeni yağmur1ham can/sn (kullanıcının1–1.5sn/1can aralığında seçildi),kuruma6s/1ham korunur.

Ruling: koşu altını ayrı kalır;ProfileStore her yeni gözlenmiş run-gold yüksekliğinin farkını birikime bir kez ekler. Tek güncelRunId/mask/creditedGold/startCommitted/continueUsed ve monotonicpurchaseoperation yüksekliği bounded işlem defteridir. S17mağaza/S18fanUI eklenmez;tekrar korumalı veri işlemleri hazırlanır. Aktif koşuyu/konumu kaldığı yerden devam ettirme yok,profil kaydı vardır.

Ruling: schema1 JSON,Application.persistentDataPath/StayDry/profile.json. Geçici yazım+flush+aynıklasördeatomikReplace veöncekisağlam.bak. Bozukdosya korunupkarantinaya alınır,yedek yoksa tutarlı0altın/3elmas/3stok/defaultgörünüm/ayarvarsayılanı. Daha yeni schema readonly;üzerineyazılmaz. Orphan.tmp commit sayılmaz. YerelJSON gerçeködeme güvenliği değildir.

Ruling: ProfileController BoostController'dan önce yükler;RuntimeInventory kayıttan eşitlenir. Aktifbaşlangıç gate'i öncekalıcımodele tekdebit kaydeder,sonra mevcut volatil commit/Running/notification sırasını korur;I/O başarısızsa koşu başlatılmaz ve stok düşmez. Para coinChanged olaylarında fark kadar kaydedilir,karebaşınaI/O yok. Pause/focus/quit flush,Settings/Appearance API veri katmanında;S22tamayarmenüsü/S19görünümsunumu ayrı.

- [x] Rain1ham/sn testleri RED→GREEN;kapasite100/200/forced5s/lethal/pause ve savunmabütçesi yeni oranla doğru.
- [x] ProfileData/atomicFileRepository/ProfileStore:eksikdosya,roundtrip,corruptmain/backup,tmp/future/migration,savefailure,tekdebit/coinbank/continue/purchase/ayar/görünüm veclonedefans testleri RED→GREEN.
- [x] PlayerProfileController/stockgate/coinbank/HUDbirikim bağları;sourceprefab/RunLoop,saveoverride yalnızQA. Runtime lifecycle/IOret/coldload/aynırunreenable/güncelprofilUI testleri ilk çalıştırmada GREEN.
- [x] Önceki278Edit+74Play dahil tamtakım;iki ayrıPlayoturumu/gerçekdosya/3→2stok/goldkalıcılık/ayar veappearanceroundtrip,backupkurtarma/yenikayıt/IOhata,noDouble. Yeni.4sRain=.4,5s=5,camera/yoğunluk/4oran/2pointer/scene/meta/console/inceleme. Rapor/denge/ana plan/AGENTS/devam;sonrakiS17.


Sonuç: PC_DONE,295Edit+78Play. Rain3RED/Profile8RED;reviewrequiredfields4RED→GREEN. Nativecold7altın/2elmas/5stok2/ayar,1200aktifsS15exacthazardreplay,4oran,949meta0/0. Ayrıntı docs/evidence/S16_KALICI_KAYIT.md. Ruling: incelemedeki eksik alan hatası için yalnız kök JSON anahtarlarını zorunlu say;varsayılan scalar kabul etme. Backup son işlemi geriye alabilir;bu sınırlama raporda. S17/S18/S22 UI eklenmedi. Playdurmuş/üretimQAoverrideboş/tickbackgroundkapalı;sonrakiS17.
