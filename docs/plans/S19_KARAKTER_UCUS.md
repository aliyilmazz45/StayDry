# S19 mevcut karakter bağlantıları ve su uçuş avansı

> executing-plans/TDD,tek final saltokunur inceleme. PROJE_PLANI S19/son kullanıcı isteği/AGENTS bağlayıcı. Mevcut6000.3.28f1/URP17.3/Input1.20/uGUI/Pipeline korunur. Yeni sanat üretme,commit/push yok.

- [x] Üretim su uçuşu avansı: ArrivalAt=spawn+4,EmittedAt=ArrivalAt-.20. PuddleCenter=playerIntegral(ArrivalAt)+1.5,araçStartZ=uzakkenar+frontOffset+vehicleIntegral(emissionLead3.8). WaveSpeed8/hasar/menzil değişmez. Avans min(.20,WalkHalfWidth/WaveSpeed);legacydefaultfalse eski4smerkez/kenartestleri korunur. Sonraki olay aralığı plan.LeadSeconds ile hesaplanır;Fanpostpone +2.2+avans ileilkdalgaenaz6.2korunur. V3/4.5tüm etkilenenşeritlerdesavunmasızisabet/noautoevade ve 2.2suyarı testleri.
- [x] Eight gear masks map to existing CH04_01..08,commonrig/oneactivevisual. Raincoatbit1/boots2/hat4;prefab indices[0,2,3,6,1,4,5,7]. Mutable stats yok;gear snapshot RunStarted'da,Readyselectionpreviewgörselonly,Pausedbuyappearancecurrentrungearideğiştirmez. Fanaynıoutfit100capacity,ıslaklıkCharacterWetnessViewtekHPkaynağı.
- [x] CharacterVisualBindings serializedanimationRoot/8clips/rightupperforearmhand;editor authoring names only,runtimenodefindyok. CharacterPresentation ortakCompletedStep/StateChanged ileclipSample;Animatorlar kapalı/rootmotionfalse;modelrootposekorunur. Idle/Entry/Run/StepL/R/impact/Lost/Fan. Pause/focusFreeze;stride baselineDistance/3,ikinciaktif saat yok.
- [x] UmbrellaGrip hedefi stableTiltPivotaltında(.0,.0,.0),mevcut grip authored(.19)VisualSlot-.19tamamlar. Sağkol2boneIKpostLateUpdate;body/collider/kameratarget/pivot/yolkimliği değişmez. Yeni modellerin bindings/clip/ölçek/refslotları authoring iledeğişebilir. Renderingkalitesi/clothdelinmesi/lisansnotları finalonaydeğildir;8 varyant ortakrigyerelprototiptir.
- [x] Edit/PlayRED→GREEN,mevcut305+96regresyon,nativecar/motor/minisuavansı/noautoevade+run/pause/swap/8kıyafet/fan/wet/grip/anchor;uzunpool/portre/source/meta/console. S19PCentegrasyonilefinalartistikkabulayrılır;tasarımüretimiertelendiğindenfinalsanatS19IN_PROGRESSkalabilir,bağımsızS20ilerlemeistisnasıaçıkyazılır.

Ruling: kullanıcı kontrolleriiçinrutinseçimyetkisini verdi;yeniden tasarım onayı yok. Avans .20 seçildi: merkezşerite1.65/8=.20625s uçuştayken yakına .55/8±bodyr/thickness bandı;V4.5tdeyakınşerit zbandına girişi .151s<.17125su bandı sonu,otomatikıskalamayaratmaz. Ölçümle doğrulanacak.

Doğrulama tamamlandı: docs/evidence/S19_KARAKTER_UCUS.md. S19 PC entegrasyonu geçti; final sanat ertelendi, S20 bağımsız ilerleme istisnası kaydedildi.
