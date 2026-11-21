# StayDry / Kuru Kal

Android için yağmur temalı, tek oyunculu, stilize 3D sonsuz koşu demosu.

## Projeyi açma

Unity Hub → Add project from disk → bu deponun içindeki `StayDry` klasörünü seç.

- Unity Editor: **6000.3.28f1**
- Render pipeline: **URP 17.3.0**
- Başlangıç sahnesi: `StayDry/Assets/Scenes/SampleScene.unity`
- Dokunma girdisi: Input System **1.20.1**
- Unity Assistant: **2.22.0-pre.1** (ön sürüm)
- Unity CLI / Pipeline: **1.0.1**

`Library`, `Temp`, `Logs` ve `UserSettings` Unity tarafından yerelde üretilir; Git'e eklenmez. `Assets` dosyaları kendi `.meta` dosyalarıyla, `Packages` ve `ProjectSettings` ile birlikte saklanır. Android derleme çıktısı henüz alınmadı; oynanabilir oyun sistemleri henüz uygulanmadı.

## Proje belgeleri

- [Çalışma kuralları](AGENTS.md)
- [Şartname ve kalıcı ilerleme kaydı](PROJE_PLANI.md)
- [Referans araştırması](docs/REFERANS_ANALIZI.md)
- [Denge önerileri](denge-ayarlari.json)
- [Çizim ve 3D model üretim rehberi](docs/GORSEL_MODEL_URETIM_REHBERI.md)

Kontroller: solda dört yönlü controller, kısa geri hareket; yine solda ayrı sağ/sol sürüklemeli şemsiye barı. Ayrıntılar ve henüz test edilmemiş sayısal öneriler proje planındadır. Geliştirme, ayrı ders programı yerine oyunu birlikte yapıp her adımı açıklayarak ilerler.
