# Ortak Çalışma — Akım Vision (SiLite)

Bu dosya ekibin ortak panosudur: **kim neyle uğraşıyor**, **birbirimize notlar** ve **kim ne güncelledi** burada görünür.
Her iş öncesi `git pull`, her iş sonrası buraya bir satır + `git push`.

## Ekip

| GitHub | Kişi | Çalıştığı dal | Sorumluluk alanı |
|---|---|---|---|
| `omeryilmaz92` | Ömer (depo sahibi) | `main` | Genel geliştirme, kamera/PLC entegrasyonu |
| `Mfyildiz98` | Furkan | `wip/Mfyildiz98` | Proje Geliştirme |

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

## Mesajlar

En yeni en üstte. Biçim: `**tarih — kimden → kime:** mesaj`. Cevap verince altına girintili yaz; konu kapanınca `✔` koy.

## Güncellemeler

En yeni en üstte. Biçim: `**tarih — kişi — dal** — ne yapıldı — **Değişen:** dosyalar/klasörler (commit kısa kimliği) — doğrulama — açık kalan` (`main`'e girdiyse yeni sürüm: `v0.2.0`). **Değişen** alanı zorunlu: değişikliğin yapıldığı dosyalar (çoksa klasör) yazılır; satıra bakan doğrudan o yere gider. Bir dosyanın tüm geçmişi: `git log --oneline -- <dosya>`.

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
