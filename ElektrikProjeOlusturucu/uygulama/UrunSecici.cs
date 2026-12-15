using System.Runtime.InteropServices;
using System.Text.Json.Nodes;

namespace ElektrikProjeOlusturucu;

/// <summary>Bir alanın katalogdan hangi ürünleri listeleyeceği ve seçilen ürünün hangi alanlara yazılacağı.</summary>
/// <param name="Kategoriler">Katalog kategorileri; "*" = tüm katalog.</param>
/// <param name="Doldur">(alan, ürün özelliği). Özellik '?' ile başlarsa alan yalnız boşsa yazılır.</param>
public sealed record UrunSecim(string[] Kategoriler, (string Alan, string Ozellik)[] Doldur)
{
    /// <example>UrunSecim.Yap("sigorta", "deger=deger", "tip=markaKod")</example>
    public static UrunSecim Yap(string kategoriler, params string[] doldur) => new(
        kategoriler.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries),
        doldur.Select(d => { var p = d.Split('=', 2); return (p[0].Trim(), p[1].Trim()); }).ToArray());

    public bool Tumu => Kategoriler.Contains("*");

    public IEnumerable<KatalogUrunu> Uygun(IEnumerable<KatalogUrunu> u) => Tumu ? u : u.Where(x => Kategoriler.Contains(x.Kategori));

    /// <summary>Ürün hafızasının adı (katalogda cizim.satir altında). Boşsa hafıza yok.</summary>
    public string HafizaAdi { get; init; } = "";

    /// <summary>Bu ürün seçili satırda hatırlanacak alanlar ve alt diziler (ör. servo: motor, kablo tipleri, CN1 sinyalleri).</summary>
    public string[] Hatirla { get; init; } = Array.Empty<string>();

    public bool HafizaVar => HafizaAdi.Length > 0 && Hatirla.Length > 0;

    /// <summary>Ürün seçilince boşsa sıradaki numarayla doldurulan BMK alanı. OnEk "" = ürün kategorisinden (sigorta → -F, sensör → -B …).</summary>
    public (string Alan, string OnEk)? BmkAlani { get; init; }

    /// <example>U("kontaktör", "kTip=markaKod").Bmk("kBmk", "-K")</example>
    public UrunSecim Bmk(string alan, string onEk = "") => this with { BmkAlani = (alan, onEk) };

    /// <example>U("servo sürücü", "model=kod").Hafiza("servo", "motorTip, gucKabloTip, sinyaller")</example>
    public UrunSecim Hafiza(string ad, string alanlar) => this with
    {
        HafizaAdi = ad,
        Hatirla = alanlar.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
    };

    // Ürünü tanıtan özellikler (marka, değer, kutup tek başına ürünü belirlemez).
    static readonly string[] Tanitan = { "kod", "markaKod", "kodAd", "kodDeger", "tamAd", "stok", "ad" };

    /// <summary>Alandaki metinden katalogdaki ürünü bulur (alana yazılan, ürünü tanıtan özelliğe göre).</summary>
    public KatalogUrunu? Bul(string alan, string metin, IEnumerable<KatalogUrunu> urunler)
    {
        metin = metin.Trim();
        if (metin.Length == 0) return null;
        var oz = Doldur.Where(d => d.Alan == alan).Select(d => d.Ozellik.TrimStart('?')).Where(o => Tanitan.Contains(o)).ToArray();
        if (oz.Length == 0) return null;
        var aday = Uygun(urunler).Where(u => oz.Any(o => string.Equals(u.Ozellik(o), metin, StringComparison.OrdinalIgnoreCase))).ToList();
        return aday.FirstOrDefault(u => u.CizimVar) ?? aday.FirstOrDefault();
    }

    /// <summary>
    /// Satırdan bu ürünün hafızasını çıkarır. Ürün seçilince zaten kendiliğinden gelen değerler (ör. cihaz açıklaması = ürün adı)
    /// hafızaya yazılmaz; yalnız kullanıcının girdiği / değiştirdiği bilgiler kalır.
    /// </summary>
    public JsonObject HafizaCikar(KatalogUrunu urun, JsonObject satir)
    {
        var h = UrunHafizasi.Olustur(Hatirla, satir);
        foreach (var (alan, oz) in Doldur)
            if (h[alan] is JsonValue v && v.TryGetValue<string>(out var s) &&
                string.Equals(s.Trim(), urun.Ozellik(oz.TrimStart('?')).Trim(), StringComparison.Ordinal))
                h.Remove(alan);
        return h;
    }

    /// <summary>Seçilen ürünün yazılacak değerleri. mevcut(alan) alanın şimdiki değerini verir ('?' kuralı için).</summary>
    public IEnumerable<(string Alan, string Deger)> Degerler(KatalogUrunu u, Func<string, string?> mevcut)
    {
        foreach (var (alan, oz) in Doldur)
        {
            bool bosIse = oz.StartsWith('?');
            var d = u.Ozellik(oz.TrimStart('?'));
            if (d.Length == 0) continue;
            if (bosIse && !string.IsNullOrWhiteSpace(mevcut(alan))) continue;
            yield return (alan, d);
        }
    }
}

/// <summary>Alanın altında açılan ürün listesi: arama kutusu + ürünler (değer, ad, marka, kod, stok kodu).</summary>
public sealed class UrunSecici : Form
{
    readonly TextBox _ara = new() { Dock = DockStyle.Top, PlaceholderText = "Ara: değer, kod, marka, stok kodu…   (↓ listeye geç · Enter seç · Esc kapat)", BorderStyle = BorderStyle.FixedSingle };
    readonly ListView _liste = new()
    {
        Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = false,
        HeaderStyle = ColumnHeaderStyle.Nonclickable, BorderStyle = BorderStyle.None, ShowItemToolTips = true
    };
    readonly CheckBox _tumu = new() { Text = "Tüm katalog", AutoSize = true, Margin = new Padding(6, 5, 10, 0) };
    readonly Label _bilgi = new() { AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(0, 7, 12, 0) };
    readonly LinkLabel _serbestLink = new() { Text = "Yazdığımı kullan", AutoSize = true, Margin = new Padding(0, 7, 12, 0), Enabled = false };
    readonly LinkLabel _katalogLink = new() { Text = "Kataloğu düzenle…", AutoSize = true, Margin = new Padding(0, 7, 6, 0) };
    readonly LinkLabel _yeniLink = new() { Text = "Yeni ürün (koddan)…", AutoSize = true, Margin = new Padding(0, 7, 12, 0) };
    readonly UrunSecim _secim;
    readonly string _mevcut;
    readonly Action<KatalogUrunu> _sec;
    readonly Action<string>? _serbest;
    bool _bitti, _ilk = true;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string Arama { get => _ara.Text; set => _ara.Text = value; }
    public ListView Liste => _liste;

    // Liste açıkken alana yeniden tıklamak listeyi kapatır; aynı tıklama listeyi tekrar açmasın.
    static DateTime DisaTiklandi = DateTime.MinValue;
    static Rectangle SonAlan;

    /// <summary>Hücrenin / kutunun altında açar (ekrana sığmazsa üstünde).</summary>
    public static UrunSecici? Ac(Control sahip, Rectangle ekranAlani, UrunSecim secim, string mevcut, Action<KatalogUrunu> sec, Action<string>? serbest)
    {
        if (ekranAlani == SonAlan && (DateTime.UtcNow - DisaTiklandi).TotalMilliseconds < 400) return null;
        SonAlan = ekranAlani;
        var f = new UrunSecici(secim, mevcut, sec, serbest, sahip.Font);
        var ekran = Screen.FromRectangle(ekranAlani).WorkingArea;
        int w = Math.Min(f.Width, ekran.Width);
        int x = Math.Clamp(ekranAlani.Left, ekran.Left, Math.Max(ekran.Left, ekran.Right - w));
        int y = ekranAlani.Bottom;
        if (y + f.Height > ekran.Bottom) y = Math.Max(ekran.Top, ekranAlani.Top - f.Height);
        f.Location = new Point(x, y);
        f.Show(sahip.FindForm());
        f._ara.Focus();
        return f;
    }

    public UrunSecici(UrunSecim secim, string mevcut, Action<KatalogUrunu> sec, Action<string>? serbest, Font? yazi = null)
    {
        _secim = secim; _mevcut = mevcut.Trim(); _sec = sec; _serbest = serbest;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        KeyPreview = true;
        Font = yazi ?? new Font("Segoe UI", 9f);
        Size = new Size(860, 360);
        BackColor = Color.FromArgb(0, 90, 160);
        Padding = new Padding(1);

        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        _liste.Columns.Add("Değer", 95);
        _liste.Columns.Add("Ürün (sistem kartı)", 315);
        _liste.Columns.Add("Marka", 95);
        _liste.Columns.Add("Kod", 150);
        _liste.Columns.Add("Stok kodu", 105);
        _liste.Columns.Add("Kategori", 90);

        var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 28, WrapContents = false, BackColor = Color.FromArgb(245, 246, 248) };
        alt.Controls.AddRange(new Control[] { _tumu, _bilgi, _serbestLink, _yeniLink, _katalogLink });
        ic.Controls.Add(_liste);
        ic.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 2 });
        ic.Controls.Add(_ara);
        ic.Controls.Add(alt);
        Controls.Add(ic);

        _ara.TextChanged += (_, _) => { _serbestLink.Enabled = _serbest != null && _ara.Text.Trim().Length > 0; Listele(); };
        _ara.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Down && _liste.Items.Count > 0)
            {
                int i = _liste.SelectedIndices.Count > 0 ? Math.Min(_liste.SelectedIndices[0] + 1, _liste.Items.Count - 1) : 0;
                Sec(i);
                _liste.Focus();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter) { Tamam(); e.Handled = e.SuppressKeyPress = true; }
        };
        _liste.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { Tamam(); e.Handled = e.SuppressKeyPress = true; } };
        _liste.KeyPress += (_, e) =>
        {
            if (char.IsControl(e.KeyChar)) return;
            _ara.Focus();
            _ara.AppendText(e.KeyChar.ToString());
            e.Handled = true;
        };
        _liste.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left && _liste.GetItemAt(e.X, e.Y) is { } it) { it.Selected = true; Tamam(); } };
        _tumu.CheckedChanged += (_, _) => Listele();
        _serbestLink.LinkClicked += (_, _) => Serbest();
        _katalogLink.LinkClicked += (_, _) =>
        {
            var sahip = Owner;
            Kapat();
            sahip?.BeginInvoke(() => KatalogFormu.Ac(sahip));
        };
        // Listede olmayan ürün: kodu girip veri sayfasından ekler, kaydedince bu alana seçer.
        _yeniLink.LinkClicked += (_, _) =>
        {
            var sahip = Owner;
            var sec = _sec;
            var kategori = _secim.Tumu ? "" : _secim.Kategoriler.FirstOrDefault() ?? "";
            var kod = _ara.Text.Trim();
            Kapat();
            sahip?.BeginInvoke(() =>
            {
                var u = UrunBilgiFormu.Ac(sahip, null, kategori, kod);
                if (u is null) return;
                try { Katalog.UrunKaydet(u); }
                catch (Exception ex) { MessageBox.Show(sahip, "Ürün kataloğa yazılamadı:\n" + ex.Message, "Ürün kataloğu", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                sec(u);
            });
        };
        // Etkinlik başka bir programa geçtiyse (kullanıcı başka pencereye tıkladı) program sonra öne alınmaz.
        Deactivate += (_, _) => { if (!_bitti) { DisaTiklandi = DateTime.UtcNow; Kapat(disariTiklandi: true, baskaUygulama: OndekiSurec() != Environment.ProcessId); } };
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) { Kapat(); e.Handled = true; } };

        if (!_secim.Uygun(Katalog.Urunler).Any()) _tumu.Checked = true; // bu alan için ürün yoksa tüm katalog
        else Listele();
    }

    void Listele()
    {
        var kelimeler = Katalog.Norm(_ara.Text).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var kaynak = _tumu.Checked ? Katalog.Urunler : _secim.Uygun(Katalog.Urunler);
        var liste = kaynak.Where(u => kelimeler.All(k => u.Arama.Contains(k))).ToList();
        _liste.BeginUpdate();
        _liste.Items.Clear();
        foreach (var u in liste.Take(3000))
            _liste.Items.Add(new ListViewItem(new[] { u.Deger, u.CizimVar ? "● " + u.Ad : u.Ad, u.Marka, u.Kod, u.Stok, u.Kategori })
            {
                Tag = u, ToolTipText = u.CizimVar ? "● Bu ürünün çizim bilgisi / hafızası var: seçince satıra gelir." : ""
            });
        _liste.EndUpdate();

        int sec = -1;
        if (_ilk && _mevcut.Length > 0)
        {
            string[] oz = { "markaKod", "kod", "kodDeger", "tamAd", "deger", "ad" };
            for (int i = 0; i < _liste.Items.Count && sec < 0; i++)
            {
                var u = (KatalogUrunu)_liste.Items[i].Tag!;
                if (oz.Any(o => string.Equals(u.Ozellik(o), _mevcut, StringComparison.OrdinalIgnoreCase))) sec = i;
            }
        }
        else if (kelimeler.Length > 0 && _liste.Items.Count > 0) sec = 0;
        _ilk = false;
        if (sec >= 0) Sec(sec);

        var toplam = Katalog.Urunler.Count;
        _bilgi.Text = toplam == 0
            ? "Katalog boş — 'Kataloğu düzenle…' ile malzeme listesi alın"
            : $"{liste.Count} ürün" + (_tumu.Checked ? "" : " (" + string.Join(", ", _secim.Kategoriler) + ")");
    }

    void Sec(int i)
    {
        if (i < 0 || i >= _liste.Items.Count) return;
        _liste.Items[i].Selected = true;
        _liste.Items[i].Focused = true;
        _liste.EnsureVisible(i);
    }

    void Tamam()
    {
        if (_liste.SelectedItems.Count > 0 && _liste.SelectedItems[0].Tag is KatalogUrunu u)
        {
            Kapat();
            _sec(u);
        }
        else Serbest();
    }

    void Serbest()
    {
        var t = _ara.Text.Trim();
        if (_serbest is null || t.Length == 0) return;
        Kapat();
        _serbest(t);
    }

    // Modeless form: Close aynı zamanda Dispose eder.
    // Liste etkin pencereyken kapanırsa Windows bazen başka bir uygulamayı öne alır ve program arkaya düşer;
    // bu yüzden önce sahip pencere etkinleştirilir. Başka uygulamaya tıklanınca (Deactivate) dokunulmaz.
    void Kapat(bool disariTiklandi = false, bool baskaUygulama = false)
    {
        if (_bitti) return;
        _bitti = true;
        var sahip = Owner;
        bool etkindi = !disariTiklandi && ActiveForm == this;
        if (etkindi && sahip is { IsDisposed: false, Visible: true })
        {
            if (sahip.WindowState == FormWindowState.Minimized) sahip.WindowState = FormWindowState.Normal;
            sahip.Activate();
        }
        Close();
        if (!baskaUygulama && sahip is { IsDisposed: false, IsHandleCreated: true }) OndeTut(sahip);
    }

    // Kapanıştan sonraki ~0,6 sn içinde ön plan (kullanıcı bir şeye dokunmadan) başka bir programa geçerse sahibi geri getirir.
    // Windows etkin pencere kapanınca öne alınacak pencereyi bazen başka programdan seçer; bu gecikmeli de olabiliyor.
    static void OndeTut(Form sahip)
    {
        uint basla = SonGirdi();
        int tur = 0;
        var t = new System.Windows.Forms.Timer { Interval = 60 };
        t.Tick += (_, _) =>
        {
            bool bitir = ++tur >= 10 || sahip.IsDisposed || !sahip.Visible || sahip.WindowState == FormWindowState.Minimized || SonGirdi() != basla;
            if (!bitir && OndekiSurec() is var s && s != Environment.ProcessId)
            {
                sahip.Activate();
                bitir = true;
            }
            if (bitir) { t.Stop(); t.Dispose(); }
        };
        t.Start();
    }

    [StructLayout(LayoutKind.Sequential)]
    struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    static uint SonGirdi() { var i = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>() }; return GetLastInputInfo(ref i) ? i.dwTime : 0; }

    /// <summary>Öndeki pencerenin süreç kimliği (yoksa 0).</summary>
    static int OndekiSurec()
    {
        var h = GetForegroundWindow();
        if (h == IntPtr.Zero) return 0;
        GetWindowThreadProcessId(h, out var pid);
        return (int)pid;
    }
}

/// <summary>Ürün kataloğunu düzenler; Excel / CSV malzeme listesinden ürün alır.</summary>
public sealed class KatalogFormu : Form
{
    readonly JsonObject _kok;
    readonly TabloDuzenleyici _tablo;
    readonly TextBox _filtre = new() { Width = 320, PlaceholderText = "Tabloda ara (ör. sigorta 6, pnoz, 5sl6, stok kodu)" };
    readonly Label _bilgi = new() { AutoSize = true, ForeColor = Color.DimGray, Padding = new Padding(10, 4, 0, 0) };
    bool _degisti;

    public static bool Ac(IWin32Window? sahip)
    {
        using var f = new KatalogFormu();
        return f.ShowDialog(sahip) == DialogResult.OK;
    }

    public TabloDuzenleyici Tablo => _tablo;

    public KatalogFormu()
    {
        Text = "Ürün kataloğu";
        Size = new Size(1320, 820);
        MinimumSize = new Size(900, 500);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9f);
        ShowIcon = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        _kok = (JsonObject)Katalog.KokOku().DeepClone();
        _tablo = new TabloDuzenleyici("Ürünler", _kok, "urunler", new[]
        {
            new Alan("kategori", "Kategori", Tur.Secim, Katalog.Kategoriler, 115), new Alan("deger", "Değer", Genislik: 85),
            new Alan("marka", "Marka", Genislik: 105), new Alan("kod", "Üretici kodu", Genislik: 165),
            new Alan("kutup", "Kutup", Tur.Secim, new[] { "1", "1+N", "2", "3", "3+N", "4" }, 55),
            new Alan("ad", "Ürün adı (sistem kartı)", Genislik: 400), new Alan("stok", "Stok kodu", Genislik: 115), new Alan("not", "Not", Genislik: 160)
        }, 600, "Kategori, ürünün hangi alanların listesinde çıkacağını belirler. Değer listede ilk sütundur (ör. C6, 3,5…5 A, 5,5 kW).");
        _tablo.Dock = DockStyle.Fill;
        _tablo.DugmeEkle("Yeni ürün (koddan)…", YeniUrun);
        _tablo.DugmeEkle("Ürün bilgisi / çizim…", UrunBilgisi);
        _tablo.DugmeEkle("Excel / CSV'den al…", Al);
        _tablo.Degisti += (_, _) => _degisti = true;
        _tablo.Izgara.RowHeaderMouseDoubleClick += (_, _) => UrunBilgisi();
        CizimIsaretle();

        var ust = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(6, 4, 6, 0), WrapContents = false };
        ust.Controls.Add(new Label { Text = "Ara:", AutoSize = true, Padding = new Padding(0, 4, 0, 0) });
        ust.Controls.Add(_filtre);
        ust.Controls.Add(_bilgi);
        _filtre.TextChanged += (_, _) => Filtrele();

        var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8, 6, 8, 6) };
        var iptal = new Button { Text = "Vazgeç", Width = 90, DialogResult = DialogResult.Cancel };
        var kaydet = new Button { Text = "Kaydet", Width = 90 };
        kaydet.Click += (_, _) => Kaydet();
        alt.Controls.Add(iptal);
        alt.Controls.Add(kaydet);
        CancelButton = iptal;

        Controls.Add(_tablo);
        Controls.Add(ust);
        Controls.Add(alt);
        BilgiYaz();
        FormClosing += (_, e) =>
        {
            if (DialogResult != DialogResult.OK && _degisti &&
                MessageBox.Show(this, "Katalogdaki değişiklikler kaydedilmedi. Çıkılsın mı?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                e.Cancel = true;
        };
    }

    void BilgiYaz()
    {
        int n = J.Dizi(_kok, "urunler").Count;
        var kaynak = J.Oku(_kok, "kaynak");
        _bilgi.Text = $"{n} ürün · {(File.Exists(Katalog.KullaniciYolu) ? Katalog.KullaniciYolu : "genel katalog (kaydedince programın yanına katalog.json yazılır)")}"
            + (kaynak.Length > 0 ? " · kaynak: " + kaynak + " " + J.Oku(_kok, "guncelleme") : "");
    }

    void Filtrele()
    {
        var g = _tablo.Izgara;
        var kelimeler = Katalog.Norm(_filtre.Text).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (g.IsCurrentCellInEditMode) g.EndEdit();
        g.CurrentCell = null;
        foreach (DataGridViewRow r in g.Rows)
        {
            if (r.IsNewRow) continue;
            var metin = Katalog.Norm(string.Join(" ", r.Cells.Cast<DataGridViewCell>().Select(c => Convert.ToString(c.Value))));
            r.Visible = kelimeler.All(k => metin.Contains(k));
        }
    }

    void Al()
    {
        using var d = new OpenFileDialog { Filter = "Malzeme listesi (*.xlsx;*.csv)|*.xlsx;*.xlsm;*.csv|Tüm dosyalar|*.*", Title = "Malzeme listesi seç (sütunlar: sipariş / stok kodu, marka, sistem kartı / açıklama)" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        KatalogAktarici.Sonuc s;
        try { s = KatalogAktarici.Oku(d.FileName); }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Liste okunamadı:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var ozet = string.Join(", ", s.Urunler.GroupBy(u => u.Kategori).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}"));
        var soru = $"{s.Toplam} kalemden {s.Urunler.Count} ürün sınıflandı:\n{ozet}\n\n{s.Siniflanamayan.Count} kalem elektrik ürünü olarak tanınmadı (matkap, kalem, rekor vb.) ve alınmayacak.\n\n"
            + "Evet: katalog silinip bu liste yazılsın\nHayır: mevcut kataloğa eklensin (aynı stok kodu atlanır)";
        var r = MessageBox.Show(this, soru, "Malzeme listesinden al", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (r == DialogResult.Cancel) return;
        _tablo.Kaydet();
        // Katalog yeniden yazılsa da ürünlerin çizim bilgisi / hafızası (aynı ürün) korunur.
        var cizimler = J.Dizi(_kok, "urunler").OfType<JsonObject>().Select(KatalogUrunu.Oku).Where(u => u.CizimVar)
            .GroupBy(u => u.Anahtar).ToDictionary(g => g.Key, g => g.First().Cizim!);
        if (r == DialogResult.Yes) _kok["urunler"] = new JsonArray();
        var yeni = s.Urunler.Select(u => cizimler.TryGetValue(u.Anahtar, out var c) ? u with { Cizim = c } : u);
        int eklenen = Katalog.Birlestir(_kok, yeni, Path.GetFileName(d.FileName));
        _tablo.Baglan(_kok);
        _degisti = true;
        Filtrele();
        CizimIsaretle();
        BilgiYaz();
        MessageBox.Show(this, $"{eklenen} ürün eklendi. Kaydet'e basınca katalog programın yanına (katalog.json) yazılır.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ---------------- yeni ürün / ürün bilgisi ----------------
    void YeniUrun()
    {
        var u = UrunBilgiFormu.Ac(this, null, "", _filtre.Text.Trim());
        if (u is null) return;
        _tablo.Kaydet();
        var dizi = J.Dizi(_kok, "urunler");
        int i = dizi.OfType<JsonObject>().ToList().FindIndex(o => KatalogUrunu.Oku(o).Anahtar == u.Anahtar);
        if (i >= 0) dizi[i] = u.Json();
        else { dizi.Add(u.Json()); i = dizi.Count - 1; }
        Yenile(i);
    }

    void UrunBilgisi()
    {
        var g = _tablo.Izgara;
        if (g.CurrentCell is null || g.Rows[g.CurrentCell.RowIndex].IsNewRow)
        {
            MessageBox.Show(this, "Önce tablodan bir ürün seçin.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        int satir = g.CurrentCell.RowIndex;
        _tablo.Kaydet();
        if (g.Rows[satir].Tag is not JsonObject o) return;
        var dizi = J.Dizi(_kok, "urunler");
        int i = dizi.IndexOf(o);
        var u = UrunBilgiFormu.Ac(this, KatalogUrunu.Oku(o));
        if (u is null || i < 0) return;
        dizi[i] = u.Json();
        Yenile(i);
    }

    void Yenile(int secilecek)
    {
        _tablo.Baglan(_kok);
        _degisti = true;
        Filtrele();
        CizimIsaretle();
        BilgiYaz();
        var g = _tablo.Izgara;
        if (secilecek >= 0 && secilecek < g.Rows.Count && g.Rows[secilecek].Visible)
        {
            g.CurrentCell = g.Rows[secilecek].Cells[0];
            try { g.FirstDisplayedScrollingRowIndex = secilecek; } catch (InvalidOperationException) { /* görünür alan küçük */ }
        }
    }

    // Çizim bilgisi / hafızası olan ürünlerin satır başında ● işareti
    void CizimIsaretle()
    {
        foreach (DataGridViewRow r in _tablo.Izgara.Rows)
        {
            if (r.IsNewRow) continue;
            bool var_ = r.Tag is JsonObject o && o["cizim"] is JsonObject { Count: > 0 };
            r.HeaderCell.Value = var_ ? "●" : null;
            r.HeaderCell.ToolTipText = var_ ? "Çizim bilgisi / hafıza var (çift tıklayın)" : "Ürün bilgisi için çift tıklayın";
        }
    }

    void Kaydet()
    {
        _tablo.Kaydet();
        try
        {
            var a = new JsonArray();
            foreach (var u in Katalog.Sirala(J.Dizi(_kok, "urunler").OfType<JsonObject>().Select(KatalogUrunu.Oku))) a.Add(u.Json());
            _kok["urunler"] = a;
            Katalog.Kaydet(_kok);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Katalog kaydedilemedi:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}
