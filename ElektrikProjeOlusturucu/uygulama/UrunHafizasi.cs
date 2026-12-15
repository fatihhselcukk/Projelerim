using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

/// <summary>
/// Ürün hafızası: bir ürün bir satırda seçilip satırın bilgileri (ör. servo sürücü → motor, kablo tipleri, CN1 sinyalleri)
/// girildiğinde bu bilgiler katalogda o ürüne yazılır; ürün başka satırda / projede seçilince geri gelir.
/// Projeye özgü bilgiler (BMK, tel ve kablo numarası, PLC adresi) hatırlanmaz.
/// </summary>
public static class UrunHafizasi
{
    // Alt dizi satırlarında projeye özgü adres (X0.1, Y3, I0.0, %Q1.2 …): hatırlanmaz, +24V / 0V gibi sabitler kalır.
    static readonly Regex PlcAdresi = new(@"^\s*(?:%?[XYIQM][WBD]?\d+(?:\.\d+)?|[XY]\d+)\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static readonly string[] AdresAlanlari = { "plc", "io", "adr", "adres" };

    /// <summary>Satırdan hafıza nesnesi çıkarır (yalnız istenen alanlar, boşlar atlanır).</summary>
    public static JsonObject Olustur(string[] alanlar, JsonObject satir)
    {
        var h = new JsonObject();
        foreach (var k in alanlar)
        {
            switch (satir[k])
            {
                case JsonArray a:
                    var t = Temizle(a);
                    if (t.Count > 0) h[k] = t;
                    break;
                case JsonValue v when v.TryGetValue<bool>(out var b):
                    h[k] = b;
                    break;
                case JsonValue:
                    var s = J.Oku(satir, k).Trim();
                    if (s.Length > 0) h[k] = s;
                    break;
            }
        }
        return h;
    }

    /// <summary>Hafızada işe yarar bilgi var mı (yalnız 'false' onay kutuları sayılmaz).</summary>
    public static bool Anlamli(JsonObject h) => h.Any(kv => kv.Value switch
    {
        JsonArray a => a.Count > 0,
        JsonValue v when v.TryGetValue<bool>(out var b) => b,
        JsonValue v => (v.ToString() ?? "").Length > 0,
        _ => false
    });

    static JsonArray Temizle(JsonArray a)
    {
        var t = new JsonArray();
        foreach (var n in a)
        {
            if (n is not JsonObject o) { if (n != null) t.Add(n.DeepClone()); continue; }
            var c = (JsonObject)o.DeepClone();
            foreach (var k in AdresAlanlari)
                if (c[k] is JsonValue && PlcAdresi.IsMatch(J.Oku(c, k))) c[k] = "";
            if (c.Any(kv => kv.Value is JsonValue v && (v.ToString() ?? "").Length > 0 && !(v.TryGetValue<bool>(out var b) && !b))) t.Add(c);
        }
        return t;
    }

    /// <summary>Hafızayı okunur kısa metne çevirir (ürün bilgisi penceresi için).</summary>
    public static string Ozet(JsonObject h) => string.Join(" · ", h.Select(kv => kv.Value switch
    {
        JsonArray a => $"{kv.Key}: {a.Count} satır",
        _ => $"{kv.Key} = {kv.Value}"
    }));
}
