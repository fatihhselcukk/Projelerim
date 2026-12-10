# SESSION_BRIEF - Son guncelleme: 2026-12-10

> Bu dosya AI protokolunun birincil giris noktasidir.
> Her anlamli kod degisikliginden sonra guncellenir. 40 satiri gecirme.

## Aktif Durum

**Faz 0 - Proje temeli**

SiLite (Akim Vision) kaynagi git'e alindi, AI hafiza sistemi kuruldu.
Kod: `SiLite_Kaynak/SiLite/`. Gecmis degisiklikler: `SiLite_Kaynak/DEGISIKLIKLER_2026-12-01.txt`.

## Siradaki Gorevler

- [ ] PiCam duzeltmesi (e30bd87, 39dcaa3) gercek PiCam ile denenecek: ana ekran Trig, Desen/DataMatrix Trig, olcum, kablo cekince ortadaki uyari. Bu PC'nin Ethernet'i 192.168.1.55; PiCam'ler 192.168.0.102-110 (VMware VMnet8 de 192.168.0.92) - once ag ayari.
- [ ] Yapay zeka (wip/fatihhselcukk): nesne sayma araci (ornekle ogret; yeni FeatureType, buyuk formlara dokunur). Anomali + OCR gercek kamerayla denenecek (USB, PiCam, Hikrobot; Trig).
- [ ] Program secilince kamera denetimi (ReferenceCameraCheck) gercek kablo cek-tak ile denenecek. Blob/Model/SaveImage Cam listeleri hala yalniz USB.
- [ ] "dogrulama" PLC sinyali icin gecerli adres (ProfinetDatabase.dtb).
- [ ] PLC'de olmayan 7 sinyal: tanimla ya da SiLite'ta kapat.
- [ ] Ekranda dene: satir dizilimi, HikCam150, Data Matrix Define, dogrulama akisi, LED renkleri.
- [x] Acilista ~20 sn PLC beklemesi giderildi (v0.4.0, arka plan baglanti). PLC bagliyken dene.
- [ ] Milgor'dan alinacak eklentiler belirlenecek (`git remote` adi `milgor`, salt okunur).
- [ ] Uretimde KAYNAK (USER nesnesi) olcumden olcume artiyor mu izle; artiyorsa sizintiyi bul.
- [x] Yeni Referans ekraninda soluk (pasif) dugmeler ekranda goruldu.
- [ ] Pencere surukleme (sol ust panel / bos zemin) elle denenecek.

## Son Build/Test

2026-12-10 wip/fatihhselcukk (253261e, bakma alani elips/cokgen/firca): MSBuild 0 hata / 177 uyari; tasima + hucre maskesi + HitTest scratch render.exe ile dogru, pencere 3 aracla cizdirildi.
2026-12-10 wip/fatihhselcukk (75cb86c, anomali bakma alani + hassasiyet): MSBuild 0 hata / 177 uyari; maske/esik/hassasiyet yapay haritayla (scratch render.exe) dogru; AnomalyMaskForm ve FormAnomalyProperty DrawToBitmap ile kontrol edildi.
2026-12-10 wip/fatihhselcukk (e30bd87, 39dcaa3, PiCam + kamera uyarisi): MSBuild 0 hata / 177 uyari, program acildi; uyari penceresi DrawToBitmap ile kontrol edildi; PiCam'e bu PC'den ulasilamiyor (3 sn zaman asimi).
2026-12-10 wip/fatihhselcukk (eee2139, kamera): MSBuild 0 hata / 177 uyari, program acildi; kamera bagli degildi.
2026-12-10 wip/fatihhselcukk: MSBuild 0 hata / 177 uyari. Kamerasiz test programi (scratch, SiLite.exe'yi yukler): PatchCore iyi %100, hatali %37-47; PaddleOCR 5/5 etiket; 4 .ref acildi. Gercek kamera denenmedi.
2026-12-02 v0.2.0: MSBuild 0 hata / 178 uyari (bu PC'de MSBuild `D:\Program Files\Microsoft Visual Studio\18\Community\...`).
Program acildi, yeni acilis ekrani gercek acilista goruldu.

## Son Degisiklikler

- 2026-12-10 - (wip/fatihhselcukk) Bakma alani: Dikdortgen/Elips/Cokgen/Firca (AnomalyIgnoreShape.cs, ignoreShapes; eski ignoreAreas yuklenince tasinir), Geri Al.
- 2026-12-10 - (wip/fatihhselcukk) Anomali: Bakma Alani (AnomalyMaskForm; ignoreAreas oransal, 32x32 hucre maskesi, esik looMaps'ten yeniden) + Hassasiyet % (esik * 100 / hassasiyet).
- 2026-12-10 - (wip/fatihhselcukk) PiCam: Trig ekrandaki PiCam'e gider; komutlar kamera basina sirayla, kisa zaman asimi, yeniden deneme, takilan serviste SSH restart; bos isik turu/renginde de cekim; bagli olmayan kamera ekranin ortasinda Tamam ile kapanan uyarida (CameraAlert.cs).
- 2026-12-10 - (wip/fatihhselcukk) Kamera: Anomali/OCR dugmeleri acik; Cam listesinde USB+PiCam+Hikrobot + Trig (CameraSource.cs); acilista kamera hatasi yok, program secilince bagli olmayan kamera "[Program: X]" ile Run Info'ya.
- 2026-12-10 - (wip/fatihhselcukk) Acik kaynak yapay zeka: AiEngine (ONNX Runtime 1.20.1), PatchCore anomali (SiLite icinden ogretme), PaddleOCR (Tesseract yerine). Modeller bin\x64\Debug\Models\ai, uretim tools\ai\export_models.py.
- 2026-12-09 - v0.10.2 USB kamera kopup takilinca Trig'de otomatik yeniden baglanma (Camera.Reconnect). Gercek kablo cek-tak denemesi kaldi.
- 2026-12-09 - v0.10.1 kucuk duzeltmeler 5-1, 7-3, 1-4, 1-2, 4-4, 2-2.
- 2026-12-05 - v0.10.0 Desen Esleme USB kamera; Yeni Referans dashboard stili. SIRADAKI: Desen Esleme USB elle dene; arayuz grup 5 (pano); 3-6 kenar bulma MIL/OpenCV karari.
- 2026-12-05 - v0.9.0 Yeni Referans USB kamera goruntusu; Execute gizli (3-6 kenar bulma araci bekliyor).
- 2026-12-05 - v0.8.1 ROI Ekle Tanima'da da, Sonuc Ekle, Komut Ekle.
- 2026-12-05 - v0.8.0 Yeni Referans araclari 5 sekmede (Geometri, Tanima, 3D/Lazer, Akis/Cikti, Araclar).
- 2026-12-04 - v0.7.6 Kamera acilista Gain 0 dB, otomatik gain kapali.
- 2026-12-04 - Inceleme raporu docs/INCELEME_2026-12-04.md (34 bulgu); is listesi panoda. Ilk karar: MIL (4-1).
- 2026-12-04 - v0.7.5 Sensor ayarlari Cam1 + Device Properties, Auto Exposure kapali.
- 2026-12-04 - v0.7.4 HDR Fusion Coverage 50 -> 0.5.
- 2026-12-04 - v0.7.3 HDR kare karismasi/cokme giderildi, varsayilan 5 poz 0.0025-0.04 s, sure Run Info'da.
- 2026-12-04 - v0.7.2 HDR Trig MIL yoksa OpenCV Mertens; acilista Live kapali; Live acikken Trig pasif.
- 2026-12-04 - v0.7.1 USB kamera Trig/Live duzeltildi.
- 2026-12-03 - v0.6.0 Shift_Z satiri (zValue).
- 2026-12-03 - v0.5.5 referans kopyalama simgesi (Save As), secim yokken soluk.
- 2026-12-02 - v0.5.4 anahtar kutulari kaldirildi; kucuk kutularda yuvarlatma yok.
- 2026-12-02 - v0.5.3 yuvarlak koseler (Rounded.cs, 8/6/4 px).
- 2026-12-02 - v0.5.2 ana ekran: sonuc cubugu, sekmeler, referans detaylari.
- 2026-12-02 - v0.5.1 durum paneli: kart + nokta + durum yazisi (Bagli/Aktif/Hazir).
- 2026-12-02 - v0.5.0 sayac cubugu 999999 + ayni font, durum paneli Haberlesme, exe bilgileri Akim Vision.
- 2026-12-02 - v0.4.0 grafit-mavi tema (tema.txt ile secilebilir), PLC arka planda, Akim simgesi.
- 2026-12-02 - v0.3.0 sol ust marka + CPU/GPU/RAM/KAYNAK, sayac sifirlama, pasif dugmeler soluk.
- 2026-12-02 - v0.2.0 AKM Vision tarzi acilis ekrani, yukleme adimlari cubukta.
- 2026-12-02 - Git deposu, AI hafiza, ORTAK_CALISMA panosu.
- 2026-12-02 - GSV -> Akim Vision marka, Theme.cs, ilerleme penceresi fix, Profinet adresleri.
- 2026-12-01 - Dogrulama akisi, Data Matrix yedek okuyucu, Hikrobot destegi.

## Kisa Notlar

- bin/obj de git'te (calisma dosyalariyla birlikte); klonlayan dogrudan bin\x64\Debug\SiLite.exe calistirabilir.
- Ekip panosu: `ORTAK_CALISMA.md` (oturum basinda oku).
- `dotnet build` kullanma; VS 2026 MSBuild kullan.
