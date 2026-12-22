using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace ElektrikProjeOlusturucu;

/// <summary>
/// EPLAN'dan basılmış PDF projesini (Akım şablonu: ADRESS / SIGNALS / CABLE COLOUR satırlı G/Ç sayfaları, ürün listesi,
/// bağlantı tabloları) okuyup düzenlenebilir proje verisine çevirir. Tamamen yerel: metin PdfPig ile konumlarıyla okunur,
/// bilgiler kurallarla bulunur.
/// Aktarılanlar: kapak bilgileri, PLC giriş / çıkış listeleri, PLC modülleri ve HMI, ürün listesi → cihaz listesi,
/// fiş / kablo bağlantı tabloları; güç devresi sayfalarından motorlar, ana besleme, sigortalı devreler ve servo eksenleri
/// (EplanGucOkuyucu.cs). Tablolara tam okunamayan sayfalar (pano görünüşü, güvenlik …) antetsiz görüntüleriyle görsel sayfa
/// olarak eklenir; bilgi kaybolmaz.
/// </summary>
static partial class EplanAktarici
{
    // Kelime: sayfa A3 yatay ölçeğine (1191 × 842 pt) getirilmiş, y yukarıdan aşağı.
    sealed record K(string T, double X0, double X1, double Y0, double Y1)
    {
        public double Xm => (X0 + X1) / 2;
        public double Ym => (Y0 + Y1) / 2;
        public string N { get; } = Katalog.Norm(T);
    }

    sealed class Sayfa
    {
        public int Sira;            // PDF'teki sıra (1'den)
        public string No = "";      // antetteki sayfa no (ör. 3.a)
        public string Baslik = "";  // antetteki sayfa başlığı
        public List<K> Kel = new();
        public double AntetY = 842; // antetin başladığı y (ölçekli); antet yoksa sayfa sonu
        public string Tur = "";     // kapak, gc, urun, fis, renk, atla, gorsel
    }

    public sealed class Sonuc
    {
        public required JsonObject Proje { get; init; }
        public List<string> Rapor { get; } = new();
        public int Giris, Cikis, Cihaz, Fis, Modul, Gorsel, Sayfa, Motor, Servo, Devre, Sinyal, CizimdenCihaz, KodsuzBenzer, KodsuzEklenmeyen;
    }

    const double GEN = 1191, YUK = 842;
    static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    const RegexOptions RO = RegexOptions.Compiled | RegexOptions.CultureInvariant;

    // PLC adresi: Delta X0 / Y17, Delta AS X0.15, Siemens I0.0 / Q1.7 / %I0.0, Almanca E0.0 / A0.0 (I / Q / E / A yalnız noktalı: Q1, A1 cihaz BMK'sıdır)
    static readonly Regex AdresRe = new(@"^%?(?:[XY]\d{1,4}(?:\.\d{1,2})?|[IQEA]\d{1,4}\.\d{1,2})$", RO);
    static readonly Regex ModEtiketRe = new(@"^(CPU[-_ ]?)?D[IOQ][-_ ]?(\d+)(?:[-_]\d+)?$", RO);
    static readonly Regex ModelRe = new(@"^(DVP\d\d[A-Z0-9]+|AS\d{2,3}[A-Z0-9]*(-A)?|6ES7[0-9A-Z\-]+|FX\d[A-Z0-9\-]+|CP1[A-Z0-9\-]+|TM\d[A-Z0-9]+|SIOA\d+|CJ\d[A-Z0-9\-]+)$", RO);
    static readonly Regex BmkRe = new(@"^-?\d{0,3}[A-Z]{1,4}\d{1,3}(?:\.\d+)?$", RO);
    static readonly Regex CaprazRef = new(@"^/?\d+(\.[a-z0-9]+)*:[A-F]$|^/$", RO | RegexOptions.IgnoreCase);

    // Akım projelerinde fiş damar sırası (sema.html FIS_RENK ile aynı); aynıysa renk boş bırakılır (otomatik)
    static readonly string[] FisRenk =
    {
        "KAHVERENGİ (BN)", "BEYAZ (WH)", "SARI (YE)", "YEŞİL (GN)", "MAVİ (BU)", "SİYAH (BK)", "KIRMIZI (RD)", "MOR (VT)", "GRİ (GY)", "PEMBE (PK)",
        "KIRMIZI_MAVİ (RD_BU)", "KAHVE_YEŞİL (BN_GN)", "GRİ_PEMBE (GY_PK)", "BEYAZ_YEŞİL (WH_GN)", "BEYAZ_SİYAH (WH_BK)", "BEYAZ_SARI (WH_YE)", "BEYAZ_KIRMIZI (WH_RD)",
        "BEYAZ_GRİ (WH_GY)", "BEYAZ_PEMBE (WH_PK)", "BEYAZ_MAVİ (WH_BU)", "KAHVE_PEMBE (BN_PK)", "KAHVE_MAVİ (BN_BU)", "KAHVE_SARI (BN_YE)", "KAHVE_GRİ (BN_GY)"
    };

    // EPLAN parça numarası önekleri (ör. SIE.3RV2011-0HA10, PXC.2961105)
    static readonly Dictionary<string, string> Onekler = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SIE"] = "Siemens", ["SE"] = "Schneider", ["SCH"] = "Schneider", ["OMR"] = "Omron", ["FIN"] = "Finder", ["PXC"] = "Phoenix Contact",
        ["WAG"] = "WAGO", ["WAGO"] = "WAGO", ["PIL"] = "Pilz", ["PILZ"] = "Pilz", ["RIT"] = "Rittal", ["MW"] = "Mean Well", ["LEU"] = "Leuze",
        ["SICK"] = "SICK", ["SIC"] = "SICK", ["FES"] = "Festo", ["SMC"] = "SMC", ["DEL"] = "Delta", ["DELTA"] = "Delta", ["ABB"] = "ABB",
        ["LEG"] = "Legrand", ["EAT"] = "Eaton", ["ETN"] = "Eaton", ["MOE"] = "Eaton", ["OEZ"] = "OEZ", ["WEI"] = "Weidmüller", ["MUR"] = "Murr Elektronik",
        ["BAL"] = "Balluff", ["BAN"] = "Banner", ["IFM"] = "ifm", ["KEY"] = "Keyence", ["HAR"] = "Harting", ["LAP"] = "Lapp", ["HEL"] = "Helukabel",
        ["TEL"] = "Telemecanique", ["AB"] = "Allen-Bradley", ["RA"] = "Allen-Bradley", ["MIT"] = "Mitsubishi", ["MEL"] = "Mitsubishi"
    };

    // =====================================================================================================
    /// <summary>
    /// PDF'i okur, proje verisini kurar ve görsel sayfaları <paramref name="projeKlasoru"/>\gorseller altına PNG olarak yazar.
    /// <paramref name="bos"/>: boş proje şablonu (bos_proje.json); üzerine yazılır.
    /// </summary>
    public static Sonuc Aktar(string pdf, string projeKlasoru, JsonObject bos, bool gorselEkle = true, IProgress<string>? ilerleme = null)
    {
        ilerleme?.Report("PDF okunuyor…");
        var sayfalar = SayfalariOku(pdf);
        var p = bos;
        var s = new Sonuc { Proje = p, Sayfa = sayfalar.Count };
        foreach (var sf in sayfalar) sf.Tur = Siniflandir(sf);

        // 1) Ürün listesi (G/Ç cihazlarını tanımak için önce)
        ilerleme?.Report("Ürün listesi okunuyor…");
        var cihazlar = new List<JsonObject>();
        foreach (var sf in sayfalar.Where(x => x.Tur == "urun")) cihazlar.AddRange(UrunListesiOku(sf));
        var parca = new Dictionary<string, JsonObject>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in cihazlar)
        {
            var b = J.Oku(c, "bmk");
            if (b.Length > 0) parca.TryAdd(b, c);
            foreach (var t in BmkAc(b, Adet(c))) parca.TryAdd(t, c);   // "F1-F3" → F1 F2 F3, "X22 X37"
        }
        int listede = cihazlar.Count;
        // 1b) Çizimde olup ürün listesinde olmayan malzemeler (etiketin bilgi bloğundaki marka / kod)
        ilerleme?.Report("Çizimdeki malzemeler okunuyor…");
        var (cizimden, cizimUyari, benzerle, kodsuzEklenmeyen) = CizimMalzemeleriEkle(sayfalar, cihazlar, parca);

        // 2) Fiş / kablo bağlantı tabloları
        var fisler = new List<JsonObject>();
        foreach (var sf in sayfalar.Where(x => x.Tur == "fis"))
            if (FisOku(sf) is { } f) fisler.Add(f);
        var fisBmk = fisler.Select(f => J.Oku(f, "bmk")).Where(b => b.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // 3) PLC giriş / çıkış sayfaları
        ilerleme?.Report("PLC giriş / çıkış sayfaları okunuyor…");
        var gc = sayfalar.Where(x => x.Tur == "gc").Select(x => GcOku(x, parca, fisBmk)).OfType<GcSayfa>().ToList();

        // 3b) Güç devresi sayfaları: motorlar, ana besleme, sigortalı devreler, servo eksenleri
        ilerleme?.Report("Güç devresi sayfaları okunuyor…");
        var guc = GucOku(sayfalar, parca, gc);

        // 4) Kapak ve antet
        var kapak = sayfalar.FirstOrDefault(x => x.Tur == "kapak");
        var kb = kapak is null ? new Dictionary<string, string>() : KapakOku(kapak);
        var (cizen, kontrolEden) = AntetKisileri(sayfalar);

        // ---------------- proje verisi ----------------
        var meta = J.Nesne(p, "meta");
        string Kb(string k) => kb.TryGetValue(k, out var v) ? v : "";
        if (Kb("proje").Length > 0) meta["proje"] = Kb("proje");
        meta["projeNo"] = Kb("projeNo").Length > 0 ? Kb("projeNo") : Path.GetFileNameWithoutExtension(pdf);
        if (Kb("rev").Length > 0) meta["rev"] = Kb("rev");
        var tarih = Kb("duzenleme").Length > 0 ? Kb("duzenleme") : Kb("olusturma");
        if (tarih.Length > 0) meta["tarih"] = tarih;
        if (cizen.Length > 0) meta["hazirlayan"] = cizen;
        if (kontrolEden.Length > 0) meta["kontrol"] = kontrolEden;
        meta["durum"] = "TASLAK";
        meta["kaynaklar"] = "EPLAN PDF: " + Path.GetFileName(pdf);

        // PLC, modüller, HMI
        var plc = J.Nesne(p, "plc");
        var giris = new JsonArray();
        var cikis = new JsonArray();
        var gorulen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var g in gc)
            foreach (var r in g.Satirlar)
            {
                if (!gorulen.Add(r.Adr)) continue;
                var o = new JsonObject
                {
                    ["adr"] = r.Adr, ["tel"] = r.Adr, ["sembol"] = "", ["aciklama"] = r.Aciklama, ["cihaz"] = r.Cihaz,
                    ["tur"] = r.Giris ? GirisTuru(r, parca) : CikisTuru(r, parca)
                };
                if (r.Giris) o["cihazYer"] = "";
                o["cihazTip"] = r.Cihaz.Length > 0 && parca.TryGetValue(r.Cihaz, out var pc) ? (J.Oku(pc, "uretici") + " " + J.Oku(pc, "tip")).Trim() : "";
                o["eskiAdr"] = "";
                (r.Giris ? giris : cikis).Add(o);
            }
        p["plcIn"] = giris;
        p["plcOut"] = cikis;
        s.Giris = giris.Count;
        s.Cikis = cikis.Count;

        var moduller = ModulleriKur(gc, cihazlar);
        if (moduller.Count > 0)
        {
            var cpu = moduller.FirstOrDefault(m => J.Oku(m, "tur").StartsWith("CPU", StringComparison.OrdinalIgnoreCase));
            if (cpu != null)
            {
                var model = J.Oku(cpu, "model");
                var marka = KatalogAktarici.MarkaTahmin(model);
                plc["model"] = (marka.Length > 0 ? marka + " " : "") + model;
                plc["bmk"] = J.Oku(cpu, "bmk");
            }
            var arr = new JsonArray();
            foreach (var m in moduller) arr.Add(m);
            plc["moduller"] = arr;
            s.Modul = moduller.Count;
        }
        var gOrtak = gc.Where(g => g.Giris).SelectMany(g => g.Ortaklar).Distinct().ToList();
        var cOrtak = gc.Where(g => !g.Giris).SelectMany(g => g.Ortaklar).Distinct().ToList();
        if (gOrtak.Count > 0) plc["girisOrtak"] = string.Join(", ", gOrtak);
        if (cOrtak.Count > 0) plc["cikisOrtaklar"] = string.Join(", ", cOrtak);
        var hmi = cihazlar.FirstOrDefault(c => Kategori(c) == "operatör paneli");
        if (hmi != null)
        {
            plc["hmiBmk"] = J.Oku(hmi, "bmk");
            plc["hmiModel"] = (J.Oku(hmi, "uretici") + " " + J.Oku(hmi, "tip")).Trim();
        }

        // Cihaz listesi, fişler
        var dev = new JsonArray();
        foreach (var c in cihazlar) { c.Remove("_kat"); dev.Add(c); }
        p["devices"] = dev;
        s.Cihaz = dev.Count;
        var fa = new JsonArray();
        foreach (var f in fisler) fa.Add(f);
        p["fisler"] = fa;
        s.Fis = fisler.Count;
        p["renkTablosu"] = sayfalar.Any(x => x.Tur == "renk") || J.Bool(p, "renkTablosu");

        // Besleme: kapaktaki çalışma gerilimi. Sayfanın geri kalanı programın varsayılanıdır (orijinal güç sayfaları görsel olarak eklenir).
        var ger = Kb("gerilim");
        var bes = J.Nesne(p, "besleme");
        if (ger.Length > 0)
        {
            var v = Regex.Match(ger, @"\d{3}");
            bool ucFaz = v.Success && int.Parse(v.Value) >= 340 || Regex.IsMatch(ger, @"3\s*~|3\s*FAZ|3P", RegexOptions.IgnoreCase);
            var hz = Regex.Match(ger, @"\d+\s*Hz", RegexOptions.IgnoreCase);
            bes["faz"] = ucFaz ? "3" : "1";
            if (v.Success) bes["gerilim"] = v.Value + " VAC";
            bes["girisSatir1"] = "Şebeke " + (ucFaz ? "3~ " : "1~ ") + (v.Success ? v.Value + " V" : ger) + (hz.Success ? " " + Regex.Replace(hz.Value, @"\s*Hz", " Hz", RegexOptions.IgnoreCase) : "");
            if (ucFaz)
            {
                bes["kacakAkimSatir1"] = "Kaçak akım rölesi 3P+N";
                bes["girisKabloTip"] = "";
            }
        }
        if (guc.UcFaz && J.Oku(bes, "faz") != "3")
        {
            // kapakta gerilim yok ya da tek faz yazıyor; güç sayfalarında L3 barası ya da 3~ motor var
            bes["faz"] = "3";
            bes["gerilim"] = "400 VAC";
            bes["girisSatir1"] = "Şebeke 3~ 400 V";
            bes["kacakAkimSatir1"] = "Kaçak akım rölesi 3P+N";
            bes["girisKabloTip"] = "";
        }
        // Ana şalter, kaçak akım: güç sayfasından. Sayfada kaçak akım yoksa programın varsayılanı (-F1) çizilmez.
        if (guc.AnaSalter is { } asw)
        {
            bes["anaSalterBmk"] = asw.Bmk;
            bes["anaSalterSatir1"] = "Ana şalter" + (asw.Deger.Length > 0 ? " " + asw.Deger : "");
            bes["anaSalterSatir2"] = asw.MarkaKod;
        }
        if (guc.KacakAkim is { } rcd)
        {
            bes["kacakAkimBmk"] = rcd.Bmk;
            var rk = rcd.Kutup is "3+N" ? " 3P+N" : rcd.Kutup is "1+N" ? " 1P+N" : J.Oku(bes, "faz") == "3" ? " 3P+N" : " 1P+N";
            bes["kacakAkimSatir1"] = "Kaçak akım rölesi" + rk;
            bes["kacakAkimSatir2"] = string.Join(" · ", new[] { rcd.MarkaKod, rcd.Deger }.Where(x => x.Length > 0));
        }
        else if (guc.BeslemeOkundu)
        {
            bes["kacakAkimBmk"] = "";
            bes["kacakAkimSatir1"] = "";
            bes["kacakAkimSatir2"] = "";
        }
        if (guc.BeslemeNot.Count > 0) bes["not"] = string.Join(" ", guc.BeslemeNot.Select(x => x + ".")) + " " + J.Oku(bes, "not");
        // Programın örnek sigortalı devresi (-F2 → -T1) EPLAN projesine ait değil: yerine güç sayfalarındaki sigortalar
        var dv = new JsonArray();
        foreach (var d in guc.Devreler) dv.Add(d);
        p["devreler"] = dv;
        s.Devre = dv.Count;
        var mo = new JsonArray();
        foreach (var m in guc.Motorlar) mo.Add(m);
        p["motorlar"] = mo;
        s.Motor = mo.Count;
        var sa = new JsonArray();
        foreach (var (_, v) in guc.Servolar.Where(x => J.Oku(x.Satir, "model").Length > 0 || J.Oku(x.Satir, "sigortaBmk").Length > 0 || (x.Satir["sinyaller"] as JsonArray)?.Count > 0))
            sa.Add(v);
        p["servolar"] = sa;
        s.Servo = sa.Count;
        s.Sinyal = guc.Sinyal;

        // Kapak tablosu
        var kp = new JsonArray();
        var kontrolUnitesi = string.Join(" + ", moduller.Select(m => J.Oku(m, "model")).Where(x => x.Length > 0)
            .GroupBy(x => x).Select(g => g.Count() > 1 ? g.Count() + " × " + g.Key : g.Key));
        var plcMarka = moduller.Select(m => KatalogAktarici.MarkaTahmin(J.Oku(m, "model"))).FirstOrDefault(x => x.Length > 0) ?? "";
        if (kontrolUnitesi.Length > 0) kp.Add(new JsonObject { ["baslik"] = "Kontrol ünitesi", ["deger"] = (plcMarka.Length > 0 ? plcMarka + " " : "") + kontrolUnitesi });
        if (J.Oku(plc, "hmiModel").Length > 0) kp.Add(new JsonObject { ["baslik"] = "Operatör paneli", ["deger"] = J.Oku(plc, "hmiModel") });
        if (ger.Length > 0 || Kb("kontrolGer").Length > 0)
            kp.Add(new JsonObject { ["baslik"] = "Besleme", ["deger"] = string.Join(" / ", new[] { ger, Kb("kontrolGer") }.Where(x => x.Length > 0)) });
        if (Kb("uretim").Length > 0) kp.Add(new JsonObject { ["baslik"] = "Üretim yılı", ["deger"] = Kb("uretim") });
        if (kp.Count > 0) p["kapak"] = kp;

        // 24 V tüketicilerde PLC adı
        if (J.Oku(plc, "model").Length > 0 && J.Nesne(p, "dc")["tuketiciler"] is JsonArray tk && tk.FirstOrDefault() is JsonObject t0 && J.Oku(t0, "satir1") == "PLC")
            t0["satir1"] = "PLC " + J.Oku(plc, "model").Split(' ').Last();

        // ---------------- görsel sayfalar ----------------
        var gorsel = sayfalar.Where(x => x.Tur == "gorsel" && !guc.Okunan.Contains(x.Sira)).ToList();
        var ga = new JsonArray();
        if (gorselEkle && gorsel.Count > 0)
        {
            ilerleme?.Report($"Orijinal sayfalar görsele çevriliyor ({gorsel.Count})…");
            var klasor = Path.Combine(projeKlasoru, "gorseller");
            Directory.CreateDirectory(klasor);
            var isler = gorsel.Select(x => (x.Sira, Path.Combine(klasor, $"eplan_s{x.Sira:00}.png"), x.AntetY / YUK)).ToList();
            var hatalar = Task.Run(() => PngYaz(pdf, isler)).GetAwaiter().GetResult();
            foreach (var x in gorsel)
            {
                var dosya = $"eplan_s{x.Sira:00}.png";
                if (!File.Exists(Path.Combine(klasor, dosya))) continue;
                var bas = x.Baslik.Length > 0 ? x.Baslik : "EPLAN sayfası";
                ga.Add(new JsonObject
                {
                    ["dosya"] = "gorseller/" + dosya,
                    ["baslik"] = bas,
                    ["aciklama"] = "EPLAN sayfa " + (x.No.Length > 0 ? x.No : x.Sira.ToString()) + (x.Baslik.Length > 0 ? " · " + x.Baslik : ""),
                    ["yer"] = "+PANO"
                });
            }
            s.Gorsel = ga.Count;
            if (hatalar.Count > 0) s.Rapor.Add("Görsele çevrilemeyen sayfa: " + string.Join("; ", hatalar));
        }
        p["gorseller"] = ga;

        // ---------------- notlar ve rapor ----------------
        var sayfaAd = (Sayfa x) => (x.No.Length > 0 ? x.No : "s" + x.Sira) + (x.Baslik.Length > 0 ? " " + x.Baslik : "");
        var notlar = new JsonArray
        {
            $"Bu proje {Path.GetFileName(pdf)} EPLAN PDF'inden {DateTime.Now:dd.MM.yyyy} tarihinde aktarıldı. BMK'lar ve açıklamalar PDF'te yazdığı gibidir.",
            "Tablolara tam okunamayan sayfalar (pano görünüşü, güvenlik, sürücü bağlantıları …) 'Makine görselleri' bölümünde görsel olarak eklidir. İlgili bölümleri orijinale göre doldurdukça görsel sayfaları kaldırabilirsiniz."
        };
        if (gc.Count > 0) notlar.Add("PLC giriş / çıkışlarının cihaz BMK'sı ve cihaz türü, G/Ç sayfasındaki etiketlerden ve ürün listesinden tahmin edildi; kontrol edin.");
        if (s.Motor + s.Servo + s.Devre > 0)
            notlar.Add("Motorlar, servo eksenleri, ana şalter / kaçak akım ve sigortalı devreler güç devresi sayfalarındaki etiketlerden okundu. Tel, klemens ve kablo numaralarını, sigorta yüklerini ve CN1 sinyallerini kontrol edin.");
        p["kontrol"] = notlar;

        s.Rapor.Insert(0, $"{Path.GetFileName(pdf)}: {sayfalar.Count} sayfa okundu.");
        if (kapak != null) s.Rapor.Add($"Kapak: {string.Join(", ", new[] { ("proje adı", "proje"), ("numara", "projeNo"), ("sürüm", "rev"), ("tarih", "duzenleme"), ("gerilim", "gerilim") }.Where(a => Kb(a.Item2).Length > 0).Select(a => a.Item1))}.");
        s.Rapor.Add($"PLC giriş / çıkış: {s.Giris} giriş, {s.Cikis} çıkış ({gc.Count} sayfa); {s.Modul} modül" + (J.Oku(plc, "model").Length > 0 ? ", CPU " + J.Oku(plc, "model") : "") + ".");
        int katalogda = cihazlar.Count(c => J.Oku(c, "kart").Length > 0);
        s.Rapor.Add($"Cihaz listesi: {s.Cihaz} cihaz ({listede} ürün listesinden, {sayfalar.Count(x => x.Tur == "urun")} sayfa)" + (katalogda > 0 ? $"; {katalogda} tanesi katalogda bulundu, sistem kartı yazıldı." : "."));
        if (cizimden.Count > 0)
            s.Rapor.Add($"Çizimde olup ürün listesinde olmayan {cizimden.Count} malzeme cihaz listesine eklendi: "
                        + string.Join(", ", cizimden.Select(c => $"{J.Oku(c, "bmk")} {J.Oku(c, "uretici")} {J.Oku(c, "tip")} (s. {J.Oku(c, "sayfa")})".Replace("  ", " "))) + ".");
        if (benzerle.Count > 0)
            s.Rapor.Add($"Kodu çizimde yazmayan {benzerle.Count} cihaz ürün listesindeki benzeriyle alındı: {string.Join("; ", benzerle)}.");
        if (kodsuzEklenmeyen.Count > 0)
            s.Rapor.Add($"Kodu çizimde yazmayan ve ürün listesinde benzeri olmayan {kodsuzEklenmeyen.Count} cihaz eklenmedi: {string.Join(", ", kodsuzEklenmeyen)}.");
        foreach (var u in cizimUyari) s.Rapor.Add("Uyarı: " + u);
        s.KodsuzBenzer = benzerle.Count;
        s.KodsuzEklenmeyen = kodsuzEklenmeyen.Count;
        s.CizimdenCihaz = cizimden.Count;
        if (s.Fis > 0) s.Rapor.Add($"Fiş / kablo bağlantı tabloları: {s.Fis} ({string.Join(", ", fisler.Select(f => J.Oku(f, "bmk")).Where(b => b.Length > 0))}).");
        if (guc.GucSayfa > 0)
        {
            var bsl = new List<string>();
            if (guc.AnaSalter != null) bsl.Add("ana şalter " + guc.AnaSalter.Bmk);
            if (guc.KacakAkim != null) bsl.Add("kaçak akım " + guc.KacakAkim.Bmk);
            bsl.Add($"{s.Devre} sigortalı devre");
            s.Rapor.Add("Ana besleme: " + string.Join(", ", bsl) + ".");
            s.Rapor.Add($"Motorlar: {s.Motor}" + (s.Motor > 0 ? " (" + string.Join(", ", guc.Motorlar.Select(m => J.Oku(m, "bmk") + (J.Oku(m, "ad").Length > 0 ? " " + J.Oku(m, "ad") : ""))) + ")" : "") + ".");
            s.Rapor.Add($"Servo eksenleri: {s.Servo}" + (s.Servo > 0 ? " (" + string.Join(", ", guc.Servolar.Select(x => x.Satir).Where(x => sa.Contains(x)).Select(x => (J.Oku(x, "bmk") + " " + J.Oku(x, "eksen") + " " + J.Oku(x, "model")).Trim())) + ")" : "") + (s.Sinyal > 0 ? $"; {s.Sinyal} CN1 sinyali" : "") + ".");
            if (guc.Okunan.Count > 0) s.Rapor.Add("Tablolara okunan güç sayfaları (görsel eklenmedi): " + string.Join(", ", sayfalar.Where(x => guc.Okunan.Contains(x.Sira)).Select(sayfaAd)) + ".");
            if (guc.Kismen.Count > 0)
                s.Rapor.Add("Bir kısmı tablolara okunan sayfalar (görsel de eklendi): " + string.Join(", ", sayfalar.Where(x => guc.Kismen.ContainsKey(x.Sira))
                    .Select(x => sayfaAd(x) + (guc.Kismen[x.Sira].Count > 0 ? " [okunmayan: " + string.Join(" ", guc.Kismen[x.Sira]) + "]" : " [bağlantı ayrıntısı]"))) + ".");
        }
        if (gorsel.Count > 0)
            s.Rapor.Add(gorselEkle ? $"Görsel olarak eklenen sayfalar ({s.Gorsel}): " + string.Join(", ", gorsel.Select(sayfaAd)) + "."
                                   : $"Aktarılmayan sayfalar ({gorsel.Count}): " + string.Join(", ", gorsel.Select(sayfaAd)) + ".");
        var atlanan = sayfalar.Where(x => x.Tur is "renk" or "atla").ToList();
        if (atlanan.Count > 0) s.Rapor.Add("Program kendisi çizdiği için alınmayan sayfalar: " + string.Join(", ", atlanan.Select(sayfaAd)) + ".");
        var bosGc = sayfalar.Where(x => x.Tur == "gc").Count() - gc.Count;
        if (bosGc > 0) s.Rapor.Add($"Okunamayan G/Ç sayfası: {bosGc}.");
        return s;
    }

    // =====================================================================================================
    static List<Sayfa> SayfalariOku(string pdf)
    {
        var l = new List<Sayfa>();
        using var doc = PdfDocument.Open(pdf);
        foreach (var pg in doc.GetPages())
        {
            double w = pg.Width, h = pg.Height;
            double sx = GEN / w, sy = YUK / h;
            var sf = new Sayfa { Sira = pg.Number };
            foreach (var wd in pg.GetWords())
            {
                var t = wd.Text.Trim();
                if (t.Length == 0) continue;
                var b = wd.BoundingBox;
                var k = new K(t, b.Left * sx, b.Right * sx, (h - b.Top) * sy, (h - b.Bottom) * sy);
                // çerçevenin ızgara etiketleri (kenarlarda A…F satır harfleri, üstte / altta 1…8 sütun numaraları) alınmaz
                if ((k.X1 < 30 || k.X0 > 1160) && Regex.IsMatch(t, @"^[A-H]$")) continue;
                if ((k.Y1 < 28 || k.Y0 > 812) && Regex.IsMatch(t, @"^\d{1,2}$") && k.X0 < 1100) continue;
                sf.Kel.Add(k);
            }
            AntetOku(sf);
            l.Add(sf);
        }
        return l;
    }

    static string Satirla(IEnumerable<K> kel, double tol = 4)
    {
        var ls = new List<List<K>>();
        foreach (var k in kel.OrderBy(k => k.Ym))
        {
            if (ls.Count > 0 && Math.Abs(ls[^1][0].Ym - k.Ym) <= tol) ls[^1].Add(k);
            else ls.Add(new List<K> { k });
        }
        return string.Join(" ", ls.Select(x => string.Join(" ", x.OrderBy(k => k.X0).Select(k => k.T))));
    }

    static List<List<K>> Satirlar(IEnumerable<K> kel, double tol = 4)
    {
        var ls = new List<List<K>>();
        foreach (var k in kel.OrderBy(k => k.Ym))
        {
            if (ls.Count > 0 && Math.Abs(ls[^1].Average(x => x.Ym) - k.Ym) <= tol) ls[^1].Add(k);
            else ls.Add(new List<K> { k });
        }
        foreach (var x in ls) x.Sort((a, b) => a.X0.CompareTo(b.X0));
        return ls;
    }

    // Antet (Akım EPLAN şablonu): sayfa başlığı x 683-862 / y 775-802, sayfa no x > 1125 / y 758-772
    static readonly HashSet<string> AntetEtiket = new()
    {
        "CIZEN", "KONTROL", "TARIH", "SAYFA", "ACIKLAMA", "ISIM", "IMZA", "OLCEK", "ONCEKI", "SONRAKI",
        "DRAWING", "CONTROLLER", "DESCRIPTION", "NAME", "DATE", "SIGN", "SCALE", "PAGE"   // 2017 İngilizce antet
    };

    static void AntetOku(Sayfa s)
    {
        var alt = s.Kel.Where(k => k.Y0 > YUK * 0.86 && AntetEtiket.Contains(k.N.TrimEnd(':', '/'))).ToList();
        if (alt.Count >= 2) s.AntetY = Math.Max(YUK * 0.8, alt.Min(k => k.Y0) - 9);
        // başlık hücresi ~683-862; uzun başlıklar sola taşar, sağda "Çizen" etiketi (867) başlar
        s.Baslik = Temizle(Satirla(s.Kel.Where(k => k.X0 > 640 && k.X1 < 866 && k.Y0 > 770 && k.Y0 < 808)));
        s.No = string.Join(" ", s.Kel.Where(k => k.X0 > 1122 && k.Y0 > 755 && k.Y0 < 775).OrderBy(k => k.X0).Select(k => k.T));
    }

    static string Temizle(string t) => Regex.Replace(t, @"\s+", " ").Trim();

    static string Siniflandir(Sayfa s)
    {
        var b = Katalog.Norm(s.Baslik);
        bool Var(params string[] t) => s.Kel.Any(k => t.Contains(k.N));
        if (s.Sira <= 2 && s.Kel.Count(k => k.T == ":" || k.T.EndsWith(':')) >= 3 && (Var("PROJE", "PROJECT"))) return "kapak";
        if (Var("ADRESS", "ADDRESS", "ADRES") && Var("SIGNALS", "SIGNAL", "SINYALLER")) return "gc";
        bool miktar = s.Kel.Any(k => k.N.StartsWith("MIKTAR") || k.N is "PIECE" or "QUANTITY" or "ADET" or "QTY");
        bool liste = Regex.IsMatch(b, @"URUN LISTESI|PRODUCT LIST|PART LIST|MALZEME LISTESI|PARTS LIST");
        if (miktar && (liste || s.Kel.Any(k => k.N.StartsWith("REFERAN") || k.N.Contains("(TAG)") || k.N == "TAG"))) return "urun";
        if (liste && Var("MARKA", "URETICI", "TEDARIKCI")) return "urun";   // miktarsız malzeme listesi (SIRA NO | MALZEME | SİPARİŞ KODU | MARKA)
        if (Var("I&O") && Var("PIN")) return "fis";
        if (Regex.IsMatch(b, @"KABLO RENK|CABLE COLOU?RS?")) return "renk";
        if (Regex.IsMatch(b, @"ICINDEKILER|TABLE OF CONTENTS")) return "atla";
        return "gorsel";
    }

    // =====================================================================================================
    // Kapak: "ETİKET : değer" satırları (Türkçe ya da İngilizce)
    static Dictionary<string, string> KapakOku(Sayfa s)
    {
        var anahtar = new (string Re, string K)[]
        {
            (@"^PROJE ADI|^PROJECT NAME", "proje"), (@"^PROJE NUMARASI|^PROJECT NUMBER|^PROJE NO", "projeNo"),
            (@"^PROJE VERSIYONU|^PROJECT VERSION|^PROJE REVIZYON|^REVIZYON$", "rev"), (@"^URETIM (YILI|TARIHI)|^PRODUCTION DATE", "uretim"),
            (@"^CALISMA (GERILIMI|VOLTAJI)|^WORKING VOLTAGE", "gerilim"), (@"^KONTROL (GERILIMI|VOLTAJI)|^CONTROL VOLTAGE", "kontrolGer"),
            (@"^OLUSTURU?LMA TARIHI|^DATE OF BUILDING", "olusturma"), (@"^DUZENLENME TARIHI|^REVIZYON TARIHI|^DATE OF ISSUE", "duzenleme"),
            (@"^URETICI|^PRODUCER", "uretici")
        };
        var d = new Dictionary<string, string>();
        foreach (var c in s.Kel.Where(k => k.T == ":" || k.T.EndsWith(':')).OrderBy(k => k.Ym))
        {
            var sol = s.Kel.Where(k => Math.Abs(k.Ym - c.Ym) < 5 && k.X1 <= c.X1 && k.X0 > c.X0 - 400).OrderBy(k => k.X0).ToList();
            // aynı satırda soldaki başka ':' den sonrası
            var onceki = sol.LastOrDefault(k => k != c && (k.T == ":" || k.T.EndsWith(':')));
            if (onceki != null) sol = sol.Where(k => k.X0 > onceki.X1).ToList();
            var etiket = Katalog.Norm(string.Join(" ", sol.Select(k => k.T))).Trim(' ', ':');
            var sonraki = s.Kel.Where(k => Math.Abs(k.Ym - c.Ym) < 6 && k.X0 > c.X1 && k != c && (k.T == ":" || k.T.EndsWith(':'))).OrderBy(k => k.X0).FirstOrDefault();
            double bitis = sonraki?.X0 ?? c.X1 + 600;
            // değer: aynı satırda ':' sonrası; etiketi olan bir sonraki satırın sözcükleri alınmaz
            var deger = s.Kel.Where(k => Math.Abs(k.Ym - c.Ym) < 6 && k.X0 > c.X1 && k.X1 < bitis).OrderBy(k => k.X0).ToList();
            if (sonraki != null && deger.Count > 0)
            {
                // aynı satırdaki bir sonraki etiketin sözcükleri değere katılmasın: büyük boşlukta kes
                var bosluk = deger.Zip(deger.Skip(1), (a, b) => (a, b)).Where(z => z.b.X0 - z.a.X1 > 40).Select(z => z.b).FirstOrDefault();
                if (bosluk != null) deger = deger.Where(k => k.X0 < bosluk.X0).ToList();
            }
            var v = Temizle(string.Join(" ", deger.Select(k => k.T)));
            if (v.Length == 0) continue;
            foreach (var (re, k) in anahtar)
                if (Regex.IsMatch(etiket, re)) { d.TryAdd(k, v); break; }
        }
        return d;
    }

    // Antetteki çizen / kontrol eden (ilk sayfalardan, en çok görülen)
    static (string Cizen, string Kontrol) AntetKisileri(List<Sayfa> ss)
    {
        var cz = new Dictionary<string, int>();
        var kn = new Dictionary<string, int>();
        var tarihRe = new Regex(@"^\d{1,2}[./]\d{1,2}[./]\d{2,4}$");
        foreach (var s in ss.Where(x => x.AntetY < YUK).Take(8))
        {
            var ant = s.Kel.Where(k => k.Y0 >= s.AntetY).ToList();
            var c = ant.FirstOrDefault(k => k.N is "CIZEN" or "DRAWING");
            var kk = ant.FirstOrDefault(k => k.N is "KONTROL" or "CONTROLLER");
            string Ad(K et, K? sonEt, double ust, double alt)
            {
                var tarih = ant.Where(k => tarihRe.IsMatch(k.T) && Math.Abs(k.Ym - et.Ym) < 8 && k.X0 > et.X1).OrderBy(k => k.X0).FirstOrDefault();
                double x0 = (sonEt ?? et).X1 + 2, x1 = tarih?.X0 ?? x0 + 110;
                return Temizle(string.Join(" ", ant.Where(k => k.X0 >= x0 && k.X1 <= x1 && k.Ym > et.Ym - ust && k.Ym < et.Ym + alt && !tarihRe.IsMatch(k.T))
                                                    .OrderBy(k => Math.Round(k.Ym / 4)).ThenBy(k => k.X0).Select(k => k.T)));
            }
            if (c != null) { var a = Ad(c, null, 6, 6); if (a.Length > 1) cz[a] = cz.GetValueOrDefault(a) + 1; }
            if (kk != null)
            {
                var eden = ant.FirstOrDefault(k => k.N == "EDEN" && Math.Abs(k.Ym - kk.Ym) < 4 && k.X0 > kk.X1);
                var a = Ad(kk, eden, 9, 9);
                if (a.Length > 1) kn[a] = kn.GetValueOrDefault(a) + 1;
            }
        }
        return (cz.OrderByDescending(x => x.Value).Select(x => x.Key).FirstOrDefault() ?? "", kn.OrderByDescending(x => x.Value).Select(x => x.Key).FirstOrDefault() ?? "");
    }

    // =====================================================================================================
    // PLC G/Ç sayfası: "ADRESS" satırındaki adresler sütunları belirler; "SIGNALS" bandındaki sözcükler en yakın sütunun açıklamasıdır.
    sealed record GcSatir(string Adr, string Aciklama, string Cihaz, bool Giris);
    sealed class GcSayfa
    {
        public int Sira;
        public bool Giris;
        public string Etiket = "", Model = "";
        public List<string> Ortaklar = new();
        public List<GcSatir> Satirlar = new();
        public List<(string Adr, double X)> Kolon = new();   // adres sütunlarının x'i (çapraz referans → adres)
    }

    static bool GirisAdresi(string a)
    {
        var c = a.TrimStart('%')[0];
        return c is 'X' or 'I' or 'E';
    }

    static GcSayfa? GcOku(Sayfa s, Dictionary<string, JsonObject> parca, HashSet<string> fisBmk)
    {
        var adr = s.Kel.Where(k => k.N is "ADRESS" or "ADDRESS" or "ADRES").OrderBy(k => k.X0).FirstOrDefault();
        if (adr is null) return null;
        var satir = s.Kel.Where(k => Math.Abs(k.Ym - adr.Ym) < 4 && k.X0 > adr.X1).OrderBy(k => k.X0).ToList();
        var kolon = satir.Where(k => AdresRe.IsMatch(k.T)).ToList();
        if (kolon.Count == 0) return null;
        var g = new GcSayfa { Sira = s.Sira, Giris = GirisAdresi(kolon[0].T), Kolon = kolon.Select(k => (k.T, k.Xm)).ToList() };
        g.Ortaklar = satir.Where(k => !AdresRe.IsMatch(k.T) && k.T != "-" && !CaprazRef.IsMatch(k.T)).Select(k => k.T).Distinct().ToList();

        // sütun aralığı (ortak uçlar dahil, ardışık sözcükler arasındaki en sık mesafe)
        var farklar = satir.Zip(satir.Skip(1), (a, b) => b.Xm - a.Xm).Where(f => f > 20).OrderBy(f => f).ToList();
        double aralik = farklar.Count > 0 ? farklar[farklar.Count / 2] : 100;

        // açıklama bandı: ADRESS satırı ile CABLE COLOUR satırı arası (SIGNALS bu bandın ortasında)
        var sig = s.Kel.Where(k => k.N is "SIGNALS" or "SIGNAL" or "SINYALLER").OrderBy(k => Math.Abs(k.Ym - adr.Ym)).FirstOrDefault();
        var kab = s.Kel.Where(k => k.N is "COLOUR" or "COLOR").OrderBy(k => Math.Abs(k.Ym - adr.Ym)).FirstOrDefault();
        double yon = sig != null && Math.Abs(sig.Ym - adr.Ym) > 2 ? Math.Sign(sig.Ym - adr.Ym) : 1;
        double a1 = adr.Ym + yon * 6;
        double a2 = kab != null && Math.Sign(kab.Ym - adr.Ym) == yon && Math.Abs(kab.Ym - adr.Ym) < 160
            ? kab.Ym - yon * 5
            : sig != null ? adr.Ym + (sig.Ym - adr.Ym) * 2.1 : adr.Ym + yon * 60;
        double lo = Math.Min(a1, a2), hi = Math.Max(a1, a2);
        double sol = Math.Max(adr.X1, sig?.X1 ?? 0) + 2;
        var band = s.Kel.Where(k => k.Ym > lo && k.Ym < hi && k.X0 > sol && k != sig && k != kab && k.N != "CABLE").ToList();
        var metin = kolon.ToDictionary(k => k, _ => new List<K>());
        foreach (var w in band)
        {
            var en = kolon.MinBy(k => Math.Abs(k.Xm - w.Xm))!;
            if (Math.Abs(en.Xm - w.Xm) <= aralik * 1.6) metin[en].Add(w);
        }

        // klemens satırı (-X1 1 3 5 …, -XC1 …): cihazlar bu satırın ADRESS satırına göre öbür yanındadır
        var klemens = s.Kel.Where(k => Regex.IsMatch(k.N, @"^-\d{0,3}X[A-Z]{0,2}\d+$") && (k.Ym < lo || k.Ym > hi)
                                       && s.Kel.Count(n => Math.Abs(n.Ym - k.Ym) < 4 && Regex.IsMatch(n.T, @"^\d{1,3}$")) >= 1)
                         .OrderBy(k => Math.Abs(k.Ym - adr.Ym)).FirstOrDefault();
        double klY = klemens?.Ym ?? adr.Ym;
        double taraf = klemens != null ? Math.Sign(klemens.Ym - adr.Ym) : -yon;

        // modül etiketi ve modeli (ör. "CPU-DI1" altında "DVP28SV11T")
        var etiket = s.Kel.Where(k => ModEtiketRe.IsMatch(k.N) && !(k.Ym > lo && k.Ym < hi)).OrderBy(k => k.X0).FirstOrDefault();
        K? model = null;
        if (etiket != null)
            model = s.Kel.Where(k => k.Y0 >= etiket.Y0 - 2 && k.Y0 < etiket.Y1 + 40 && Math.Abs(k.Xm - etiket.Xm) < 70 && k != etiket && ModelRe.IsMatch(k.N))
                         .OrderBy(k => k.Y0).FirstOrDefault();
        model ??= s.Kel.Where(k => ModelRe.IsMatch(k.N) && !(k.Ym > lo && k.Ym < hi)).OrderBy(k => k.Xm).FirstOrDefault();
        g.Etiket = etiket?.T ?? "";
        g.Model = model?.T ?? "";

        var adresler = kolon.Select(k => k.T).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var govde = Govde(s);
        foreach (var k in kolon)
        {
            var w = metin[k];
            var tr = new List<string>();
            var en = new List<string>();
            bool ing = false;
            foreach (var x in Satirlar(w, 3).SelectMany(x => x))
            {
                if (x.T.StartsWith('(')) ing = true;
                (ing ? en : tr).Add(x.T);
                if (x.T.EndsWith(')')) ing = false;
            }
            var aciklama = Temizle(string.Join(" ", tr) + (en.Count > 0 ? " " + string.Join(" ", en) : ""));

            // cihaz: sütundaki, klemens satırının öbür yanındaki BMK. Önce ürün listesinde olanlar (sütunun kendi adresiyle aynı
            // etiket önce: Akım'da sensör etiketi adresidir, tel numarası da adres olduğundan başka sütunun tel no'su karışabilir).
            // başka sütunun adresi gibi yazı: bilgi bloğu varsa cihaz etiketidir (X5 sensörü X3 girişinde), yoksa tel / uç yazısıdır
            var aday = s.Kel.Where(x => Math.Abs(x.Xm - k.Xm) < aralik * 0.5 && (x.Ym - klY) * taraf > 3 && BmkRe.IsMatch(x.T.TrimStart('-'))
                                        && !(AdresRe.IsMatch(x.N.TrimStart('-')) && !string.Equals(x.N.TrimStart('-'), Katalog.Norm(k.T), StringComparison.Ordinal)
                                             && BlokOku(govde, x, _ => false).Count == 0))
                            .OrderBy(x => Math.Abs(x.Ym - klY)).ToList();
            string? Parca(string t)
            {
                foreach (var v in new[] { t, "-" + t.TrimStart('-'), t.TrimStart('-'), Regex.Replace(t.TrimStart('-'), @"^\d+", "") })
                    if (v.Length > 0 && parca.ContainsKey(v)) return v;
                return null;
            }
            // Sıra: telin solundaki kendi adresli etiket (sensör etiketi, bilgi bloğu sağa yaslı) → listedeki diğer cihazlar →
            // listede olmayan cihaz etiketi → telin sağındaki kendi adresli yazı (tel numarası; ürün listesi eskiyse orada başka cihaz kalmış olabilir)
            bool Kendi(string v) => string.Equals(v.TrimStart('-'), k.T, StringComparison.OrdinalIgnoreCase);
            var listede = aday.Select(x => (x, v: Parca(x.T))).Where(t => t.v != null).ToList();
            string cihaz = listede.Where(t => !Kendi(t.v!) || t.x.X1 <= k.Xm + 1).OrderBy(t => Kendi(t.v!) ? 0 : 1).Select(t => t.v).FirstOrDefault() ?? "";
            // ürün listesinde yoksa: tek harf önekli etiket (S1, B3, K2, 4Q1, P1 …); buat / fiş / klemens / kablo etiketleri ve adresler değil
            if (cihaz.Length == 0)
                cihaz = aday.Select(x => x.T).FirstOrDefault(t => Regex.IsMatch(t, @"^-?\d{0,3}[BFHKMPQRSTUVY]\d{1,3}$") && !AdresRe.IsMatch(t) && !fisBmk.Contains(t)
                                                              && !g.Ortaklar.Contains(t) && !Regex.IsMatch(t, @"^M(5|8|12|18|30)$")) ?? "";   // M12 konnektör
            if (cihaz.Length == 0) cihaz = listede.Select(t => t.v).FirstOrDefault() ?? "";
            if (Bos.IsMatch(Katalog.Norm(aciklama))) cihaz = "";   // yedek
            g.Satirlar.Add(new GcSatir(k.T, aciklama, cihaz, GirisAdresi(k.T)));
        }
        return g;
    }

    static readonly Regex Bos = new(@"^(SPARE|YEDEK|RESERVE|-)?$", RO);

    // Valf tipi (ürün listesinde açıklama yoksa koddan): SMC SY / VQ / EVT, Festo VUVG / CPE / MFH …
    static readonly Regex ValfKodu = new(@"^(SYJ?|VQC?|VF|VP|EVT|VUVG|VUVS|CPE|MFH|JMFH|VSVA|VTUG)\d", RO);
    static readonly Regex RoleBmk = new(@"^-?\d{0,3}[KR]\d{1,3}$", RO);

    static string GirisTuru(GcSatir r, Dictionary<string, JsonObject> parca)
    {
        var n = Katalog.Norm(r.Aciklama);
        if (Bos.IsMatch(n)) return "";
        var kat = r.Cihaz.Length > 0 && parca.TryGetValue(r.Cihaz, out var c) ? Kategori(c) : "";
        if (kat is "sensör" or "bariyer" or "kapı switchi") return "sensor";
        if (kat is "buton" or "acil stop") return "buton";
        if (kat is "röle" or "kontaktör" or "güvenlik rölesi" or "motor koruma" || RoleBmk.IsMatch(r.Cihaz)) return "kontak";
        if (Regex.IsMatch(n, @"MAN(UEL)?\W*(OTO|AUTO)|SECICI|SELECT|ANAHTAR|KEY ?SWITCH")) return "anahtar";
        if (Regex.IsMatch(n, @"ACIL|EMG|E-STOP")) return "kontak";    // acil stop girişi çoğunlukla emniyet rölesi kontağıdır
        if (Regex.IsMatch(n, @"BUTON|BUTTON|PEDAL|\bRESET|\bSTART|\bSTOP")) return "buton";
        // ürün listesinde olan ve etiketi adresin kendisi olan cihaz (Akım: X24 sensörü X24 girişinde) → sensör
        if (kat.Length == 0 && string.Equals(r.Cihaz, r.Adr, StringComparison.OrdinalIgnoreCase) && parca.ContainsKey(r.Cihaz)) return "sensor";
        if (Regex.IsMatch(n, @"SENSOR|\bREF\b|REFERANS|LIMIT|PROX|FOTOSEL|ENDUKTIF|KAPASITIF|\bVAR\b|ALGILA|MANYETIK")) return "sensor";
        if (Regex.IsMatch(n, @"HAZIR|READY|ALARM|ARIZA|FAULT|TERMIK|THERM|SINYAL|SIGNAL|\bRUN\b|BUSY|MESGUL|CNC|ROBOT|HAVA|\bAIR\b|PRES")) return "kontak";
        return "";
    }

    static string CikisTuru(GcSatir r, Dictionary<string, JsonObject> parca)
    {
        var n = Katalog.Norm(r.Aciklama);
        if (Bos.IsMatch(n)) return "";
        var pc = r.Cihaz.Length > 0 && parca.TryGetValue(r.Cihaz, out var c) ? c : null;
        if (pc != null && CikisCihazTuru(pc) is { Length: > 0 } t) return t;
        if (RoleBmk.IsMatch(r.Cihaz)) return "role";
        // ürün listesinde olmayan cihaz: aynı önekli ürünlerin türü (ör. V1, V3, V5 SMC valf → V2, V6 da valf)
        if (pc is null && r.Cihaz.Length > 0)
        {
            var on = Regex.Match(r.Cihaz.TrimStart('-'), @"^\d*([A-Z]+)\d").Groups[1].Value;
            var tur = parca.Where(x => Regex.Match(x.Key.TrimStart('-'), @"^\d*([A-Z]+)\d").Groups[1].Value == on)
                           .Select(x => CikisCihazTuru(x.Value)).Where(x => x.Length > 0).GroupBy(x => x).OrderByDescending(x => x.Count()).FirstOrDefault();
            if (on.Length > 0 && tur != null) return tur.Key;
        }
        if (Regex.IsMatch(n, @"LAMBA|LAMP|ISIK|BUZZER|KORNA|SIREN")) return "lamba";
        if (Regex.IsMatch(n, @"VALF|VALVE|PISTON|SILINDIR|GRIPP?ER|VAKUM|VACUUM")) return "valf";
        return "diger";
    }

    // Ürün listesindeki cihazın PLC çıkışı türü (valf / lamba / role); bilinmiyorsa ""
    static string CikisCihazTuru(JsonObject c)
    {
        var kat = Kategori(c);
        if (kat == "valf" || ValfKodu.IsMatch(Katalog.Norm(J.Oku(c, "tip")))) return "valf";
        if (kat == "lamba") return "lamba";
        if (kat is "röle" or "kontaktör") return "role";
        return "";
    }

    // Ürün listesindeki cihazın kategorisi (katalog sınıflandırıcısı)
    static string Kategori(JsonObject c)
    {
        if (c["_kat"] is JsonValue v && v.TryGetValue<string>(out var k)) return k;
        k = KatalogAktarici.Siniflandir("", J.Oku(c, "uretici"), J.Oku(c, "aciklama") + " " + J.Oku(c, "tip"))?.Kategori ?? "";
        c["_kat"] = k;
        return k;
    }

    // Modüller: G/Ç sayfalarının modül etiketinden (CPU-DI1, DI3, DO3 …) ve modelinden
    static List<JsonObject> ModulleriKur(List<GcSayfa> gc, List<JsonObject> cihazlar)
    {
        var gruplar = new List<(string Anahtar, string Model, List<string> Gir, List<string> Cik, List<string> Etiket)>();
        foreach (var g in gc)
        {
            var m = ModEtiketRe.Match(Katalog.Norm(g.Etiket));
            // etiketli sayfa: CPU-DI1 / CPU-DO2 → CPU, DI3 / DO3 → 3. modül; etiketsiz: aynı model ve yöndeki sayfalar bir modül sayılır.
            // Model CPU ise (ör. S7-1200 6ES7215 sayfaları "DI-1", "DI-2" diye etiketlenmiş) hepsi tek CPU'dur.
            string anahtar = m.Success && m.Groups[1].Success || CpuMu(g.Model) ? "CPU"
                           : m.Success ? "M" + m.Groups[2].Value : g.Model.Length > 0 ? "?" + g.Model + "|" + (g.Giris ? "G" : "C") : "?";
            var i = gruplar.FindIndex(x => x.Anahtar == anahtar);
            if (i < 0) { gruplar.Add((anahtar, g.Model, new List<string>(), new List<string>(), new List<string>())); i = gruplar.Count - 1; }
            var gr = gruplar[i];
            if (gr.Model.Length == 0 && g.Model.Length > 0) gruplar[i] = gr = (gr.Anahtar, g.Model, gr.Gir, gr.Cik, gr.Etiket);
            (g.Giris ? gr.Gir : gr.Cik).AddRange(g.Satirlar.Select(r => r.Adr));
            if (g.Etiket.Length > 0) gr.Etiket.Add(g.Etiket);
        }
        // CPU önce
        gruplar = gruplar.OrderBy(x => x.Anahtar == "CPU" ? 0 : 1).ToList();
        var l = new List<JsonObject>();
        if (gruplar.Count == 0 || gruplar[0].Anahtar != "CPU")
        {
            // CPU'nun G/Ç sayfası yok (ör. Siemens S7-1500): ürün listesinden
            var cpu = cihazlar.FirstOrDefault(c => CpuMu(J.Oku(c, "tip"), J.Oku(c, "aciklama") + " " + J.Oku(c, "bmk")) && Kategori(c) != "operatör paneli");
            if (cpu != null)
                l.Add(new JsonObject { ["bmk"] = "-A1", ["model"] = J.Oku(cpu, "tip"), ["tur"] = "CPU", ["giris"] = "", ["cikis"] = "", ["not"] = "EPLAN BMK: " + J.Oku(cpu, "bmk") });
            else if (gruplar.Count == 0) return l;
        }
        foreach (var gr in gruplar)
        {
            var tur = KatalogAktarici.PlcNoktalari(gr.Model);
            if (tur.Length == 0)
                tur = (gr.Anahtar == "CPU" ? "CPU " : "") + string.Join(" / ", new[] { gr.Gir.Count > 0 ? gr.Gir.Count + " DI" : "", gr.Cik.Count > 0 ? gr.Cik.Count + " DO" : "" }.Where(x => x.Length > 0));
            else if (gr.Anahtar == "CPU" && !tur.StartsWith("CPU")) tur = "CPU " + tur;
            l.Add(new JsonObject
            {
                ["bmk"] = "-A" + (l.Count + 1),
                ["model"] = gr.Model,
                ["tur"] = tur,
                ["giris"] = Aralik(gr.Gir),
                ["cikis"] = Aralik(gr.Cik),
                ["not"] = gr.Etiket.Count > 0 ? "EPLAN: " + string.Join(", ", gr.Etiket.Distinct()) : ""
            });
        }
        return l;
    }

    // PLC CPU modeli mi: Delta DVP SV/SS/ES/EX/SA/SX/EH, AS2xx/3xx; Siemens S7-1200 / 300 / 400 / 1500 CPU; ya da açıklamada "CPU"
    static bool CpuMu(string model, string metin = "")
    {
        var m = Katalog.Norm(model).Trim();
        if (m.Length > 0 && KatalogAktarici.PlcNoktalari(m).StartsWith("CPU")) return true;
        if (Regex.IsMatch(m, @"6ES7 ?(21\d|31\d|41\d|51\d|15\d)-") || Regex.IsMatch(m, @"^(DVP\d\d(SV|SS|ES|EX|SA|SX|EH|EC|SE)|AS\d{3}[A-Z])")) return true;
        return Regex.IsMatch(Katalog.Norm(metin), @"\bCPU\b");
    }

    static double AdresSira(string a)
    {
        var m = Regex.Match(a, @"(\d+)(?:\.(\d+))?");
        return m.Success ? double.Parse(m.Groups[1].Value) * 1000 + (m.Groups[2].Success ? double.Parse(m.Groups[2].Value) : 0) : 0;
    }

    static string Aralik(List<string> a)
    {
        if (a.Count == 0) return "";
        var s = a.OrderBy(AdresSira).ToList();
        return s.Count == 1 ? s[0] : s[0] + "-" + s[^1];
    }

    // =====================================================================================================
    // Ürün listesi: başlıktaki sütun adlarından sütun sınırları, her satır bir cihaz
    static List<JsonObject> UrunListesiOku(Sayfa s)
    {
        var l = new List<JsonObject>();
        var mik = s.Kel.FirstOrDefault(k => k.N.StartsWith("MIKTAR") || k.N is "QUANTITY" or "PIECE" or "ADET" or "QTY");
        // miktar sütunu olmayan "MALZEME LİSTESİ" (SIRA NO | MALZEME | SİPARİŞ KODU | MARKA): marka başlığı çapa olur
        var capa = mik ?? s.Kel.FirstOrDefault(k => k.N is "MARKA" or "URETICI" or "TEDARIKCI" or "PRODUCER" or "MANUFACTURER");
        if (capa is null) return l;
        var bas = s.Kel.Where(k => Math.Abs(k.Ym - capa.Ym) < (mik is null ? 12 : 10)).OrderBy(k => k.X0).ToList();
        // başlık sözcükleri öbeklere ayrılır ("Tip Numarası(Number of Type)", "Number of Product" …); sütun öbeğin başından başlar
        var obek = new List<List<K>>();
        foreach (var k in bas)
            if (obek.Count > 0 && k.X0 - obek[^1].Max(o => o.X1) < 12) obek[^1].Add(k); else obek.Add(new List<K> { k });
        var tum = new List<(string Ad, double X, double X1)>();
        for (int i = 0; i < obek.Count; i++)
        {
            var n = string.Join(" ", obek[i].Select(k => k.N));
            string ad = Regex.IsMatch(n, @"MIKTAR|PIECE|QUANTITY|\bADET|\bQTY") ? "miktar"
                      : Regex.IsMatch(n, @"ACIKLAMA|STATEMENT|DESCRIPTION|TANIMLAYICI|^MALZEME( ADI)?$") ? "aciklama"
                      : Regex.IsMatch(n, @"^TIP\b|\bTYPE\b|^TIP\(|SIPARIS|^KOD") ? "tip"
                      : Regex.IsMatch(n, @"URETICI|PRODUCER|MANUFACTURER|TEDARIKCI|SUPPLIER|^MARKA") ? "uretici"
                      : Regex.IsMatch(n, @"\bTAG\b|\(TAG\)|^BMK|^BI(\s|\(|$)|CIHAZ ETIKETI") ? "bmk"   // 2018 şablonunda yalnız "Bİ"
                      : Regex.IsMatch(n, @"REFERAN|REFERENCE") ? "ref"
                      : Regex.IsMatch(n, @"\bSIRA\b") ? "sira"
                      : Regex.IsMatch(n, @"URUN NUMARASI|URUN NO\b|PART NUMBER|NUMBER OF PRODUCT") ? "no"
                      : i == 0 ? "no" : "";
            if (ad.Length > 0) tum.Add((ad, obek[i][0].X0, obek[i].Max(k => k.X1)));
        }
        // ilk sütunun adı yeniden geliyorsa sayfada yan yana iki tablo vardır (SIRA NO … MARKA | SIRA NO … MARKA)
        var tablolar = new List<List<(string Ad, double X, double X1)>> { new() };
        foreach (var c in tum.OrderBy(c => c.X))
        {
            if (tablolar[^1].Any(t => t.Ad == c.Ad))
            {
                if (c.Ad != tablolar[^1][0].Ad) continue;
                tablolar.Add(new());
            }
            tablolar[^1].Add(c);
        }
        double basAlt = bas.Max(k => k.Y1);
        var govde = s.Kel.Where(k => k.Y0 > basAlt + 2 && k.Y1 < s.AntetY - 2 && k.X0 > 30 && k.X1 < 1160).ToList();
        for (int t = 0; t < tablolar.Count; t++)
        {
            if (tablolar[t].Count < 4) continue;
            double x0 = t == 0 ? 0 : tablolar[t][0].X - 20, x1 = t + 1 < tablolar.Count ? tablolar[t + 1][0].X - 20 : 9999;
            l.AddRange(UrunTablosuOku(govde.Where(k => k.X0 >= x0 && k.X0 < x1).ToList(), tablolar[t]));
        }
        return l;
    }

    static List<JsonObject> UrunTablosuOku(List<K> govde, List<(string Ad, double X, double X1)> baslik)
    {
        var l = new List<JsonObject>();
        // Sütun başı başlığın başıdır. Başlığı hücrede ortalanmış, verisi sola yaslı şablonlarda (Cihaz etiketi … Ürün numarası)
        // veri başlıktan solda başlar: önceki başlıkla bu başlık arasında satırların çoğunun hizalandığı x varsa sütun oradan başlar.
        var kol = new List<(string Ad, double X)>();
        for (int i = 0; i < baslik.Count; i++)
        {
            double x = baslik[i].X;
            static int Satir(IEnumerable<K> ks) => ks.Select(k => Math.Round(k.Ym / 5)).Distinct().Count();
            double alt = i > 0 ? baslik[i - 1].X1 + 15 : 0, ust = i + 1 < baslik.Count ? baslik[i + 1].X : 9999;
            // veri başlıkla aynı hizadaysa (Akım şablonu) sütun başlıktan başlar; kaydırma yalnız ortalanmış başlıklarda
            bool hizali = Satir(govde.Where(k => Math.Abs(k.X0 - x) <= 4)) >= 0.5 * Satir(govde.Where(k => k.X0 > alt && k.X0 < ust));
            if (i > 0 && !hizali)
            {
                var pen = govde.Where(k => k.X0 > alt && k.X0 <= x + 8).ToList();
                int satir = Satir(pen);
                foreach (var p in pen.Select(k => k.X0).OrderBy(v => v))
                {
                    if (p >= x - 10) break;
                    // sütun başı sayılan sözcüğün solunda aynı satırda boşluk olmalı ("ASD-B2-0721-B 0,75kW" içindeki ikinci sözcük değil)
                    int hiza = Satir(pen.Where(k => Math.Abs(k.X0 - p) <= 3
                        && !govde.Any(j => j != k && Math.Abs(j.Ym - k.Ym) < 3 && j.X0 < k.X0 && j.X1 > k.X0 - 15)));
                    if (hiza >= 2 && hiza >= 0.6 * satir) { x = p; break; }
                }
            }
            kol.Add((baslik[i].Ad, x));
        }
        string Kol(K k) { double x = Math.Min(k.X0 + 8, k.Xm); var c = kol.LastOrDefault(c => c.X - 6 <= x); return c.Ad ?? kol[0].Ad; }

        JsonObject? son = null;
        string urunNo = "", miktar = "";
        var grup = new List<JsonObject>();
        void GrupKapat()
        {
            if (grup.Count == 1) grup[0]["adet"] = miktar.Length > 0 ? miktar : "1";
            else foreach (var c in grup) c["adet"] = "1";
            grup.Clear();
        }
        foreach (var sat in Satirlar(govde, 5))
        {
            var h = new Dictionary<string, string>();
            foreach (var g in sat.GroupBy(Kol)) h[g.Key] = Temizle(string.Join(" ", g.Select(k => k.T)));
            string H(string k) => h.TryGetValue(k, out var v) ? v : "";
            bool yalnizAciklama = h.Count == 1 && h.ContainsKey("aciklama");
            if (yalnizAciklama && son != null) { son["aciklama"] = Temizle(J.Oku(son, "aciklama") + " " + H("aciklama")); continue; }
            if (!h.Keys.Any(k => k is "no" or "aciklama" or "tip" or "uretici" or "bmk")) continue;   // yalnız sıra numarası olan boş satır
            if (H("no").Length > 0 || H("sira").Length > 0) { GrupKapat(); urunNo = H("no"); miktar = H("miktar"); }
            var tip = H("tip");
            var uretici = H("uretici");
            // EPLAN'da tip ve üretici alanları ters girilmiş olabilir (Tip = BALLUF, Üretici = BES M08MI-…): rakamsız tip + rakamlı üretici → yer değiştir
            if (tip.Length > 0 && !tip.Any(char.IsDigit) && uretici.Any(char.IsDigit)) (tip, uretici) = (uretici, tip);
            var onek = Regex.Match(urunNo, @"^([A-Z]{2,5})\.(.+)$");
            if (tip.Length == 0) tip = onek.Success ? onek.Groups[2].Value : urunNo;
            if (uretici.Length == 0 && onek.Success && Onekler.TryGetValue(onek.Groups[1].Value, out var ou)) uretici = ou;
            else if (Onekler.TryGetValue(uretici, out var ku2)) uretici = ku2;   // üretici sütununda EPLAN kısaltması: SE → Schneider
            var c = new JsonObject
            {
                ["bmk"] = H("bmk"), ["yer"] = "", ["aciklama"] = H("aciklama"), ["uretici"] = uretici, ["tip"] = tip,
                ["kart"] = "", ["adet"] = "1", ["sayfa"] = "", ["not"] = "", ["_no"] = urunNo
            };
            l.Add(c);
            grup.Add(c);
            son = c;
        }
        GrupKapat();
        // açıklamanın devam satırları da okunduktan sonra: tip / üretici düzeltmesi, katalog kartı
        foreach (var c in l)
        {
            var (tip, uretici, aciklama) = UrunAlanlari(J.Oku(c, "tip"), J.Oku(c, "uretici"), J.Oku(c, "aciklama"), J.Oku(c, "_no"));
            c.Remove("_no");
            c["tip"] = tip; c["uretici"] = uretici; c["aciklama"] = aciklama;
            // katalogda varsa: sistem kartı (stok kodu), açıklama boşsa ürün adı
            var nt = Sik(tip);
            var ku = nt.Length >= 4 ? Katalog.Urunler.FirstOrDefault(u => Sik(u.Kod) == nt) : null;
            if (ku != null)
            {
                if (ku.Stok.Length > 0) c["kart"] = ku.Stok;
                if (aciklama.Length == 0 && ku.Ad.Length > 0) c["aciklama"] = ku.Ad;
            }
            if (J.Oku(c, "aciklama").Length == 0 && Kategori(c) is { Length: > 0 } kat) c["aciklama"] = char.ToUpper(kat[0], Tr) + kat[1..];
        }
        return l;
    }

    // =====================================================================================================
    // Fiş / kablo bağlantı tablosu: PIN NO | KABLO RENGİ | I&O NO | I&O İSMİ
    static JsonObject? FisOku(Sayfa s)
    {
        var io = s.Kel.Where(k => k.N == "I&O").OrderBy(k => k.X0).ToList();
        var pin = s.Kel.Where(k => k.N == "PIN").OrderBy(k => k.X0).FirstOrDefault();
        if (io.Count == 0 || pin is null) return null;
        double basY = io[0].Ym;
        var bas = s.Kel.Where(k => Math.Abs(k.Ym - basY) < 16).ToList();
        double basUst = bas.Min(k => k.Y0), basAlt = bas.Max(k => k.Y1);
        var renkB = bas.Where(k => k.N is "KABLO" or "RENGI" or "(CABLE" or "COLOR)" or "COLOUR)").ToList();
        double pinX = pin.Xm;
        double ioX = io[0].Xm;
        double renkX = renkB.Count > 0 ? renkB.Average(k => k.Xm) : (pinX + ioX) / 2;
        double adX = io.Count > 1 ? io[1].X0 - 8 : ioX + 40;
        double sag = Math.Min(GEN * 0.8, adX + 560);

        var govde = s.Kel.Where(k => k.Y0 > basAlt + 2 && k.Y1 < s.AntetY - 2 && k.X0 > 30 && k.Xm < sag).ToList();
        var pinler = new JsonArray();
        JsonObject? son = null;
        foreach (var sat in Satirlar(govde, 5))
        {
            var p = sat.FirstOrDefault(k => Math.Abs(k.Xm - pinX) < 25 && Regex.IsMatch(k.T, @"^\d{1,3}[A-Z]?$"));
            var renk = Temizle(string.Join(" ", sat.Where(k => k != p && k.Xm > (pinX + renkX) / 2 && k.Xm < (renkX + ioX) / 2).Select(k => k.T)));
            var adr = Temizle(string.Join(" ", sat.Where(k => k.Xm >= (renkX + ioX) / 2 && k.X0 < adX).Select(k => k.T)));
            var ad = Temizle(string.Join(" ", sat.Where(k => k.X0 >= adX).Select(k => k.T)));
            if (p is null)
            {
                if (son != null && renk.Length == 0 && adr.Length == 0 && ad.Length > 0 && !Yer(ad)) son["ad"] = Temizle(J.Oku(son, "ad") + " " + ad);
                continue;
            }
            int n = int.TryParse(Regex.Match(p.T, @"\d+").Value, out var nn) ? nn : 0;
            if (n >= 1 && n <= FisRenk.Length && Katalog.Norm(renk).Replace(" ", "") == Katalog.Norm(FisRenk[n - 1]).Replace(" ", "")) renk = "";
            son = new JsonObject { ["pin"] = p.T, ["renk"] = renk, ["io"] = Yer(adr) ? "" : adr, ["ad"] = Yer(ad) ? "" : ad, ["not"] = "" };
            pinler.Add(son);
        }
        if (pinler.Count == 0) return null;

        // başlık: tablonun üstündeki iki satır ("BU1 24'lu Robot Sinyal Kablo Bağlantısı" / "(BU1 24 Robot Signal Cable Connection)")
        var ust = Satirlar(s.Kel.Where(k => k.Y1 < basUst - 4 && k.Y0 > 28 && k.X0 > 30 && k.X1 < 1160 && !Regex.IsMatch(k.T, @"^[A-F]$")), 5)
                    .Where(x => x.Count > 1).ToList();
        string bmk = "", baslik = "", alt = "";
        if (ust.Count > 0)
        {
            var l1 = ust[0];
            if (BmkRe.IsMatch(l1[0].N.TrimStart('-'))) { bmk = l1[0].T; l1 = l1.Skip(1).ToList(); }
            baslik = Temizle(string.Join(" ", l1.Select(k => k.T)));
            if (ust.Count > 1)
            {
                // "(BU1 24 Robot Signal Cable Connection)" / "BU1 (24 …)" → "24 Robot Signal Cable Connection"
                alt = DisParantez(Temizle(string.Join(" ", ust[1].Select(k => k.T))));
                if (bmk.Length > 0 && alt.StartsWith(bmk + " ", StringComparison.OrdinalIgnoreCase)) alt = DisParantez(alt[(bmk.Length + 1)..].Trim());
            }
        }
        if (baslik.Length == 0) baslik = s.Baslik;
        return new JsonObject { ["bmk"] = bmk, ["baslik"] = baslik, ["altBaslik"] = alt, ["renkElle"] = false, ["pinler"] = pinler };
    }

    // Dıştaki tek parantez çiftini kaldırır: "(ÖN OVALMA ROBOTU(PRE-SCREENING ROBOT))" → "ÖN OVALMA ROBOTU(PRE-SCREENING ROBOT)"
    static string DisParantez(string t)
    {
        t = t.Trim();
        if (t.StartsWith('(') && t.EndsWith(')')) return t[1..^1].Trim();
        if (t.StartsWith('(') && t.Count(c => c == '(') > t.Count(c => c == ')')) return t[1..].Trim();
        return t;
    }

    static bool Yer(string t) => t.Length == 0 || t == "-" || Regex.IsMatch(t, @"^(TEXT\s*)+$", RegexOptions.IgnoreCase);

    // =====================================================================================================
    // Sayfa görüntüsü (Windows PDF işleyicisi): antet kırpılır, 3000 piksel genişlik (~190 dpi A3)
    static async Task<List<string>> PngYaz(string pdf, List<(int Sira, string Hedef, double Kirp)> isler)
    {
        var hatalar = new List<string>();
        using var fs = File.OpenRead(pdf);
        using var ras = fs.AsRandomAccessStream();
        var doc = await Windows.Data.Pdf.PdfDocument.LoadFromStreamAsync(ras);
        foreach (var (sira, hedef, kirp) in isler)
        {
            try
            {
                using var pg = doc.GetPage((uint)(sira - 1));
                var sz = pg.Size;
                double h = sz.Height * Math.Clamp(kirp, 0.5, 1);
                const uint W = 3000;
                var o = new Windows.Data.Pdf.PdfPageRenderOptions
                {
                    SourceRect = new Windows.Foundation.Rect(0, 0, sz.Width, h),
                    DestinationWidth = W,
                    DestinationHeight = (uint)Math.Round(W * h / sz.Width)
                };
                using var ms = new Windows.Storage.Streams.InMemoryRandomAccessStream();
                await pg.RenderToStreamAsync(ms, o);
                ms.Seek(0);
                using var cikis = File.Create(hedef);
                await ms.AsStreamForRead().CopyToAsync(cikis);
            }
            catch (Exception ex)
            {
                hatalar.Add($"s{sira}: {ex.Message}");
            }
        }
        return hatalar;
    }

    /// <summary>Rapor metni (dosyaya ve mesaja).</summary>
    public static string RaporMetni(Sonuc s) => string.Join(Environment.NewLine, s.Rapor);

    /// <summary>Aktarılan proje için yeni klasör: Belgelerim\Elektrik Projeleri\&lt;PDF adı&gt; (doluysa " (2)", " (3)" …).</summary>
    public static string VarsayilanKlasor(string pdf)
    {
        var kok = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Elektrik Projeleri");
        var ad = string.Concat(Path.GetFileNameWithoutExtension(pdf).Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).Trim().TrimEnd('.');
        if (ad.Length == 0) ad = "EPLAN projesi";
        var yol = Path.Combine(kok, ad);
        for (int i = 2; Directory.Exists(yol) && Directory.EnumerateFileSystemEntries(yol).Any(); i++) yol = Path.Combine(kok, $"{ad} ({i})");
        return yol;
    }
}
