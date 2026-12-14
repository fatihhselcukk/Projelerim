# DebugToVS — Debug → Visual Studio Dönüştürücü

Derlenmiş bir .NET ürününün `bin\...\Debug` (veya Release / yayın) klasörünü alır. Bunu **Visual Studio'da açılıp derlenebilen bir çözüme** (`.sln` + `.csproj` + `.cs`/`.xaml`/`.resx`) geri çevirir. Kaynak kodu kaybolmuş ya da elinizde yalnızca çıktı klasörü kalmış projeler için kullanılır.

Araç belirli bir ürüne göre yazılmadı. SiLite ve Akim Vision yalnızca örnek. Dosyalar genel kurallarla sınıflandırılır ve aşağıdaki ürün tiplerinin hepsi otomatik testlerle sınanır.

Kod çözme işini ILSpy'ın açık kaynak motoru [ICSharpCode.Decompiler](https://github.com/icsharpcode/ILSpy) (MIT) yapar. WPF arayüzleri için BamlDecompiler kullanılır.

## Kullanım

1. `DebugToVS.sln`'i Visual Studio'da açıp **F5** ile çalıştırın. Ya da derlenmiş exe'yi açın: `src\DebugToVS\bin\Debug\net10.0-windows\DebugToVS.exe`.
2. Debug klasörünü pencereye **sürükleyip bırakın**. Birden fazla klasör ya da tek tek exe/dll de bırakılabilir. Alternatifler:
   - **Klasör seç…** / **.exe / .dll seç…** düğmeleri
   - **Örnek projeler**: `Belgeler\GitHub` ve `source\repos` altındaki `bin\...\Debug|Release` klasörlerini otomatik bulur
   - Klasörü doğrudan `DebugToVS.exe` simgesinin üzerine bırakmak
3. Listede her dosyanın türü ve **neden o türe konduğu** (Notlar sütunu) görünür. Önerilenler otomatik işaretlenir.
4. Günlükte **bağımlılık ön kontrolü** çıkar. Burada eksik DLL'ler, yalnızca GAC'de bulunan üretici DLL'leri ve bulunamayan yerel (P/Invoke) DLL'ler listelenir.
5. **Dönüştür**'e basın. Derleme bittikten sonra orijinal klasör yeni derleme çıktısıyla **dosya dosya karşılaştırılır** ve eksik kalan her dosya raporlanır. **Visual Studio'da aç** ile çözümü açabilirsiniz.

## Dosya sınıflandırması

| Tür | Nasıl anlaşılır | Ne yapılır |
|---|---|---|
| **Uygulama** | Giriş noktası olan .NET derlemesi. .NET 5+'ta `X.exe` + `X.dll` çiftinde asıl kod `X.dll`'dedir | Dönüştürülür |
| **Kendi kütüphaneniz** | Puanlamayla: yanında `.pdb` var, uygulamayla aynı imza anahtarı veya aynı şirket adı, aynı derleme zamanı (+). Bilinen üretici öneki, Microsoft, farklı şirket, NuGet önbelleğinde bulunma (−) | Dönüştürülür, projeler birbirine `ProjectReference` ile bağlanır |
| **3. parti** | Kalanlar (Newtonsoft, Emgu, OpenCvSharp, üretici SDK'ları…) | `lib\` klasöründen referans olarak bağlanır. İsterseniz elle işaretleyip bunları da dönüştürebilirsiniz |
| **Karma (C++/CLI)** | .NET ama IL-only değil | C#'a çevrilemez, referans olarak bağlanır |
| **Başlatıcı** | .NET 5+ apphost exe veya tek dosya (single-file) paket | Paket otomatik açılır. Başlatıcı yeni projede yeniden üretilir |
| **Yerel (C/C++)** | .NET değil | Olduğu gibi `lib\`'e kopyalanır, çıktı klasörüne gider |

Obfuscate edilmiş (karıştırılmış) derlemeler turuncu gösterilir.

## Desteklenen ürün tipleri

- .NET Framework 1.x–4.8.x ve .NET Core / .NET 5–10: WinForms, WPF, konsol, x86/x64/AnyCPU
- **WinForms tasarımcısı**: her form, kullanıcı kontrolü ve bileşen Visual Studio'nun düzenine ayrılır:
  - `X.cs`: kullanıcı kodu
  - `X.Designer.cs`: `InitializeComponent`, kontrol alanları, `components`, `Dispose`
  - `X.resx`: boş olanlar dahil
  
  Dosyalar `.csproj`'da `SubType` / `DependentUpon` ile bağlanır. Form Solution Explorer'da form simgesiyle görünür ve çift tıklanınca tasarımcıda açılır.
- **Properties** VS'deki düzenine getirilir: `Properties\Resources.resx` + `Resources.Designer.cs` (ResXFileCodeGenerator) ve `Properties\Settings.settings` + `Settings.Designer.cs` (SettingsSingleFileGenerator). Formlar `Properties.Resources.Resim` gibi başvuruları ancak bu bağlantıyla tasarımcıda açabilir. Yoksa "'X.Properties.Resources' türünde 'Resim' adını taşıyan bir özellik yok" hatası çıkar. `RootNamespace` özgün değerine çekilir, kaynak adları da `LogicalName` ile sabitlenir. Böylece VS `Resources.Designer.cs`'i yeniden ürettiğinde (resx'e resim eklenince) kaynak adı bozulmaz.
- **Tasarımcı kontrolü**: dönüştürmeden sonra formların tasarımcıda açılmasını engelleyebilecek durumlar "Yapmanız gerekenler" listesine yazılır. Liste günlüğün sonunda ve `OKUBENI.md`'de görünür. Bulunan durumlar:
  - bu çözümde tanımlı kontrol ya da taban form kullanan formlar (açmadan önce çözümü derleyin),
  - `InitializeComponent` içinde lambda, döngü, `if` ya da formun kendi metot/özelliklerine erişim,
  - `.resx`'ine bağlanamayan kaynak sınıfları.
- **WPF**: BAML → `.xaml` dosyalarına çevrilir (`App.xaml` dahil)
- **Dil paketleri** (`tr\X.resources.dll` gibi kültür klasörleri): `X.tr.resx` olarak projeye geri eklenir
- **Costura.Fody**: exe'ye gömülü DLL'ler çıkarılıp `lib\`'e konur
- **Tek dosya (PublishSingleFile)** yayınları: paket açılır, içindeki derlemeler dönüştürülür
- **VB.NET** derlemeleri: C#'a çevrilir
- **App.config** (`X.exe.config`), çalışma verisi klasörleri (Calib, Models, Database…) ve yerel DLL'ler

## Ayarlar

| Ayar | Varsayılan | Açıklama |
|---|---|---|
| PDB'den değişken adlarını geri getir | Açık | Windows ve Portable `.pdb` okunur, yerel değişken adları korunur |
| Yeni (SDK-style) .csproj | Açık | Kapalıysa .NET Framework projeleri klasik `.csproj` biçiminde üretilir. .NET Core/5+ her zaman SDK-style olur |
| Referans DLL'lerini kopyala (`lib\`) | Açık | Çözüm, orijinal Debug klasörüne bağımlı kalmaz |
| Çalışma verilerini de kopyala | Kapalı | Alt klasörler ve veri dosyaları. Programı VS'den **F5** ile çalıştırmak ve dosya karşılaştırmasının tam çıkması için gerekir. Boyutu büyük olabilir; tahmini boyut pencerede gösterilir |
| Dönüştürdükten sonra derlemeyi dene | Açık | Visual Studio'nun MSBuild'i ile derler, sonra eksik dosya kontrolünü yapar |

## Otomatik düzeltmeler

Ham decompiler çıktısının güncel Visual Studio'da derlenmesini engelleyen bilinen sorunlar otomatik giderilir:

- **.NET Framework / .NET Standard 2.0** projeleri **C# 7.3** ile üretilir. Böylece 4.8'de olmayan `arr[^1]` (System.Index) gibi yapılar kullanılmaz.
- **.NET Framework 1.0–3.5** hedefleri **4.8**'e yükseltilir.
- .NET 5+ projelerinde `OutputType` Library'den WinExe/Exe'ye düzeltilir.
- **Kaynak üreticileri** dönüştürülen projelerde kapatılır. Üretilmiş kod zaten decompile edilmiş koddadır; kapatılmazsa iki kez tanımlanır.
- Klasik WPF projelerine WPF referansları eklenir.
- `App.config` projeye bağlanır. ILSpy'ın hatalı `ApplicationConfig` öğesi kaldırılır.
- **Gömülü COM arayüzleri** (ör. Excel Interop) için CS0596 hatası giderilir.
- Yalnızca GAC'de bulunan üretici DLL'leri `lib\`'e kopyalanır ve `HintPath` ile bağlanır.
- `lib\` içeriği (yerel DLL'ler, veri, config) derleme çıktısına kopyalanır.

## Testler

Araçta bir değişiklik yaptıktan sonra tüm ürün tiplerini tek komutla yeniden sınayın:

```powershell
.\tests\testleri-calistir.ps1
# gerçek ürün klasörleri de eklenebilir (veri kopyalanmadan, derleme başarısı aranır):
.\tests\testleri-calistir.ps1 -EkKlasor 'C:\...\SiLite\bin\x64\Debug', 'C:\...\BaskaUrun\bin\Debug'
```

- İlk çalıştırmada `tests\ornek-urunleri-olustur.ps1` 7 örnek ürünü `%TEMP%\DebugToVS_test\ornekler` altına üretip derler. `-OrnekleriYenile` ile baştan üretilir.
- Her ürün için akış şöyledir: tara → dönüştür → MSBuild ile derle → orijinal klasörle karşılaştır. .NET Framework ürünleri hem SDK-style hem klasik biçimde denenir.
- Geçme şartı:
  - derleme 0 hata,
  - orijinal klasördeki her dosyanın yeni çıktıda bulunması,
  - orijinal derlemedeki ve dil paketlerindeki her gömülü kaynağın (form `.resx`'leri, resimler, metinler) yeni derlemede aynı adla bulunması,
  - beklenen sayıda formun tasarımcı düzenine ayrılması,
  - 1. örnekte `Properties\Resources.resx` ve `Settings.settings`'in VS özel araçlarına bağlanması ve tasarımcı kontrolünün beklenen maddeleri bulması.
- Sonuç tablosu ekrana yazılır. Ayrıntılı loglar `%TEMP%\DebugToVS_test\loglar` altına yazılır. Bir test kalırsa çıkış kodu 1 olur. `-CiktilariSakla` ile dönüştürülen çözümler silinmez.
- `tests\TestHarness` arayüzsüz bir konsol aracıdır. Tek bir klasörü elle denemek için de kullanılabilir: `TestHarness <girdi> <çıktı> [classic] [build] [data] [log=dosya]`.

| # | Örnek ürün | Sınanan özellik |
|---|---|---|
| 1 | NetFxWinForms | .NET Framework 4.8 x86 WinForms, tasarımcıyla yapılmış form (`.Designer.cs` + `.resx` + Türkçe `.tr.resx`, Timer bileşeni, `Properties.Resources` resmi gösteren PictureBox) ve kullanıcı kontrolü (`InitializeComponent`'te lambda), `Properties\Resources.resx` + `.tr.resx`, `Settings.settings`, kendi DLL'i, NuGet, dil paketi, app.config, `Data\` klasörü, P/Invoke, gömülü kaynak |
| 2 | NetFxWpf | .NET Framework WPF, XAML, kendi UserControl'ü |
| 3 | Net10WinForms | .NET 10 apphost (exe + dll), kaynak üreticisi |
| 4 | Net10Wpf | .NET 10 WPF |
| 5 | CosturaApp | Costura.Fody ile gömülü bağımlılıklar |
| 6 | SingleFile | Tek dosya yayını |
| 7 | VbWinForms | VB.NET → C# |

## Sınırlamalar

- Yorumlar, `#region`'lar ve özgün biçimlendirme geri gelmez; kod derlenmiş IL'den yeniden üretilir.
- `InitializeComponent`'i olmayan, elle kodlanmış formlar tek dosya kalır. Tasarımcıda boş görünürler, çalışmaları etkilenmez.
- C/C++ ve C++/CLI derlemeleri C#'a çevrilemez; olduğu gibi bağlanır.
- Obfuscate edilmiş programlarda sonuç okunaksız olabilir ve derlenmeyebilir.
- Orijinal klasörde zaten eksik olan bir dosya (ör. P/Invoke ile çağrılan ama klasörde olmayan bir DLL) yeni çözümde de eksik olur. Ön kontrol bunu raporlar.

## Gereksinimler

- Windows, .NET 10 Desktop Runtime (geliştirmek için .NET 10 SDK)
- Derleme testi için Visual Studio (MSBuild). Yoksa `dotnet build` denenir. .NET Framework ürünleri için ilgili Targeting Pack gerekir.

## Proje yapısı

```
src/DebugToVS/
  Program.cs                          giriş noktası (komut satırından klasör yolu alabilir)
  MainForm.cs / .Designer.cs          arayüz (Visual Studio tasarımcısıyla açılabilir)
  Core/AssemblyScanner.cs             klasörü tarar, dosyaları sınıflandırır, örnek klasörleri bulur
  Core/BundleExtractor.cs             tek dosya (single-file) paketlerini açar
  Core/DependencyChecker.cs           eksik / GAC / yerel bağımlılık ön kontrolü
  Core/ProjectConverter.cs            kod çözme, .sln, lib\ kopyalama, otomatik düzeltmeler
  Core/ExtendedProjectDecompiler.cs   form → X.cs + X.Designer.cs + X.resx, Properties düzeni, BAML → XAML, dil paketleri → .resx
  Core/DesignerChecker.cs             tasarımcı kontrolü → "Yapmanız gerekenler" listesi
  Core/BuildTester.cs                 MSBuild'i bulur, çözümü derler
  Core/OutputVerifier.cs              orijinal klasör ↔ derleme çıktısı karşılaştırması
tests/
  testleri-calistir.ps1               tüm test takımı
  ornek-urunleri-olustur.ps1          7 örnek ürünü üretir
  TestHarness/                        arayüzsüz test aracı
```
