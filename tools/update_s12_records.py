"""Finalize S12 only after checking saved Unity evidence; does not commit or publish."""
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
ev = root / 'docs/evidence/S12'
def read(name): return json.loads((ev / name).read_text(encoding='utf-8-sig'))
def write(path, value): path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
edit = [json.loads(x) for x in (ev/'edit-final.json').read_text(encoding='utf-8-sig').splitlines() if x.strip()]
play, scene, meta = read('play-final-status.json'), read('scene-final.json'), read('meta-final.json')
native, run = read('native-weather-final.json'), read('long-run-final.json')
defense = [read(f'defense-{i}.json') for i in range(3)]
console = [read('console-check.json'), read('console-final.json')]
assert len(edit) == 240 and all(x['status'] == 'Passed' for x in edit)
assert play['summary']['passed'] == 53 and play['summary']['failed'] == 0
assert native['capacity200SameRawRates'] and native['missingExposure'] == 0 and native['fanFrozen'] and native['introFrozen']
assert run['completed'] == 125 and run['waves'] == run['uniquePuddles'] == 141 and run['missingExposure'] == 0
assert run['quietSamples'] == 6525 and run['health'] == 100 and run['maxRenderedOverlapError'] < .001
assert run['events'] == json.loads((root/'docs/evidence/S11/long-run-final.json').read_text(encoding='utf-8-sig'))['events']
assert all(abs(x['health']-h) < 1e-5 for x,h in zip(defense,[90,94,87]))
assert scene['weatherSource'] and scene['weatherLink'] and scene['healthOwners'] == 1
assert not scene['playing'] and not scene['dirty'] and not scene['activeJoystick'] and scene['missingScripts'] == 0
assert meta['error_count'] == meta['warning_count'] == 0
assert all(not any(e['level'] != 'log' for e in c['entries']) for c in console)
assert all(c['groundTruth']['consoleErrors'] == c['groundTruth']['consoleWarnings'] == 0 for c in console)
assert not read('auto-tick-off.json')['enabled'] and not read('background-off.json')['runInBackground']
summary = dict(task='S12',status='DONE_PC',date='2026-11-23',next='S13',editMode=dict(passed=240,failed=0),playMode=play['summary'],previousS02S11RegressionIncluded=True,
    native=native,defense=defense,longRun={k:v for k,v in run.items() if k!='events'},sameSeedPlansUnchangedFromS11=True,scene=scene,meta=meta,
    console=dict(fromCursor=1161,toCursor=console[-1]['cursor'],newErrors=0,newWarnings=0,retainedHistoricalCounts=console[-1]['counts'],notes='Unity AI Assistant NoSubscription messages are log-level; console was not cleared.'),
    review=dict(importantFindings=1,resolved=1,remaining=0,fix='Explicit ResolvingHealth phase between AfterStepped and CompletedStep',regression='ReenabledHealthFinishesBeforeCompletedStepProducer: RED Running, final GREEN Lost',readOnlyRechecked=True),
    editor=dict(playing=False,autoTick=False,runInBackground=False),commitPush=False,
    limits=['Fixed shared-clock steps are not 20 minutes wall time or FPS measurement','Perfect defense bot fully heals between encounters; S23 human balance still open','No physical phone or Android/release build verification','S14 equipment capacity selection and S18 paid revive remain unimplemented','S20 final rain art, effects and sound remain open'])
write(ev/'VERIFICATION_SUMMARY.json',summary)
(ev/'REVIEW.md').write_text('''# S12 bağımsız inceleme

Salt okunur incelemede bir P2 bulundu: RunHealthController disable/reenable sonrası CompletedStep aboneliği üreticinin arkasına geçebiliyordu. DefaultExecutionOrder olay aboneliklerini yeniden sıralamaz; ölümden önce yeni karşılaşma commit edilebilirdi.

Regresyon önce başarısız oldu: gözlemci Lost yerine Running gördü (`order-red-status.json`). Sağlık artık AfterStepped ile CompletedStep arasındaki açık ResolvingHealth fazına bağlı. Final53Play içinde test geçti; reviewer düzeltmeyi yeniden okuyup ek önemli bulgu olmadığını bildirdi. Reviewer Unity komutu çalıştırmadı; yürütülen doğrulamaları ana ajan yaptı.
''',encoding='utf-8')

report = '''# S12 — yağmur, kuruma ve sakin aralıklar

23 Kasım 2026 · PC doğrulaması tamamlandı · Sonraki görev S13.

Şemsiye yana açıkken saniyede6 ham can yağmur kaybı, baş üstündeyken yağmur koruması çalışır. Son pozitif yağmur/sıçrama kaybından6 aktif saniye sonra baş üstünde saniyede1 ham can geri gelir. Yeni pozitif kayıp gecikmeyi yeniler; sıfır kayıp yenilemez. Kapasite100/200 aynı ham oranları kullanır; üst sınır aşılmaz,0can kuruyarak dirilmez. Pause/intro/Fan/Lost/Results aktif saati ve hava hesabını ilerletmez. S14 gerçek ekipman/stok ve S18 devam ödemesi bu görevde eklenmedi.

## Uygulama

HealthState.Heal ve WeatherTimeline saf hesabı tek RunHealthController üzerinden kullanılır. Şemsiye Stepped'te o aralıktaki gerçek yan açıklık süresini örnekler;5s zorunlu dönüş büyük kareyi ikiye böler. Sıçramalar AfterStepped'te hit.Time'a göre sıralanır; her temastan önce o ana kadarki yağmur/kuruma işlenir. ResolvingHealth aralığın kalanını tamamlar, CompletedStep yeni karşılaşmayı ancak bundan sonra değerlendirebilir. Böylece yeniden açılan bileşende olay abonelik sırası ölümden önce üretim yaptıramaz. Aynı koşuda sağlık kapatılıp açılırsa gözlenmeyen süre geçmiş hasara veya bedava iyileşmeye dönmez; temiz gecikme açılış anından yeniden sayılır. Yeni RunId sağlık ve sayaçları sıfırlar.

RunLoop ve RunHealthRoot kaynak prefabında weatherEnabled=true; sahnede mevcut UmbrellaRoot bağlı. Eski izole fixture'ların varsayılan weather=false davranışı korunur. Tek sağlık/saat/trafik/üretici vardır. Swipe, sağ alt bar, analitik hız rampası, her birikinti hizası, collider/VisualRoot ve geçici modeller korunur. Sonradan görsel değişimi bu sağlık hesabına bağlı değildir.

## Doğrulama

- Yeni9 saf test önce9RED sonra9GREEN; yeni6Runtime önce6RED sonra6GREEN. İncelemenin abonelik sırası regresyonu da RED→GREEN. Son tam takım240EditMode+53PlayMode: önceki231+46 dahil,0başarısız.
- Gerçek RunLoop/sağ alt bar pointer handler'ı:0.5sn yan açıklık100→97;6sn üstte97;sonraki1sn98. Kapasite200'de197→197→198 veıslaklık.01. HUD CAN97/100→98/100, model property block rengi güncellendi.
- Tek10sn karede yalnız ilk5sn yağmur:30can; sonraki2sn üstte70→71. Pause, aynıRun disable/reenable, intro/Fan,Lost/Results, ölümden iyileşmeme ve yeniRun reset kontrol edildi. Native sayaçta eksik şemsiye örneği0.
- Üretilen ilk sol minibüs/uzak şerit: şemsiyeüstte10sıçrama+0yağmur=10kayıp/H90; doğruyan0.5sn≈3sıçrama+3yağmur=6/H94; yanlışyan10+3=13/H87. `RainAndSplash.png` H94/%6ıslak ve sağ alt barı gösterir.
- 24.000×.05s ortak adım:1200aktif saniye/5253.75m/20origin.126plandan tamamlanan125'i eksiksiz,141benzersizsu;6525sakin örnekte0araç/0dalga.240zemin kontrolü ve50yol/18çevre/10puddle/4araç/2dalga sınırı korundu. Gerçek gövde hizası hata<.000016m. S11 ile126planın tamamı birebir aynı: can/kuruma üreticinin RNG'sini değiştirmedi.
- Bot20uzakminibüs temasında≈60sıçrama+60yağmur aldı,≈120can kuruyarak geri aldı veH100 bitirdi. Bu kusursuz savunmalı otomasyon sonucudur; nihai zorluk veya insan oynanışı onayı değildir. S23 denge değerlendirmesine açık bulgudur;6/6/1 kuralları sessizce değiştirilmedi.
-882dosyada meta/script0hata/uyarı, missingScript0; sahne ve source bağları doğru. Console1161→1275 aralığında yenierror/warn0; UnityAI NoSubscription logları ve eski21error/23warn geçmişi silinmedi. Final anlık console0/0. Git diff --check içerik hatası vermedi; Windows satırsonu bildirimleri var.
- Bağımsız incelemenin P2'si düzeltildi ve tekrar okundu; açık önemli bulgu0. Kaynak `VERIFICATION_SUMMARY.json`,finaltestJSON'ları,scene/native/defense/long-run kanıtlarıdır.

## Sınırlar ve devam

Bu küçük ortak adımlı PC simülasyonudur;20dakika duvarsaati/FPS veya fiziksel telefon testi değildir. Android/release/S01 cihaz kontrolü ve S19/S20 final sanat açıktır. Görüntüde henüz final yağmur parçacıkları/sesi yok; S12 mekanik ve mevcut ıslaklık sunumunu kapsar. Bir native QA denemesinde kayan nokta eşiği yüzünden.45sn tutuş için.5sn beklenerek kontrol başarısız oldu; QA tetik eşiğine tolerans eklenip gerçek.5sn tekrar çalıştırıldı, başarılı sonuçlar finaldosyalara kaydedildi. Bazı CLI çağrıları domainreload sırasında geçici bağlantı yok/running döndü; bunlar başarı sayılmadı, final tamamlanmış sonuçlar okundu.

RunLoop kayıtlı/Playdurmuş;tick/backgroundkapalı. Commit/push yapılmadı. Sonraki S13: altın toplama ve çalışma anı cüzdanı; ödül akışı tehlike RNG'sinden ayrı tutulacak.
'''
(root/'docs/evidence/S12_YAGMUR_KURUMA.md').write_text(report,encoding='utf-8')

p=root/'PROJE_PLANI.md';s=p.read_text(encoding='utf-8-sig').replace('active_task: S12','active_task: S13').replace('next_task: S12','next_task: S13').replace('last_completed_task: S11','last_completed_task: S12').replace('S02-S11 dosyalari yerelde','S02-S12 dosyalari yerelde')
session='S12 PC tamamlandı: yana6ham/sn yağmur; son pozitif kayıptan6aktif sn sonra üstte1ham/sn kuruma;100/200 aynı oran,0can dirilmez.240Edit+53Play,önceki231+46dahil;125hizalı karşılaşma/141su/5253.75m/6525sakinörnek. Gerçekbar toplam10/6/13kayıp,H90/94/87. Disable/reenable abonelikP2RED→GREEN;ResolvingHealth üreticiden önce.882meta0/0,missing0;Playdurmuş,tick/backgroundkapalı. KusursuzbotkurumaylaH100;S23insandengesi açık. Telefon/Android/finalsanat açık;sonrakiS13altın/cüzdan.'
s='\n'.join('last_session_summary: '+session if x.startswith('last_session_summary:') else x for x in s.splitlines())+'\n'
s=s.replace('| S12 | Yağmur maliyeti, kuruma ve nefes araları | IN_PROGRESS | docs/plans/S12_YAGMUR_KURUMA.md |','| S12 | Yağmur maliyeti, kuruma ve nefes araları | DONE | docs/evidence/S12_YAGMUR_KURUMA.md;240Edit+53Play,100/200hamoran,gerçekbar10/6/13toplam,5253.75m/125hizalıolay,882meta0/0 |')
s+='''
### 23 Kasım 2026 — S12 yağmur/kuruma tamamlandı

- Yana6hamcan/sn; son pozitif kayıptan6aktif saniye sonra baş üstünde1hamcan/sn kuruma uygulandı. HealthState/WeatherTimeline tek sağlık yazıcısına bağlı;100/200kapasite aynı ham oran,canüst sınırı ve0canın dirilmemesi korunur. Dalga hit.Time'a göre sıralı;5sforced-return sonrası geçmiş yağmur hesaplanmaz. Cooldown baş üstü korur.
- Bağımsız incelemede aynıRun disable/reenable CompletedStep abonelik sırası P2 bulundu. Regresyon Running gördü(RED); AfterStepped→ResolvingHealth→CompletedStep açık sırası ile Lost gördü(GREEN). Reviewer tekrar okudu,açık önemli bulgu0. Sağlık kapalı aralıkta catchup yapılmaz,reenable anında temiz gecikme yeniden sayılır. Pause/intro/Fan/Lost/Results saatleri durur;S18ödeme/gerçekrevive yok.
- Son240Edit+53Play(önceki231+46dahil),native0.5syağmur3/6sgecikme/1siyileşme1,100/200veforced5s,HUD/model,pause/lifecycle/ölüm/restart geçti. Gerçekminibüs uzakşerit üstte10kayıp/H90,doğruyan3+3=6/H94,yanlışyan10+3=13/H87. Native200kapasite QA ayarıdır,S14stok/boostuygulaması sayılmaz.
- 1200aktif sn/5253.75m/20origin/125tamamlananhizalıolay/141benzersizsu/6525boşsakinörnek,240zemin ve bounded havuzlar tekrar geçti.126planS11ilebirebiraynı,tehlikeRNG'si sağlıkla değişmedi. Bot20minibüs isabetinde60sıçrama+60yağmur ve120kuruma ileH100bitirdi;kusursuzsavunma,insan/nihaiS23dengeonayı değil.
- Kaynakprefab+RunLoopsahnesi weatherEnabledtrue/umbrella bağlı;tekhealth/clock/traffic/director,swipeonly/sağaltbar/modelVisualRoot korundu.882meta0/0,missing0;console1161→1275yenihata/uyarı0,eskikayıtlar silinmedi. Kayıtlı/Playdurmuş/tickbackgroundkapalı. Kanıt docs/evidence/S12_YAGMUR_KURUMA.md ve S12/VERIFICATION_SUMMARY.json. Commit/push yok. S12PCDONE,sonrakiS13altın/cüzdan. Telefon/Android/release/finalsanat açık.
'''
p.write_text(s,encoding='utf-8')
p=root/'denge-ayarlari.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['version']='s12-pc-rain-drying-2026-11-23';j['status']='S12 PC complete: side rain6raw/s, overhead drying1raw/s after6clean active seconds, capacity100/200 same raw rates.240Edit+53Play;125aligned encounters/5253.75m;next S13 coins/wallet. Phone/Android/final art open.'
j['proposedTuning']['rain']['implementationStatus']='S12 enabled in RunLoop/RunHealthRoot; exposure is sampled over each shared step, including5s forced return'
j['proposedTuning']['drying'].update(implementationStatus='S12 verified; positive loss resets delay; zero loss does not; no healing from zero health',clock='Shared active time; sorted wave contacts then ResolvingHealth before producer CompletedStep',sameRunReenable='Preserve health; no catchup and restart clean delay at current active time')
write(p,j)
p=root/'AGENTS.md';s=p.read_text(encoding='utf-8-sig');s+='''
## S12 sonrası güncel devam

- S12 PC DONE; sıradaki S13 altın toplama/çalışma anı cüzdanı. PROJE_PLANI.md ve docs/evidence/S12_YAGMUR_KURUMA.md güncel kayıttır; tarihsel controller/solbar notlarını uygulama. Swipe-only/sağaltbar/VisualRoot ve mevcut sanatı koru.
- WeatherTimeline tek RunHealthController üzerinden yana6ham/sn,sonpozitifkayıptan6aktif sn sonra üstte1ham/sn çalışır.100/200aynıhamoran;0can kuruyarak dirilmez. Yeni pozitif dalga/yağmur hasarı gecikmeyi yeniler,sıfırhasar yenilemez. Pause/intro/Fan/Lost/Results ilerletmez. S14gerçekkapasite/stok,S18ödemeliFan ayrıdır.
- UM current-step gerçekyanaralığını sunar;5sforcedend büyükadımı böler. SplashWorld hit.Time sırasına göre ApplyDamageAt çağırır; kalan hava ResolvingHealth'te tamamlanır. RunSession sırası AfterStepped→ResolvingHealth→CompletedStep'tir. Bunu yalnız DefaultExecutionOrder/OnEnable abonelik sırasına indirme: disable/reenableP2geri gelir. AynıRunreenable sağlık korunur,gözlenmeyen geçmişe catchup yok/temizgecikme açılışanında başlar.
- RunLoop/RunHealthRootsourceweather=true,sceneumbrella bağlı. İzole eski testlerde weather=false varsayılanı üretim kuralı sayılmaz. S13ödül RNG'si tehlike RNG'sinden ayrı olmalı;can/harcama/kuruma ile tehlike desenini gizlice değiştirme.
- Son240Edit+53Play,önceki231+46dahil,100/200nativehamoran/HUD/model/lifecycle/ölüm/reset geçti.125tamamlananhizalıolay/141su/5253.75m/20origin/6525sakinörnek,126planS11ileaynı. Uzakminibüs üstte10,doğru.5sbar≈3sıçrama+3yağmur=6,yanlış13. KusursuzbotkurumaylaH100;buS23insandengeonayı değil.
-882meta0/0,missing0;consoleyenihata/uyarı0,geçmişsilinmedi;Playdurmuş,tick/backgroundkapalı. Telefon/Android/release/FPS/S23denge ve S19/S20finalsanat açık. Commit/push yok. Mekanik S12 içinde final yağmur parçacıkları/sesi yapılmış sayılmaz.
''';p.write_text(s,encoding='utf-8')
p=root/'ArtSource/Production/STATUS.json';j=json.loads(p.read_text(encoding='utf-8-sig'));j['next']='S12 PC rain/drying complete:240Edit+53Play; next S13 coins/runtime wallet. Swipe-only and lower-right umbrella, existing VisualRoot art retained. Phone/Android/release/final art remain open.';write(p,j)
p=root/'ArtSource/Production/DEVAM.md';p.write_text('# Güncel yön: S13\n\nS12 PC yağmur/kuruma tamamlandı: yana6ham/sn,6temizaktif saniye sonrası üstte1ham/sn;240Edit+53Play. Gerçekbar/100-200kapasite/125hizalıolay ve önceki regresyonlar geçti. Sıradaki S13 altın ve koşu cüzdanı. Geçici sanat/VisualRoot,swipe/sağaltbar korunur. PROJE_PLANI.md ve docs/evidence/S12_YAGMUR_KURUMA.md güncel kayıttır. Telefon/Android/finalsanat açıktır; aşağıdaki notlar tarihseldir.\n\n'+p.read_text(encoding='utf-8-sig'),encoding='utf-8')
p=root/'docs/plans/S12_YAGMUR_KURUMA.md';s=p.read_text(encoding='utf-8-sig').replace('- [ ]','- [x]').replace('kalan hava completed-step\'te','kalan hava ResolvingHealth fazında').replace('ölüm ve200kapasite kontrolleri RED→GREEN.','ölüm kontrolleri RED→GREEN;100/200hamoran saf ve nativeQA ile doğrulandı.')
s=s.replace('sağlık CompletedStep\'te aralığın kalanını tamamlar. Sağlık controller\'ının enable sırası50, producer100; böylece son yağmur kaybı Lost yaparsa yeni karşılaşma üretilmez.','sağlık ResolvingHealth fazında aralığın kalanını tamamlar; bundan sonra CompletedStep üreticiyi çağırır. Disable/reenable olay abonelik sırasını değiştirse bile bu açık faz sırası korunur; son yağmur kaybı Lost yaparsa yeni karşılaşma üretilmez.')
s+='\nTamamlandı:240Edit+53Play ve native kanıtlar docs/evidence/S12_YAGMUR_KURUMA.md, S12/VERIFICATION_SUMMARY.json. SonrakiS13.\n';p.write_text(s,encoding='utf-8')
print('S12 verified and recorded; next S13. No commit/push.')
