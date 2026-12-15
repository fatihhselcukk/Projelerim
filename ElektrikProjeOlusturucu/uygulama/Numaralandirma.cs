using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

/// <summary>
/// Kablo (-W) ve tel numaralarını kullanıcının verdiği başlangıç numarasından yeniden sıralar.
/// Sıra: önce Kablolar / Teller listesindeki sıra, sonra listede olmayıp şemada geçenler (bölüm = sayfa sırasıyla).
/// Aynı numara projede nerede geçiyorsa (motor, servo, güvenlik, ağ, notlar …) birlikte değişir.
/// </summary>
public static class Numaralandirma
{
    public sealed record Ayar(bool Kablo, int KabloBaslangic, bool KabloBosDoldur, bool Tel, int TelBaslangic);

    public sealed class Rapor
    {
        public List<(string Eski, string Yeni)> Kablolar { get; } = new();
        public List<(string Alan, string Yeni)> DoldurulanKablolar { get; } = new();
        public List<(string Eski, string Yeni)> Teller { get; } = new();
        public int DegisenKablo => Kablolar.Count(x => x.Eski != x.Yeni) + DoldurulanKablolar.Count;
        public int DegisenTel => Teller.Count(x => x.Eski != x.Yeni);
        public string Ozet()
        {
            var p = new List<string>();
            if (Kablolar.Count + DoldurulanKablolar.Count > 0)
            {
                var hepsi = Kablolar.Select(k => k.Yeni).Concat(DoldurulanKablolar.Select(d => d.Yeni)).ToList();
                p.Add($"{hepsi.Count} kablo {hepsi[0]} … {hepsi[^1]}" + (DoldurulanKablolar.Count > 0 ? $" ({DoldurulanKablolar.Count} boş alana numara verildi)" : ""));
            }
            if (Teller.Count > 0) p.Add($"{Teller.Count} tel {Teller[0].Yeni} … {Teller[^1].Yeni}");
            return p.Count == 0 ? "Numaralandırılacak kablo / tel bulunamadı." : "Numaralandırıldı: " + string.Join("; ", p);
        }
    }

    public const string KabloOnEki = "-W";
    static readonly Regex KabloRe = new(@"(?<![A-Za-z0-9])-W(\d+)(?!\d)", RegexOptions.CultureInvariant);
    // Tel numarası: tek başına duran tamsayı (X0.1, +24, 24V, L1, -X5:3 içindeki sayılar değil).
    static readonly Regex TelRe = new(@"(?<![\w.+\-/:])\d+(?![\w.:])", RegexOptions.CultureInvariant);

    // (bölüm, dizi mi, alanlar) — şema sayfa sırasına yakın.
    static readonly (string Yol, bool Dizi, string[] Alanlar)[] KabloAlanlari =
    {
        ("besleme", false, new[] { "girisKablo" }),
        ("devreler", true, new[] { "kablo" }),
        ("motorlar", true, new[] { "kablo" }),
        ("servolar", true, new[] { "gucKablo", "enkKablo", "cn1Kablo" }),
        ("guvenlik", true, new[] { "kablo" }),
        ("network", true, new[] { "kablo" }),
        ("valfAdasi", false, new[] { "gucKablo" }),
        ("remote", true, new[] { "kablo" }),
    };

    static readonly (string Yol, bool Dizi, string[] Alanlar)[] TelAlanlari =
    {
        ("teller", true, new[] { "no" }),
        ("besleme", false, new[] { "telGiris", "telSalter", "telBara" }),
        ("devreler", true, new[] { "tel", "telRole" }),
        ("motorlar", true, new[] { "tel1", "tel2" }),
        ("servolar", true, new[] { "tel" }),
        ("guvenlik", true, new[] { "teller" }),
        ("plcIn", true, new[] { "tel" }),
        ("plcOut", true, new[] { "tel" }),
        ("terminals", true, new[] { "tel" }),
    };

    static IEnumerable<JsonObject> Nesneler(JsonObject p, string yol, bool dizi) =>
        dizi ? (p[yol] as JsonArray)?.OfType<JsonObject>() ?? Enumerable.Empty<JsonObject>()
             : p[yol] is JsonObject o ? new[] { o } : Enumerable.Empty<JsonObject>();

    static IEnumerable<(JsonObject Nesne, string Alan)> Alanlar(JsonObject p, (string Yol, bool Dizi, string[] Alanlar)[] tanim)
    {
        foreach (var (yol, dizi, alanlar) in tanim)
            foreach (var n in Nesneler(p, yol, dizi))
                foreach (var a in alanlar) yield return (n, a);
    }

    // Projedeki tüm metin değerleri (kablo adı notlarda, nereden / nereye sütunlarında da geçebilir).
    static IEnumerable<(JsonNode Ebeveyn, string? Anahtar, int Sira, string Metin)> Metinler(JsonNode? n)
    {
        switch (n)
        {
            case JsonObject o:
                foreach (var kv in o.ToList())
                {
                    if (kv.Value is JsonValue v && v.TryGetValue<string>(out var s)) yield return (o, kv.Key, -1, s);
                    else foreach (var x in Metinler(kv.Value)) yield return x;
                }
                break;
            case JsonArray a:
                for (int i = 0; i < a.Count; i++)
                {
                    if (a[i] is JsonValue v && v.TryGetValue<string>(out var s)) yield return (a, null, i, s);
                    else foreach (var x in Metinler(a[i])) yield return x;
                }
                break;
        }
    }

    static void MetinYaz(JsonNode ebeveyn, string? anahtar, int sira, string metin)
    {
        if (ebeveyn is JsonObject o && anahtar != null) o[anahtar] = metin;
        else if (ebeveyn is JsonArray a) a[sira] = metin;
    }

    /// <summary>Numaralandırmayı projeye uygular (önizleme için kopyası üzerinde çağırın).</summary>
    public static Rapor Uygula(JsonObject p, Ayar ayar)
    {
        var rapor = new Rapor();
        if (ayar.Kablo) KabloNumarala(p, ayar, rapor);
        if (ayar.Tel) TelNumarala(p, ayar.TelBaslangic, rapor);
        var n = J.Nesne(p, "numaralandirma");
        if (ayar.Kablo) n["kabloBaslangic"] = ayar.KabloBaslangic.ToString();
        if (ayar.Tel) n["telBaslangic"] = ayar.TelBaslangic.ToString();
        return rapor;
    }

    static void KabloNumarala(JsonObject p, Ayar ayar, Rapor rapor)
    {
        var sira = new List<string>();          // eski kablo adları, numara sırasıyla
        var gorulen = new HashSet<string>();
        void Ekle(string metin) { foreach (Match m in KabloRe.Matches(metin)) if (gorulen.Add(m.Value)) sira.Add(m.Value); }

        // 1) Kablolar listesi; boş satır sırası korunur (yer tutucu).
        var liste = Nesneler(p, "cables", true).ToList();
        var bosListe = new Dictionary<JsonObject, string>();
        foreach (var c in liste)
        {
            var bmk = J.Oku(c, "bmk");
            if (bmk.Trim().Length == 0 && ayar.KabloBosDoldur && c.Any(kv => kv.Key != "bmk" && J.Oku(c, kv.Key).Trim().Length > 0))
            {
                var yer = "\u0001bos" + bosListe.Count;
                bosListe[c] = yer;
                sira.Add(yer);
            }
            else Ekle(bmk);
        }
        // 2) Şemadaki kablo alanları, 3) projenin geri kalanı (notlar vb.).
        foreach (var (o, a) in Alanlar(p, KabloAlanlari)) Ekle(J.Oku(o, a));
        foreach (var t in Metinler(p)) Ekle(t.Metin);

        // 4) Boş motor / servo kablo alanları en sona.
        var bosAlan = new List<(JsonObject Nesne, string Alan, string Etiket)>();
        if (ayar.KabloBosDoldur)
        {
            foreach (var m in Nesneler(p, "motorlar", true))
                if (J.Oku(m, "bmk").Length > 0 && J.Oku(m, "kablo").Trim().Length == 0) bosAlan.Add((m, "kablo", J.Oku(m, "bmk") + " kablo"));
            foreach (var v in Nesneler(p, "servolar", true))
            {
                if (J.Oku(v, "bmk").Length == 0) continue;
                if (J.Oku(v, "gucKablo").Trim().Length == 0) bosAlan.Add((v, "gucKablo", J.Oku(v, "bmk") + " güç kablosu"));
                if (J.Oku(v, "enkKablo").Trim().Length == 0) bosAlan.Add((v, "enkKablo", J.Oku(v, "bmk") + " enkoder kablosu"));
                if (J.Oku(v, "cn1Kablo").Trim().Length == 0 && v["sinyaller"] is JsonArray { Count: > 0 }) bosAlan.Add((v, "cn1Kablo", J.Oku(v, "bmk") + " CN1 kablosu"));
            }
        }

        var esleme = new Dictionary<string, string>();
        int no = ayar.KabloBaslangic;
        foreach (var eski in sira)
        {
            var yeni = KabloOnEki + no++;
            esleme[eski] = yeni;
            if (!eski.StartsWith('\u0001')) rapor.Kablolar.Add((eski, yeni));
        }
        if (esleme.Count > 0)
            foreach (var t in Metinler(p).ToList())
            {
                var y = KabloRe.Replace(t.Metin, m => esleme.TryGetValue(m.Value, out var v) ? v : m.Value);
                if (y != t.Metin) MetinYaz(t.Ebeveyn, t.Anahtar, t.Sira, y);
            }
        foreach (var (c, yer) in bosListe)
        {
            c["bmk"] = esleme[yer];
            rapor.DoldurulanKablolar.Add(("Kablo listesi: " + Kisalt(J.Oku(c, "nereden") + " → " + J.Oku(c, "nereye")), esleme[yer]));
        }
        foreach (var (o, a, etiket) in bosAlan)
        {
            var yeni = KabloOnEki + no++;
            o[a] = yeni;
            rapor.DoldurulanKablolar.Add((etiket, yeni));
        }
    }

    static readonly Regex Ayrac = new(@"[,;\s]+");

    // 3 fazlı beslemede teller faz başınadır (şema ile aynı kural): şalter çıkışı tek sayıysa üç numaraya açılır ("1" → "1, 2, 3");
    // giriş ve bara alanı faz başına liste değilse şemada görünmez, numara harcamasın.
    static List<(JsonObject Nesne, string Alan)> TelAlanlariHazirla(JsonObject p)
    {
        var alanlar = Alanlar(p, TelAlanlari).ToList();
        if (p["besleme"] is JsonObject b && J.Oku(b, "faz").Trim() == "3")
        {
            string[] Parca(string a) => Ayrac.Split(J.Oku(b, a).Trim()).Where(x => x.Length > 0).ToArray();
            var s = Parca("telSalter");
            if (s.Length == 1 && int.TryParse(s[0], out var n)) b["telSalter"] = $"{n}, {n + 1}, {n + 2}";
            alanlar.RemoveAll(x => x.Nesne == b && x.Alan is "telGiris" or "telBara" && Parca(x.Alan).Length < 3);
        }
        return alanlar;
    }

    static void TelNumarala(JsonObject p, int baslangic, Rapor rapor)
    {
        var sira = new List<string>();
        var gorulen = new HashSet<string>();
        var alanlar = TelAlanlariHazirla(p);
        foreach (var (o, a) in alanlar)
            foreach (Match m in TelRe.Matches(J.Oku(o, a)))
                if (m.Value.TrimStart('0').Length > 0 && gorulen.Add(m.Value)) sira.Add(m.Value); // "0" = 0 V, değişmez

        var esleme = new Dictionary<string, string>();
        int no = baslangic;
        foreach (var eski in sira) { var yeni = (no++).ToString(); esleme[eski] = yeni; rapor.Teller.Add((eski, yeni)); }
        if (esleme.Count == 0) return;
        foreach (var (o, a) in alanlar)
        {
            if (o[a] is not JsonValue) continue;
            var s = J.Oku(o, a);
            var y = TelRe.Replace(s, m => esleme.TryGetValue(m.Value, out var v) ? v : m.Value);
            if (y != s) o[a] = y;
        }
    }

    static string Kisalt(string s) => s.Length > 60 ? s[..57] + "…" : s;

    /// <summary>Projenin tel alanlarındaki en büyük tel numarası (3 fazda tek sayılı şalter çıkışı üç tel sayılır). haric dizisindeki satırlar atlanır.</summary>
    public static int EnBuyukTel(JsonObject p, JsonNode? haric)
    {
        int max = 0;
        var b = p["besleme"] as JsonObject;
        bool uc = b != null && J.Oku(b, "faz").Trim() == "3";
        foreach (var (o, a) in Alanlar(p, TelAlanlari))
        {
            if (haric is JsonArray h && h.Contains(o)) continue;
            var eslesen = TelRe.Matches(J.Oku(o, a));
            foreach (Match m in eslesen)
                if (int.TryParse(m.Value, out var v))
                    max = Math.Max(max, uc && ReferenceEquals(o, b) && a == "telSalter" && eslesen.Count == 1 ? v + 2 : v);
        }
        return max;
    }

    /// <summary>Metinlerdeki en büyük tel numarası (ekrandaki tel sütunları için).</summary>
    public static int EnBuyukTel(IEnumerable<string> metinler)
    {
        int max = 0;
        foreach (var s in metinler)
            foreach (Match m in TelRe.Matches(s))
                if (int.TryParse(m.Value, out var v)) max = Math.Max(max, v);
        return max;
    }

    /// <summary>Projedeki kablo numaralarının en küçüğü (başlangıç önerisi için); yoksa 1.</summary>
    public static int EnKucukKablo(JsonObject p)
    {
        var nolar = Metinler(p).SelectMany(t => KabloRe.Matches(t.Metin).Select(m => int.TryParse(m.Groups[1].Value, out var v) ? v : int.MaxValue)).ToList();
        return nolar.Count == 0 ? 1 : Math.Min(nolar.Min(), 99999);
    }
}

/// <summary>Kablo ve tel başlangıç numarası; önizlemede eski → yeni listesi görünür.</summary>
public sealed class NumaralandirmaFormu : Form
{
    readonly JsonObject _proje;
    readonly CheckBox _kablo = new() { Text = "Kablo numaralarını (-W) yeniden sırala", AutoSize = true, Checked = true };
    readonly NumericUpDown _kabloBas = new() { Minimum = 0, Maximum = 99999, Width = 80 };
    readonly CheckBox _kabloBos = new() { Text = "Boş kablo alanlarına da numara ver (kablo listesi, motor ve servo satırları)", AutoSize = true, Checked = true };
    readonly CheckBox _tel = new() { Text = "Tel numaralarını yeniden sırala", AutoSize = true };
    readonly NumericUpDown _telBas = new() { Minimum = 1, Maximum = 99999, Width = 80 };
    readonly ListView _onizleme = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HeaderStyle = ColumnHeaderStyle.Nonclickable };
    readonly Label _ozet = new() { Dock = DockStyle.Top, Height = 24, ForeColor = Color.FromArgb(0, 70, 130), Padding = new Padding(2, 4, 0, 0) };

    public Numaralandirma.Rapor? Sonuc { get; private set; }

    public static Numaralandirma.Rapor? Ac(IWin32Window sahip, JsonObject proje)
    {
        using var f = new NumaralandirmaFormu(proje);
        return f.ShowDialog(sahip) == DialogResult.OK ? f.Sonuc : null;
    }

    public NumaralandirmaFormu(JsonObject proje)
    {
        _proje = proje;
        Text = "Kablo ve tel numaralandırma";
        Size = new Size(760, 640);
        MinimumSize = new Size(620, 480);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9f);
        ShowIcon = false; ShowInTaskbar = false; MinimizeBox = false; MaximizeBox = false;

        var ayar = proje["numaralandirma"] as JsonObject;
        _kabloBas.Value = int.TryParse(J.Oku(ayar, "kabloBaslangic"), out var kb) ? Math.Clamp(kb, 0, 99999) : Numaralandirma.EnKucukKablo(proje);
        _telBas.Value = int.TryParse(J.Oku(ayar, "telBaslangic"), out var tb) ? Math.Clamp(tb, 1, 99999) : 1;

        var ust = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, Padding = new Padding(10, 8, 10, 0) };
        FlowLayoutPanel Satir(params Control[] c) { var f = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 2, 0, 2) }; f.Controls.AddRange(c); return f; }
        Label Yazi(string s, bool gri = false) => new() { Text = s, AutoSize = true, Padding = new Padding(0, 5, 4, 0), ForeColor = gri ? Color.DimGray : SystemColors.ControlText };
        ust.Controls.Add(Satir(_kablo));
        ust.Controls.Add(Satir(Yazi("      Başlangıç numarası:  " + Numaralandirma.KabloOnEki), _kabloBas, Yazi("Sıra: Kablolar listesindeki sıra, sonra listede olmayıp şemada geçenler.", true)));
        ust.Controls.Add(Satir(Yazi("      "), _kabloBos));
        ust.Controls.Add(Satir(_tel));
        ust.Controls.Add(Satir(Yazi("      Başlangıç numarası:"), _telBas, Yazi("Yalnız sayı olan teller değişir; N, PE, +24, 0 ve PLC adresli teller (X0.1 …) aynı kalır.", true)));

        _onizleme.Columns.Add("Tür", 70);
        _onizleme.Columns.Add("Eski / yer", 360);
        _onizleme.Columns.Add("Yeni", 110);
        var orta = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 6, 10, 0) };
        orta.Controls.Add(_onizleme);
        orta.Controls.Add(_ozet);

        var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8, 6, 8, 6) };
        var iptal = new Button { Text = "Vazgeç", Width = 90, DialogResult = DialogResult.Cancel };
        var tamam = new Button { Text = "Uygula", Width = 90 };
        tamam.Click += (_, _) =>
        {
            Sonuc = Numaralandirma.Uygula(_proje, AyarAl());
            DialogResult = DialogResult.OK;
        };
        alt.Controls.Add(iptal);
        alt.Controls.Add(tamam);
        CancelButton = iptal;
        AcceptButton = tamam;

        Controls.Add(orta);
        Controls.Add(ust);
        Controls.Add(alt);

        foreach (var c in new Control[] { _kablo, _kabloBos, _tel }) ((CheckBox)c).CheckedChanged += (_, _) => Onizle();
        _kabloBas.ValueChanged += (_, _) => Onizle();
        _telBas.ValueChanged += (_, _) => Onizle();
        Onizle();
    }

    Numaralandirma.Ayar AyarAl() => new(_kablo.Checked, (int)_kabloBas.Value, _kabloBos.Checked, _tel.Checked, (int)_telBas.Value);

    // Önizleme projenin kopyası üzerinde: Vazgeç'te proje hiç değişmez.
    void Onizle()
    {
        _kabloBas.Enabled = _kabloBos.Enabled = _kablo.Checked;
        _telBas.Enabled = _tel.Checked;
        var r = Numaralandirma.Uygula((JsonObject)_proje.DeepClone(), AyarAl());
        _onizleme.BeginUpdate();
        _onizleme.Items.Clear();
        foreach (var (e, y) in r.Kablolar) _onizleme.Items.Add(new ListViewItem(new[] { "Kablo", e, y }) { ForeColor = e == y ? Color.Gray : SystemColors.WindowText });
        foreach (var (a, y) in r.DoldurulanKablolar) _onizleme.Items.Add(new ListViewItem(new[] { "Kablo", "(boş) " + a, y }) { ForeColor = Color.FromArgb(0, 110, 40) });
        foreach (var (e, y) in r.Teller) _onizleme.Items.Add(new ListViewItem(new[] { "Tel", e, y }) { ForeColor = e == y ? Color.Gray : SystemColors.WindowText });
        _onizleme.EndUpdate();
        _ozet.Text = (r.Kablolar.Count + r.DoldurulanKablolar.Count + r.Teller.Count) == 0
            ? "Seçili türde numaralandırılacak bir şey yok."
            : $"Değişecek: {r.DegisenKablo} kablo, {r.DegisenTel} tel (gri satırlar aynı kalır).";
    }
}
