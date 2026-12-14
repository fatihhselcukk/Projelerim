# Elektrik Proje Oluşturucu

Proje bilgileri girilince EPLAN üslubunda elektrik şeması (A3 PDF) ve Excel listelerini otomatik üretir.

Gerekenler: .NET 10 masaüstü çalışma ortamı, Microsoft Edge (PDF için) ve Microsoft Excel (listeler için; yoksa CSV yazılır).

## Derleme

```
dotnet publish uygulama\ElektrikProjeOlusturucu.csproj -c Release -o Program
```

Program: `Program\ElektrikProjeOlusturucu.exe`.

Örnek proje müşteri verisi içerdiği için depoda yoktur. Varsa derlemede programın yanına `ornek\` olarak kopyalanır ve **Örnek projeyi aç** onu açar. Örnek iki yerden alınır:

- depodaki `ornek_proje\` klasörü (`.gitignore` ile git'e girmez);
- ya da derlemede verilen klasör: `-p:OrnekProje=<klasör>`.

## Kullanım

1. **Yeni**'ye basın ya da **Örnek projeyi aç** ile başlayın.
2. Soldaki bölümleri doldurun: proje bilgileri, besleme, 24 V, güvenlik, PLC G/Ç, Ethernet, valf adası, uzak G/Ç, klemensler, kablolar, teller, cihazlar, notlar, makine görselleri.
   - Tablolara Excel'den kopyalayıp Ctrl+V ile yapıştırabilirsiniz.
3. **Kaydet**: her proje için ayrı bir klasör seçin. Proje `proje.json` olarak kaydedilir, görseller `gorseller` klasörüne kopyalanır.
4. **Önizle**: şemayı tarayıcıda açar.
5. **Oluştur (PDF + Excel)**: çıktıları proje klasöründeki `cikti` alt klasörüne yazar.
   - `<ProjeNo>_Elektrik_Semasi.pdf`
   - `<ProjeNo>_Elektrik_Listeleri.xlsx`
   - `kaynak\` (şema HTML'i ve veri)

Komut satırından üretim (deneme için): `ElektrikProjeOlusturucu.exe --olustur <proje.json>`. Kayıt `cikti\olusturma.log` dosyasına yazılır; çıkış kodu 0 ise başarılıdır.

## Neler otomatik hesaplanır

- **Sayfa planı:** sayfa sayısı ve sırası veriden çıkar. Örneğin 16'dan fazla giriş varsa ek sayfa açılır.
- **Çapraz referanslar:** `/sayfa.sütun` biçiminde yazılır.
- **Sayfa sütunları:** cihaz, kablo, klemens ve tel listelerinde "Sayfa" boş bırakılırsa otomatik dolar.
- **Klemensler:** 24 V (`-X2`) ve PLC G/Ç (`-X3`) klemensleri otomatik oluşur.
- **Tel listesi:** PLC G/Ç telleri tel listesine otomatik eklenir.
- **Görseller:** her makine görseli ayrı bir şema sayfası olur.

## Nasıl çalışır

- `uygulama\sablonlar\sema.html` genel şema şablonudur (HTML/SVG, A3). Program `/*DATA*/null` yerine proje verisini koyar.
- Edge (headless) önce sayfayı açıp hesaplanan listeleri okur (`<script id="listeler">`), sonra PDF basar.
- Listeler Excel'e COM ile yazılır. Excel yoksa CSV yazılır.

## Sınırlar (1. aşama)

- **Güvenlik:** yalnız doğrulanmış devreler çizilir.
  - Pilz PNOZ X2.8P tek kanal acil stop
  - Bariyer OSSD1/OSSD2
  - Seri kapı switchleri → PLC girişi
- **Henüz yok:** pano yerleşimi, pano görseli ve montaj plakası / kapak DXF'leri (2. aşama).

## Klasörler

| Klasör | İçerik |
|---|---|
| `uygulama\` | Kaynak kod (C# WinForms, .NET 10) |
| `uygulama\sablonlar\sema.html` | Genel şema şablonu |
| `uygulama\sablonlar\bos_proje.json` | **Yeni** projenin başlangıç değerleri |
| `uygulama\sablonlar\logo.js` | Antet logosu |
