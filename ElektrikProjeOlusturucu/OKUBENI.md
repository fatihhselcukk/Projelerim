# Elektrik Proje Oluşturucu

Proje bilgileri girilince EPLAN üslubunda elektrik şeması (A3 PDF), Excel listeleri ve pano yerleşimi (montaj plakası, pano görseli, kapak; PDF, PNG, DXF) otomatik üretilir.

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

1. **Yeni**'ye basın, **Örnek projeyi aç** ile başlayın ya da eski bir EPLAN projesini **EPLAN PDF'ten al…** ile açın (bkz. **EPLAN PDF'ten aktarma**).
2. Soldaki bölümleri doldurun: proje bilgileri, besleme, motorlar, servo eksenleri, 24 V, güvenlik, PLC G/Ç, PLC modülleri ve panel, Ethernet, valf adası, uzak G/Ç, klemensler, kablolar, fiş tabloları, teller, cihazlar, notlar, makine görselleri, pano yerleşimi.
   - Tablolara Excel'den kopyalayıp Ctrl+V ile yapıştırabilirsiniz.
   - Servo eksenleri ve fişlerde üst tablodan satır seçilir, alttaki tabloya o satırın sinyalleri / pinleri yazılır. **Hazır: Delta ASDA-B2** düğmesi Akım projelerindeki CN1 bağlantısını (pin, sinyal, kablo rengi) doldurur.
   - Başlığında **▾** olan alanlar (sigorta değeri / tipi, motor koruma, kontaktör, röle, güvenlik rölesi, PLC, HMI, servo, kablo tipi, cihaz listesi …) katalogdan seçilir: bkz. **Ürün kataloğu**.
3. **Kaydet**: her proje için ayrı bir klasör seçin. Proje `proje.json` olarak kaydedilir, görseller `gorseller` klasörüne kopyalanır.
4. **Önizle**: şemayı tarayıcıda açar.
5. **Oluştur (PDF + Excel)**: çıktıları proje klasöründeki `cikti` alt klasörüne yazar.
   - `<ProjeNo>_Elektrik_Semasi.pdf`
   - `<ProjeNo>_Elektrik_Listeleri.xlsx`
   - Pano yerleşimi (kapatılmadıysa, bkz. **Pano yerleşimi**): `_Pano_Yerlesimi.pdf`, `_Pano_Gorsel.pdf`, `_Pano_Gorsel.png`, `_Pano_Kapak.png`, `_Montaj_Plakasi.dxf`, `_Pano_Kapak.dxf`
   - `kaynak\` (şema HTML'i ve veri; `pano.html` pano önizlemesi)

Komut satırından üretim (deneme için): `ElektrikProjeOlusturucu.exe --olustur <proje.json>`. Kayıt `cikti\olusturma.log` dosyasına yazılır; çıkış kodu 0 ise başarılıdır.

## EPLAN PDF'ten aktarma

**EPLAN PDF'ten al…** düğmesi, EPLAN'dan basılmış bir PDF projesini okuyup düzenlenebilir projeye çevirir. Okuma yereldir; yapay zekâ servisi kullanılmaz.

1. PDF'i seçin.
2. Proje `Belgelerim\Elektrik Projeleri\<PDF adı>\` klasörüne kaydedilir ve açılır. Klasör doluysa adın sonuna " (2)", " (3)" … eklenir. Başka yere taşımak için **Farklı kaydet…**'i kullanın.
3. Bölümleri kontrol edip **Oluştur** ile yeni şemayı üretin.

Aktarılanlar:

| PDF'teki sayfa | Projedeki bölüm |
|---|---|
| Kapak (PROJE ADI, PROJE NUMARASI, VERSİYON, TARİH, ÇALIŞMA / KONTROL GERİLİMİ; Türkçe ya da İngilizce) | Proje bilgileri, kapak tablosu, besleme fazı ve gerilimi |
| Antet (Çizen, Kontrol Eden) | Hazırlayan, kontrol |
| PLC giriş / çıkış sayfaları (ADRESS / SIGNALS / CABLE COLOUR satırlı) | PLC giriş / çıkış listesi: adres, açıklama (Türkçe ve parantez içinde İngilizce), cihaz BMK'sı, cihaz türü, cihaz tipi |
| Aynı sayfaların modül kutusu (CPU-DI1, DI3 … ve model) | PLC modülleri (CPU ilk satır, adres aralıkları), PLC modeli, giriş / çıkış ortakları |
| Ürün listesi | Cihaz listesi: BMK, açıklama, üretici, tip, adet. Ürün katalogda varsa sistem kartı da yazılır. Operatör paneli varsa HMI olarak da alınır |
| Fiş / kablo bağlantı tabloları (PIN NO, KABLO RENGİ, I&O NO, I&O İSMİ) | Fiş / soket tabloları |
| Ana güç devresi (ana şalter, kaçak akım rölesi, EMI filtre, sigortalar ve yükleri) | Ana besleme: ana şalter ve kaçak akım rölesi (marka, kod, akım), 3 faz / 400 V, sigortalı devreler (sigorta BMK'sı, C6 gibi değeri, kutup, tel, yük BMK'sı ve açıklaması). EMI filtre beslemenin notuna yazılır |
| Motor güç devreleri (M 3~ sembollü sütunlar) | Motorlar: BMK, ad, güç, akım, devir, gerilim, koruma (BMK, marka-kod, ayar aralığı), kontaktör(ler), sürücü / yol verici, klemens uçları, kablo, teller, yol verme türü |
| Servo sürücü güç sayfaları | Servo eksenleri: sürücü BMK'sı, marka, model, gücü, eksen adı, otomat (BMK, değer, tip), besleme (1 / 3 faz), motor gücü, tipi ve BMK'sı, fren |
| Servo sürücü bağlantı (CN1) sayfaları | Servo eksenlerinin sinyal listesi: pin, sinyal adı, kablo rengi, açıklama, yön, PLC adresi (G/Ç sayfasından) |
| Diğer sayfalar (pano görünüşü, acil stop, emniyet röleleri, ekran …) ve tam okunamayan güç sayfaları | Makine görselleri: antetsiz görüntüsü, orijinal başlığıyla ayrı bir sayfa |

- BMK'lar ve açıklamalar PDF'te yazdığı gibi alınır, yeniden numaralanmaz.
- G/Ç satırının cihazı:
  - Önce sütundaki etiketlerden ürün listesinde (ya da çizimden eklenen cihazlarda) olan alınır. Sütunun kendi adresiyle aynı etiket (Akım'da sensör etiketi adresidir) önce gelir.
  - Etiket başka bir adrese benzese de altında bilgi bloğu varsa cihazdır (ör. X0 etiketli acil stop X2 girişine bağlı). Bloksuz adres yazısı cihaz sayılmaz.
  - Ürün listesinde yoksa tek harf önekli bir etiket alınır (ör. P1, V2, R3).
  - Buat (BU1), fiş (YW1), klemens ve kablo etiketleri cihaz sayılmaz.
- Cihaz türü üç kaynaktan tahmin edilir:
  - cihazın kategorisi (sensör, buton, röle, valf …);
  - aynı önekli ürünler (ör. V1, V3 SMC valf ise V2 de valf);
  - açıklama (START → buton, LAMBA → lamba, MAN/OTO → anahtar …).
- Ürün listesinin alanları düzeltilir:
  - Tip ve üretici ters girilmişse (Tip = BALLUF, Üretici = BES M08MI-…) yer değiştirir.
  - Tip alanındaki marka ve değer sözcükleri atılır ("800FMF3MX1 Rockwell" → 800FMF3MX1, "20A 2502V DNF055-G-20A" → DNF055-G-20A).
  - Kodu yalnız açıklamada ya da parça numarasında yazan satırın kodu oradan alınır ("OEZ:39111 (Manufacturer: SIEMENS)" → Siemens 3RT1015-1BB41; "iC60N" → A9F…).
  - Marka yazım hataları düzeltilir (SCM → SMC, Allen Bradley → Allen-Bradley, MINDNMAN → Mindman). Bilinmeyen marka olduğu gibi kalır.
- EPLAN parça numarası önekinden üretici bulunur. Örnekler: SIE. → Siemens, PXC. → Phoenix Contact, FIN. → Finder, OMR. → Omron, SE. → Schneider.
- Ürün listesinin BMK alanındaki aralıklar açılır: "F1-F3" → F1, F2, F3; "X31-32" → X31, X32; "X22 X37" → X22, X37. Adet 2 olan "R7-R11" → R7 ve R11.
- **Çizimde olup ürün listesinde olmayan malzemeler** cihaz listesine eklenir:
  - Çizim sayfalarındaki (G/Ç, güç, emniyet, pano …) her cihaz etiketinin bilgi bloğundan kod ve marka okunur.
  - Etiketi ürün listesinde olmayan malzeme cihaz listesine eklenir. Notunda "Çizimden (s. N); ürün listesinde yok" yazar.
  - Listede aynı kodun BMK'sı çizimde geçmeyen ya da boş satırı varsa ("DRV" ×2, "DI/DO", BMK'sız satır) malzeme o satıra sayılır, yeni satır eklenmez. BMK'sız satıra çizimdeki BMK yazılır.
  - PLC modülleri giriş / çıkış sayısına göre sayılır: CPU'nun bütün sayfaları (CPU-DI1, CPU DI2, CPU-DO1 …) tek CPU'dur; DVP16SP11T'nin DI3 ve DO3 sayfaları tek modüldür. Etiketi olmayan modül sayfasında sayfa başlığı ("DO2-1") etiket olarak alınır.
  - Kod etiketin altında değil cihaz kutusunun içinde yazıyorsa (Siemens sürücü modülü -A3 … 6SL3120-…), kutudaki tek Siemens sipariş numarası alınır.
  - Ürün listesi olmayan PDF'lerde cihaz listesi bütünüyle çizimden çıkarılır.
  - Kodu çizimde yazmayan cihaz (ör. -F10 altında yalnız "C10A") tek başına eklenmez. Ürün listesinde aynı türde (aynı etiket öneki ya da kategori) ve aynı değerde bir satır varsa o kabul edilir:
    - O satırın boşta adedi varsa (BMK'sı çizimde geçmiyor ya da boş) cihaz ona sayılır; boş BMK'ya çizimdeki BMK yazılır.
    - Yoksa cihaz o satırın üretici, tip ve açıklamasıyla eklenir. Notunda "çizimde kod yok (C10A), ürün listesindeki benzeri alındı" yazar.
    - Değer karşılaştırması: akım ve eğri (C10A ↔ 5SL6110-7, 6A ↔ "CAM SİGORTA 6A"), ayar aralığı (1-1,6A), kaçak akım (30mA). Yalnız gerilim (24VDC) yalnız röle, kontaktör ve lambada kullanılır.
    - Benzeri olmayanlar aktarım raporunda "eklenmedi" satırında listelenir.
  - Kontrol edilmesi gereken durumlar aktarım raporunda "Uyarı:" satırıyla yazılır: aynı modülün sayfalarında farklı kod (DVP16SP11T ↔ DVP16SP11R); listede aynı kod başka BMK'yla var ama o etiketin yanında bu kod yazmıyor (ürün listesi eski olabilir, ilgili satırın notuna da yazılır).
- Kablo renk tablosu alınmaz; programın kendi tablosu çizilir.
- Güç devresi sayfaları:
  - Sayfadaki her cihaz etiketi (-Q1, -K2, -F3, -U1, DRV1 …) bilgi bloğuyla (marka, kod, değer) okunur. Ürün listesindeki bilgi de kullanılır.
  - Ana besleme sayfasında bir sigortanın yükü motor sayfasını gösteriyorsa (çapraz referans), sigorta o motorun koruması olarak yazılır. Servo sürücüyü gösteriyorsa servo ekseninin otomatı olur.
  - Sürücü etiketi yazmayan servo otomatı ("X EKSEN SÜRÜCÜ") eksen adına göre o eksenin satırına yazılır; eksen adı da yoksa sigortalı devre olur. Aynı eksenin ikinci sigortası (ör. 2 A kontrol beslemesi) yeni eksen açmaz.
  - Aynı sayfada aynı sigorta etiketi birkaç yerde geçiyorsa (sağdaki "F1 N1" besleme yazısı) yalnız bilgi bloğu olan asıl sigorta okunur. Yük yazısında FAN geçiyorsa ("SERVO SÜRÜCÜ FANLARI") yük fandır.
  - Bütün cihazları tablolara okunan sayfa görsel olarak eklenmez. Bir kısmı okunamayan sayfa görsel olarak da eklenir; okunamayan etiketler aktarım raporunda sayfa adıyla yazılır.
  - Servo bağlantı (CN1) sayfaları sinyalleri okunsa da kablo / soket ayrıntısı için görsel olarak eklenir.
  - Ana besleme sayfası okunamazsa programın varsayılan çizimi kalır; programın örnek sigortalı devresi kaldırılır.
- Güç sayfalarından okunan değerler (ayar aralığı, sigorta değeri, tel numarası, eksen adı) çizimdeki yazıdan çıkarılır. **Oluştur**'dan önce görsel sayfalarla karşılaştırıp kontrol edin. İlgili bölümleri doldurdukça kalan görsel sayfaları **Makine görselleri**'nden kaldırabilirsiniz.
- Görsel sayfanın başlığı **Makine görselleri** bölümündeki **Sayfa başlığı** alanındadır. Boşsa "Makine görselleri" yazılır.
- Ne aktarıldığı, ne görsel olarak eklendiği aktarım sonunda gösterilir ve proje klasöründe `eplan_aktarim.txt` dosyasına yazılır.

Komut satırından: `ElektrikProjeOlusturucu.exe --eplan-al <proje.pdf> [hedef_klasör] [--gorselsiz]`. `proje.json` ve `eplan_aktarim.txt` hedef klasöre yazılır.

## Ürün kataloğu

Ürün alanına tıklayınca (ya da F4) alanın altında o alana uyan ürünler alt alta açılır. Örneğin sigorta değerinde C2, C4, C6, C10 … listelenir; her satırda değer, ürün adı, marka, üretici kodu ve stok kodu vardır.

- Yazarak süzülür (ör. `10`, `pnoz`, `5sl6`, stok kodunun başı). Enter seçer, Esc kapatır.
- Seçilen ürün bağlı alanları da doldurur:
  - sigorta → değer (C6), tip (Siemens 5SL6106-7), kutup;
  - motor koruma → tip ve ayar aralığı;
  - servo sürücü → model, marka, güç;
  - cihaz listesi → üretici, tip, sistem kartı (stok kodu), boşsa açıklama, ürün bilgisinde varsa bağlantı uçları.
- Listede olmayan bir değer için arama kutusuna yazıp **Yazdığımı kullan**'a basın ya da hücrede yazmaya başlayın.
- **Tüm katalog** işaretlenirse kategori süzgeci kalkar.

**Ürün kataloğu…** düğmesi kataloğu tablo olarak açar (ekle, sil, düzelt, ara). **Excel / CSV'den al…** malzeme listesini okur:

- Beklenen sütunlar: sipariş / stok kodu, marka, sistem kartı / açıklama. Başlık satırı kendiliğinden bulunur.
- Her kalemin kategorisi (sigorta, kaçak akım, motor koruma, kontaktör, ana şalter, güvenlik rölesi, röle, PLC, PLC modülü, operatör paneli, servo, invertör, güç kaynağı, trafo, buton, acil stop, sensör, kapı switchi, bariyer, ethernet switch, klemens, konnektör, kablo, valf, pano …), değeri (C6, 3,5…5 A, 5,5 kW, 24 V 5 A …), üretici kodu ve markası açıklamadan çıkarılır.
- Siemens 5SL / 5SV / 3RV / 3RT / 3LD, Delta, Omron S8VK ve Finder kodlarından değerler kod üzerinden de okunur.
- Elektrik ürünü olmayan kalemler (matkap, kalem, rekor …) alınmaz.

Kendi kataloğunuz programın yanına `katalog.json` olarak yazılır ve **depoya girmez** (şirket stok kodları içerir). O dosya yoksa depodaki genel katalog (`uygulama\sablonlar\katalog.json`, stok kodsuz) kullanılır.

Komut satırından: `ElektrikProjeOlusturucu.exe --katalog-al <liste.xlsx> [--ekle]`. Özet ve sınıflandırılamayan kalemler `katalog_al.log` dosyasına yazılır.

### Ürün hafızası

Bir ürün satırda seçilip satırın bilgileri girilince, **Kaydet**'te bu bilgiler katalogda o ürüne yazılır. Aynı ürün başka bir satırda ya da başka bir projede seçilince bilgiler geri gelir.

| Alan | Hatırlananlar |
|---|---|
| Servo sürücü | besleme, sigorta, motor tipi / gücü, fren, fren direnci, güç ve enkoder kablo tipi, CN1 sinyalleri |
| PLC | giriş / çıkış başlıkları, ortak uçlar, klemens düzeni |
| PLC modülü | tür (ör. 8 DI / 8 DO) |
| Uzak G/Ç modülü | kanal, silindir tipi |
| HMI | bağlantı |
| Güvenlik cihazı, PLC giriş / çıkış cihazı | açıklama / tür |
| Motor sürücü | kontrol şekli |
| Cihaz listesi | açıklama (ürün adından farklı yazıldıysa) |

- Projeye özgü bilgiler hatırlanmaz: BMK, kablo ve tel numaraları, PLC adresleri (CN1'deki X0, Y3 … silinir; +24V, 0V gibi sabitler kalır).
- Ürün seçilince zaten gelen değerler (ürün adı, marka, güç …) hafızaya yazılmaz.
- Hafızası olan ürün listede **●** ile işaretlenir.
- Satırdaki dolu bir liste (ör. CN1) hafızadakinden farklıysa değiştirmeden önce sorulur.
- Hafıza, ürün bilgisi penceresindeki **Ürün hafızası** sekmesinden görülür ve silinir.

### Yeni ürün ve veri sayfası

Ürün listesindeki ya da katalog penceresindeki **Yeni ürün (koddan)…** üretici kodundan ürün açar. **Ürün bilgisi / çizim…** var olan ürünü açar (katalogda satır başına çift tıklamak da açar).

1. Kodu yazın. Marka ve kategori koddan tahmin edilir.
2. Veri sayfasını alın:
   - **İnternetten bul:** Mean Well ve Finder veri sayfaları doğrudan indirilir. Siemens ve Schneider otomatik indirmeyi engeller. Bu yüzden tarayıcıda ürünün veri sayfası (ya da arama) açılır; PDF'i indirdiğinizde program İndirilenler klasöründen kendiliğinden alıp okur.
   - **PDF seç…** ya da **Link…** ile elle verin.
   - İçeriğini tarayıcıda JavaScript ile yükleyen sitelerin (ör. sick.com) ürün sayfası programa boş gelir. Program bunu belge saymaz, uyarır; PDF'i tarayıcıdan indirin.
3. Belge yerelde kurallarla okunur (yapay zekâ servisi kullanılmaz). Şunlar çıkar:
   - kategori, değer (ör. 24 V 2,5 A, C6, 24 V DC; güvenlik rölesinde model), kutup, ürün adı;
   - teknik bilgiler (akım, kontak akımı, gerilim, güç, ayar aralığı, kesme kapasitesi, kaçak akım, kontaklar, IP, ölçü G×Y×D …);
   - bağlantı uçları (A1/A2, 1/L1 … 2/T1, 13-14, +V/-V, OSSD …; bağlantı şemasındaki uç etiketleri de, ör. SICK ReLy: A1, A2, S1, I1, I2, R1, Y1, Y2, 13-14, 23-24; EMSS1'de X1, X2 de; uç açıklamaları İngilizce ve Türkçe veri sayfasından çıkar);
   - servo ise CN1 pin tablosu (**Servo CN1 hafızasına yaz** ile ürün hafızasına aktarılır).
   - Sipariş numarasıyla arandıysa (ör. SICK 1085344) kod belgenin sipariş tablosundaki tip kodu olur (RLY3-OSSD200); sipariş no nota yazılır.
4. Boş alanlar ve önceki belgeden kendiliğinden yazılmış alanlar doldurulur. Elle yazdığınız farklı bir değer varsa belgedekinin yazılıp yazılmayacağı sorulur. Kategoriyi değiştirirseniz kendiliğinden yazılan değer yeni kategoriye göre yeniden çıkarılır. Kontrol edip **Kaydet**'e basın.

İndirilen belgeler programın yanındaki `belgeler\` klasöründe saklanır. Kendi alanlarınız ve bağlantı uçları katalogda ürünün `cizim` bilgisine yazılır; Excel'den yeniden katalog alınınca bu bilgiler korunur.

Cihaz listesinde bağlantı uçları olan bir cihaz varsa şemadaki ve Excel'deki cihaz listesine **Bağlantı uçları** sütunu eklenir.

### Güvenlik rölesi bağlantısı

Güvenlik rölesi kategorisindeki ürün kartında **Güvenlik bağlantısı** sekmesi vardır. Şemada rölenin nasıl bağlanacağını bu sekme söyler. Yeni bir röle için kod değişikliği gerekmez; röle bu tariften çizilir.

- PDF okununca sekme kendiliğinden dolar.
  - Kılavuzla doğrulanmış röleler hazır tariften gelir ve **kontrol ettim** işaretli olur: Pilz PNOZ X2.8P, SICK RLY3-OSSD200 ve SICK RLY3-EMSS100.
  - Diğer rölelerde tarif, veri sayfasındaki uç listesinden ve metinden önerilir:
    - Pilz tipi uçlar: S11, S12, S21, S22, S34;
    - SICK tipi uçlar: X1/X2 → I1/I2 ve S1/R1 reset;
    - acil stop ya da bariyere uygunluk "uyumlu sensör tipi" satırından anlaşılır.
- Önerilen tarif **doğrulanmadı** sayılır ve şemada röle kutusunda kırmızı uyarı çıkar. Tarifi veri sayfasındaki bağlantı şemasıyla karşılaştırın. Doğruysa **kontrol ettim** kutusunu işaretleyin, değilse düzeltin; sonra kaydedin.
- Yazım: her devre için (acil stop tek kanal, acil stop iki kanal, bariyer) öğeler virgülle ayrılır.
  - `S11>S12` kanaldır: S11 → acil stop NC kontağı → S12. `+24>I1` kanalı +24 V'den başlatır.
  - `OSSD1>I1`: bariyerin OSSD çıkışı → röle girişi.
  - `S21-S22`: köprü.
  - **Otomatik reset:** köprü, ör. `R1-S1` ya da `S12-S34`.
  - **Manuel reset:** butonun bağlandığı uçlar, ör. `+24-S1` ya da `S12-S34`.
  - Devre boşsa röle o devreye uygun değildir; şemada uyarı çıkar.
- **Uçlardan öner** tarifi uç listesinden yeniden önerir.
- Katalogda olup sekmesi boş olan rölelerde tarif, katalogdaki uç listesinden önerilir. Katalogda hiç olmayan röle tipinde şemada "bağlantı bilinmiyor" uyarılı kutu çizilir.
- Uzun, çok dilli kılavuz yerine ürünün veri sayfasını (datasheet) verin; uç listesi en eksiksiz ondan çıkar.

Komut satırından okuma denemesi: `ElektrikProjeOlusturucu.exe --belge-oku <veri_sayfasi.pdf> [kod] [marka]`. Sonuç `belge_oku.log`, belgenin metni `belge_oku_metin.txt` dosyasına yazılır.

## Otomatik numara (yeni satır ve ürün seçimi)

Yeni bir satır açıp bir şey yazınca ya da satıra katalogdan ürün seçince, boş numara alanlarına projede kullanılmayan sıradaki numara yazılır. Numara projenin her yerine bakılarak verilir (PLC G/Ç listesindeki cihaz BMK'ları dahil), çakışma olmaz. İstediğiniz gibi değiştirebilirsiniz; değiştirdiğiniz ya da sildiğiniz alana bir daha dokunulmaz. Dolu alanlar hiç değişmez.

| Tablo | Kendiliğinden verilenler |
|---|---|
| Sigortalı devreler | sigorta BMK (-F), tel no (3 kutuplu devrede 3 tel); yük `disari` / `fan` / `motor` ise kablo; röle BMK yazılınca röle sonrası tel |
| Motorlar | motor (-M), koruma (-Q), kontaktör (-K; ileri-geri'de ikinci -K), sürücü / yol verici (-U), kablo, tel no'ları (3 faz: 3 tel) |
| Servo eksenleri | sürücü (-U), otomat (-F), motor (-M), güç ve enkoder kablosu, tel |
| Güvenlik | tür seçilince cihaz (acil stop -S, kapı / bariyer -B), röle (-K, acil stop ve bariyerde), reset butonu (-S, Reset manuel seçilince), kablo, tel no'ları; saha klemensi (emniyet şeridinde sıradaki 2 numara, ör. -X7:5,6; iki kanal acil stop'ta 4); yer (sütunda en çok yazılan, ör. +MAK) |
| PLC modülleri | BMK (-A); tür bilinince giriş / çıkış adresleri |
| Ağ cihazları, Kablolar, Teller | kablo / tel numarası |

- Yeni satırda koşul değişirse kendiliğinden yazılan numara geri alınır. Örneğin yol verme `surucu` olunca kontaktör BMK silinir, sürücü BMK verilir.
- Ürün seçilince ilgili BMK boşsa doldurulur: kontaktör → -K, motor koruma → -Q, röle → -K, servo → -U, PLC / modül / HMI / switch → -A, ana şalter → -Q, kaçak akım → -F. Cihaz listesinde ve yük tipinde önek ürünün kategorisinden gelir (güç kaynağı -T, sensör -B …).
- Ürün seçilince boşsa açıklama da yazılır (ör. güvenlik cihazı açıklaması, yük açıklaması: "Güç kaynağı 24 V 5 A").
- Sütunda başka bir önek kullanılıyorsa (ör. motor koruma -F ile yazılmışsa) o önek sürdürülür.
- Aynı ürün tabloda başka bir satırda varsa, boş kalan bilgiler (ör. PLC modülünün türü) o satırdan alınır.
- Önceden eklenmiş satırlarda kendiliğinden doldurma yapılmaz. Bu satırlar için satırı (ya da birkaçını) seçip tablonun üstündeki **Boşları doldur** düğmesine basın: yalnız boş alanlar doldurulur.
- Kapı switchinde saha klemensinin 1. ucu +24 V'den switchlere, 2. ucu switchlerden PLC girişine gider (+24 V → -X2 → -X7:5 → switch → -X7:6 → PLC giriş klemensi). Kapı tipinde röle çizilmez.
- Ürün seçilen cihazın BMK'si (ör. röle tipi seçilince -K) koşula bağlı kurallarca geri alınmaz; elle yazılmış gibi korunur.
- PLC girişi elle yazılır: PLC giriş listesindeki adresle eşleşmesi gerekir.

### PLC modül adresleri

- **CPU ilk satır:** tablo boşken ilk satırı eklediğinizde (**+ Satır ekle**, **Araya ekle** ya da boş satırda Model seçimi) CPU, *PLC giriş / çıkış* sayfasındaki PLC BMK ve modeliyle başa kendiliğinden gelir. CPU'yu kendiniz seçerseniz ikinci satır açılmaz; BMK boşsa PLC BMK'si (ör. -A1) yazılır.
- **Tür:** model seçilince Tür modelden gelir. Delta DVP ve AS kodundan sayı çözülür (DVP16SP11T → `8 DI / 8 DO`, DVP16SP11R → `8 DI / 8 DO röle`, DVP28SV11T → `CPU 16 DI / 12 DO`; AS228P-A → `CPU 16 DI / 12 DO`, AS332T-A → `CPU 16 DI / 16 DO`, AS16AP11P-A → `8 DI / 8 DO`, AS16AM10N-A → `16 DI`, AS16AN01T-A → `16 DO`). Çözülemezse aynı modelli satırdan ya da ürün hafızasından gelir; yeni satırda elle de yazılabilir.
- **Adresler:** giriş ve çıkış adresleri türdeki DI / DO sayısına göre sütundaki son aralıktan sonraki boş aralıktan verilir:

| Adres tipi | Örnek |
|---|---|
| X / Y (Delta DVP, sekizli sayılır) | X40-X47'den sonra 8 giriş → X50-X57; CPU Y0-Y13'ten sonra → Y20-Y27 |
| X / Y (Delta AS, kelime.bit; modelden anlaşılır) | CPU X0.0-X0.15 / Y0.0-Y0.11; sonraki 8 DI / 8 DO modül X1.0-X1.7 / Y1.0-Y1.7 |
| Nokta-bit (Siemens) | I0.0-I1.7'den sonra 8 giriş → I2.0-I2.7 |

- Üste satır eklenirse (ör. önce modül, sonra araya CPU) alttaki satırların bu oturumda kendiliğinden verilmiş adresleri sırayla yeniden verilir: modül CPU'dan sonraki aralığa kayar. Elle yazılmış ya da önceki oturumdan kalan adres kaymaz; onu silip **Boşları doldur**'a basın.
- Şema sayfa başlıkları, klemens, tel ve PLC listelerinde adresin yanına düştüğü modülün BMK'si yazılır (ör. X1.0 → -A10).
- Tür değişirse (ör. `8 DI` → `16 DI`) yeni satırdaki adres yeniden verilir. Çıkışı olmayan türde çıkış adresi boş kalır.
- Elle yazdığınız adres değiştirilmez.
- Adresler projeye özgüdür, ürün hafızasına yazılmaz.
- Önceden eklenmiş, türü boş bir satırda Model hücresinden ürünü yeniden seçmeniz yeterli: Tür ve boş adresler dolar.

## Kablo ve tel numaralandırma

**Numaralandır…** (araç çubuğu; Kablolar ve Teller tablolarında da var) kabloları ve telleri seçtiğiniz başlangıç numarasından sırayla yeniden numaralar.

- **Kablolar (-W):** başlangıç numarası seçilir (ör. 100 → -W100, -W101 …).
  - Sıra: önce Kablolar listesindeki sıra, sonra listede olmayan kablolar sayfa sırasıyla.
  - Aynı kablo projenin her yerinde (motor, servo, güvenlik, Ethernet, notlar …) birlikte değişir.
  - **Boş kablo alanlarına da numara ver** işaretliyse BMK'sı olan motorların ve servoların boş kablo alanları da numaralanır.
- **Teller:** ayrı başlangıç numarası (isteğe bağlı). Yalnız sayı olan tel numaraları değişir; N, PE, +24, 0V ve PLC adresleri (X0.0 …) aynı kalır.
- Pencere uygulamadan önce eski → yeni listesini gösterir. Seçilen başlangıç numaraları projede saklanır.

## Pano yerleşimi

**Oluştur** şemanın yanında panoyu da çizer:

| Dosya | İçerik |
|---|---|
| `_Pano_Yerlesimi.pdf` | Montaj plakası blok çizimi: ölçülü (plaka, delikler, kanallar, ray eksenleri), cihaz tablosu, kapaktakiler, notlar |
| `_Pano_Gorsel.pdf` | 3 sayfa: pano iç görünüşü, ölçekli gerçekçi plaka, kapak görünüşü ve kesimler |
| `_Pano_Gorsel.png`, `_Pano_Kapak.png` | Aynı görseller resim olarak (sunum, teklif) |
| `_Montaj_Plakasi.dxf`, `_Pano_Kapak.dxf` | 1:1 mm (R12): plaka, delikler, kanal, ray, cihaz kutuları / kapak kesimleri; katmanlar türlere göre |

Yerleşim **Pano yerleşimi** bölümündedir:

- **Pano ve montaj plakası:** pano ve plaka ölçüleri, kapak (tek / çift, sac / cam), kablo kanalı, kablo girişi (üst / alt). Boş ölçüler cihaz listesindeki `+PANO` satırından (ör. "Pano 800 G × 600 Y × 300 D, çift sac kapak, montaj plakası …") okunur; o da yoksa cihazlara yeten en küçük standart pano önerilir. Plaka boşsa pano − 50 × pano − 70 mm alınır.
- **Tablolar boşsa** yerleşim her **Oluştur**'da projeden otomatik yapılır:
  - 1. ray: klemens şeritleri (PLC, 24 V, diğerleri; dış bağlantı şeritleri sağa yaslı);
  - 2. ray: PLC, modüller, güvenlik röleleri, röleler, switch;
  - 3. ray: kaçak akım, ana şalter (panodaysa), sigortalar, motor koruma, kontaktör, güç kaynağı, priz;
  - en alt ray: sürücüler. Raya sığmayan cihazlar bir sonraki raya geçer; kablo girişi alttansa sıra tersine döner (klemensler altta).
  - Kapak: ana şalter (sağ kapak üst köşe), USB / butonlar, fan (açıklamadaki "üst" / "alt", "sağ kapak"), HMI (makinede değilse), uyarı etiketi, kilit.
- **Projeden yerleştir** aynı yerleşimi tablolara yazar; sonra satırları elle düzeltebilirsiniz (ray, sıra, boşluk, sağa yaslama). Tablolar doluysa program artık onlara dokunmaz. **Eksikleri ekle**, projeye sonradan giren cihazları uygun raya ekler. **Pano önizle** çizimi tarayıcıda açar.
- **Ölçüler:** tip seçilince katalogdaki ürün bilgisinden (teknik "Ölçü (G×Y×D)" ya da Genişlik / Yükseklik / Derinlik), yoksa bilinen tiplerin kütüphanesinden (Pilz PNOZ, Mean Well, Delta, Siemens 3RV/3RT, WAGO 857 …) gelir. Bulunamazsa türün varsayılanı yazılır, **Ölçü doğrulanacak** işaretlenir ve çizimde kırmızı görünür.
- **Klemensler:** adet ve etiketler boşsa klemens planından alınır (çift katlı, PE sarı-yeşil, N mavi; potansiyelde renk adı yazıyorsa o renk). Şerit genişliği adet × 5,2 + 12 mm (WAGO TOPJOB S).
- Raylar plakaya ya da cihazlar raya sığmazsa **Oluştur** mesajında ve çizimdeki notlarda yazar.
- Pano çizilmesin istenirse **Pano yerleşimini çiz** işaretini kaldırın.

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
- Pano: `PanoYerlesim.cs` otomatik yerleşimi yapar (tablolar boşsa); `sablonlar\pano.js` şemayla aynı sayfada çalışır, klemens planını şemadan alır ve `sema.html?pano=yerlesim | gorsel | png | kapakpng | dxf` kiplerinde çizer.
- EPLAN aktarımı: `EplanAktarici.cs` PDF'teki sözcükleri konumlarıyla okur (PdfPig). Sayfa türünü antetteki başlıktan ve tablo başlıklarından (ADRESS / SIGNALS, Miktar / Referans, PIN NO / I&O) tanır. Görsel sayfaları Windows'un PDF işleyicisiyle (Windows.Data.Pdf) PNG'ye çevirir. Güç devresi sayfalarını `EplanGucOkuyucu.cs` okur: cihaz etiketleri ve altlarındaki bilgi blokları, motor sembolü sütunları, sigorta kutupları ve çapraz referanslar (ör. `10.1:A` = sayfa 10, sütun 1, satır A).

## Sınırlar

- **Güvenlik:** yalnız doğrulanmış devreler çizilir. Türler: `acilstop1` tek kanal acil stop (1 NC), `acilstop2` iki kanal acil stop (2 NC, 4 saha klemensi), `bariyer` OSSD1/OSSD2, `kapi` seri kapı switchleri → PLC girişi. Röle uçları seçilen röle tipine göre çizilir:
  - Pilz PNOZ X2.8P (kılavuz 1004082-EN-26 s. 13-14): tek kanal acil stop (S11 → S12, S12-S52 ve S21-S22 köprü), iki kanal acil stop kısa devre algılamalı (S11 → 11-12 → S12, S21 → 21-22 → S22, S11-S52 köprü) ve bariyer (OSSD1 → S12, OSSD2 → S52, S21-S22 köprü); otomatik start S12-S34.
  - SICK RLY3-OSSD200 (ReLy OSSD2, sipariş no 1085344): yalnız bariyer. OSSD1 → I1, OSSD2 → I2, R1-S1 köprü = otomatik reset, EDM yok; Y1/Y2 diyagnostik çıkışları boş kalır (veri sayfası s. 5, montaj kılavuzu IM0087133).
  - SICK RLY3-EMSS100 (ReLy EMSS1, sipariş no 1085345): yalnız iki kanal acil stop (`acilstop2`). X1 → 11-12 → I1, X2 → 21-22 → I2, R1-S1 köprü = otomatik reset, EDM yok; Y1/Y2 boş (veri sayfası s. 5, kılavuz 8021541 tablo 5). Kılavuz 4.4.4'e göre acil stop bağlıyken reset fonksiyonu kullanılmalıdır: **Reset** sütununda `manuel` seçin; otomatik kalırsa şemada kırmızı uyarı çıkar.
  - **Reset** sütunu: boş ya da `otomatik` = otomatik start / reset (yukarıdaki köprüler). `manuel` = reset butonu (NO kontak, 13-14) çizilir; BMK'sı **Reset butonu BMK** sütunundan gelir (yeni satırda kendiliğinden -S verilir):
    - Pilz: buton S12-S34 arasına, otomatik start köprüsünün yerine (kılavuz s.14 "Manual start"); S34 için bir tel daha gerekir.
    - SICK ReLy (OSSD2, EMSS1): buton +24 V → S1, R1 boş = reset fonksiyonu, EDM yok (EMSS1 kılavuzu tablo 5, OSSD2 veri sayfası s.5). EMSS1'de manuel seçilince 4.4.4 uyarısı kalkar.
  - Röle seçilen devreye uygun değilse (SICK OSSD2 acil stop'ta, SICK EMSS1 bariyerde ya da tek kanal acil stop'ta) giriş bağlantısı çizilmez, şemada kırmızı uyarı çıkar ve saha sayfasındaki ok "(röle uygun değil)" der.
  - Diğer röle tipleri ürün kartındaki **Güvenlik bağlantısı** tarifinden çizilir (bkz. Ürün kataloğu > Güvenlik rölesi bağlantısı).
    - Kanallar, OSSD girişleri, köprüler ve reset butonu tarifteki uçlara göre çizilir.
    - Tel no'ları sırayla: kanallar (gidiş, dönüş), OSSD girişleri, köprüler, reset.
    - Tarif doğrulanmadıysa röle kutusunda kırmızı uyarı çıkar.
    - Röle katalogda yoksa ya da uçları boşsa giriş bağlantısı çizilmez ve uyarı çıkar.
  - Tel no'ları sırayla: `acilstop1` S11, S12, S21-S22 köprüsü; `acilstop2` kanal 1 gidiş, dönüş, kanal 2 gidiş, dönüş (SICK EMSS1'de 5. tel R1-S1 köprüsü); bariyerde köprü (Pilz S21-S22, SICK R1-S1), OSSD2, OSSD1. Manuel resette SICK'te köprü teli buton → S1 teli olur; Pilz'de sona S34 teli eklenir (önceden eklenmiş satırda bu teli elle yazın).
  - Seri kapı switchleri → PLC girişi
- **Servo:** hazır CN1 listesi yalnız Delta ASDA-B2 için var; diğer sürücülerde (ör. RS Automation CSD5) sinyaller elle girilir.
- **EPLAN aktarımı:** Akım'ın EPLAN şablonuna göre yazıldı (2017–2020 projeleri).
  - Güç devreleri çizimdeki yazının konumundan okunur; tel bağlantıları (hangi uç nereye) çizgilerden izlenmez. Okunan değerler tahmindir; kontrol edin.
  - Güvenlik devreleri, klemens bağlantıları, pano görünüşü ve tanınmayan cihazlar (ör. fren direnci -RES1) okunmaz; bu sayfalar görsel olarak gelir.
  - Taranmış (resim) PDF'te metin olmadığı için yalnız görsel sayfalar oluşur.
  - G/Ç satırının cihaz BMK'sı ve türü tahmindir; kontrol edin.
- **Pano:** cihaz görselleri temsilidir (türüne göre çizilir, gerçek ürün fotoğrafı değildir). Otomatik yerleşim bir öneridir: kablo kanalı doluluğu, ısı ve kapak açıklığı kontrol edilmez. Varsayılan ölçüler (kırmızı) veri sayfasından doğrulanmalıdır.

## Klasörler

| Klasör | İçerik |
|---|---|
| `uygulama\` | Kaynak kod (C# WinForms, .NET 10) |
| `uygulama\sablonlar\sema.html` | Genel şema şablonu |
| `uygulama\EplanAktarici.cs` | EPLAN PDF'ten proje aktarımı |
| `uygulama\EplanMalzeme.cs` | EPLAN aktarımında ürün listesi alanlarının düzeltilmesi, marka yazımları ve çizimde olup listede olmayan malzemeler |
| `uygulama\EplanGucOkuyucu.cs` | EPLAN güç devresi sayfalarından motorlar, ana besleme, sigortalı devreler ve servo eksenleri |
| `uygulama\sablonlar\pano.js` | Pano yerleşimi, görseli, kapak ve DXF çizimi |
| `uygulama\sablonlar\bos_proje.json` | **Yeni** projenin başlangıç değerleri |
| `uygulama\sablonlar\katalog.json` | Genel ürün kataloğu (kendi listeniz alınınca programın yanındaki `katalog.json` kullanılır) |
| `uygulama\sablonlar\logo.js` | Antet logosu |
