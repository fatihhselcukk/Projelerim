# Kullanıcı: omeryilmaz92 (Ömer)

| Alan | Değer |
|---|---|
| GitHub hesabı | `omeryilmaz92` — depo sahibi; depo 2026-12-09'dan beri `AKIMMETAL/Akim_Vision_Kamera_Program-` organizasyonunda |
| Git yazar adı (commit) | `omeryilmaz92` |
| Çalıştığı dal | `main` |
| Rol / sorumluluk alanı | Genel geliştirme, kamera/PLC entegrasyonu |

Commit geçmişini görmek için (repo kökünden): `git log --all --author=omeryilmaz92 --format="%ad %h %s" --date=short`

## Güncellemeler

En yeni en üstte. Her satır: tarih — ne yapıldı — doğrulama/kanıt — açık kalan.

- **2026-12-09** — Depo `AKIMMETAL` organizasyonuna taşındı; üyelerin varsayılan yetkisi Write; fatihhselcukk ve Mfyildiz98'e organizasyon daveti gitti. — `git fetch` yeni adresle çalıştı — davetlerin kabulü, Owner olacak kişiler.
- **2026-12-09** — v0.10.2 USB kamera kopup takılınca Trig'de otomatik yeniden bağlanma (153a89b). — kamera Windows'tan kapat/aç sonrası Trig çalıştı — gerçek kablo çek-tak denemesi.
- **2026-12-09** — v0.10.1 küçük düzeltmeler 5-1, 7-3, 1-4, 1-2, 4-4, 2-2 (60ec0ab). — 7-3, 1-2, 5-1 canlı denendi — yok.
- **2026-12-05** — v0.10.0 Desen Eşleme USB kamera; Yeni Referans dashboard stili, 2 sıra araç alanı (5c1cad0). — derleme geçti — Desen Eşleme USB elle denenecek; görüntü kutusu eni (sol panel) bekliyor.
- **2026-12-05** — v0.9.0 Yeni Referans USB kamera görüntüsü, İmajı Kaydet USB, Execute gizli; 3-6 kenar bulma listede (0bf8378). — görüntü ekranda görüldü — ROI gerçek fareyle denenecek.
- **2026-12-05** — v0.8.1 ROI Ekle Tanıma'da da; Sonuç Ekle (Tanıma); Komut Ekle (Akış / Çıktı) (10e78cb). — ROI kopyası ekranda denendi — yok.
- **2026-12-05** — v0.8.0 Yeni Referans araçları 5 sekmede, simge altında adlar (b3a6091). — derleme geçti, sekmeler ekranda görüldü — araçların tek tek denenmesi.
- **2026-12-04** — Config.cfg güncel çalışma ayarlarıyla gönderildi (7b40afb). — değerler doğrulandı — yok.
- **2026-12-04** — v0.7.6 Kamera açılışta Gain 0 dB, otomatik gain kapalı (a44b8b1). — derleme geçti, program açıldı — yok.

- **2026-12-04** — Baştan sona inceleme + canlı deneme: 34 bulgu (`docs/INCELEME_2026-12-04.md`), pano "Yapılabilecek işler". — canlı UI testi + kod okuma — PLC bağlı ve kamera takılı uzun test yapılmadı.
- **2026-12-04** — v0.7.5: Sensör ayarlarında Cam1 bilgileri + Device Properties (TIS ayar penceresi), Auto Exposure kapatıldı. — otomatik UI testi — yok.
- **2026-12-04** — v0.7.4: HDR Fusion Coverage 50 → 0.5 (0–1 oran). — Config.cfg okundu — yok.
- **2026-12-04** — v0.7.3: HDR kare karışması (1 kare pozlama gecikmesi + paralel Trig) giderildi, varsayılan 5 poz 0.0025–0.04 s, süre Run Info'da, getImage çökme yarışı giderildi. — gerçek kamera, stres testi — yok.
- **2026-12-04** — v0.7.2: HDR Trig MIL yoksa OpenCV ile birleştiriyor; açılışta Live kapalı; Live açıkken Trig pasif. — gerçek kamera, otomatik tıklama testi — MIL'li makinede denenmedi.
- **2026-12-04** — v0.7.1: USB kamera Trig/Live düzeltildi (canlıdayken tetik modu yazılamıyordu). — gerçek kamera, otomatik tıklama testi — yok.

- **2026-12-04** — v0.7.0: USB kamera (TIS) açılışta başlatılıyor; Cam1 (DMM 37UX178-ML) bağlandı. — gerçek kamera, 25 FPS canlı görüntü — ölçüm/kalibrasyonla henüz denenmedi.

- **2026-12-03** — v0.6.0: Shift_Z satırı eklendi (zValue / tZ). — build 0 hata, ekran görüntüsü — ölçümde Z değeri görülmedi.

- **2026-12-03** — v0.5.5: Save As -> kaydet simgesi, simge sırasına taşındı; Kaydet/Düzenle/Sil seçim yokken soluk. — build 0 hata, ekran görüntüsü — yok.

- **2026-12-02** — v0.5.4: anahtarların çevresindeki kutu kaldırıldı; foto + listeler keskin. — build 0 hata, ekran görüntüsü — yok.

- **2026-12-02** — v0.5.3: tüm paneller/düğmeler yuvarlak köşe (Rounded.cs; 8/6/4 px). — build 0 hata, ekran görüntüsü — ComboBox kenarı köşeli.

- **2026-12-02** — v0.5.2: ana ekran sonuç çubuğu, sekmeler, referans detayları düzenlendi. — build 0 hata, ekran görüntüsü — GO/NO GO renkleri gerçek ölçümde görülmedi.

- **2026-12-02** — v0.5.1: durum paneli kart + nokta + durum yazısı olarak yeniden çizildi. — build 0 hata, ekran görüntüsü — PLC bağlıyken Bağlı/Aktif görünümü denenmedi.

- **2026-12-02** — v0.5.0: sayaç çubuğu yazı tipleri eşit + 999999; durum paneli Haberleşme/Cihaz Hazır, Home Yap gizli; exe bilgileri Akım Vision. — build 0 hata, ekran görüntüsü — exe adı/namespace bilerek SiLite (Config.cfg uyumu).

- **2026-12-02** — v0.4.0: grafit-mavi tema (seçildi), PLC arka planda (açılış ~1-3 sn), Akım uygulama simgesi, açılış köşeleri yumuşak. — build 0 hata, ekran görüntüleri — PLC bağlıyken denenmedi.

- **2026-12-02** — v0.3.3: sürüm sağ üstte, başlık ortalı, sıfırlama simgesi düzeldi, pencere sürüklenebilir. — build 0 hata, ekran görüntüsü — sürükleme elle denenecek.

- **2026-12-02** — v0.3.2: sol üst panel alt yazısı açılış ekranıyla aynı yapıldı. — build 0 hata, ekran görüntüsü — yok.

- **2026-12-02** — v0.3.1: alt çubuk eski CPU/RAM göstergeleri kaldırıldı, Run Info genişledi. — build 0 hata, ekran görüntüsü — yok.

- **2026-12-02** — v0.3.0: sol üst marka + CPU/GPU/RAM/KAYNAK göstergesi, sayaç sıfırlama düğmesi, pasif araç düğmeleri soluk, yeni açılış logosu. — build 0 hata, ekran görüntüsü — soluk düğmeler ekranda denenmedi; kaynak sızıntısı üretimde izlenecek.

- **2026-12-02** — v0.2.0: AKM Vision tarzı yeni açılış ekranı ("Akım Vision"), yükleme adımları çubukta görünür; Milgor `milgor` remote'u bağlandı. — build 0 hata, gerçek açılış ekran görüntüsü — açılışta ~20 sn PLC bağlantı beklemesi.

- **2026-12-02** — Kural netleştirildi: çalışmak için onay yok (tek şart Güncellemeler kaydı); kuralları yalnız depo sahibi değiştirir. Derleme 0 hata / 178 uyarı, program açıldı. — derleme — açılışta sürecin kapanma sebebi bilinmiyor.

- **2026-12-02** — Derleme çıktısı (`bin/`, `obj/`) depoya eklendi; ekip panosu `ORTAK_CALISMA.md` açıldı (Milgor kuralları uyarlandı), `CLAUDE.md`, `.ai/RULES.md`, `.ai/INDEX.md` bağlandı. — belge — yok.
- **2026-12-02** — Depo açıldı: SiLite kaynak kodu + AI hafıza sistemi (`b2b9f5a`). — belge — yok.
