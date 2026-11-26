# S14 boost seçimi ve stok kontrolü uygulama planı

> superpowers:executing-plans ile burada uygulama, TDD ve sonunda tek bağımsız salt okunur inceleme. Şartname PROJE_PLANI.md bölüm8/S14. Kullanıcı görev sırasını yetkilendirdi; ayrı tasarım/onay turu yok. Mevcut Unity6000.3.28f1/paketler/RunLoop/sanat korunur,commit/push yok.

Amaç: yağmurluk+50,çizme+30,şapka+20,yan koruma70→80%,bekleme20% kısa; her türden bir seçim,stok0reti,ücretsizboostsuz başlangıç. İstatistik anlık seçimin değişken görünümünden ayrı immutable snapshot'tır.

Ruling: mevcut PCbaşlangıç köprüsü S14'te hazırlık kartına yönlenir; beş türde3deneme stoğu gösterilir. Seçim,menüyü açma,iptal ve S14testbaşlangıcı stok düşürmez. S15 gerçek aktifbaşlangıç tekRunId işlemiyle tüketim/girişanimasyonunu ekleyecek; bu geçici sınır raporda açık kalır. Kalıcı stok S16,mağaza S17'dir. Yeni seçim menüsü önceki seçimi otomatik tekrar işaretlemez. Görseller otomatik kıyafet değiştirmez; S19 görünümden ayrı kalır.

Ruling: RunSessionController başlangıç snapshot'ını RunStarted öncesinde kurar; sağlık/şemsiye mevcut tek yazıcıları reset sırasında okur. Normal legacyRestart/Begin snapshot'ı boşaltır; saf testlerin Inspector tuning varsayılanları korunur. AynıRun reenabling bonusu yeniden doldurmaz, Fan yeni seçim değildir. Seçim sırasında dünya pause/Ready'de kalır; pointerlar resetlenir. Eski doğrudan QAbaşlangıçları hazırlık overlay'ını kapatabilir ama üretimBaşla valid stok snapshot'ını kullanır.

- [x] BoostInventory/BoostSelection/RunLoadout saf kuralları:32kombinasyon,boşstok,yinelenentoggle,deseçim,negatif/invalid,stok değişincehazırlıkret,snapshotdeğişmezliği,100–200/%70–80/%0–20;RED→GREEN.
- [x] RunBoostController hazırlık/seçim/start/nocharge ve Session snapshot;Health/Umbrella reset bağlantısı. Runtime seçimde zaman ilerlememe,200başlangıç,aynıRunreenablede bonus tekrarverilmeme,şemsiye%80/%20 ve5ssınırı,Fan/newRun/stok0/çifttıklamaret testleri RED→GREEN.
- [x] uGUI BoostPreparation kaynakprefabı+RunBoostRoot;mevcutHUDrestart/klavye köprüsünü hazırlığa yönlendir.5seçim,stokadetleri,etkiler,can/koruma/beklemeözeti,boostsuzBaşla,bloklayıcı/safeAreauyumlu menü. Koşu ekranında swipe/sağaltbar aynen kalır;görsellerdeğişmez.
- [x] Önceki252Edit+59Play dahil tamtakım,nativegerçekbutonlar/0stok/nocharge/iptal/200ve100/HUD/şemsiyeoranları/koşuUIgeri dönüşü.4PCoranı,meta/console/source/sahne/bağımsızinceleme;rapor/denge/ana plan/AGENTS/devam. SonrakiS15.

Tamamlandı:263Edit+66Play,32kombinasyon/nativegerçekbuton/4oran/918meta0/0. Ek rulings: açıkhazırlıkSpaceileResumeedilemez;globalEnterstandartUIsubmitileçakışmaz. P2regresyonRED→GREENvebağımsıztekrarokumakapandı. Kanıt S14_BOOST_SECIMI.md ve S14/VERIFICATION_SUMMARY.json;sonrakiS15.
