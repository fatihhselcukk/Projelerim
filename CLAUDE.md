# Akim Vision (SiLite) - AI Baslangic Protokolu

Bu dosya, AI ajaninin projeye az token harcayarak girmesi ve calisma stilini
korumasi icin ana protokoldur.

## Oturum Baslangici

### Compact sonrasi

Context icinde onceki oturumdan devam edildigi anlasiliyorsa:

1. Sadece `.ai/memory/SESSION_BRIEF.md` dosyasini oku.
2. Kullaniciya aktif durum, siradaki gorev ve hazir oldugunu bildir.
3. Kullanici istemedikce buyuk hafiza dosyalarini okuma.

### Taze oturum

1. Once `.ai/memory/SESSION_BRIEF.md` dosyasini oku.
2. Yeterli degilse `.ai/RULES.md` icindeki aktif faz/aktif is bolumunu oku.
3. Kod degisikligi yapmadan once sadece gereken dosyalari oku.

## Buyuk Dosya Okuma Kurali

Buyuk dosyalari tam okuma. Sadece su durumlarda ilgili bolumu oku:

- Kullanici acikca mimariyi, proje gecmisini veya dosya yapisini sorarsa.
- Kod degisikligi icin ilgili bolume gercekten ihtiyac varsa.
- Teknik karar verirken onceki karar kaydi gerekiyorsa.

## Yasaklar

- Oturum basinda `PROJECT_MEMORY.md` dosyasini komple okuma.
- Oturum basinda `CHANGELOG_MEMORY.md` dosyasini komple okuma.
- Kullanici net bir gorev verdiyse gereksiz oryantasyon yapma.
- Projeye ozel olmayan buyuk refactor veya stil degisikligi yapma.

## Hafiza Guncelleme Kurali

Her anlamli kod degisikliginden sonra su sirayla guncelle:

1. `.ai/memory/SESSION_BRIEF.md`
   - Aktif durum
   - Siradaki gorevler
   - Son build/test sonucu
   - Son 3 onemli degisiklik
2. `.ai/RULES.md`
   - Tamamlanan gorevi `[ ]` -> `[x]` yap
   - Yeni mikro gorev gerekiyorsa ekle
3. `.ai/memory/CHANGELOG_MEMORY.md`
   - Yeni girisi en uste ekle
   - Tarih, degisen dosyalar, test/build sonucu yaz

`PROJECT_MEMORY.md`, `RULES_ARCHIVE.md` ve `CHANGELOG_ARCHIVE.md` sadece mimari
degisiklik, yeni faz plani veya arsivleme ihtiyaci oldugunda guncellenir.

## Proje Ozeti

- Proje: Akim Vision (SiLite)
- Stack: C# WinForms, .NET Framework 4.8, x64, C# 7.3; OpenCvSharp, Emgu.CV, Matrox MIL, S7.Net (Siemens PLC), Hikrobot MVS SDK, ZXing
- Build: `"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" SiLite_Kaynak\SiLite\SiLite.csproj /p:Configuration=Debug /p:Platform=x64`
- Run: `SiLite_Kaynak\SiLite\bin\x64\Debug\SiLite.exe (yonetici izni gerekir)`
- Ana kaynak dizini: `SiLite_Kaynak/SiLite/` (cozum: `SiLite_Kaynak/SiLite.sln`)
- Test komutu: Otomatik test yok; build + uygulamada elle deneme.
- Kaynak, orijinal SiLite.exe'den (Rivion AI) ILSpy ile geri cikarildi. Ayrinti:
  `SiLite_Kaynak/OKUBENI.txt`, yapilan degisiklikler: `SiLite_Kaynak/DEGISIKLIKLER_2026-12-01.txt`.
- `dotnet build` KULLANMA (resimli .resx uretemiyor); VS 2026 MSBuild kullan.

## Dosya Haritasi

```text
.ai/
  INDEX.md
  RULES.md                    <- mimari kurallar + aktif yol haritasi
  memory/
    SESSION_BRIEF.md          <- oturum girisi; her zaman once bunu oku
    PROJECT_MEMORY.md         <- teknik referans; ihtiyac aninda oku
    CHANGELOG_MEMORY.md       <- son degisiklikler; ihtiyac aninda oku
    CHANGELOG_ARCHIVE.md      <- eski degisiklik arsivi
    RULES_ARCHIVE.md          <- tamamlanan faz detaylari
    DECISIONS.md              <- teknik karar gecmisi
  skills/design/
    DESIGN.tr.md              <- UI tasarim sistemi
    DESIGN.en.md              <- UI design system
```

## UI Degisikligi Yaparken

UI veya gorunum degisikligi yapmadan once `.ai/skills/design/DESIGN.tr.md`
dosyasini oku. Ingilizce calisan ajanlar `DESIGN.en.md` okuyabilir.

## Teknik Karar Gerektiginde

Once `.ai/memory/DECISIONS.md` dosyasini oku. Yeni karar alinirsa ayni dosyaya
tarih, baglam, karar ve sonuc olarak ekle.


