using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace ElektrikProjeOlusturucu;

/// <summary>Ürün kataloğundaki bir ürün (sigorta, röle, PLC …).</summary>
public sealed record KatalogUrunu(string Kategori, string Deger, string Marka, string Kod, string Kutup, string Ad, string Stok, string Not)
{
    /// <summary>
    /// Ürüne bağlı çizim bilgisi ve hafıza (isteğe bağlı):
    /// uclar = bağlantı uçları [{uc, ad}], teknik = {ad: değer} (veri sayfasından), belge = veri sayfası / kılavuz (yol ya da adres),
    /// satir = {tabloAnahtarı: {alan: değer, altDizi: [...]}} — ürün o tabloda seçilince satıra geri yazılan bilgiler.
    /// </summary>
    public JsonObject? Cizim { get; init; }

    public static KatalogUrunu Oku(JsonObject o) => new(J.Oku(o, "kategori"), J.Oku(o, "deger"), J.Oku(o, "marka"), J.Oku(o, "kod"), J.Oku(o, "kutup"), J.Oku(o, "ad"), J.Oku(o, "stok"), J.Oku(o, "not"))
    {
        Cizim = o["cizim"] is JsonObject c && c.Count > 0 ? (JsonObject)c.DeepClone() : null
    };

    public JsonObject Json()
    {
        var o = new JsonObject
        {
            ["kategori"] = Kategori, ["deger"] = Deger, ["marka"] = Marka, ["kod"] = Kod, ["kutup"] = Kutup, ["ad"] = Ad, ["stok"] = Stok, ["not"] = Not
        };
        if (Cizim is { Count: > 0 }) o["cizim"] = Cizim.DeepClone();
        return o;
    }

    /// <summary>Katalogda ürünü tanıyan anahtar: stok kodu, yoksa kategori+marka+kod+değer+ad.</summary>
    public string Anahtar => Stok.Length > 0 ? "S|" + Stok : "K|" + Kategori + "|" + Marka + "|" + Kod + "|" + Deger + "|" + Ad;

    /// <summary>Ürünün bu tablo için hafızadaki satır bilgisi (yoksa null).</summary>
    public JsonObject? SatirHafizasi(string tablo) => Cizim?["satir"] is JsonObject s ? s[tablo] as JsonObject : null;

    public bool CizimVar => Cizim is { Count: > 0 };

    /// <summary>"Siemens 5SL6106-7"; kod yoksa ürün adı.</summary>
    public string MarkaKod => Kod.Length == 0 ? Ad : Marka.Length > 0 && !Kod.StartsWith(Marka, StringComparison.OrdinalIgnoreCase) ? Marka + " " + Kod : Kod;

    /// <summary>Alan doldururken kullanılan özellikler (UrunSecim.Doldur'daki adlar).</summary>
    public string Ozellik(string ad) => ad switch
    {
        "deger" => Deger.Length > 0 ? Deger : Kategori is "PLC" or "PLC modülü" ? KatalogAktarici.PlcNoktalari(Kod) : "",
        "kod" => Kod,
        "marka" => Marka,
        "ad" => Ad,
        "stok" => Stok,
        "kutup" => Kutup,
        "markaKod" => MarkaKod,
        "kodAd" => Kod.Length > 0 ? Kod : Ad,
        "kodDeger" => Kod.Length == 0 ? Ad : (Kod + " " + Deger).Trim(),
        "tamAd" => (Deger.Length > 0 && !MarkaKod.Contains(Deger, StringComparison.OrdinalIgnoreCase) ? Deger + " " : "") + MarkaKod,
        "kutup13" => Kutup switch { "1" or "1+N" => "1", "3" or "3+N" or "4" => "3", _ => "" },
        "uclar" => Cizim?["uclar"] is JsonArray u ? string.Join(", ", u.OfType<JsonObject>().Select(x => J.Oku(x, "uc")).Where(x => x.Length > 0)) : "",
        "tanim" => OtoNumara.Tanim(this),
        // ürün bilgisindeki ölçü (teknik "Ölçü (G×Y×D)" ya da Genişlik / Yükseklik / Derinlik), mm
        "olcuG" => PanoYerlesim.KatalogOlcu(this) is { } og && og.G > 0 ? PanoYerlesim.Yaz(og.G) : "",
        "olcuY" => PanoYerlesim.KatalogOlcu(this) is { } oy && oy.Y > 0 ? PanoYerlesim.Yaz(oy.Y) : "",
        "olcuD" => PanoYerlesim.KatalogOlcu(this) is { } od && od.D > 0 ? PanoYerlesim.Yaz(od.D) : "",
        _ => ""
    };

    string? _arama;
    public string Arama => _arama ??= Katalog.Norm(string.Join(" ", Kategori, Deger, Marka, Kod, Ad, Stok, Not));
}

/// <summary>Ürün kataloğu: programın yanındaki katalog.json (kullanıcının), yoksa sablonlar\katalog.json (genel).</summary>
public static class Katalog
{
    public static readonly string[] Kategoriler =
    {
        "sigorta", "kaçak akım", "motor koruma", "kontaktör", "ana şalter", "güvenlik rölesi", "röle",
        "PLC", "PLC modülü", "operatör paneli", "servo sürücü", "servo motor", "invertör", "güç kaynağı", "trafo", "EMI filtre", "ölçü aleti",
        "buton", "acil stop", "lamba", "sensör", "kapı switchi", "bariyer", "ethernet switch",
        "klemens", "konnektör", "kablo", "priz", "fan", "valf", "pano", "aksesuar", "diğer"
    };

    public static string KullaniciYolu => Path.Combine(AppContext.BaseDirectory, "katalog.json");
    public static string VarsayilanYol => Path.Combine(Uretici.SablonKlasoru, "katalog.json");
    public static string? EtkinYol => File.Exists(KullaniciYolu) ? KullaniciYolu : File.Exists(VarsayilanYol) ? VarsayilanYol : null;

    static List<KatalogUrunu>? _urunler;
    public static IReadOnlyList<KatalogUrunu> Urunler => _urunler ??= Sirala(J.Dizi(KokOku(), "urunler").OfType<JsonObject>().Select(KatalogUrunu.Oku)).ToList();

    public static JsonObject KokOku()
    {
        var y = EtkinYol;
        if (y != null)
        {
            try { return JsonNode.Parse(File.ReadAllText(y, Encoding.UTF8))!.AsObject(); }
            catch { /* bozuk dosya: boş katalog */ }
        }
        return new JsonObject { ["surum"] = 1, ["urunler"] = new JsonArray() };
    }

    public static void Kaydet(JsonObject kok)
    {
        File.WriteAllText(KullaniciYolu, J.Yaz(kok), new UTF8Encoding(false));
        _urunler = null;
    }

    public static void Yenile() => _urunler = null;

    /// <summary>Ürünü ekler; eskiAnahtar (ya da kendi anahtarı) katalogda varsa onun yerine yazar. Katalog dosyası kaydedilir.</summary>
    public static void UrunKaydet(KatalogUrunu u, string? eskiAnahtar = null)
    {
        var kok = KokOku();
        var liste = J.Dizi(kok, "urunler").OfType<JsonObject>().Select(KatalogUrunu.Oku).ToList();
        int i = liste.FindIndex(x => x.Anahtar == (eskiAnahtar ?? u.Anahtar));
        if (i < 0 && eskiAnahtar != null) i = liste.FindIndex(x => x.Anahtar == u.Anahtar);
        if (i >= 0) liste[i] = u; else liste.Add(u);
        var a = new JsonArray();
        foreach (var x in Sirala(liste)) a.Add(x.Json());
        kok["surum"] = 1;
        kok["guncelleme"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        kok["urunler"] = a;
        Kaydet(kok);
    }

    /// <summary>Ürünün bir tablodaki satır hafızasını yazar. Değişmediyse dosyaya dokunmaz. Döner: yazıldı mı.</summary>
    public static bool HafizaYaz(KatalogUrunu u, string tablo, JsonObject hafiza)
    {
        var eski = u.SatirHafizasi(tablo);
        if (eski != null && JsonNode.DeepEquals(eski, hafiza)) return false;
        var c = u.Cizim is null ? new JsonObject() : (JsonObject)u.Cizim.DeepClone();
        if (c["satir"] is not JsonObject s) { s = new JsonObject(); c["satir"] = s; }
        s[tablo] = hafiza.DeepClone();
        UrunKaydet(u with { Cizim = c });
        return true;
    }

    public static IEnumerable<KatalogUrunu> Sirala(IEnumerable<KatalogUrunu> u) => u
        .OrderBy(x => KategoriSira(x.Kategori)).ThenBy(x => x.Kutup.Length == 0).ThenBy(x => x.Kutup, StringComparer.Ordinal)
        .ThenBy(x => x.Deger.Length == 0)
        .ThenBy(x => SayiAnahtari(x.Deger)).ThenBy(x => x.Deger, StringComparer.CurrentCultureIgnoreCase)
        .ThenBy(x => x.Marka, StringComparer.CurrentCultureIgnoreCase).ThenBy(x => x.Kod, StringComparer.Ordinal).ThenBy(x => x.Ad, StringComparer.CurrentCultureIgnoreCase);

    static int KategoriSira(string k) { int i = Array.IndexOf(Kategoriler, k); return i < 0 ? 999 : i; }

    public static double SayiAnahtari(string s)
    {
        var m = Regex.Match(s, @"\d+(?:[.,]\d+)?");
        return m.Success && double.TryParse(m.Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : double.MaxValue;
    }

    /// <summary>Arama ve sınıflandırma için: büyük harf, Türkçe harfler ASCII'ye.</summary>
    public static string Norm(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
            sb.Append(ch switch
            {
                'ı' or 'i' or 'İ' => 'I', 'ş' or 'Ş' => 'S', 'ç' or 'Ç' => 'C', 'ğ' or 'Ğ' => 'G', 'ü' or 'Ü' => 'U', 'ö' or 'Ö' => 'O',
                '\t' or '\r' or '\n' => ' ',
                _ => char.ToUpperInvariant(ch)
            });
        return sb.ToString();
    }

    /// <summary>Yeni ürünleri ekler (aynı stok kodu ya da aynı kategori+marka+kod+değer varsa atlar), sonra sıralar.</summary>
    public static int Birlestir(JsonObject kok, IEnumerable<KatalogUrunu> yeni, string kaynak)
    {
        var mevcut = J.Dizi(kok, "urunler").OfType<JsonObject>().Select(KatalogUrunu.Oku).ToList();
        var var_ = mevcut.Select(u => u.Anahtar).ToHashSet();
        int eklenen = 0;
        foreach (var u in yeni)
            if (var_.Add(u.Anahtar)) { mevcut.Add(u); eklenen++; }
        var a = new JsonArray();
        foreach (var u in Sirala(mevcut)) a.Add(u.Json());
        kok["surum"] = 1;
        kok["kaynak"] = kaynak;
        kok["guncelleme"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        kok["urunler"] = a;
        return eklenen;
    }
}

/// <summary>Malzeme listesi (xlsx / csv) → katalog ürünleri. Kategori, değer, kod ve marka açıklamadan çıkarılır.</summary>
public static class KatalogAktarici
{
    public sealed record Sonuc(List<KatalogUrunu> Urunler, List<string> Siniflanamayan, int Toplam);

    // ---------------- dosya okuma ----------------
    public static Sonuc Oku(string dosya)
    {
        var satirlar = Path.GetExtension(dosya).ToLowerInvariant() switch
        {
            ".xlsx" or ".xlsm" => XlsxOku(dosya),
            ".csv" or ".txt" => CsvOku(dosya),
            _ => throw new InvalidOperationException("Yalnız .xlsx ve .csv dosyaları okunur.")
        };
        int bas = -1, cStok = -1, cMarka = -1, cAd = -1;
        for (int i = 0; i < Math.Min(satirlar.Count, 30) && bas < 0; i++)
        {
            cStok = cMarka = cAd = -1;
            var r = satirlar[i];
            for (int c = 0; c < r.Length; c++)
            {
                var h = Katalog.Norm(r[c]).Trim();
                if (h.Length == 0) continue;
                if (cMarka < 0 && (h.Contains("MARKA") || h.Contains("URETICI"))) cMarka = c;
                else if (cAd < 0 && (h.Contains("SISTEM KARTI") || h.Contains("ACIKLAMA") || h.Contains("MALZEME ADI") || h.Contains("URUN ADI") || h.Contains("TANIM") || h is "AD" or "URUN" or "MALZEME")) cAd = c;
                else if (cStok < 0 && (h.Contains("KOD") || h.Contains("STOK") || h.Contains("SIPARIS"))) cStok = c;
            }
            if (cAd >= 0 && (cMarka >= 0 || cStok >= 0)) bas = i;
        }
        if (bas < 0) throw new InvalidOperationException("Başlık satırı bulunamadı. Beklenen sütunlar: 'Sipariş / stok kodu', 'Marka', 'Sistem kartı / açıklama'.");

        string H(string[] r, int c) => c >= 0 && c < r.Length ? r[c].Trim() : "";
        var urunler = new List<KatalogUrunu>();
        var sinifsiz = new List<string>();
        int toplam = 0;
        for (int i = bas + 1; i < satirlar.Count; i++)
        {
            var ad = H(satirlar[i], cAd);
            if (ad.Length == 0) continue;
            toplam++;
            var u = Siniflandir(H(satirlar[i], cStok), H(satirlar[i], cMarka), ad);
            if (u is null) sinifsiz.Add(ad);
            else urunler.Add(u);
        }
        return new Sonuc(urunler, sinifsiz, toplam);
    }

    static List<string[]> XlsxOku(string dosya)
    {
        using var fs = new FileStream(dosya, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Read);
        XNamespace m = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        XNamespace r = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        XNamespace pr = "http://schemas.openxmlformats.org/package/2006/relationships";
        XDocument Belge(string ad)
        {
            var e = zip.GetEntry(ad) ?? throw new InvalidOperationException("Excel dosyası okunamadı (" + ad + " yok).");
            using var s = e.Open();
            return XDocument.Load(s);
        }
        var paylasilan = new List<string>();
        if (zip.GetEntry("xl/sharedStrings.xml") != null)
            foreach (var si in Belge("xl/sharedStrings.xml").Root!.Elements(m + "si"))
                paylasilan.Add(string.Concat(si.Descendants(m + "t").Select(t => t.Value)));
        var ilk = Belge("xl/workbook.xml").Root!.Element(m + "sheets")!.Elements(m + "sheet").First();
        var rid = (string?)ilk.Attribute(r + "id");
        var hedef = Belge("xl/_rels/workbook.xml.rels").Root!.Elements(pr + "Relationship").First(x => (string?)x.Attribute("Id") == rid).Attribute("Target")!.Value;
        var yol = hedef.StartsWith('/') ? hedef.TrimStart('/') : "xl/" + hedef;

        var sonuc = new List<string[]>();
        foreach (var row in Belge(yol).Root!.Element(m + "sheetData")!.Elements(m + "row"))
        {
            var h = new List<string>();
            foreach (var c in row.Elements(m + "c"))
            {
                var adres = (string?)c.Attribute("r");
                int col = adres != null ? SutunNo(adres) : h.Count;
                while (h.Count < col) h.Add("");
                var t = (string?)c.Attribute("t");
                var v = c.Element(m + "v")?.Value ?? "";
                string d = t switch
                {
                    "s" => int.TryParse(v, out var i) && i < paylasilan.Count ? paylasilan[i] : "",
                    "inlineStr" => string.Concat(c.Descendants(m + "t").Select(x => x.Value)),
                    "str" or "b" or "e" => v,
                    _ => v.Contains('E') && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var dv) ? dv.ToString("0.#########", CultureInfo.InvariantCulture) : v
                };
                h.Add(d);
            }
            sonuc.Add(h.ToArray());
        }
        return sonuc;
    }

    static int SutunNo(string adres)
    {
        int n = 0;
        foreach (var ch in adres)
        {
            if (ch is >= 'A' and <= 'Z') n = n * 26 + (ch - 'A' + 1);
            else break;
        }
        return n - 1;
    }

    static List<string[]> CsvOku(string dosya)
    {
        var bayt = File.ReadAllBytes(dosya);
        string metin;
        try { metin = new UTF8Encoding(false, true).GetString(bayt).TrimStart('﻿'); }
        catch (DecoderFallbackException)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            metin = Encoding.GetEncoding(1254).GetString(bayt);
        }
        var ilkSatir = metin.Split('\n')[0];
        char ayrac = new[] { ';', '\t', ',' }.OrderByDescending(c => ilkSatir.Count(x => x == c)).First();
        var sonuc = new List<string[]>();
        var hucre = new StringBuilder();
        var satir = new List<string>();
        bool tirnak = false;
        for (int i = 0; i < metin.Length; i++)
        {
            char ch = metin[i];
            if (tirnak)
            {
                if (ch == '"' && i + 1 < metin.Length && metin[i + 1] == '"') { hucre.Append('"'); i++; }
                else if (ch == '"') tirnak = false;
                else hucre.Append(ch);
            }
            else if (ch == '"') tirnak = true;
            else if (ch == ayrac) { satir.Add(hucre.ToString()); hucre.Clear(); }
            else if (ch == '\n') { satir.Add(hucre.ToString().TrimEnd('\r')); hucre.Clear(); sonuc.Add(satir.ToArray()); satir.Clear(); }
            else hucre.Append(ch);
        }
        if (hucre.Length > 0 || satir.Count > 0) { satir.Add(hucre.ToString()); sonuc.Add(satir.ToArray()); }
        return sonuc;
    }

    // ---------------- sınıflandırma ----------------
    const RegexOptions RO = RegexOptions.Compiled | RegexOptions.CultureInvariant;
    static Regex R(string p) => new(p, RO);

    static readonly Regex Haric = R(@"TERMOSTAT|EKRAN KARTI|THERMALTAKE|\bATX\b|HIZ ?AYAR|MONITOR|KLAVYE|MOUSE");

    // Sıra önemli: ilk eşleşen kategori alınır (ör. 'Röle Kaçak Akım' → kaçak akım, 'Klemens Sigortalı' → klemens).
    static readonly (string Kategori, Regex Kural)[] Kurallar =
    {
        ("aksesuar", R(@"\b3R[VT][129]9\d\d|YARDIMCI KONTAK|BARA BAGLANTI|KORUMA KAPAGI|KONTAKTOR DIYOT|ROLE ALTLIK|ROLE SOKET\b|ETIKET.*ACIL STOP|ACIL STOP.*ETIKET|STOP KONTAK|KONTAGI\b|KONTAK BLOK|\bKOPRU\b|NOTR MODUL|BUAT KUTUSU|BARIYER AYAGI")),
        ("kablo", R(@"\bKABLO(?!LU)|\bHELUKABEL|\bH0[57]V|\bLIYCY|\bCAT ?\d|\bNYAF|\bTTR\b|\bCABLE\b")),
        // "SAFETY RELAY" genel röle kuralından (\bRELAY) önce: SICK ReLy RLY3-OSSD200, UE10 / UE48
        ("güvenlik rölesi", R(@"PN[O0]Z|EMNIYET ROLE|ROLE (GUVENLIK|EMNIYET)|GUVENLIK ROLE|\bCS AR-|\bAD SR1\b|SAFETY RELAY|SICHERHEITS(SCHALTGER|RELAIS)|\bRLY3-|\bUE(10|48)-")),
        ("kaçak akım", R(@"KACAK AKIM|\b5S[VM]\d")),
        ("motor koruma", R(@"MOTOR KORUMA|TERMIK SALTER|^TERMIK\b|\b3RV\d{4}|\bGV2ME")),
        ("klemens", R(@"\bKLEMENS")),
        ("sigorta", R(@"SIGORTA|\b5S[LY]\d{4}|\bA9F\d|\bACTI9|\bOTOMAT\b|DEVRE KORUYUCU")),
        ("kontaktör", R(@"KONTAKTOR|\b3RT\d{4}|\bLC1D")),
        ("ana şalter", R(@"^SALTER\b|\bPAKO\b|\b3L[DF]\d|YUK AYIRICI|ENVERSOR|ANA SALTER")),
        ("ethernet switch", R(@"ETHERNET SWITCH|SWITCH ETHERNET|SCALANCE|\bDVS-\d|\b852-\d")),
        ("operatör paneli", R(@"\bDOP[- ]?[A-Z]?\d|\bHMI\b|HMI_|PANEL PC|OPERATOR PANEL|ENDUSTRIYEL PANEL")),
        ("PLC modülü", R(@"EK MODUL|\bDVP\d\d(SP|XP|XN|XM|SN|SM|PT|AD|DA)|\bAS\d\dA[MNP]|\b6ES7 ?(5\d\d|22\d)|\bIO KART|IO-LINK (UNIT|MASTER|MODUL|HUB|DEVICE)|IMPACT67|\bMVP12|\bEX[56]00-|\bMODUL\b.*\b(DI|DO|DIO)\d*\b|GENISLEME KART")),
        ("PLC", R(@"\bPLC\b|\bCPU\b|\bDVP\d\d|\bAS\d{3}[A-Z]|\b6ES7 ?21\d|CTH300|SIMATIC")),
        ("servo sürücü", R(@"SURUCU SERVO|SERVO SURUCU|\bASD-[AB]\d|\b6SL3210")),
        ("servo motor", R(@"MOTOR SERVO|SERVO MOTOR|\bECMA-|\b1FK\d")),
        ("invertör", R(@"INVERT|\bVFD\d|FREKANS|SINAMICS G|HIZ KONTROL")),
        ("güç kaynağı", R(@"GUC KAYNAGI|\bS8VK|\b6EP\d|\b(DRL|DRP|SDR|EDR|NDR|HDR)-\d|\bPSIM\b")),
        ("trafo", R(@"TRAFO|TRANSFORMATOR")),
        ("EMI filtre", R(@"EMI FILTRE|EMI GUC FILTRE|GUC FILTRE|FILTRE (TEK|UC) FAZLI GUC|FILTRE GUC|\bDNF\d")),
        ("ölçü aleti", R(@"AMPERMETRE|VOLTMETRE|ENERJI ANALIZ|SENTRON PAC|MULTIMETRE|SAYAC")),
        ("valf", R(@"^VANA\b|\bVANA ACIL")),
        ("acil stop", R(@"ACIL STOP|ACIL DURDURMA BUTON|\b800B-MT|\b800F[A-Z]*-?L?MT")),
        ("buton", R(@"\bBUTON|SELEKTOR|SECICI ANAHTAR|\bGQ\d\d-")),
        ("lamba", R(@"LAMBA|\bIKAZ|\bKULE\b|BUZZER|SIREN")),
        ("bariyer", R(@"BARIYER|\bMLC\d|ISIK PERDE")),
        ("kapı switchi", R(@"SWITCH KAPI|KAPI SWITCH|EMNIYET SWI|SWITCH SAFETY|SAFETY SWITCH|\bNZ1VZ|\bFR ?\d{4}\b|VF ?KEY|\bPSEN|MANDAL VF|KAPI KILIT")),
        ("konnektör", R(@"^FIS\b|^SOKET\b|\bSOKETI\b|DIN SOKET|KONNEKTOR|HARTING|EUROMAP|\bHAN ?\d|\bASDBCA|ENCODER SOKET")),
        ("sensör", R(@"SENSOR|ENDUKTIF|KAPASITIF|FOTOSEL|\bBES ?M\d|REFLEKTOR|\bXC[KS]|SWITCH CELIK|LIMIT SWITCH|SINIR ANAHTAR|ENKODER|ENCODER|BASINC ANAHTAR|ANAHTAR BASINC|\bISE\d\d|GORUNTU ISLEME|^SWITCH\b")),
        ("priz", R(@"\bPRIZ")),
        ("fan", R(@"\bFAN\b|FANLI FILTRE|FAN FILTRE")),
        ("valf", R(@"SELENOID|SOLENOID|MANIFOLD|\bVALF")),
        ("röle", R(@"\bROLE|\bG2R|\b(38|39|40|41|46|55|4C)\.\d\d\.\d|\b85[79]-\d|\b704-\d|\bRELAY|FAZ KONTROL|\bSST\b")),
        ("pano", R(@"^PANO\b|\bRITTAL|SAC PANO|^BUAT\b|^RAY (PANO|TASIYICI|YUKSELTICI)|\bDIN RAY"))
    };

    public static KatalogUrunu? Siniflandir(string stok, string marka, string ad)
    {
        ad = Regex.Replace(ad, @"\s+", " ").Trim();
        var n = Katalog.Norm(ad);
        if (Haric.IsMatch(n)) return null;
        string? kat = null;
        foreach (var (k, re) in Kurallar)
            if (re.IsMatch(n)) { kat = k; break; }
        if (kat is null) return null;
        var kod = KodBul(n);
        stok = stok.Trim();
        if (stok is "-" or "0") stok = "";
        // Stok sütununa bazen üretici kodu yazılmış (ör. 38.51.0.024.0060, 704-5004): şirket stok biçiminde değilse kod sayılır.
        if (stok.Length > 0 && !StokBicimi.IsMatch(stok))
        {
            if (kod.Length == 0) kod = Katalog.Norm(stok);
            stok = "";
        }
        var (deger, kutup) = DegerBul(kat, n, kod);
        return new KatalogUrunu(kat, deger, MarkaBul(marka, n, kod), kod, kutup, ad, stok, "");
    }

    static readonly Regex StokBicimi = R(@"^\d{4} ?\d{2} ?\d{5}$|^\d{12,14}$");

    // ---------------- üretici kodu ----------------
    static readonly Regex[] KodKurallari =
    {
        R(@"\b5S[LYVMT]\d{4}-\d(?:[A-Z]{2})?\b"),
        R(@"\b3R[VTUGHB]\d{4}-\d[A-Z]{2}\d{2}(?:-\d[A-Z]{2}\d)?"),
        R(@"\b3UG\d{4}-\d[A-Z]{2}\d{2}"),
        R(@"\b3L[DF]\d ?\d{3}-\d[A-Z]{2}\d{2}"),
        R(@"\b6ES7 ?\d{3}-\d[A-Z]{2}\d{2}-\d[A-Z]{2}\d"),
        R(@"\b6(?:EP|GK|SL|AV|AG|SE)\d{4}-\d[A-Z0-9]{2}\d{2}(?:-\d[A-Z0-9]{3})?"),
        R(@"\b1F[KL]\d{4}-\d[A-Z]{2}\d{2}-\d[A-Z]{2}\d"),
        R(@"\b(?:4NC|7KM|3VA|3VM|5ST|5TT)\d{4}-\d[A-Z0-9]{2}\d{2}(?:-\d[A-Z0-9]{3})?"),
        R(@"\bCS AR-\d{2}[A-Z]\d{3}"),
        R(@"\bAD SR1\b"),
        R(@"\bFR ?\d{4}\b"),
        R(@"\bVF ?KEY[A-Z0-9]+"),
        R(@"\bPSEN ?[A-Z]+\d[A-Z0-9.\-]*"),
        R(@"\bDVP\d{2}[A-Z]{2}\d{1,3}[A-Z]\d?"),
        R(@"\bAS\d{2,3}[A-Z0-9]*-A\b"),
        R(@"\bASD-[A-Z0-9]+(?:-[A-Z0-9]+)*"),
        R(@"\bASDBCA[A-Z0-9]+"),
        R(@"\bECMA-[A-Z0-9]+"),
        R(@"\bDOP[- ]?[A-Z]?\d{2,3}[A-Z0-9]*"),
        R(@"\bVFD\d{3}[A-Z0-9]+"),
        R(@"\bDVS-\d{3}[A-Z]\d{2}"),
        R(@"\bS8VK-[A-Z]\d{5}"),
        R(@"\b(?:DRL|DRP|SDR|EDR|NDR|HDR)-\d+V?\d*[A-Z0-9]*"),
        R(@"\bG2R-[0-9A-Z]+(?:-[0-9A-Z]+)*"),
        R(@"\bP2RF-\d{2}(?:-[A-Z]+)?"),
        R(@"\b(?:38|39|40|41|46|55|4C)\.\d\d\.\d\.\d{2,3}\.\d{4}"),
        R(@"\b(?:704|750|753|787|852|857|858|859|2002|2004|2006|2010|2016|2273|221|280|281|282|283|284)-\d{3,4}\b"),
        R(@"\b800[BFHT][A-Z0-9]*-?[A-Z0-9]+"),
        R(@"\bXB[45][- ]*[A-Z]{2}\d{3,4}"),
        R(@"\bEOS\d ?\d{3}(?: [A-Z]{1,2}\b)?"),
        R(@"\bXC[KS]-?[A-Z0-9]+"),
        R(@"\bMLC\d{3}[-A-Z0-9/]*"),
        R(@"\bA9[A-Z]\d{5}"),
        R(@"\bLC1D\d+[A-Z0-9]*"),
        R(@"\bGV2ME\d+"),
        R(@"\bBES ?M\d\d[A-Z0-9,\-]+"),
        R(@"\bBES ?\d{3}-[A-Z0-9,\-]+"),
        R(@"\b7000-\d{5}-\d{7}"),
        R(@"\bEX\d{3}-[A-Z0-9\-]+"),
        R(@"\b(?:SYJ|SY|VQC|VQ|SV|VP)\d{3,4}[-A-Z0-9]*"),
        R(@"\bGQ\d\d-[A-Z0-9/]+")
    };

    static readonly Regex Pnoz = R(@"\bPN[O0]Z ?([A-Z]{1,3}\d+(?:\.\d+)?[A-Z]?)");
    static readonly Regex Aday = R(@"[A-Z0-9]+(?:[-/.][A-Z0-9]+)+");
    static readonly Regex Aday2 = R(@"\b[A-Z]{1,5}\d{4,}[A-Z0-9]*\b");
    static readonly Regex Birim = R(@"^(?:[\d.,*X]+(?:V|A|W|KW|VA|KVA|MA|MM|MM2|VAC|VDC|HZ|MT|M|NM|INC|LT)?[/\-]?)+$");

    static string KodBul(string n)
    {
        var p = Pnoz.Match(n);
        if (p.Success)
        {
            var t = p.Groups[1].Value;
            if (t.Length > 1 && (t[0] == 'S' || t[0] == 'M') && char.IsDigit(t[1])) t = char.ToLowerInvariant(t[0]) + t[1..];
            return "PNOZ " + t;
        }
        foreach (var re in KodKurallari)
        {
            var m = re.Match(n);
            if (m.Success) return m.Value.StartsWith("XB") ? Regex.Replace(m.Value, "[- ]", "") : m.Value.Trim().TrimEnd('-', ',', '.');
        }
        foreach (Match m in Aday.Matches(n))
        {
            var t = m.Value.Trim('-', '/', '.');
            if (t.Length >= 5 && t.Any(char.IsDigit) && t.Any(char.IsLetter) && !Birim.IsMatch(t)) return t;
        }
        foreach (Match m in Aday2.Matches(n))
            if (!Birim.IsMatch(m.Value)) return m.Value;
        return "";
    }

    // ---------------- marka ----------------
    static readonly Dictionary<string, string> Markalar = new()
    {
        ["SIEMENS"] = "Siemens", ["PNOZ"] = "Pilz", ["PILZ"] = "Pilz", ["PIZZATO"] = "Pizzato", ["DELTA"] = "Delta", ["OMRON"] = "Omron",
        ["FINDER"] = "Finder", ["WAGO"] = "WAGO", ["SCHNEIDER"] = "Schneider", ["SCHNEIDER ELECTRIC"] = "Schneider", ["TELEMECANIQUE"] = "Telemecanique",
        ["ALLEN-BRADLEY"] = "Allen-Bradley", ["ALLEN BRADLEY"] = "Allen-Bradley", ["LEUZE"] = "Leuze", ["BALLUFF"] = "Balluff", ["BALLUF"] = "Balluff",
        ["SMC"] = "SMC", ["FESTO"] = "Festo", ["MURR"] = "Murr Elektronik", ["MURR ELEKTRONIK"] = "Murr Elektronik", ["HARTING"] = "Harting",
        ["HELUKABEL"] = "Helukabel", ["ONPOW"] = "Onpow", ["LEGRAND"] = "Legrand", ["BANNER"] = "Banner", ["ABB"] = "ABB", ["EATON"] = "Eaton",
        ["SICK"] = "SICK", ["PHOENIX"] = "Phoenix Contact", ["PHOENIX CONTACT"] = "Phoenix Contact", ["WEIDMULLER"] = "Weidmüller",
        ["MEAN WELL"] = "Mean Well", ["MEANWELL"] = "Mean Well", ["IFM"] = "ifm", ["KEYENCE"] = "Keyence", ["RITTAL"] = "Rittal", ["DIGITUS"] = "Digitus",
        ["REER"] = "Reer", ["EMAS"] = "Emas", ["MINDMAN"] = "Mindman", ["RS AUTOMATION"] = "RS Automation", ["AERODEV"] = "Aerodev", ["TURCK"] = "Turck",
        ["CARLO GAVAZZI"] = "Carlo Gavazzi", ["SCHMALZ"] = "Schmalz", ["EUCHNER"] = "Euchner", ["COGNEX"] = "Cognex", ["GIMATIC"] = "Gimatic",
        ["KRAUS & NAIMER"] = "Kraus & Naimer", ["KRAUS&NAIMER"] = "Kraus & Naimer", ["TP-LINK"] = "TP-Link", ["TP LINK"] = "TP-Link", ["AUTONICS"] = "Autonics",
        ["PEPPERL+FUCHS"] = "Pepperl+Fuchs", ["YASKAWA"] = "Yaskawa", ["MITSUBISHI"] = "Mitsubishi", ["LAPP"] = "Lapp", ["WEIDMÜLLER"] = "Weidmüller",
        ["ROCKWELL"] = "Allen-Bradley", ["ROCKWELL AUTOMATION"] = "Allen-Bradley"
    };

    /// <summary>Bilinen marka adları ve doğru yazımları (EPLAN ürün listesindeki yazım hatalarını düzeltmek için): MURR → Murr Elektronik.</summary>
    public static IEnumerable<KeyValuePair<string, string>> BilinenMarkalar => Markalar;

    static readonly (Regex Kural, string Marka)[] MarkaKurallari =
    {
        (R(@"^(5S|3R|3L|3U|6ES7|6EP|6GK|6SL|6AV|1F[KL]|4NC|7KM|3VA)"), "Siemens"),
        (R(@"^(PNOZ|PSEN)"), "Pilz"),
        (R(@"^(CS AR|FR ?\d|VF ?KEY)"), "Pizzato"),
        (R(@"^(DVP|AS\d|ASD|ECMA|DOP|VFD|DVS)"), "Delta"),
        (R(@"^(S8VK|G2R|P2RF)"), "Omron"),
        (R(@"^(38|39|40|41|46|55|4C)\.\d\d\."), "Finder"),
        (R(@"^(704|750|753|787|852|857|858|859|2002|2004|2006|2010|2016|2273|221|280|281|282|283|284)-"), "WAGO"),
        (R(@"^800"), "Allen-Bradley"),
        (R(@"^XC[KS]"), "Telemecanique"),
        (R(@"^(A9|LC1D|GV2|XB[45])"), "Schneider"),
        (R(@"^(DRL|DRP|SDR|EDR|NDR|HDR)-"), "Mean Well"),
        (R(@"^MLC"), "Leuze"),
        (R(@"^BES"), "Balluff"),
        (R(@"^7000-"), "Murr Elektronik"),
        (R(@"^(EX\d|SY|VQ)"), "SMC"),
        (R(@"^GQ\d"), "Onpow"),
        (R(@"^(CSD\d[_-]|APM-[A-Z])"), "RS Automation"),
        (R(@"^I(S|SS) ?\d{3}[A-Z]{2}/"), "Leuze"),
        (R(@"^ICB\d"), "Carlo Gavazzi"),
        (R(@"^XCM[DN]"), "Telemecanique"),
        (R(@"^(LRD|LC1|LAD)\d"), "Schneider")
    };

    static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>
    /// Delta model kodundan giriş / çıkış sayısı (kod metnin içinde de olabilir, ör. "Delta AS228P-A"). Tanınmayan kod → "".
    /// DVP: DVP16SP11T → "8 DI / 8 DO", DVP16SP11R → "8 DI / 8 DO röle", DVP08SM11N → "8 DI", DVP16SN11T → "16 DO", DVP28SV11T → "CPU 16 DI / 12 DO".
    /// AS: AS228P-A → "CPU 16 DI / 12 DO", AS332T-A → "CPU 16 DI / 16 DO", AS16AP11P-A → "8 DI / 8 DO", AS16AM10N-A → "16 DI", AS16AN01T-A → "16 DO".
    /// </summary>
    public static string PlcNoktalari(string kod)
    {
        var k = kod.Trim().ToUpperInvariant();
        var a = Regex.Match(k, @"(?<![A-Z0-9])AS(\d\d)A([MNP])\d\d([NTPR])?");
        if (a.Success)
        {
            int an = int.Parse(a.Groups[1].Value);
            string ar = a.Groups[3].Value == "R" ? " röle" : "";
            return a.Groups[2].Value switch { "M" => $"{an} DI", "N" => $"{an} DO{ar}", _ => $"{an / 2} DI / {an / 2} DO{ar}" };
        }
        var c = Regex.Match(k, @"(?<![A-Z0-9])AS(228|332)([TPR])");
        if (c.Success) return (c.Groups[1].Value == "228" ? "CPU 16 DI / 12 DO" : "CPU 16 DI / 16 DO") + (c.Groups[2].Value == "R" ? " röle" : "");
        var m = Regex.Match(k, @"(?<![A-Z0-9])DVP(\d\d)(SP|SM|SN|SV|SS2|SA2|SE|SX2)\d*([RT])?");
        if (!m.Success) return "";
        int n = int.Parse(m.Groups[1].Value);
        string role = m.Groups[3].Value == "R" ? " röle" : "";
        return (m.Groups[2].Value, n) switch
        {
            ("SP", _) => $"{n / 2} DI / {n / 2} DO{role}",
            ("SM", _) => $"{n} DI",
            ("SN", _) => $"{n} DO{role}",
            ("SV", 28) => $"CPU 16 DI / 12 DO{role}",
            ("SS2", 14) => $"CPU 8 DI / 6 DO{role}",
            ("SA2", 12) or ("SE", 12) => $"CPU 8 DI / 4 DO{role}",
            ("SX2", 20) => $"CPU 8 DI / 6 DO{role}",
            _ => ""
        };
    }

    /// <summary>Üretici kodundan (bulunamazsa belge metninden) marka tahmini.</summary>
    public static string MarkaTahmin(string kod, string metin = "")
    {
        var nk = Katalog.Norm(kod).Trim();
        foreach (var (re, v) in MarkaKurallari)
            if (re.IsMatch(nk)) return v;
        return MarkaBul("", Katalog.Norm(metin.Length > 4000 ? metin[..4000] : metin), nk);
    }

    /// <summary>Metindeki üretici kodu (bulunamazsa boş).</summary>
    public static string KodTahmin(string metin) => KodBul(Katalog.Norm(metin));

    static string MarkaBul(string marka, string n, string kod)
    {
        var m = Katalog.Norm(marka).Trim();
        if (m is "" or "-" or "BILINMIYOR" or "OTOMASYON")
        {
            foreach (var (k, v) in Markalar)
                if (k.Length > 3 && Regex.IsMatch(n, @"\b" + Regex.Escape(k) + @"\b")) return v;
            if (n.Contains("ALLENBRADLEY")) return "Allen-Bradley";
            foreach (var (re, v) in MarkaKurallari)
                if (re.IsMatch(kod)) return v;
            return "";
        }
        if (Markalar.TryGetValue(m, out var g)) return g;
        return string.Join(" ", marka.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.Length <= 3 ? w.ToUpper(Tr) : char.ToUpper(w[0], Tr) + w[1..].ToLower(Tr)));
    }

    // ---------------- değer (akım, ayar aralığı, güç …) ----------------
    static readonly Regex Amper = R(@"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*A\b");

    static string Sayi(string s) => double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d)
        ? d.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',') : s;

    // Siemens 3RV2011-xxA10 ayar aralıkları (A)
    static readonly Dictionary<string, string> Rv = new()
    {
        ["0AA"] = "0,11…0,16", ["0BA"] = "0,14…0,2", ["0CA"] = "0,18…0,25", ["0DA"] = "0,22…0,32", ["0EA"] = "0,28…0,4", ["0FA"] = "0,35…0,5",
        ["0GA"] = "0,45…0,63", ["0HA"] = "0,55…0,8", ["0JA"] = "0,7…1", ["0KA"] = "0,9…1,25", ["1AA"] = "1,1…1,6", ["1BA"] = "1,4…2",
        ["1CA"] = "1,8…2,5", ["1DA"] = "2,2…3,2", ["1EA"] = "2,8…4", ["1FA"] = "3,5…5", ["1GA"] = "4,5…6,3", ["1HA"] = "5,5…8",
        ["1JA"] = "7…10", ["1KA"] = "9…12,5", ["4AA"] = "10…16"
    };

    // Siemens 3RT20 kontaktör AC-3 400 V güçleri (kW)
    static readonly Dictionary<string, string> Rt = new()
    {
        ["15"] = "3", ["16"] = "4", ["17"] = "5,5", ["18"] = "7,5", ["23"] = "4", ["24"] = "5,5", ["25"] = "7,5", ["26"] = "11", ["27"] = "15", ["28"] = "18,5"
    };

    static (string Deger, string Kutup) DegerBul(string kat, string n, string kod)
    {
        string A() { var m = Amper.Match(n); return m.Success ? Sayi(m.Groups[1].Value) : ""; }
        string Guc()
        {
            var m = Regex.Match(n, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*(KW|W)\b");
            return m.Success ? Sayi(m.Groups[1].Value) + (m.Groups[2].Value == "KW" ? " kW" : " W") : "";
        }
        switch (kat)
        {
            case "sigorta":
            {
                string kar = "", kutup = "", amp = "";
                var m = Regex.Match(kod, @"^5S[LY]\d(\d)(\d\d)-(\d)");
                if (m.Success)
                {
                    kutup = m.Groups[1].Value switch { "1" => "1", "2" => "2", "3" => "3", "4" => "4", "5" => "1+N", "6" => "3+N", _ => "" };
                    amp = int.Parse(m.Groups[2].Value).ToString(CultureInfo.InvariantCulture);
                    kar = m.Groups[3].Value switch { "6" => "B", "7" => "C", "8" => "D", _ => "" };
                }
                if (amp.Length == 0) amp = A();
                if (kar.Length == 0) { var t = Regex.Match(n, @"\bTIP ?([BCD])\b|\b([BCD]) ?TIPI\b"); if (t.Success) kar = t.Groups[1].Value + t.Groups[2].Value; }
                if (kutup.Length == 0)
                {
                    if (Regex.IsMatch(n, @"3P ?\+ ?1?N|\d[*X]\d+ ?A ?\+ ?N")) kutup = "3+N";
                    else if (Regex.IsMatch(n, @"TRIFAZE|UC FAZ|\b3P\b|\b3[*X]\d")) kutup = "3";
                    else if (Regex.IsMatch(n, @"1P ?\+ ?1?N")) kutup = "1+N";
                    else if (Regex.IsMatch(n, @"\b2P\b|\b2[*X]\d")) kutup = "2";
                    else if (Regex.IsMatch(n, @"\b1P\b|\b1[*X]\d")) kutup = "1";
                }
                return (amp.Length == 0 ? "" : kar.Length > 0 ? kar + amp : amp + " A", kutup);
            }
            case "motor koruma":
            {
                var m = Regex.Match(n, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*A?\s*-\s*(\d+(?:[.,]\d+)?)\s*A\b");
                if (m.Success) return (Sayi(m.Groups[1].Value) + "…" + Sayi(m.Groups[2].Value) + " A", "3");
                var k = Regex.Match(kod, @"^3RV2\d11-(\d[A-K]A)\d\d");
                return (k.Success && Rv.TryGetValue(k.Groups[1].Value, out var r) ? r + " A" : "", "3");
            }
            case "kontaktör":
            {
                var g = Guc();
                if (g.Length == 0) { var k = Regex.Match(kod, @"^3RT20(\d\d)"); if (k.Success && Rt.TryGetValue(k.Groups[1].Value, out var kw)) g = kw + " kW"; }
                return (g, "3");
            }
            case "kaçak akım":
            {
                var ma = Regex.Match(n, @"(\d+)\s*MA\b");
                string amp = A(), mA = ma.Success ? ma.Groups[1].Value : "";
                var kutup = Regex.IsMatch(n, @"3P ?\+ ?1?N|3 ?FAZ|\b4P\b") ? "3+N" : Regex.IsMatch(n, @"1P ?\+ ?1?N|1 ?FAZ|\b2P\b") ? "1+N" : "";
                // Siemens 5SV4/5SV5/5SM1: 5SV4 [hassasiyet][kutup][akım]-x  (ör. 5SV4312-0 = 30 mA, 1P+N, 25 A)
                var k = Regex.Match(kod, @"^5S[VM]\d(\d)(\d)(\d)-");
                if (k.Success)
                {
                    if (mA.Length == 0) mA = k.Groups[1].Value switch { "1" => "10", "3" => "30", "6" => "300", _ => "" };
                    if (kutup.Length == 0) kutup = k.Groups[2].Value switch { "1" => "1+N", "4" => "3+N", _ => "" };
                    if (amp.Length == 0) amp = k.Groups[3].Value switch { "1" => "16", "2" => "25", "4" => "40", "6" => "63", _ => "" };
                }
                var d = (amp.Length > 0 ? amp + " A" : "") + (mA.Length > 0 ? " " + mA + " mA" : "");
                return (d.Trim(), kutup);
            }
            case "ana şalter":
            {
                var amp = A();
                var k = Regex.Match(kod, @"^3LD2(\d)");
                if (amp.Length == 0 && k.Success) amp = k.Groups[1].Value switch { "0" => "16", "1" => "25", "2" => "32", "5" => "63", _ => "" };
                return (amp.Length > 0 ? amp + " A" : "", "");
            }
            case "güvenlik rölesi":
                return (kod, "");
            case "servo sürücü":
            {
                var g = Guc();
                var k = Regex.Match(kod, @"^ASD-[AB]\d-(\d\d)\d\d");
                if (g.Length == 0 && k.Success) g = ServoGuc(k.Groups[1].Value);
                return (g, "");
            }
            case "servo motor":
            {
                var g = Guc();
                var k = Regex.Match(kod, @"^ECMA-[A-Z]\d\d\d(\d\d)");
                if (g.Length == 0 && k.Success) g = ServoGuc(k.Groups[1].Value);
                return (g, "");
            }
            case "invertör":
            {
                var g = Guc();
                var k = Regex.Match(kod, @"^VFD(\d{3})");
                if (g.Length == 0 && k.Success) g = k.Groups[1].Value == "007" ? "0,75 kW" : Sayi((int.Parse(k.Groups[1].Value) / 10.0).ToString(CultureInfo.InvariantCulture)) + " kW";
                return (g, "");
            }
            case "güç kaynağı":
            {
                var v = Regex.Match(n, @"(?<![\d.,])(\d+)\s*V(?:DC)?\b");
                var w = Regex.Match(n, @"(?<![\d.,])(\d+)\s*W\b");
                var s8 = Regex.Match(kod, @"^S8VK-[A-Z](\d{3})(\d\d)");
                var mw = Regex.Match(kod, @"-(\d+)V(\d+)W");
                string vs = v.Success ? v.Groups[1].Value : s8.Success ? int.Parse(s8.Groups[2].Value).ToString(CultureInfo.InvariantCulture) : mw.Success ? mw.Groups[1].Value : "";
                string ak = A();
                string ws = w.Success ? w.Groups[1].Value : s8.Success ? int.Parse(s8.Groups[1].Value).ToString(CultureInfo.InvariantCulture) : mw.Success ? mw.Groups[2].Value : "";
                var d = (vs.Length > 0 ? vs + " V " : "") + (ak.Length > 0 ? ak + " A" : ws.Length > 0 ? ws + " W" : "");
                return (d.Trim(), "");
            }
            case "trafo":
            {
                var m = Regex.Match(n, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*(K?VA)\b");
                if (m.Success) return (Sayi(m.Groups[1].Value) + (m.Groups[2].Value == "KVA" ? " kVA" : " VA"), "");
                var t = Regex.Match(n, @"\b(\d+/\d+)\b");
                return (t.Success ? t.Groups[1].Value + " A" : "", "");
            }
            case "PLC":
            case "PLC modülü":
            {
                var di = Regex.Match(n, @"(\d+)\s*\*?\s*(DIJITAL GIRIS|GIRIS|DI\b)|\bDI ?(\d+)\b");
                var dout = Regex.Match(n, @"(\d+)\s*\*?\s*(TRANSISTOR CIKIS|ROLE CIKIS|CIKIS|DO\b)|\bDO ?(\d+)\b");
                var p = new List<string>();
                if (di.Success) p.Add((di.Groups[1].Value + di.Groups[3].Value) + " DI");
                if (dout.Success) p.Add((dout.Groups[1].Value + dout.Groups[3].Value) + " DO");
                if (p.Count == 0 && Regex.IsMatch(n, @"\bCPU\b")) p.Add("CPU");
                return (p.Count > 0 ? string.Join(" / ", p) : PlcNoktalari(kod), "");
            }
            case "operatör paneli":
            {
                var m = Regex.Match(n, @"(\d+(?:[.,]\d+)?)\s*(INC|INCH|"")");
                if (m.Success) return (Sayi(m.Groups[1].Value) + "\"", "");
                var k = Regex.Match(kod, @"^DOP[- ]?(?:1(\d\d)|B(\d\d))");
                if (!k.Success) return ("", "");
                var s = k.Groups[1].Value + k.Groups[2].Value;
                return ((s == "03" ? "4,3" : int.Parse(s).ToString(CultureInfo.InvariantCulture)) + "\"", "");
            }
            case "kablo":
            {
                var m = Regex.Match(n, @"(\d+)\s*[*X]\s*(\d+(?:[.,]\d+)?)\s*MM");
                if (m.Success) return (m.Groups[1].Value + "x" + Sayi(m.Groups[2].Value) + " mm²", "");
                var g = Regex.Match(n, @"\b(\d+)G(\d+(?:[.,]\d+)?)\b");
                if (g.Success) return (g.Groups[1].Value + "G" + Sayi(g.Groups[2].Value), "");
                var c = Regex.Match(n, @"\bCAT ?(\d[A-Z]?)\b");
                return (c.Success ? "CAT" + c.Groups[1].Value : "", "");
            }
            case "klemens":
            {
                var m = Regex.Match(n, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*MM");
                return (m.Success ? Sayi(m.Groups[1].Value) + " mm²" : "", "");
            }
            case "ethernet switch":
            {
                var m = Regex.Match(n, @"(\d+)\s*(?:PORT|X ?RJ45)");
                return (m.Success ? m.Groups[1].Value + " port" : "", "");
            }
            case "röle":
            case "buton":
            case "lamba":
            case "valf":
            {
                var v = Regex.Match(n, @"(?<![\d.,])(\d+)\s*V\s*(AC|DC)?\b");
                if (v.Success) return (v.Groups[1].Value + " V" + (v.Groups[2].Success && v.Groups[2].Value.Length > 0 ? " " + v.Groups[2].Value : ""), "");
                // Finder: 46.61.9.024.0040 → 9 = DC bobin, 024 = 24 V. 38 serisi veri sayfası (sipariş kodu, "Coil version"):
                // 0 = AC (50/60 Hz)/DC, 7 = hassas DC, 8 = AC; tek istisna 38 serisinde 0.240 = 220 V yalnız DC.
                var f = Regex.Match(kod, @"^(38|39|40|41|46|55|4C)\.\d\d\.(\d)\.(\d{2,3})\.");
                if (!f.Success) return ("", "");
                if (f.Groups[1].Value == "38" && f.Groups[2].Value == "0" && f.Groups[3].Value == "240") return ("220 V DC", "");
                return (int.Parse(f.Groups[3].Value) + " V " + (f.Groups[2].Value switch { "8" => "AC", "0" => "AC/DC", _ => "DC" }), "");
            }
            default:
                return ("", "");
        }
    }

    static string ServoGuc(string s) => s switch
    {
        "01" => "100 W", "02" => "200 W", "04" => "400 W", "07" => "750 W", "10" => "1 kW", "15" => "1,5 kW", "20" => "2 kW", "30" => "3 kW", _ => ""
    };
}
