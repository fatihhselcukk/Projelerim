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
2. Soldaki bölümleri doldurun: proje bilgileri, besleme, motorlar, servo eksenleri, 24 V, güvenlik, PLC G/Ç, PLC modülleri ve panel, Ethernet, valf adası, uzak G/Ç, klemensler, kablolar, fiş tabloları, teller, cihazlar, notlar, makine görselleri.
   - Tablolara Excel'den kopyalayıp Ctrl+V ile yapıştırabilirsiniz.
   - Servo eksenleri ve fişlerde üst tablodan satır seçilir, alttaki tabloya o satırın sinyalleri / pinleri yazılır. **Hazır: Delta ASDA-B2** düğmesi Akım projelerindeki CN1 bağlantısını (pin, sinyal, kablo rengi) doldurur.
   - Başlığında **▾** olan alanlar (sigorta değeri / tipi, motor koruma, kontaktör, röle, güvenlik rölesi, PLC, HMI, servo, kablo tipi, cihaz listesi …) katalogdan seçilir: bkz. **Ürün kataloğu**.
3. **Kaydet**: her proje için ayrı bir klasör seçin. Proje `proje.json` olarak kaydedilir, görseller `gorseller` klasörüne kopyalanır.
4. **Önizle**: şemayı tarayıcıda açar.
5. **Oluştur (PDF + Excel)**: çıktıları proje klasöründeki `cikti` alt klasörüne yazar.
   - `<ProjeNo>_Elektrik_Semasi.pdf`
   - `<ProjeNo>_Elektrik_Listeleri.xlsx`
   - `kaynak\` (şema HTML'i ve veri)

Komut satırından üretim (deneme için): `ElektrikProjeOlusturucu.exe --olustur <proje.json>`. Kayıt `cikti\olusturma.log` dosyasına yazılır; çıkış kodu 0 ise başarılıdır.

## Ürün kataloğu

Ürün alanına tıklayınca (ya da F4) alanın altında o alana uyan ürünler alt alta açılır. Örneğin sigorta değerinde C2, C4, C6, C10 … listelenir; her satırda değer, ürün adı, marka, üretici kodu ve stok kodu vardır.

- Yazarak süzülür (ör. `10`, `pnoz`, `5sl6`, stok kodunun başı). Enter seçer, Esc kapatır.
- Seçilen ürün bağlı alanları da doldurur:
  - sigorta → değer (C6), tip (Siemens 5SL6106-7), kutup;
  - motor koruma → tip ve ayar aralığı;
  - servo sürücü → model, marka, güç;
  - cihaz listesi → üretici, tip, sistem kartı (stok kodu), boşsa açıklama.
- Listede olmayan bir değer için arama kutusuna yazıp **Yazdığımı kullan**'a basın ya da hücrede yazmaya başlayın.
- **Tüm katalog** işaretlenirse kategori süzgeci kalkar.

**Ürün kataloğu…** düğmesi kataloğu tablo olarak açar (ekle, sil, düzelt, ara). **Excel / CSV'den al…** malzeme listesini okur:

- Beklenen sütunlar: sipariş / stok kodu, marka, sistem kartı / açıklama. Başlık satırı kendiliğinden bulunur.
- Her kalemin kategorisi (sigorta, kaçak akım, motor koruma, kontaktör, ana şalter, güvenlik rölesi, röle, PLC, PLC modülü, operatör paneli, servo, invertör, güç kaynağı, trafo, buton, acil stop, sensör, kapı switchi, bariyer, ethernet switch, klemens, konnektör, kablo, valf, pano …), değeri (C6, 3,5…5 A, 5,5 kW, 24 V 5 A …), üretici kodu ve markası açıklamadan çıkarılır.
- Siemens 5SL / 5SV / 3RV / 3RT / 3LD, Delta, Omron S8VK ve Finder kodlarından değerler kod üzerinden de okunur.
- Elektrik ürünü olmayan kalemler (matkap, kalem, rekor …) alınmaz.

Kendi kataloğunuz programın yanına `katalog.json` olarak yazılır ve **depoya girmez** (şirket stok kodları içerir). O dosya yoksa depodaki genel katalog (`uygulama\sablonlar\katalog.json`, stok kodsuz) kullanılır.

Komut satırından: `ElektrikProjeOlusturucu.exe --katalog-al <liste.xlsx> [--ekle]`. Özet ve sınıflandırılamayan kalemler `katalog_al.log` dosyasına yazılır.

## Neler otomatik hesaplanır

- **Sayfa planı:** sayfa sayısı ve sırası veriden çıkar. Örneğin 16'dan fazla giriş varsa ek sayfa açılır.
- **Çapraz referanslar:** `/sayfa.sütun` biçiminde yazılır.
- **Sayfa sütunları:** cihaz, kablo, klemens ve tel listelerinde "Sayfa" boş bırakılırsa otomatik dolar.
- **Klemensler:** 24 V (`-X2`) ve PLC G/Ç (`-X3`) klemensleri otomatik oluşur.
- **Tel listesi:** PLC G/Ç telleri tel listesine otomatik eklenir.
- **Görseller:** her makine görseli ayrı bir şema sayfası olur.
- **Bobin ve PLC referansları:** motor kontaktörünün bobini ve servo CN1 sinyallerinin PLC adresleri ilgili G/Ç sayfasına `/sayfa.sütun` ile bağlanır.
- **Fiş tabloları:** kablo rengi boşsa pin numarasına göre Akım damar sırası, G/Ç adı boşsa G/Ç adresinin açıklaması yazılır.

## Sayfa türleri

Akım Metal'in 2017–2020 EPLAN projelerinde (91 şema, 1883 sayfa) en sık geçen sayfa türleri şablona eklendi:

| Sayfa | Ne zaman çıkar |
|---|---|
| Donanım (PLC, genişleme modülleri, HMI) | PLC modülleri veya HMI girilince |
| Ana besleme (1~ / 3~) | her zaman |
| Motor güç devreleri (koruma şalteri, kontaktör, ileri-geri, sürücü, yol verici) | Motorlar doluysa; sayfa başına 4 motor |
| Servo sürücü (eksen başına) | Servo eksenleri doluysa |
| 24 VDC, güvenlik, PLC G/Ç, valf adası, uzak G/Ç, Ethernet | ilgili bölüm doluysa |
| Fiş bağlantı tablosu (ör. YW1 24'lü) | Fiş / soket tabloları doluysa |
| Kablo renk tablosu (IEC 60757) | İşaretler ve renkler'de işaretliyse |
| Klemens planı, kablo, cihaz ve tel listeleri | her zaman |

Excel'e ayrıca **Motorlar**, **Servo sinyalleri** ve **Fiş bağlantıları** sayfaları yazılır (doluysa).

## Nasıl çalışır

- `uygulama\sablonlar\sema.html` genel şema şablonudur (HTML/SVG, A3). Program `/*DATA*/null` yerine proje verisini koyar.
- Edge (headless) önce sayfayı açıp hesaplanan listeleri okur (`<script id="listeler">`), sonra PDF basar.
- Listeler Excel'e COM ile yazılır. Excel yoksa CSV yazılır.

## Sınırlar (1. aşama)

- **Güvenlik:** yalnız doğrulanmış devreler çizilir.
  - Pilz PNOZ X2.8P tek kanal acil stop
  - Bariyer OSSD1/OSSD2
  - Seri kapı switchleri → PLC girişi
- **Servo:** hazır CN1 listesi yalnız Delta ASDA-B2 için var; diğer sürücülerde (ör. RS Automation CSD5) sinyaller elle girilir.
- **Henüz yok:** pano yerleşimi (pano görünüşü), pano görseli ve montaj plakası / kapak DXF'leri (2. aşama).

## Klasörler

| Klasör | İçerik |
|---|---|
| `uygulama\` | Kaynak kod (C# WinForms, .NET 10) |
| `uygulama\sablonlar\sema.html` | Genel şema şablonu |
| `uygulama\sablonlar\bos_proje.json` | **Yeni** projenin başlangıç değerleri |
| `uygulama\sablonlar\katalog.json` | Genel ürün kataloğu (kendi listeniz alınınca programın yanındaki `katalog.json` kullanılır) |
| `uygulama\sablonlar\logo.js` | Antet logosu |
