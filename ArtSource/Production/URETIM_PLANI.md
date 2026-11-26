# Kuru Kal varlık üretimi

İstek: Kullanıcının onaylı kırmızı üstlü A karakterinden başlayarak çizim ve düzenlenebilir 3D dosyalarını üretmek. Bu oturum soru/onay turu veya oyun kodlama görevi değildir; kullanıcı üretimin devralınmasını istedi.

Teknik yol: Blender 4.5.16 LTS (taşınabilir), Python ile tekrar üretilebilir mesh/rig/materyal/animasyon yapımı; .blend kaynak, FBX/GLB dışa aktarım, gerçek modelden PNG önizleme. Imagegen ekipman ve araç/çevre konseptlerini üretir. Procedural 3D karakter ilk modelleme geçişidir; görsel referansın birebir AI rekonstrüksiyonu diye sunulmaz. Unity gameplay kodu yazılmaz.

- [x] Onaylı karakter referanslarını proje içine koru.
- [x] Ekipmanlı karakter konseptini üret ve kaydet.
- [x] Blender taşınabilir sürümünü resmî SHA256 ile doğrula.
- [x] Ortak rig'li karakter, ayrı kıyafetler ve 8 kombinasyon.
- [x] Açık/kapalı şemsiye, 0/25/50/75/100 ıslaklık materyal örnekleri.
- [x] Otomobil, minibüs, motosiklet/sürücü ve fan/altın/elmas.
- [x] Modüler asfalt, yaya yolu, bordür/köşe, oluk/ızgara, bina/dükkân ve dekor.
- [x] UI/VFX kaynak görselleri ve animasyon başlangıçları.
- [x] Kaynak/FBX/GLB/önizleme doğrulaması, dosya kataloğu ve ZIP teslimi.
- [x] Gerçek Unity import ve varlık ölçü kontrolü; yapılmadıysa açıkça kaydet.

Her parça ayrı model/nesne kimliği taşır. Kıyafetler ayrı takılabilir nesnelerdir; ıslaklık materyal ile değişir. Güncel dosya listesi manifest.json ve STATUS.json içindedir. Resimler model diye, model de test edilmiş oyun sistemi diye sunulmaz. Kaynak dosyalar oyun projesinin dışındaki ArtSource'ta hazırlanır; seçilmiş exportlar Unity varlık klasörüne alınır.

V01 üretim geçişi kaydedildi; bu onay final sanat/cihaz testi onayı değildir. Son kalite düzeltmeleri ve devam noktası DEVAM.md/TESLIM_NOTLARI.md içindedir.
