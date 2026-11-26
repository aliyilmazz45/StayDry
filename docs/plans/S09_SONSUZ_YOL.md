# S09 — sonsuz yol, havuz ve origin

Şartname PROJE_PLANI S09/15.1 ve güncel AGENTS. Mevcut proje/sanat/paketlerle superpowers:executing-plans, TDD ve tek son salt okunur inceleme. Commit/push yok, sahne yedeği alınır.

- [x] Saf StreamWindow:4m yol,12m çevre/puddle bölgesi, aday36m arka160m ön. Negatif sınırda floor;100km'de sabit count ve kesintisiz uçlar. Seed+run+bölge+taraf kimliği; ilk24/60/84m suyu koru, sonrası aralıklı. S10 desen seçimi değil. RED→GREEN.
- [x] PrefabPool inactive rent/explicit activate, tek return, üst sınır ve aynı nesne reuse. Yol64,çevre24,puddle24,wave32,traffic profil başı2 aday kapak. Kaynak model/GUID ve kalıcı root ayrımı korunur; reuse eski pass/wave durumu taşımaz.
- [x] EndlessWorldController ortak step hazırlığı/sonu, dinamik puddle register/configure/unregister ve aktif wave pin'i. Eski StreetRoot EditorOnly editör önizlemesi olarak korunur; runtime kapanır; yeni pooled yol/çevre. Runner+camera+world origin rebase mantıksal score/saat/ID'yi değiştirmez.100m koruma yalnız doğrulamadan sonra kaldırılır.
- [x] Splash/traffic görünüm havuzları; üretim pass register/close kapanmış pass replay'ini engeller ve dedup kaydını bırakır. Runtime trafik token'ları run+monoton sıra olur; tarihsel GUID biriktirme gerekmez. Legacy generic test API'si korunur. Yeni araç yolculuğu yüklü alana ve6.5m/s oyuncu ileri tahminine sığmazsa kapak büyütmek yerine red.
- [x] Tüm eski testler + uzun küçük fixed-step koşu, bounded aktif/pooled sayılar, zemin/raycast/uçlar, backstep, aktif wave/araç/puddle/kamera rebase, yeni run/replay/model swap. Meta/console/görüntü/bağımsız inceleme, plan/denge/AGENTS/devam güncelle; sonraki S10.

Ruling: S08 finite TrafficSequencePreview korunur; sonsuz yol sonsuz karşılaşma üretimi sayılmaz. Long-run QA ortak saatin tüketicilerine küçük sabit adımlar verir; ışınlamayı normal oynanış diye sunmaz. Telefon/Android/performance ve devasa tek-kare stall nihai denetimi S24'te açıktır.

Sonuç: DONE_PC. Kanıt docs/evidence/S09_SONSUZ_YOL.md ve S09/VERIFICATION_SUMMARY.json. Ruling: ilk kirada lifecycle erken aktivasyonunu önlemek için inactive staging parent eklendi; RED0beklenen/1gerçek→GREEN. Test helper ayrı isimli MonoBehaviour dosyasında,842dosya meta0/0. Sonraki S10.
