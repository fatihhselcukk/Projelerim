using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

public enum OtoTur { Bmk, Kablo, Tel }

/// <summary>
/// Tablo sütununun otomatik numarası: yeni satırda (ya da satıra ürün seçilince) alan boşsa sıradaki boş numara yazılır.
/// Bmk: önek + sayı (ör. -F7; sütunda başka önek kullanılıyorsa o). Kablo: -W. Tel: sayı (Adet &gt; 1 ise "122,123,124").
/// Kosul ve Adet satırın diğer alanlarına bakar: d("yuk") gibi.
/// </summary>
public sealed record Oto(OtoTur Tur, string OnEk = "", Func<Func<string, string>, bool>? Kosul = null, Func<Func<string, string>, int>? Adet = null)
{
    /// <summary>BMK öneki satıra göre seçilir (ör. güvenlik: acil stop -S, kapı / bariyer -B); verilirse sütundaki önek kullanılmaz.</summary>
    public Func<Func<string, string>, string>? OnEkSec { get; init; }

    public static Oto Bmk(string onEk, Func<Func<string, string>, bool>? kosul = null) => new(OtoTur.Bmk, onEk, kosul);
    public static Oto Bmk(Func<Func<string, string>, string> onEk, Func<Func<string, string>, bool>? kosul = null) => new(OtoTur.Bmk, "", kosul) { OnEkSec = onEk };
    public static Oto Kablo(Func<Func<string, string>, bool>? kosul = null) => new(OtoTur.Kablo, Numaralandirma.KabloOnEki, kosul);
    public static Oto Tel(Func<Func<string, string>, bool>? kosul = null, Func<Func<string, string>, int>? adet = null) => new(OtoTur.Tel, "", kosul, adet);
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
