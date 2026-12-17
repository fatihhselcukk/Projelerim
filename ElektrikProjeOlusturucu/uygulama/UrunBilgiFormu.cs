using System.Diagnostics;
using System.Text.Json.Nodes;

namespace ElektrikProjeOlusturucu;

/// <summary>
/// Yeni ürün ekleme / ürün bilgisini düzenleme. Üretici kodu girilince veri sayfası ya da kılavuz bulunur
/// (bilinen üreticilerden doğrudan indirilir; olmazsa tarayıcıda açılır ve İndirilenler klasörüne inen PDF kendiliğinden okunur)
/// ve bilgiler yerelde, kurallarla çıkarılır. Kullanıcı kontrol edip kaydeder; kaydedilen uçlar, teknik bilgiler ve hafıza ürüne bağlı kalır.
/// </summary>
public sealed class UrunBilgiFormu : Form
{
    readonly TextBox _kod = new() { Width = 210, PlaceholderText = "ör. 3RV2011-1JA10, HDR-30-24" };
    readonly TextBox _marka = new() { Width = 130 };
    readonly ComboBox _kategori = new() { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox _deger = new() { Dock = DockStyle.Fill };
    readonly ComboBox _kutup = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown };
    readonly TextBox _ad = new() { Dock = DockStyle.Fill };
    readonly TextBox _stok = new() { Dock = DockStyle.Fill };
    readonly TextBox _not = new() { Dock = DockStyle.Fill };
    readonly TextBox _belge = new() { Dock = DockStyle.Fill, ReadOnly = true, BackColor = SystemColors.Window };
    readonly DataGridView _teknik = Izgara(("ad", "Özellik", 220), ("deger", "Değer", 300));
    readonly DataGridView _uclar = Izgara(("uc", "Uç", 90), ("ad", "Açıklama", 380));
    readonly DataGridView _pinler = Izgara(("pin", "Pin", 60), ("ad", "Sinyal", 130), ("aciklama", "Açıklama", 360));
    readonly TextBox _metin = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Font = new Font("Consolas", 9f), BackColor = SystemColors.Window };
    readonly Label _hafiza = new() { Dock = DockStyle.Fill, Padding = new Padding(6), ForeColor = Color.FromArgb(40, 40, 40) };
    readonly Label _durum = new() { Dock = DockStyle.Fill, AutoEllipsis = true, Padding = new Padding(2, 5, 0, 0) };
    readonly LinkLabel _durdur = new() { Text = "İzlemeyi durdur", AutoSize = true, Visible = false, Padding = new Padding(0, 5, 8, 0) };
    readonly Button _bul = new() { Text = "İnternetten bul", AutoSize = true };
    readonly Button _pdf = new() { Text = "PDF seç…", AutoSize = true };
    readonly Button _link = new() { Text = "Link…", AutoSize = true };
    readonly Button _cn1 = new() { Text = "Servo CN1 hafızasına yaz", AutoSize = true };
    readonly System.Windows.Forms.Timer _izleme = new() { Interval = 1500 };
    // Güvenlik rölesi bağlantı tarifi (GuvenlikBaglanti): şema röleyi bundan çizer
    readonly TextBox _bAcil1 = Kutu("ör. S11>S12, S21-S22"), _bAcil2 = Kutu("ör. S11>S12, S21>S22   ya da   X1>I1, X2>I2"), _bBariyer = Kutu("ör. OSSD1>I1, OSSD2>I2"),
        _bResetOto = Kutu("ör. R1-S1   ya da   S12-S34"), _bResetMan = Kutu("ör. +24-S1   ya da   S12-S34"), _bKaynak = Kutu("ör. veri sayfası s.5 bağlantı şeması");
    readonly CheckBox _bDogru = new() { Text = "Veri sayfasındaki bağlantı şemasıyla karşılaştırdım, doğru (şemadaki 'doğrulanmadı' uyarısı kalkar)", AutoSize = true, Margin = new Padding(0, 6, 12, 0) };
    readonly Button _bOner = new() { Text = "Uçlardan öner", AutoSize = true };
    string? _otoBaglanti;
    static TextBox Kutu(string ornek) => new() { Dock = DockStyle.Fill, PlaceholderText = ornek };
    readonly string? _eskiAnahtar;
    JsonObject _cizim;
    DateTime _izlemeBasi;
    readonly HashSet<string> _gorulen = new(StringComparer.OrdinalIgnoreCase);
    bool _okunuyor;
    // Belgeden kendiliğinden yazılan değerler: kullanıcı değiştirmediyse sonraki belge okumasında yenisiyle değişir
    // (ör. önce boş web sayfası okunup sonra PDF verilince eski yanlış ad kalmasın).
    readonly Dictionary<Control, string> _oto = new();
    string? _otoUclar, _sonMetin;
    bool _kategoriYaziliyor;

    public KatalogUrunu? Sonuc { get; private set; }

    /// <summary>Yeni ürün (mevcut = null) ya da var olanı düzenler. Kaydedilirse ürünü döndürür (kataloğa yazmak çağıranın işi).</summary>
    public static KatalogUrunu? Ac(IWin32Window? sahip, KatalogUrunu? mevcut, string kategori = "", string kod = "")
    {
        using var f = new UrunBilgiFormu(mevcut, kategori, kod);
        return f.ShowDialog(sahip) == DialogResult.OK ? f.Sonuc : null;
    }

    static DataGridView Izgara(params (string Ad, string Baslik, int Genislik)[] sutunlar)
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill, AllowUserToAddRows = true, AllowUserToDeleteRows = true, RowHeadersWidth = 28, BackgroundColor = SystemColors.Window,
            BorderStyle = BorderStyle.FixedSingle, AllowUserToResizeRows = false, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        };
        foreach (var (ad, baslik, w) in sutunlar) g.Columns.Add(new DataGridViewTextBoxColumn { Name = ad, HeaderText = baslik, Width = w, SortMode = DataGridViewColumnSortMode.NotSortable });
        return g;
    }

    public UrunBilgiFormu(KatalogUrunu? mevcut, string kategori = "", string kod = "")
    {
        Text = mevcut is null ? "Yeni ürün — veri sayfasından" : "Ürün bilgisi — " + mevcut.MarkaKod;
        Size = new Size(1080, 760);
        MinimumSize = new Size(860, 600);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9f);
        ShowIcon = false; ShowInTaskbar = false; MinimizeBox = false;
        _eskiAnahtar = mevcut?.Anahtar;
        _cizim = mevcut?.Cizim is { } c ? (JsonObject)c.DeepClone() : new JsonObject();

        _kategori.Items.AddRange(Katalog.Kategoriler);
        _kutup.Items.AddRange(new object[] { "", "1", "1+N", "2", "3", "3+N", "4" });

        // ---- üst: kod, marka, kategori, belge düğmeleri ----
        var ust = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, WrapContents = false, Padding = new Padding(8, 6, 8, 0) };
        Label L(string s) => new() { Text = s, AutoSize = true, Padding = new Padding(6, 5, 0, 0) };
        ust.Controls.AddRange(new Control[] { L("Üretici kodu:"), _kod, L("Marka:"), _marka, L("Kategori:"), _kategori, _bul, _pdf, _link });
        foreach (var b in new[] { _bul, _pdf, _link }) b.Margin = new Padding(6, 0, 0, 0);
        var durumSatiri = new TableLayoutPanel { Dock = DockStyle.Top, Height = 28, ColumnCount = 2, Padding = new Padding(10, 0, 8, 0) };
        durumSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        durumSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        durumSatiri.Controls.Add(_durum, 0, 0);
        durumSatiri.Controls.Add(_durdur, 1, 0);

        // ---- alanlar ----
        var alanlar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 128, ColumnCount = 4, Padding = new Padding(8, 4, 8, 0) };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (int i = 0; i < 4; i++) alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        void A(string baslik, Control k, int sutun, int satir, int yayil = 1)
        {
            alanlar.Controls.Add(new Label { Text = baslik, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, sutun, satir);
            alanlar.Controls.Add(k, sutun + 1, satir);
            if (yayil > 1) alanlar.SetColumnSpan(k, yayil);
        }
        A("Değer (listede ilk)", _deger, 0, 0); A("Kutup", _kutup, 2, 0);
        A("Ürün adı", _ad, 0, 1, 3);
        A("Stok kodu", _stok, 0, 2); A("Not", _not, 2, 2);
        var belgePanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = new Padding(0) };
        belgePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        belgePanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var belgeAc = new Button { Text = "Aç", AutoSize = true, Margin = new Padding(4, 0, 0, 0) };
        belgeAc.Click += (_, _) => BelgeAc();
        belgePanel.Controls.Add(_belge, 0, 0);
        belgePanel.Controls.Add(belgeAc, 1, 0);
        A("Veri sayfası", belgePanel, 0, 3, 3);

        // ---- sekmeler ----
        var sekme = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 4) };
        TabPage S(string baslik, Control ic, string? aciklama = null, Control? alt = null)
        {
            var p = new TabPage(baslik) { Padding = new Padding(6) };
            p.Controls.Add(ic);
            if (alt != null) { alt.Dock = DockStyle.Bottom; p.Controls.Add(alt); }
            if (aciklama != null) p.Controls.Add(new Label { Text = aciklama, Dock = DockStyle.Top, Height = 22, ForeColor = Color.DimGray });
            return p;
        }
        var pinAlt = new FlowLayoutPanel { Height = 34, Padding = new Padding(0, 4, 0, 0) };
        pinAlt.Controls.Add(_cn1);
        pinAlt.Controls.Add(new Label { Text = "Servo sürücüyü seçince CN1 sinyal tablosu bu listeyle dolar (yön, PLC ve renk sütunlarını projede tamamlayın).", AutoSize = true, ForeColor = Color.DimGray, Padding = new Padding(6, 6, 0, 0) });
        var hafizaAlt = new FlowLayoutPanel { Height = 34, Padding = new Padding(0, 4, 0, 0) };
        var hafizaSil = new Button { Text = "Hafızayı sil", AutoSize = true };
        hafizaSil.Click += (_, _) => { _cizim.Remove("satir"); HafizaYaz(); };
        hafizaAlt.Controls.Add(hafizaSil);
        sekme.TabPages.Add(S("Teknik bilgiler", _teknik, "Veri sayfasından okunan değerler. Kontrol edin; yanlış olanı düzeltin ya da silin."));
        sekme.TabPages.Add(S("Bağlantı uçları", _uclar, "Cihazın bağlantı uçları (ör. A1, A2, 13-14, S11 …). Belgede bulunan aday uçlar listelenir."));
        var bag = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true, Padding = new Padding(2, 6, 2, 0) };
        bag.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
        bag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        void B(string ad, Control k)
        {
            bag.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            bag.Controls.Add(new Label { Text = ad, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft });
            bag.Controls.Add(k);
        }
        B("Acil stop, tek kanal (acilstop1)", _bAcil1);
        B("Acil stop, iki kanal (acilstop2)", _bAcil2);
        B("Bariyer / ışık perdesi (bariyer)", _bBariyer);
        B("Otomatik reset (köprü)", _bResetOto);
        B("Manuel reset butonu (arası)", _bResetMan);
        B("Kaynak", _bKaynak);
        var bagAlt = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = new Padding(0, 6, 0, 0) };
        bagAlt.Controls.Add(_bDogru);
        bagAlt.Controls.Add(_bOner);
        bag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        bag.Controls.Add(bagAlt);
        bag.SetColumnSpan(bagAlt, 2);
        bag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var bagYardim = new Label
        {
            AutoSize = true, MaximumSize = new Size(900, 0), ForeColor = Color.FromArgb(60, 60, 60), Margin = new Padding(0, 10, 0, 0),
            Text = "Yazım:  S11>S12 = S11 → acil stop NC kontağı → S12   (+24>S12: kanal +24 V'den başlar)\r\n" +
                   "            OSSD1>I1 = bariyerin OSSD1 çıkışı → I1        S21-S22 = köprü        öğeler virgülle ayrılır\r\n" +
                   "Reset:  otomatik = köprü (ör. R1-S1, S12-S34);  manuel = reset butonu bu iki nokta arasına (ör. +24-S1, S12-S34).\r\n" +
                   "Boş bırakılan devre: röle o devreye uygun değil sayılır, şemada uyarı çıkar. Tel no sırası: kanallar (çıkış, dönüş), OSSD, köprüler, reset.\r\n" +
                   "Veri sayfası okununca kendiliğinden önerilir; belgedeki bağlantı şemasıyla karşılaştırıp gerekirse düzeltin. Kod değişikliği gerekmez."
        };
        bag.Controls.Add(bagYardim);
        bag.SetColumnSpan(bagYardim, 2);
        sekme.TabPages.Add(S("Güvenlik bağlantısı", bag, "Yalnız güvenlik rölesi: şema röleyi bu tariften çizer. Pilz PNOZ X2.8P ve SICK ReLy OSSD2 / EMSS1 kılavuzla doğrulanmış olarak hazırdır."));
        sekme.TabPages.Add(S("Konnektör pinleri", _pinler, "Sürücü / konnektör pin tablosu (ör. servo CN1). Belgede pin tablosu bulunursa doldurulur.", pinAlt));
        sekme.TabPages.Add(S("Ürün hafızası", _hafiza, "Bu ürün bir satırda seçilip bilgileri girilince program hatırlar; ürün tekrar seçilince geri gelir.", hafizaAlt));
        sekme.TabPages.Add(S("Belge metni", _metin, "Belgeden çıkarılan ham metin (kontrol için)."));

        // ---- alt düğmeler ----
        var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8, 6, 8, 6) };
        var iptal = new Button { Text = "Vazgeç", Width = 90, DialogResult = DialogResult.Cancel };
        var kaydet = new Button { Text = "Kaydet", Width = 90 };
        kaydet.Click += (_, _) => Kaydet();
        alt.Controls.Add(iptal);
        alt.Controls.Add(kaydet);
        alt.Controls.Add(new Label { Text = "Belgeler programın yanındaki 'belgeler' klasöründe saklanır. İnternete yalnız belge indirmek için çıkılır.", AutoSize = true, ForeColor = Color.DimGray, Padding = new Padding(0, 7, 20, 0) });
        CancelButton = iptal;

        var orta = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 4, 8, 0) };
        orta.Controls.Add(sekme);
        Controls.Add(orta);
        Controls.Add(alanlar);
        Controls.Add(durumSatiri);
        Controls.Add(ust);
        Controls.Add(alt);

        _bul.Click += async (_, _) => await InternettenBul();
        _pdf.Click += async (_, _) => await PdfSec();
        _link.Click += async (_, _) => await LinkAl();
        _durdur.LinkClicked += (_, _) => { IzlemeyiDurdur(); Durum("İzleme durduruldu."); };
        _cn1.Click += (_, _) => Cn1Yaz();
        _bOner.Click += (_, _) => BaglantiOner(true);
        _izleme.Tick += async (_, _) => await IndirilenleriKontrolEt();
        _kategori.SelectedIndexChanged += async (_, _) => { _cn1.Enabled = _kategori.Text == "servo sürücü"; if (!_kategoriYaziliyor) await DegeriYenile(); };
        FormClosed += (_, _) => _izleme.Dispose();

        // ---- mevcut değerler ----
        if (mevcut != null)
        {
            _kod.Text = mevcut.Kod; _marka.Text = mevcut.Marka; _kategori.SelectedItem = mevcut.Kategori;
            _deger.Text = mevcut.Deger; _kutup.Text = mevcut.Kutup; _ad.Text = mevcut.Ad; _stok.Text = mevcut.Stok; _not.Text = mevcut.Not;
        }
        else
        {
            _kod.Text = kod.Trim();
            if (kategori.Length > 0 && Katalog.Kategoriler.Contains(kategori)) _kategori.SelectedItem = kategori;
        }
        _belge.Text = J.Oku(_cizim, "belge");
        foreach (var kv in _cizim["teknik"] as JsonObject ?? new JsonObject()) _teknik.Rows.Add(kv.Key, kv.Value?.ToString() ?? "");
        foreach (var u in (_cizim["uclar"] as JsonArray ?? new JsonArray()).OfType<JsonObject>()) _uclar.Rows.Add(J.Oku(u, "uc"), J.Oku(u, "ad"));
        foreach (var p in (_cizim["pinler"] as JsonArray ?? new JsonArray()).OfType<JsonObject>()) _pinler.Rows.Add(J.Oku(p, "pin"), J.Oku(p, "ad"), J.Oku(p, "aciklama"));
        _cn1.Enabled = _kategori.Text == "servo sürücü";
        if (_cizim["baglanti"] is JsonObject kayitli) BaglantiYaz(kayitli);
        else if (_kategori.Text == "güvenlik rölesi") BaglantiOner(false);   // eski kayıt: uç listesinden öneri (Kaydet'e basılırsa yazılır)
        HafizaYaz();
        Durum(mevcut is null
            ? "Üretici kodunu yazıp 'İnternetten bul'a basın ya da elinizdeki veri sayfasını / kılavuzu 'PDF seç…' ile verin."
            : "Bilgileri düzenleyip Kaydet'e basın. Veri sayfası okumak için 'İnternetten bul' ya da 'PDF seç…'.");
        if (_belge.Text.Length > 0 && File.Exists(_belge.Text))
            Shown += async (_, _) => { if (_metin.TextLength == 0) await MetniGoster(_belge.Text); };
    }

    void Durum(string m, bool hata = false)
    {
        _durum.Text = m;
        _durum.ForeColor = hata ? Color.FromArgb(170, 30, 30) : Color.FromArgb(0, 70, 130);
    }

    string BelgeAdi() => (_marka.Text.Trim() + "_" + _kod.Text.Trim()).Trim('_');

    // ---------------- belge bulma ----------------
    async Task InternettenBul()
    {
        var kod = _kod.Text.Trim();
        if (kod.Length == 0) { Durum("Önce üretici kodunu yazın.", true); _kod.Focus(); return; }
        if (_marka.Text.Trim().Length == 0 && KatalogAktarici.MarkaTahmin(kod) is { Length: > 0 } m) _marka.Text = m;
        var marka = _marka.Text.Trim();

        // Daha önce indirilmiş belge varsa onu oku
        var ad = BelgeOkuyucu.GuvenliAd(BelgeAdi());
        // önceki denemeden kalan boş web sayfası (JavaScript ile dolan site) belge sayılmaz
        static bool Bos(string f) => f.EndsWith(".html", StringComparison.OrdinalIgnoreCase) && !BelgeOkuyucu.IcerikVar(BelgeOkuyucu.MetinOku(f, out _));
        if (Directory.Exists(BelgeOkuyucu.BelgeKlasoru) && Directory.GetFiles(BelgeOkuyucu.BelgeKlasoru, ad + ".*").FirstOrDefault(f => !Bos(f)) is { } eski)
        {
            Durum("Bu ürünün belgesi daha önce indirilmiş, okunuyor…");
            await BelgeyiOku(eski);
            return;
        }
        string? sonHata = null;
        foreach (var adres in BelgeOkuyucu.DogrudanAdresler(marka, kod))
        {
            try
            {
                Durum("İndiriliyor: " + adres);
                UseWaitCursor = true;
                var yol = await BelgeOkuyucu.IndirAsync(adres, BelgeAdi());
                await BelgeyiOku(yol);
                return;
            }
            catch (Exception ex) { sonHata = ex.Message; }
            finally { UseWaitCursor = false; }
        }
        var url = BelgeOkuyucu.TarayiciAdresi(marka, kod);
        TarayicidaAc(url, (sonHata != null ? "Doğrudan indirilemedi (" + sonHata + "). " : "")
            + (url.Contains("bing.com") ? "Arama tarayıcıda açıldı: üreticinin veri sayfası PDF'ini indirin." : "Veri sayfası tarayıcıda açıldı: PDF'i indirin."));
    }

    void TarayicidaAc(string url, string mesaj)
    {
        IndirmeyiIzle();
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception ex) { Durum("Tarayıcı açılamadı: " + ex.Message, true); IzlemeyiDurdur(); return; }
        Durum(mesaj + " İndirilenler klasörü izleniyor; PDF inince kendiliğinden okunur.");
    }

    async Task PdfSec()
    {
        using var d = new OpenFileDialog { Filter = "Veri sayfası / kılavuz (*.pdf;*.html;*.htm;*.txt)|*.pdf;*.html;*.htm;*.txt|Tüm dosyalar|*.*", Title = "Veri sayfası ya da kılavuz seç" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        IzlemeyiDurdur();
        string yol;
        try { yol = BelgeOkuyucu.Sakla(d.FileName, BelgeAdi().Length > 0 ? BelgeAdi() : Path.GetFileNameWithoutExtension(d.FileName)); }
        catch { yol = d.FileName; }
        await BelgeyiOku(yol);
    }

    async Task LinkAl()
    {
        var pano = Clipboard.ContainsText() ? Clipboard.GetText().Trim() : "";
        var url = Girdi("Veri sayfası linki", "PDF ya da ürün sayfasının adresi:", Uri.TryCreate(pano, UriKind.Absolute, out var u) && u.Scheme.StartsWith("http") ? pano : "https://");
        if (url is null || !Uri.TryCreate(url, UriKind.Absolute, out var adres) || !adres.Scheme.StartsWith("http")) return;
        IzlemeyiDurdur();
        try
        {
            Durum("İndiriliyor: " + url);
            UseWaitCursor = true;
            var yol = await BelgeOkuyucu.IndirAsync(url, BelgeAdi().Length > 0 ? BelgeAdi() : "belge_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            await BelgeyiOku(yol);
        }
        catch (Exception ex)
        {
            UseWaitCursor = false;
            if (MessageBox.Show(this, "Site belgeyi programa vermedi:\n" + ex.Message + "\n\nTarayıcıda açılsın mı? İndirdiğiniz PDF kendiliğinden okunur.", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                TarayicidaAc(url, "Link tarayıcıda açıldı: PDF'i indirin.");
            else Durum("İndirilemedi: " + ex.Message, true);
        }
        finally { UseWaitCursor = false; }
    }

    string? Girdi(string baslik, string soru, string varsayilan)
    {
        using var f = new Form { Text = baslik, Size = new Size(640, 150), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false, ShowIcon = false, ShowInTaskbar = false, Font = Font };
        var tb = new TextBox { Text = varsayilan, Left = 12, Top = 32, Width = 600 };
        var tamam = new Button { Text = "Tamam", DialogResult = DialogResult.OK, Left = 436, Top = 66, Width = 85 };
        var iptal = new Button { Text = "Vazgeç", DialogResult = DialogResult.Cancel, Left = 527, Top = 66, Width = 85 };
        f.Controls.AddRange(new Control[] { new Label { Text = soru, Left = 12, Top = 10, AutoSize = true }, tb, tamam, iptal });
        f.AcceptButton = tamam; f.CancelButton = iptal;
        return f.ShowDialog(this) == DialogResult.OK ? tb.Text.Trim() : null;
    }

    // ---------------- İndirilenler klasörünü izleme ----------------
    void IndirmeyiIzle()
    {
        _izlemeBasi = DateTime.Now.AddSeconds(-3);
        _gorulen.Clear();
        try
        {
            foreach (var f in Directory.GetFiles(BelgeOkuyucu.IndirilenlerKlasoru(), "*.pdf"))
                if (File.GetLastWriteTime(f) < _izlemeBasi) _gorulen.Add(f);
        }
        catch { /* klasör okunamadı: yine de izlenir */ }
        _izleme.Start();
        _durdur.Visible = true;
    }

    void IzlemeyiDurdur()
    {
        _izleme.Stop();
        _durdur.Visible = false;
    }

    async Task IndirilenleriKontrolEt()
    {
        if (_okunuyor) return;
        if (DateTime.Now - _izlemeBasi > TimeSpan.FromMinutes(15)) { IzlemeyiDurdur(); Durum("15 dakikada yeni PDF inmedi; izleme durdu. PDF'i 'PDF seç…' ile de verebilirsiniz.", true); return; }
        string? yeni;
        try
        {
            yeni = Directory.GetFiles(BelgeOkuyucu.IndirilenlerKlasoru(), "*.pdf")
                .Where(f => !_gorulen.Contains(f) && File.GetLastWriteTime(f) >= _izlemeBasi)
                .OrderByDescending(File.GetLastWriteTime).FirstOrDefault();
        }
        catch { return; }
        if (yeni is null) return;
        _gorulen.Add(yeni);
        _okunuyor = true;
        try
        {
            Durum("İndirilen PDF bulundu: " + Path.GetFileName(yeni) + " — bekleniyor…");
            using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            if (!await BelgeOkuyucu.HazirOlana(yeni, cts.Token)) { Durum("PDF'in inmesi bitmedi: " + Path.GetFileName(yeni), true); return; }
            IzlemeyiDurdur();
            string yol;
            try { yol = BelgeOkuyucu.Sakla(yeni, BelgeAdi().Length > 0 ? BelgeAdi() : Path.GetFileNameWithoutExtension(yeni)); }
            catch { yol = yeni; }
            await BelgeyiOku(yol);
        }
        finally { _okunuyor = false; }
    }

    // ---------------- okuma ve alanları doldurma ----------------
    async Task BelgeyiOku(string dosya)
    {
        Durum("Belge okunuyor: " + Path.GetFileName(dosya) + " …");
        UseWaitCursor = true;
        // Önceki belgeden kendiliğinden gelmiş kategori / marka yeni belgenin okunmasına yön vermez (yalnız kullanıcının seçtiği verir).
        bool OncekiOto(Control k) => _oto.TryGetValue(k, out var v) && v == k.Text;
        string kod = _kod.Text.Trim(), marka = OncekiOto(_marka) ? "" : _marka.Text.Trim(), kategori = OncekiOto(_kategori) ? "" : _kategori.Text;
        BelgeBilgisi? b;
        try
        {
            b = await Task.Run(() =>
            {
                var metin = BelgeOkuyucu.MetinOku(dosya, out _);
                if (!BelgeOkuyucu.IcerikVar(metin)) return null;
                var k = kod.Length > 0 ? kod : KatalogAktarici.KodTahmin(metin.Length > 3000 ? metin[..3000] : metin);
                var r = BelgeOkuyucu.Coz(metin, k, marka, kategori);
                if (kod.Length == 0) r.Teknik.Insert(0, ("Üretici kodu (belgeden)", k));
                return r;
            });
        }
        catch (Exception ex)
        {
            Durum("Belge okunamadı: " + ex.Message, true);
            return;
        }
        finally { UseWaitCursor = false; }
        if (b is null)
        {
            Durum("Belgede okunacak bilgi yok (" + Path.GetFileName(dosya) + "): web sayfası tarayıcıda JavaScript ile doluyor ya da PDF taranmış resim. " +
                  "Veri sayfası PDF'ini indirip 'PDF seç…' ile verin. Alanlar değiştirilmedi.", true);
            return;
        }

        _belge.Text = dosya;
        _sonMetin = b.Metin;
        _metin.Text = b.Metin.Replace("\f", "").Replace("\n", "\r\n");
        if (_kod.Text.Trim().Length == 0 && b.Teknik.FirstOrDefault(t => t.Ad.StartsWith("Üretici kodu")).Deger is { Length: > 0 } kk) _kod.Text = kk;
        // Sipariş numarasıyla arandıysa (SICK 1085344) kod belgedeki tip kodu olur, sipariş no nota yazılır.
        string kodNotu = "";
        if (b.Kod.Length > 0 && string.Equals(_kod.Text.Trim(), b.SiparisNo, StringComparison.OrdinalIgnoreCase))
        {
            _kod.Text = b.Kod;
            if (_not.Text.Trim().Length == 0) _not.Text = "Sipariş no " + b.SiparisNo;
            kodNotu = $" Kod sipariş tablosundan: {b.Kod} (sipariş no {b.SiparisNo} nota yazıldı).";
        }

        // Boş ya da önceki belgeden kendiliğinden yazılmış alanlar yenisiyle değişir; elle yazılmış farklı değer için sorulur.
        bool Oto(Control k) => _oto.TryGetValue(k, out var v) && v == k.Text;
        var alanlar = new (Control K, string Ad, string Yeni)[]
        {
            (_kategori, "Kategori", b.Kategori), (_marka, "Marka", b.Marka), (_deger, "Değer", b.Deger), (_kutup, "Kutup", b.Kutup), (_ad, "Ürün adı", b.Ad)
        };
        var farkli = alanlar.Where(a => a.Yeni.Length > 0 && a.K.Text.Trim().Length > 0 && !Oto(a.K) && !string.Equals(a.K.Text.Trim(), a.Yeni, StringComparison.OrdinalIgnoreCase)).ToList();
        bool degistir = farkli.Count > 0 && MessageBox.Show(this,
            "Belgeden okunan bilgiler dolu alanlardakinden farklı:\n\n" + string.Join("\n", farkli.Select(a => $"{a.Ad}:  {a.K.Text.Trim()}  →  {a.Yeni}")) +
            "\n\nBelgedekiler yazılsın mı? (Hayır: yalnız boş alanlar doldurulur.)", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        foreach (var (k, _, yeni) in alanlar)
        {
            if (yeni.Length == 0 || !(k.Text.Trim().Length == 0 || Oto(k) || degistir)) continue;
            if (k == _kategori)
            {
                if (!Katalog.Kategoriler.Contains(yeni)) continue;
                _kategoriYaziliyor = true;
                try { _kategori.SelectedItem = yeni; } finally { _kategoriYaziliyor = false; }
            }
            else k.Text = yeni;
            _oto[k] = k.Text;
        }

        _teknik.Rows.Clear();
        foreach (var (a, d) in b.Teknik.Where(t => !t.Ad.StartsWith("Üretici kodu"))) _teknik.Rows.Add(a, d);
        bool uclarDolu = _uclar.Rows.Cast<DataGridViewRow>().Any(r => !r.IsNewRow);
        if (b.Uclar.Count > 0 && (!uclarDolu || UcImzasi() == _otoUclar
                                  || MessageBox.Show(this, $"Belgede {b.Uclar.Count} bağlantı ucu bulundu. Mevcut uç listesi bununla değiştirilsin mi?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes))
        {
            _uclar.Rows.Clear();
            foreach (var (u, a) in b.Uclar) _uclar.Rows.Add(u, a);
            _otoUclar = UcImzasi();
        }
        if (b.Pinler.Count > 0)
        {
            _pinler.Rows.Clear();
            foreach (var (p, a, ac) in b.Pinler) _pinler.Rows.Add(p, a, ac);
        }
        string bagNotu = "";
        if (_kategori.Text == "güvenlik rölesi")
            bagNotu = BaglantiOner(false)
                ? " Güvenlik bağlantısı önerildi: 'Güvenlik bağlantısı' sekmesinde belgedeki şemayla karşılaştırın."
                : " Güvenlik bağlantısı elle girilmiş, değiştirilmedi ('Uçlardan öner' ile yenileyebilirsiniz).";
        Durum($"Okundu: {b.SayfaSayisi} sayfa · {b.Teknik.Count} teknik bilgi · {b.Uclar.Count} uç" + (b.Pinler.Count > 0 ? $" · {b.Pinler.Count} pin" : "")
              + "." + kodNotu + bagNotu + " Kontrol edip Kaydet'e basın.");
    }

    // ---------------- güvenlik rölesi bağlantı tarifi ----------------
    TextBox[] BaglantiKutulari => new[] { _bAcil1, _bAcil2, _bBariyer, _bResetOto, _bResetMan, _bKaynak };
    string BaglantiImzasi() => string.Join("|", BaglantiKutulari.Select(k => k.Text.Trim())) + "|" + _bDogru.Checked;

    void BaglantiYaz(JsonObject b)
    {
        _bAcil1.Text = J.Oku(b, "acilstop1"); _bAcil2.Text = J.Oku(b, "acilstop2"); _bBariyer.Text = J.Oku(b, "bariyer");
        _bResetOto.Text = J.Oku(b, "resetOto"); _bResetMan.Text = J.Oku(b, "resetMan"); _bKaynak.Text = J.Oku(b, "kaynak");
        _bDogru.Checked = GuvenlikBaglanti.Dogru(b);
    }

    /// <summary>Uç listesinden ve belge metninden tarif önerir. Alanlar boşsa ya da önceki öneriyse sorusuz yazar. Döner: yazıldı mı.</summary>
    bool BaglantiOner(bool sor)
    {
        var uclar = _uclar.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow)
            .Select(r => (Convert.ToString(r.Cells[0].Value)?.Trim() ?? "", Convert.ToString(r.Cells[1].Value)?.Trim() ?? "")).Where(x => x.Item1.Length > 0).ToList();
        var oneri = GuvenlikBaglanti.Oner(uclar, _sonMetin ?? "", (_marka.Text.Trim() + " " + _kod.Text.Trim()).Trim());
        bool bos = BaglantiKutulari.All(k => k.Text.Trim().Length == 0) && !_bDogru.Checked;
        if (!bos && BaglantiImzasi() != _otoBaglanti)
        {
            if (!sor || MessageBox.Show(this, "Güvenlik bağlantısı alanları dolu. Uçlardan önerilenle değiştirilsin mi?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;
        }
        BaglantiYaz(oneri);
        _otoBaglanti = BaglantiImzasi();
        if (sor) Durum(GuvenlikBaglanti.Devreler.Any(d => J.Oku(oneri, d).Length > 0)
            ? "Bağlantı önerildi. Belgedeki bağlantı şemasıyla karşılaştırıp doğruysa 'karşılaştırdım' kutusunu işaretleyin."
            : "Uçlardan bağlantı çıkarılamadı (S11/S12 ya da I1/I2 tarzı uç yok): alanları belgedeki şemaya göre yazın.", !GuvenlikBaglanti.Devreler.Any(d => J.Oku(oneri, d).Length > 0));
        return true;
    }

    string UcImzasi() => string.Join("|", _uclar.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow)
        .Select(r => Convert.ToString(r.Cells[0].Value) + "=" + Convert.ToString(r.Cells[1].Value)));

    // Kategori elle değiştirilince değer (listede ilk) yeni kategoriye göre belgeden yeniden çıkarılır (elle yazılmış değere dokunulmaz):
    // ör. kategori 'sensör' iken okunan "120 mA", 'güvenlik rölesi' seçilince model kodu olur.
    async Task DegeriYenile()
    {
        if (_sonMetin is null || _kategori.Text.Length == 0) return;
        if (_deger.Text.Trim().Length > 0 && !(_oto.TryGetValue(_deger, out var v) && v == _deger.Text)) return;
        string metin = _sonMetin, kod = _kod.Text.Trim(), marka = _marka.Text.Trim(), kategori = _kategori.Text;
        var yeni = await Task.Run(() => BelgeOkuyucu.Coz(metin, kod, marka, kategori).Deger);
        if (_kategori.Text != kategori) return;
        _deger.Text = yeni;
        _oto[_deger] = yeni;
    }

    async Task MetniGoster(string dosya)
    {
        try
        {
            var metin = await Task.Run(() => BelgeOkuyucu.MetinOku(dosya, out _));
            _metin.Text = metin.Replace("\f", "").Replace("\n", "\r\n");
        }
        catch { /* belge açılamadı */ }
    }

    void BelgeAc()
    {
        var b = _belge.Text.Trim();
        if (b.Length == 0 || !File.Exists(b)) { Durum("Kayıtlı veri sayfası yok.", true); return; }
        try { Process.Start(new ProcessStartInfo(b) { UseShellExecute = true }); }
        catch (Exception ex) { Durum("Açılamadı: " + ex.Message, true); }
    }

    // ---------------- hafıza ----------------
    void HafizaYaz()
    {
        var satir = _cizim["satir"] as JsonObject;
        _hafiza.Text = satir is null || satir.Count == 0
            ? "Bu ürün için henüz hafıza yok.\r\n\r\nÜrünü bir satırda seçip o satırdaki bilgileri (ör. servo için motor, kablo tipleri, CN1 sinyalleri) girdiğinizde program bunları buraya kaydeder."
            : string.Join("\r\n\r\n", satir.Select(kv => kv.Key + ":\r\n   " + (kv.Value is JsonObject h ? UrunHafizasi.Ozet(h).Replace(" · ", "\r\n   ") : "")));
    }

    void Cn1Yaz()
    {
        var pinler = _pinler.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow && Convert.ToString(r.Cells[0].Value)?.Trim().Length > 0).ToList();
        if (pinler.Count == 0) { Durum("Önce pin listesini doldurun.", true); return; }
        var sinyaller = new JsonArray();
        foreach (var r in pinler)
            sinyaller.Add(new JsonObject
            {
                ["pin"] = Convert.ToString(r.Cells[0].Value)?.Trim() ?? "", ["ad"] = Convert.ToString(r.Cells[1].Value)?.Trim() ?? "",
                ["aciklama"] = Convert.ToString(r.Cells[2].Value)?.Trim() ?? "", ["yon"] = "", ["plc"] = "", ["renk"] = ""
            });
        if (_cizim["satir"] is not JsonObject satir) { satir = new JsonObject(); _cizim["satir"] = satir; }
        if (satir["servo"] is not JsonObject servo) { servo = new JsonObject(); satir["servo"] = servo; }
        servo["sinyaller"] = sinyaller;
        HafizaYaz();
        Durum($"{sinyaller.Count} pin servo CN1 hafızasına yazıldı (Kaydet'e basınca ürüne kaydedilir).");
    }

    // ---------------- kaydet ----------------
    void Kaydet()
    {
        var kategori = _kategori.Text;
        if (kategori.Length == 0) { Durum("Kategori seçin (ürün hangi alanların listesinde çıkacak).", true); _kategori.Focus(); return; }
        if (_kod.Text.Trim().Length == 0 && _ad.Text.Trim().Length == 0) { Durum("Üretici kodu ya da ürün adı gerekli.", true); _kod.Focus(); return; }

        static JsonArray Satirlar(DataGridView g, params string[] alanlar)
        {
            var a = new JsonArray();
            foreach (DataGridViewRow r in g.Rows)
            {
                if (r.IsNewRow) continue;
                var o = new JsonObject();
                for (int i = 0; i < alanlar.Length; i++) o[alanlar[i]] = Convert.ToString(r.Cells[i].Value)?.Trim() ?? "";
                if (o.Any(kv => (kv.Value?.ToString() ?? "").Length > 0)) a.Add(o);
            }
            return a;
        }
        var teknik = new JsonObject();
        foreach (var o in Satirlar(_teknik, "ad", "deger").OfType<JsonObject>())
            if (J.Oku(o, "ad").Length > 0 && J.Oku(o, "deger").Length > 0) teknik[J.Oku(o, "ad")] = J.Oku(o, "deger");
        var uclar = Satirlar(_uclar, "uc", "ad");
        var pinler = Satirlar(_pinler, "pin", "ad", "aciklama");
        // güvenlik bağlantısı: yazım denetimi
        var hatali = new[] { _bAcil1, _bAcil2, _bBariyer }.SelectMany(k => GuvenlikBaglanti.Hatalar(k.Text))
            .Concat(new[] { _bResetOto, _bResetMan }.SelectMany(k => GuvenlikBaglanti.Hatalar(k.Text, true))).ToList();
        if (kategori == "güvenlik rölesi" && hatali.Count > 0)
        {
            Durum("Güvenlik bağlantısında anlaşılmayan öğe: " + string.Join(", ", hatali) + " (yazım: S11>S12, OSSD1>I1, S21-S22).", true);
            return;
        }
        var bag = new JsonObject
        {
            ["acilstop1"] = _bAcil1.Text.Trim(), ["acilstop2"] = _bAcil2.Text.Trim(), ["bariyer"] = _bBariyer.Text.Trim(),
            ["resetOto"] = _bResetOto.Text.Trim(), ["resetMan"] = _bResetMan.Text.Trim(), ["kaynak"] = _bKaynak.Text.Trim(), ["dogrulandi"] = _bDogru.Checked
        };
        bool bagDolu = kategori == "güvenlik rölesi" && BaglantiKutulari.Take(5).Any(k => k.Text.Trim().Length > 0);
        void Koy(string k, JsonNode? v, bool dolu) { if (dolu) _cizim[k] = v; else _cizim.Remove(k); }
        Koy("baglanti", bag, bagDolu);
        Koy("teknik", teknik, teknik.Count > 0);
        Koy("uclar", uclar, uclar.Count > 0);
        Koy("pinler", pinler, pinler.Count > 0);
        Koy("belge", _belge.Text.Trim(), _belge.Text.Trim().Length > 0);
        if (_cizim["satir"] is JsonObject { Count: 0 }) _cizim.Remove("satir");

        Sonuc = new KatalogUrunu(kategori, _deger.Text.Trim(), _marka.Text.Trim(), _kod.Text.Trim(), _kutup.Text.Trim(), _ad.Text.Trim(), _stok.Text.Trim(), _not.Text.Trim())
        {
            Cizim = _cizim.Count > 0 ? (JsonObject)_cizim.DeepClone() : null
        };
        IzlemeyiDurdur();
        DialogResult = DialogResult.OK;
    }

    /// <summary>Düzenlenen ürünün katalogdaki eski anahtarı (yeni üründe null).</summary>
    public string? EskiAnahtar => _eskiAnahtar;
}
