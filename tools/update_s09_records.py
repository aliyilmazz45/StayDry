import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / 'docs/evidence/S09'
def read_json(name):
    return json.loads((evidence / name).read_text(encoding='utf-8-sig'))
def write_json(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

edit = [json.loads(line) for line in (evidence / 'editmode-final.json').read_text(encoding='utf-8-sig').splitlines() if line.strip()]
play = read_json('playmode-postmove.json')
long = read_json('long-run-final.json')
state = read_json('state-final.json')
scene = read_json('scene-final.json')
meta = read_json('meta-final.json')
console = read_json('console-final.json')
assert len(edit) == 183 and all(x['status'] == 'Passed' for x in edit)
assert play['summary']['passed'] == 35 and play['summary']['failed'] == 0
assert long['rebases'] == 11 and long['accepted'] == 112 and state['noRepeatDamage']
assert meta['error_count'] == meta['warning_count'] == scene['missingScripts'] == 0
assert scene['previewLimit'] == 0 and console['entries'] == []
summary = dict(task='S09', status='DONE_PC', date='2026-11-22', next='S10',
               editMode=dict(passed=183, failed=0), playMode=play['summary'],
               previousS02S08RegressionsIncluded=True, longRun=long, state=state,
               scene=scene, meta=meta, finalConsole=console,
               review=dict(importantFindings=1, resolved=1, regression='FirstRentFromActiveSourceDoesNotEnableBeforeConfiguration: RED expected0 actual1; GREEN in 35-test suite', remainingImportantFindings=0),
               editor=dict(playing=False, autoTick=False, runInBackgroundOverride=False),
               deferred=['S01 Android build/physical phone', 'S10 pattern generator and route fairness', 'S11 speed ramp', 'S12 rain/drying', 'S13 coins', 'S19/S20 final art', 'S24 device performance'],
               commitPush=False)
write_json(evidence / 'VERIFICATION_SUMMARY.json', summary)

plan_path = root / 'PROJE_PLANI.md'
plan = plan_path.read_text(encoding='utf-8-sig')
plan = plan.replace('active_task: S09', 'active_task: S10').replace('next_task: S09', 'next_task: S10').replace('last_completed_task: S08', 'last_completed_task: S09')
plan = plan.replace('S02-S08 dosyalari yerelde', 'S02-S09 dosyalari yerelde')
session = 'S09 PC tamamlandı. Sonsuz yol/çevre/puddle, araç ve dalga havuzları; ortak step hazırlığı/sonu ve origin kaydırma bağlandı.183 EditMode +35 PlayMode geçti; önceki176+31 regresyon dahil. Gerçek sahnede20.000x.05s ortak adım/3000m/11rebase/112trafik isteği,1000zemin ve uç denetimi geçti; oluşturulan50yol/18çevre/14su/4araç/2dalga sabit kaldı.100m koruması0; geri/pause/restart/swap/replay kontrolü başarılı.842dosyada meta0 hata/uyarı, finalconsole800 sonrası yeni error/warn0. Play durmuş; sonraki S10 desen üretici. Sonlu preview, Android/telefon/final sanat açık.'
plan = '\n'.join('last_session_summary: ' + session if line.startswith('last_session_summary: ') else line for line in plan.splitlines()) + '\n'
plan = plan.replace('| S09 | Sonsuz yol, yeniden kullanım ve uzun koşu kimlikleri | IN_PROGRESS | docs/plans/S09_SONSUZ_YOL.md |', '| S09 | Sonsuz yol, yeniden kullanım ve uzun koşu kimlikleri | DONE | docs/evidence/S09_SONSUZ_YOL.md;183 EditMode +35 PlayMode,3000m/11origin/112grup; bounded pools,100m guard0, meta842/0hata/0uyarı |')
entry = '''
### 2026-11-22 — S09 sonsuz yol, havuz ve origin tamamlandı (PC)

- Kullanıcı devamı istedi; mevcut S08 kaynakları/sahnesi ve geçici sanat korundu. S09 öncesi RunLoop yedeği S09/before altında. Unity6000.3.28f1 ve paketler değişmedi; commit/push yok.
- StreamWindow4m yol/12m çevre ve su bölgesi,36m arka160m ön pencere;64/24/24/32/profilbaşına2 havuz kapakları kuruldu. İlk24/60/84m suyu korunur; sonrası seed20261122 ile aralıklı test yerleşimidir, S10 desen üreticisi değildir. Eski StreetRoot EditorOnly önizleme olarak editörde görünür; Play'de kapanır ve pooled geometri kullanılır. Kaynak prefablar/VisualSlot kalıcı fizik/uç köklerinden ayrıdır.
- PreparingStep zemini hareketten önce hazırlar; CompletedStep temastan sonra oyuncu/kamera origin'ini256m eşiğinde128m katlarıyla kaydırır. Mantıksal double mesafe/skor ve aktif saat/ID aynı kalır. Aktif suya bağlı puddle erken toplanmaz; kabul edilen araç yolculuğu yüklenmiş ve6.5m/s ileri tahmin zarfına sığar.
- Araç/dalga görünümleri tekrar kullanılır. Runtime trafik token'ları run+monoton sıra taşır, tarihsel GUID kümesi büyümez. World tek trafik sahibinin canlı pass kaydını doğrular; geçiş kapanınca puddle dedup geçmişi bırakılır, eski pass yeniden kabul edilmez. Yeni pooled su açık Configure/register/unregister ile yeni mantıksal kimlik alır; aktif kayıt yeniden yapılandırılamaz.
- Saf testler RED→GREEN; son183 EditMode ve35 PlayMode başarılı. Önceki176+31 regresyonun tamamı dahil. Bağımsız inceleme ilk Instantiate'ta OnEnable'in erken çalışabildiğini P2 buldu; yeni lifecycle testi0beklerken1 ile RED, inactive staging parent ve açık aktivasyonla GREEN oldu. Probe ayrı doğru isimli dosyaya alınarak meta uyarısı giderildi. İlk test komutu kaydedilmemiş sahne kaynaklı süre aşımı verdi; sahne kaydedilip gerçek tamamlanan sonuçlar kullanıldı.
- Gerçek RunLoop'ta20.000 ortak saat adımıx.05s ile1000aktif saniye/3000m/11rebase görüldü.112/112 QA trafik isteği kabul;1000zemin raycast'i ve tüm aktif segment uçları doğrulandı. Maksimum render/mantıksal hata.0000123m;6rebase araç,2rebase dalga etkinken yapıldı. Kamera relatif farkı bir normal.15m adımı aşmadı. Oluşturulan50yol/18çevre/14puddle/4araç/2dalga sayıları büyümedi; görünüm instance'ları farklı yeni pass/wave/puddle kimlikleriyle tekrar kullanıldı, runtime geçmiş token0. Kapalı pass replay reddedildi.
-3000m'den gerçek bounded geri adım2999.55m'ye erişti; skor düşmedi, offset-1.5m sınırında kaldı. Pause saat/konumu dondurdu. Karakter/yol/araç model değişimi collider/anchor/pass/score'u korudu; yeni koşu origin/score/wave/traffic/puddle ID'lerini temizledi. Yeni pooled otomobil dalgası tek10hasar/H90 verdi, geri adım tekrarlamadı. QA ilk ölçümünde raycast kendi CharacterController'ına çarptığı için filtre düzeltildi; dalga ölçümü merkez şeride varacağı zamana uzatıldı, oyun kuralı değiştirilmedi.
- Uzun koşu kanıtından sonra100m test duraklaması sahnede ve varsayılanda0 yapıldı.842dosya meta/script0hata/0uyarı, source/sahne missingScript0, tekworld/traffic ve tüm bağlar doğru. Final cursor800→805 yeni error/warning0; geçmiş test/AI Assistant kayıtları silinmedi. RunLoop kayıtlı, Play durmuş, auto-tick/background kapalı.
- Kanıt docs/evidence/S09_SONSUZ_YOL.md, S09/VERIFICATION_SUMMARY.json ve Endless3000m.png. Bu QA küçük sabit adımlarla gerçek saat tüketicileri/CharacterController/zemini yürütür; gerçek zamanlı17dakika veya telefon performansı değildir. S09 PC DONE, sonraki S10. Sonlu TrafficSequencePreview korunur; rastgele karşılaşma/rota adaleti, hız rampası, yağmur/kuruma, para/fan, Android/telefon ve final sanat sonraki görevlerdir.
'''
if '### 2026-11-22 — S09 sonsuz yol' not in plan:
    plan += entry
plan_path.write_text(plan, encoding='utf-8')

balance_path = root / 'denge-ayarlari.json'
balance = json.loads(balance_path.read_text(encoding='utf-8-sig'))
balance['version'] = 's09-pc-endless-2026-11-22'
balance['status'] = 'S09 PC endless road/pooling/origin verified: 183 Edit +35 Play, 3000m/11 rebases/112 QA groups. Next S10 procedural patterns; finite preview only. Android/phone and final art remain open.'
tuning = balance['proposedTuning']
tuning['prototypeStreet']['previewDistancePauseMeters'] = 0
tuning['prototypeStreet']['note'] = 'S09 pooled endless road verified; preview guard disabled. S11 speed ramp not implemented.'
tuning['streamingPrototype'] = dict(roadLengthMeters=4, environmentLengthMeters=12, behindMeters=36, aheadMeters=160, originThresholdMeters=256, originShiftQuantumMeters=128, seed=20261122,
    poolCapacityPerSource=dict(road=64, environment=24, puddle=24, wave=32, vehicle=2), firstWetZoneIndices=[2,5,7], laterWetZonePeriod=3,
    placementIsS10Generator=False, activeWavePinsPuddle=True, runtimeTrafficTokens='run ID + monotonic sequence; live passes only', initialPoolActivation='inactive staging then configure and explicit activation', physicalPhonePerformanceVerified=False)
write_json(balance_path, balance)

agents_path = root / 'AGENTS.md'
agents = agents_path.read_text(encoding='utf-8-sig')
if '## S09 sonrası güncel devam' not in agents:
    agents += '''
## S09 sonrası güncel devam

- S09 PC DONE; sıradaki S10 desen üretici. docs/evidence/S09_SONSUZ_YOL.md ve ana planı esas al. Mevcut yol/havuz/kamera/su/trafik sistemlerini ve sanatı baştan üretme.100m koruması artık0; eski notlar tarihseldir.
- EndlessWorldController ortak PreparingStep/CompletedStep ile4m yol,12m çevre/puddle,36m arka160m ön pencereyi yönetir. Kaynak görünüm VisualSlot altında, yürünebilir collider/Entry/Exit davranış kökündedir. StreetRoot EditorOnly editör önizlemesidir; runtime kapanır. Kaydedilmiş sahnede pooled runtime nesneleri olmamalı.
- Origin render256m eşiğinde128m katıyla oyuncu+kamera+dünya görünümünü taşır; mantıksal double z/score/aktif saat/pass/wave/run kimlikleri korunur. S10 tüm konumları mutlak mantıksal z ile istemeli, render transform z'yi kalıcı mesafe saymamalı.
- PrefabPool ilk üretimde inactive staging kullanır; TryRent etkinleştirmez. Önce owner/ID/pose/Configure/Initialize, sonra SetActive(true). Source aktifken doğrudan Instantiate(root) erken OnEnable P2 regresyonunu geri getirir. Return/reset görünüm temizler; canlı saf wave/pass kimliğini reuse etme.
- Dinamik puddle Configure öncesi unregister gerektirir; aktif wave puddle'ı pin eder. SplashWorld tek TrafficController'dan RegisterTrafficPass/CloseTrafficPass kabul eder; kapanmış pass'in replay'i reddedilir. Runtime trafik sırası run+monoton sequence'dir; generic test API'sinin issued kümesini sonsuz runtime geçmişi için kullanma.
- Yol64/çevre24/puddle24/wave32/profilbaşına2 kapak test ayarıdır. TrafficController.CanAcceptJourney yüklü zemini ve6.5m/s ileri zarfı aşan isteği reddeder; S10 red sonrası güvenli alternatif/sakin aralık seçmeli. Rejected request kuyruklanmaz. İlk24/60/84m ve sonrası seed'li su yerleşimi S10 karşılaşma/rota adaleti sayılmaz.
- S08 TrafficSequencePreview hâlâ sonlu development kaynağıdır. S10 üreticiye geçince ikinci kaynak olarak açık bırakma. Mevcut tek trafik/sağlık/şemsiye/temas sahiplerini koru; para S13/kurumaS12/fanS18 henüz yok.
-183 EditMode +35 PlayMode, önceki176+31 dahil geçti. Gerçek sahne küçük ortak adımlarla3000m/11rebase/112QAisteği/1000zemin kontrolü geçti,50yol/18çevre/14puddle/4araç/2dalga sabit kaldı. Pause/geri/restart/visual swap/replay doğrulandı.842meta/script0hata/uyarı; Play durmuş, tick/background kapalı. Bu gerçek telefon veya17dakika gerçek zaman performans ölçümü değildir; S01/S24 açık. Commit/push yok.
'''
agents_path.write_text(agents, encoding='utf-8')

production = root / 'ArtSource/Production'
status = json.loads((production / 'STATUS.json').read_text(encoding='utf-8-sig'))
status['next'] = 'Art polish deferred. S09 PC endless road/pooling/origin verified (3000m, 11 rebases, 183 Edit +35 Play). Next S10 procedural traffic patterns/fair routes. Android/physical phone tests remain open.'
write_json(production / 'STATUS.json', status)
devam = production / 'DEVAM.md'
text = devam.read_text(encoding='utf-8-sig')
if not text.startswith('# Güncel yön: S10'):
    devam.write_text('# Güncel yön: S10\n\nS09 PC sonsuz yol/pool/origin tamamlandı;100m sınırı0.183 EditMode +35 PlayMode,3000m/11rebase ve bounded nesne sayıları doğrulandı. Sıradaki S10 desen üretici ve rota adaleti. Mevcut geçici sanat/VisualRoot sözleşmesi korunur; güncel kayıt PROJE_PLANI.md ve docs/evidence/S09_SONSUZ_YOL.md. Sonlu preview gerçek üretici değildir; aşağıdaki notlar tarihseldir.\n\n' + text, encoding='utf-8')

implementation_plan = root / 'docs/plans/S09_SONSUZ_YOL.md'
text = implementation_plan.read_text(encoding='utf-8-sig').replace('- [ ]', '- [x]').replace('Eski StreetRoot kapalı korunur;', 'Eski StreetRoot EditorOnly editör önizlemesi olarak korunur; runtime kapanır;')
text += '\nSonuç: DONE_PC. Kanıt docs/evidence/S09_SONSUZ_YOL.md ve S09/VERIFICATION_SUMMARY.json. Ruling: ilk kirada lifecycle erken aktivasyonunu önlemek için inactive staging parent eklendi; RED0beklenen/1gerçek→GREEN. Test helper ayrı isimli MonoBehaviour dosyasında,842dosya meta0/0. Sonraki S10.\n'
implementation_plan.write_text(text, encoding='utf-8')
print('S09 records updated; 183 Edit +35 Play verified, next S10.')
