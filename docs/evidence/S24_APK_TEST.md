# 30 Kasım 2026 arkadaşlarla Android testi

APK üretimi ve paket doğrulaması tamamlandı. S24 cihaz oynanışı/FPS ölçümü IN_PROGRESS.

| Özellik | Sonuç |
|---|---|
| Dosya | Builds/KuruKal-Test-0.1.0.apk |
| Boyut | 46.239.072 bayt, 46,2 MB |
| Paket | com.staydry.kurukal |
| Telefonda uygulama adı | StayDry |
| Sürüm | 0.1.0, versionCode 1 |
| Platform | Android API 25+, ARM64 |
| Hedef SDK | 36 |
| Ekran | Portre |
| Kod | IL2CPP, BuildOptions.None |
| Sahne | RunLoop |
| İmza | Android Debug sertifikası, APK Signature Scheme v2 doğrulandı |
| Hizalama | zipalign 4 bayt ve 16 KiB native sayfa kontrolü geçti |
| Debuggable | false |
| Paket girdisi | 565 |
| Gerçek telefon oynanışı | Henüz yapılmadı |

Unity 6000.3.28f1 açık Android editöründe BuildPipeline.BuildPlayer başarılı oldu. Süre 948,5 saniye, hata sayısı 0, uyarı sayısı 971. Uyarı kayıtlarında com.unity.ai.inference/Sentis ConvGeneric ve SliceSet shader varyantları yoğunlukta. Projenin Runtime kaynaklarında Unity.InferenceEngine/Unity.Sentis/Unity.AI.Inference kullanımına rastlanmadı. Uyarılar nihai cihaz oynanış testiyle değerlendirilmelidir.

APK tek dosyadır. ARM64 libil2cpp.so, libunity.so, AndroidManifest.xml ve Unity boot.config girdileri kontrol edildi. Minimum API, paket kimliği ve ARM64 ABI, aapt ile doğrudan APK üzerinden okundu. İmza apksigner, hizalama zipalign ile doğrulandı.

SHA-256

`327DC7A64C86CB207F3B00D79A932487FAD117FDEBCFEBBEA5E3802DF01BE444`

Doğrulama kaydı Gemini/15_APK_Verification.json. APK, libfile_5c972b9ea7288191845bc3fc0b421fcb kimliğiyle ayrıca teslim edildi.

Güncel karakter görsel ölçeği koşuda 1,50, kapıda 1,10. PlayerRoot birim ölçek davranışı ve ana ekranın hazırlık paneli yerine kendi kamera kadrajına öncelik vermesi bu derlemenin kaynak kodunda bulunur. Bu APK için telefon üzerinde açılış, swipe, kamera, dalga/araç hizası, duraklatma/geri sayım, yeni hazırlık/iptal, kayıp/fan ve FPS ölçümü bekliyor. Önceki EditMode/PlayMode sonuçları güncel telefon doğrulaması olarak sunulmadı.
