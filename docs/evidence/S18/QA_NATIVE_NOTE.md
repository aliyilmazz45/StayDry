# Native uyarı probu bekleme düzeltmesi

İlk FanFinish kontrolü ilk planı yalnız1aktif saniye bekledi. Director mevcut daha geç güvenli NextAttemptAt değerini koruduğundan yeni plan o aralıkta yoktu ve probe yanlış biçimde hata verdi. Önceki ödeme/kuruma/2s koruma kontrolleri geçilmişti. warning-probe.json ve resume-decisions.json:ilk yeni olayE2,t=14.3738üretim/18.3738dalga,4suyarı;Fan başlangıcı10.55,ilkdalga+7.82s. Oyun kodu değiştirilmedi. Probe üstbekleme100aktif sn olarak düzeltildi ve native-profile-replay izole yeni profilde tüm döngü yeniden doğrulanır. İlk boş sonuç başarı sayılmaz.
