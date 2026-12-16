using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

/// <summary>
/// Pano yerleşimi (proje.pano). Montaj plakasındaki cihazlar "yerlesim", kapaktaki elemanlar "kapakElemanlari" dizisinde tutulur.
/// Tablolar boşsa projeden otomatik çıkarılır:
/// - klemens şeritleri;
/// - PLC ve modüller, güvenlik röleleri, röleler, switch;
/// - kaçak akım, sigortalar, motor koruma ve kontaktörler, güç kaynağı, priz;
/// - sürücüler;
/// - kapakta: ana şalter, fan, HMI, buton / lamba, kilit, uyarı etiketi.
/// Dizilim örnek panodaki gibidir. Kablo girişi üstteyse en üst rayda klemensler, ortada kontrol, altta güç bulunur.
/// Çizim sablonlar\pano.js'te yapılır (ray / kanal konumları, görsel, DXF).
/// </summary>
public static class PanoYerlesim
{
    public static readonly string[] PlakaTurleri =
        { "klemens", "kacakAkim", "sigorta", "motorKoruma", "kontaktor", "gucKaynagi", "priz", "plc", "modul", "guvenlikRolesi", "role", "switch", "surucu", "anaSalter", "yedek", "diger" };
    public static readonly string[] KapakTurleri = { "anaSalter", "fan", "filtre", "hmi", "buton", "lamba", "usb", "olcuAleti", "kilit", "etiket", "diger" };
    public static readonly string[] Kanallar = { "25x40", "40x40", "40x60", "60x60", "60x80", "80x80" };

    // Ölçüler mm. Kenar: plaka kenarından kanala. Raylar iki yan kanalın 5 mm içinden başlar, cihazlar rayın 7 mm içinden.
    const double Kenar = 20, KlemensG = 5.2, KlemensUc = 12, KlemensTekY = 48.5, KlemensCiftY = 69.7;

    // Standart pano ölçüleri (G × Y × D), küçükten büyüğe. Ölçü girilmemişse cihazların sığdığı ilk pano önerilir.
    static readonly (int G, int Y, int D)[] Standart =
    {
        (400, 400, 200), (400, 500, 200), (500, 500, 200), (600, 600, 200), (800, 600, 300), (600, 800, 250),
        (800, 800, 300), (800, 1000, 300), (1000, 1000, 300), (1000, 1200, 300), (1200, 1200, 300)
    };

    static Regex R(string p) => new(p, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    // Bilinen ürün ölçüleri (G × Y × D). Kesin = örnek panoda ya da veri sayfasında doğrulandı; değilse tabloda "ölçü doğrulanacak" işaretlenir.
    static readonly (Regex Re, double G, double Y, double D, bool Kesin)[] Kutuphane =
    {
        (R(@"PNOZ\s*X2\.8"), 22.5, 94, 121, true),
        (R(@"PNOZ"), 22.5, 94, 121, false),
        (R(@"\bCS\s*A[RTD]-"), 22.5, 99, 114, false),
        (R(@"DRL-24V120W"), 30, 123.6, 116.8, true),
        (R(@"HDR-15-"), 17.5, 90, 54.5, true), (R(@"HDR-30-"), 35, 90, 54.5, true), (R(@"HDR-60-"), 52.5, 90, 54.5, true),
        (R(@"HDR-100-"), 70, 90, 54.5, true), (R(@"HDR-150-"), 105, 90, 54.5, true),
        (R(@"EDR-75-"), 55, 125.2, 100, false), (R(@"(EDR|NDR|SDR)-120-"), 40, 125.2, 113.5, true),
        (R(@"(NDR|SDR)-240-"), 63, 125.2, 113.5, true), (R(@"(NDR|SDR)-480-"), 85.5, 125.2, 128.5, false),
        (R(@"DVS-008"), 40, 115, 80, true), (R(@"DVS-\d"), 40, 115, 80, false),
        (R(@"AS22[48][PRT]"), 88, 98.3, 95.5, true), (R(@"\bAS\d{3}[A-Z]"), 88, 98.3, 95.5, false),
        (R(@"DVP\d+SV"), 70, 90, 79, false), (R(@"DVP\d+S[PNMSAXE]"), 25.2, 90, 60, false),
        (R(@"6ES7\s*212-?1"), 90, 100, 75, true), (R(@"6ES7\s*214-?1"), 110, 100, 75, true), (R(@"6ES7\s*215-?1"), 130, 100, 75, true),
        (R(@"6ES7\s*22[123]-?1"), 45, 100, 75, true),
        (R(@"857-7\d\d"), 6, 94, 81, true),
        (R(@"\b38\.\d\d"), 6.2, 88, 74, false), (R(@"\b(40|41|44|46|55)\.\d\d"), 15.5, 80, 70, false),
        (R(@"3RV20?1[01]"), 45, 97, 97, true), (R(@"3RV20?21"), 45, 97, 97, true),
        (R(@"3RT20?1[5-8]"), 45, 57.5, 73, true), (R(@"3RT20?2[3-8]"), 45, 85, 97, true),
        (R(@"ASD-?B2-?0[1-4]"), 55, 150, 146, false), (R(@"ASD-?B2-?(07|10|15|20)"), 70, 150, 172, false)
    };

    /// <summary>Plakadaki bir cihaz (tablo satırı).</summary>
    sealed class Oge
    {
        public string Grup = "C", Bmk = "", Tur = "diger", Marka = "", Tip = "", Kat = "", Etiketler = "", Not = "";
        public double G, Y, D, Bosluk;
        public int Adet, Ray;
        public bool Sag, Kontrol;
        public double Genislik => Tur == "klemens" ? Adet * KlemensG + KlemensUc : G;

        public JsonObject Json() => new()
        {
            ["ray"] = Ray.ToString(CultureInfo.InvariantCulture), ["bmk"] = Bmk, ["tur"] = Tur, ["marka"] = Marka, ["tip"] = Tip,
            ["gen"] = Tur == "klemens" ? "" : Yaz(G), ["yuk"] = Tur == "klemens" ? "" : Yaz(Y), ["der"] = Tur == "klemens" || D <= 0 ? "" : Yaz(D),
            ["adet"] = "", ["kat"] = Kat, ["bosluk"] = Bosluk > 0 ? Yaz(Bosluk) : "", ["sag"] = Sag, ["etiketler"] = Etiketler,
            ["kontrol"] = Kontrol, ["not"] = Not
        };
    }

    public static string Yaz(double v) => Math.Round(v, 1).ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',');

    public static double Sayi(string? s, double vars = 0)
    {
        var m = Regex.Match(s ?? "", @"-?\d+(?:[.,]\d+)?");
        return m.Success && double.TryParse(m.Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : vars;
    }

    static IEnumerable<JsonObject> Dizi(JsonObject? o, string k) => (o?[k] as JsonArray ?? new JsonArray()).OfType<JsonObject>();
    static string Oku(JsonObject? o, string k) => J.Oku(o, k).Trim();
    static IEnumerable<string> Adlar(string s) => Regex.Split(s ?? "", @"\s*[,;]\s*|\s+…\s+").Select(x => x.Trim()).Where(x => x.Length > 0);

    /// <summary>Pano çizimleri üretilsin mi (alan yoksa evet).</summary>
    public static bool Cizilsin(JsonObject proje) => proje["pano"] is not JsonObject p || p["ciz"] is null || J.Bool(p, "ciz");

    // ---------------- cihaz listesi ----------------
    sealed class Cihazlar
    {
        readonly Dictionary<string, JsonObject> _d = new(StringComparer.OrdinalIgnoreCase);
        readonly HashSet<string> _panoKodlari = new(StringComparer.OrdinalIgnoreCase) { "+PANO" };
        public readonly List<(string Bmk, JsonObject O)> Sira = new();

        public Cihazlar(JsonObject p)
        {
            foreach (var y in Dizi(p, "yerKodlari"))
                if (Regex.IsMatch(Oku(y, "aciklama"), "pano", RegexOptions.IgnoreCase) && !Regex.IsMatch(Oku(y, "aciklama"), "dış", RegexOptions.IgnoreCase) && Oku(y, "kod").Length > 0)
                    _panoKodlari.Add(Oku(y, "kod"));
            foreach (var o in Dizi(p, "devices"))
                foreach (var a in Adlar(Oku(o, "bmk")))
                    if (_d.TryAdd(a, o)) Sira.Add((a, o));
        }

        public JsonObject? Bul(string bmk) => Adlar(bmk).Select(a => _d.GetValueOrDefault(a)).FirstOrDefault(x => x != null);

        /// <summary>Cihaz panoda mı: cihaz listesinde yeri pano koduysa ya da listede yoksa evet.</summary>
        public bool Panoda(string bmk)
        {
            var c = Bul(bmk);
            var y = Oku(c, "yer");
            return y.Length == 0 || _panoKodlari.Contains(y);
        }

        public bool PanoKodu(string yer) => _panoKodlari.Contains(yer.Trim());

        /// <summary>Açıklamasında "kapak" geçiyor mu (ör. "Ana şalter, sağ kapakta").</summary>
        public bool Kapakta(string bmk) => Regex.IsMatch(Oku(Bul(bmk), "aciklama") + " " + Oku(Bul(bmk), "not"), @"kapa[kğ]", RegexOptions.IgnoreCase);

        public string Marka(string bmk) => Oku(Bul(bmk), "uretici");
        public string Tip(string bmk) => Oku(Bul(bmk), "tip");
        public string Aciklama(string bmk) => Oku(Bul(bmk), "aciklama");
    }

    // ---------------- ölçüler ----------------
    /// <summary>Katalogdaki ürünün ölçüsü (ürün bilgisi → teknik bilgiler: "Ölçü (G×Y×D)" = "22,5 × 94 × 121" ya da ayrı Genişlik / Yükseklik / Derinlik).</summary>
    public static (double G, double Y, double D)? KatalogOlcu(KatalogUrunu? u)
    {
        if (u?.Cizim?["teknik"] is not JsonObject t) return null;
        double g = 0, y = 0, d = 0;
        foreach (var (k, v) in t)
        {
            var s = v?.ToString() ?? "";
            if (Regex.IsMatch(k, @"ölçü|olcu|boyut|dimension|G\s*[×x]\s*Y", RegexOptions.IgnoreCase))
            {
                var m = Regex.Matches(s, @"\d+(?:[.,]\d+)?");
                if (m.Count >= 2) { g = Sayi(m[0].Value); y = Sayi(m[1].Value); if (m.Count >= 3) d = Sayi(m[2].Value); }
            }
            else if (Regex.IsMatch(k, @"^(genişlik|genislik|width)", RegexOptions.IgnoreCase)) g = Sayi(s);
            else if (Regex.IsMatch(k, @"^(yükseklik|yukseklik|height)", RegexOptions.IgnoreCase)) y = Sayi(s);
            else if (Regex.IsMatch(k, @"^(derinlik|depth)", RegexOptions.IgnoreCase)) d = Sayi(s);
        }
        return g > 0 && y > 0 ? (g, y, d) : null;
    }

    static string Norm(string s) => Regex.Replace(s.ToUpperInvariant(), @"[\s\-_./]", "");

    /// <summary>Metindeki üretici kodu katalogdaki bir ürünle eşleşiyorsa o ürün (en uzun kod).</summary>
    static KatalogUrunu? KatalogBul(string metin)
    {
        var n = Norm(metin);
        if (n.Length < 4) return null;
        KatalogUrunu? en = null;
        int uz = 0;
        foreach (var u in Katalog.Urunler)
        {
            if (u.Kod.Length < 4) continue;
            var k = Norm(u.Kod);
            if (k.Length > uz && n.Contains(k)) { en = u; uz = k.Length; }
        }
        return en;
    }

    static string MarkaTahmin(string metin)
    {
        (string Re, string Ad)[] t =
        {
            (@"siemens|\b5S[LVYJ]|\b3R[VTHB]|\b3LD|6ES7|SITOP", "Siemens"), (@"schneider|iC60|\bA9[FRN]|\bLC1|\bGV2|\bXB[45]", "Schneider"),
            (@"pilz|PNOZ", "Pilz"), (@"pizzato|\bCS\s*A[RTD]", "Pizzato"), (@"mean\s*well|\b[HENS]DR-|\bDR-\d", "Mean Well"),
            (@"delta|\bDVP|\bAS\d{3}|\bDOP-|\bDRL-|\bDVS-|\bASD-|\bVFD|\bMS300|\bME300", "Delta"), (@"omron|S8VK|\bCP1|\bNX1", "Omron"),
            (@"wago|\b857-|\b2002-|\b787-|\b788-", "WAGO"), (@"finder|\b(38|40|41|44|46|55)\.\d\d\.", "Finder"), (@"phoenix|QUINT|\bPT\s*\d", "Phoenix Contact"),
            (@"\babb\b|\bS20\d", "ABB"), (@"eaton|moeller|\bPKZ|\bDILM", "Eaton"), (@"legrand", "Legrand")
        };
        foreach (var (re, ad) in t) if (Regex.IsMatch(metin, re, RegexOptions.IgnoreCase)) return ad;
        return "";
    }

    static int Watt(string metin)
    {
        var m = Regex.Match(metin, @"(\d+(?:[.,]\d+)?)\s*W\b", RegexOptions.IgnoreCase);
        if (m.Success) return (int)Sayi(m.Groups[1].Value);
        m = Regex.Match(metin, @"(\d+(?:[.,]\d+)?)\s*A\b");
        return m.Success ? (int)(24 * Sayi(m.Groups[1].Value)) : 0;
    }

    /// <summary>Cihaz ölçüsü: katalog → bilinen ürünler → türe göre varsayılan (tahmin).</summary>
    static void OlcuVer(Oge o, int kutup = 1)
    {
        var metin = (o.Marka + " " + o.Tip).Trim();
        var urun = KatalogBul(o.Tip);
        if (o.Marka.Length == 0) o.Marka = urun?.Marka is { Length: > 0 } um ? um : MarkaTahmin(metin);
        if (KatalogOlcu(urun) is { } ko) { (o.G, o.Y, o.D) = ko; return; }
        foreach (var k in Kutuphane)
            if (k.Re.IsMatch(metin)) { o.G = k.G; o.Y = k.Y; o.D = k.D; o.Kontrol = !k.Kesin; return; }
        kutup = Math.Clamp(kutup, 1, 4);
        (o.G, o.Y, o.D, bool kesin) = o.Tur switch
        {
            "sigorta" => (18.0 * kutup, 90.0, 70.0, Regex.IsMatch(metin, @"5SL|5SY", RegexOptions.IgnoreCase)),
            "kacakAkim" => (kutup >= 3 ? 72.0 : 36.0, 90.0, 70.0, false),
            "motorKoruma" => (45.0, 97.0, 97.0, false),
            "kontaktor" => (45.0, 85.0, 97.0, false),
            "gucKaynagi" => Watt(metin) switch
            {
                > 0 and <= 30 => (35.0, 90.0, 55.0, false),
                > 30 and <= 60 => (52.5, 90.0, 55.0, false),
                > 120 and <= 240 => (63.0, 125.0, 115.0, false),
                > 240 => (85.0, 125.0, 128.0, false),
                _ => (40.0, 125.0, 115.0, false)
            },
            "priz" => (45.0, 80.0, 60.0, false),
            "plc" => (100.0, 100.0, 80.0, false),
            "modul" => (40.0, 100.0, 80.0, false),
            "guvenlikRolesi" => (22.5, 100.0, 120.0, false),
            "role" => (16.0, 80.0, 70.0, false),
            "switch" => (40.0, 115.0, 80.0, false),
            "surucu" => (60.0, 150.0, 150.0, false),
            "anaSalter" => (90.0, 90.0, 80.0, false),
            "yedek" => (60.0, 90.0, 0.0, true),
            _ => (45.0, 90.0, 70.0, false)
        };
        o.Kontrol = !kesin;
    }

    // ---------------- klemens şeritleri ----------------
    sealed record Serit(string Seri, int Adet, bool Cift, bool Ac);

    /// <summary>
    /// Şeritler ve tahmini klemens sayıları. Çizimde gerçek sayı şemadan (klemens planı + şemada kullanılan klemensler) alınır.
    /// Buradaki sayı yalnız rayların dağıtılması için kullanılır.
    /// </summary>
    static List<Serit> Seritler(JsonObject p)
    {
        var dc = p["dc"] as JsonObject; var plc = p["plc"] as JsonObject; var bes = p["besleme"] as JsonObject;
        string dcs = Oku(dc, "klemensSeri") is { Length: > 0 } a ? a : "-X2";
        string pls = Oku(plc, "klemensSeri") is { Length: > 0 } b ? b : "-X3";
        string giris = Oku(bes, "girisKlemens"), cikis = Oku(bes, "cikisKlemens");
        bool ucFaz = Oku(bes, "faz") == "3";
        var terms = Dizi(p, "terminals").ToList();
        var ksAc = Dizi(p, "klemensSerileri").ToDictionary(k => Oku(k, "seri"), k => Oku(k, "aciklama"), StringComparer.OrdinalIgnoreCase);

        var sira = new List<string>();
        void Ekle(string s) { if (s.Length > 0 && !sira.Contains(s, StringComparer.OrdinalIgnoreCase)) sira.Add(s); }
        foreach (var k in Dizi(p, "klemensSerileri")) Ekle(Oku(k, "seri"));
        foreach (var t in terms) Ekle(Oku(t, "seri"));

        // Başka alanlarda geçen klemensler: "-X7:5,6", "-X5:1,2,3,PE"
        var refs = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        void Ref(string metin)
        {
            foreach (Match m in Regex.Matches(metin, @"(-X\d+[A-Za-z]?)\s*:\s*([0-9A-Za-z]+(?:\s*,\s*[0-9A-Za-z]+)*)"))
            {
                if (!refs.TryGetValue(m.Groups[1].Value, out var set)) refs[m.Groups[1].Value] = set = new(StringComparer.OrdinalIgnoreCase);
                foreach (var n in m.Groups[2].Value.Split(',')) set.Add(n.Trim());
                Ekle(m.Groups[1].Value);
            }
        }
        foreach (var g in Dizi(p, "guvenlik")) Ref(Oku(g, "sahaKlemens"));
        foreach (var m in Dizi(p, "motorlar")) Ref(Oku(m, "klemens"));

        var IN = Dizi(p, "plcIn").Count(); var OUT = Dizi(p, "plcOut").Count();
        bool plcCift = Oku(plc, "klemensDuzen") != "ayri";
        var dct = Dizi(dc, "tuketiciler").Count();
        var sonuc = new List<Serit>();
        if (IN + OUT > 0) { Ekle(pls); }
        if (dct > 0) Ekle(dcs);
        if (giris.Length > 0 && p["besleme"] is JsonObject) Ekle(giris);
        if (cikis.Length > 0 && Dizi(p, "devreler").Any(d => Oku(d, "yuk") is "disari" or "fan" or "motor")) Ekle(cikis);

        foreach (var s in sira)
        {
            var rows = terms.Where(t => string.Equals(Oku(t, "seri"), s, StringComparison.OrdinalIgnoreCase)).ToList();
            int fiz = rows.Count(t => Oku(t, "kat") != "alt");
            bool cift = rows.Any(t => Oku(t, "kat") is "üst" or "alt") || Regex.IsMatch(ksAc.GetValueOrDefault(s) ?? "", "çift", RegexOptions.IgnoreCase);
            if (refs.TryGetValue(s, out var set))
            {
                var yeni = set.Where(n => !rows.Any(t => string.Equals(Oku(t, "no"), n, StringComparison.OrdinalIgnoreCase))).Count();
                fiz += cift ? (yeni + 1) / 2 : yeni;
            }
            if (string.Equals(s, pls, StringComparison.OrdinalIgnoreCase) && IN + OUT > 0) { fiz += plcCift ? Math.Max(IN, OUT) : IN + OUT; cift = plcCift; }
            if (string.Equals(s, dcs, StringComparison.OrdinalIgnoreCase) && dct > 0) { fiz += dct + (J.Bool(dc, "peKlemens") ? 1 : 0); cift = true; }
            if (rows.Count == 0 && string.Equals(s, giris, StringComparison.OrdinalIgnoreCase)) fiz = Math.Max(fiz, ucFaz ? 5 : 3);
            if (rows.Count == 0 && string.Equals(s, cikis, StringComparison.OrdinalIgnoreCase))
                fiz = Math.Max(fiz, Dizi(p, "devreler").Where(d => Oku(d, "yuk") is "disari" or "fan" or "motor").Sum(d => Oku(d, "kutup") == "3" ? 4 : 3));
            if (fiz == 0) continue;
            bool ac = string.Equals(s, giris, StringComparison.OrdinalIgnoreCase) || string.Equals(s, cikis, StringComparison.OrdinalIgnoreCase);
            sonuc.Add(new Serit(s, fiz, cift, ac));
        }
        // sıra: PLC G/Ç, 24 V, diğerleri; 230 V şeritleri en sağda (çıkış, en sağda giriş)
        int Sira(Serit x) =>
            string.Equals(x.Seri, pls, StringComparison.OrdinalIgnoreCase) ? 0 :
            string.Equals(x.Seri, dcs, StringComparison.OrdinalIgnoreCase) ? 1 :
            string.Equals(x.Seri, cikis, StringComparison.OrdinalIgnoreCase) ? 3 :
            string.Equals(x.Seri, giris, StringComparison.OrdinalIgnoreCase) ? 4 : 2;
        return sonuc.Select((x, i) => (x, i)).OrderBy(t => Sira(t.x)).ThenBy(t => t.i).Select(t => t.x).ToList();
    }

    // ---------------- plakadaki cihazlar ----------------
    static List<Oge> PlakaOgeleri(JsonObject p, Cihazlar c)
    {
        var l = new List<Oge>();
        var var_ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        bool Var(string bmk) => Adlar(bmk).Any(var_.Contains);
        void Isaretle(string bmk) { foreach (var a in Adlar(bmk)) var_.Add(a); }

        Oge? Ekle(string grup, string bmk, string tur, string tip, int kutup = 1, string marka = "")
        {
            bmk = bmk.Trim();
            if (bmk.Length > 0 && (Var(bmk) || !c.Panoda(bmk))) return null;
            if (c.Tip(bmk) is { Length: > 0 } ct && tip.Length == 0) tip = ct;
            var o = new Oge { Grup = grup, Bmk = bmk, Tur = tur, Tip = tip.Trim(), Marka = marka.Length > 0 ? marka : c.Marka(bmk) };
            OlcuVer(o, kutup);
            l.Add(o);
            Isaretle(bmk);
            return o;
        }

        // klemensler
        foreach (var s in Seritler(p))
        {
            if (Var(s.Seri)) continue;
            // klemens ürünü: cihaz listesinde bu şeridi içeren klemens satırı (ör. "-X2, -X3, -X4 | WAGO | 2002-2201")
            var kd = c.Bul(s.Seri) is { } d && Regex.IsMatch(Oku(d, "aciklama"), "klemens", RegexOptions.IgnoreCase) ? d : null;
            l.Add(new Oge { Grup = "K", Bmk = s.Seri, Tur = "klemens", Adet = s.Adet, Kat = s.Cift ? "cift" : "tek", Sag = s.Ac, Y = s.Cift ? KlemensCiftY : KlemensTekY,
                            Marka = Oku(kd, "uretici"), Tip = Oku(kd, "tip") });
            Isaretle(s.Seri);
        }

        // kontrol: PLC, modüller, güvenlik röleleri, röleler, switch
        var plc = p["plc"] as JsonObject;
        var moduller = Dizi(plc, "moduller").ToList();
        if (moduller.Count > 0)
            for (int i = 0; i < moduller.Count; i++)
                Ekle("C", Oku(moduller[i], "bmk") is { Length: > 0 } mb ? mb : i == 0 ? Oku(plc, "bmk") : "", i == 0 ? "plc" : "modul", Oku(moduller[i], "model"));
        else if (Oku(plc, "model").Length > 0 || Dizi(p, "plcIn").Any() || Dizi(p, "plcOut").Any())
            Ekle("C", Oku(plc, "bmk") is { Length: > 0 } pb ? pb : "-A1", "plc", Oku(plc, "model"));
        foreach (var g in Dizi(p, "guvenlik"))
            foreach (var b in Adlar(Oku(g, "roleBmk")))
                if (Oku(g, "tur") != "kapi" || Oku(g, "roleTip").Length > 0) Ekle("C", b, "guvenlikRolesi", Oku(g, "roleTip"));
        foreach (var d in Dizi(p, "devreler")) foreach (var b in Adlar(Oku(d, "roleBmk"))) Ekle("C", b, "role", Oku(d, "roleTip"));
        foreach (var o in Dizi(p, "plcOut")) if (Oku(o, "tur") == "role") foreach (var b in Adlar(Oku(o, "cihaz"))) Ekle("C", b, "role", Oku(o, "cihazTip"));
        var ag = p["ag"] as JsonObject;
        if (Oku(ag, "switchBmk").Length > 0) Ekle("C", Oku(ag, "switchBmk"), "switch", Oku(ag, "switchModel"));

        // güç: kaçak akım, sigortalar, motor koruma / kontaktör, güç kaynağı, priz
        var bes = p["besleme"] as JsonObject;
        bool ucFaz = Oku(bes, "faz") == "3";
        if (Oku(bes, "kacakAkimBmk").Length > 0) Ekle("G", Oku(bes, "kacakAkimBmk"), "kacakAkim", Oku(bes, "kacakAkimSatir2"), ucFaz ? 4 : 2);
        if (Oku(bes, "anaSalterBmk") is { Length: > 0 } qs && !AnaSalterKapakta(p, c)) Ekle("G", qs, "anaSalter", Oku(bes, "anaSalterSatir2"));
        foreach (var d in Dizi(p, "devreler"))
            if (Oku(d, "sigorta").Length > 0) Ekle("G", Oku(d, "sigorta"), "sigorta", (Oku(d, "tip") + " " + Oku(d, "deger")).Trim(), Oku(d, "kutup") == "3" ? 3 : 1);
        foreach (var v in Dizi(p, "servolar"))
            if (Oku(v, "sigortaBmk").Length > 0) Ekle("G", Oku(v, "sigortaBmk"), "sigorta", (Oku(v, "sigortaTip") + " " + Oku(v, "sigortaDeger")).Trim(), Oku(v, "besleme") == "3" && ucFaz ? 3 : 1);
        foreach (var m in Dizi(p, "motorlar"))
        {
            if (Oku(m, "qBmk").Length > 0) Ekle("G", Oku(m, "qBmk"), "motorKoruma", (Oku(m, "qTip") + " " + Oku(m, "qAyar")).Trim());
            if (Oku(m, "kBmk").Length > 0) Ekle("G", Oku(m, "kBmk"), "kontaktor", Oku(m, "kTip"));
            if (Oku(m, "k2Bmk").Length > 0) Ekle("G", Oku(m, "k2Bmk"), "kontaktor", Oku(m, "kTip"));
        }
        foreach (var d in Dizi(p, "devreler"))
        {
            var yb = Oku(d, "yukBmk");
            var yt = (Oku(d, "yukSatir1") + " " + Oku(d, "yukSatir2")).Trim();
            switch (Oku(d, "yuk"))
            {
                case "guc": Ekle("G", yb, "gucKaynagi", c.Tip(yb).Length > 0 ? "" : Model(yt)); break;
                case "prizIc": Ekle("G", yb, "priz", c.Tip(yb).Length > 0 ? "" : Oku(d, "yukSatir1")); break;
                case "diger": if (yb.Length > 0 && !c.Kapakta(yb)) Ekle("G", yb, "diger", c.Tip(yb).Length > 0 ? "" : yt); break;
            }
        }

        // sürücüler
        foreach (var v in Dizi(p, "servolar")) if (Oku(v, "bmk").Length > 0) Ekle("S", Oku(v, "bmk"), "surucu", (Oku(v, "marka") + " " + Oku(v, "model")).Trim());
        foreach (var m in Dizi(p, "motorlar")) if (Oku(m, "uBmk").Length > 0) Ekle("S", Oku(m, "uBmk"), "surucu", Oku(m, "uTip"));

        // cihaz listesinde panoda olup henüz yerleşmeyenler (kapaktakiler hariç)
        foreach (var (bmk, o) in c.Sira)
        {
            if (Var(bmk) || !c.PanoKodu(Oku(o, "yer")) || c.Kapakta(bmk) || bmk.StartsWith('+')) continue;
            var on = Regex.Match(bmk, @"^-([A-Z]+)").Groups[1].Value;
            var ac = Oku(o, "aciklama");
            (string grup, string tur)? t = on switch
            {
                "X" or "W" or "XD" => null,
                "XS" => ("G", "priz"),
                "F" => Regex.IsMatch(ac, "kaçak|RCD|IΔ", RegexOptions.IgnoreCase) ? ("G", "kacakAkim") : ("G", "sigorta"),
                "Q" => ("G", "motorKoruma"),
                "K" => Regex.IsMatch(ac, "güvenlik|PNOZ", RegexOptions.IgnoreCase) ? ("C", "guvenlikRolesi") : Regex.IsMatch(ac, "kontaktör", RegexOptions.IgnoreCase) ? ("G", "kontaktor") : ("C", "role"),
                "T" => Regex.IsMatch(ac, "güç kaynağı|24\\s*V", RegexOptions.IgnoreCase) ? ("G", "gucKaynagi") : ("G", "diger"),
                "U" => ("S", "surucu"),
                "A" => Regex.IsMatch(ac, "switch", RegexOptions.IgnoreCase) ? ("C", "switch") : Regex.IsMatch(ac, @"\bPLC\b", RegexOptions.IgnoreCase) ? ("C", "plc") : ("C", "diger"),
                "S" or "H" or "P" or "M" or "E" => null,   // buton, lamba, ölçü aleti, fan: kapakta ya da pano dışında
                _ => ("C", "diger")
            };
            if (t is null) continue;
            var kutup = Regex.Match(ac, @"(\d)\s*P\b|(\d)\s*kutup", RegexOptions.IgnoreCase) is { Success: true } km ? (int)Sayi(km.Value) : 1;
            Ekle(t.Value.grup, bmk, t.Value.tur, Oku(o, "tip"), kutup, Oku(o, "uretici"));
        }
        return l;
    }

    // "DRL-24V120W1EN" gibi model kodu içeren sözcük; yoksa metnin kendisi
    static string Model(string metin)
    {
        var m = Regex.Match(metin, @"\b[A-Z0-9]{2,}[-.][A-Z0-9][A-Z0-9\-./]*", RegexOptions.IgnoreCase);
        return m.Success ? m.Value : metin;
    }

    static bool AnaSalterKapakta(JsonObject p, Cihazlar c)
    {
        var bes = p["besleme"] as JsonObject;
        var bmk = Oku(bes, "anaSalterBmk");
        var metin = Oku(bes, "anaSalterNot") + " " + c.Aciklama(bmk);
        if (Regex.IsMatch(metin, @"kapa[kğ]", RegexOptions.IgnoreCase)) return true;
        return !Regex.IsMatch(metin, @"plaka|ray|pano içi", RegexOptions.IgnoreCase);
    }

    static bool Moduler(Oge o) => o.Tur is "sigorta" or "kacakAkim";

    /// <summary>
    /// Cihazları raylara dağıtır: grup sırası kablo girişine göre (üst: klemens, kontrol, güç, sürücü; alt: tersi, klemens en altta).
    /// Ray dolunca aynı grup yeni raya geçer. Döner: her rayın en yüksek cihazı (mm).
    /// </summary>
    static List<double> Dagit(List<Oge> ogeler, double plakaG, double kanalG, bool ustGiris)
    {
        double kul = plakaG - 2 * (Kenar + kanalG + 5 + 7);
        var gruplar = ustGiris ? new[] { "K", "C", "G", "S" } : new[] { "S", "C", "G", "K" };
        var yuk = new List<double>();
        foreach (var g in gruplar)
        {
            var liste = ogeler.Where(o => o.Grup == g).ToList();
            if (liste.Count == 0) continue;
            yuk.Add(0);
            double dolu = 0;
            Oge? onceki = null;
            // sağa yaslananlar listenin sonunda (en sağdaki en son)
            foreach (var o in liste.Where(o => !o.Sag).Concat(liste.Where(o => o.Sag)))
            {
                o.Bosluk = 0;
                double ara = 0;
                if (onceki != null)
                {
                    if (o.Tur == "klemens" && onceki.Tur == "klemens") o.Bosluk = 10;
                    else if (o.Tur == "surucu" && onceki.Tur == "surucu") o.Bosluk = 10;
                    else if (onceki.Tur != o.Tur && !(Moduler(onceki) && Moduler(o))) o.Bosluk = 8;
                    ara = (Moduler(onceki) && Moduler(o) ? 0 : 3) + o.Bosluk;
                }
                if (onceki != null && dolu + ara + o.Genislik > kul) { yuk.Add(0); dolu = 0; ara = 0; o.Bosluk = 0; }
                dolu += ara + o.Genislik;
                o.Ray = yuk.Count;
                yuk[^1] = Math.Max(yuk[^1], o.Y);
                onceki = o;
            }
        }
        // sağa yaslananlarda boşluk, sağındaki komşuyla arası demektir: en sağdakinde 0
        foreach (var grup in ogeler.Where(o => o.Sag).GroupBy(o => o.Ray))
        {
            var s = grup.ToList();
            for (int i = 0; i < s.Count; i++) s[i].Bosluk = i == s.Count - 1 ? 0 : 10;
        }
        return yuk;
    }

    static bool Sigar(List<double> rayYuk, double plakaY, double kanalG) =>
        rayYuk.Sum() + 2 * Kenar + (rayYuk.Count + 1) * kanalG <= plakaY;

    public static double KanalGenislik(string kanal) => Regex.Match(kanal ?? "", @"(\d+(?:[.,]\d+)?)") is { Success: true } m ? Sayi(m.Value, 40) : 40;

    // ---------------- pano bilgisi ----------------
    /// <summary>Boş pano alanlarını cihaz listesindeki pano satırından doldurur ("Pano 800 G × 600 Y × 300 D, çift sac kapak, montaj plakası ETS TS 0806").</summary>
    static void PanoBilgisi(JsonObject p, JsonObject pano, Cihazlar c)
    {
        var satir = c.Sira.Select(x => x.O).FirstOrDefault(o => Oku(o, "bmk").StartsWith('+') && Regex.IsMatch(Oku(o, "aciklama"), @"^pano\b", RegexOptions.IgnoreCase))
                    ?? c.Sira.Select(x => x.O).FirstOrDefault(o => Regex.IsMatch(Oku(o, "aciklama"), @"^pano\b.*\d+\s*G", RegexOptions.IgnoreCase));
        void Bos(string k, string v) { if (Oku(pano, k).Length == 0 && v.Length > 0) pano[k] = v; }
        if (satir != null)
        {
            var ac = Oku(satir, "aciklama");
            var m = Regex.Match(ac, @"(\d+)\s*G?\s*[×x]\s*(\d+)\s*Y?\s*[×x]\s*(\d+)", RegexOptions.IgnoreCase);
            if (m.Success) { Bos("gen", m.Groups[1].Value); Bos("yuk", m.Groups[2].Value); Bos("der", m.Groups[3].Value); }
            Bos("ad", (Oku(satir, "uretici") + " " + Oku(satir, "tip")).Trim());
            if (Regex.IsMatch(ac, @"çift\s+(\w+\s+)?kapak", RegexOptions.IgnoreCase)) Bos("kapak", "cift");
            else if (Regex.IsMatch(ac, @"tek\s+(\w+\s+)?kapak", RegexOptions.IgnoreCase)) Bos("kapak", "tek");
            if (Regex.IsMatch(ac, @"\bcam\b", RegexOptions.IgnoreCase)) Bos("kapakMalzeme", "cam");
            else if (Regex.IsMatch(ac, @"\bsac\b", RegexOptions.IgnoreCase)) Bos("kapakMalzeme", "sac");
            var pm = Regex.Match(ac, @"montaj plakası\s+([A-ZÇŞİÖÜĞ][\w ]*?\d+)", RegexOptions.IgnoreCase);
            if (pm.Success) Bos("plakaAd", pm.Groups[1].Value.Trim());
        }
        Bos("kanal", "40x60");
        Bos("kabloGirisi", "ust");
    }

    // ---------------- kapak elemanları ----------------
    static List<JsonObject> KapakOgeleri(JsonObject p, Cihazlar c, double W, double H, bool cift)
    {
        var l = new List<JsonObject>();
        var var_ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // kapaklar: çift kapakta sol / sağ yarım, tek kapakta tamamı
        double sagX0 = cift ? W / 2 + 2 : 3, sagX1 = W - 3, solX0 = 3, solX1 = cift ? W / 2 - 2 : W - 3;
        double sagOrta = (sagX0 + sagX1) / 2, solOrta = (solX0 + solX1) / 2;
        string sagAd = cift ? "sağ" : "tek", solAd = cift ? "sol" : "tek";

        JsonObject Eleman(string bmk, string tur, string tip, double g, double y, string kesim, bool kontrol, string kapakAd)
        {
            var o = new JsonObject
            {
                ["bmk"] = bmk, ["tur"] = tur, ["tip"] = tip, ["kapak"] = kapakAd, ["x"] = "", ["y"] = "",
                ["gen"] = Yaz(g), ["yuk"] = Yaz(y), ["kesim"] = kesim, ["kontrol"] = kontrol, ["not"] = ""
            };
            foreach (var a in Adlar(bmk)) var_.Add(a);
            l.Add(o);
            return o;
        }
        void Konum(JsonObject o, double x, double y) { o["x"] = Yaz(x); o["y"] = Yaz(y); }
        bool Yapildi(string bmk) => bmk.Length > 0 && Adlar(bmk).Any(var_.Contains);
        static (double G, double Y)? Olcu(string metin, bool kesim)
        {
            var m = Regex.Match(metin, (kesim ? @"kesim\s*" : @"(?<!kesim\s*)\b") + @"(\d+(?:[.,]\d+)?)\s*[×x]\s*(\d+(?:[.,]\d+)?)", RegexOptions.IgnoreCase);
            return m.Success ? (Sayi(m.Groups[1].Value), Sayi(m.Groups[2].Value)) : null;
        }

        // sağ kapak üstü sütun: ana şalter, altında Ø22 elemanlar
        double sutunX = sagX1 - 28 - 35, sutunY = 26;
        var bes = p["besleme"] as JsonObject;
        var qb = Oku(bes, "anaSalterBmk");
        if (qb.Length > 0 && AnaSalterKapakta(p, c) && c.Panoda(qb))
        {
            var tip = Oku(bes, "anaSalterSatir2") is { Length: > 0 } t ? t : c.Tip(qb);
            bool ld = Regex.IsMatch(tip, "3LD", RegexOptions.IgnoreCase);
            double g = ld ? 67 : 70;
            var o = Eleman(qb, "anaSalter", "Ana şalter " + tip, g, g, ld ? "Siemens 3LD2 şablonu" : "üretici şablonu", !ld, sagAd);
            sutunX = sagX1 - 28 - g / 2;
            Konum(o, sutunX, sutunY + g / 2);
            sutunY += g;
        }

        // cihaz listesinde açıklamasında "kapak" geçen ya da panoda olan buton / lamba / ölçü aleti
        var fanlar = new List<(JsonObject O, string Ac)>();
        var butonlar = new List<JsonObject>();
        var buyukler = new List<JsonObject>();
        foreach (var d in Dizi(p, "devreler"))
            if (Oku(d, "yuk") == "fan" && Oku(d, "yukBmk") is { Length: > 0 } fb && c.Panoda(fb) && !Yapildi(fb))
            {
                var ac = c.Aciklama(fb) + " " + Oku(d, "yukSatir1") + " " + Oku(d, "yukSatir2");
                var dis = Olcu(ac, false) ?? (150, 150);
                var kes = Olcu(ac, true);
                var tip = (c.Marka(fb) + " " + c.Tip(fb)).Trim();
                var o = Eleman(fb, "fan", "Filtreli fan" + (tip.Length > 0 ? " " + tip : ""), dis.G, dis.Y, kes is { } k ? Yaz(k.G) + " × " + Yaz(k.Y) : Yaz(dis.G - 25) + " × " + Yaz(dis.Y - 25), kes is null, solAd);
                fanlar.Add((o, ac));
            }
        foreach (var (bmk, d) in c.Sira)
        {
            if (Yapildi(bmk) || bmk.StartsWith('+') || !c.PanoKodu(Oku(d, "yer"))) continue;
            var ac = Oku(d, "aciklama");
            bool kapakta = c.Kapakta(bmk);
            var on = Regex.Match(bmk, @"^-([A-Z]+)").Groups[1].Value;
            var tip = (Oku(d, "uretici") + " " + Oku(d, "tip")).Trim();
            if (Regex.IsMatch(ac, @"\bfan\b", RegexOptions.IgnoreCase) && (kapakta || on == "M"))
            {
                var dis = Olcu(ac, false) ?? (150, 150);
                var kes = Olcu(ac, true);
                fanlar.Add((Eleman(bmk, "fan", "Filtreli fan " + tip, dis.G, dis.Y, kes is { } k ? Yaz(k.G) + " × " + Yaz(k.Y) : Yaz(dis.G - 25) + " × " + Yaz(dis.Y - 25), kes is null, solAd), ac));
            }
            else if (Regex.IsMatch(ac, @"filtre", RegexOptions.IgnoreCase) && kapakta)
            {
                var dis = Olcu(ac, false) ?? (150, 150);
                var kes = Olcu(ac, true);
                fanlar.Add((Eleman(bmk, "filtre", "Çıkış filtresi " + tip, dis.G, dis.Y, kes is { } k ? Yaz(k.G) + " × " + Yaz(k.Y) : Yaz(dis.G - 25) + " × " + Yaz(dis.Y - 25), kes is null, sagAd), ac));
            }
            else if (Regex.IsMatch(ac + " " + tip, @"\busb\b", RegexOptions.IgnoreCase) && kapakta)
            {
                var o = Eleman(bmk, "usb", "USB panel arayüzü " + Oku(d, "tip"), 30, 30, "Ø22,5", false, sagAd);
                Konum(o, sutunX, sutunY + 41 + 15); sutunY += 41 + 30;
            }
            else if (on is "S" or "H" || (kapakta && Regex.IsMatch(ac, @"buton|lamba|anahtar|selekt", RegexOptions.IgnoreCase)))
                butonlar.Add(Eleman(bmk, on == "H" || Regex.IsMatch(ac, "lamba", RegexOptions.IgnoreCase) ? "lamba" : "buton", (ac.Length > 0 ? ac : "Buton") + (Oku(d, "tip").Length > 0 ? " " + Oku(d, "tip") : ""), 30, 30, "Ø22,5", false, sagAd));
            else if (on == "P" || (kapakta && Regex.IsMatch(ac, @"ölçü|metre|analiz|sayaç", RegexOptions.IgnoreCase)))
                buyukler.Add(Eleman(bmk, "olcuAleti", (ac.Length > 0 ? ac : "Ölçü aleti") + " " + Oku(d, "tip"), 96, 96, "92 × 92", true, sagAd));
            else if (kapakta)
                buyukler.Add(Eleman(bmk, "diger", (ac.Length > 0 ? ac : "Eleman") + " " + Oku(d, "tip"), 60, 60, "", true, sagAd));
        }

        // HMI: cihaz listesinde panodaysa ya da listede yoksa (ve notunda "makine" geçmiyorsa) kapakta
        var plc = p["plc"] as JsonObject;
        var hb = Oku(plc, "hmiBmk");
        var hm = Oku(plc, "hmiModel");
        if (hm.Length > 0 && !Yapildi(hb) && (c.Bul(hb) is { } hd ? c.PanoKodu(Oku(hd, "yer")) : !Regex.IsMatch(Oku(plc, "hmiNot"), "makine", RegexOptions.IgnoreCase)))
        {
            var inc = Regex.Match(hm, @"DOP-?1(\d\d)", RegexOptions.IgnoreCase) is { Success: true } dm ? Sayi(dm.Groups[1].Value)
                    : Regex.Match(hm + " " + c.Aciklama(hb), @"(\d{1,2}(?:[.,]\d)?)\s*(""|inç|inch|”)", RegexOptions.IgnoreCase) is { Success: true } im ? Sayi(im.Groups[1].Value) : 7;
            (double g, double y, double kg, double ky) = inc switch
            {
                <= 5 => (140.0, 100.0, 128.0, 88.0),
                <= 7.5 => (200.0, 146.0, 192.0, 138.0),
                <= 10.5 => (272.0, 212.0, 260.0, 202.0),
                <= 12.5 => (324.0, 242.0, 313.0, 231.0),
                _ => (400.0, 310.0, 388.0, 298.0)
            };
            var o = Eleman(hb, "hmi", "Operatör paneli " + hm, g, y, Yaz(kg) + " × " + Yaz(ky), true, sagAd);
            // sağ kapağın ortası; ana şalter sütununa değiyorsa sola kaydır
            double x = sagOrta;
            if (x + g / 2 > sutunX - 50) x = Math.Max(sagX0 + 20 + g / 2, sutunX - 50 - g / 2);
            Konum(o, x, Math.Max(26 + y / 2, H * 0.38));
        }

        // fan alt (soğuk hava girişi), filtre üst; açıklamada "üst" geçiyorsa fan üstte
        foreach (var (o, ac) in fanlar)
        {
            double g = Sayi(J.Oku(o, "gen"), 150), y = Sayi(J.Oku(o, "yuk"), 150);
            bool ust = Regex.IsMatch(ac, @"üst", RegexOptions.IgnoreCase) ? true : Regex.IsMatch(ac, @"\balt", RegexOptions.IgnoreCase) ? false : J.Oku(o, "tur") == "filtre";
            if (Regex.IsMatch(ac, @"sağ kapa", RegexOptions.IgnoreCase) && cift) { o["kapak"] = "sağ"; Konum(o, Math.Min(sagOrta, sutunX - 40 - g / 2), ust ? 30 + y / 2 : H - 30 - y / 2); }
            else { o["kapak"] = solAd; Konum(o, cift ? solOrta : solX0 + 30 + g / 2, ust ? 30 + y / 2 : H - 30 - y / 2); }
        }
        // butonlar / lambalar: sağ kapakta orta yükseklikte yatay sıra (sığmazsa alt sıra)
        {
            double aralik = 45, x0 = sagX0 + 40, x1 = sagX1 - 40, y = Math.Max(H * 0.62, sutunY + 50), x = x0;
            foreach (var o in butonlar)
            {
                if (x > x1) { x = x0; y += 50; }
                Konum(o, x, y);
                x += aralik;
            }
            // ölçü aleti vb. büyük elemanlar butonların altında yan yana
            double bx = sagX0 + 40, by = Math.Min(H - 70, y + 80);
            foreach (var o in buyukler)
            {
                double g = Sayi(J.Oku(o, "gen"), 60);
                Konum(o, bx + g / 2, by);
                bx += g + 30;
            }
        }
        // uyarı etiketi (kapak ortası; fan vb. ile çakışırsa en yakın boş yükseklik) ve kilit
        double ex = cift ? solOrta : solX0 + 70;
        var mevcut = l.ToList();
        bool Carpar(double y) => mevcut.Any(o =>
        {
            double ox = Sayi(J.Oku(o, "x")), oy = Sayi(J.Oku(o, "y")), og = Sayi(J.Oku(o, "gen")), oh = Sayi(J.Oku(o, "yuk"));
            return Math.Abs(ox - ex) < (og + 60) / 2 + 10 && y + 26 > oy - oh / 2 - 10 && y - 26 < oy + oh / 2 + 45;   // altta BMK yazısı payı
        });
        double ey = H / 2;
        if (Carpar(ey))
            ey = Enumerable.Range(0, (int)(H / 10)).Select(i => 40 + i * 10.0).Where(v => v < H - 40 && !Carpar(v))
                .OrderBy(v => Math.Abs(v - H / 2)).DefaultIfEmpty(H / 2).First();
        Konum(Eleman("", "etiket", "Elektrik tehlike etiketi", 60, 52, "yapıştırma", false, solAd), ex, ey);
        Konum(Eleman("", "kilit", "Kapak kilidi (çeyrek dönüşlü)", 20, 20, "üretici", false, sagAd), cift ? W / 2 + 55 : W - 45, H / 2);
        return l;
    }

    // ---------------- dış kullanım ----------------
    public sealed class Sonuc
    {
        public JsonObject Pano = new();
        public JsonArray Plaka = new();
        public JsonArray Kapak = new();
        public List<string> Notlar = new();
        public bool OlcuOnerildi;
    }

    /// <summary>Projeden yerleşim: pano ölçüleri (boşsa önerilir), plakadaki cihazlar (ray, ölçü), kapak elemanları.</summary>
    public static Sonuc Olustur(JsonObject proje)
    {
        var c = new Cihazlar(proje);
        var pano = proje["pano"] is JsonObject pj ? (JsonObject)pj.DeepClone() : new JsonObject();
        PanoBilgisi(proje, pano, c);
        var s = new Sonuc { Pano = pano };
        var ogeler = PlakaOgeleri(proje, c);
        double kanal = KanalGenislik(Oku(pano, "kanal"));
        bool ust = Oku(pano, "kabloGirisi") != "alt";

        double W = Sayi(Oku(pano, "gen")), H = Sayi(Oku(pano, "yuk"));
        if (W <= 0 || H <= 0)
        {
            var secim = Standart[^1];
            foreach (var st in Standart)
            {
                double pg = Sayi(Oku(pano, "plakaGen"), st.G - 50), py = Sayi(Oku(pano, "plakaYuk"), st.Y - 70);
                if (Oku(pano, "plakaGen").Length > 0 && pg > st.G - 20) continue;
                var ry = Dagit(ogeler, pg, kanal, ust);
                if (Sigar(ry, py, kanal)) { secim = st; break; }
            }
            pano["gen"] = secim.G.ToString(CultureInfo.InvariantCulture);
            pano["yuk"] = secim.Y.ToString(CultureInfo.InvariantCulture);
            if (Oku(pano, "der").Length == 0) pano["der"] = secim.D.ToString(CultureInfo.InvariantCulture);
            if (Oku(pano, "ad").Length == 0) pano["ad"] = $"Pano {secim.G} × {secim.Y} × {secim.D} (öneri)";
            if (Oku(pano, "kapak").Length == 0) pano["kapak"] = secim.G >= 800 ? "cift" : "tek";
            s.OlcuOnerildi = true;
            s.Notlar.Add($"Pano ölçüsü cihazlara göre önerildi: {secim.G} G × {secim.Y} Y × {secim.D} D. Kendi panonuzu girin.");
            W = secim.G; H = secim.Y;
        }
        if (Oku(pano, "der").Length == 0) pano["der"] = W >= 800 ? "300" : "200";
        if (Oku(pano, "kapak").Length == 0) pano["kapak"] = W >= 800 ? "cift" : "tek";
        if (Oku(pano, "kapakMalzeme").Length == 0) pano["kapakMalzeme"] = "sac";
        if (Oku(pano, "plakaGen").Length == 0) pano["plakaGen"] = Yaz(W - 50);
        if (Oku(pano, "plakaYuk").Length == 0) pano["plakaYuk"] = Yaz(H - 70);
        double PG = Sayi(Oku(pano, "plakaGen")), PY = Sayi(Oku(pano, "plakaYuk"));

        var rayYuk = Dagit(ogeler, PG, kanal, ust);
        if (!Sigar(rayYuk, PY, kanal))
            s.Notlar.Add($"Cihazlar {rayYuk.Count} raya dağıldı ve plakaya sığmıyor: gereken yükseklik ≈ {Math.Ceiling(rayYuk.Sum() + 2 * Kenar + (rayYuk.Count + 1) * kanal)} mm, plaka {Yaz(PY)} mm. Daha büyük pano seçin ya da cihazları elle dağıtın.");
        foreach (var o in ogeler) s.Plaka.Add(o.Json());
        foreach (var o in KapakOgeleri(proje, c, W, H, Oku(pano, "kapak") != "tek")) s.Kapak.Add(o);
        int kt = ogeler.Count(o => o.Kontrol);
        if (kt > 0) s.Notlar.Add($"{kt} cihazın ölçüsü varsayılan değer: tabloda 'Ölçü doğrulanacak' işaretli, veri sayfasından kontrol edin.");
        return s;
    }

    /// <summary>
    /// Çizim için tamamlanmış proje kopyası. Pano ölçüleri boşsa doldurulur, tablolar boşsa projeden otomatik yerleşim yazılır.
    /// Notlar çıktı mesajlarına eklenir.
    /// </summary>
    public static JsonObject Tamamla(JsonObject proje, List<string>? notlar = null)
    {
        var kopya = (JsonObject)proje.DeepClone();
        var pano = kopya["pano"] as JsonObject;
        bool plakaBos = pano is null || Dizi(pano, "yerlesim").All(r => Oku(r, "bmk").Length == 0 && Oku(r, "tip").Length == 0 && Oku(r, "tur").Length == 0);
        bool kapakBos = pano is null || !Dizi(pano, "kapakElemanlari").Any();
        var s = Olustur(kopya);
        var yeni = s.Pano;
        if (plakaBos) { yeni["yerlesim"] = s.Plaka; yeni["otoYerlesim"] = true; }
        else OlculeriDoldur(yeni);
        if (kapakBos) yeni["kapakElemanlari"] = s.Kapak;
        kopya["pano"] = yeni;
        if (notlar != null)
        {
            if (plakaBos || kapakBos || s.OlcuOnerildi) notlar.AddRange(s.Notlar);
            if (!plakaBos) foreach (var e in Eksikler(proje)) notlar.Add("Pano yerleşiminde olmayan cihaz: " + e + " ('Pano yerleşimi' → 'Eksikleri ekle').");
        }
        return kopya;
    }

    /// <summary>Elle girilmiş satırlarda boş ölçüler (çizim kopyasında): katalog → bilinen ürünler → tür varsayılanı.</summary>
    static void OlculeriDoldur(JsonObject pano)
    {
        foreach (var r in Dizi(pano, "yerlesim"))
        {
            var tur = Oku(r, "tur");
            if (tur == "klemens" || (Oku(r, "gen").Length > 0 && Oku(r, "yuk").Length > 0)) continue;
            var o = new Oge { Tur = tur.Length > 0 ? tur : "diger", Marka = Oku(r, "marka"), Tip = Oku(r, "tip") };
            int kutup = Regex.Match(o.Tip, @"\b([1-4])\s*(?:P\b|kutup)", RegexOptions.IgnoreCase) is { Success: true } km ? int.Parse(km.Groups[1].Value) : 1;
            OlcuVer(o, kutup);
            if (Oku(r, "gen").Length == 0) r["gen"] = Yaz(o.G);
            if (Oku(r, "yuk").Length == 0) r["yuk"] = Yaz(o.Y);
            if (Oku(r, "der").Length == 0 && o.D > 0) r["der"] = Yaz(o.D);
            if (Oku(r, "marka").Length == 0 && o.Marka.Length > 0) r["marka"] = o.Marka;
            if (o.Kontrol) r["kontrol"] = true;
        }
    }

    /// <summary>Projede olup yerleşim tablolarında bulunmayan cihazlar (BMK).</summary>
    public static List<string> Eksikler(JsonObject proje)
    {
        var pano = proje["pano"] as JsonObject;
        var var_ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in Dizi(pano, "yerlesim").Concat(Dizi(pano, "kapakElemanlari"))) foreach (var a in Adlar(Oku(r, "bmk"))) var_.Add(a);
        var s = Olustur(proje);
        return s.Plaka.OfType<JsonObject>().Concat(s.Kapak.OfType<JsonObject>())
            .Select(r => Oku(r, "bmk")).Where(b => b.Length > 0 && !Adlar(b).Any(var_.Contains)).Distinct().ToList();
    }

    /// <summary>Eksik cihazları tablolara ekler: aynı türdeki cihazın rayına (yoksa son raya). Döner: eklenen BMK'lar.</summary>
    public static List<string> EksikleriEkle(JsonObject proje)
    {
        var eksik = new HashSet<string>(Eksikler(proje), StringComparer.OrdinalIgnoreCase);
        if (eksik.Count == 0) return new();
        var pano = J.Nesne(proje, "pano");
        var plaka = J.Dizi(pano, "yerlesim");
        var kapak = J.Dizi(pano, "kapakElemanlari");
        var s = Olustur(proje);
        int sonRay = plaka.OfType<JsonObject>().Select(r => (int)Sayi(Oku(r, "ray"), 1)).DefaultIfEmpty(1).Max();
        var eklenen = new List<string>();
        foreach (var r in s.Plaka.OfType<JsonObject>())
        {
            if (!eksik.Contains(Oku(r, "bmk"))) continue;
            var ayni = plaka.OfType<JsonObject>().LastOrDefault(x => Oku(x, "tur") == Oku(r, "tur"));
            int ray = ayni != null ? (int)Sayi(Oku(ayni, "ray"), sonRay) : sonRay;
            var y = (JsonObject)r.DeepClone();
            y["ray"] = ray.ToString(CultureInfo.InvariantCulture);
            y["sag"] = false;
            y["bosluk"] = "";
            // aynı türün son satırından sonra, yoksa sona
            int i = ayni != null ? plaka.IndexOf(ayni) + 1 : plaka.Count;
            plaka.Insert(i, y);
            eklenen.Add(Oku(r, "bmk"));
        }
        foreach (var r in s.Kapak.OfType<JsonObject>())
        {
            if (!eksik.Contains(Oku(r, "bmk"))) continue;
            var y = (JsonObject)r.DeepClone();
            y["kontrol"] = true;
            y["not"] = "konumu kontrol edin";
            kapak.Add(y);
            eklenen.Add(Oku(r, "bmk"));
        }
        return eklenen;
    }

    /// <summary>"Projeden yerleştir": pano ölçüleri (boş olanlar) ve iki tablo projeden yeniden yazılır.</summary>
    public static Sonuc Yerlestir(JsonObject proje)
    {
        var s = Olustur(proje);
        var pano = J.Nesne(proje, "pano");
        foreach (var (k, v) in s.Pano) if (k is not ("yerlesim" or "kapakElemanlari" or "notlar" or "otoYerlesim")) pano[k] = v?.DeepClone();
        pano["yerlesim"] = s.Plaka;
        pano["kapakElemanlari"] = s.Kapak;
        pano.Remove("otoYerlesim");
        if (pano["ciz"] is null) pano["ciz"] = true;
        return s;
    }

    /// <summary>Görsel ve kapak resimlerinin pencere ölçüsü (piksel): sahnenin en-boy oranına göre.</summary>
    public static (int G, int Y) GorselPiksel(JsonObject tamamlanmis, bool kapak)
    {
        var pano = tamamlanmis["pano"] as JsonObject;
        double W = Sayi(Oku(pano, "gen"), 800), H = Sayi(Oku(pano, "yuk"), 600);
        double PG = Sayi(Oku(pano, "plakaGen"), W - 50), PY = Sayi(Oku(pano, "plakaYuk"), H - 70);
        double oran = kapak ? (W + 80) / (H + 80) : (PG + 280) / (PY + 280);
        int g = kapak ? 2640 : 3090;
        return (g, (int)Math.Round(g / oran));
    }
}
