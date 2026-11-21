# S00 belge doğrulama kaydı

Tarih: 2026-11-22 (Europe/Istanbul). Yöntem: Python 3.12.7 ile JSON parse, sabit kural karşılaştırması, belge taraması ve SHA-256/byte karşılaştırması. Bu bir oyun algoritması çalıştırması veya Unity testi değildir.

## Sonuçlar

- PASS — JSON sözdizimi geçerli
- PASS — Kilitli can bonusları 100+50+30+20=200
- PASS — Kilitli altı yönlü hasar satırı korundu
- PASS — 5 sn, temel koruma ve tek devam kuralları korundu
- PASS — Üç şerit, iki yol rezervasyonu ve gerçek ödeme kapalı
- PASS — Yeni kontroller solda; geri/ileri sınırı ve bar eşikleri tutarlı
- PASS — Beş üretim evresi ve yedi desenin ağırlıkları geçerli
- PASS — S00 DONE, S01 sonraki görev, diğer 25 görev TODO
- PASS — Eski ana kontrol tarifleri kaldırıldı
- PASS — Araştırma kanıt sınırı, kaynaklar, sözde kod ve ölçüm planı mevcut
- PASS — Unity/C# dosyası oluşturulmadı
- PASS — İki kök birebir aynı: AGENTS.md
- PASS — İki kök birebir aynı: PROJE_PLANI.md
- PASS — İki kök birebir aynı: denge-ayarlari.json
- PASS — İki kök birebir aynı: docs/REFERANS_ANALIZI.md
- PASS — Hasar/uyarı örnekleri aritmetik olarak doğru

## Güncel dosya SHA-256 değerleri

- `AGENTS.md`: `df471d0ef213ff826d319f36322181b5a5173de2364537f93eb93e80be5cc50f`
- `PROJE_PLANI.md`: `2a80ecab67ac76f271b7f2cbba1132a4ff69ae63f76d0f6c0088ab71fcef352c`
- `denge-ayarlari.json`: `c23cf6026815293185f3460cb0a2ba8d32054f12710b21e0045d4407a8f1df1c`
- `docs/REFERANS_ANALIZI.md`: `61725cd2371e1c8f46440e4732d3e914813e01e6e22872a8b119c96f24a17110`

## Kanıt sınırı

Resmî kaynakların URL/tarih/sürüm sicili ../REFERANS_ANALIZI.md içindedir. Yetkili iki klasörde oyun paketi/runtime hedefi bulunmadı; bilgisayarın tamamı/telefonlar taranmadı. REA binary analizi, Unity derlemesi, Play Mode, cihaz ergonomisi, retention veya ekonomi oynanış testi yapılmadı. Sonraki görev S01; kullanıcının oluşturacağı projenin gerçek dosyaları kontrol edilecek.
