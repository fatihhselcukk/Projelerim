# Kullanıcı: fatihhselcukk

| Alan | Değer |
|---|---|
| GitHub hesabı | `fatihhselcukk` |
| Git yazar adı (commit) | `faselcuk` |
| Çalıştığı dal | `wip/fatihhselcukk` |
| Rol / sorumluluk alanı | Yapay zekâ araçları (anomali, OCR, nesne sayma) |

Commit geçmişini görmek için (repo kökünden): `git log --all --author=faselcuk --format="%ad %h %s" --date=short`

## Güncellemeler

En yeni en üstte. Her satır: tarih — ne yapıldı — doğrulama/kanıt — açık kalan.

- 2026-12-22 — Elektrik proje oluşturucu: EPLAN aktarımı güç sayfalarını okur — ana besleme + sigortalı devreler, motorlar, servo eksenleri + CN1 sinyalleri; tam okunan güç sayfası görsel eklenmez (365246b) — 91 örnek PDF toplu: 0 hata, 121 motor, 176 servo, 1083 sinyal, 171 devre, 294 sayfa tam; aktarılan projeden şema üretildi ve görsel kontrol — açık: arayüzde kullanıcı denemesi.
- 2026-12-18 — Elektrik proje oluşturucu: EPLAN PDF'ten al (kapak/antet, PLC G/Ç, modüller, ürün listesi, fiş tabloları; çözülemeyen sayfalar görsel), `--eplan-al` komutu, görsel sayfa başlığı (c337d39) — 91 örnek PDF toplu: 0 hata, 2300/2111 G/Ç, 2544 cihaz; aktarılan projeden şema üretildi ve görsel kontrol — açık: arayüzde kullanıcı denemesi.
- 2026-12-17 — Elektrik proje oluşturucu: güvenlik rölesi bağlantısı veriden; ürün kartında Güvenlik bağlantısı sekmesi (PDF'ten kendiliğinden, doğrulanmış kütüphane + uçlardan öneri), şema her röleyi tariften çizer (33a81a0) — örnek proje piksel piksel aynı, 10 röleli deneme görsel kontrol, testler geçti — açık: arayüzde kullanıcı denemesi.
- 2026-12-17 — Elektrik proje oluşturucu: güvenlik rölesinde reset otomatik/manuel (Pilz S12-S34 reset butonu, SICK ReLy +24 V → S1 butonu; Reset ve Reset butonu BMK sütunları) (ace2b46) — örnek proje piksel piksel aynı, 5 devre görsel kontrol edildi, testler geçti — açık: arayüzde kullanıcı denemesi.
- 2026-12-17 — Elektrik proje oluşturucu: iki kanal acil stop (acilstop2; Pilz PNOZ X2.8P ve SICK RLY3-EMSS100), uygun olmayan röle uyarısı, EMSS1 reset uyarısı, veri sayfası okuyucu X1/X2 ve Türkçe uç açıklamaları (a5390cd) — örnek proje piksel piksel aynı, yeni çizimler görsel kontrol edildi, 53 test + form testi geçti — açık: arayüzde kullanıcı denemesi, reset otomatik/manuel seçeneği.
- 2026-12-16 — Elektrik proje oluşturucu: güvenlik rölesi çizimi röle tipine göre (SICK RLY3-OSSD200: I1/I2, R1-S1 köprü; acil stop'ta ve bilinmeyen tipte uyarı) (128e782) — örnek proje piksel piksel aynı, SICK sayfası görsel kontrol edildi — açık: arayüzde kullanıcı denemesi.
- 2026-12-16 — Elektrik proje oluşturucu: veri sayfası okuma düzeltmeleri (SICK RLY3-OSSD200: boş web sayfası reddi, otomatik alanların yenilenmesi, tip kodu, kontak akımı, ölçü, şema uçları) (16f3f13) — süreç içi test geçti, katalogdaki SICK kaydı düzeltildi — açık: arayüzde kullanıcı denemesi.
- 2026-12-16 — Elektrik proje oluşturucu: Delta AS PLC modülleri (tür, X1.0 adres, CPU ilk satır, araya eklemede adres kayması), şemada modül BMK'si, içerik paneli kayması (4088046) — süreç içi test geçti, 3 projede üretim başarılı — açık: arayüzde kullanıcı denemesi.
- 2026-12-16 — Elektrik proje oluşturucu: pano yerleşimi (montaj plakası PDF + DXF, pano görseli PDF + PNG, kapak PNG + DXF; "Pano yerleşimi" bölümü, otomatik yerleşim) (426530c) — örnek, ST250 ve boş projede üretim başarılı, DXF doğrulandı, süreç içi test geçti — açık: arayüzde kullanıcı denemesi.
- **2026-12-15** — `ElektrikProjeOlusturucu`: kapı switchi saha klemensi (şemada -X7:5 / -X7:6), ürün seçilen BMK korunur, liste kapanınca program arkaya düşmesin (92c3d9d). — derleme 0/0; testler ve PDF sayfası kontrol edildi.
- **2026-12-15** — `ElektrikProjeOlusturucu`: güvenlik saha klemensi (-X7 sıradaki 2 numara), yer (+MAK) kendiliğinden; tablolara "Boşları doldur" düğmesi (fc23a7e). — derleme 0/0; program içi test geçti.
- **2026-12-15** — `ElektrikProjeOlusturucu`: PLC modül satırında Tür (Delta kodundan / aynı modelli satırdan) ve giriş-çıkış adresleri (sıradaki boş aralık, X50-X57) kendiliğinden (31a5427). — derleme 0/0; program içi test geçti.
- **2026-12-15** — `ElektrikProjeOlusturucu`: yeni satırda / ürün seçiminde otomatik BMK, kablo ve tel numarası; ürün seçilince BMK ve açıklama dolar (ac86801). — derleme 0/0; program içi test 16/16.
- **2026-12-15** — `ElektrikProjeOlusturucu`: 3 fazlı beslemede şalter çıkışı tel numaraları (1, 2, 3) şemaya ve Numaralandır'a yansıyor (e31dcef). — derleme 0/0; besleme sayfası resimle kontrol edildi.
- **2026-12-15** — `ElektrikProjeOlusturucu`: kablo/tel numaralandırma (başlangıç no seçilir), ürün hafızası (satır bilgileri katalogda ürüne yazılır, yeniden seçilince gelir), veri sayfasından yeni ürün (internet / PDF, yerel okuma), cihaz listesinde bağlantı uçları, ürün listesi kapanınca odak düzeltmesi (34ec06e). — derleme 0/0; program içi testler hepsi doğru — odak gerçek fareyle denenmedi; çizimleri hafızada kalsın yorumu kullanıcıya soruldu.
- **2026-12-15** — `ElektrikProjeOlusturucu`: ürün kataloğu + tıklayınca açılan ürün seçimi (sigorta, röle, güvenlik rölesi, PLC, servo, kablo, cihaz listesi …), Excel malzeme listesinden otomatik sınıflandırarak katalog alma (30df957). — derleme 0/0; 1582 kalemden 939 ürün; program içi test 10/10 — şirket kataloğu yalnız yerelde (Program\katalog.json).
- **2026-12-15** — `ElektrikProjeOlusturucu`: EPLAN örneklerinden yeni sayfa türleri (donanım, motor güç devreleri, servo sürücü, fiş tablosu, kablo renk tablosu) + 4 yeni form bölümü, ASDA-B2 hazır listesi, Excel'e 3 sayfa (4a23120). — derleme 0/0; eski örnek 23/23 sayfa aynı; yeni örnekten 26 sayfa PDF — pano görünüşü/DXF yok.
- **2026-12-14** — Yeni proje `ElektrikProjeOlusturucu`: formdan elektrik şeması PDF + Excel listeleri; örnek proje (müşteri verisi) depoda yok (31ea7bb). — derleme 0 hata; örnekten 23 sayfa PDF + 8 sayfa Excel — 2. aşama (pano/DXF) yok.
- **2026-12-14** — `UrunBulmaProjeListeleme`: listeden malzeme silme (onaylı, `silinen-malzemeler.json`) + onaysız marka yazısı artık kaydedilmez (49d4e50). — derleme 0/0; program içi test 23/23 — silinenleri geri getirme yok.
- **2026-12-14** — Yeni proje `UrunBulmaProjeListeleme/` eklendi (62ff80d): "Bilinmiyor" markaya tıklayıp yazma, onay + kilit, kayıt `marka-duzeltmeleri.json`. — derleme 0 hata/0 uyarı; elle girilen marka yeniden açılışta geri geldi — onay/kilit elle denenmedi.
- **2026-12-14** — Yeni proje `DebugToVS/` eklendi (0a9ae67): Debug klasöründen VS çözümü üreten araç. — `tests/testleri-calistir.ps1` 10/10; SiLite + YeniNesilRadyator 0 hata, kaynaklar aynı adla — formların VS tasarımcısında elle denenmesi.
- **2026-12-11** — Test programı `Database/5.ref` (anomali + OCR + çokgen bakma alanı) depoya eklendi (21e97a9). — veri, kod değişmedi — yok.
- **2026-12-10** — Anomali Bakma Alanı: dikdörtgenin yanında Elips/daire, Çokgen ve Fırça ile seçim; Shift ile kare/daire, Geri Al (Ctrl+Z), sağ tık siler; eski dikdörtgen kayıtları kendiliğinden taşınır (253261e). — derleme 0 hata / 177 uyarı; taşıma, hücre maskesi ve isabet testi test programıyla doğru, pencere resme çizdirildi — gerçek kamerayla denenmedi.

- **2026-12-10** — Anomali: Bakma Alanı (ROI içinde fareyle bakılmayacak alanlar; skor ve eşik dışında, eşik yeniden öğretmeden düşer) + Hassasiyet % (50–300) (75cb86c). — derleme 0 hata; yapay haritayla eşik 0,9 → 0,2, hassasiyet %150 → eşik/1,5; pencereler resme çizdirildi — gerçek kamerayla denenmedi; eski modellerde eşik için yeniden öğretmek gerekir.
- **2026-12-10** — PiCam: ana ekran Trig ekrandaki PiCam'i tetikler; aynı kameraya komutlar sırayla, kısa zaman aşımı, bir kez yeniden deneme, takılı serviste SSH yeniden başlatma; ışık türü/rengi boş adımda da çekim; Desen/DataMatrix Trig arka planda; bağlı olmayan kamera ekranın ortasında Tamam ile kapanan uyarıda (e30bd87, 39dcaa3). — derleme 0 hata / 177 uyarı, program açıldı, uyarı penceresi resme çizdirildi — PiCam'lerle gerçek deneme yok (bu PC 192.168.0.x ağında değil).
- **2026-12-10** — Kamera: Anomali/OCR düğmeleri açıldı; Cam listesinde tüm kameralar (USB + PiCam + Hikrobot) + Trig; açılışta kamera hatası yok, program seçilince o programın bağlı olmayan kamerası Run Info'ya yazılır (eee2139). — derleme 0 hata / 177 uyarı, program açıldı — gerçek kamerayla denenmedi.
- **2026-12-10** — Açık kaynak yapay zekâ: OCR artık PaddleOCR (PP-OCRv4, ONNX), Tesseract yerine; Oku / Tanımla + Beklenen metin (`?`, `*`, `regex:`) (b7d1d44). — derleme 0 hata; test programıyla 5/5 sentetik etiket doğru, 8/8 eşleştirme kuralı — gerçek kamerayla denenmedi.
- **2026-12-10** — Açık kaynak yapay zekâ: PatchCore anomali tespiti (ONNX Runtime 1.20.1, ResNet18); SiLite içinden İyi Parça Ekle + Öğret, ölçümde benzerlik % ve ısı haritası (3647c7c). — derleme 0 hata; test programıyla iyi parça %100, çizik/eksik delik/leke %37-47 (ANOMALİ), mevcut 4 `.ref` açıldı — gerçek kamerayla denenmedi.
- **2026-12-10** — Ekibe katıldı: ekip tablosuna satır, bu kayıt dosyası ve `wip/fatihhselcukk` dalı açıldı. — belge — yok.
