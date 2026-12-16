using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

public enum OtoTur { Bmk, Kablo, Tel, Adres, Klemens, Kopya }

/// <summary>
/// Tablo sütununun otomatik numarası: yeni satırda (ya da satıra ürün seçilince) alan boşsa sıradaki boş numara yazılır.
/// Bmk: önek + sayı (ör. -F7; sütunda başka önek kullanılıyorsa o). Kablo: -W. Tel: sayı (Adet &gt; 1 ise "122,123,124").
/// Kosul ve Adet satırın diğer alanlarına bakar: d("yuk") gibi.
/// </summary>
public sealed record Oto(OtoTur Tur, string OnEk = "", Func<Func<string, string>, bool>? Kosul = null, Func<Func<string, string>, int>? Adet = null)
{
    /// <summary>BMK öneki satıra göre seçilir (ör. güvenlik: acil stop -S, kapı / bariyer -B); verilirse sütundaki önek kullanılmaz.</summary>
    public Func<Func<string, string>, string>? OnEkSec { get; init; }
    /// <summary>PLC adresinde kelime boyu (ör. Delta AS: 16 → X0.0-X0.15, sonraki modül X1.0); 0 = sütundaki adreslerden anlaşılır.</summary>
    public Func<Func<string, string>, int>? Kelime { get; init; }

    public static Oto Bmk(string onEk, Func<Func<string, string>, bool>? kosul = null) => new(OtoTur.Bmk, onEk, kosul);
    public static Oto Bmk(Func<Func<string, string>, string> onEk, Func<Func<string, string>, bool>? kosul = null) => new(OtoTur.Bmk, "", kosul) { OnEkSec = onEk };
    public static Oto Kablo(Func<Func<string, string>, bool>? kosul = null) => new(OtoTur.Kablo, Numaralandirma.KabloOnEki, kosul);
    public static Oto Tel(Func<Func<string, string>, bool>? kosul = null, Func<Func<string, string>, int>? adet = null) => new(OtoTur.Tel, "", kosul, adet);
    /// <summary>PLC adres aralığı: sütundaki son aralıktan sonraki boş aralık (adet nokta). harf: sütunda adres yoksa kullanılan harf (X / Y).</summary>
    public static Oto Adres(string harf, Func<Func<string, string>, int> adet, Func<Func<string, string>, int>? kelime = null) =>
        new(OtoTur.Adres, harf, d => adet(d) > 0, adet) { Kelime = kelime };
    /// <summary>Saha klemensi: sütunda kullanılan şeritte (yoksa açıklaması seritDeseni'ne uyan klemens şeridinde) sıradaki boş numaralar, ör. "-X7:5,6".</summary>
    public static Oto Klemens(string seritDeseni, Func<Func<string, string>, int> adet) => new(OtoTur.Klemens, seritDeseni, d => adet(d) > 0, adet);
    /// <summary>Sütunun diğer satırlarında en çok yazılan değer (ör. yer '+MAK').</summary>
    public static Oto Kopya(Func<Func<string, string>, bool>? kosul = null) => new(OtoTur.Kopya, "", kosul);
}

/// <summary>Projede kullanılmayan sıradaki BMK / kablo / tel numarası.</summary>
public static class OtoNumara
{
    /// <summary>Açık proje (ana pencere verir); düzenlenen tablonun ekrandaki değerleri ayrıca eklenir.</summary>
    public static Func<JsonObject?> Proje { get; set; } = () => null;

    static readonly Regex OnEkRe = new(@"^\s*(-?[A-Z]{1,3})\d+", RegexOptions.CultureInvariant);
    static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Sütundaki değerlerde en çok kullanılan BMK öneki (ör. "-Q"); yoksa null.</summary>
    public static string? SutunOneki(IEnumerable<string> degerler) => degerler
        .Select(d => OnEkRe.Match(d)).Where(m => m.Success)
        .GroupBy(m => m.Groups[1].Value).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();

    /// <summary>Ürün kategorisine göre BMK öneki (IEC 81346, Akım projelerindeki kullanım); bilinmiyorsa null.</summary>
    public static string? KategoriOneki(string kategori) => kategori switch
    {
        "sigorta" or "kaçak akım" => "-F",
        "motor koruma" or "ana şalter" => "-Q",
        "kontaktör" or "röle" or "güvenlik rölesi" => "-K",
        "PLC" or "PLC modülü" or "operatör paneli" or "ethernet switch" => "-A",
        "servo sürücü" or "invertör" => "-U",
        "servo motor" or "motor" or "fan" => "-M",
        "güç kaynağı" or "trafo" => "-T",
        "buton" or "acil stop" => "-S",
        "sensör" or "kapı switchi" or "bariyer" => "-B",
        "klemens" or "konnektör" or "priz" => "-X",
        "kablo" => "-W",
        "valf" => "-Y",
        "lamba" => "-H",
        "EMI filtre" => "-Z",
        "ölçü aleti" => "-P",
        _ => null
    };

    /// <summary>Ürünün kısa tanımı: "Güç kaynağı 24 V 5 A", "Acil stop".</summary>
    public static string Tanim(KatalogUrunu u)
    {
        var k = u.Kategori.Trim();
        if (k.Length == 0) return u.Ad;
        k = char.ToUpper(k[0], Tr) + k[1..];
        return u.Deger.Length > 0 ? k + " " + u.Deger : k;
    }

    /// <summary>
    /// Sıradaki boş numara. haric: projede taranmayacak düğüm (düzenlenen tablonun kaydedilmemiş eski hali);
    /// ekran: tablonun ekrandaki değerleri (tel için yalnız tel sütunları).
    /// </summary>
    public static string Sonraki(OtoTur tur, string onEk, int adet, JsonNode? haric, IEnumerable<string> ekran)
    {
        var p = Proje();
        if (tur == OtoTur.Tel)
        {
            int enBuyuk = Math.Max(p is null ? 0 : Numaralandirma.EnBuyukTel(p, haric), Numaralandirma.EnBuyukTel(ekran));
            return string.Join(",", Enumerable.Range(enBuyuk + 1, Math.Max(1, adet)));
        }
        var re = new Regex((onEk.StartsWith('-') ? @"(?<![A-Za-z0-9])" : @"(?<![A-Za-z0-9\-+.])") + Regex.Escape(onEk) + @"(\d+)(?!\d)", RegexOptions.CultureInvariant);
        int max = 0;
        foreach (var s in (p is null ? Enumerable.Empty<string>() : Metinler(p, haric)).Concat(ekran))
            foreach (Match m in re.Matches(s))
                if (int.TryParse(m.Groups[1].Value, out var v) && v > max) max = v;
        return onEk + (max + 1);
    }

    static readonly Regex AdresRe = new(@"(?<![A-Za-z0-9])(%?[A-Z]{1,2})(\d+)(?:\.(\d+))?", RegexOptions.CultureInvariant);

    /// <summary>
    /// Sütundaki adres aralıklarından ("X0-X17", "X20-X27", "I0.0-I1.7", "X0.0-X0.15") sonraki boş aralık.
    /// Delta DVP gibi sekizli X / Y adreslerinde yeni modül sonraki 8'lik gruptan başlar: X17 → X20, X47 → X50.
    /// Nokta-bit adreslerde sonraki bayttan (bit en çok 7) ya da sonraki kelimeden (bit 8–15 görülürse) başlar.
    /// kelime &gt; 0 (ör. Delta AS: 16): adres her zaman nokta-bit ve kelime kelime verilir (X0.0-X0.15, X1.0-X1.7); sütundaki eski biçim adresler sayılmaz.
    /// </summary>
    public static string SonrakiAdres(IEnumerable<string> mevcut, string varsayilanHarf, int adet, int kelime = 0)
    {
        adet = Math.Max(1, adet);
        var t = mevcut.SelectMany(s => AdresRe.Matches(s)).ToList();
        if (kelime > 0) t = t.Where(m => m.Groups[3].Success).ToList();
        string h = t.GroupBy(m => m.Groups[1].Value).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault() ?? varsayilanHarf;
        t = t.Where(m => m.Groups[1].Value == h).ToList();
        if (kelime > 0 || t.Any(m => m.Groups[3].Success))
        {
            int boy = kelime > 0 ? kelime : t.Any(m => m.Groups[3].Success && int.Parse(m.Groups[3].Value) > 7) ? 16 : 8;
            int bas = t.Count == 0 ? 0 : t.Max(m => int.Parse(m.Groups[2].Value)) + 1;
            int kac = (adet + boy - 1) / boy;
            return $"{h}{bas}.0-{h}{bas + kac - 1}.{adet - (kac - 1) * boy - 1}";
        }
        // X / Y (Delta, Mitsubishi) sekizli sayılır; içinde 8 / 9 geçen ya da başka harfli adresler onlu.
        bool sekizli = h.TrimStart('%') is "X" or "Y" && !t.Any(m => m.Groups[2].Value.IndexOfAny(new[] { '8', '9' }) >= 0);
        int taban = sekizli ? 8 : 10;
        int ilk = t.Count == 0 ? 0 : sekizli ? (t.Max(m => Convert.ToInt32(m.Groups[2].Value, 8)) / 8 + 1) * 8 : t.Max(m => int.Parse(m.Groups[2].Value)) + 1;
        string F(int v) => Convert.ToString(v, taban);
        return $"{h}{F(ilk)}-{h}{F(ilk + adet - 1)}";
    }

    /// <summary>PLC modelinin adres kelime boyu: Delta AS (AS228P-A, AS16AP11P-A …) 16 bit → X0.0-X0.15, sonraki modül X1.0; bilinmiyorsa 0.</summary>
    public static int KelimeBoyu(string model) =>
        Regex.IsMatch(model, @"(?<![A-Z0-9])AS\d{2,3}[A-Z]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant) ? 16 : 0;

    /// <summary>Modül türünden giriş / çıkış sayısı: "8 DI / 8 DO" → 8 / 8, "16 DI" → 16 / 0, "8 giriş 8 çıkış röle" → 8 / 8.</summary>
    public static int NoktaSayisi(string tur, bool giris)
    {
        var m = Regex.Match(tur, giris ? @"(\d+)\s*(?:DI|DX|IN|giri[şs])" : @"(\d+)\s*(?:DO|DY|OUT|RO|TO|[çc][ıi]k[ıi][şs])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return m.Success ? int.Parse(m.Groups[1].Value) : 0;
    }

    static readonly Regex SeritRe = new(@"^\s*(-?[A-Z]{1,3}\d+)\s*:", RegexOptions.CultureInvariant);

    /// <summary>Klemens şeridi: sütunda en çok kullanılan ("-X7:1,2" → -X7); yoksa projenin klemens şeritlerinden açıklaması desene uyan; o da yoksa null.</summary>
    public static string? KlemensSeridi(IEnumerable<string> sutun, string desen)
    {
        var s = sutun.Select(x => SeritRe.Match(x)).Where(m => m.Success)
            .GroupBy(m => m.Groups[1].Value).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
        if (s != null || desen.Length == 0 || Proje()?["klemensSerileri"] is not JsonArray seritler) return s;
        var re = new Regex(desen, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return seritler.OfType<JsonObject>().Where(o => re.IsMatch(J.Oku(o, "aciklama"))).Select(o => J.Oku(o, "seri").Trim()).FirstOrDefault(x => x.Length > 0);
    }

    /// <summary>Şeritte projede kullanılmayan sıradaki klemens numaraları: "-X7:5,6". Taranan: "-X7:1,2" gibi yazılar ve klemens listesindeki satırlar.</summary>
    public static string SonrakiKlemens(string seri, int adet, JsonNode? haric, IEnumerable<string> ekran)
    {
        var p = Proje();
        var re = new Regex(@"(?<![A-Za-z0-9])" + Regex.Escape(seri) + @"\s*:\s*(\d+(?:\s*[,;\-]\s*\d+)*)", RegexOptions.CultureInvariant);
        int max = 0;
        foreach (var s in (p is null ? Enumerable.Empty<string>() : Metinler(p, haric)).Concat(ekran))
            foreach (Match m in re.Matches(s))
                foreach (Match n in Regex.Matches(m.Groups[1].Value, @"\d+"))
                    if (int.TryParse(n.Value, out var v) && v > max) max = v;
        if (p?["terminals"] is JsonArray kl)
            foreach (var t in kl.OfType<JsonObject>())
                if (J.Oku(t, "seri").Trim() == seri && int.TryParse(J.Oku(t, "no").Trim(), out var v) && v > max) max = v;
        return seri + ":" + string.Join(",", Enumerable.Range(max + 1, Math.Max(1, adet)));
    }

    static IEnumerable<string> Metinler(JsonNode? n, JsonNode? haric)
    {
        if (n is null || ReferenceEquals(n, haric)) yield break;
        switch (n)
        {
            case JsonValue v when v.TryGetValue<string>(out var s): yield return s; break;
            case JsonObject o: foreach (var kv in o) foreach (var x in Metinler(kv.Value, haric)) yield return x; break;
            case JsonArray a: foreach (var e in a) foreach (var x in Metinler(e, haric)) yield return x; break;
        }
    }
}
