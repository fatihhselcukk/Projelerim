using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace ElektrikProjeOlusturucu;

/// <summary>Veri sayfasından / kılavuzdan okunan ürün bilgisi (kullanıcı onaylamadan kataloğa yazılmaz).</summary>
public sealed class BelgeBilgisi
{
    public string Kategori = "", Deger = "", Kutup = "", Marka = "", Ad = "";
    /// <summary>Sipariş numarasıyla (ör. SICK 1085344) okununca belgenin sipariş tablosundaki tip kodu (RLY3-OSSD200); yoksa "".</summary>
    public string Kod = "", SiparisNo = "";
    public List<(string Ad, string Deger)> Teknik { get; } = new();
    public List<(string Uc, string Aciklama)> Uclar { get; } = new();
    /// <summary>Konnektör pinleri (ör. servo CN1): pin, ad, aciklama.</summary>
    public List<(string Pin, string Ad, string Aciklama)> Pinler { get; } = new();
    public int SayfaSayisi;
    public string Metin = "";
}

/// <summary>
/// Ürün belgesi okuma — tamamen yerel: PDF metni PdfPig ile çıkarılır, bilgiler kurallarla bulunur.
/// İnternete yalnız belge indirmek için çıkılır (hiçbir yapay zekâ / dış servis kullanılmaz).
/// </summary>
public static class BelgeOkuyucu
{
    public static string BelgeKlasoru => Path.Combine(AppContext.BaseDirectory, "belgeler");

    // ---------------- metin ----------------
    public static string MetinOku(string dosya, out int sayfa, int azamiSayfa = 400)
    {
        sayfa = 0;
        var uzanti = Path.GetExtension(dosya).ToLowerInvariant();
        var bas = new byte[5];
        using (var fs = File.OpenRead(dosya)) fs.ReadExactly(bas, 0, Math.Min(5, (int)fs.Length));
        if (Encoding.ASCII.GetString(bas) == "%PDF-")
        {
            var sb = new StringBuilder();
            using var doc = PdfDocument.Open(dosya);
            foreach (var p in doc.GetPages())
            {
                if (++sayfa > azamiSayfa) break;
                string t;
                try { t = ContentOrderTextExtractor.GetText(p); }
                catch { t = string.Join(" ", p.GetWords().Select(w => w.Text)); }
                sb.Append("\n\f[sayfa ").Append(sayfa).Append("]\n").Append(t);
            }
            return sb.ToString();
        }
        var ham = File.ReadAllText(dosya, Encoding.UTF8);
        return uzanti is ".htm" or ".html" || ham.Contains("<html", StringComparison.OrdinalIgnoreCase) ? HtmlMetni(ham) : ham;
    }

    /// <summary>
    /// Belge metninde ürün bilgisi var mı. İçeriği tarayıcıda JavaScript ile dolan sitelerden (ör. sick.com) program indirince
    /// yalnız sayfa başlığı gelir ("SICK | Sensor Intelligence"); bu ürün adı / kategori diye okunmamalı.
    /// </summary>
    public static bool IcerikVar(string metin) => Regex.Replace(Regex.Replace(metin, @"\f\[sayfa \d+\]", " "), @"\s+", " ").Trim().Length >= 200;

    public static string HtmlMetni(string html)
    {
        var s = Regex.Replace(html, @"<(script|style|noscript)[^>]*>.*?</\1>", " ", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"<(br|/p|/div|/tr|/li|/h\d|/td|/th)[^>]*>", "\n", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"<[^>]+>", " ");
        s = WebUtility.HtmlDecode(s);
        s = Regex.Replace(s, @"[ \t ]+", " ");
        return Regex.Replace(s, @"\n\s*\n+", "\n");
    }

    // ---------------- çözümleme ----------------
    const RegexOptions RO = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    static Regex R(string p) => new(p, RO);
    const string Sayi = @"\d+(?:[.,]\d+)?";

    // Ad ile sayı arasında ≤ ≥ &lt; &gt; varsa sınır değerdir, anma değeri değil: "Output current (PNP) ≤ 120 mA", "Output voltage HIGH ≥ Vs – 3 V".
    static readonly Regex Akim = R(@"(?:rated (?:operational |uninterrupted |thermal )?current|nominal current|rated current\s*I[nu]?|bemessungs(?:betriebs)?strom|nennstrom|anma ak[ıi]m[ıi]|output current)[^\d\n≤≥<>]{0,40}?(" + Sayi + @")\s*(m?A)\b");
    // Röle / güvenlik rölesi kontak akımı; aralıkta üst değer: "Switching current 10 mA ... 6 A" → 6 A
    static readonly Regex KontakAkimi = R(@"(?:switching current|contact current|rated contact current|max(?:imum)? switching current|schaltstrom|kontak ak[ıi]m[ıi])[^\d\n≤≥<>]{0,30}?(?:" + Sayi + @"\s*m?A\s*(?:\.\.\.|…|–|-|to|bis)\s*)?(" + Sayi + @")\s*(m?A)\b");
    // Ölçü: "Dimensions (W x H x D) 18 mm x 124.6 mm x 85.5 mm"; harf sırası verilmişse ona göre
    static readonly Regex Olcu = R(@"(?:dimensions?|abmessungen|ma(?:ß|ss)e|boyutlar|ölçüler)\s*(\((?:[WHDBTL]\s*[x×]\s*){2}[WHDBTL]\))?[^\d\n]{0,15}?(" + Sayi + @")\s*(?:mm)?\s*[x×]\s*(" + Sayi + @")\s*(?:mm)?\s*[x×]\s*(" + Sayi + @")\s*mm\b");
    // Güvenlik rölesinin güvenli kontakları: "2 enabling current paths (safe)", "3 safety contacts"
    static readonly Regex GuvenliKontak = R(@"\b(\d)\s*(?:x\s*)?(?:enabling current paths?|enabling paths?|safety contacts?|safe(?:ty)? N/?O contacts?|sicherheitskontakte|freigabestrompfade?|güvenlik kontak)");
    static readonly Regex Karakteristik = R(@"(?:tripping characteristic|trip(?:ping)? curve|characteristic|auslösecharakteristik|açma karakteristi[ğg]i|karakteristik)\W{0,25}\b([BCDKZ])\b");
    static readonly Regex Karakteristik2 = R(@"\b([BCDKZ])\s?-?\s?(?:characteristic|curve|karakteristik)");
    static readonly Regex Kutup = R(@"(?:number of poles|no\. of poles|poles|polzahl|kutup say[ıi]s[ıi])\D{0,25}?\b([1-4])\b");
    static readonly Regex Kutup2 = R(@"\b([1-4])\s?-?\s?(?:pole|polig|kutuplu)\b|\b([1-4])P(\+N)?\b");
    static readonly Regex Besleme = R(@"(?:rated control supply voltage|control supply voltage|coil voltage|rated coil voltage|supply voltage|operating voltage|input voltage|rated voltage|steuerspeisespannung|spulenspannung|betriebsspannung|besleme gerilimi|bobin gerilimi|çalışma gerilimi)[^\d\n]{0,60}?(" + Sayi + @"(?:\s*(?:\.\.\.|…|-|/)\s*" + Sayi + @")?)\s*V\s*(AC|DC|AC/DC)?");
    static readonly Regex CikisGerilim = R(@"(?:output voltage|dc voltage|rated output voltage|ausgangsspannung|çıkış gerilimi)[^\d\n≤≥<>]{0,30}?(" + Sayi + @")\s*V\b");
    static readonly Regex Guc = R(@"(?:rated (?:output )?power|output power|motor power|power rating|rated motor output|bemessungsleistung|leistung|nominal güç|g[üu]ç)[^\d\n]{0,40}?(" + Sayi + @")\s*(kW|W)\b");
    static readonly Regex AyarAraligi = R(@"(?:setting range|adjustable range|current setting|adjustment range|einstellbereich|ayar aral[ıi][ğg][ıi])[^\d\n]{0,50}?(" + Sayi + @")\s*(?:\.\.\.|…|-|to|bis)\s*(" + Sayi + @")\s*A\b");
    static readonly Regex Kesme = R(@"(?:breaking capacity|short-circuit breaking|I\s?cu|I\s?cn|schaltvermögen|kesme kapasitesi)[^\d\n]{0,30}?(" + Sayi + @")\s*kA\b");
    static readonly Regex KacakAkim = R(@"(?:rated residual (?:operating )?current|residual current|I\s?Δ\s?n|fehlerstrom|kaçak ak[ıi]m)[^\d\n]{0,30}?(\d+)\s*mA\b");
    static readonly Regex Kontak = R(@"\b(\d)\s*(?:x\s*)?(NO|N/O|NC|N/C|CO|C/O|normally open|normally closed|change-?over|make|break)\b");
    static readonly Regex Ip = R(@"\bIP\s?(\d{2})\b");

    // Kategori anahtar sözcükleri (başlık bölgesinde 3 kat sayılır).
    static readonly (string Kategori, Regex Re)[] Kategoriler =
    {
        ("motor koruma", R(@"motor protection|motor starter protector|motorschutz|motor koruma")),
        ("kaçak akım", R(@"residual current|RCCB|RCBO|fehlerstrom|kaçak ak[ıi]m")),
        ("sigorta", R(@"miniature circuit breaker|\bMCB\b|leitungsschutz|otomatik sigorta|circuit breaker")),
        ("güvenlik rölesi", R(@"safety relay|sicherheitsschaltger|safety module|güvenlik rölesi|PNOZ")),
        ("kontaktör", R(@"\bcontactor|schütz|kontaktör")),
        ("ana şalter", R(@"switch disconnector|main switch|load break switch|lasttrennschalter|ana şalter")),
        ("güç kaynağı", R(@"power supply|switching power|stromversorgung|netzteil|güç kaynağı")),
        ("servo sürücü", R(@"servo drive|servo amplifier|servo sürücü|servoverstärker")),
        ("servo motor", R(@"servo motor|servomotor")),
        ("invertör", R(@"frequency inverter|frequency converter|variable frequency drive|\bAC drive|frequenzumrichter|invert[eö]r|sürücü")),
        ("PLC", R(@"programmable (?:logic )?controller|\bPLC\b|\bCPU\b")),
        ("PLC modülü", R(@"\bI/O module|expansion module|digital input module|digital output module|analog (?:input|output) module")),
        ("operatör paneli", R(@"\bHMI\b|touch panel|operator panel|operatör paneli")),
        ("röle", R(@"\brelay\b|\brelais\b|röle")),
        ("ethernet switch", R(@"ethernet switch|unmanaged switch|managed switch")),
        ("bariyer", R(@"light curtain|lichtvorhang|safety light|ışık perde")),
        ("kapı switchi", R(@"safety switch|interlock|door switch|sicherheitsschalter")),
        ("acil stop", R(@"emergency stop|e-stop|not-halt|acil stop")),
        ("buton", R(@"push ?button|drucktaster|buton")),
        ("lamba", R(@"pilot light|indicator light|signal lamp|meldeleuchte")),
        ("sensör", R(@"proximity sensor|inductive sensor|photoelectric|sensor|näherungsschalter")),
        ("klemens", R(@"terminal block|reihenklemme|klemens")),
        ("konnektör", R(@"connector|steckverbinder|konnektör")),
        ("fan", R(@"\bfan\b|filter fan|lüfter")),
        ("valf", R(@"solenoid valve|valve|ventil|valf")),
        ("trafo", R(@"transformer|transformator|trafo")),
        ("EMI filtre", R(@"EMI filter|EMC filter|line filter|netzfilter")),
    };

    /// <summary>Belge metninden ürün bilgisini çıkarır. kod / marka / kategori biliniyorsa yol gösterir.</summary>
    public static BelgeBilgisi Coz(string metin, string kod, string marka = "", string kategori = "")
    {
        var b = new BelgeBilgisi { Metin = metin, Marka = marka.Trim() };
        b.SayfaSayisi = Regex.Matches(metin, @"\f\[sayfa \d+\]").Count;
        var duz = Regex.Replace(metin, @"[ \t ]+", " ");
        var bas = duz.Length > 4000 ? duz[..4000] : duz;

        // Sipariş numarasıyla arandıysa (SICK 1085344) sipariş tablosundaki tip kodu (RLY3-OSSD200) ürün kodu olur.
        if (TipKodu(duz, kod) is { } tip) { b.Kod = tip; b.SiparisNo = kod.Trim(); kod = tip; }

        // Ürün adı: kodun geçtiği satırın devamı ya da sonraki anlamlı satır; yoksa ilk anlamlı satır.
        b.Ad = AdBul(duz, kod);

        // Kategori: önce katalog sınıflandırıcısı (ürün adı + kod), sonra belgedeki anahtar sözcükler
        var tahmin = KatalogAktarici.Siniflandir("", marka, (b.Ad + " " + kod).Trim());
        b.Kategori = kategori;
        if (b.Kategori.Length == 0 && tahmin != null) b.Kategori = tahmin.Kategori;
        if (b.Marka.Length == 0 && tahmin is { Marka.Length: > 0 }) b.Marka = tahmin.Marka;
        if (b.Kategori.Length == 0)
        {
            var en = Kategoriler.Select(k => (k.Kategori, Puan: k.Re.Matches(bas).Count * 3 + Math.Min(k.Re.Matches(duz).Count, 30)))
                .Where(x => x.Puan > 0).OrderByDescending(x => x.Puan).FirstOrDefault();
            if (en.Kategori != null) b.Kategori = en.Kategori;
        }
        if (b.Marka.Length == 0) b.Marka = KatalogAktarici.MarkaTahmin(kod, b.Ad + " " + bas);

        // Teknik bilgiler (ilk bulunan; tablo başlığı ile değeri aynı satırda olan veri sayfası düzenine göre)
        string? Ilk(Regex re, Func<Match, string> f) { var m = re.Match(duz); return m.Success ? f(m) : null; }
        void Ekle(string ad, string? deger) { if (!string.IsNullOrWhiteSpace(deger) && !b.Teknik.Any(t => t.Ad == ad)) b.Teknik.Add((ad, deger.Trim())); }

        // Seri veri sayfası (bir tabloda birden çok model): kodun sütunundaki değerler genel aramadan önce gelir.
        var seri = SeriSutunu(duz, kod);
        var akim = seri.GetValueOrDefault("A") ?? Ilk(Akim, m => Sayiyaz(m.Groups[1].Value) + " " + m.Groups[2].Value);
        var kar = Ilk(Karakteristik, m => m.Groups[1].Value.ToUpperInvariant()) ?? Ilk(Karakteristik2, m => m.Groups[1].Value.ToUpperInvariant());
        var kutup = Ilk(Kutup, m => m.Groups[1].Value) ?? Ilk(Kutup2, m => (m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value) + (m.Groups[3].Success ? "+N" : ""));
        var besleme = Ilk(Besleme, m => Sayiyaz(m.Groups[1].Value.Replace(" ", "")) + " V" + (m.Groups[2].Success ? m.Groups[2].Value.ToUpperInvariant() : ""));
        var cikis = seri.GetValueOrDefault("V") ?? Ilk(CikisGerilim, m => Sayiyaz(m.Groups[1].Value) + " V");
        var guc = seri.GetValueOrDefault("W") ?? Ilk(Guc, m => Sayiyaz(m.Groups[1].Value) + " " + (m.Groups[2].Value.Equals("kw", StringComparison.OrdinalIgnoreCase) ? "kW" : "W"));
        var ayar = Ilk(AyarAraligi, m => Sayiyaz(m.Groups[1].Value) + "…" + Sayiyaz(m.Groups[2].Value) + " A");
        var kesme = Ilk(Kesme, m => Sayiyaz(m.Groups[1].Value) + " kA");
        var kacak = Ilk(KacakAkim, m => m.Groups[1].Value + " mA");
        var ip = Ilk(Ip, m => "IP" + m.Groups[1].Value);
        var kontaklar = string.Join(" + ", Kontak.Matches(bas).Select(m => m.Groups[1].Value + " " + KontakAdi(m.Groups[2].Value)).Distinct().Take(3));
        var guvenliKontak = Ilk(GuvenliKontak, m => m.Groups[1].Value + " NO (güvenlik)");
        if (guvenliKontak != null && !kontaklar.Contains("NO")) kontaklar = kontaklar.Length > 0 ? guvenliKontak + " + " + kontaklar : guvenliKontak;
        var kontakAkim = Ilk(KontakAkimi, m => Sayiyaz(m.Groups[1].Value) + " " + m.Groups[2].Value);
        var olcu = Ilk(Olcu, OlcuYaz);
        bool roleTuru = b.Kategori is "güvenlik rölesi" or "röle" or "kontaktör";
        // Karakteristik (B / C / D) yalnız sigorta ve kaçak akımda anlamlı: güvenlik rölesi kılavuzundaki "B" gibi harfler alınmaz.
        if (b.Kategori.Length > 0 && b.Kategori is not ("sigorta" or "kaçak akım" or "motor koruma")) kar = null;
        // Çıkış gerilimi güç kaynağı / trafo / sürücü bilgisidir; röledeki diyagnostik çıkış seviyesi değil.
        if (roleTuru) cikis = null;

        Ekle("Anma akımı", akim);
        if (roleTuru) Ekle("Kontak akımı", kontakAkim);
        Ekle("Karakteristik", kar);
        Ekle("Kutup sayısı", kutup);
        Ekle("Besleme / bobin gerilimi", besleme);
        Ekle("Çıkış gerilimi", cikis);
        Ekle("Güç", guc);
        Ekle("Ayar aralığı", ayar);
        Ekle("Kesme kapasitesi", kesme);
        Ekle("Kaçak akım", kacak);
        Ekle("Kontaklar", kontaklar);
        Ekle("Koruma sınıfı", ip);
        Ekle("Ölçü (G×Y×D)", olcu);
        if (b.SiparisNo.Length > 0) Ekle("Sipariş no", b.SiparisNo);

        // Katalogdaki "değer" sütunu kategoriye göre
        b.Deger = b.Kategori switch
        {
            "sigorta" => kar != null && akim != null ? kar + Regex.Replace(akim, @"\s*A$", "") : akim ?? "",
            "kaçak akım" => string.Join(" ", new[] { akim, kacak }.Where(x => x != null)),
            "motor koruma" => ayar ?? akim ?? "",
            "kontaktör" => guc ?? akim ?? "",
            "güç kaynağı" => string.Join(" ", new[] { cikis, akim }.Where(x => x != null)) is { Length: > 0 } g ? g : guc ?? "",
            "servo sürücü" or "servo motor" or "invertör" or "fan" => guc ?? akim ?? "",
            // güvenlik rölesinde katalogdaki değer modeldir (PNOZ X2.8P, CS AR-05V024, RLY3-OSSD200)
            "güvenlik rölesi" => KodBenzeri.IsMatch(kod.Trim().Replace(" ", "")) ? kod.Trim() : besleme ?? "",
            "röle" or "lamba" or "valf" => besleme ?? "",
            "ana şalter" => akim ?? "",
            _ => akim ?? guc ?? ""
        };
        if (kutup != null && b.Kategori is "sigorta" or "kaçak akım" or "ana şalter" or "motor koruma") b.Kutup = kutup;
        // Koddan çözülen değer belgedeki ilk eşleşmeden güvenilirdir (seri veri sayfaları birçok modeli birlikte anlatır):
        // ör. Siemens 3RV2011-1JA10 → 7…10 A, Finder 38.51.7.024.0050 → 24 V AC/DC.
        if (tahmin != null && tahmin.Kategori == b.Kategori)
        {
            if (tahmin.Deger.Length > 0 && seri.Count == 0) b.Deger = tahmin.Deger;
            if (tahmin.Kutup.Length > 0) b.Kutup = tahmin.Kutup;
        }

        UclariBul(duz, b);
        if (b.Kategori is "servo sürücü" or "invertör" or "konnektör" or "PLC modülü") PinleriBul(metin, b);
        return b;
    }

    static string Sayiyaz(string s) => s.Replace('.', ',');

    // Sipariş tablosu satırı "RLY3-OSSD200 1085344": kod yalnız rakamsa (sipariş no) yanındaki harf + rakamlı kod tip kodudur.
    static readonly Regex KodBenzeri = new(@"^(?=[^\s]*[A-Za-z])(?=[^\s]*\d)[A-Za-z0-9][A-Za-z0-9\-./]{3,}$", RegexOptions.CultureInvariant);

    static string? TipKodu(string duz, string kod)
    {
        var k = kod.Trim();
        if (!Regex.IsMatch(k, @"^\d{5,10}$")) return null;
        foreach (var satir in duz.Split('\n'))
        {
            var t = satir.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (t.Length != 2 || !t.Contains(k)) continue;
            var diger = t[0] == k ? t[1] : t[0];
            if (KodBenzeri.IsMatch(diger) && !Regex.IsMatch(diger, @"^(www\.|http)", RO)) return diger;
        }
        return null;
    }

    // "(W x H x D) 18 x 124.6 x 85.5" → "18 × 124,6 × 85,5" (genişlik × yükseklik × derinlik; harf sırası verilmişse ona göre dizilir)
    static string OlcuYaz(Match m)
    {
        var v = new[] { m.Groups[2].Value, m.Groups[3].Value, m.Groups[4].Value }.Select(Sayiyaz).ToArray();
        var harf = Regex.Matches(m.Groups[1].Value.ToUpperInvariant(), "[WHDBTL]").Select(x => x.Value).ToArray();
        if (harf.Length == 3)
        {
            int Sira(params string[] h) => Array.FindIndex(harf, x => h.Contains(x));
            int g = Sira("W", "B"), y = Sira("H"), d = Sira("D", "T", "L");
            if (g >= 0 && y >= 0 && d >= 0 && new[] { g, y, d }.Distinct().Count() == 3) v = new[] { v[g], v[y], v[d] };
        }
        return string.Join(" × ", v);
    }

    // Seri tablosu: "HDR-30-5 HDR-30-12 HDR-30-15 HDR-30-24 MODEL" satırında kodun sırası bulunur; ardından gelen ve aynı sayıda
    // değer taşıyan "5V 12V 15V 24V", "3A 2A 2A 1.5A", "15W 24W 30W 36W" satırlarından o sıradaki değer alınır.
    static readonly Regex BirimDeger = new(@"^[±]?(\d+(?:[.,]\d+)?)(V|A|W|kW)$", RegexOptions.CultureInvariant);

    static Dictionary<string, string> SeriSutunu(string duz, string kod)
    {
        var sonuc = new Dictionary<string, string>();
        var k = kod.Trim().ToUpperInvariant();
        int tire = k.LastIndexOf('-');
        if (tire < 2) return sonuc;
        var seriRe = new Regex(Regex.Escape(k[..(tire + 1)]) + @"[A-Z0-9]+?(?=[^A-Z0-9]|MODEL|$)", RegexOptions.CultureInvariant);
        var satirlar = duz.Split('\n');
        for (int i = 0; i < satirlar.Length; i++)
        {
            var s = satirlar[i].ToUpperInvariant();
            if (!s.Contains(k)) continue;
            var kodlar = seriRe.Matches(s).Select(m => m.Value).ToList();
            int sira = kodlar.IndexOf(k);
            if (sira < 0) continue;
            int n = kodlar.Count;
            for (int j = i + 1; j < Math.Min(satirlar.Length, i + 150) && sonuc.Count < 3; j++)
            {
                var t = satirlar[j].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (t.Length != n) continue;
                var eslesme = t.Select(x => BirimDeger.Match(x)).ToArray();
                if (!eslesme.All(m => m.Success)) continue;
                var birim = eslesme[0].Groups[2].Value;
                if (!eslesme.All(m => m.Groups[2].Value == birim)) continue;
                var anahtar = birim == "kW" ? "W" : birim;
                sonuc.TryAdd(anahtar, Sayiyaz(eslesme[sira].Groups[1].Value) + " " + birim);
            }
            if (sonuc.Count > 0) break;
        }
        return sonuc;
    }

    static string KontakAdi(string s) => s.ToUpperInvariant().Replace("/", "") switch
    {
        "NO" or "NORMALLY OPEN" or "MAKE" => "NO",
        "NC" or "NORMALLY CLOSED" or "BREAK" => "NC",
        _ => "CO"
    };

    static string AdBul(string duz, string kod)
    {
        var satirlar = duz.Split('\n').Select(s => s.Trim()).Where(s => s.Length > 0 && !s.StartsWith("\f") && !s.StartsWith("[sayfa")).ToList();
        // Anlamlı ad: rakamsız en az 'kelime' sözcük (kod listesi / tablo başlığı / dosya adı satırı değil)
        bool Anlamli(string s, int kelime) => s.Length is >= 12 and <= 160
            && Regex.Matches(s, @"(?<![\w\-])[A-Za-zÇĞİÖŞÜçğıöşü]{3,}(?![\w\-])").Count >= kelime
            && !Regex.IsMatch(s, @"^(page|seite|sayfa|data ?sheet|datenblatt|file name|www\.|http|copyright|©|subject to|\d+\s*/\s*\d+$)", RO)
            // adres içeren satır ("Further device versions … at www.sick.com/ReLy"), web sayfası başlığı ("SICK | Sensor Intelligence"), kalıp yazılar ad değildir
            && !Regex.IsMatch(s, @"www\.|https?://|\.(?:com|de|net|org)\b|\s\|\s|illustration may differ|subject to change|ordering information|further (?:device|information)", RO);
        string Cikar(string s, string parca) => SatirAdi(Regex.Replace(s, Regex.Escape(parca) + @"\w*", "", RO).Replace("  ", " ").Trim(' ', '-', ':', '|', ','));
        if (kod.Length > 2)
        {
            var nk = Norm(kod);
            // 1) kodun geçtiği satırın kalanı ya da hemen altındaki açıklama
            for (int i = 0; i < Math.Min(satirlar.Count, 400); i++)
            {
                if (!Norm(satirlar[i]).Contains(nk)) continue;
                var kalan = Cikar(satirlar[i], kod);
                if (Anlamli(kalan, 2)) return Kisalt(kalan);
                for (int j = i + 1; j < Math.Min(satirlar.Count, i + 3); j++)
                    if (Anlamli(satirlar[j], 3)) return Kisalt(SatirAdi(satirlar[j]));
            }
            // 2) seri adının geçtiği satır (ör. "30W Ultra Slim Step Shape DIN Rail HDR-30 series")
            int tire = kod.LastIndexOf('-');
            if (tire > 2)
            {
                var seri = kod[..tire];
                foreach (var s in satirlar.Take(200))
                    if (s.Contains(seri, StringComparison.OrdinalIgnoreCase) && Cikar(s, seri) is var k2 && Anlamli(k2, 3)) return Kisalt(k2);
            }
        }
        return Kisalt(SatirAdi(satirlar.Take(60).FirstOrDefault(s => Anlamli(s, 3)) ?? ""));
    }

    // Tamamı büyük harf başlık ("SAFETY RELAYS") → "Safety relays"; rakamlı kodlar olduğu gibi kalır.
    static string SatirAdi(string s)
    {
        if (s.Any(char.IsLower) || s.Count(char.IsLetter) < 4) return s;
        var en = CultureInfo.InvariantCulture.TextInfo;
        var k = string.Join(" ", s.Split(' ').Select(w => w.Any(char.IsDigit) ? w : en.ToLower(w)));
        return k.Length > 0 ? char.ToUpperInvariant(k[0]) + k[1..] : k;
    }

    static string Norm(string s) => Regex.Replace(s.ToUpperInvariant(), @"[\s\-./]", "");
    static string Kisalt(string s) => s.Length > 120 ? s[..117].TrimEnd() + "…" : s;

    // Bağlantı ucu adları: IEC 60947 / EN 50005 tanımları (A1/A2 bobin, 13-14 NO, 21-22 NC, 1/L1-2/T1 ana kontak, S11… güvenlik girişi …).
    static readonly (Regex Re, string Aciklama)[] UcKurallari =
    {
        (R(@"\bA1\b"), "Bobin / besleme +"), (R(@"\bA2\b"), "Bobin / besleme −"), (R(@"\bA3\b"), "Besleme (ek)"),
        (R(@"\bB1\b"), "Besleme / giriş B1"), (R(@"\bB2\b"), "Besleme / giriş B2"),
        (R(@"\b1/L1\b"), "Ana kontak giriş L1"), (R(@"\b3/L2\b"), "Ana kontak giriş L2"), (R(@"\b5/L3\b"), "Ana kontak giriş L3"),
        (R(@"\b2/T1\b"), "Ana kontak çıkış T1"), (R(@"\b4/T2\b"), "Ana kontak çıkış T2"), (R(@"\b6/T3\b"), "Ana kontak çıkış T3"),
        (R(@"\bS1[1-4]\b"), "Güvenlik girişi kanal 1"), (R(@"\bS2[1-4]\b"), "Güvenlik girişi kanal 2"), (R(@"\bS3[1-4]\b"), "Start / reset devresi"),
        (R(@"\bS[4-5][1-4]\b"), "Giriş / reset"), (R(@"\bY[1-9]\d?\b"), "Geri besleme / kontrol"),
        (R(@"\bL\+"), "DC besleme +"), (R(@"\bL-(?!\w)"), "DC besleme −"), (R(@"\+V\b|\bV\+"), "DC çıkış +"), (R(@"-V\b|\bV-(?!\w)"), "DC çıkış −"),
        (R(@"\bDC ?OK\b"), "DC OK çıkışı"), (R(@"\bOSSD ?1\b"), "Güvenlik çıkışı OSSD1"), (R(@"\bOSSD ?2\b"), "Güvenlik çıkışı OSSD2"),
    };
    static readonly Regex KontakCifti = R(@"\b([1-9])([1-4])\s?[-/–]\s?\1([1-4])(?:\s?[-/–]\s?\1([1-4]))?\b");

    // Bağlantı şemasındaki uç etiketi satırları ("A1 S1", "Y1 I1 23 13", "Y2 I2 24 14A2"): satırdaki her parça uç adı.
    // K1 / F1 / Q1 gibi dış cihaz BMK'ları uç sayılmaz; kontak numaraları (13, 14 …) çift olarak (13-14) alınır.
    static readonly Regex UcEtiketi = new(@"^(?:A[1-3]|B[12]|S\d{1,2}|Y\d{1,2}|I\d{1,2}|R\d|X\d{1,2}|T\d{1,2}|[1-9][1-8])$", RegexOptions.CultureInvariant);
    static readonly Regex HarfliUc = new(@"^[A-Z]", RegexOptions.CultureInvariant);

    static List<string> SemaUclari(string duz)
    {
        var satirlar = duz.Split('\n')
            .Select(s => Regex.Replace(s.Trim(), @"(?<=\b\d{2})(?=[A-Z]\d{1,2}\b)", " ")   // "14A2" → "14 A2"
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToList();
        bool Etiket(string[] t) => t.Length > 0 && t.All(x => UcEtiketi.IsMatch(x)) && t.Any(x => HarfliUc.IsMatch(x));
        var cok = satirlar.Select(t => t.Length >= 2 && Etiket(t)).ToArray();
        var sayfaBasi = satirlar.Select(t => t.Length > 0 && t[0].StartsWith("[sayfa")).ToArray();
        // Tek uçlu satır (ör. SICK RLY3-EMSS1'de ayrı satıra düşen "X1", "X2") aynı sayfada en çok 8 satır ötede
        // çok uçlu bir etiket satırı varsa aynı bağlantı şemasındandır.
        bool Yakin(int i)
        {
            for (int j = i - 1; j >= Math.Max(0, i - 8) && !sayfaBasi[j + 1]; j--) if (cok[j]) return true;
            for (int j = i + 1; j <= Math.Min(cok.Length - 1, i + 8) && !sayfaBasi[j]; j++) if (cok[j]) return true;
            return false;
        }
        var uclar = new List<string>();
        for (int i = 0; i < satirlar.Count; i++)
        {
            var t = satirlar[i];
            bool al = cok[i] || (t.Length == 1 && Etiket(t) && Yakin(i));
            if (al) foreach (var u in t) if (!uclar.Contains(u)) uclar.Add(u);
        }
        // S11 / S12 … uçları olan cihazda (Pilz PNOZ) tek haneli S1, S2 şemadaki dış butonlardır (acil stop, reset), uç değildir.
        if (Regex.IsMatch(duz, @"\bS[1-5][1-4]\b")) uclar.RemoveAll(u => Regex.IsMatch(u, @"^S\d$"));
        return uclar;
    }

    // Uç açıklaması: önce IEC / EN 50005 kuralı, yoksa belgedeki işlev yazısına göre (İngilizce, Almanca, Türkçe veri sayfası).
    // SICK ReLy (RLY3-…): S1 = reset / EDM girişi (manuel resette buton S1 ile +24 V arasında), R1 ve X1/X2 = test darbe çıkışı
    // (otomatik reset: R1-S1 köprü; EMSS1 acil stop: X1 → NC → I1, X2 → NC → I2) — veri sayfası bağlantı şemaları, montaj kılavuzu IM0087133.
    static string UcAciklamasi(string uc, string duz, string kural)
    {
        bool Var(string p) => Regex.IsMatch(duz, p, RO);
        bool testDarbe = Var(@"test pulse outputs?|taktausg|test pals[ıi] çıkış");
        if (Regex.IsMatch(uc, @"^Y\d+$") && Var(@"diagnostic outputs?|diagnoseausg|di[ay]gnostik çıkış")) return "Diyagnostik çıkışı (güvenli değil)";
        if (Var(@"\bReLy\b|\bRLY3-"))
        {
            if (uc == "S1") return "Reset / EDM (geri besleme) girişi";
            if (uc == "R1" || (Regex.IsMatch(uc, @"^X\d$") && testDarbe)) return "Test darbe çıkışı";
        }
        if (kural.Length > 0) return kural;
        if (Regex.IsMatch(uc, @"^I\d+$")) return Var(@"safety inputs?|sicherheitseing|güvenlik giriş") ? "Güvenlik girişi " + uc : "Giriş " + uc;
        if (Regex.IsMatch(uc, @"^R\d$")) return Var(@"\breset\b") ? (Var(@"external device monitoring|\bEDM\b") ? "Reset / EDM (geri besleme) girişi" : "Reset girişi") : "Giriş " + uc;
        if (Regex.IsMatch(uc, @"^S\d$")) return testDarbe ? "Test darbe çıkışı" : "Start / reset";
        if (Regex.IsMatch(uc, @"^X\d$") && testDarbe) return "Test darbe çıkışı";
        return "Bağlantı ucu";
    }

    static void UclariBul(string duz, BelgeBilgisi b)
    {
        var bulunan = new List<(string Uc, string Aciklama)>();
        string Kural(string uc) => UcKurallari.Where(k => k.Re.IsMatch(uc)).Select(k => k.Aciklama).FirstOrDefault() ?? "";
        // L+ / L− / +V / −V ve OSSD yalnız onları taşıyan cihazlarda uçtur; röle kılavuzunda bağlantı örneğindeki besleme hattı,
        // ölçü resmi başlığındaki model adları (OSSD1, OSSD2) uç değildir.
        bool Uygun(string aciklama) => aciklama switch
        {
            "DC besleme +" or "DC besleme −" or "DC çıkış +" or "DC çıkış −" or "DC OK çıkışı" =>
                b.Kategori is "" or "güç kaynağı" or "PLC" or "PLC modülü" or "servo sürücü" or "invertör" or "trafo",
            "Güvenlik çıkışı OSSD1" or "Güvenlik çıkışı OSSD2" => b.Kategori is "" or "bariyer" or "kapı switchi" or "sensör" or "acil stop",
            _ => true
        };
        // 1) bağlantı şemasının uç etiketleri ve kontak çiftleri
        var sema = SemaUclari(duz);
        foreach (var u in sema.Where(u => HarfliUc.IsMatch(u)))
            bulunan.Add((u, UcAciklamasi(u, duz, Kural(u))));
        var sayilar = sema.Where(u => !HarfliUc.IsMatch(u)).ToHashSet();
        foreach (var onlar in sayilar.Select(u => u[0]).Distinct().OrderBy(c => c))
        {
            bool V(char c) => sayilar.Contains($"{onlar}{c}");
            if (V('1') && V('2') && V('4')) bulunan.Add(($"{onlar}1-{onlar}2-{onlar}4", "CO kontak (ortak / NC / NO)"));
            else if (V('3') && V('4')) bulunan.Add(($"{onlar}3-{onlar}4", "NO kontak"));
            else if (V('1') && V('2')) bulunan.Add(($"{onlar}1-{onlar}2", "NC kontak"));
        }
        // 2) metindeki bilinen uç adları
        foreach (var (re, ac) in UcKurallari)
        {
            if (!Uygun(ac)) continue;
            foreach (var u in re.Matches(duz).Select(m => m.Value.Replace(" ", "").ToUpperInvariant()).Distinct().OrderBy(x => x, StringComparer.Ordinal))
                if (!bulunan.Any(x => x.Uc == u)) bulunan.Add((u, UcAciklamasi(u, duz, ac)));
        }
        // Yardımcı / çıkış kontakları: 13-14 (NO), 21-22 (NC), 11-12-14 (CO)
        foreach (Match m in KontakCifti.Matches(duz))
        {
            var ilk = m.Groups[1].Value;
            var uclar = new[] { m.Groups[2], m.Groups[3], m.Groups[4] }.Where(g => g.Success).Select(g => ilk + g.Value).ToArray();
            if (uclar.Distinct().Count() != uclar.Length) continue; // "12-12" gibi tekrar: uç çifti değil
            string tur = uclar.Length == 3 ? "CO kontak (ortak / NC / NO)" : uclar[^1].EndsWith('4') || uclar[^1].EndsWith('3') ? "NO kontak" : "NC kontak";
            var ad = string.Join("-", uclar);
            if (!bulunan.Any(x => x.Uc == ad)) bulunan.Add((ad, tur));
            if (bulunan.Count > 40) break;
        }
        // Sıra: besleme (A, B), girişler (S, I, R), durum (Y), diğer harfli uçlar, kontaklar; aynı harfte numaraya göre
        static int Grup(string u) => u switch
        {
            _ when Regex.IsMatch(u, @"^A\d") => 0, _ when Regex.IsMatch(u, @"^B\d") => 1, _ when Regex.IsMatch(u, @"^S\d") => 2,
            _ when Regex.IsMatch(u, @"^I\d") => 3, _ when Regex.IsMatch(u, @"^R\d") => 4, _ when Regex.IsMatch(u, @"^Y\d") => 5,
            _ when char.IsDigit(u[0]) => 7, _ => 6
        };
        static int No(string u) => Regex.Match(u, @"\d+") is { Success: true } m ? int.Parse(m.Value) : 0;
        b.Uclar.AddRange(bulunan.Take(40).OrderBy(x => Grup(x.Uc)).ThenBy(x => Grup(x.Uc) is 6 or 7 ? 0 : No(x.Uc)));
    }

    // Konnektör pin tablosu (ör. "41  /PULSE  Darbe girişi"): yalnız "CN1" vb. geçen sayfalarda, satır başı pin numarası + büyük harfli sinyal adı.
    static readonly Regex PinSatiri = new(@"^\s*(\d{1,2})\s+([A-Z/][A-Z0-9/+\-_#]{1,14})(?:\s+(.{0,70}))?$", RegexOptions.CultureInvariant);

    static void PinleriBul(string metin, BelgeBilgisi b)
    {
        var sayfalar = metin.Split('\f');
        var pinler = new Dictionary<int, (string Ad, string Aciklama)>();
        foreach (var s in sayfalar)
        {
            if (!Regex.IsMatch(s, @"\bCN ?1\b|\bpin (?:no|assignment)|pin ?atama|pinbelegung", RO)) continue;
            foreach (var satir in s.Split('\n'))
            {
                var m = PinSatiri.Match(satir);
                if (!m.Success || !int.TryParse(m.Groups[1].Value, out var no) || no < 1 || no > 50) continue;
                var ad = m.Groups[2].Value;
                if (Regex.IsMatch(ad, @"^(PAGE|NO|AND|THE|SEE|FIG|TABLE|MM|VDC|VAC)$")) continue;
                pinler.TryAdd(no, (ad, Kisalt(m.Groups[3].Value.Trim())));
            }
            if (pinler.Count >= 50) break;
        }
        if (pinler.Count >= 4)
            foreach (var kv in pinler.OrderBy(k => k.Key)) b.Pinler.Add((kv.Key.ToString(), kv.Value.Ad, kv.Value.Aciklama));
    }

    // ---------------- belge kaynakları ----------------
    /// <summary>Programın doğrudan indirebildiği bilinen veri sayfası adresleri (üreticiye göre).</summary>
    public static IEnumerable<string> DogrudanAdresler(string marka, string kod)
    {
        var k = kod.Trim().ToUpperInvariant();
        var mk = Katalog.Norm(marka);
        // Mean Well: HDR-30-24 → HDR-30 serisinin SPEC PDF'i
        var mw = Regex.Match(k, @"^([A-Z]{2,4}-\d{2,4}[A-Z]?)(?:-|$)");
        if ((mk.Contains("MEAN") || Regex.IsMatch(k, @"^(DRL|SDR|EDR|NDR|HDR|MDR|DR|LRS|RSP|HLG|NES|SE|DDR|DRC|DRP|DRT|TDR|WDR|KNX)-")) && mw.Success)
            yield return $"https://www.meanwell.com/Upload/PDF/{mw.Groups[1].Value}/{mw.Groups[1].Value}-SPEC.PDF";
        // Finder: 38.51.7.024.0050 → seri 38 veri sayfası
        var fi = Regex.Match(k, @"^(\d{2})\.\d{2}");
        if ((mk.Contains("FINDER") || fi.Success) && fi.Success)
            yield return $"https://cdn.findernet.com/app/uploads/S{fi.Groups[1].Value}EN.pdf";
    }

    /// <summary>Tarayıcıda açılacak adres: üreticinin veri sayfası (Siemens, Schneider …) ya da arama.</summary>
    public static string TarayiciAdresi(string marka, string kod)
    {
        var k = kod.Trim();
        var mk = Katalog.Norm(marka);
        var e = Uri.EscapeDataString(k);
        if (mk.Contains("SIEMENS") || Regex.IsMatch(k, @"^(3R|5S|3L|3V|6ES7|6EP|6SL|6AV|1F[KL])", RO))
            return $"https://mall.industry.siemens.com/teddatasheet/?format=PDF&mlfbs={e}&language=en";
        if (mk.Contains("SCHNEIDER") || mk.Contains("TELEMECANIQUE") || Regex.IsMatch(k, @"^(LC1|GV2|GV3|A9[A-Z]|XB[45]|XC[KS]|LRD|TM2|TM3|TM2\d\d|ATV|XPS)", RO))
            return $"https://www.se.com/ww/en/product/download-pdf/{e}";
        var q = Uri.EscapeDataString((marka.Trim() + " " + k + " datasheet pdf").Trim());
        return $"https://www.bing.com/search?q={q}";
    }

    static readonly HttpClient Http = YeniHttp();
    static HttpClient YeniHttp()
    {
        var h = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All, AllowAutoRedirect = true }) { Timeout = TimeSpan.FromSeconds(60) };
        h.DefaultRequestHeaders.UserAgent.ParseAdd("ElektrikProjeOlusturucu/1.0 (+datasheet download)");
        h.DefaultRequestHeaders.Accept.ParseAdd("application/pdf,text/html;q=0.9,*/*;q=0.8");
        return h;
    }

    /// <summary>Adresteki belgeyi belgeler klasörüne indirir. PDF ya da HTML değilse / erişim engelliyse hata verir.</summary>
    public static async Task<string> IndirAsync(string adres, string dosyaAdi, CancellationToken ct = default)
    {
        using var yanit = await Http.GetAsync(adres, HttpCompletionOption.ResponseHeadersRead, ct);
        if (!yanit.IsSuccessStatusCode)
            throw new HttpRequestException($"Site belgeyi vermedi ({(int)yanit.StatusCode} {yanit.ReasonPhrase}).", null, yanit.StatusCode);
        var veri = await yanit.Content.ReadAsByteArrayAsync(ct);
        bool pdf = veri.Length > 5 && Encoding.ASCII.GetString(veri, 0, 5) == "%PDF-";
        var tur = yanit.Content.Headers.ContentType?.MediaType ?? "";
        if (!pdf && !tur.Contains("html")) throw new InvalidOperationException("İndirilen dosya PDF ya da web sayfası değil (" + tur + ").");
        if (!pdf && !IcerikVar(HtmlMetni(Encoding.UTF8.GetString(veri))))
            throw new InvalidOperationException("Sayfa boş geldi: site içeriğini tarayıcıda JavaScript ile yüklüyor, program okuyamıyor. Veri sayfası PDF'ini tarayıcıdan indirin.");
        Directory.CreateDirectory(BelgeKlasoru);
        var yol = Path.Combine(BelgeKlasoru, GuvenliAd(dosyaAdi) + (pdf ? ".pdf" : ".html"));
        await File.WriteAllBytesAsync(yol, veri, ct);
        return yol;
    }

    /// <summary>Kullanıcının seçtiği / indirdiği belgeyi belgeler klasörüne kopyalar (zaten oradaysa aynı yol).</summary>
    public static string Sakla(string dosya, string ad)
    {
        Directory.CreateDirectory(BelgeKlasoru);
        var hedef = Path.Combine(BelgeKlasoru, GuvenliAd(ad) + Path.GetExtension(dosya).ToLowerInvariant());
        if (!string.Equals(Path.GetFullPath(dosya), Path.GetFullPath(hedef), StringComparison.OrdinalIgnoreCase)) File.Copy(dosya, hedef, true);
        return hedef;
    }

    public static string GuvenliAd(string s)
    {
        var a = Regex.Replace(s.Trim(), @"[^\w\-.+]+", "_").Trim('_', '.');
        return a.Length == 0 ? "belge_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") : a.Length > 80 ? a[..80] : a;
    }

    // ---------------- İndirilenler klasörü ----------------
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid rfid, uint dwFlags, IntPtr hToken, out IntPtr ppszPath);

    public static string IndirilenlerKlasoru()
    {
        try
        {
            if (SHGetKnownFolderPath(new Guid("374DE290-123F-4565-9164-39C4925E467B"), 0, IntPtr.Zero, out var p) == 0)
            {
                var s = Marshal.PtrToStringUni(p);
                Marshal.FreeCoTaskMem(p);
                if (!string.IsNullOrEmpty(s) && Directory.Exists(s)) return s;
            }
        }
        catch { /* varsayılan klasör */ }
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
    }

    /// <summary>Dosya yazımı bitip okunabilir hale gelene kadar bekler (tarayıcı indirmesi).</summary>
    public static async Task<bool> HazirOlana(string dosya, CancellationToken ct, int azamiSaniye = 120)
    {
        long onceki = -1;
        for (int i = 0; i < azamiSaniye * 2 && !ct.IsCancellationRequested; i++)
        {
            try
            {
                var fi = new FileInfo(dosya);
                if (fi.Exists && fi.Length > 0 && fi.Length == onceki)
                {
                    using var fs = new FileStream(dosya, FileMode.Open, FileAccess.Read, FileShare.Read);
                    return true;
                }
                onceki = fi.Exists ? fi.Length : -1;
            }
            catch (IOException) { /* hâlâ yazılıyor */ }
            await Task.Delay(500, ct).ContinueWith(_ => { });
        }
        return false;
    }

    /// <summary>Sonucu tek metin olarak (komut satırı testi / kayıt için).</summary>
    public static string Rapor(BelgeBilgisi b)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Sayfa: {b.SayfaSayisi}  Kategori: {b.Kategori}  Marka: {b.Marka}  Değer: {b.Deger}  Kutup: {b.Kutup}");
        sb.AppendLine("Ad: " + b.Ad);
        foreach (var (a, d) in b.Teknik) sb.AppendLine($"  {a}: {d}");
        sb.AppendLine("Uçlar: " + string.Join(", ", b.Uclar.Select(u => u.Uc)));
        if (b.Pinler.Count > 0) sb.AppendLine("Pinler: " + string.Join(" | ", b.Pinler.Select(p => p.Pin + " " + p.Ad)));
        return sb.ToString();
    }

    public static CultureInfo Tr { get; } = CultureInfo.GetCultureInfo("tr-TR");
}
