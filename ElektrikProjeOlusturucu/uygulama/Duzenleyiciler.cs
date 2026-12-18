using System.Text.Json.Nodes;

namespace ElektrikProjeOlusturucu;

public enum Tur { Metin, CokSatir, Secim, Onay }

/// <summary>
/// Bir form alanı veya tablo sütunu: JSON anahtarı, görünen başlık, tür. Urun verilirse tıklayınca katalogdan ürün listesi açılır.
/// Oto verilirse yeni satırda (ya da satıra ürün seçilince) boş alana sıradaki numara yazılır (BMK, kablo, tel).
/// </summary>
public sealed record Alan(string Anahtar, string Baslik, Tur Tur = Tur.Metin, string[]? Secenekler = null, int Genislik = 110, UrunSecim? Urun = null, Oto? Oto = null);

public interface IDuzenleyici
{
    void Kaydet();
    event EventHandler? Degisti;
}

/// <summary>Bir JSON nesnesinin alanlarını iki sütunlu formda düzenler (değişiklik anında yazılır).</summary>
public sealed class FormDuzenleyici : GroupBox, IDuzenleyici
{
    readonly JsonObject _hedef;
    readonly Dictionary<string, Control> _kutular = new();
    public event EventHandler? Degisti;

    /// <summary>Alanın kutusu (TextBox / ComboBox / CheckBox).</summary>
    public Control? Kutu(string anahtar) => _kutular.GetValueOrDefault(anahtar);

    public FormDuzenleyici(string baslik, JsonObject hedef, IReadOnlyList<Alan> alanlar, int sutun = 2)
    {
        _hedef = hedef;
        Text = baslik;
        Dock = DockStyle.Top;
        Padding = new Padding(8, 6, 8, 6);
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = sutun * 2 };
        for (int c = 0; c < sutun; c++)
        {
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / sutun));
        }
        int col = 0, row = 0, yukseklik = 0;
        void YeniSatir(int h) { t.RowStyles.Add(new RowStyle(SizeType.Absolute, h)); yukseklik += h; }
        YeniSatir(30);
        foreach (var a in alanlar)
        {
            bool genis = a.Tur == Tur.CokSatir;
            if (genis && col != 0) { row++; col = 0; YeniSatir(30); }
            if (genis) { t.RowStyles[row].Height = 62; yukseklik += 32; }
            var lbl = new Label { Text = a.Baslik, AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            Control k;
            switch (a.Tur)
            {
                case Tur.Onay:
                    var cb = new CheckBox { Checked = J.Bool(hedef, a.Anahtar), Dock = DockStyle.Fill };
                    cb.CheckedChanged += (_, _) => { hedef[a.Anahtar] = cb.Checked; Degisti?.Invoke(this, EventArgs.Empty); };
                    k = cb;
                    break;
                case Tur.Secim:
                    var cmb = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown };
                    cmb.Items.AddRange(a.Secenekler ?? Array.Empty<string>());
                    cmb.Text = J.Oku(hedef, a.Anahtar);
                    cmb.TextChanged += (_, _) => { hedef[a.Anahtar] = cmb.Text; Degisti?.Invoke(this, EventArgs.Empty); };
                    k = cmb;
                    break;
                default:
                    var tb = new TextBox { Dock = DockStyle.Fill, Text = J.Oku(hedef, a.Anahtar), Multiline = genis, ScrollBars = genis ? ScrollBars.Vertical : ScrollBars.None };
                    tb.TextChanged += (_, _) => { hedef[a.Anahtar] = tb.Text; Degisti?.Invoke(this, EventArgs.Empty); };
                    k = tb;
                    if (a.Urun is { } u && !genis) k = UrunKutusu(tb, u);
                    break;
            }
            _kutular[a.Anahtar] = k is Panel p && p.Tag is TextBox ic ? ic : k;
            t.Controls.Add(lbl, col * 2, row);
            t.Controls.Add(k, col * 2 + 1, row);
            if (genis) { t.SetColumnSpan(k, sutun * 2 - 1); col = sutun; }
            else col++;
            if (col >= sutun) { col = 0; row++; YeniSatir(30); }
        }
        t.RowCount = t.RowStyles.Count;
        Controls.Add(t);
        Height = yukseklik + 30;
        _hafizali = alanlar.Where(a => a.Urun is { HafizaVar: true }).ToList();
        if (_hafizali.Any()) Degisti += (_, _) => _hafizaKirli = true;
    }

    // Metin kutusu + ▾ düğmesi: düğmeye (ya da boş kutuya) tıklayınca katalog listesi açılır.
    Panel UrunKutusu(TextBox tb, UrunSecim u)
    {
        var pnl = new Panel { Dock = DockStyle.Fill, Margin = new Padding(3, 3, 3, 3), Tag = tb };
        var b = new Button { Text = "▾", Dock = DockStyle.Right, Width = 28, FlatStyle = FlatStyle.Flat, TabStop = false, ForeColor = Color.FromArgb(0, 90, 160), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
        new ToolTip().SetToolTip(b, "Katalogdan seç (F4)");
        pnl.Controls.Add(tb);
        pnl.Controls.Add(b);
        void Ac() => UrunAc(u, pnl, tb);
        b.Click += (_, _) => Ac();
        tb.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left && tb.TextLength == 0) Ac(); };
        tb.KeyDown += (_, e) => { if (e.KeyCode == Keys.F4 || (e.Alt && e.KeyCode == Keys.Down)) { Ac(); e.Handled = e.SuppressKeyPress = true; } };
        return pnl;
    }

    void UrunAc(UrunSecim u, Control alan, TextBox tb) =>
        UrunSecici.Ac(this, alan.RectangleToScreen(alan.ClientRectangle), u, tb.Text, urun => UrunYaz(u, urun), metin => tb.Text = metin);

    /// <summary>Seçilen ürünü alanlara yazar (formdaki kutular güncellenir, formda olmayan alanlar doğrudan JSON'a).</summary>
    public void UrunYaz(UrunSecim u, KatalogUrunu urun)
    {
        foreach (var (alan, deger) in u.Degerler(urun, k => _kutular.TryGetValue(k, out var c) ? c.Text : J.Oku(_hedef, k)))
        {
            if (_kutular.TryGetValue(alan, out var c) && c is not CheckBox) c.Text = deger;
            else if (c is null) _hedef[alan] = deger;
        }
        // Ürün hafızası: bu ürünle daha önce girilen bilgiler geri gelir.
        if (u.HafizaVar && urun.SatirHafizasi(u.HafizaAdi) is { } h)
            foreach (var k in u.Hatirla)
            {
                if (h[k] is not JsonNode n) continue;
                if (_kutular.TryGetValue(k, out var c)) { if (c is CheckBox cb) cb.Checked = J.Bool(h, k); else c.Text = J.Oku(h, k); }
                else _hedef[k] = n.DeepClone();
            }
        // Ürüne bağlı BMK boşsa sıradaki numara (ör. HMI seçilince HMI BMK -A6)
        if (u.BmkAlani is { } b)
        {
            _kutular.TryGetValue(b.Alan, out var bk);
            var onEk = b.OnEk.Length == 0 ? OtoNumara.KategoriOneki(urun.Kategori) : b.OnEk;
            if ((bk?.Text ?? J.Oku(_hedef, b.Alan)).Trim().Length == 0 && !string.IsNullOrEmpty(onEk))
            {
                var v = OtoNumara.Sonraki(OtoTur.Bmk, onEk, 1, null, Array.Empty<string>());
                if (bk != null) bk.Text = v; else _hedef[b.Alan] = v;
            }
        }
        _hafizaKirli = true;
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    // Hafızalı ürün alanı olan formda kullanıcı bir şey değiştirince, Kaydet'te bilgiler katalogdaki ürüne yazılır.
    bool _hafizaKirli;
    IEnumerable<Alan> _hafizali = Array.Empty<Alan>();

    public void Kaydet()
    {
        if (!_hafizaKirli) return;
        _hafizaKirli = false;
        foreach (var a in _hafizali)
        {
            var u = a.Urun!;
            var urun = u.Bul(a.Anahtar, J.Oku(_hedef, a.Anahtar), Katalog.Urunler);
            if (urun is null) continue;
            var h = u.HafizaCikar(urun, _hedef);
            if (!UrunHafizasi.Anlamli(h)) continue;
            try { Katalog.HafizaYaz(urun, u.HafizaAdi, h); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Ürün hafızası yazılamadı: " + ex.Message); }
        }
    }
}

/// <summary>Bir JSON dizisini tablo olarak düzenler. Excel'den kopyala-yapıştır desteklenir.</summary>
public sealed class TabloDuzenleyici : GroupBox, IDuzenleyici
{
    JsonObject? _ebeveyn;
    readonly string _anahtar;
    readonly Alan[] _sutunlar;
    readonly FlowLayoutPanel _arac = new() { Dock = DockStyle.Top, Height = 32, WrapContents = false };
    public DataGridView Izgara { get; } = new();
    public event EventHandler? Degisti;

    /// <param name="ebeveyn">Dizinin bulunduğu nesne; null ise tablo Baglan ile bağlanana kadar boş ve kapalıdır.</param>
    public TabloDuzenleyici(string baslik, JsonObject? ebeveyn, string anahtar, Alan[] sutunlar, int yukseklik = 300, string? aciklama = null)
    {
        _ebeveyn = ebeveyn; _anahtar = anahtar; _sutunlar = sutunlar;
        Text = baslik;
        Dock = DockStyle.Top;
        Height = yukseklik;
        Padding = new Padding(6);

        var arac = _arac;
        Button Dugme(string metin, Action is_)
        {
            var b = new Button { Text = metin, AutoSize = true, Height = 26, Margin = new Padding(0, 2, 4, 2) };
            b.Click += (_, _) => is_();
            arac.Controls.Add(b);
            return b;
        }
        Dugme("+ Satır ekle", () => { if (_ebeveyn is null) return; IlkSatiriKoy(); int i = Izgara.Rows.Count - (Izgara.AllowUserToAddRows ? 1 : 0); Izgara.Rows.Insert(i, 1); YeniSatir(Izgara.Rows[i]); Sec(i); Bildir(); });
        Dugme("Araya ekle", () => { if (_ebeveyn is null) return; IlkSatiriKoy(); int i = Izgara.CurrentCell?.RowIndex ?? 0; if (i < 0) i = 0; i = Math.Min(i, Izgara.Rows.Count - 1); Izgara.Rows.Insert(i, 1); YeniSatir(Izgara.Rows[i]); Sec(i); Bildir(); });
        Dugme("Sil", SatirSil);
        Dugme("▲", () => Tasi(-1));
        Dugme("▼", () => Tasi(1));
        if (sutunlar.Any(a => a.Oto != null))
            new ToolTip().SetToolTip(Dugme("Boşları doldur", BoslariDoldur),
                "Seçili satırlarda (seçim yoksa bulunduğunuz satırda) boş kalan numara, kablo, tel, klemens, adres alanlarını sıradaki değerle doldurur. Dolu alanlara dokunmaz.");
        arac.Controls.Add(new Label { Text = aciklama ?? "İpucu: Excel'den satırları kopyalayıp bir hücreye tıklayıp Ctrl+V ile yapıştırabilirsiniz.", AutoSize = true, ForeColor = Color.DimGray, Padding = new Padding(8, 7, 0, 0) });

        var g = Izgara;
        g.Dock = DockStyle.Fill;
        g.AllowUserToAddRows = true;
        g.AllowUserToDeleteRows = true;
        g.AllowUserToResizeRows = false;
        g.SelectionMode = DataGridViewSelectionMode.RowHeaderSelect;
        g.RowHeadersWidth = 30;
        g.BackgroundColor = SystemColors.Window;
        g.BorderStyle = BorderStyle.FixedSingle;
        g.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        g.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 248, 250);
        foreach (var a in sutunlar)
        {
            DataGridViewColumn c = a.Tur switch
            {
                Tur.Onay => new DataGridViewCheckBoxColumn(),
                Tur.Secim => new DataGridViewComboBoxColumn { FlatStyle = FlatStyle.Flat, DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox },
                _ => new DataGridViewTextBoxColumn()
            };
            if (c is DataGridViewComboBoxColumn cc) { cc.Items.Add(""); foreach (var s in a.Secenekler ?? Array.Empty<string>()) if (s != "") cc.Items.Add(s); }
            c.Name = a.Anahtar;
            c.HeaderText = a.Baslik;
            c.Width = a.Genislik;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (a.Urun != null)
            {
                c.HeaderText = a.Baslik + " ▾";
                c.ToolTipText = "Tıklayın: katalogdan seçin (F4). Elle yazmak için hücrede yazmaya başlayın.";
                c.DefaultCellStyle.Padding = new Padding(0, 0, 14, 0);
                c.Width += 14;
            }
            g.Columns.Add(c);
        }
        Yukle();
        g.CellPainting += UrunHucreCiz;
        g.CellMouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && e.RowIndex >= 0 && e.ColumnIndex >= 0 && ModifierKeys == Keys.None && _sutunlar[e.ColumnIndex].Urun != null)
                UrunAc(e.RowIndex, e.ColumnIndex);
        };
        g.CellValueChanged += (_, e) =>
        {
            if (_yukleniyor) return;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && HafizaIlgili(_sutunlar[e.ColumnIndex].Anahtar)) HafizaIsaretle(g.Rows[e.RowIndex]);
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !_otoYaziyor && _yeniSatirlar.TryGetValue(g.Rows[e.RowIndex], out var durum))
            {
                var k = _sutunlar[e.ColumnIndex].Anahtar;
                durum.Dokunulan.Add(k);   // kullanıcının yazdığı / sildiği alana otomatik numara bir daha yazılmaz
                durum.Oto.Remove(k);
                if (!_urunYaziyor) OtoDoldur(g.Rows[e.RowIndex], urunle: false);
            }
            Bildir();
        };
        g.RowsRemoved += (_, _) => Bildir();
        g.UserAddedRow += (_, e) => { if (e.Row.Index > 0) YeniSatir(g.Rows[e.Row.Index - 1]); Bildir(); };
        g.CurrentCellDirtyStateChanged += (_, _) => { if (g.CurrentCell is DataGridViewCheckBoxCell or DataGridViewComboBoxCell) g.CommitEdit(DataGridViewDataErrorContexts.Commit); };
        g.DataError += (_, e) => e.ThrowException = false;
        g.KeyDown += IzgaraTus;

        Controls.Add(g);
        Controls.Add(arac);
    }

    // Yükleme sırasında (Rows.Clear / Add) değişiklik bildirilmez: proje boşuna "değişti" olmasın, ürün hafızası yazılmasın.
    bool _yukleniyor;

    void Bildir() { if (!_yukleniyor) Degisti?.Invoke(this, EventArgs.Empty); }

    /// <summary>Araç çubuğuna (açıklamadan önce) ek düğme koyar.</summary>
    public Button DugmeEkle(string metin, Action is_)
    {
        var b = new Button { Text = metin, AutoSize = true, Height = 26, Margin = new Padding(8, 2, 4, 2) };
        b.Click += (_, _) => is_();
        _arac.Controls.Add(b);
        _arac.Controls.SetChildIndex(b, _arac.Controls.Count - 2);
        return b;
    }

    /// <summary>Tabloyu başka bir nesnenin dizisine bağlar. yukle=false: içerik aynı, yalnız hedef nesne değişti.</summary>
    public void Baglan(JsonObject? ebeveyn, bool yukle = true)
    {
        _ebeveyn = ebeveyn;
        if (yukle) Yukle();
    }

    void Sec(int satir)
    {
        if (satir < 0 || satir >= Izgara.Rows.Count || Izgara.ColumnCount == 0) return;
        Izgara.CurrentCell = Izgara.Rows[satir].Cells[0];
    }

    object HucreDegeri(int sutun, string metin)
    {
        if (Izgara.Columns[sutun] is DataGridViewCheckBoxColumn) return metin.Trim() is "1" or "true" or "evet" or "x" or "X" or "Evet";
        if (Izgara.Columns[sutun] is DataGridViewComboBoxColumn cc && !cc.Items.Contains(metin)) cc.Items.Add(metin);
        return metin;
    }

    void Yukle()
    {
        _yukleniyor = true;
        try
        {
            if (Izgara.IsCurrentCellInEditMode) Izgara.CancelEdit();
            Izgara.Rows.Clear();
            _hafizaSatirlari.Clear();
            _yeniSatirlar.Clear();
            Izgara.Enabled = _ebeveyn != null;
            if (_ebeveyn is null) return;
            foreach (var n in J.Dizi(_ebeveyn, _anahtar))
            {
                if (n is not JsonObject o) continue;
                var degerler = new object[_sutunlar.Length];
                for (int i = 0; i < _sutunlar.Length; i++)
                    degerler[i] = _sutunlar[i].Tur == Tur.Onay ? J.Bool(o, _sutunlar[i].Anahtar) : HucreDegeri(i, J.Oku(o, _sutunlar[i].Anahtar));
                int r = Izgara.Rows.Add(degerler);
                Izgara.Rows[r].Tag = o;
            }
        }
        finally { _yukleniyor = false; }
    }

    public JsonObject SatirNesnesi(DataGridViewRow r)
    {
        if (r.Tag is JsonObject o) return o;
        o = new JsonObject();
        r.Tag = o;
        return o;
    }

    public void Kaydet()
    {
        if (_ebeveyn is null) return;
        if (Izgara.IsCurrentCellInEditMode) Izgara.EndEdit();
        var yeni = new JsonArray();
        foreach (DataGridViewRow r in Izgara.Rows)
        {
            if (r.IsNewRow) continue;
            var o = r.Tag is JsonObject eski ? (JsonObject)eski.DeepClone() : new JsonObject();
            bool bos = true;
            for (int i = 0; i < _sutunlar.Length; i++)
            {
                var a = _sutunlar[i];
                var v = r.Cells[i].Value;
                if (a.Tur == Tur.Onay)
                {
                    bool b = v is bool bb && bb;
                    o[a.Anahtar] = b;
                    if (b) bos = false;
                }
                else
                {
                    var s = Convert.ToString(v) ?? "";
                    o[a.Anahtar] = s;
                    if (s.Length > 0) bos = false;
                }
            }
            if (bos && r.Tag is null) continue;
            yeni.Add(o);
            r.Tag = o;
        }
        _ebeveyn[_anahtar] = yeni;
        if (_hafizaSatirlari.Count > 0) HafizaKaydet();
    }

    // ---------------- ürün hafızası ----------------
    // Ürün seçilince ya da hatırlanan bir alan değişince satır işaretlenir; Kaydet'te bilgiler katalogdaki ürüne yazılır.
    readonly HashSet<DataGridViewRow> _hafizaSatirlari = new();

    /// <summary>Ürün satıra yazılmadan hemen önce (alt tablolar düzenlemelerini kaydetsin diye).</summary>
    public event Action<DataGridViewRow>? UrunUygulaniyor;
    /// <summary>Ürün (ve hafızası) satıra yazıldıktan sonra (alt tablolar yeniden yüklensin diye).</summary>
    public event Action<DataGridViewRow>? UrunUygulandi;

    IEnumerable<(int Sutun, UrunSecim Secim)> HafizaliSutunlar() =>
        _sutunlar.Select((a, i) => (i, a.Urun)).Where(x => x.Urun is { HafizaVar: true }).Select(x => (x.i, x.Urun!));

    bool HafizaIlgili(string alan) => _sutunlar.Any(a => a.Urun is { HafizaVar: true } u && (a.Anahtar == alan || u.Hatirla.Contains(alan)));

    /// <summary>Satırın hafızası Kaydet'te katalogdaki ürüne yazılacak (alt tablolar da çağırır).</summary>
    public void HafizaIsaretle(DataGridViewRow? r)
    {
        if (r is { IsNewRow: false, Index: >= 0 } && HafizaliSutunlar().Any()) _hafizaSatirlari.Add(r);
    }

    void HafizaKaydet()
    {
        var satirlar = _hafizaSatirlari.ToList();
        _hafizaSatirlari.Clear();
        foreach (var r in satirlar)
        {
            if (r.DataGridView != Izgara || r.Index < 0 || r.IsNewRow || r.Tag is not JsonObject o) continue;
            foreach (var grup in HafizaliSutunlar().GroupBy(x => x.Secim.HafizaAdi))
            {
                // Aynı hafıza birden çok sütunda (ör. üretici / tip / sistem kartı): ürünü ilk tanıyan sütun belirler.
                KatalogUrunu? urun = null;
                foreach (var (i, u) in grup)
                    if ((urun = u.Bul(_sutunlar[i].Anahtar, Convert.ToString(r.Cells[i].Value) ?? "", Katalog.Urunler)) != null) break;
                if (urun is null) continue;
                var secim = grup.First().Secim;
                var h = secim.HafizaCikar(urun, o);
                if (!UrunHafizasi.Anlamli(h)) continue;
                try { Katalog.HafizaYaz(urun, secim.HafizaAdi, h); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Ürün hafızası yazılamadı: " + ex.Message); }
            }
        }
    }

    // Seçilen ürünün hafızası satıra yazılır: alanlar üzerine yazılır, dolu alt liste farklıysa sorulur.
    void HafizaUygula(DataGridViewRow r, UrunSecim u, JsonObject h)
    {
        var o = SatirNesnesi(r);
        foreach (var k in u.Hatirla)
        {
            if (h[k] is not JsonNode n) continue;
            if (n is JsonArray a)
            {
                if (o[k] is JsonArray { Count: > 0 } mevcut && !JsonNode.DeepEquals(mevcut, a) &&
                    MessageBox.Show(FindForm(), $"Bu ürünün hafızada kayıtlı bir listesi var ({k}: {a.Count} satır).\nSatırdaki liste ({mevcut.Count} satır) hafızadakiyle değiştirilsin mi?",
                        Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) continue;
                o[k] = a.DeepClone();
            }
            else if (Izgara.Columns.Contains(k))
            {
                int ci = Izgara.Columns[k]!.Index;
                r.Cells[ci].Value = HucreDegeri(ci, J.Oku(h, k));
            }
            else o[k] = n.DeepClone();
        }
    }

    // ---------------- otomatik numara ----------------
    // Bu oturumda açılan satırlar: boş numara alanı (BMK, kablo, tel) koşulu sağlanınca doldurulur. Koşul sonradan bozulursa
    // (ör. yol verme 'surucu' olunca kontaktör BMK) elle değiştirilmemiş otomatik numara silinir. Kullanıcının yazdığı / sildiği alana dokunulmaz.
    sealed class SatirDurumu
    {
        public readonly HashSet<string> Dokunulan = new();
        public readonly Dictionary<string, string> Oto = new();
        public readonly Dictionary<string, int> Adet = new();   // otomatik verilen aralığın nokta / tel sayısı
    }
    readonly Dictionary<DataGridViewRow, SatirDurumu> _yeniSatirlar = new();
    bool _otoYaziyor, _urunYaziyor;

    void YeniSatir(DataGridViewRow? r)
    {
        if (r is { IsNewRow: false, Index: >= 0 } && _sutunlar.Any(a => a.Oto != null || a.Urun?.BmkAlani != null)) _yeniSatirlar.TryAdd(r, new());
    }

    string HucreMetni(DataGridViewRow r, int i) => _sutunlar[i].Tur == Tur.Onay ? (r.Cells[i].Value is true ? "true" : "") : Convert.ToString(r.Cells[i].Value) ?? "";

    string Deger(DataGridViewRow r, string k) => Izgara.Columns.Contains(k) ? HucreMetni(r, Izgara.Columns[k]!.Index) : J.Oku(r.Tag as JsonObject, k);

    // Sıradaki numara: projede (bu tablonun kaydedilmemiş eski hali hariç) ve ekrandaki satırlarda kullanılmayan ilk numara.
    string Sonraki(OtoTur tur, string onEk, int adet)
    {
        var satirlar = Izgara.Rows.Cast<DataGridViewRow>().Where(x => !x.IsNewRow).ToList();
        IEnumerable<string> ekran = tur == OtoTur.Tel
            ? satirlar.SelectMany(x => _sutunlar.Select((a, i) => (a, i)).Where(c => c.a.Oto?.Tur == OtoTur.Tel).Select(c => HucreMetni(x, c.i)))
            : satirlar.SelectMany(x => Enumerable.Range(0, _sutunlar.Length).Select(i => HucreMetni(x, i)));
        return OtoNumara.Sonraki(tur, onEk, adet, _ebeveyn?[_anahtar], ekran.ToList());
    }

    string? SutunOneki(int sutun) => OtoNumara.SutunOneki(Izgara.Rows.Cast<DataGridViewRow>().Where(x => !x.IsNewRow).Select(x => HucreMetni(x, sutun)));

    void OtoYaz(DataGridViewRow r, int sutun, string deger, int adet = 0)
    {
        _otoYaziyor = true;
        try { r.Cells[sutun].Value = HucreDegeri(sutun, deger); }
        finally { _otoYaziyor = false; }
        if (_yeniSatirlar.TryGetValue(r, out var d))
        {
            var k = _sutunlar[sutun].Anahtar;
            if (deger.Length > 0) { d.Oto[k] = deger; d.Adet[k] = adet; }
            else { d.Oto.Remove(k); d.Adet.Remove(k); }
        }
    }

    // PLC adresi: aynı sütundaki diğer satırların aralıklarından sonraki boş aralık (ör. X40-X47 varsa X50-X57; Delta AS: X0.0-X0.15 varsa X1.0).
    string SonrakiAdres(DataGridViewRow r, int sutun, string harf, int adet, int kelime) =>
        OtoNumara.SonrakiAdres(Izgara.Rows.Cast<DataGridViewRow>().Where(x => !x.IsNewRow && x != r).Select(x => HucreMetni(x, sutun)), harf, adet, kelime);

    // Satıra adres verilirken alttaki satırların bu oturumda otomatik verilmiş (elle değiştirilmemiş) adresleri sırayla yeniden verilir:
    // ör. önce genişleme modülü eklenip sonra üstüne CPU eklenince modül CPU'dan sonraki aralığa kayar.
    void AdresVer(DataGridViewRow r, int sutun, Oto oto, int adet)
    {
        var k = _sutunlar[sutun].Anahtar;
        var alt = Izgara.Rows.Cast<DataGridViewRow>()
            .Where(x => !x.IsNewRow && x.Index > r.Index && _yeniSatirlar.TryGetValue(x, out var dx) && !dx.Dokunulan.Contains(k)
                        && dx.Oto.TryGetValue(k, out var v) && HucreMetni(x, sutun).Trim() == v)
            .OrderBy(x => x.Index).ToList();
        foreach (var x in alt) OtoYaz(x, sutun, "");
        foreach (var x in alt.Prepend(r))
        {
            Func<string, string> dx = a => Deger(x, a);
            int n = x == r ? adet : oto.Adet?.Invoke(dx) ?? 1;
            if (x != r && oto.Kosul != null && !oto.Kosul(dx)) continue;
            OtoYaz(x, sutun, SonrakiAdres(x, sutun, oto.OnEk, n, oto.Kelime?.Invoke(dx) ?? 0), n);
        }
    }

    /// <summary>Tablo boşken eklenen ilk satırdan önce başa konacak satır (ör. PLC modüllerinde 'PLC giriş / çıkış' sayfasındaki CPU); null = yok.</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Func<JsonObject, JsonObject?>? IlkSatir { get; set; }

    // Seçilen / yazılan değer IlkSatir'ın ürün sütunundakiyle aynıysa (kullanıcı CPU'yu kendisi seçiyor) o satır; değilse null.
    JsonObject? IlkSatirEsi(string? secilen)
    {
        if (IlkSatir is null || _ebeveyn is null || string.IsNullOrWhiteSpace(secilen) || IlkSatir(_ebeveyn) is not { } o) return null;
        var s = Katalog.Norm(secilen).Trim();
        bool Ayni(string v) => (v = Katalog.Norm(v).Trim()).Length > 0 && (v == s || v.EndsWith(" " + s) || s.EndsWith(" " + v));   // "Delta AS228P-A" = "AS228P-A"
        return o.Any(kv => Izgara.Columns.Contains(kv.Key) && _sutunlar[Izgara.Columns[kv.Key]!.Index].Urun != null && Ayni(J.Oku(o, kv.Key))) ? o : null;
    }

    // CPU kendisi seçildiyse boş alanları (ör. BMK: 'PLC giriş / çıkış' sayfasındaki -A1) ilk satır bilgisinden alır; tabloda başka satırda olan değer alınmaz.
    void IlkSatirBilgisi(DataGridViewRow r, JsonObject o)
    {
        foreach (var kv in o)
        {
            if (!Izgara.Columns.Contains(kv.Key) || J.Oku(o, kv.Key).Trim() is not { Length: > 0 } v) continue;
            int ci = Izgara.Columns[kv.Key]!.Index;
            if (HucreMetni(r, ci).Trim().Length > 0 || _sutunlar[ci].Urun != null) continue;
            if (Izgara.Rows.Cast<DataGridViewRow>().Any(x => x != r && !x.IsNewRow && HucreMetni(x, ci).Trim() == v)) continue;
            r.Cells[ci].Value = HucreDegeri(ci, v);
        }
    }

    // Tablo boşsa IlkSatir'ın verdiği satır başa konur ve boş numaraları doldurulur.
    // secilen: kullanıcının o an yazdığı / seçtiği değer ilk satırdakiyle aynıysa (CPU'yu kendisi seçiyor) konmaz.
    void IlkSatiriKoy(string? secilen = null)
    {
        if (IlkSatir is null || _ebeveyn is null || Izgara.Rows.Cast<DataGridViewRow>().Any(x => !x.IsNewRow)) return;
        if (IlkSatir(_ebeveyn) is not { } o || IlkSatirEsi(secilen) != null) return;
        if (Izgara.IsCurrentCellInEditMode) Izgara.EndEdit();
        Izgara.Rows.Insert(0, 1);
        var r = Izgara.Rows[0];
        YeniSatir(r);
        _urunYaziyor = true;
        try
        {
            foreach (var kv in o)
                if (Izgara.Columns.Contains(kv.Key) && J.Oku(o, kv.Key).Trim().Length > 0)
                {
                    int ci = Izgara.Columns[kv.Key]!.Index;
                    r.Cells[ci].Value = HucreDegeri(ci, J.Oku(o, kv.Key));
                }
        }
        finally { _urunYaziyor = false; }
        OtoDoldur(r, urunle: true);
    }

    /// <param name="urunle">Satıra ürün seçildi: eski (yüklenen) satırlarda da boş numara alanları doldurulur.</param>
    void OtoDoldur(DataGridViewRow r, bool urunle)
    {
        if (_otoYaziyor || r.IsNewRow || r.Index < 0 || r.DataGridView != Izgara) return;
        bool yeni = _yeniSatirlar.TryGetValue(r, out var durum);
        if (!yeni && !urunle) return;
        Func<string, string> d = k => Deger(r, k);
        // 1) Geri alma: koşul bozulduysa otomatik numara silinir; tel sayısı değiştiyse (ör. motor 3 faz → L1) yeniden verilmek üzere silinir.
        //    Önce hepsi silinir ki yeniden verilen numaralar boşluk bırakmasın.
        if (durum != null)
            for (int i = 0; i < _sutunlar.Length; i++)
            {
                var a = _sutunlar[i];
                if (a.Oto is not { } oto || durum.Dokunulan.Contains(a.Anahtar) || !durum.Oto.TryGetValue(a.Anahtar, out var verilen)) continue;
                if (HucreMetni(r, i).Trim() != verilen) continue;
                bool kosul = oto.Kosul is null || oto.Kosul(d);
                bool adetDegisti = kosul && oto.Tur switch
                {
                    OtoTur.Tel => verilen.Split(',').Length != (oto.Adet?.Invoke(d) ?? 1),
                    OtoTur.Adres or OtoTur.Klemens => durum.Adet.TryGetValue(a.Anahtar, out var n) && n != (oto.Adet?.Invoke(d) ?? 1),   // ör. tür 8 DI → 16 DI
                    _ => false
                };
                if (!kosul || adetDegisti) OtoYaz(r, i, "");
            }
        // Yeni satırda kullanıcı numara dışında bir şey girmeden numara verilmez (boş bırakılan satır kaydedilmesin).
        if (!urunle && !_sutunlar.Select((a, i) => (a, i)).Any(x => x.a.Oto is null && HucreMetni(r, x.i).Trim().Length > 0)) return;
        // 2) Doldurma: boş ve koşulu sağlanan alanlara sıradaki numara
        for (int i = 0; i < _sutunlar.Length; i++)
        {
            var a = _sutunlar[i];
            if (a.Oto is not { } oto || durum?.Dokunulan.Contains(a.Anahtar) == true || durum?.Oto.ContainsKey(a.Anahtar) == true) continue;
            if (HucreMetni(r, i).Trim().Length > 0 || (oto.Kosul != null && !oto.Kosul(d))) continue;
            int adet = oto.Adet?.Invoke(d) ?? 1;
            if (oto.Tur == OtoTur.Adres)
            {
                AdresVer(r, i, oto, adet);
                continue;
            }
            var digerleri = Izgara.Rows.Cast<DataGridViewRow>().Where(x => !x.IsNewRow && x != r).Select(x => HucreMetni(x, i).Trim()).ToList();
            if (oto.Tur == OtoTur.Kopya)
            {
                var v = digerleri.Where(s => s.Length > 0).GroupBy(s => s).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
                if (v != null) OtoYaz(r, i, v);
                continue;
            }
            if (oto.Tur == OtoTur.Klemens)
            {
                var seri = OtoNumara.KlemensSeridi(digerleri, oto.OnEk);
                var ekran = Izgara.Rows.Cast<DataGridViewRow>().Where(x => !x.IsNewRow).SelectMany(x => Enumerable.Range(0, _sutunlar.Length).Select(c => HucreMetni(x, c))).ToList();
                if (seri != null) OtoYaz(r, i, OtoNumara.SonrakiKlemens(seri, adet, _ebeveyn?[_anahtar], ekran), adet);
                continue;
            }
            var onEk = oto.OnEkSec?.Invoke(d) ?? (oto.Tur == OtoTur.Bmk ? SutunOneki(i) ?? oto.OnEk : oto.OnEk);
            if (onEk.Length == 0 && oto.Tur != OtoTur.Tel) continue;
            OtoYaz(r, i, Sonraki(oto.Tur, onEk, adet), adet);
        }
    }

    // Aynı ürün tabloda başka bir satırda varsa, hatırlanan alanlardan boş kalanlar o satırdan alınır
    // (ör. ikinci DVP16SP11T satırına ilk DVP16SP11T satırının '8 DI / 8 DO' türü). Alt listelerdeki PLC adresleri alınmaz.
    void AyniUrunUygula(DataGridViewRow r, UrunSecim u, int sutun)
    {
        if (!u.HafizaVar) return;
        if (sutun < 0) sutun = Array.FindIndex(_sutunlar, a => ReferenceEquals(a.Urun, u));
        if (sutun < 0) return;
        var ad = HucreMetni(r, sutun).Trim();
        if (ad.Length == 0) return;
        var kaynak = Izgara.Rows.Cast<DataGridViewRow>().FirstOrDefault(x => x != r && !x.IsNewRow && string.Equals(HucreMetni(x, sutun).Trim(), ad, StringComparison.OrdinalIgnoreCase));
        if (kaynak is null) return;
        var o = kaynak.Tag is JsonObject t ? (JsonObject)t.DeepClone() : new JsonObject();
        for (int i = 0; i < _sutunlar.Length; i++)
            o[_sutunlar[i].Anahtar] = _sutunlar[i].Tur == Tur.Onay ? kaynak.Cells[i].Value is true : HucreMetni(kaynak, i);
        var h = UrunHafizasi.Olustur(u.Hatirla, o);
        var hedef = SatirNesnesi(r);
        foreach (var k in u.Hatirla)
        {
            if (h[k] is not JsonNode n) continue;
            if (Izgara.Columns.Contains(k))
            {
                int ci = Izgara.Columns[k]!.Index;
                if (HucreMetni(r, ci).Trim().Length == 0) r.Cells[ci].Value = HucreDegeri(ci, J.Oku(h, k));
            }
            else if (hedef[k] is null || hedef[k] is JsonArray { Count: 0 } || (hedef[k] is JsonValue && J.Oku(hedef, k).Trim().Length == 0))
                hedef[k] = n.DeepClone();
        }
    }

    /// <summary>Seçili (yoksa geçerli) satırlarda boş otomatik alanları doldurur; önceden eklenmiş satırlar için.</summary>
    public void BoslariDoldur()
    {
        if (_ebeveyn is null) return;
        if (Izgara.IsCurrentCellInEditMode) Izgara.EndEdit();
        var satirlar = Izgara.SelectedRows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).OrderBy(r => r.Index).ToList();
        if (satirlar.Count == 0 && Izgara.CurrentCell is { } c && !Izgara.Rows[c.RowIndex].IsNewRow) satirlar.Add(Izgara.Rows[c.RowIndex]);
        foreach (var r in satirlar) OtoDoldur(r, urunle: true);
        Bildir();
    }

    // Ürüne bağlı BMK (ör. kontaktör tipi seçilince Kontaktör BMK boşsa -K…)
    void UrunBmk(DataGridViewRow r, UrunSecim u, KatalogUrunu urun)
    {
        if (u.BmkAlani is not { } b || !Izgara.Columns.Contains(b.Alan)) return;
        int ci = Izgara.Columns[b.Alan]!.Index;
        if (HucreMetni(r, ci).Trim().Length == 0)
        {
            var onEk = b.OnEk.Length == 0 ? OtoNumara.KategoriOneki(urun.Kategori) : SutunOneki(ci) ?? b.OnEk;
            if (!string.IsNullOrEmpty(onEk)) OtoYaz(r, ci, Sonraki(OtoTur.Bmk, onEk, 1));
        }
        // Ürün seçilen cihazın BMK'si artık koşula bağlı otomatik numara değil: koşul kuralı (ör. güvenlikte röle yalnız
        // acil stop / bariyerde) onu geri almasın. Kullanıcının yazdığı gibi sayılır.
        if (HucreMetni(r, ci).Trim().Length > 0 && _yeniSatirlar.TryGetValue(r, out var d))
        {
            d.Oto.Remove(b.Alan);
            d.Adet.Remove(b.Alan);
            d.Dokunulan.Add(b.Alan);
        }
    }

    void SatirSil()
    {
        var satirlar = Izgara.SelectedRows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
        if (satirlar.Count == 0 && Izgara.CurrentCell is { } c && !Izgara.Rows[c.RowIndex].IsNewRow) satirlar.Add(Izgara.Rows[c.RowIndex]);
        foreach (var r in satirlar) Izgara.Rows.Remove(r);
        Bildir();
    }

    void Tasi(int yon)
    {
        if (Izgara.CurrentCell is null) return;
        int i = Izgara.CurrentCell.RowIndex, j = i + yon, col = Izgara.CurrentCell.ColumnIndex;
        int son = Izgara.Rows.Count - (Izgara.AllowUserToAddRows ? 2 : 1);
        if (Izgara.Rows[i].IsNewRow || j < 0 || j > son) return;
        if (Izgara.IsCurrentCellInEditMode) Izgara.EndEdit();
        var r = Izgara.Rows[i];
        Izgara.Rows.RemoveAt(i);
        Izgara.Rows.Insert(j, r);
        Izgara.CurrentCell = Izgara.Rows[j].Cells[col];
        Bildir();
    }

    // ---------------- katalogdan ürün seçimi ----------------
    void UrunHucreCiz(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || _sutunlar[e.ColumnIndex].Urun is null || e.Graphics is null) return;
        e.Paint(e.CellBounds, DataGridViewPaintParts.All);
        var r = new Rectangle(e.CellBounds.Right - 15, e.CellBounds.Top, 13, e.CellBounds.Height - 1);
        bool sec = (e.State & DataGridViewElementStates.Selected) != 0;
        TextRenderer.DrawText(e.Graphics, "▾", Izgara.Font, r, sec ? Color.White : Color.FromArgb(0, 90, 160), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        e.Handled = true;
    }

    /// <summary>Hücrenin altında ürün listesini açar.</summary>
    public void UrunAc(int satir, int sutun)
    {
        if (_ebeveyn is null || _sutunlar[sutun].Urun is not { } u) return;
        if (Izgara.IsCurrentCellInEditMode) Izgara.EndEdit();
        var rect = Izgara.RectangleToScreen(Izgara.GetCellDisplayRectangle(sutun, satir, false));
        var mevcut = Convert.ToString(Izgara.Rows[satir].Cells[sutun].Value) ?? "";
        var satirNesnesi = Izgara.Rows[satir];
        UrunSecici.Ac(this, rect, u, mevcut, urun => UrunYaz(satirNesnesi, u, urun, sutun), metin => SerbestYaz(satirNesnesi, sutun, metin));
    }

    // Yeni satıra (en alttaki boş satır) yazılacaksa önce gerçek satır açılır.
    DataGridViewRow GercekSatir(DataGridViewRow r)
    {
        if (r.Index >= 0 && !r.IsNewRow) return r;
        int i = Izgara.Rows.Count - (Izgara.AllowUserToAddRows ? 1 : 0);
        Izgara.Rows.Insert(i, 1);
        YeniSatir(Izgara.Rows[i]);
        return Izgara.Rows[i];
    }

    /// <summary>Seçilen ürünü satırın ilgili sütunlarına yazar (ör. sigorta: değer, tip, kutup).</summary>
    public void UrunYaz(DataGridViewRow satir, UrunSecim u, KatalogUrunu urun, int sutun = -1)
    {
        var secilen = urun.Kod.Length > 0 ? urun.Kod : urun.Ad;
        if (satir.IsNewRow || satir.Index < 0) IlkSatiriKoy(secilen);
        var r = GercekSatir(satir);
        UrunUygulaniyor?.Invoke(r);
        _urunYaziyor = true;
        try
        {
            if (IlkSatirEsi(secilen) is { } ilk) IlkSatirBilgisi(r, ilk);
            foreach (var (alan, deger) in u.Degerler(urun, k => Izgara.Columns.Contains(k) ? Convert.ToString(r.Cells[k].Value) : null))
            {
                if (!Izgara.Columns.Contains(alan)) continue;
                int ci = Izgara.Columns[alan]!.Index;
                r.Cells[ci].Value = HucreDegeri(ci, deger);
            }
            if (u.HafizaVar && urun.SatirHafizasi(u.HafizaAdi) is { } h) HafizaUygula(r, u, h);
            AyniUrunUygula(r, u, sutun);
        }
        finally { _urunYaziyor = false; }
        if (u.HafizaVar) HafizaIsaretle(r);
        UrunBmk(r, u, urun);
        OtoDoldur(r, urunle: true);
        if (sutun >= 0) Izgara.CurrentCell = r.Cells[sutun];
        UrunUygulandi?.Invoke(r);
        Izgara.Focus();
        Bildir();
    }

    void SerbestYaz(DataGridViewRow satir, int sutun, string metin)
    {
        if (satir.IsNewRow || satir.Index < 0) IlkSatiriKoy(metin);
        var r = GercekSatir(satir);
        r.Cells[sutun].Value = HucreDegeri(sutun, metin);
        Izgara.CurrentCell = r.Cells[sutun];
        Izgara.Focus();
        Bildir();
    }

    void IzgaraTus(object? sender, KeyEventArgs e)
    {
        if ((e.KeyCode == Keys.F4 || (e.Alt && e.KeyCode == Keys.Down)) && Izgara.CurrentCell is { } cc && _sutunlar[cc.ColumnIndex].Urun != null && !Izgara.IsCurrentCellInEditMode)
        {
            UrunAc(cc.RowIndex, cc.ColumnIndex);
            e.Handled = true;
            return;
        }
        if (e.Control && e.KeyCode == Keys.V)
        {
            Yapistir();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Delete && Izgara.SelectedRows.Count == 0 && !Izgara.IsCurrentCellInEditMode)
        {
            foreach (DataGridViewCell c in Izgara.SelectedCells)
                if (c.OwningRow is { IsNewRow: false } && !c.ReadOnly) c.Value = c is DataGridViewCheckBoxCell ? false : "";
            e.Handled = true;
        }
    }

    void Yapistir()
    {
        var metin = Clipboard.GetText();
        if (string.IsNullOrEmpty(metin)) return;
        var satirlar = metin.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
        int r0 = Math.Max(0, Izgara.CurrentCell?.RowIndex ?? 0), c0 = Math.Max(0, Izgara.CurrentCell?.ColumnIndex ?? 0);
        for (int i = 0; i < satirlar.Length; i++)
        {
            int r = r0 + i;
            while (r >= Izgara.Rows.Count - (Izgara.AllowUserToAddRows ? 1 : 0)) Izgara.Rows.Insert(Izgara.Rows.Count - (Izgara.AllowUserToAddRows ? 1 : 0), 1);
            var hucreler = satirlar[i].Split('\t');
            for (int j = 0; j < hucreler.Length && c0 + j < Izgara.ColumnCount; j++)
                if (!Izgara.Columns[c0 + j].ReadOnly) Izgara.Rows[r].Cells[c0 + j].Value = HucreDegeri(c0 + j, hucreler[j]);
        }
        Bildir();
    }
}

/// <summary>Metin listesi (her satır bir madde).</summary>
public sealed class ListeDuzenleyici : GroupBox, IDuzenleyici
{
    public event EventHandler? Degisti;

    public ListeDuzenleyici(string baslik, JsonObject ebeveyn, string anahtar, int yukseklik = 220, string? aciklama = null)
    {
        Text = baslik;
        Dock = DockStyle.Top;
        Height = yukseklik;
        Padding = new Padding(8, 6, 8, 8);
        var tb = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true, WordWrap = true };
        tb.Lines = J.Dizi(ebeveyn, anahtar).Select(n => n?.ToString() ?? "").ToArray();
        tb.TextChanged += (_, _) =>
        {
            var a = new JsonArray();
            foreach (var s in tb.Lines) if (s.Trim().Length > 0) a.Add(s.Trim());
            ebeveyn[anahtar] = a;
            Degisti?.Invoke(this, EventArgs.Empty);
        };
        Controls.Add(tb);
        if (aciklama != null) Controls.Add(new Label { Text = aciklama, Dock = DockStyle.Top, Height = 22, ForeColor = Color.DimGray });
    }

    public void Kaydet() { }
}

/// <summary>Uzak G/Ç modülleri ve seçili modülün 16 biti.</summary>
public sealed class UzakDuzenleyici : Panel, IDuzenleyici
{
    readonly TabloDuzenleyici _moduller;
    readonly DataGridView _bitler = new();
    bool _yukleniyor;
    public event EventHandler? Degisti;

    public UzakDuzenleyici(JsonObject proje)
    {
        Dock = DockStyle.Top;
        Height = 760;
        _moduller = new TabloDuzenleyici("Uzak giriş modülleri (her modül bir şema sayfası)", proje, "remote", new[]
        {
            new Alan("word", "Veri kelimesi", Genislik: 80), new Alan("modul", "Modül BMK", Genislik: 80), new Alan("tip", "Tip", Genislik: 110, Urun: UrunSecim.Yap("PLC modülü", "tip=markaKod").Hafiza("uzakModul", "kanal, silindirTip")),
            new Alan("baglanti", "Bağlantı açıklaması", Genislik: 170), new Alan("master", "Bağlı olduğu modül", Genislik: 90), new Alan("port", "Port", Genislik: 45),
            new Alan("kablo", "Kablo", Genislik: 60), new Alan("kabloTip", "Kablo tipi", Genislik: 130, Urun: UrunSecim.Yap("kablo,konnektör", "kabloTip=kodDeger")),
            new Alan("kanal", "Kanal adı", Tur.Secim, new[] { "ch", "m12" }, 70), new Alan("bg", "Sensör no öneki", Genislik: 70),
            new Alan("silindirTip", "Silindir sensörü tipi", Genislik: 110), new Alan("not", "Sayfa notu", Genislik: 220)
        }, 300, "Modülü seçin, bitlerini aşağıda yazın. 'Bağlı olduğu modül' valf adasındaki master modülün BMK'sıdır (ör. -A4.2).");
        _moduller.Degisti += (_, _) => Degisti?.Invoke(this, EventArgs.Empty);

        var grup = new GroupBox { Text = "Seçili modülün girişleri (16 bit)", Dock = DockStyle.Top, Height = 450, Padding = new Padding(6) };
        var b = _bitler;
        b.Dock = DockStyle.Fill;
        b.AllowUserToAddRows = false;
        b.AllowUserToDeleteRows = false;
        b.RowHeadersVisible = false;
        b.BackgroundColor = SystemColors.Window;
        b.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        b.Columns.Add(new DataGridViewTextBoxColumn { Name = "bit", HeaderText = "Bit", Width = 90, ReadOnly = true });
        b.Columns.Add(new DataGridViewTextBoxColumn { Name = "aciklama", HeaderText = "Açıklama (boş = yedek)", Width = 360 });
        b.Columns.Add(new DataGridViewCheckBoxColumn { Name = "silindir", HeaderText = "Silindir sensörü", Width = 110 });
        b.CurrentCellDirtyStateChanged += (_, _) => { if (b.CurrentCell is DataGridViewCheckBoxCell) b.CommitEdit(DataGridViewDataErrorContexts.Commit); };
        b.CellValueChanged += (_, _) => BitleriYaz();
        b.KeyDown += (_, e) =>
        {
            if (!(e.Control && e.KeyCode == Keys.V) || b.CurrentCell is null) return;
            var satirlar = Clipboard.GetText().Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
            for (int i = 0; i < satirlar.Length && b.CurrentCell.RowIndex + i < b.Rows.Count; i++)
                b.Rows[b.CurrentCell.RowIndex + i].Cells[1].Value = satirlar[i].Split('\t')[0];
            e.Handled = true;
        };
        grup.Controls.Add(b);

        _moduller.Izgara.CurrentCellChanged += (_, _) => BitleriYukle();
        Controls.Add(grup);
        Controls.Add(_moduller);
        BitleriYukle();
    }

    DataGridViewRow? SeciliModul()
    {
        var c = _moduller.Izgara.CurrentCell;
        if (c is null) return null;
        var r = _moduller.Izgara.Rows[c.RowIndex];
        return r.IsNewRow ? null : r;
    }

    void BitleriYukle()
    {
        _yukleniyor = true;
        _bitler.Rows.Clear();
        var r = SeciliModul();
        if (r != null)
        {
            var o = _moduller.SatirNesnesi(r);
            var word = Convert.ToString(r.Cells["word"].Value) ?? "";
            var bits = o["bits"] as JsonArray;
            var sil = (o["silindir"] as JsonArray ?? new JsonArray()).Select(n => int.TryParse(n?.ToString(), out var v) ? v : -1).ToHashSet();
            for (int i = 0; i < 16; i++)
                _bitler.Rows.Add(word + "." + i, bits != null && i < bits.Count ? bits[i]?.ToString() ?? "" : "", sil.Contains(i));
        }
        _bitler.Enabled = r != null;
        _yukleniyor = false;
    }

    void BitleriYaz()
    {
        if (_yukleniyor) return;
        var r = SeciliModul();
        if (r is null) return;
        var o = _moduller.SatirNesnesi(r);
        var bits = new JsonArray();
        var sil = new JsonArray();
        for (int i = 0; i < _bitler.Rows.Count; i++)
        {
            bits.Add(Convert.ToString(_bitler.Rows[i].Cells[1].Value) ?? "");
            if (_bitler.Rows[i].Cells[2].Value is true) sil.Add(i);
        }
        o["bits"] = bits;
        o["silindir"] = sil;
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    public void Kaydet() => _moduller.Kaydet();
}

/// <summary>Üst tablo + seçili satırın alt dizisi (ör. servo eksenleri → CN1 sinyalleri, fişler → pinler).</summary>
public sealed class AltTabloDuzenleyici : Panel, IDuzenleyici
{
    readonly TabloDuzenleyici _ana, _alt;
    readonly string _altBaslik, _altAnahtar;
    DataGridViewRow? _satir;
    public event EventHandler? Degisti;

    public AltTabloDuzenleyici(TabloDuzenleyici ana, string altBaslik, string altAnahtar, Alan[] altSutunlar, int altYukseklik, string? altAciklama,
        params (string Ad, Func<JsonObject, JsonArray> Uret)[] hazirlar)
    {
        _ana = ana; _altBaslik = altBaslik; _altAnahtar = altAnahtar;
        Dock = DockStyle.Top;
        _alt = new TabloDuzenleyici(altBaslik, null, altAnahtar, altSutunlar, altYukseklik, altAciklama);
        foreach (var h in hazirlar) _alt.DugmeEkle(h.Ad, () => HazirYaz(h.Uret));
        Height = ana.Height + 8 + altYukseklik;
        _ana.Degisti += (_, _) => Degisti?.Invoke(this, EventArgs.Empty);
        _alt.Degisti += (_, _) => { _ana.HafizaIsaretle(_satir); Degisti?.Invoke(this, EventArgs.Empty); };
        // Üst satırda ürün seçilince: önce alt tablodaki düzenlemeler satıra yazılır, ürün hafızası gelince alt tablo yeniden yüklenir.
        _ana.UrunUygulaniyor += r => { if (ReferenceEquals(r, _satir)) _alt.Kaydet(); };
        _ana.UrunUygulandi += r => { if (ReferenceEquals(r, _satir)) _alt.Baglan(_ana.SatirNesnesi(r)); };
        _ana.Izgara.CurrentCellChanged += (_, _) => SatirDegisti();
        _ana.Izgara.UserAddedRow += (_, _) => SatirDegisti();
        _ana.Izgara.CellValueChanged += (_, e) => { if (_satir != null && e.RowIndex == _satir.Index) BaslikYaz(); };
        Controls.Add(_alt);
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
        Controls.Add(_ana);
        SatirDegisti();
    }

    void SatirDegisti()
    {
        var c = _ana.Izgara.CurrentCell;
        DataGridViewRow? r = c is null || c.RowIndex < 0 ? null : _ana.Izgara.Rows[c.RowIndex];
        if (r is { IsNewRow: true }) r = null;
        if (ReferenceEquals(r, _satir)) return;
        _alt.Kaydet(); // önceki satırın alt dizisi kendi nesnesine yazılır
        _satir = r;
        _alt.Baglan(r is null ? null : _ana.SatirNesnesi(r));
        BaslikYaz();
    }

    void BaslikYaz()
    {
        var ad = _satir is null ? "" : string.Join("  ", _satir.Cells.Cast<DataGridViewCell>().Take(2).Select(x => Convert.ToString(x.Value) ?? "").Where(s => s.Length > 0));
        _alt.Text = _altBaslik + (_satir is null ? " — üst tablodan bir satır seçin" : " — " + (ad.Length > 0 ? ad : "yeni satır"));
    }

    void HazirYaz(Func<JsonObject, JsonArray> uret)
    {
        if (_satir is null || _satir.Index < 0)
        {
            MessageBox.Show(FindForm(), "Önce üst tablodan bir satır seçin.", _altBaslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        _alt.Kaydet();
        var o = _ana.SatirNesnesi(_satir);
        if (J.Dizi(o, _altAnahtar).Count > 0 &&
            MessageBox.Show(FindForm(), "Bu satırın listesi dolu. Silinip hazır liste yazılsın mı?", _altBaslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        o[_altAnahtar] = uret(o);
        _alt.Baglan(o);
        _ana.HafizaIsaretle(_satir);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    public void Kaydet()
    {
        _alt.Kaydet();
        _ana.Kaydet(); // satır nesneleri yenilenir (alt diziler kopyalanarak)
        _alt.Baglan(_satir is null || _satir.Index < 0 ? null : _ana.SatirNesnesi(_satir), false);
    }
}

/// <summary>Makine görselleri: proje klasörüne kopyalanır, şemada ayrı sayfa olur.</summary>
public sealed class GorselDuzenleyici : Panel, IDuzenleyici
{
    readonly JsonObject _proje;
    readonly Func<string?> _klasor;
    readonly ListBox _liste = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    readonly PictureBox _resim = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
    readonly TextBox _aciklama = new() { Dock = DockStyle.Fill };
    readonly TextBox _yer = new() { Dock = DockStyle.Fill };
    readonly TextBox _baslik = new() { Dock = DockStyle.Fill, PlaceholderText = "boş = Makine görselleri" };
    bool _yukleniyor;
    public event EventHandler? Degisti;

    JsonArray Dizi => J.Dizi(_proje, "gorseller");

    public GorselDuzenleyici(JsonObject proje, Func<string?> projeKlasoru)
    {
        _proje = proje; _klasor = projeKlasoru;
        Dock = DockStyle.Top;
        Height = 620;
        var sol = new Panel { Dock = DockStyle.Left, Width = 330, Padding = new Padding(0, 0, 8, 0) };
        var arac = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, WrapContents = false };
        void Dugme(string t, Action a) { var b = new Button { Text = t, AutoSize = t.Length > 1, Width = 36 }; b.Click += (_, _) => a(); arac.Controls.Add(b); }
        Dugme("Görsel ekle…", Ekle);
        Dugme("Kaldır", Kaldir);
        Dugme("▲", () => Tasi(-1));
        Dugme("▼", () => Tasi(1));
        sol.Controls.Add(_liste);
        sol.Controls.Add(arac);
        sol.Controls.Add(new Label { Dock = DockStyle.Top, Height = 54, ForeColor = Color.DimGray, Text = "Her görsel şemada ayrı bir sayfa olur (A3, açıklamasıyla). Dosyalar proje klasöründeki 'gorseller' klasörüne kopyalanır." });

        var sag = new Panel { Dock = DockStyle.Fill };
        var form = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 96, ColumnCount = 2 };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        form.Controls.Add(new Label { Text = "Açıklama", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        form.Controls.Add(_aciklama, 1, 0);
        form.Controls.Add(new Label { Text = "Yer kodu", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        form.Controls.Add(_yer, 1, 1);
        form.Controls.Add(new Label { Text = "Sayfa başlığı", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
        form.Controls.Add(_baslik, 1, 2);
        sag.Controls.Add(_resim);
        sag.Controls.Add(form);
        Controls.Add(sag);
        Controls.Add(sol);

        _liste.SelectedIndexChanged += (_, _) => Goster();
        _aciklama.TextChanged += (_, _) => AlanYaz("aciklama", _aciklama.Text);
        _yer.TextChanged += (_, _) => AlanYaz("yer", _yer.Text);
        _baslik.TextChanged += (_, _) => AlanYaz("baslik", _baslik.Text);
        Listele(0);
    }

    void Listele(int sec)
    {
        _liste.Items.Clear();
        foreach (var g in Dizi.OfType<JsonObject>())
        {
            var a = J.Oku(g, "aciklama");
            _liste.Items.Add(a.Length > 0 ? a : Path.GetFileName(J.Oku(g, "dosya")));
        }
        if (_liste.Items.Count > 0) _liste.SelectedIndex = Math.Clamp(sec, 0, _liste.Items.Count - 1);
        else Goster();
    }

    JsonObject? Secili => _liste.SelectedIndex >= 0 && _liste.SelectedIndex < Dizi.Count ? Dizi[_liste.SelectedIndex] as JsonObject : null;

    void Goster()
    {
        _yukleniyor = true;
        var g = Secili;
        _aciklama.Text = J.Oku(g, "aciklama");
        _yer.Text = J.Oku(g, "yer");
        _baslik.Text = J.Oku(g, "baslik");
        _aciklama.Enabled = _yer.Enabled = _baslik.Enabled = g != null;
        var eski = _resim.Image;
        _resim.Image = null;
        eski?.Dispose();
        var yol = g is null ? null : TamYol(J.Oku(g, "dosya"));
        if (yol != null && File.Exists(yol))
        {
            try
            {
                using var fs = File.OpenRead(yol);
                using var img = Image.FromStream(fs);
                _resim.Image = new Bitmap(img);
            }
            catch { }
        }
        _yukleniyor = false;
    }

    string? TamYol(string rel)
    {
        if (rel.Length == 0) return null;
        if (Path.IsPathRooted(rel)) return rel;
        var k = _klasor();
        return k is null ? null : Path.Combine(k, rel.Replace('/', Path.DirectorySeparatorChar));
    }

    void AlanYaz(string k, string v)
    {
        if (_yukleniyor || Secili is not { } g) return;
        g[k] = v;
        if (k == "aciklama" && _liste.SelectedIndex >= 0)
        {
            _yukleniyor = true;
            _liste.Items[_liste.SelectedIndex] = v.Length > 0 ? v : Path.GetFileName(J.Oku(g, "dosya"));
            _yukleniyor = false;
        }
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    void Ekle()
    {
        var k = _klasor();
        if (k is null)
        {
            MessageBox.Show(FindForm(), "Görsel eklemeden önce projeyi kaydedin (görseller proje klasörüne kopyalanır).", "Makine görselleri", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var d = new OpenFileDialog { Multiselect = true, Filter = "Resimler|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm dosyalar|*.*", Title = "Makine görseli seç" };
        if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
        var hedefKlasor = Path.Combine(k, "gorseller");
        Directory.CreateDirectory(hedefKlasor);
        foreach (var f in d.FileNames)
        {
            var ad = string.Concat(Path.GetFileNameWithoutExtension(f).Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '_'));
            var uz = Path.GetExtension(f).ToLowerInvariant();
            var hedef = Path.Combine(hedefKlasor, ad + uz);
            if (!string.Equals(Path.GetFullPath(f), Path.GetFullPath(hedef), StringComparison.OrdinalIgnoreCase))
            {
                for (int n = 2; File.Exists(hedef); n++) hedef = Path.Combine(hedefKlasor, ad + "_" + n + uz);
                File.Copy(f, hedef);
            }
            Dizi.Add(new JsonObject { ["dosya"] = "gorseller/" + Path.GetFileName(hedef), ["aciklama"] = "", ["yer"] = "+MAK" });
        }
        Listele(Dizi.Count - 1);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    void Kaldir()
    {
        int i = _liste.SelectedIndex;
        if (i < 0) return;
        Dizi.RemoveAt(i);
        Listele(i);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    void Tasi(int yon)
    {
        int i = _liste.SelectedIndex, j = i + yon;
        if (i < 0 || j < 0 || j >= Dizi.Count) return;
        var n = Dizi[i]!;
        Dizi.RemoveAt(i);
        Dizi.Insert(j, n);
        Listele(j);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    public void Kaydet() { }
}
