using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

/// <summary>
/// Güvenlik rölesinin bağlantı tarifi (katalogda ürünün cizim.baglanti alanı). Şema herhangi bir röleyi bu tariften çizer;
/// yeni röle için kod gerekmez. Tarif veri sayfasından önerilir, ürün kartında (Güvenlik bağlantısı sekmesi) düzeltilir.
///
/// Alanlar: acilstop1, acilstop2, bariyer (virgülle ayrılmış öğeler), resetOto, resetMan, kaynak, dogrulandi.
///   "S11>S12"  kanal: S11 → acil stop NC kontağı → S12 ("+24>S12": kanal +24 V'den başlar)
///   "OSSD1>I1" bariyerin OSSD1 çıkışı → I1
///   "S21-S22"  köprü
///   resetOto  otomatik reset köprüsü (ör. "R1-S1", "S12-S34"); resetMan manuel reset butonu (ör. "+24-S1", "S12-S34").
/// Boş devre alanı = röle o devreye uygun değil (şemada uyarı).
/// Tel no sırası (sema.html roleGenel ile aynı): kanallar (çıkış, dönüş), OSSD girişleri, yeni potansiyel açan köprüler, reset.
/// </summary>
public static class GuvenlikBaglanti
{
    public static readonly string[] Devreler = { "acilstop1", "acilstop2", "bariyer" };
    public static readonly string[] Alanlar = { "acilstop1", "acilstop2", "bariyer", "resetOto", "resetMan", "kaynak" };
    const RegexOptions RO = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

    // Kılavuzla doğrulanmış röleler (sema.html'deki elle çizilmiş profillerle aynı bağlantı).
    static readonly (Regex Tip, JsonObject Tarif)[] Kutuphane =
    {
        (new Regex(@"PNOZ\s*X\s*2\.8", RO), Tarif("S11>S12, S12-S52, S21-S22", "S11>S12, S21>S22, S11-S52", "OSSD1>S12, OSSD2>S52, S21-S22",
            "S12-S34", "S12-S34", "Pilz kılavuzu 1004082-EN-26 s.13-14")),
        (new Regex(@"RLY3-OSSD2|ReLy\s*OSSD2|\b1085344\b", RO), Tarif("", "", "OSSD1>I1, OSSD2>I2",
            "R1-S1", "+24-S1", "SICK RLY3-OSSD200 veri sayfası s.5, montaj kılavuzu IM0087133")),
        (new Regex(@"RLY3-EMSS1|ReLy\s*EMSS1|\b1085345\b", RO), Tarif("", "X1>I1, X2>I2", "",
            "R1-S1", "+24-S1", "SICK RLY3-EMSS100 veri sayfası s.5, kılavuz 8021541 tablo 5")),
    };

    static JsonObject Tarif(string a1, string a2, string bar, string rOto, string rMan, string kaynak, bool dogru = true) => new()
    {
        ["acilstop1"] = a1, ["acilstop2"] = a2, ["bariyer"] = bar, ["resetOto"] = rOto, ["resetMan"] = rMan, ["kaynak"] = kaynak, ["dogrulandi"] = dogru
    };

    public static bool Dogru(JsonObject tarif) => tarif["dogrulandi"] is JsonValue v && (v.TryGetValue<bool>(out var b) ? b : v.ToString() == "true");

    /// <summary>Kılavuzla doğrulanmış röle mi (şablonda elle çizilen profil)?</summary>
    public static bool Dogrulanmis(string tip) => Kutuphane.Any(k => k.Tip.IsMatch(tip));

    /// <summary>
    /// Bağlantı önerisi. Önce doğrulanmış kütüphane (kod / marka / metin), sonra uç adlarından ve belge metninden kurallarla:
    /// Pilz tarzı (S11/S12, S21/S22, S33/S34), SICK ReLy tarzı (X1/X2 test çıkışı → I1/I2, S1 reset, R1 test çıkışı).
    /// "Uyumlu sensör tipleri" satırı (OSSD / potansiyelsiz kontak) uygun olmayan devreyi boş bırakır.
    /// </summary>
    public static JsonObject Oner(IReadOnlyList<(string Uc, string Ad)> uclar, string metin = "", string tip = "")
    {
        foreach (var (re, t) in Kutuphane)
            if (re.IsMatch(tip) || (tip.Length == 0 && re.IsMatch(metin.Length > 4000 ? metin[..4000] : metin)))
                return (JsonObject)t.DeepClone();

        var u = new HashSet<string>(uclar.Select(x => x.Uc.Trim().ToUpperInvariant()).Where(x => Regex.IsMatch(x, @"^[A-Z]")));
        string Ad(string uc) => uclar.FirstOrDefault(x => string.Equals(x.Uc.Trim(), uc, StringComparison.OrdinalIgnoreCase)).Ad ?? "";
        bool Var(params string[] a) => a.All(u.Contains);
        string a1 = "", a2 = "", bar = "", rOto = "", rMan = "";

        if (Var("S11", "S12"))
        {
            // Pilz / IEC tarzı: kanal 1 S11 → S12, kanal 2 S21 → S22; start / reset devresi belgede adı geçen uç çifti
            bool iki = Var("S21", "S22");
            a1 = "S11>S12" + (iki ? ", S21-S22" : "");
            if (iki) { a2 = "S11>S12, S21>S22"; bar = "OSSD1>S12, OSSD2>S22"; }
            var start = Regex.Match(metin, @"(?:start|reset|restart|feedback|rückführ|start/feedback)\w*[^\n]{0,50}?\b(S\d{2})\s*[-–]\s*(S\d{2})\b", RO);
            if (!start.Success) start = Regex.Match(metin, @"\b(S\d{2})\s*[-–]\s*(S\d{2})\b[^\n]{0,40}?(?:start|reset)", RO);
            string? cift = start.Success ? start.Groups[1].Value.ToUpperInvariant() + "-" + start.Groups[2].Value.ToUpperInvariant()
                : Var("S33", "S34") ? "S33-S34" : Var("S34") ? "S12-S34" : null;
            if (cift != null) { rOto = cift; rMan = cift; }
        }
        else if (Var("I1"))
        {
            // SICK ReLy tarzı: test çıkışları (X1/X2, yoksa T1/T2) → güvenlik girişleri I1/I2; S1 reset girişi, R1 test çıkışı
            string? T(int n) => Var("X" + n) ? "X" + n : Var("T" + n) ? "T" + n : null;
            if (T(1) is { } t1 && T(2) is { } t2 && Var("I2")) a2 = $"{t1}>I1, {t2}>I2";
            else if (T(1) is { } t && !Var("I2")) a1 = $"{t}>I1";
            if (Var("I2")) bar = "OSSD1>I1, OSSD2>I2";
            var reset = u.FirstOrDefault(x => Regex.IsMatch(Ad(x), @"reset|start", RO) && !Regex.IsMatch(x, @"^(I|X|T|Y)\d"));
            if (reset != null)
            {
                rMan = "+24-" + reset;
                var test = u.FirstOrDefault(x => x != reset && Regex.IsMatch(Ad(x), @"test", RO) && !a2.Contains(x) && !a1.Contains(x));
                if (test != null) rOto = test + "-" + reset;
            }
        }

        // Uyumlu sensör tipleri: OSSD → acil stop yok; potansiyelsiz kontak → bariyer yok
        var uyum = Regex.Match(metin, @"(?:compatible sensor types?|uyumlu sensör tipleri|kompatible sensortypen)\s*:?\s*([^\n]+)", RO);
        if (uyum.Success)
        {
            var t = uyum.Groups[1].Value;
            bool ossd = Regex.IsMatch(t, @"OSSD", RO), kontak = Regex.IsMatch(t, @"potential.?free|potansiyelsiz|potenzialfrei|contact|kontak", RO);
            if (ossd && !kontak) { a1 = ""; a2 = ""; }
            if (kontak && !ossd) bar = "";
        }
        bool bos = a1.Length + a2.Length + bar.Length == 0;
        return Tarif(a1, a2, bar, rOto, rMan, bos ? "" : "veri sayfasındaki uçlardan önerildi", false);
    }

    /// <summary>Projedeki röle tipine katalogdaki ürün (güvenlik rölesi). En uzun eşleşen kod seçilir.</summary>
    public static KatalogUrunu? KatalogdaBul(string tip)
    {
        var t = Sik(tip);
        if (t.Length < 3) return null;
        return Katalog.Urunler.Where(x => x.Kategori == "güvenlik rölesi")
            .Select(x => (x, k: Sik(x.Kod), mk: Sik(x.MarkaKod)))
            .Where(x => x.k.Length >= 4 && (t == x.mk || t == x.k || t.Contains(x.k)))
            .OrderByDescending(x => x.k.Length).Select(x => x.x).FirstOrDefault();
    }

    static string Sik(string s) => Regex.Replace(Katalog.Norm(s), @"[\s\-./]", "");

    /// <summary>Röle tipinin bağlantı tarifi: katalogdaki (ürün kartında yazılan) ya da kataloğun uç listesinden öneri. Yoksa null.</summary>
    public static JsonObject? Bul(string tip)
    {
        if (tip.Trim().Length == 0) return null;
        var urun = KatalogdaBul(tip);
        if (urun?.Cizim?["baglanti"] is JsonObject b && Devreler.Any(d => J.Oku(b, d).Length > 0)) return (JsonObject)b.DeepClone();
        var uclar = (urun?.Cizim?["uclar"] as JsonArray ?? new JsonArray()).OfType<JsonObject>().Select(x => (J.Oku(x, "uc"), J.Oku(x, "ad"))).ToList();
        var o = Oner(uclar, "", tip);
        if (!Devreler.Any(d => J.Oku(o, d).Length > 0)) return null;
        if (!Dogru(o)) o["kaynak"] = "katalogdaki uç listesinden önerildi";
        return o;
    }

    /// <summary>Şema verisine her güvenlik satırı için roleBaglanti ekler (proje dosyasına yazılmaz). Satırda zaten varsa dokunmaz.</summary>
    public static JsonObject VeriyeEkle(JsonObject proje)
    {
        if (proje["guvenlik"] is not JsonArray g || g.Count == 0) return proje;
        var kopya = (JsonObject)proje.DeepClone();
        foreach (var satir in ((JsonArray)kopya["guvenlik"]!).OfType<JsonObject>())
        {
            if (satir["roleBaglanti"] is JsonObject) continue;
            var tip = J.Oku(satir, "roleTip");
            if (Dogrulanmis(tip)) continue;
            if (Bul(tip) is { } b) satir["roleBaglanti"] = b;
        }
        return kopya;
    }

    // ---- tarif çözümü ve tel sayısı ----
    public sealed record Ogeler(List<(string A, string B)> Kanal, List<(int N, string B)> Ossd, List<(string A, string B)> Kopru);

    public static Ogeler Coz(string tarif)
    {
        var o = new Ogeler(new(), new(), new());
        foreach (var p in tarif.Split(',', ';').Select(x => x.Trim()).Where(x => x.Length > 0))
        {
            var m = Regex.Match(p, @"^(\+24|[A-Za-z]\w*)\s*>\s*([A-Za-z]\w*)$");
            if (m.Success)
            {
                var a = m.Groups[1].Value.ToUpperInvariant(); var b = m.Groups[2].Value.ToUpperInvariant();
                var os = Regex.Match(a, @"^OSSD([12])$");
                if (os.Success) o.Ossd.Add((int.Parse(os.Groups[1].Value), b)); else o.Kanal.Add((a, b));
                continue;
            }
            m = Regex.Match(p, @"^(\+24|[A-Za-z]\w*)\s*-\s*(\+24|[A-Za-z]\w*)$");
            if (m.Success) o.Kopru.Add((m.Groups[1].Value.ToUpperInvariant(), m.Groups[2].Value.ToUpperInvariant()));
        }
        return o;
    }

    /// <summary>Tarifin yazım hataları (ürün kartında gösterilir). Boş liste = sorun yok.</summary>
    public static List<string> Hatalar(string tarif, bool reset = false)
    {
        var h = new List<string>();
        foreach (var p in tarif.Split(',', ';').Select(x => x.Trim()).Where(x => x.Length > 0))
            if (!Regex.IsMatch(p, @"^(\+24|[A-Za-z]\w*)\s*[>-]\s*(\+24|[A-Za-z]\w*)$") || (reset && p.Contains('>'))) h.Add(p);
        return h;
    }

    /// <summary>Satırın tel sayısı (sema.html roleGenel ile aynı sayım). Devre tanımlı değilse null.</summary>
    public static int? TelSayisi(JsonObject tarif, string tur, bool manuel)
    {
        var d = J.Oku(tarif, tur);
        if (d.Length == 0) return null;
        var o = Coz(d);
        var pot = new Dictionary<string, int>();
        int n = 0;
        foreach (var (a, b) in o.Kanal) { if (a != "+24" && !pot.ContainsKey(a)) pot[a] = n++; pot[b] = n++; }
        foreach (var (_, b) in o.Ossd) pot[b] = n++;
        void Kopru(string a, string b)
        {
            if (a == "+24" || b == "+24") { pot[a == "+24" ? b : a] = -1; return; }
            bool ha = pot.ContainsKey(a), hb = pot.ContainsKey(b);
            if (!ha && !hb) { pot[a] = pot[b] = n++; }
            else if (ha && !hb) pot[b] = pot[a];
            else if (!ha && hb) pot[a] = pot[b];
        }
        foreach (var (a, b) in o.Kopru) Kopru(a, b);
        var r = Coz(J.Oku(tarif, manuel ? "resetMan" : "resetOto")).Kopru.FirstOrDefault();
        if (r.A != null)
        {
            if (!manuel) Kopru(r.A, r.B);
            else
            {
                if (r.A != "+24" && !pot.ContainsKey(r.A)) pot[r.A] = n++;
                pot[r.B] = n++;
            }
        }
        return n;
    }
}
