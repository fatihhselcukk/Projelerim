# SESSION_BRIEF - Son guncelleme: 2026-12-02

> Bu dosya AI protokolunun birincil giris noktasidir.
> Her anlamli kod degisikliginden sonra guncellenir. 40 satiri gecirme.

## Aktif Durum

**Faz 0 - Proje temeli**

SiLite (Akim Vision) kaynagi git'e alindi, AI hafiza sistemi kuruldu.
Kod: `SiLite_Kaynak/SiLite/`. Gecmis degisiklikler: `SiLite_Kaynak/DEGISIKLIKLER_2026-12-01.txt`.

## Siradaki Gorevler

- [ ] "dogrulama" PLC sinyali icin gecerli adres (ProfinetDatabase.dtb).
- [ ] PLC'de olmayan 7 sinyal: tanimla ya da SiLite'ta kapat.
- [ ] Ekranda dene: satir dizilimi, HikCam150, Data Matrix Define, dogrulama akisi, LED renkleri.
- [ ] Build komutunu bu bilgisayarda dogrula.

## Son Build/Test

2026-12-02 onceki oturumda build basarili (DEGISIKLIKLER dosyasina gore). Bu oturumda calistirilmadi.

## Son Degisiklikler

- 2026-12-02 - Git deposu olusturuldu, AI hafiza iskeleti kuruldu.
- 2026-12-02 - GSV -> Akim Vision marka, Theme.cs, ilerleme penceresi fix, Profinet adresleri.
- 2026-12-01 - Dogrulama akisi, Data Matrix yedek okuyucu, Hikrobot destegi.

## Kisa Notlar

- bin/obj de git'te (calisma dosyalariyla birlikte); klonlayan dogrudan bin\x64\Debug\SiLite.exe calistirabilir.
- Ekip panosu: `ORTAK_CALISMA.md` (oturum basinda oku).
- `dotnet build` kullanma; VS 2026 MSBuild kullan.
