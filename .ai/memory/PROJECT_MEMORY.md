# Akim Vision (SiLite) - Teknik Hafiza

Bu dosya proje hakkinda kalici teknik referanstir. Oturum basinda komple
okunmaz; sadece ihtiyac aninda ilgili bolumu okunur.

## Proje Ozeti

- Proje: Akim Vision (SiLite - Smart Inspect Lite), Akim Metal icin kamerali olcum/kontrol programi
- Koken: Rivion AI'in SiLite.exe v0.1.1.0 (Release) dosyasindan ILSpy 11.2 ile geri cikarildi.
  Yorum satiri yok, yerel degisken adlari ILSpy adlari (num, text, flag...).
- Stack: C# WinForms, .NET Framework 4.8, x64, C# 7.3; OpenCvSharp, Emgu.CV, Matrox MIL, S7.Net (Siemens PLC), Hikrobot MVS SDK, ZXing
- Ana kaynak dizini: `SiLite_Kaynak/SiLite/`
- Build: `"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" SiLite_Kaynak\SiLite\SiLite.csproj /p:Configuration=Debug /p:Platform=x64`
  (`dotnet build` resimli .resx uretemez; eski Framework MSBuild C# 7.3 desteklemez)
- Run: `SiLite_Kaynak\SiLite\bin\x64\Debug\SiLite.exe` (requireAdministrator, yalniz 64 bit)
- Test: otomatik test yok

## Dizin Haritasi

```text
SiLite_Kaynak/
  SiLite.sln
  OKUBENI.txt                    <- geri cikarma notlari
  DEGISIKLIKLER_2026-12-01.txt   <- 01-02.12.2026 degisiklikleri + acik konular
  _yedekler_2026-12-01/          <- degisiklik oncesi yedekler (1_..10_)
  SiLite/
    *.cs, *.Designer.cs, *.resx  <- tum kod (duz yapi)
    lib/                         <- referans DLL'ler
    Resources/                   <- resimler
    Properties/
    bin/x64/Debug/               <- cikti + calisma dosyalari (git'te)
```

## Calisma Zamani Dosyalari (exe yaninda, bin\x64\Debug, git'te)

Config.cfg, Devices.dev (cihaz listesi), ProfinetDatabase.dtb (PLC sinyal tablosu),
Calib/, Database/ (pattern resimleri), Models/, License/, yerel DLL'ler
(OpenCvSharpExtern, onnxruntime, EposCmd64, cvextern...).

## Onemli Moduller

| Modul | Gorev | Not |
|-------|-------|-----|
| Form1.cs | Ana pencere | Dogrulama gostergesi, PLC'ye dogrulama biti yazma |
| StartMeasurement.cs | Olcum akisi | ActivateVerification, HideProgressOverlay |
| NewReferenceForm.cs | Program (referans) adimlari | PlaceStepAtEnd |
| PiCamera.cs / HikCamera.cs | Kameralar | HikCamera PiCamera'dan turer |
| DataMatrix.cs / DataMatrixGridDecoder.cs | DM okuma | WeChat -> GridDecoder -> ZXing |
| Theme.cs | Akim Metal renk temasi | Calisma aninda renk cevirir |
| funcs.cs | SQL vb. yardimcilar | GSV adli SQL nesneleri |
| Scanner3D.cs | 3D tarayici (SSH) | |

## Entegrasyonlar

| Entegrasyon | Durum | Not |
|-------------|-------|-----|
| Siemens S7-1200 PLC (192.168.0.1, 0/1) | Calisiyor | S7.Net 0.4.0; DB100 2 bayt; DB103/DB104 yok |
| PiCam (Raspberry Pi 5, 192.168.0.107) | Calisiyor | LED icin ws2812-pio koprusu |
| Hikrobot MV-CS060-10GM (192.168.0.150) | Kod hazir, arayuzden denenmedi | MVS 5.1.1 kurulu olmali |
| SQL (OlcuKontrolGSVView vb.) | Mevcut | Adlar karsi tarafta |

## Riskli Alanlar

- Release'ten geri cikarildi: form tasarimcisi VS'de acilisi denenmedi.
- PLC'de olmayan adresler "OKUMA HATASI" uretir.
- MVS programi acikken SiLite Hikrobot kameraya baglanamaz.
- Hikrobot GigE filtre surucusu Ethernet kartini kilitleyebilir (kart kapat/ac).
