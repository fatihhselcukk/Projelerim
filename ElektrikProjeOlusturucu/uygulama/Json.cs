using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ElektrikProjeOlusturucu;

/// <summary>Proje verisi (proje.json) için küçük yardımcılar.</summary>
static class J
{
    public static readonly JsonSerializerOptions Yazim = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string Oku(JsonObject? o, string k)
    {
        var n = o?[k];
        if (n is null) return "";
        if (n is JsonValue v)
        {
            if (v.TryGetValue<string>(out var s)) return s;
            if (v.TryGetValue<bool>(out var b)) return b ? "true" : "false";
        }
        return n.ToJsonString();
    }

    public static bool Bool(JsonObject? o, string k)
    {
        if (o?[k] is JsonValue v)
        {
            if (v.TryGetValue<bool>(out var b)) return b;
            if (v.TryGetValue<string>(out var s)) return s is "true" or "1" or "evet";
        }
        return false;
    }

    public static JsonObject Nesne(JsonObject p, string k)
    {
        if (p[k] is JsonObject o) return o;
        o = new JsonObject();
        p[k] = o;
        return o;
    }

    public static JsonArray Dizi(JsonObject p, string k)
    {
        if (p[k] is JsonArray a) return a;
        a = new JsonArray();
        p[k] = a;
        return a;
    }

    public static string Yaz(JsonNode n) => n.ToJsonString(Yazim);
}
