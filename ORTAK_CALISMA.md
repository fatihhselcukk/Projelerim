# Ortak Çalışma — Akım Vision (SiLite)

Bu dosya ekibin ortak panosudur: **kim neyle uğraşıyor**, **birbirimize notlar** ve **kim ne güncelledi** burada görünür.
Her iş öncesi `git pull`, her iş sonrası buraya bir satır + `git push`.

## Ekip

| GitHub | Kişi | Çalıştığı dal | Sorumluluk alanı |
|---|---|---|---|
| `omeryilmaz92` | Ömer (depo sahibi) | `main` | Genel geliştirme, kamera/PLC entegrasyonu |
| `Mfyildiz98` | Furkan | `wip/Mfyildiz98` | Proje Geliştirme |
| `fatihhselcukk` | Fatih | `wip/fatihhselcukk` | Yapay zekâ araçları (anomali, OCR, nesne sayma) |

Kişisel ayrıntılı kayıtlar: [`.ai/users/`](.ai/users/).

## Çalışma kuralları

> **Çalışmak için onay yok, herkes özgürce çalışır.** Kod yazmak, kendi dalına ya da `main`'e push etmek serbesttir. **Tek şart: her değişiklik Güncellemeler listesine kaydedilir** — kim, ne, hangi dosyalar.
>
> **Kuralları yalnız depo sahibi `omeryilmaz92` değiştirir.** Bu kapsamdadır: bu dosyadaki *Çalışma kuralları* ve dosyanın yapısı, `CLAUDE.md` içindeki *Ortak çalışma* bölümü ve `.ai/RULES.md` başındaki ortak çalışma kuralı. Diğer kişiler kural önerisini **Mesajlar** bölümüne yazar; Ömer uygun görürse kendisi değiştirir. Herkes kendi satırlarını (ekip satırı, kim ne yapıyor, mesajlar, güncellemeler) serbestçe yazar.

1. **Herkes kendi dalında çalışır (`wip/<github-adı>`) ve doğrudan `push` eder; PR ve onay gerekmez.** İşini `main`'e de kendisi birleştirip gönderebilir (önce `git pull`, çakışmayı kendisi çözer). Tek şart: her değişiklik aşağıdaki **Güncellemeler** listesine kaydedilir. `push --force` ve geçmiş silme yasak.
2. **İşe başlamadan:** `git pull`, sonra aşağıdaki **Şu an kim ne yapıyor** tablosuna satır ekle. Aynı dosyada iki kişi aynı anda çalışmasın (özellikle büyük formlar: `Form1.cs`, `StartMeasurement.cs`, `NewReferenceForm.cs`).
3. **İş bitince:** tablodan satırını sil, **Güncellemeler** listesinin **en üstüne** tek satır ekle, `commit` + `push`.
4. Satırlar kısa olsun; ayrıntı `.ai/memory/CHANGELOG_MEMORY.md`'ye yazılır.
5. Bu dosyada çakışma (merge conflict) çıkarsa iki tarafın satırlarını da koru, hiçbirini silme.
6. Şifre, API anahtarı, lisans bilgisi buraya yazılmaz.
7. **Push zamanı serbest:** Sabit saat yok; herkes kendi dalına istediği zaman `commit` + `push` eder. Ajanla (Claude vb.) çalışılıyorsa ajan da gerekli gördüğünde (özellikle **büyük bir değişiklik bitip derleme geçince**) kendi dalına push eder ve kullanıcıya haber verir; kullanıcı push'u unutmuşsa hatırlatır. **Push'tan önce** depo okunur: `git fetch`, yeni gelen commit'lere ve panoya (Mesajlar, Güncellemeler) bakılır; `main`'de ya da kendi dalında yeni güncelleme varsa önce o alınır (`git pull`), kullanıcıya söylenir, sonra push edilir. **Her push'ta Güncellemeler'e satır yazılır — unutulmaz.** Yarım iş `main`'e gönderilmez; `push --force` yasak.
8. **Ortak sürüm — herkes en son sürümü bilmeden güncelleme yapamaz.** Ortak sürüm hattı `main`'dir; sürüm tek yerde: `SiLite_Kaynak/SiLite/Properties/AssemblyInfo.cs` (`AssemblyVersion` ve `AssemblyFileVersion`, şu an `0.1.1.0`).
   - İşe başlarken ve güncellemeyi göndermeden önce: `git pull origin main` ile ortaktaki son sürümü kendi dalına al. Örnek: Ömer'de 0.3, diğerinde 0.2 ise önce 0.3 alınır, iş onun üstüne konur, 0.4 olarak gönderilir.
   - `main`'e giren her **yazılım** güncellemesinde (`SiLite_Kaynak/SiLite/` altındaki kod değiştiyse) sürüm artırılır; yalnız belge değişikliği (bu pano, `.ai/`) sürüm artırmaz: yeni özellik 0.1.1.0 → 0.2.0.0, küçük düzeltme 0.1.1.0 → 0.1.2.0. **Güncellemeler** satırına yeni sürüm yazılır.
   - İki kişi aynı anda aynı numarayı verirse ikinci gönderen `git pull` yapar, çakışmayı bir sonraki numarayla çözer.
9. **Derleme çıktısı da depodadır** (`bin/`, `obj/` — çalışma dosyaları: Calib, Models, License, Database, Devices.dev, *.dtb). Kişiye/makineye özel ayar değiştiyse (ör. `Devices.dev` IP'leri) Güncellemeler satırında belirtilir.

## Şu an kim ne yapıyor

İşe başlarken ekle, bitince sil. Biçim: `kişi — dal — konu — dokunulan dosyalar/alan — başlangıç tarihi`

| Kişi | Dal | Konu | Dosyalar / alan | Başlangıç |
|---|---|---|---|---|
| fatihhselcukk | `wip/fatihhselcukk` | Yapay zekâ araçları: anomali ✓, OCR ✓, kamera seçimi/denetimi ✓, sırada nesne sayma | `AnomalyDetector.cs`, `TesseractOcr.cs`, `StartMeasurement.cs` (AnomalyChecker, DataOCRSearch), `DahsBoardForm.cs` (çizim, program seçimi), `Camera.cs` (Init/Reconnect), `FormInitialize.cs`, yeni: `AiEngine.cs`, `PatchCoreModel.cs`, `PaddleOcr.cs`, `CameraSource.cs`, `Models\ai\` | 2026-12-10 |

## Mesajlar

En yeni en üstte. Biçim: `**tarih — kimden → kime:** mesaj`. Cevap verince altına girintili yaz; konu kapanınca `✔` koy.

## Yapılabilecek işler

Kaynak: [`docs/INCELEME_2026-12-04.md`](docs/INCELEME_2026-12-04.md). Her maddenin ayrıntısı, kod yeri ve öneri orada; numara rapordaki bulgu numarasıdır.

**İş almak:**
- Maddenin sonuna `— alan: <ad>` yaz.
- **Şu an kim ne yapıyor** tablosuna satır ekle.

**İş bitince:**
- `[x]` yap.
- Güncellemeler'e satır yaz.

Sıra önerisi yukarıdan aşağıya.

**0. Karar**
- [ ] **4-1 (Kritik)** MIL hiç başlatılmıyor (`MilAllocate` çağrılmıyor). Kenar bulma, model, blob, OCR ve kalibrasyon çalışmıyor. Karar: üretim PC'lerine MIL runtime + açılışta başlatma mı, yoksa OpenCV'ye geçiş mi? Karar `DECISIONS.md`'ye yazılsın.
- [ ] **3-6 (Yüksek)** Kenar bulma aracı: ROI içinde kenar noktası bulma çalışmıyor (MIL'e bağlı; Regresyon, Maks./Min. Nokta pasif). 4-1 kararından sonra yazılsın. **Execute (Dene) düğmesi bu aracın altına eklenti olarak eklenecek**; şimdilik gizli (v0.9.0).

**1. Hat güvenliği**
- [ ] **4-2 (Kritik)** PLC'ye yazmadan önce bağlantı kontrolü (17 yer). Bağlı değilken ölçüm sonucu hiç işlenmiyor.
- [ ] **6-1 (Kritik)** PLC yeniden bağlanma: açılışta PLC yoksa bir daha bağlanmıyor. Ayarlar > Bağlan okuma döngüsünü başlatmıyor ve ekranı donduruyor.
- [ ] **6-2 (Yüksek)** Kapanış: onay sorulsun, PLC'de `device_ready` = 0 ve sinyaller sıfırlansın, `plc.Close()`, kamera durdurulsun.
- [ ] **4-3 (Yüksek)** Aynı anda iki ölçüm başlamasın (▶ çift basma ve PLC "parça hazır" kenar algılama).
- [x] **4-4 (Yüksek)** Durdur çalışsın (`FindGeometry` `interruptReset`'i sıfırlamasın). (v0.10.1)
- [x] **1-2 (Yüksek)** İkinci kopya açılınca çalışan programı öldürmesin. (v0.10.1)
- [x] **7-3 (Yüksek)** Kalibrasyon Alt+F4 ile kapanınca ana pencere geri gelsin. (v0.10.1)

**2. Veri güvenliği**
- [ ] **7-1 (Yüksek)** Sayı girişlerinde ondalık ayırıcı (virgül/nokta): tek `ParseNumber` yardımcısı.
- [ ] **7-4 (Orta)** Config.cfg güvenli yazım (geçici dosya + `.bak`).
- [x] **5-1 (Yüksek)** Run Info temizleme çalışmıyor, liste sınırsız büyüyor. (v0.10.1)
- [ ] **1-3 (Yüksek)** Genel hata yakalayıcı + `logs/` günlük dosyası.
- [ ] **5-2 (Yüksek)** XML sonuç dosyası bozulunca o günün kayıtları silinmesin.
- [x] **1-4 (Yüksek)** Çalışma klasörü = program klasörü (göreli yollar). (v0.10.1)

**3. Doğru davranış**
- [ ] **6-3 (Yüksek)** PLC okuma tip dönüşümleri (real, word, float).
- [ ] **4-8 (Orta)** Doğrulama akışı kullanıcı ayarlarını (NOK'ta sonlandır, NOK imajı) ezmesin.
- [ ] **4-5 (Orta)** Blob Finder adımı ölçümde çalışmıyor (koşul ters).
- [ ] **4-6 (Orta)** Reçetedeki cihaz bağlı değilse ölçüm başlamasın (şu an ~21 sn bekliyor).
- [ ] **1-1 (Yüksek)** Kamera yokken açılış mesaj kutusunda durmasın.
- [x] **3-1 (Orta)** Yeni Referans "imaj kaydet" USB kamerada kaydetmeden "başarılı" diyor. (v0.9.0)
- [x] **3-5 (Yüksek)** Yeni Referans ekranı USB kamera görüntüsünü göstermiyordu. (v0.9.0)
- [ ] **2-1 (Orta)** USB kamera söküp takılınca yeniden bağlansın.
- [ ] **2-2 / 4-7 (Orta)** `Measure.ExecuteRoi`: null kontrolü sırası, MIL marker/buffer serbest bırakma. — 2-2 giderildi (v0.10.1), 4-7 MIL kararını bekliyor
- [ ] **5-3 / 5-4 (Orta)** XML sonuç kaydı: her ölçümde tüm dosya yeniden yazılıyor; kültür ve eleman adı.
- [ ] **6-4 / 6-5 (Orta)** PLC hata seli; Digital IO "Adresler" listesi boş görünüyor.
- [ ] **4-9 (Orta)** NOK büyük ekranı modal: çevrimi bekletmesi isteniyor mu?

**4. Yetki ve görünüm**
- [ ] **7-2 (Yüksek)** Varsayılan admin; şifresiz gizli admin girişi; WCF ile yetki değiştirme.
- [ ] **7-5 (Düşük)** Ayar ve kalibrasyon ekranlarında birim, etiket ve eski tema düzeltmeleri.
- [ ] **7-6 (Düşük)** Görünen ama boş 25 düğme işleyicisi: gizle ya da yaz.
- [ ] **1-5 / 3-4 (Orta/Düşük)** Bağlı olmayan cihazlar listede işaretlensin; test reçeteleri (`x`, `ss`) temizlensin.
- [ ] **3-2 / 3-3 (Düşük)** Index "Değiştir" boş; silinen reçete dashboard'da kalıyor.

**5. Arayüz: dashboard stiline uyum** *(2026-12-05 eklendi)*. Stil: seçili sekme vurgu mavisi, diğerleri sönük; düğmeler koyu gri (Raised), açık yazı, ince kenar; giriş kutuları koyu (Sunken); kartlar yuvarlak köşeli. Örnek kod: `DahsBoardForm.PolishDashboard`, `NewReferenceForm.PolishNewReference`.
- [x] Yeni Referans ana ekranı (v0.10.0).
- [ ] Yeni Referans: kaydırma / araya ekle düğmeleri (beyaz zeminli simgeler) ve program adımı kartları (`FormPattern`, `FormMeas` vb.).
- [ ] Adım ayar pencereleri (`Form*Property`: Desen Eşleme, Blob, Data Matrix, OCR, Regresyon…): beyaz düğmeler, sistem açılır listeleri.
- [ ] Ayarlar: Sensör, Ölçüm, Digital IO ve diğer sekmeler.
- [ ] Kalibrasyon ekranı: beyaz kutular, MIL sabit adları (bkz. 7-5).
- [ ] Doğrulama ekranı.
- [ ] Run Info çubuğu: sarı zemin, koyu temaya uymuyor.
- [ ] Yeni Referans görüntü kutusu: görüntü 3:2 ve genişliğe sığdırılıyor, kutu uzayınca altta siyah bant kalıyor. Daha büyük görüntü için sol panel (Referans Detayları) daraltılmalı; adım kartları 620 px genişliğinde ve -50 px'ten başlıyor, birlikte düzenlenmeli.

**Denenecekler**
- [ ] Kamera takılıyken 1 saatlik çevrim testi (bellek, 2-3). Kısa test yapıldı: 30 HDR'de tepe ~1 GB, sonra ~320 MB'a dönüyor; sızıntı görülmedi.
- [ ] PLC bağlıyken uçtan uca akış ve bağlantı kopması.
- [ ] MIL kararından sonra ölçüm ve kalibrasyon.
- [ ] Yapay zekâ anomali (PatchCore) gerçek kamerayla: 10+ iyi parça ekle → Öğret → iyi/hatalı parçada benzerlik % ve ısı haritası; GO/NOGO için "Sonuç Ekle" alt sınır = Acceptence (vars. 70).
- [ ] Yapay zekâ OCR (PaddleOCR) gerçek etiketle: Oku / Tanımla → Beklenen; nokta vuruşlu/lazer yazı, ışık değişimi, okuma süresi.

## Güncellemeler

En yeni en üstte. Biçim: `**tarih — kişi — dal** — ne yapıldı — **Değişen:** dosyalar/klasörler (commit kısa kimliği) — doğrulama — açık kalan` (`main`'e girdiyse yeni sürüm: `v0.2.0`). **Değişen** alanı zorunlu: değişikliğin yapıldığı dosyalar (çoksa klasör) yazılır; satıra bakan doğrudan o yere gider. Bir dosyanın tüm geçmişi: `git log --oneline -- <dosya>`.

- **2026-12-14 — fatihhselcukk — wip/fatihhselcukk** — Yeni proje **DebugToVS**: herhangi bir .NET ürününün Debug klasörünü VS'de açılıp derlenen çözüme geri çeviren araç (formlar X.cs + X.Designer.cs + X.resx, Properties.Resources tasarımcıya bağlı, WPF XAML, dil paketleri; sonunda derleme + eksik dosya kontrolü + "Yapmanız gerekenler"). SiLite koduna dokunulmadı, sürüm değişmedi. — **Değişen:** `DebugToVS/` (yeni, 0a9ae67) — `DebugToVS/tests/testleri-calistir.ps1` 10/10 geçti; SiLite ve YeniNesilRadyator 0 hatayla derlendi, gömülü kaynakların tamamı aynı adla (SiLite 70/70) — VS tasarımcısında elle deneme bekliyor.
- **2026-12-11 — fatihhselcukk — wip/fatihhselcukk** — Dün yeni sürümle kaydedilen test programı depoya eklendi (anomali/PatchCore + OCR + çokgen bakma alanı içeriyor). Kod değişmedi. — **Değişen:** `SiLite_Kaynak/SiLite/bin/x64/Debug/Database/5.ref` (yeni, 21e97a9) — belge/veri — `Config.cfg` yalnız açılışta sürüm yazısı değiştiği için eklenmedi.

- **2026-12-10 — fatihhselcukk — wip/fatihhselcukk** — Anomali Bakma Alanı'na dikdörtgen dışında da seçim: **Elips** (Shift: daire), **Çokgen** (tıkla tıkla; ilk noktaya tık / çift tık / Enter ile biter), **Fırça** (kalınlık %, ROI kısa kenarına göre); Shift ile kare; Geri Al (Ctrl+Z), sağ tık şekli siler. Eski kayıtlardaki dikdörtgenler yüklenince kendiliğinden şekle dönüşür. — **Değişen:** `SiLite_Kaynak/SiLite/AnomalyIgnoreShape.cs` (yeni), `AnomalyMaskForm.cs`, `AnomalyDetector.cs`, `PatchCoreModel.cs`, `FormAnomalyProperty.cs`, `SiLite.csproj`, `bin/`+`obj/` exe/pdb (253261e) — derleme 0 hata / 177 uyarı; eski kayıt taşıma (BinaryFormatter gidiş-dönüş), hücre maskesi, sağ tık isabeti test programıyla doğru; pencere 3 araçla resme çizdirildi — gerçek kamerayla denenmedi.

- **2026-12-10 — fatihhselcukk — wip/fatihhselcukk** — Anomali: **Bakma Alanı** ve **Hassasiyet**. Anomali ayarlarında *Bakma Alanı > Düzenle*: ROI görüntüsü üstünde fareyle bakılmayacak alanlar çizilir (sol tık sürükle ekle, sağ tık sil); bu alanlar skora ve eşiğe katılmaz, eşik yeniden öğretmeden düşer (pencere eski → yeni eşiği gösterir; bu sürümden önce öğretilmiş modelde eşiğin düşmesi için yeniden öğretmek gerekir). *Hassasiyet %* (50–300, 100 = öğretilen eşik; büyüdükçe daha küçük farklar anomali). Run Info'da etkin eşik ve hassasiyet — **Değişen:** `AnomalyMaskForm.cs` (yeni), `AnomalyDetector.cs`, `PatchCoreModel.cs`, `FormAnomalyProperty*.cs`, `StartMeasurement.cs` (AnomalyChecker mesajı), `SiLite.csproj`, `bin/`, `obj/` (75cb86c) — derleme 0 hata / 177 uyarı; maske/eşik/hassasiyet mantığı yapay haritayla denendi (eşik 0,9 → 0,2; %150 → eşik/1,5), iki pencere resme çizdirildi; gerçek kamerayla denenmedi — `main`'e girerken v0.11.0'a dahil

- **2026-12-10 — fatihhselcukk — wip/fatihhselcukk** — PiCam çekim/Trig düzeltmesi + kamera uyarısı. **Ana ekran Trig** ekranda PiCam varsa onu tetikler (PiCam adım penceresinden seçilince USB de seçili kalıyor, Trig USB'ye gidiyor, PiCam çekmiyor ve ışığı yanmıyordu). **Kilitlenme:** aynı kameraya komutlar sırayla (Trig + ölçüm + durum sorgusu karışıyordu); bağlantı 3 sn, yanıt en çok 10 sn (+pozlama; eskiden 21–30 sn × 2); hızlı hatada bir kez yeniden dener; servis reddediyor/takılıysa arka planda tek seferlik SSH yeniden başlatma (eskiden komut zaman aşımında hiç başlatılmıyordu). Desen/DataMatrix adımında ışık türü/rengi boşsa da çekim yapılır (eskiden çekim yok, ışık yok, önceki görüntüyle karar). Desen/DataMatrix penceresinde Trig arka planda (pencere donmuyor). TriggerAll çekemeyen kamerayı yazar, sonucu 0. **Bağlı olmayan kamera** artık ekranın ortasında, **Tamam** ile kapanan uyarı penceresinde (program seçilince, çekim hatasında, ölçümde kamera yoksa; tek pencere, aynı kamera güncellenir, ölçümü durdurmaz) — **Değişen:** `PiCamera.cs`, `CameraAlert.cs` (yeni), `CameraSource.cs`, `DahsBoardForm.cs` (Trig), `StartMeasurement.cs` (PatternSearch, DataMatrixSearch, AnomalyChecker, DataOCRSearch, TriggerAll satırı), `TriggerAll.cs`, `FormPatternProperty.cs`, `FormDataMatrixProperty.cs`, `SiLite.csproj`, `bin/`, `obj/` (e30bd87, 39dcaa3) — derleme 0 hata / 177 uyarı, program açıldı, uyarı penceresi resme çizdirilip kontrol edildi; bu PC 192.168.0.x ağında değil (Ethernet 192.168.1.55), PiCam'lerle gerçek deneme yapılamadı — `main`'e girerken v0.11.0'a dahil

- **2026-12-10 — fatihhselcukk — wip/fatihhselcukk** — Kamera: Yeni Referans > Tanıma'da **Anomali** ve **OCR** düğmeleri açıldı (Designer'da kapalıydı). Anomali/OCR ayarlarında **Cam** listesinde artık tüm kameralar (USB + PiCam + Hikrobot; eskiden yalnız USB, USB yoksa boştu) ve yanında **Trig** (seçili kameradan yeni kare, ana ekranda ve Yeni Referans'ta görünür). **Açılışta** takılı olmayan kamera için kutu / Run Info hatası yok; **program seçilince** o programın kullandığı kameralar denetlenir, bağlı olmayan `[Program: X] Kamera bağlı değil: Y … adımlar: …` olarak Run Info'ya yazılır (USB bir kez sessizce yeniden açılır, PiCam/Hikrobot arka planda sorgulanır). Açılışta bulunamayan USB kamera sonradan takılınca artık tetik modunda açılıyor — **Değişen:** `CameraSource.cs` (yeni), `Camera.cs` (Init quiet, Reconnect), `FormInitialize.cs`, `DahsBoardForm.cs` (program seçimi), `StartMeasurement.cs` (AnomalyChecker, DataOCRSearch), `FormAnomalyProperty*.cs`, `FormDataOCRProperty*.cs`, `AnomalyDetector.cs`, `TesseractOcr.cs` (piCamIp), `NewReferenceForm.Designer.cs`, `SiLite.csproj`, `bin/`, `obj/` (eee2139) — derleme 0 hata / 177 uyarı, program açıldı; gerçek kamerayla denenmedi — `main`'e girerken v0.11.0
- **2026-12-10 — fatihhselcukk — wip/fatihhselcukk** — Açık kaynak yapay zekâ (MIL gerekmez, Python gerekmez; ONNX Runtime 1.20.1 CPU): **Anomali** aracı artık çalışıyor (PatchCore/ResNet18: adım özelliklerinde İyi Parça Ekle + Öğret, ölçümde benzerlik % + ROI üstüne ısı haritası; eski kod boş stub'dı). **OCR** aracı Tesseract yerine PaddleOCR PP-OCRv4 (Oku / Tanımla, Beklenen metin `?` `*` `regex:`, Data Matrix ile karşılaştırma). Anomali ve OCR ayar pencerelerinde kamera seçilmemişken açılışta çökme giderildi. Modeller `bin\x64\Debug\Models\ai\` (12 MB + 16 MB), üretim betiği `tools\ai\export_models.py` — **Değişen:** `AiEngine.cs`, `PatchCoreModel.cs`, `PaddleOcr.cs` (yeni), `AnomalyDetector.cs`, `TesseractOcr.cs`, `FormAnomalyProperty*.cs`, `FormDataOCRProperty*.cs`, `StartMeasurement.cs` (AnomalyChecker, DataOCRSearch), `DahsBoardForm.cs` (anomali + OCR çizimi), `SiLite.csproj`, `lib/` (OnnxRuntime, System.Memory), `bin/`, `obj/`, `tools/ai/` (3647c7c, b7d1d44) — derleme 0 hata; test programı: anomali iyi %100 / hatalı %37-47, OCR 5/5 etiket, mevcut 4 `.ref` açıldı; gerçek kamerayla denenmedi — `main`'e girerken v0.11.0

- **2026-12-09 — omeryilmaz92 — main** — Depo **AKIMMETAL** organizasyonuna taşındı: yeni adres https://github.com/AKIMMETAL/Akim_Vision_Kamera_Program- (eski adres otomatik yönleniyor; isteyen `git remote set-url origin https://github.com/AKIMMETAL/Akim_Vision_Kamera_Program-.git`). Organizasyon üyelerinin varsayılan yetkisi Write. fatihhselcukk ve Mfyildiz98 organizasyon **Owner** (kişi ekleyebilir): e-postadaki organizasyon davetini kabul edin — **Değişen:** GitHub ayarları, `.ai/users/omeryilmaz92.md` — `git fetch` yeni adresle çalıştı
- **2026-12-09 — omeryilmaz92 — main** — Kamera Trig vermiyordu ("A set operation on a VCDProperty object failed"): USB kablosu program açıkken çıkıp takılınca eski bağlantı ölüyordu. Artık kopma algılanıyor; Trig/HDR hata verirse kamera aynı ayarlarla kendiliğinden yeniden açılıp tetik tekrarlanıyor — **Değişen:** `Camera.cs` (Reconnect, WithReconnect, DeviceLost), `Properties/AssemblyInfo.cs`, `bin/`, `obj/` (153a89b) — derleme geçti; kamera Windows'tan kapatılıp açıldıktan sonra Trig çalıştı; gerçek kablo çek-tak denemesi kaldı — v0.10.2
- **2026-12-09 — omeryilmaz92 — main** — Küçük düzeltmeler: **5-1** Run Info temizleme çalışıyor, liste 200 satırla sınırlı; **7-3** Kalibrasyon Alt+F4 ile kapansa da ana pencere geri geliyor; **1-4** çalışma klasörü program klasörü; **1-2** ikinci kopya eskisini öldürmüyor, soruyor; **4-4** Durdur ölçüm ortasında silinmiyor (FindGeometry, GoPos, GoYAxis); **2-2** ExecuteRoi null kontrolü önce — **Değişen:** `UpdateErrorInfo.cs`, `CalibrationForm.cs`, `Program.cs`, `StartMeasurement.cs`, `Measure.cs`, `bin/`, `obj/` (60ec0ab) — derleme geçti; 7-3, 1-2 ve 5-1 canlı denendi (5-1: ikinci HDR mesajı listeyi temizledi) — v0.10.1
- **2026-12-05 — omeryilmaz92 — main** — Desen Eşleme USB kamerayla çalışır (kamera listesinde Cam1, Trig., Define Pattern, ölçümde arama; PLC bağlı değilken yazmaz); Yeni Referans dashboard stilinde, araç alanı 2 sıra kompakt, görüntü kutusu uzadı; arayüz eksikleri listeye (grup 5) yazıldı — **Değişen:** `Camera.cs` (CaptureImage, GetHdrImage bool), `PatternMatcher.cs` (usbCamName), `StartMeasurement.cs` (PatternSearchUsb), `FormPatternProperty.cs`, `NewReferenceForm.cs`, `bin/`, `obj/` (5c1cad0) — derleme geçti, ekran görüntüsüyle bakıldı; Desen Eşleme USB akışı elle denenmedi — v0.10.0
- **2026-12-05 — omeryilmaz92 — main** — Yeni Referans ekranı USB kamera (TIS) görüntüsünü gösteriyor (3-5); İmajı Kaydet USB kamerayı kaydediyor, görüntü yoksa uyarıyor (3-1); Execute gizlendi, kenar bulma aracıyla geri gelecek (3-6 listeye ve rapora eklendi) — **Değişen:** `SiLite_Kaynak/SiLite/NewReferenceForm.cs`, `Form1.cs`, `Properties/AssemblyInfo.cs`, `bin/`, `obj/`, `docs/INCELEME_2026-12-04.md` (0bf8378) — derleme geçti, Trig sonrası görüntü Yeni Referans'ta görüldü; ROI çizimi gerçek fareyle denenecek — v0.9.0
- **2026-12-05 — omeryilmaz92 — main** — Araç sekmeleri düzenlendi: ROI Ekle Tanıma'da da (kopya, asıl düğmeyle eş çalışır); Ölçüm Ekle → **Sonuç Ekle**, Tanıma'ya taşındı; Lazer Pozisyon → **Komut Ekle**, Akış / Çıktı'ya taşındı — **Değişen:** `SiLite_Kaynak/SiLite/NewReferenceForm.cs`, `Properties/AssemblyInfo.cs`, `bin/`, `obj/` (10e78cb) — derleme geçti, sekmeler ve ROI kopyası ekranda denendi — v0.8.1
- **2026-12-05 — omeryilmaz92 — main** — Yeni Referans araç çubuğu 5 sekmeye ayrıldı (Geometri, Tanıma, 3D / Lazer, Akış / Çıktı, Araçlar); her simgenin altında adı, ada tıklamak da aracı çalıştırır; son açılan sekme hatırlanır — **Değişen:** `SiLite_Kaynak/SiLite/NewReferenceForm.cs` (BuildToolTabs), `Properties/AssemblyInfo.cs`, `bin/`, `obj/` (b3a6091) — derleme geçti, 5 sekme ekranda görüldü — v0.8.0
- **2026-12-04 — omeryilmaz92 — main** — Güncel çalışma ayarları gönderildi (HDR açık, 5 poz 0.0025–0.04 s, coverage 0.5; Cam1) — **Değişen:** `SiLite_Kaynak/SiLite/bin/x64/Debug/Config.cfg` (7b40afb) — değerler dosyadan okunarak doğrulandı — v0.7.6
- **2026-12-04 — omeryilmaz92 — main** — Kamera açılışta Gain 0 dB'ye çekiliyor, otomatik gain kapatılıyor (söküp takınca değişmesin) — **Değişen:** `SiLite_Kaynak/SiLite/Camera.cs` (Init), `Properties/AssemblyInfo.cs`, `bin/`, `obj/` (a44b8b1) — derleme geçti, program açıldı — v0.7.6
- **2026-12-04 — omeryilmaz92 — main** — Programın baştan sona incelemesi ve canlı denemesi (kod değişikliği yok, sürüm değişmedi). 34 bulgu faz faz raporlandı: 3 Kritik, 13 Yüksek, 15 Orta, 5 Düşük. Panoya **Yapılabilecek işler** bölümü eklendi. — **Değişen:** `docs/INCELEME_2026-12-04.md` (yeni), `ORTAK_CALISMA.md` (yeni bölüm), `.ai/RULES.md`, `.ai/memory/` (e0c0769) — canlı: açılış, tüm menüler, ayar sekmeleri, kalibrasyon, Trig/HDR, ölçüm başlat/durdur (PLC hatası izi alındı); kod: açılış, kamera, ölçüm, PLC, kayıt, yetki.

- **2026-12-04 — omeryilmaz92 — main** — **v0.7.5** Ayarlar > Sensör: (1) Aygıtlar'dan normal kamera (Cam1) seçilince alanlar boş kalıyordu ("UnNamedCamera") ve Device Properties pasifti — kamera dalı hiç yoktu; artık ad/seri/pozlama/FPS/boyut/flip dolduruluyor, kamera bağlıysa Device Properties açık. (2) Device Properties TIS kamera ayar penceresini (IC Capture'daki) açıyor; kapatınca orada değişen pozlama programa ve Config'e yazılıyor. (3) Kamera açılışında Auto Exposure kapatılıyor (açıktı; HDR/ölçüm pozlamalarını eziyordu). — **Değişen:** `SiLite_Kaynak/SiLite/SettingSensorForm.cs` (`cBoxCameras_SelectedIndexChanged`, `btnCam1DevProperties_Click`), `Camera.cs` (`Init`, `ReadCameraExposure`), `Properties/AssemblyInfo.cs` (e31a415) — build 0 hata; otomatik testte Cam1 seçildi, pencere açıldı, Exposure Auto kapalı görüldü.

- **2026-12-04 — omeryilmaz92 — main** — **v0.7.4** HDR Fusion Coverage varsayılanı 50 → 0.5 (0–1 arası oran; yalnız MIL birleştirmesi kullanır, OpenCV yolu kullanmaz). — **Değişen:** `SiLite_Kaynak/SiLite/Config.cs`, `Properties/AssemblyInfo.cs`, `bin/x64/Debug/Config.cfg` (385ad24) — build 0 hata; Config.cfg okunup 0.5 doğrulandı.

- **2026-12-04 — omeryilmaz92 — main** — **v0.7.3** HDR düzeltmeleri: (1) Kareler karışıyordu: DMM 37UX'te yeni pozlama 1 kare gecikmeli uygulanıyor, her kare bir önceki pozlamayla geliyordu — pozlama artık bir kare önden yazılıyor, ilk (eski pozlamalı) kare atılıyor; her tetik kendi karesini sayaçla bekliyor. (2) HDR sürerken yeniden Trig'e basılınca ikinci çekim paralel başlıyordu — artık yok sayılıyor. (3) Pozlamalar geometrik dağıtılıyor; varsayılan HDR: 5 poz, 0.0025–0.04 s (Config.cs + Config.cfg). (4) Run Info'ya HDR süresi yazılıyor (çekim + birleştirme). (5) Ekran çiziminde `getImage` yarışı cvextern'de çökme yapıyordu (hızlı art arda HDR'de görüldü) — görüntü artık güvenli kopyalanıyor. Süre ~1,4 s → ~0,7–0,86 s. — **Değişen:** `SiLite_Kaynak/SiLite/Camera.cs` (`GetHdrImage`, `GrabTriggeredFrame`, `getImage`), `Config.cs`, `DahsBoardForm.cs` (`pBoxCameraImage_Paint`), `Properties/AssemblyInfo.cs`, `bin/x64/Debug/Config.cfg` (095d74a) — build 0 hata; gerçek kamerayla kare parlaklık sırası doğrulandı, 20 tıklamalık HDR + Live stres testi çökmeden geçti.

- **2026-12-04 — omeryilmaz92 — main** — **v0.7.2** HDR Trig ve Cam Live düzeni: (1) Ayarlarda HDR açıkken Trig "MbufCreate2d … No application allocated" (MIL) hatası veriyordu. MIL bu PC'de kurulu/başlatılmış değil; MIL yoksa HDR birleştirme artık OpenCV (Mertens exposure fusion) ile yapılıyor. (2) USB kamera açılışta tetik modunda başlıyor (Cam Live kapalı). (3) Live açıkken Trig pasif ve basılırsa uyarı veriyor; Live kapanınca Trig açılıyor. (4) Trig görevindeki hata artık run info'ya yazılıyor; çekilen kare ekrana zorla çiziliyor. — **Değişen:** `SiLite_Kaynak/SiLite/Camera.cs` (`GetHdrImage`, `FuseHdrOpenCv`), `DahsBoardForm.cs` (`btnGetHDR_Click`, `UpdateLiveToggleIcon`), `FormInitialize.cs` (`deviceTrigger: true`), `Properties/AssemblyInfo.cs`, `bin/x64/Debug/Config.cfg` (HDR açık) (666f3a9) — build 0 hata; gerçek kamerayla HDR Trig 2 kez denendi (5 pozlama, birleşik görüntü ekranda), Live açıkken Trig pasif doğrulandı. — açık: MIL kurulu makinede MIL yolu denenmedi.

- **2026-12-04 — omeryilmaz92 — main** — **v0.7.1** USB kamera Trig / Cam Live düzeltmesi: (1) DMM 37UX canlı akarken Trigger Mode yazılamıyordu ("A set operation on a VCDProperty object failed") — artık akış durdurulup mod yazılıyor ve akış yeniden başlıyor. (2) Cam Live anahtarı kameranın gerçek durumunu gösteriyor (açılışta canlı = açık); eskiden ters görünüyordu. (3) Canlıdayken Trig'e basınca önce tetik moduna geçip tek kare çekiyor (eskiden "Device Trigger Mode Kapalı" deyip duruyordu). (4) Canlı modda ekran yeni kare geldikçe yenileniyor; çekilen kare ekrana geliyor. — **Değişen:** `SiLite_Kaynak/SiLite/Camera.cs` (`SetTriggerSwitch`), `DahsBoardForm.cs` (`UpdateLiveToggleIcon`, Trig, `tmrPBRefresher_Tick`), `Properties/AssemblyInfo.cs` — build 0 hata; gerçek kamerayla Trig (FPS 0, kare geldi) ve Live (FPS 25) denendi.

- **2026-12-04 — omeryilmaz92 — main** — **v0.7.0** USB kamera (The Imaging Source, "CAMERA" türü) artık açılışta bağlanıyor. Orijinal kodda `Camera.Init` hiç çağrılmıyordu: Ayarlar'dan eklenen kamera Config'e kaydediliyor ama başlatılmıyor ve listede görünmüyordu. Şimdi açılışta Config'deki her kamera başlatılıp kamera listesine ekleniyor, bağlı ilk kamera otomatik seçiliyor. ICImagingControl forma eklenmeden çalışsın diye `CreateControl` + `LiveDisplay=false`. Denendi: DMM 37UX178-ML (seri 47320454) "Cam1" olarak bağlandı, 25 FPS canlı görüntü (`docs/tasarim/ana_ekran_cam1_canli.png`). — **Değişen:** `SiLite_Kaynak/SiLite/FormInitialize.cs` (`InitTisCameras`), `Form1.cs` (Form1_Load), `Camera.cs` (Init), `DahsBoardForm.cs` (`SetCameraSize`), `Properties/AssemblyInfo.cs`, `docs/tasarim/` — build 0 hata, gerçek kamerayla doğrulandı. Not: IC Capture açıkken kamerayı tutarsa program bağlanamaz.

- **2026-12-03 — Mfyildiz98 — wip/Mfyildiz98** — Furkan ekibe katıldı: ekip tablosuna satır eklendi, kişisel kayıt dosyası ve `wip/Mfyildiz98` dalı açıldı. Kod değişmedi, sürüm aynı (0.6.0). — **Değişen:** `ORTAK_CALISMA.md` (Ekip, Güncellemeler), `.ai/users/Mfyildiz98.md` (yeni) — belge — yok.

- **2026-12-03 — omeryilmaz92 — main** — **v0.6.0** Reference Details'e **Shift_Z** satırı eklendi (sıra X, Y, Z, RZ). Değer, PLC'ye zaten gönderilen `zValue` (robot listesinde `tZ`); X/Y/RZ'nin yazıldığı üç yerde Z de yazılıyor. — **Değişen:** `SiLite_Kaynak/SiLite/DahsBoardForm.cs` (`lblShiftZ`, `AddShiftZLabel`), `DataExport.cs`, `Properties/AssemblyInfo.cs` — build 0 hata, ekran görüntüsü; gerçek ölçümle Z değeri görülmedi.

- **2026-12-03 — omeryilmaz92 — main** — Ayarlar gönderildi: programın kullandığı `SiLite_Kaynak/SiLite/bin/x64/Debug/Config.cfg` (bu PC'deki son hâli). Kod değişmedi, sürüm aynı (0.5.5). — **Değişen:** `SiLite_Kaynak/SiLite/bin/x64/Debug/Config.cfg` — belge.

- **2026-12-03 — omeryilmaz92 — main** — **v0.5.5** Referans kopyalama: yazılı "Save As" düğmesi kaydet simgesine çevrildi (açık mavi dolgusu şeffaf) ve Yenile / Düzenle / Kaydet / Sil sırasıyla listenin yanına taşındı (liste 35 px kısaldı). Kaydet, Düzenle ve Sil reçete seçili değilken (veya operatör yetkisinde) soluk ve pasif; Yenile hep aktif. Yetki değişince Kaydet de Düzenle/Sil ile birlikte açılıp kapanıyor. Simgelere açıklama (tooltip) eklendi. — **Değişen:** `SiLite_Kaynak/SiLite/DahsBoardForm.cs` (`MoveSaveAsToIconRow`), `Form1.cs` (yetki durumları), `Properties/AssemblyInfo.cs` — build 0 hata, ekran görüntüsü.

- **2026-12-02 — omeryilmaz92 — main** — **v0.5.4** Reference Details anahtarları (Cam Live, Transform Image, Laser, Ring Light, Projector): yuvarlak kutu tırtıklı göründüğü için çevredeki kutu kaldırıldı, yalnız anahtar; üzerine gelince hafif vurgu. Referans fotoğrafı ve açılır listeler keskin köşeli bırakıldı (WinForms'ta yuvarlatılamıyor). — **Değişen:** `SiLite_Kaynak/SiLite/DahsBoardForm.cs`, `Properties/AssemblyInfo.cs` — build 0 hata, ekran görüntüsü.

- **2026-12-02 — omeryilmaz92 — main** — **v0.5.3** Yuvarlak köşeler (karar: hepsi yuvarlak, tek ölçü seti — kart 8 px, düğme 6 px, küçük kutu 4 px). Yeni `Rounded.cs` (Region + yumuşak kenar çizgisi, GroupBox için yuvarlak kart + başlık). Uygulanan: menü paneli ve düğmeleri (seçili olan mavi kenarlı), durum paneli, kırmızı düğmeler, Run Info, sayaç çubuğu ve değer kutuları, sonuç kartı, ölçüm/kamera alanları, sekmeler (birleşik), Reference Details ve içindeki düğmeler. Dış çerçeve (pnlMain kenarı) kaldırıldı. — **Değişen:** `SiLite_Kaynak/SiLite/Rounded.cs` (yeni), `Form1.cs`, `DahsBoardForm.cs`, `SiLite.csproj`, `Properties/AssemblyInfo.cs`, `docs/tasarim/ana_ekran_v0.5.png` — build 0 hata, ekran görüntüsü. Açık: açılır listelerin (ComboBox) kenarı hâlâ köşeli/beyaz.

- **2026-12-02 — omeryilmaz92 — main** — **v0.5.2** Ana ekran görünümü: sonuç çubuğu bekleme hâlinde koyu kart + "Ölçüm bekleniyor" (eski gri "<<!>>"), GO yeşil / NO GO kırmızı / PART NOT FOUND sarı, beyaz kalın yazı; tüm sonuç atamaları tek `SetResultBar` üzerinden (StartMeasurement UYGUN/UYGUN DEĞİL dahil). Sekmeler "Ölçüm Sonuçları" / "Program Adımları": seçili vurgu mavisi, diğeri sönük. Referans detayları: tek yazı boyutu, yazılar anahtarlarla ortalı, Trig / >> / Save As ve listeler koyu, "Shif_X" -> "Shift_X". Görüntü: `docs/tasarim/ana_ekran_v0.5.png`. — **Değişen:** `SiLite_Kaynak/SiLite/DahsBoardForm.cs` (`PolishDashboard`, `StyleResultTabs`, `SetResultBar`), `StartMeasurement.cs` (ShowResult), `Properties/AssemblyInfo.cs`, `docs/tasarim/` — build 0 hata, ekran görüntüsü; GO/NO GO renkleri ölçümle denenmedi.

- **2026-12-02 — omeryilmaz92 — main** — **v0.5.1** Sağ üst durum paneli yeniden tasarlandı: "DURUM" başlığı, satır kartları, renkli nokta + ad + sağda durum yazısı (Haberleşme: Bağlı/Yok — son 2 sn veri; Ölçüme Başla / Cihaz Hazır: Aktif/Bekliyor; DL Server: Hazır/Kapalı). Eski etiket ve ışık kutucukları gizli, durum kaynağı olarak kalıyor. — **Değişen:** `SiLite_Kaynak/SiLite/Form1.cs` (`StyleStatusPanel`, `panel1_PaintStatus`), `Properties/AssemblyInfo.cs` — build 0 hata, ekran görüntüsü.

- **2026-12-02 — omeryilmaz92 — main** — **v0.5.0** (1) Sayaç çubuğu: tüm değerler aynı yazı tipi (Segoe UI), Toplam/Go/No Go kutuları 999999'u sığdırır, yerleşim panele göre hesaplanır (sağdan taşma yok). (2) Sağ üst durum paneli: "Profinet Async" -> "Haberleşme" (ileride Profinet dışı haberleşme de olacak), "Device Ready" -> "Cihaz Hazır", kullanılmayan "Home Yap" gizlendi; satırlar eşit aralıklı, ışıklar yuvarlak ve çerçeveli, her satırda açıklama (tooltip). (3) Exe bilgileri (Ayrıntılar / Görev Yöneticisi) Smart Inspect Lite / Rivion yerine Akım Vision / Akım Metal. Exe adı `SiLite.exe`, namespace, SQL `GSV_*` tabloları ve SSH `gsv` kullanıcısı bilerek değişmedi: Config.cfg ikili biçimde SiLite tür adlarını tutuyor, değişirse ayarlar okunamaz; diğerleri dış sistem adları. — **Değişen:** `SiLite_Kaynak/SiLite/DahsBoardForm.cs` (`LayoutCycleInfo`), `Form1.cs` (`StyleStatusPanel`), `Properties/AssemblyInfo.cs` — build 0 hata, ekran görüntüsüyle doğrulandı.

- **2026-12-02 — omeryilmaz92 — main** — **v0.4.0** (1) Tema seçilebilir oldu; 4 palet denendi, **grafit-mavi** seçildi ve varsayılan yapıldı (exe yanına `tema.txt` ile `lacivert` / `grafit` / `grafit-mavi` / `komur` seçilebilir). Görüntüler `docs/tasarim/`. (2) PLC bağlantısı arka planda kuruluyor: program PLC'yi beklemeden açılıyor (önce ~23 sn, şimdi ~1-3 sn); aynı anda tek bağlantı denemesi (çakışma koruması). (3) Uygulama simgesi Akım logosu (exe, görev çubuğu, Başlat). (4) Açılış ekranı köşeleri Windows 11 yumuşak yuvarlama ile (pürüz giderildi). — **Değişen:** `SiLite_Kaynak/SiLite/Theme.cs` (paletler), `Communication.cs` (arka plan `InitProfiNet` + kilit), `Form1.cs` (simge, açılış metni), `FormInitialize.cs` (DWM köşe), `BrandHeader.cs`, `AkimVision.ico` (yeni), `SiLite.csproj`, `Properties/AssemblyInfo.cs`, `docs/tasarim/` (yeni) — build 0 hata; 4 tema, köşe, simge ve açılış süresi ekran görüntüsü/ölçümle doğrulandı — PLC bağlıyken arka plan bağlantısı denenmedi (PLC yok).

- **2026-12-02 — omeryilmaz92 — main** — **v0.3.3** Sol üst panel: sürüm sağ üst köşede, başlık ve alt yazı ortalı. Sayaç sıfırlama simgesi yazı karakteri yerine çizimle (kayma düzeldi). Ana pencere artık sol üst panelden ve boş zeminden tutulup sürüklenebiliyor (başlık çubuğu olmadığı için önceden taşınamıyordu). — **Değişen:** `SiLite_Kaynak/SiLite/BrandHeader.cs`, `DahsBoardForm.cs` (`btnResetCounters_Paint`), `Form1.cs` (`DragWindow_MouseDown`), `Properties/AssemblyInfo.cs` — build 0 hata; başlık ve sıfırlama düğmesi ekran görüntüsüyle doğrulandı; Yeni Referans'ta soluk pasif düğmeler ekranda görüldü — sürükleme elle denenmedi.

- **2026-12-02 — omeryilmaz92 — main** — **v0.3.2** Sol üst panelde "ÖLÇÜM SİSTEMLERİ" yerine açılış ekranındaki alt yazı ("Endüstriyel görüntü işleme ve ölçüm sistemleri", iki satır); sürüm etiketi ikinci satırın sağına alındı. — **Değişen:** `SiLite_Kaynak/SiLite/BrandHeader.cs`, `Properties/AssemblyInfo.cs` — build 0 hata; ekran görüntüsüyle doğrulandı — yok.

- **2026-12-02 — omeryilmaz92 — main** — **v0.3.1** Alt çubuktaki eski CPU / RAM göstergeleri kaldırıldı (sol üstteki panel gösteriyor); onları güncelleyen `updateFreeRam` döngüsü artık başlatılmıyor; Run Info listesi tüm genişliğe uzadı. — **Değişen:** `SiLite_Kaynak/SiLite/Form1.cs` (`HideOldCpuRamIndicators`), `Properties/AssemblyInfo.cs` — build 0 hata; alt çubuk ekran görüntüsüyle doğrulandı — yok.

- **2026-12-02 — omeryilmaz92 — main** — **v0.3.0** (1) Ana pencere sol üst yenilendi: logo + "Akım Vision" + sürüm + canlı CPU / GPU / RAM / KAYNAK (Windows USER nesnesi) göstergeleri; eski "0" (aynı sayının ham hali) kaldırıldı. KAYNAK 7000'i geçince Run Info'ya uyarı, 8500'de kritik uyarı + `bin\x64\Debug\Logs\kaynak_log.txt` kaydı. (2) Pano sayaç çubuğuna sıfırlama düğmesi (↺, onay sorar). (3) Yeni Referans araç çubuğunda pasif düğmeler soluk (gri, %30) görünür, aktif olunca eski haline döner. (4) Açılış ekranı logosu yüksek kaliteli Akım küre-A logosuyla değişti. Not: 10000'de kapanma koddan değil Windows'un program başına USER nesnesi sınırından; kodda bilinen sızıntı bulunamadı (sonuç formları ve adım formları serbest bırakılıyor) — üretimde KAYNAK sayısı ölçümden ölçüme artıyorsa haber verin. — **Değişen:** `SiLite_Kaynak/SiLite/BrandHeader.cs` (yeni), `DisabledLook.cs` (yeni), `Form1.cs`, `DahsBoardForm.cs`, `DahsBoardForm.Designer.cs` (sayaç etiketleri 20–35 px sola), `NewReferenceForm.cs`, `Resources/AkimVision_Ikon.png`, `Properties/AssemblyInfo.cs`, `SiLite.csproj`; yedek `_yedekler_2026-12-01/12_baslik_sayac_pasif_oncesi/` — build 0 hata; başlık ve sayaç çubuğu ekran görüntüsüyle doğrulandı — Yeni Referans ekranındaki soluk düğmeler ekranda denenmedi (giriş gerekiyor); GPU yalnız 3D motor kullanımını gösterir.

- **2026-12-02 — omeryilmaz92 — main** — **v0.2.0** Yeni açılış ekranı (AKM Vision tasarımından uyarlandı, "Akım Vision" yazılı, AKM renkleri: koyu gri geçiş, yuvarlak köşe, mavi çubuk, sürüm yazısı). Yükleme adımları (ayar, program, cihaz, PLC tablosu, ölçüm) `Program.cs`'den açılış ekranına taşındı; ana pencere adımları (kontrol ekranı/kameralar, PLC bağlantısı) da çubukta görünür. Eski "Lisanslar Kontrol Ediliyor" kalktı. Milgor reposu salt okunur `milgor` remote'u olarak bağlandı (yalnız bu bilgisayarda). — **Değişen:** `SiLite_Kaynak/SiLite/FormInitialize.cs`, `FormInitialize.Designer.cs`, `Program.cs`, `Form1.cs` (Form1_Load'a 3 `FormInitialize.Report`), `Properties/AssemblyInfo.cs`, `Properties/Resources.resx`, `Properties/Resources.Designer.cs`, `SiLite.csproj`, `Resources/AkimVision_Ikon.png`; yedek `_yedekler_2026-12-01/11_acilis_ekrani_oncesi/` — build 0 hata; gerçek açılışta ekran görüntüsüyle doğrulandı — açılışın ~20 sn'si "PLC bağlantısı kuruluyor" adımında (PLC'ye ulaşılamayınca zaman aşımı bekleniyor).

- **2026-12-02 — omeryilmaz92 — main** — Kural netleştirildi: çalışmak için onay yok (kod ve push serbest, tek şart Güncellemeler kaydı); kuralları yalnız depo sahibi değiştirir. (`d22b18a`'daki "herkes kuralları da değiştirebilir" geri alındı.) Ayrıca derleme denendi: VS 2026 MSBuild (`D:\Program Files\...`) ile 0 hata, 178 uyarı; program açıldı. — **Değişen:** `ORTAK_CALISMA.md` (Çalışma kuralları başı), `CLAUDE.md` (Ortak çalışma), `.ai/RULES.md` (baş), `.ai/users/omeryilmaz92.md`, `SiLite_Kaynak/SiLite/bin/`, `obj/` (derleme çıktısı) — derleme — açılışta pencere başlığı görünmeden süreç kapandı, sebep bilinmiyor.

- **2026-12-02 — omeryilmaz92 — main** — Derleme çıktısı (`bin/`, `obj/`) depoya eklendi; ortak çalışma panosu açıldı (Milgor kuralları uyarlandı), `CLAUDE.md`, `.ai/RULES.md`, `.ai/INDEX.md` bağlandı; `.ai/users/omeryilmaz92.md` açıldı. — **Değişen:** `.gitignore`, `ORTAK_CALISMA.md`, `CLAUDE.md`, `.ai/`, `SiLite_Kaynak/SiLite/bin/`, `SiLite_Kaynak/SiLite/obj/` — belge — yok.
- **2026-12-02 — omeryilmaz92 — main** — Depo açıldı: SiLite kaynak kodu + AI hafıza sistemi (AI_Kit). — **Değişen:** `SiLite_Kaynak/`, `CLAUDE.md`, `.ai/` (`b2b9f5a`) — belge — yok.
- **2026-12-01 → 2026-12-02 — (depo öncesi)** — Doğrulama akışı, Data Matrix yedek okuyucu, Hikrobot kamera, satır dizilimi, Akım Vision markası + tema, ilerleme penceresi düzeltmesi, Profinet adresleri, doğrulama bitinin PLC'ye yazılması. Ayrıntı: `SiLite_Kaynak/DEGISIKLIKLER_2026-12-01.txt`.
