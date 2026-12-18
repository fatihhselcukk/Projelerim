using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

namespace ElektrikProjeOlusturucu;

public sealed class AnaForm : Form
{
    JsonObject _proje = new();
    string? _dosya;
    bool _degisti;
    bool _calisiyor;
    readonly ListBox _bolumler = new() { Dock = DockStyle.Fill, IntegralHeight = false, Font = new Font("Segoe UI", 10f), ItemHeight = 26, DrawMode = DrawMode.OwnerDrawFixed };
    readonly KaymayanPanel _icerik = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10) };
    readonly List<IDuzenleyici> _aktif = new();
    readonly ToolStripStatusLabel _durum = new() { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    readonly ToolStrip _arac = new() { GripStyle = ToolStripGripStyle.Hidden, Padding = new Padding(6, 2, 6, 2), ImageScalingSize = new Size(20, 20) };
    string? _sonCikti;

    static readonly string[] Bolumler =
    {
        "Proje bilgileri", "İşaretler ve renkler", "Ana besleme", "Motorlar", "Servo eksenleri", "24 VDC dağıtım", "Güvenlik",
        "PLC giriş / çıkış", "PLC modülleri ve panel", "Ethernet", "Valf adası", "Uzak G/Ç", "Klemensler", "Kablolar",
        "Fiş / soket tabloları", "Teller", "Cihaz listesi", "Notlar", "Makine görselleri", "Pano yerleşimi"
    };

    public AnaForm(string? acilacak)
    {
        Text = "Elektrik Proje Oluşturucu";
        Size = new Size(1400, 900);
        OtoNumara.Proje = () => _proje;   // yeni satırlarda sıradaki BMK / kablo / tel numarası bu projeye göre
        MinimumSize = new Size(1000, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9f);

        ToolStripButton Dugme(string metin, string ipucu, Action is_)
        {
            var b = new ToolStripButton(metin) { ToolTipText = ipucu, DisplayStyle = ToolStripItemDisplayStyle.Text, Padding = new Padding(4, 2, 4, 2) };
            b.Click += (_, _) => { if (!_calisiyor) is_(); };
            _arac.Items.Add(b);
            return b;
        }
        Dugme("Yeni", "Boş bir proje başlat", Yeni);
        Dugme("Aç…", "proje.json aç", Ac);
        Dugme("Kaydet", "Projeyi kaydet (Ctrl+S)", () => Kaydet(false));
        Dugme("Farklı kaydet…", "Projeyi yeni bir klasöre kaydet", () => Kaydet(true));
        _arac.Items.Add(new ToolStripSeparator());
        Dugme("Örnek projeyi aç", "OTM 26-96-0001 örneğini aç", OrnekAc);
        Dugme("EPLAN PDF'ten al…", "EPLAN'dan basılmış PDF projesini okuyup düzenlenebilir projeye çevirir: kapak, PLC giriş / çıkışları, modüller, cihaz listesi, fiş tabloları; diğer sayfalar görsel olarak eklenir", EplanAl);
        Dugme("Ürün kataloğu…", "Sigorta, röle, PLC … seçim listesini düzenle; Excel malzeme listesinden ürün al; yeni ürünü veri sayfasından ekle", KatalogAc);
        Dugme("Numaralandır…", "Kablo (-W) ve tel numaralarını sizin verdiğiniz başlangıç numarasından yeniden sırala", Numaralandir);
        _arac.Items.Add(new ToolStripSeparator());
        var onizle = Dugme("Önizle", "Şemayı tarayıcıda aç (PDF yazmadan)", Onizle);
        var olustur = Dugme("Oluştur (PDF + Excel)", "Elektrik şeması PDF'i ve Excel listelerini üret", Olustur);
        olustur.Font = new Font(Font, FontStyle.Bold);
        olustur.ForeColor = Color.FromArgb(0, 90, 160);
        Dugme("Çıktı klasörü", "Üretilen dosyaların klasörünü aç", CiktiAc);

        _bolumler.Items.AddRange(Bolumler);
        _bolumler.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            bool sec = (e.State & DrawItemState.Selected) != 0;
            using var arka = new SolidBrush(sec ? Color.FromArgb(0, 90, 160) : Color.FromArgb(245, 246, 248));
            e.Graphics.FillRectangle(arka, e.Bounds);
            TextRenderer.DrawText(e.Graphics, Bolumler[e.Index], _bolumler.Font, new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height), sec ? Color.White : Color.FromArgb(30, 30, 30), TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        };
        _bolumler.BackColor = Color.FromArgb(245, 246, 248);
        _bolumler.BorderStyle = BorderStyle.None;
        _bolumler.SelectedIndexChanged += (_, _) => BolumGoster();

        var sol = new Panel { Dock = DockStyle.Left, Width = 210, Padding = new Padding(0, 8, 0, 0), BackColor = Color.FromArgb(245, 246, 248) };
        sol.Controls.Add(_bolumler);
        var durum = new StatusStrip();
        durum.Items.Add(_durum);

        Controls.Add(_icerik);
        Controls.Add(sol);
        Controls.Add(_arac);
        Controls.Add(durum);

        KeyPreview = true;
        KeyDown += (_, e) => { if (e.Control && e.KeyCode == Keys.S) { Kaydet(false); e.SuppressKeyPress = true; } };
        FormClosing += (_, e) => { if (!KaydetsinMi()) e.Cancel = true; };

        if (acilacak != null && File.Exists(acilacak)) Yukle(acilacak);
        else ProjeAyarla(BosProje(), null);
        if (Uretici.TarayiciYolu() is null) Durum("Uyarı: Microsoft Edge bulunamadı; PDF üretilemez.");
    }

    // ---------------- proje dosyası ----------------
    internal static JsonObject BosProje()
    {
        var yol = Path.Combine(Uretici.SablonKlasoru, "bos_proje.json");
        if (File.Exists(yol)) return JsonNode.Parse(File.ReadAllText(yol))!.AsObject();
        return new JsonObject { ["surum"] = 1, ["meta"] = new JsonObject { ["belge"] = "Elektrik Şeması", ["durum"] = "TASLAK", ["rev"] = "00" } };
    }

    void ProjeAyarla(JsonObject p, string? dosya)
    {
        _proje = p;
        _dosya = dosya;
        _degisti = false;
        BaslikGuncelle();
        int i = Math.Max(0, _bolumler.SelectedIndex);
        _bolumler.SelectedIndex = -1;
        _bolumler.SelectedIndex = i;
        Durum(dosya is null ? "Yeni proje. Kaydedince proje klasörü oluşur; çıktılar 'cikti' alt klasörüne yazılır." : "Açıldı: " + dosya);
    }

    void BaslikGuncelle()
    {
        var ad = J.Oku(_proje["meta"] as JsonObject, "projeNo");
        Text = (ad.Length > 0 ? ad + " — " : "") + (_dosya ?? "kaydedilmemiş proje") + (_degisti ? " *" : "") + " — Elektrik Proje Oluşturucu";
    }

    void Degisti(object? s, EventArgs e)
    {
        if (_degisti) return;
        _degisti = true;
        BaslikGuncelle();
    }

    void Durum(string m) => _durum.Text = m;

    void DuzenleyicileriKaydet()
    {
        foreach (var d in _aktif) d.Kaydet();
    }

    bool KaydetsinMi()
    {
        if (!_degisti) return true;
        var r = MessageBox.Show(this, "Projede kaydedilmemiş değişiklikler var. Kaydedilsin mi?", "Elektrik Proje Oluşturucu", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (r == DialogResult.Cancel) return false;
        if (r == DialogResult.Yes) return Kaydet(false);
        return true;
    }

    void Yeni()
    {
        if (!KaydetsinMi()) return;
        ProjeAyarla(BosProje(), null);
    }

    void Ac()
    {
        if (!KaydetsinMi()) return;
        using var d = new OpenFileDialog { Filter = "Proje dosyası (proje.json)|*.json", Title = "Proje aç" };
        if (d.ShowDialog(this) == DialogResult.OK) Yukle(d.FileName);
    }

    void OrnekAc()
    {
        if (!KaydetsinMi()) return;
        var yol = Path.Combine(AppContext.BaseDirectory, "ornek", "proje.json");
        if (!File.Exists(yol)) { MessageBox.Show(this, "Örnek proje bulunamadı: " + yol, Text); return; }
        Yukle(yol);
    }

    // EPLAN PDF → yeni proje klasörü (Belgelerim\Elektrik Projeleri\<PDF adı>), kaydedilmiş olarak açılır
    async void EplanAl()
    {
        if (!KaydetsinMi()) return;
        using var d = new OpenFileDialog { Filter = "EPLAN PDF projesi (*.pdf)|*.pdf", Title = "EPLAN'dan basılmış PDF projesini seçin" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        var pdf = d.FileName;
        var klasor = EplanAktarici.VarsayilanKlasor(pdf);
        _calisiyor = true;
        UseWaitCursor = true;
        _arac.Enabled = false;
        try
        {
            Directory.CreateDirectory(klasor);
            var bos = BosProje();
            var ilerleme = new Progress<string>(Durum);
            var s = await Task.Run(() => EplanAktarici.Aktar(pdf, klasor, bos, true, ilerleme));
            var yol = Path.Combine(klasor, "proje.json");
            File.WriteAllText(yol, J.Yaz(s.Proje), new UTF8Encoding(false));
            File.WriteAllLines(Path.Combine(klasor, "eplan_aktarim.txt"), s.Rapor);
            Yukle(yol);
            MessageBox.Show(this, "EPLAN projesi aktarıldı ve kaydedildi:\n" + yol + "\n\n" + EplanAktarici.RaporMetni(s) +
                                  "\n\nBölümleri kontrol edip 'Oluştur' ile yeni şemayı üretebilirsiniz. Bu rapor proje klasöründe eplan_aktarim.txt dosyasındadır.",
                            "EPLAN PDF'ten al", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "EPLAN PDF'i aktarılamadı:\n" + ex.Message, "EPLAN PDF'ten al", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Durum("EPLAN aktarımı başarısız: " + ex.Message);
        }
        finally
        {
            _calisiyor = false;
            UseWaitCursor = false;
            _arac.Enabled = true;
        }
    }

    void Yukle(string yol)
    {
        try
        {
            var p = JsonNode.Parse(File.ReadAllText(yol, Encoding.UTF8))!.AsObject();
            ProjeAyarla(p, Path.GetFullPath(yol));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Proje açılamadı:\n" + ex.Message, "Elektrik Proje Oluşturucu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    bool Kaydet(bool farkli)
    {
        DuzenleyicileriKaydet();
        var hedef = _dosya;
        if (farkli || hedef is null)
        {
            using var d = new SaveFileDialog
            {
                Filter = "Proje dosyası|proje.json",
                FileName = "proje.json",
                Title = "Projeyi kaydet — her proje için ayrı bir klasör seçin",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (d.ShowDialog(this) != DialogResult.OK) return false;
            var eskiKlasor = _dosya is null ? null : Path.GetDirectoryName(_dosya);
            hedef = d.FileName;
            GorselleriTasi(eskiKlasor, Path.GetDirectoryName(hedef)!);
        }
        try
        {
            File.WriteAllText(hedef, J.Yaz(_proje), new UTF8Encoding(false));
            _dosya = hedef;
            _degisti = false;
            BaslikGuncelle();
            Durum("Kaydedildi: " + hedef);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Kaydedilemedi:\n" + ex.Message, "Elektrik Proje Oluşturucu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    // Farklı kaydette görseller yeni proje klasörüne kopyalanır (göreli yollar korunur)
    void GorselleriTasi(string? eski, string yeni)
    {
        if (eski is null || string.Equals(Path.GetFullPath(eski), Path.GetFullPath(yeni), StringComparison.OrdinalIgnoreCase)) return;
        foreach (var g in J.Dizi(_proje, "gorseller").OfType<JsonObject>())
        {
            var rel = J.Oku(g, "dosya");
            if (rel.Length == 0 || Path.IsPathRooted(rel)) continue;
            var src = Path.Combine(eski, rel.Replace('/', '\\'));
            var dst = Path.Combine(yeni, rel.Replace('/', '\\'));
            if (!File.Exists(src) || File.Exists(dst)) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
            File.Copy(src, dst);
        }
    }

    // ---------------- üretim ----------------
    bool KayitliOlsun()
    {
        DuzenleyicileriKaydet();
        if (_dosya is null || _degisti) return Kaydet(false);
        return true;
    }

    void Onizle()
    {
        if (!KayitliOlsun()) return;
        try
        {
            var html = Uretici.HtmlYaz(_proje, _dosya!, out var cikti);
            _sonCikti = cikti;
            Process.Start(new ProcessStartInfo(html) { UseShellExecute = true });
            Durum("Önizleme tarayıcıda açıldı: " + html);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Önizleme açılamadı:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    async void Olustur()
    {
        if (!KayitliOlsun()) return;
        _calisiyor = true;
        UseWaitCursor = true;
        _arac.Enabled = false;
        try
        {
            var sonuc = await Uretici.Uret(_proje, _dosya!, true, true, new Progress<string>(Durum));
            _sonCikti = sonuc.CiktiKlasoru;
            var sb = new StringBuilder();
            if (sonuc.Basarili)
            {
                sb.AppendLine($"Elektrik şeması hazır ({sonuc.SayfaSayisi} sayfa).");
                sb.AppendLine();
                if (sonuc.Pdf != null) sb.AppendLine("PDF:   " + sonuc.Pdf);
                if (sonuc.Excel != null) sb.AppendLine("Liste: " + sonuc.Excel);
                if (sonuc.PanoDosyalari.Count > 0)
                    sb.AppendLine("Pano:  " + string.Join(", ", sonuc.PanoDosyalari.Select(Path.GetFileName)));
            }
            else sb.AppendLine("Oluşturma tamamlanamadı.");
            if (sonuc.Mesajlar.Count > 0) { sb.AppendLine(); foreach (var m in sonuc.Mesajlar) sb.AppendLine("• " + m); }
            if (sonuc.Basarili) sb.AppendLine().AppendLine("Çıktı klasörü açılsın mı?");
            Durum(sonuc.Basarili ? "Oluşturuldu: " + sonuc.CiktiKlasoru : "Oluşturma tamamlanamadı.");
            var r = MessageBox.Show(this, sb.ToString(), "Oluştur", sonuc.Basarili ? MessageBoxButtons.YesNo : MessageBoxButtons.OK, sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (r == DialogResult.Yes) CiktiAc();
        }
        catch (Exception ex)
        {
            Durum("Hata: " + ex.Message);
            MessageBox.Show(this, "Oluşturma sırasında hata:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _calisiyor = false;
            UseWaitCursor = false;
            _arac.Enabled = true;
        }
    }

    void KatalogAc()
    {
        DuzenleyicileriKaydet();
        if (KatalogFormu.Ac(this)) Durum($"Ürün kataloğu kaydedildi: {Katalog.Urunler.Count} ürün ({Katalog.KullaniciYolu})");
    }

    void Numaralandir()
    {
        DuzenleyicileriKaydet();
        var r = NumaralandirmaFormu.Ac(this, _proje);
        if (r is null) return;
        // Açık düzenleyiciler eski numaraları geri yazmasın: bölüm JSON'dan yeniden kurulur.
        _aktif.Clear();
        BeginInvoke(BolumGoster);
        Degisti(this, EventArgs.Empty);
        Durum(r.Ozet());
    }

    void CiktiAc()
    {
        var k = _sonCikti ?? (_dosya is null ? null : Path.Combine(Path.GetDirectoryName(_dosya)!, "cikti"));
        if (k is null || !Directory.Exists(k)) { MessageBox.Show(this, "Henüz çıktı yok. Önce 'Oluştur'a basın.", Text); return; }
        Process.Start(new ProcessStartInfo(k) { UseShellExecute = true });
    }

    // ---------------- bölümler ----------------
    void BolumGoster()
    {
        DuzenleyicileriKaydet();
        _aktif.Clear();
        _icerik.SuspendLayout();
        foreach (Control c in _icerik.Controls) c.Dispose();
        _icerik.Controls.Clear();
        _icerik.AutoScrollPosition = Point.Empty;
        if (_bolumler.SelectedIndex >= 0)
        {
            var parcalar = BolumOlustur(Bolumler[_bolumler.SelectedIndex]);
            var baslik = new Label { Text = Bolumler[_bolumler.SelectedIndex], Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI Semibold", 14f), ForeColor = Color.FromArgb(0, 70, 130) };
            parcalar.Insert(0, baslik);
            for (int i = parcalar.Count - 1; i >= 0; i--)
            {
                var c = parcalar[i];
                c.Dock = DockStyle.Top;
                _icerik.Controls.Add(c);
                if (i > 0) _icerik.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
                if (c is IDuzenleyici d) { _aktif.Add(d); d.Degisti += Degisti; }
            }
        }
        _icerik.ResumeLayout();
    }

    static Label Bilgi(string metin) => new() { Text = metin, Height = 40, ForeColor = Color.FromArgb(70, 70, 70), Padding = new Padding(2, 0, 0, 0) };

    // Katalogdan seçim: hangi kategoriler listelenir, seçilen ürün hangi alanlara yazılır (alan=özellik; '?' = alan boşsa).
    // Özellikler: deger, kod, marka, markaKod, kodAd, kodDeger, tamAd, ad, tanim (kategori + değer), stok, kutup, kutup13.
    // .Bmk(alan, önek): ürün seçilince BMK alanı boşsa sıradaki numara (önek "" = ürün kategorisinden).
    static UrunSecim U(string kategoriler, params string[] doldur) => UrunSecim.Yap(kategoriler, doldur);
    static readonly UrunSecim USigorta = U("sigorta", "deger=deger", "tip=markaKod", "kutup=kutup13").Bmk("sigorta", "-F");
    static readonly UrunSecim UMotorKoruma = U("motor koruma", "qTip=markaKod", "qAyar=deger").Bmk("qBmk", "-Q");
    static readonly UrunSecim UServoSigorta = U("sigorta", "sigortaDeger=deger", "sigortaTip=markaKod").Bmk("sigortaBmk", "-F");
    static readonly UrunSecim UGirisCihazi = U("buton,acil stop,sensör,kapı switchi,bariyer", "cihazTip=markaKod");
    static readonly UrunSecim UCihaz = U("*", "uretici=marka", "tip=kodAd", "kart=stok", "aciklama=?ad", "uclar=uclar").Hafiza("cihaz", "aciklama").Bmk("bmk");
    static UrunSecim UKablo(string alan) => U("kablo,konnektör", alan + "=kodDeger");

    // Otomatik numara kuralları (yeni satırda ya da ürün seçilince, alan boşsa)
    static string Bos(Func<string, string> d, string k) => d(k).Trim();
    // Güvenlik satırının tel sayısı (sema.html sırası): kapı 1; tek kanal acil stop ve bariyer 3;
    // iki kanal acil stop 4 (kanal başına gidiş + dönüş), SICK ReLy EMSS1'de R1-S1 köprüsüyle 5.
    // Manuel reset: Pilz'de +1 (reset butonu → S34 teli); SICK ReLy'de köprü telinin yerine buton → S1 teli (sayı aynı).
    static int GuvenlikTelSayisi(Func<string, string> d)
    {
        var tur = Bos(d, "tur");
        if (tur == "kapi") return 1;
        static bool Esle(string s, string desen) => System.Text.RegularExpressions.Regex.IsMatch(s, desen, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        var tip = Bos(d, "roleTip");
        // Kılavuzla doğrulanmış rölelerin dışında: ürün kartındaki bağlantı tarifinden (sema.html roleGenel ile aynı sayım)
        if (!GuvenlikBaglanti.Dogrulanmis(tip) && GuvenlikBaglanti.Bul(tip) is { } tarif && GuvenlikBaglanti.TelSayisi(tarif, tur, Bos(d, "reset") == "manuel") is int t)
            return Math.Max(t, 1);
        int n = tur == "acilstop2" ? (Esle(tip, @"RLY3-EMSS1|ReLy\s*EMSS1|\b1085345\b") ? 5 : 4) : 3;
        if (Bos(d, "reset") == "manuel" && !Esle(tip, @"RLY3-|\bReLy\b|\b108534[45]\b")) n++;
        return n;
    }
    bool UcFaz() => J.Oku(_proje["besleme"] as JsonObject, "faz").Trim() == "3";
    // Motorda tel sayısı: 3 fazlı beslemede faz '3' (ya da boş) ise 3 tel, L1/L2/L3 ise 1
    int MotorTelSayisi(Func<string, string> d) => UcFaz() && Bos(d, "faz") is "" or "3" ? 3 : 1;
    static string MotorTur(Func<string, string> d) => Bos(d, "tur") is "" ? "kontaktor" : Bos(d, "tur");

    // PLC modülleri tablosu boşken ilk satır: 'PLC giriş / çıkış' sayfasındaki CPU (BMK, model; tür ürün hafızasından / katalogdan / Delta kodundan).
    internal static JsonObject? PlcCpuSatiri(JsonObject plc)
    {
        var model = J.Oku(plc, "model").Trim();
        if (model.Length == 0) return null;
        var urun = Katalog.Urunler.FirstOrDefault(u => u.Kategori is "PLC" or "PLC modülü" && u.Kod.Length > 0
            && (string.Equals(u.Kod, model, StringComparison.OrdinalIgnoreCase) || string.Equals(u.MarkaKod, model, StringComparison.OrdinalIgnoreCase)));
        var tur = J.Oku(urun?.SatirHafizasi("plcModul"), "tur").Trim();
        if (tur.Length == 0) tur = urun?.Ozellik("deger") ?? "";
        if (tur.Length == 0) tur = KatalogAktarici.PlcNoktalari(model);
        return new JsonObject { ["bmk"] = J.Oku(plc, "bmk").Trim(), ["model"] = model, ["tur"] = tur };
    }

    List<Control> BolumOlustur(string bolum)
    {
        var p = _proje;
        var l = new List<Control>();
        switch (bolum)
        {
            case "Proje bilgileri":
                l.Add(new FormDuzenleyici("Antet ve kapak", J.Nesne(p, "meta"), new[]
                {
                    new Alan("proje", "Proje / makine adı"), new Alan("projeNo", "Proje no"),
                    new Alan("belge", "Belge adı"), new Alan("kod", "Ek kod (isteğe bağlı)"),
                    new Alan("tarih", "Tarih"), new Alan("rev", "Revizyon"),
                    new Alan("hazirlayan", "Hazırlayan"), new Alan("kontrol", "Kontrol"),
                    new Alan("onay", "Onay"), new Alan("durum", "Durum", Tur.Secim, new[] { "ONAYLI", "TASLAK" }),
                    new Alan("tesis", "Tesis (=)"), new Alan("kaynaklar", "Kaynaklar (taslakta kapağa yazılır)"),
                    new Alan("revNot", "Revizyon notu (kapakta)", Tur.CokSatir)
                }));
                l.Add(new TabloDuzenleyici("Kapak satırları (ör. Kontrol ünitesi, Operatör paneli, Besleme)", p, "kapak", new[] { new Alan("baslik", "Başlık", Genislik: 200), new Alan("deger", "Değer", Genislik: 700) }, 260));
                l.Add(Bilgi("TASLAK durumunda kapakta uyarı kutusu çıkar ve öneriler mavi, doğrulanacaklar kırmızı yazılır. ONAYLI'da normal çizim kullanılır."));
                break;
            case "İşaretler ve renkler":
                l.Add(new FormDuzenleyici("Ek sayfalar", p, new[] { new Alan("renkTablosu", "Kablo renk tablosu sayfası (IEC 60757 kodları)", Tur.Onay) }));
                l.Add(new TabloDuzenleyici("Yer kodları (notlar sayfasında listelenir)", p, "yerKodlari", new[] { new Alan("kod", "Kod", Genislik: 100), new Alan("aciklama", "Açıklama", Genislik: 600) }, 240));
                l.Add(new TabloDuzenleyici("Pano içi tel renkleri", p, "telRenkleri", new[] { new Alan("ad", "Potansiyel", Genislik: 220), new Alan("renk", "Renk adı", Genislik: 140), new Alan("hex", "Renk kodu (#rrggbb)", Genislik: 140) }, 260, "'G/Ç' geçen satırın rengi otomatik PLC tellerine yazılır."));
                break;
            case "Ana besleme":
                l.Add(new FormDuzenleyici("Giriş, ana şalter, kaçak akım", J.Nesne(p, "besleme"), new[]
                {
                    new Alan("faz", "Faz (1 veya 3)", Tur.Secim, new[] { "1", "3" }), new Alan("gerilim", "Gerilim (başlıkta)"),
                    new Alan("girisBmk", "Giriş BMK (fiş)"), new Alan("girisSatir1", "Giriş açıklaması"),
                    new Alan("girisSatir2", "Giriş tipi", Urun: U("konnektör,priz", "girisSatir2=markaKod")), new Alan("girisKlemens", "Giriş klemensi (ör. -X1)"),
                    new Alan("girisKablo", "Giriş kablosu"), new Alan("girisKabloTip", "Giriş kablo tipi", Urun: U("kablo", "girisKabloTip=kodDeger")),
                    new Alan("anaSalterBmk", "Ana şalter BMK"), new Alan("anaSalterSatir1", "Ana şalter açıklaması"),
                    new Alan("anaSalterSatir2", "Ana şalter tipi", Urun: U("ana şalter", "anaSalterSatir2=tamAd").Bmk("anaSalterBmk", "-Q")), new Alan("anaSalterNot", "Ana şalter notu"),
                    new Alan("kacakAkimBmk", "Kaçak akım BMK (boş = yok)"), new Alan("kacakAkimSatir1", "Kaçak akım açıklaması"),
                    new Alan("kacakAkimSatir2", "Kaçak akım tipi / değer", Urun: U("kaçak akım", "kacakAkimSatir2=tamAd", "kacakAkimSatir1=?tanim").Bmk("kacakAkimBmk", "-F")), new Alan("cikisKlemens", "Dış devre klemensi (ör. -X5)"),
                    new Alan("baraNotu", "Faz barası etiketi"), new Alan("telGiris", "Tel no: giriş"),
                    new Alan("telSalter", "Tel no: şalter çıkışı"), new Alan("telBara", "Tel no: bara"),
                    new Alan("altBaslik", "Sayfa alt başlığı", Tur.CokSatir), new Alan("not", "Sayfa notu", Tur.CokSatir)
                }));
                l.Add(Bilgi("Tel no, 3 faz: şalter çıkışına \"1\" yazılırsa teller 1, 2, 3 olur (ya da her faz için \"1, 2, 3\"). Giriş boşsa L1, L2, L3 yazılır; bara boşsa şalter çıkışının numarası devam eder."));
                l.Add(new TabloDuzenleyici("Sigortalı devreler (sayfa başına 5 devre)", p, "devreler", new[]
                {
                    new Alan("sigorta", "Sigorta BMK", Genislik: 70, Oto: Oto.Bmk("-F")), new Alan("deger", "Değer", Genislik: 55, Urun: USigorta), new Alan("kutup", "Kutup", Tur.Secim, new[] { "1", "3" }, 50),
                    new Alan("faz", "Faz (3~)", Tur.Secim, new[] { "L1", "L2", "L3" }, 60), new Alan("tip", "Sigorta tipi", Genislik: 130, Urun: USigorta),
                    new Alan("yuk", "Yük türü", Tur.Secim, new[] { "guc", "prizIc", "disari", "fan", "motor", "diger" }, 75),
                    new Alan("yukBmk", "Yük BMK", Genislik: 60), new Alan("yukSatir1", "Yük açıklaması", Genislik: 160),
                    new Alan("yukSatir2", "Yük tipi", Genislik: 130, Urun: U("güç kaynağı,trafo,EMI filtre,ölçü aleti,fan,priz,lamba,diğer", "yukSatir2=markaKod", "yukSatir1=?tanim").Bmk("yukBmk")),
                    new Alan("kablo", "Kablo", Genislik: 55, Oto: Oto.Kablo(d => Bos(d, "yuk") is "disari" or "fan" or "motor")),
                    new Alan("roleBmk", "Röle BMK", Genislik: 60), new Alan("roleTip", "Röle tipi", Genislik: 120, Urun: U("röle", "roleTip=markaKod").Bmk("roleBmk", "-K")),
                    new Alan("tel", "Tel no", Genislik: 50, Oto: Oto.Tel(adet: d => Bos(d, "kutup") == "3" ? 3 : 1)),
                    new Alan("telRole", "Tel no (röle sonrası)", Genislik: 70, Oto: Oto.Tel(d => Bos(d, "roleBmk").Length > 0))
                }, 300, "Yük türü: guc = 24 V güç kaynağı, prizIc = pano içi priz, disari = klemensle dışarı, fan / motor = motor sembolü, diger = pano içi kutu. Yeni satırda sigorta BMK, tel ve (dışarı giden devrede) kablo numarası kendiliğinden verilir."));
                break;
            case "Motorlar":
                l.Add(Bilgi("Her motor ana beslemenin devamındaki güç devresi sayfalarına çizilir (sayfa başına 4 motor; ileri-geri 2 yer kaplar). Kontaktör bobini 'PLC giriş / çıkış' çıkışlarında Cihaz BMK olarak geçerse bobin referansı otomatik yazılır."));
                l.Add(new TabloDuzenleyici("Motorlar", p, "motorlar", new[]
                {
                    new Alan("bmk", "Motor BMK", Genislik: 65, Oto: Oto.Bmk("-M")), new Alan("ad", "Ad", Genislik: 130),
                    new Alan("tur", "Yol verme", Tur.Secim, new[] { "kontaktor", "direkt", "ileriGeri", "surucu", "yolVerici" }, 85),
                    new Alan("faz", "Faz (3 / L1-L3)", Tur.Secim, new[] { "3", "L1", "L2", "L3" }, 70),
                    new Alan("qBmk", "Motor koruma BMK", Genislik: 70, Oto: Oto.Bmk("-Q")), new Alan("qTip", "Koruma tipi", Genislik: 140, Urun: UMotorKoruma), new Alan("qAyar", "Ayar aralığı", Genislik: 80, Urun: UMotorKoruma),
                    new Alan("kBmk", "Kontaktör BMK", Genislik: 70, Oto: Oto.Bmk("-K", d => MotorTur(d) is "kontaktor" or "ileriGeri")),
                    new Alan("kTip", "Kontaktör tipi", Genislik: 130, Urun: U("kontaktör", "kTip=markaKod").Bmk("kBmk", "-K")),
                    new Alan("k2Bmk", "Geri kontaktör BMK", Genislik: 75, Oto: Oto.Bmk("-K", d => MotorTur(d) == "ileriGeri")),
                    new Alan("uBmk", "Sürücü / yol verici BMK", Genislik: 80, Oto: Oto.Bmk("-U", d => MotorTur(d) is "surucu" or "yolVerici")),
                    new Alan("uTip", "Sürücü tipi", Genislik: 120, Urun: U("invertör,servo sürücü", "uTip=markaKod").Hafiza("motorSurucu", "uKontrol").Bmk("uBmk", "-U")), new Alan("uKontrol", "Sürücü kontrol notu", Genislik: 120),
                    new Alan("klemens", "Klemens (ör. -X5:1,2,3,PE)", Genislik: 120), new Alan("kablo", "Kablo", Genislik: 55, Oto: Oto.Kablo()), new Alan("kabloTip", "Kablo tipi", Genislik: 100, Urun: UKablo("kabloTip")),
                    new Alan("guc", "Güç", Genislik: 60), new Alan("akim", "Akım", Genislik: 55), new Alan("devir", "Devir", Genislik: 65), new Alan("gerilim", "Gerilim", Genislik: 80),
                    new Alan("tip", "Motor tipi", Genislik: 90), new Alan("tel1", "Tel no: koruma çıkışı (ör. 305,307,309)", Genislik: 120, Oto: Oto.Tel(adet: MotorTelSayisi)),
                    new Alan("tel2", "Tel no: motor tarafı", Genislik: 110, Oto: Oto.Tel(d => MotorTur(d) != "direkt", MotorTelSayisi)), new Alan("not", "Not", Genislik: 160)
                }, 360, "Yol verme: kontaktor, direkt (yalnız koruma şalteri), ileriGeri (K1/K2 kilitli), surucu (frekans invertörü), yolVerici (soft starter). Yeni satırda BMK'lar, kablo ve tel numaraları kendiliğinden verilir."));
                break;
            case "Servo eksenleri":
                l.Add(Bilgi("Her eksen bir sayfa: otomat, sürücü (R/S/T, L1C/L2C, P/D/C), motor, enkoder, fren ve CN1 sinyal tablosu. 'PLC' sütununa X/Y adresi yazılırsa sayfa referansı otomatik gelir."));
                var servoAna = new TabloDuzenleyici("Servo eksenleri (her satır bir sayfa)", p, "servolar", new[]
                {
                    new Alan("bmk", "Sürücü BMK", Genislik: 65, Oto: Oto.Bmk("-U")), new Alan("eksen", "Eksen", Genislik: 50), new Alan("marka", "Marka", Genislik: 90),
                    new Alan("model", "Model", Genislik: 120, Urun: U("servo sürücü", "model=kod", "marka=marka", "guc=deger").Hafiza("servo", "marka, guc, besleme, sigortaDeger, sigortaTip, motorTip, motorGuc, fren, direnc, gucKabloTip, enkKabloTip, sinyaller").Bmk("bmk", "-U")),
                    new Alan("guc", "Güç", Genislik: 55), new Alan("besleme", "Besleme fazı", Tur.Secim, new[] { "1", "3" }, 60),
                    new Alan("sigortaBmk", "Otomat BMK", Genislik: 65, Oto: Oto.Bmk("-F")), new Alan("sigortaDeger", "Otomat değeri", Genislik: 65, Urun: UServoSigorta),
                    new Alan("sigortaTip", "Otomat tipi", Genislik: 120, Urun: UServoSigorta), new Alan("tel", "Tel no(lar)", Genislik: 70, Oto: Oto.Tel(adet: d => UcFaz() && Bos(d, "besleme") == "3" ? 3 : 1)),
                    new Alan("motorBmk", "Motor BMK", Genislik: 65, Oto: Oto.Bmk("-M")), new Alan("motorTip", "Motor tipi", Genislik: 120, Urun: U("servo motor", "motorTip=markaKod", "motorGuc=deger").Bmk("motorBmk", "-M")), new Alan("motorGuc", "Motor gücü", Genislik: 60),
                    new Alan("fren", "Frenli", Tur.Onay, Genislik: 45), new Alan("direnc", "Rejeneratif direnç", Tur.Secim, new[] { "dahili", "harici" }, 70),
                    new Alan("gucKablo", "Güç kablosu", Genislik: 60, Oto: Oto.Kablo()), new Alan("gucKabloTip", "Güç kablo tipi", Genislik: 100, Urun: UKablo("gucKabloTip")),
                    new Alan("enkKablo", "Enkoder kablosu", Genislik: 60, Oto: Oto.Kablo()), new Alan("enkKabloTip", "Enkoder kablo tipi", Genislik: 100, Urun: UKablo("enkKabloTip")),
                    new Alan("cn1Kablo", "CN1 kablosu", Genislik: 60), new Alan("not", "Not", Genislik: 160)
                }, 260);
                l.Add(new AltTabloDuzenleyici(servoAna, "CN1 sinyalleri", "sinyaller", new[]
                {
                    new Alan("pin", "Pin", Genislik: 45), new Alan("ad", "Sinyal", Genislik: 110), new Alan("aciklama", "Açıklama", Genislik: 180),
                    new Alan("yon", "Yön", Tur.Secim, new[] { "giris", "cikis" }, 65), new Alan("plc", "PLC adresi / bağlantı", Genislik: 110), new Alan("renk", "Kablo rengi", Genislik: 120)
                }, 330, "Yön: giris = sürücüye giriş (PLC çıkışı), cikis = sürücüden çıkış (PLC girişi).",
                    ("Hazır: Delta ASDA-B2", _ => AsdaB2Sinyalleri())));
                break;
            case "24 VDC dağıtım":
                l.Add(new FormDuzenleyici("24 VDC klemensleri", J.Nesne(p, "dc"), new[]
                {
                    new Alan("klemensSeri", "Klemens şeridi (ör. -X2)"), new Alan("peKlemens", "PE klemensi var", Tur.Onay),
                    new Alan("not", "Sayfa notu", Tur.CokSatir)
                }));
                l.Add(new TabloDuzenleyici("24 V tüketiciler (her biri bir çift katlı klemens: üst +24 V, alt 0 V)", J.Nesne(p, "dc"), "tuketiciler", new[]
                {
                    new Alan("bmk", "BMK", Genislik: 70), new Alan("satir1", "Satır 1", Genislik: 130), new Alan("satir2", "Satır 2", Genislik: 130), new Alan("satir3", "Satır 3", Genislik: 80),
                    new Alan("uc1", "+ ucu", Genislik: 55), new Alan("uc2", "− ucu", Genislik: 70), new Alan("sadece0", "Yalnız 0 V", Tur.Onay, Genislik: 70),
                    new Alan("klemensNot", "Klemens planı açıklaması", Genislik: 300), new Alan("ref", "Referans (boş = otomatik)", Genislik: 120)
                }, 380, "Güvenlik röleleri, bariyer ve 'Saha' satırı klemens numarasını buradan alır. BMK'sı 'Saha' olan satır butonlar/sensörler içindir."));
                break;
            case "Güvenlik":
                l.Add(Bilgi("Kılavuzla doğrulanmış röleler: Pilz PNOZ X2.8P (kılavuz 1004082-EN-26 s.13-14) ve SICK RLY3-OSSD200 / ReLy OSSD2 (yalnız bariyer: OSSD1 → I1, OSSD2 → I2, R1-S1 köprü), SICK RLY3-EMSS100 / ReLy EMSS1 (yalnız iki kanallı acil stop: X1 → I1, X2 → I2). " +
                            "acilstop1 = tek kanal acil stop (1 NC), acilstop2 = iki kanal acil stop (2 NC, 4 saha klemensi), bariyer = OSSD1/OSSD2, kapi = seri kapı switchleri → PLC girişi. Röle yalnız PLC girişi verir. Röle bu devreye uygun değilse (ör. bariyerde EMSS100) giriş çizilmez ve şemada kırmızı uyarı çıkar. " +
                            "Diğer röleler ürün kartındaki 'Güvenlik bağlantısı' tarifinden çizilir: veri sayfası PDF'i okununca tarif kendiliğinden önerilir; Ürün kataloğunda röleyi açıp kontrol edin, gerekirse düzeltin. Kod değişikliği gerekmez."));
                l.Add(Bilgi("Reset: boş ya da otomatik = otomatik start / reset (Pilz S12-S34 köprü, SICK R1-S1 köprü). Manuel = reset butonu (NO): Pilz'de S12-S34 arasına (kılavuz s.14 manuel start), SICK ReLy'de +24 V → S1, R1 boş (EDM yok). " +
                            "SICK EMSS1 kılavuzu (4.4.4) acil stop bağlıyken reset fonksiyonunu şart koşar: EMSS100'de manuel seçin. Manuel seçilince reset butonu BMK'sı (-S) kendiliğinden verilir."));
                l.Add(Bilgi("Saha klemensi: 2 klemens (iki kanallı acil stopta 4), emniyet şeridinde sıradaki boş numaralar (ör. -X7:5,6). Kapı switchinde 1. uç +24 V'den switchlere, 2. uç switchlerden PLC girişine gider. " +
                            "Kapı tipinde röle çizilmez (röle tipi seçilirse BMK yine verilir). Önceden eklenmiş satırda boş alanlar için satırı seçip 'Boşları doldur'a basın."));
                l.Add(new TabloDuzenleyici("Güvenlik devreleri", p, "guvenlik", new[]
                {
                    new Alan("tur", "Tür", Tur.Secim, new[] { "acilstop1", "acilstop2", "bariyer", "kapi" }, 80),
                    new Alan("roleBmk", "Röle BMK", Genislik: 60, Oto: Oto.Bmk("-K", d => Bos(d, "tur") is "acilstop1" or "acilstop2" or "bariyer")),
                    new Alan("roleTip", "Röle tipi", Genislik: 140, Urun: U("güvenlik rölesi", "roleTip=markaKod").Bmk("roleBmk", "-K")),
                    new Alan("reset", "Reset", Tur.Secim, new[] { "otomatik", "manuel" }, 70),
                    new Alan("resetBmk", "Reset butonu BMK", Genislik: 70, Oto: Oto.Bmk("-S", d => Bos(d, "reset") == "manuel" && Bos(d, "tur") is "acilstop1" or "acilstop2" or "bariyer")),
                    new Alan("cihazBmk", "Cihaz BMK", Genislik: 80, Oto: Oto.Bmk(d => Bos(d, "tur").StartsWith("acilstop") ? "-S" : "-B", d => Bos(d, "tur").Length > 0)),
                    new Alan("cihazAciklama", "Cihaz açıklaması", Genislik: 140),
                    new Alan("cihazTip", "Cihaz tipi", Genislik: 140, Urun: U("buton,acil stop,sensör,kapı switchi,bariyer", "cihazTip=markaKod", "cihazAciklama=?tanim").Hafiza("guvenlikCihaz", "cihazAciklama").Bmk("cihazBmk")),
                    new Alan("cihazYer", "Yer", Genislik: 55, Oto: Oto.Kopya(d => Bos(d, "tur").Length > 0)), new Alan("kablo", "Kablo(lar)", Genislik: 80, Oto: Oto.Kablo()),
                    new Alan("sahaKlemens", "Saha klemensi (ör. -X4:5,6)", Genislik: 130, Oto: Oto.Klemens("emniyet|güvenlik|safety", d => Bos(d, "tur") == "acilstop2" ? 4 : Bos(d, "tur").Length > 0 ? 2 : 0)),
                    new Alan("plcGiris", "PLC girişi", Genislik: 60),
                    new Alan("teller", "Tel no'ları", Genislik: 80, Oto: Oto.Tel(d => Bos(d, "tur").Length > 0, GuvenlikTelSayisi))
                }, 280, "Birden çok kapı switchi: '-B2, -B3' gibi virgülle yazın. Tel no'ları sırayla: acilstop1 S11, S12, S21-22 köprüsü; acilstop2 kanal 1 gidiş, dönüş, kanal 2 gidiş, dönüş (SICK EMSS1'de 5. tel R1-S1 köprüsü); bariyer köprü (Pilz S21-22, SICK R1-S1), OSSD2, OSSD1. Manuel resette SICK'te köprü teli buton → S1 teli olur; Pilz'de sona S34 teli (buton → S34) eklenir. Yeni satırda tür seçilince BMK, kablo ve tel numaraları kendiliğinden verilir."));
                break;
            case "PLC giriş / çıkış":
                l.Add(new FormDuzenleyici("PLC", J.Nesne(p, "plc"), new[]
                {
                    new Alan("bmk", "PLC BMK"), new Alan("model", "Model", Urun: U("PLC", "model=kod").Hafiza("plc", "girisBaslik, cikisBaslik, girisOrtak, cikisOrtaklar, klemensDuzen").Bmk("bmk", "-A")),
                    new Alan("girisBaslik", "Giriş kutusu yazısı"), new Alan("cikisBaslik", "Çıkış kutusu yazısı"),
                    new Alan("girisOrtak", "Giriş ortağı (ör. S/S)"), new Alan("cikisOrtaklar", "Çıkış ortakları (ör. C0, C1)"),
                    new Alan("klemensSeri", "G/Ç klemens şeridi"), new Alan("klemensDuzen", "Klemens düzeni", Tur.Secim, new[] { "cift", "ayri" })
                }));
                var adres = new Button { Text = "Adres listesi oluştur…", AutoSize = true };
                adres.Click += (_, _) => AdresOlustur();
                var ap = new FlowLayoutPanel { Height = 34 };
                ap.Controls.Add(adres);
                ap.Controls.Add(new Label { Text = "Boş giriş/çıkış listesini adreslerle doldurur (ör. X0.0 … X0.15).", AutoSize = true, ForeColor = Color.DimGray, Padding = new Padding(6, 8, 0, 0) });
                l.Add(ap);
                l.Add(new TabloDuzenleyici("Girişler (sayfa başına 16)", p, "plcIn", new[]
                {
                    new Alan("adr", "Adres", Genislik: 60), new Alan("tel", "Tel no", Genislik: 55), new Alan("sembol", "Sembol", Genislik: 140), new Alan("aciklama", "Açıklama", Genislik: 260),
                    new Alan("cihaz", "Cihaz BMK", Genislik: 70), new Alan("tur", "Cihaz türü", Tur.Secim, new[] { "buton", "anahtar", "sensor", "kontak", "guvenlik" }, 80),
                    new Alan("cihazYer", "Cihaz yeri", Genislik: 60), new Alan("cihazTip", "Cihaz tipi", Genislik: 120, Urun: UGirisCihazi.Hafiza("girisCihazi", "tur")), new Alan("eskiAdr", "Eski adres", Genislik: 65)
                }, 420, "Tür 'guvenlik' olan giriş güvenlik sayfasından gelir. Tel no çoğunlukla adresle aynıdır."));
                l.Add(new TabloDuzenleyici("Çıkışlar (sayfa başına 12)", p, "plcOut", new[]
                {
                    new Alan("adr", "Adres", Genislik: 60), new Alan("tel", "Tel no", Genislik: 55), new Alan("sembol", "Sembol", Genislik: 140), new Alan("aciklama", "Açıklama", Genislik: 260),
                    new Alan("cihaz", "Cihaz BMK", Genislik: 80), new Alan("tur", "Cihaz türü", Tur.Secim, new[] { "lamba", "role", "valf", "diger" }, 70),
                    new Alan("cihazTip", "Cihaz tipi", Genislik: 120, Urun: U("lamba,röle,valf,kontaktör", "cihazTip=markaKod").Hafiza("cikisCihazi", "tur")), new Alan("eskiAdr", "Eski adres", Genislik: 65)
                }, 360, "'role' türü pano içinde doğrudan bobine bağlanır (klemens yok); kontağı Ana besleme'deki 'Röle BMK' ile eşleşir."));
                break;
            case "PLC modülleri ve panel":
                l.Add(Bilgi("Modül veya operatör paneli girilirse 'Donanım' sayfası çizilir. Giriş/çıkış sayfalarının başlığı, adresin düştüğü modülün BMK ve modeliyle yazılır."));
                l.Add(Bilgi("Model seçilince Tür modelden (Delta DVP / AS kodu) ya da tablodaki aynı modelli satırdan gelir; boş giriş/çıkış adresleri türdeki DI/DO sayısına göre " +
                            "sıradaki boş aralıktan verilir (Delta DVP sekizli: X40-X47'den sonra X50-X57; Delta AS kelime.bit: CPU X0.0-X0.15, sonraki modül X1.0-X1.7). " +
                            "Tablo boşken ilk satır eklenince CPU 'PLC giriş / çıkış' sayfasındaki modelden başa kendiliğinden gelir. " +
                            "Üste satır eklenirse alttaki satırların bu oturumda verilen adresleri sırayla yeniden verilir. Elle yazdığınız adres değiştirilmez."));
                int PlcKelime(Func<string, string> d) => OtoNumara.KelimeBoyu(Bos(d, "model")) is > 0 and var k ? k : OtoNumara.KelimeBoyu(J.Oku(J.Nesne(p, "plc"), "model"));
                var plcModulleri = new TabloDuzenleyici("PLC ve genişleme modülleri (ilk satır CPU)", J.Nesne(p, "plc"), "moduller", new[]
                {
                    new Alan("bmk", "BMK", Genislik: 65, Oto: Oto.Bmk("-A")), new Alan("model", "Model", Genislik: 150, Urun: U("PLC,PLC modülü", "model=kod", "tur=?deger").Hafiza("plcModul", "tur").Bmk("bmk", "-A")), new Alan("tur", "Tür (ör. CPU, DI/DO)", Genislik: 110),
                    new Alan("giris", "Giriş adresleri (ör. X0-X17)", Genislik: 150, Oto: Oto.Adres("X", d => OtoNumara.NoktaSayisi(Bos(d, "tur"), true), PlcKelime)),
                    new Alan("cikis", "Çıkış adresleri (ör. Y0-Y13)", Genislik: 150, Oto: Oto.Adres("Y", d => OtoNumara.NoktaSayisi(Bos(d, "tur"), false), PlcKelime)), new Alan("not", "Not", Genislik: 260)
                }, 260, "Adres aralığı: 'X20-X27', 'X1.0-X1.7' veya 'I0.0-I1.7'; birden çok aralık virgülle.");
                plcModulleri.IlkSatir = PlcCpuSatiri;
                l.Add(plcModulleri);
                l.Add(new FormDuzenleyici("Operatör paneli (HMI)", J.Nesne(p, "plc"), new[]
                {
                    new Alan("hmiBmk", "HMI BMK"), new Alan("hmiModel", "HMI modeli (boş = yok)", Urun: U("operatör paneli", "hmiModel=kod").Hafiza("hmi", "hmiBaglanti").Bmk("hmiBmk", "-A")),
                    new Alan("hmiBaglanti", "Bağlantı (ör. RS-485 COM2)"), new Alan("hmiNot", "Not")
                }));
                break;
            case "Ethernet":
                l.Add(new FormDuzenleyici("Switch", J.Nesne(p, "ag"), new[]
                {
                    new Alan("switchBmk", "Switch BMK"), new Alan("switchAd", "Switch adı"),
                    new Alan("switchModel", "Model", Urun: U("ethernet switch", "switchModel=markaKod").Bmk("switchBmk", "-A")), new Alan("switchNot", "Not"),
                    new Alan("portSayisi", "Port sayısı"), new Alan("maske", "Alt ağ maskesi"),
                    new Alan("not", "Sayfa notu", Tur.CokSatir)
                }));
                l.Add(new TabloDuzenleyici("Ağ cihazları (şemada ilk 5 çizilir, tabloda hepsi)", p, "network", new[]
                {
                    new Alan("bmk", "BMK", Genislik: 60), new Alan("ad", "Ad", Genislik: 110),
                    new Alan("model", "Model", Genislik: 170, Urun: U("PLC,PLC modülü,operatör paneli,ethernet switch,servo sürücü,invertör", "model=markaKod", "ad=?tanim").Bmk("bmk")), new Alan("ip", "IP", Genislik: 100),
                    new Alan("port", "Switch portu", Genislik: 70), new Alan("kablo", "Kablo", Genislik: 60, Oto: Oto.Kablo()), new Alan("kabloTip", "Kablo tipi", Genislik: 150, Urun: UKablo("kabloTip")), new Alan("not", "Not", Genislik: 220)
                }, 300));
                break;
            case "Valf adası":
                var va = J.Nesne(p, "valfAdasi");
                l.Add(new FormDuzenleyici("Valf adası", va, new[]
                {
                    new Alan("bmk", "Ada BMK (SI ünitesi)"), new Alan("tip", "SI tipi"),
                    new Alan("baslik", "Başlık"), new Alan("ethPort", "Ethernet portu adı"),
                    new Alan("manifoldBmk", "Manifold BMK"), new Alan("manifoldTip", "Manifold tipi", Urun: U("valf", "manifoldTip=markaKod")),
                    new Alan("valfTip", "Valf tipi", Urun: U("valf", "valfTip=markaKod")), new Alan("valfAciklama", "Valf açıklaması"),
                    new Alan("gucModul", "Besleme modülü BMK"), new Alan("gucKablo", "Besleme kablosu"),
                    new Alan("gucKabloTip", "Besleme kablo tipi"), new Alan("aciklama", "Açıklama satırı"),
                    new Alan("gucNot", "Besleme notu", Tur.CokSatir)
                }));
                l.Add(new TabloDuzenleyici("Modüller (soldan sağa)", va, "moduller", new[]
                {
                    new Alan("bmk", "BMK", Genislik: 70), new Alan("tip", "Tip", Genislik: 110), new Alan("satir1", "Satır 1", Genislik: 120), new Alan("satir2", "Satır 2", Genislik: 110),
                    new Alan("satir3", "Satır 3", Genislik: 100), new Alan("genislik", "Çizim genişliği (mm)", Genislik: 110), new Alan("portlar", "Port sayısı (IO-Link vb.)", Genislik: 130)
                }, 230));
                l.Add(new TabloDuzenleyici("Besleme konnektörü pinleri", va, "gucPinler", new[]
                {
                    new Alan("pin", "Pin", Genislik: 50), new Alan("ad", "Ad", Genislik: 120), new Alan("dc", "24 V tüketici sırası", Genislik: 130), new Alan("kutup", "Kutup", Tur.Secim, new[] { "+", "0" }, 60)
                }, 200, "'24 V tüketici sırası': 24 VDC dağıtım tablosundaki satır numarası (1'den başlar)."));
                l.Add(new ListeDuzenleyici("Valf adası notları (her satır bir not)", va, "notlar", 120));
                l.Add(new TabloDuzenleyici("Valfler (sayfa başına 10)", p, "valves", new[]
                {
                    new Alan("ist", "İst.", Genislik: 40), new Alan("bmk", "BMK", Genislik: 55), new Alan("a", "Bobin A adres", Genislik: 80), new Alan("aFonk", "A fonksiyon", Genislik: 130), new Alan("aSembol", "A sembol", Genislik: 140),
                    new Alan("b", "Bobin B adres (boş = tek bobin)", Genislik: 90), new Alan("bFonk", "B fonksiyon", Genislik: 130), new Alan("bSembol", "B sembol", Genislik: 140), new Alan("hmi", "Not", Genislik: 150)
                }, 340));
                break;
            case "Uzak G/Ç":
                l.Add(new UzakDuzenleyici(p));
                break;
            case "Klemensler":
                l.Add(new TabloDuzenleyici("Klemens şeritleri (klemens planında bu sırayla)", p, "klemensSerileri", new[] { new Alan("seri", "Şerit", Genislik: 70), new Alan("aciklama", "Açıklama", Genislik: 700) }, 220));
                l.Add(new TabloDuzenleyici("Elle girilen klemensler (24 V ve PLC klemensleri otomatik oluşur)", p, "terminals", new[]
                {
                    new Alan("seri", "Şerit", Genislik: 55), new Alan("no", "No", Genislik: 45), new Alan("kat", "Kat", Genislik: 45), new Alan("tel", "Tel", Genislik: 45), new Alan("pot", "Potansiyel", Genislik: 100),
                    new Alan("ic", "İç bağlantı", Genislik: 110), new Alan("dis", "Dış bağlantı", Genislik: 260), new Alan("tip", "Tip", Genislik: 170, Urun: U("klemens", "tip=markaKod")), new Alan("sayfa", "Sayfa (boş = otomatik)", Genislik: 90)
                }, 460));
                break;
            case "Kablolar":
                var kablolar = new TabloDuzenleyici("Kablolar", p, "cables", new[]
                {
                    new Alan("bmk", "Kablo", Genislik: 60, Oto: Oto.Kablo()), new Alan("tip", "Tip", Genislik: 220, Urun: UKablo("tip")), new Alan("nereden", "Nereden", Genislik: 250), new Alan("nereye", "Nereye", Genislik: 300), new Alan("sayfa", "Sayfa (boş = otomatik)", Genislik: 110)
                }, 640, "Yeni satıra sıradaki kablo numarası kendiliğinden verilir (değiştirebilirsiniz). 'Numaralandır…' hepsini başlangıç numarasından yeniden sıralar.");
                kablolar.DugmeEkle("Numaralandır…", Numaralandir);
                l.Add(kablolar);
                break;
            case "Fiş / soket tabloları":
                l.Add(Bilgi("Çok damarlı makine fişleri (ör. YW1 24'lü): her fiş bir tablo sayfası. Kablo rengi boşsa pin numarasına göre Akım damar sırası yazılır; G/Ç adı boşsa G/Ç adresinin açıklaması alınır."));
                var fisAna = new TabloDuzenleyici("Fişler", p, "fisler", new[]
                {
                    new Alan("bmk", "Fiş BMK", Genislik: 70), new Alan("baslik", "Başlık", Genislik: 260), new Alan("altBaslik", "Alt başlık", Genislik: 300),
                    new Alan("renkElle", "Renkleri elle gir", Tur.Onay, Genislik: 90)
                }, 200);
                l.Add(new AltTabloDuzenleyici(fisAna, "Pinler", "pinler", new[]
                {
                    new Alan("pin", "Pin", Genislik: 45), new Alan("renk", "Kablo rengi (boş = otomatik)", Genislik: 160), new Alan("io", "G/Ç adresi", Genislik: 75),
                    new Alan("ad", "G/Ç adı / açıklama (boş = otomatik)", Genislik: 300), new Alan("not", "Not", Genislik: 200)
                }, 460, null,
                    ("Hazır: 1…24 pin", _ => PinListesi(24)), ("Hazır: 1…12 pin", _ => PinListesi(12))));
                break;
            case "Teller":
                var teller = new TabloDuzenleyici("Teller (PLC G/Ç telleri otomatik eklenir)", p, "teller", new[]
                {
                    new Alan("no", "Tel", Genislik: 50, Oto: Oto.Tel()), new Alan("pot", "Potansiyel / açıklama", Genislik: 220), new Alan("renk", "Renk", Genislik: 90), new Alan("kesit", "Kesit", Genislik: 150),
                    new Alan("baglanti", "Bağlantı noktaları", Genislik: 420), new Alan("sayfa", "Sayfa (boş = otomatik)", Genislik: 110)
                }, 640);
                teller.DugmeEkle("Numaralandır…", Numaralandir);
                l.Add(teller);
                break;
            case "Cihaz listesi":
                l.Add(new TabloDuzenleyici("Cihaz listesi", p, "devices", new[]
                {
                    new Alan("bmk", "BMK", Genislik: 80), new Alan("yer", "Yer", Genislik: 60), new Alan("aciklama", "Açıklama", Genislik: 300), new Alan("uretici", "Üretici", Genislik: 100, Urun: UCihaz),
                    new Alan("tip", "Tip / sipariş kodu", Genislik: 160, Urun: UCihaz), new Alan("kart", "Sistem kartı", Genislik: 110, Urun: UCihaz), new Alan("adet", "Adet", Genislik: 45), new Alan("sayfa", "Sayfa (boş = otomatik)", Genislik: 90), new Alan("not", "Not", Genislik: 180), new Alan("uclar", "Bağlantı uçları", Genislik: 150)
                }, 680, "Sayfa boşsa BMK'nın geçtiği şema sayfaları otomatik yazılır. Üretici / tip / sistem kartı: tıklayınca tüm katalogdan seçilir (açıklama boşsa ürün adı yazılır; ürün bilgisinde uç varsa 'Bağlantı uçları' dolar)."));
                break;
            case "Notlar":
                l.Add(new ListeDuzenleyici("Notlar / doğrulanacak noktalar (her satır bir madde, notlar sayfasında numaralı)", p, "kontrol", 420));
                break;
            case "Makine görselleri":
                l.Add(new GorselDuzenleyici(p, () => _dosya is null ? null : Path.GetDirectoryName(_dosya)));
                break;
            case "Pano yerleşimi":
                PanoBolumu(p, l);
                break;
        }
        return l;
    }

    static readonly UrunSecim UPano = U("*", "tip=kodAd", "marka=marka", "gen=olcuG", "yuk=olcuY", "der=olcuD");

    void PanoBolumu(JsonObject p, List<Control> l)
    {
        var pano = J.Nesne(p, "pano");
        if (pano["ciz"] is null) pano["ciz"] = true;   // eski projelerde anahtar yok: çizim açık
        l.Add(Bilgi("Oluştur'da şemaya ek olarak montaj plakası yerleşimi (ölçülü PDF + DXF), pano görseli (PDF + PNG) ve kapak görünüşü (DXF + PNG) çizilir. " +
                    "Tablolar boşsa yerleşim projeden (cihaz listesi, sigortalar, PLC, klemensler) otomatik yapılır; 'Projeden yerleştir' aynı yerleşimi tablolara yazar, sonra elle düzeltebilirsiniz."));
        l.Add(new FormDuzenleyici("Pano ve montaj plakası", pano, new[]
        {
            new Alan("ciz", "Pano yerleşimini çiz", Tur.Onay), new Alan("ad", "Pano (marka / tip)", Urun: U("pano", "ad=markaKod")),
            new Alan("gen", "Pano genişliği mm (boş = öneri)"), new Alan("yuk", "Pano yüksekliği mm"),
            new Alan("der", "Pano derinliği mm"), new Alan("kapak", "Kapak", Tur.Secim, new[] { "cift", "tek" }),
            new Alan("kapakMalzeme", "Kapak malzemesi", Tur.Secim, new[] { "sac", "cam" }), new Alan("plakaAd", "Montaj plakası (tip)"),
            new Alan("plakaGen", "Plaka genişliği mm (boş = pano − 50)"), new Alan("plakaYuk", "Plaka yüksekliği mm (boş = pano − 70)"),
            new Alan("faydali", "Kapak açıklığı / faydalı genişlik mm"), new Alan("kanal", "Kablo kanalı (G×Y mm)", Tur.Secim, PanoYerlesim.Kanallar),
            new Alan("kabloGirisi", "Kablo girişi", Tur.Secim, new[] { "ust", "alt" })
        }));

        var dugmeler = new FlowLayoutPanel { Height = 36 };
        Button Dugme(string metin, Action is_)
        {
            var b = new Button { Text = metin, AutoSize = true };
            b.Click += (_, _) => { if (!_calisiyor) is_(); };
            dugmeler.Controls.Add(b);
            return b;
        }
        Dugme("Projeden yerleştir", PanoYerlestir);
        Dugme("Eksikleri ekle", PanoEksikleriEkle);
        Dugme("Pano önizle", PanoOnizle);
        dugmeler.Controls.Add(new Label { Text = "Eksikleri ekle: projede olup tablolarda olmayan cihazları uygun raya ekler.", AutoSize = true, ForeColor = Color.DimGray, Padding = new Padding(6, 8, 0, 0) });
        l.Add(dugmeler);

        l.Add(new TabloDuzenleyici("Montaj plakası (her ray soldan sağa bu sırayla; 'Sağa yasla' işaretliler rayın sağ ucuna)", pano, "yerlesim", new[]
        {
            new Alan("ray", "Ray", Genislik: 40), new Alan("bmk", "BMK", Genislik: 70), new Alan("tur", "Tür", Tur.Secim, PanoYerlesim.PlakaTurleri, 105),
            new Alan("marka", "Marka", Genislik: 90), new Alan("tip", "Tip", Genislik: 190, Urun: UPano),
            new Alan("gen", "G mm", Genislik: 50), new Alan("yuk", "Y mm", Genislik: 50), new Alan("der", "D mm", Genislik: 50),
            new Alan("adet", "Klemens adedi (boş = şemadan)", Genislik: 95), new Alan("kat", "Klemens katı", Tur.Secim, new[] { "tek", "cift" }, 75),
            new Alan("bosluk", "Boşluk mm", Genislik: 65), new Alan("sag", "Sağa yasla", Tur.Onay, Genislik: 65),
            new Alan("etiketler", "Klemens etiketleri (boş = şemadan)", Genislik: 170), new Alan("kontrol", "Ölçü doğrulanacak", Tur.Onay, Genislik: 85),
            new Alan("not", "Not", Genislik: 160)
        }, 420, "Ölçüler G × Y × D mm (cihazın önden genişliği, yüksekliği, derinliği). Tip seçilince ölçü ürün bilgisinden gelir. Klemens şeridinin genişliği adet × 5,2 + 12 mm; " +
                "adet ve etiketler boşsa klemens planından alınır (çift katlıda etiket 'üst/alt'). Boşluk: cihazdan önceki ek aralık (sağa yaslananda sağındaki aralık)."));
        l.Add(new TabloDuzenleyici("Kapaktaki elemanlar", pano, "kapakElemanlari", new[]
        {
            new Alan("bmk", "BMK", Genislik: 70), new Alan("tur", "Tür", Tur.Secim, PanoYerlesim.KapakTurleri, 90), new Alan("tip", "Tip / açıklama", Genislik: 220),
            new Alan("kapak", "Kapak", Tur.Secim, new[] { "sol", "sağ", "tek" }, 60), new Alan("x", "Merkez x mm", Genislik: 75), new Alan("y", "Merkez y mm", Genislik: 75),
            new Alan("gen", "G mm", Genislik: 55), new Alan("yuk", "Y mm", Genislik: 55), new Alan("kesim", "Kesim (ör. 175 × 175, Ø22,5)", Genislik: 160),
            new Alan("kontrol", "Doğrulanacak", Tur.Onay, Genislik: 75), new Alan("not", "Not", Genislik: 160)
        }, 260, "Konum: önden bakışta panonun sol üst köşesinden eleman merkezine (mm). Kesim ölçüsü kapak DXF'ine delik olarak çizilir."));
        l.Add(new ListeDuzenleyici("Pano notları (her satır bir not; yerleşim sayfasında)", pano, "notlar", 110));
    }

    /// <summary>Bölüm JSON'dan yeniden kurulsun (açık düzenleyiciler eski değeri geri yazmasın).</summary>
    void BolumuYenile()
    {
        _aktif.Clear();
        Degisti(this, EventArgs.Empty);
        BeginInvoke(BolumGoster);
    }

    void PanoYerlestir()
    {
        DuzenleyicileriKaydet();
        var pano = _proje["pano"] as JsonObject;
        bool dolu = pano != null && ((pano["yerlesim"] as JsonArray)?.Count > 0 || (pano["kapakElemanlari"] as JsonArray)?.Count > 0);
        if (dolu && MessageBox.Show(this, "Montaj plakası ve kapak tabloları projeden yeniden yazılacak; elle yaptığınız değişiklikler silinir. Devam edilsin mi?",
                "Projeden yerleştir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            var s = PanoYerlesim.Yerlestir(_proje);
            BolumuYenile();
            var sb = new StringBuilder($"Yerleştirildi: plakada {s.Plaka.Count} cihaz, kapakta {s.Kapak.Count} eleman.");
            foreach (var n in s.Notlar) sb.AppendLine().Append("• " + n);
            Durum(sb.ToString().Split('\n')[0]);
            if (s.Notlar.Count > 0) MessageBox.Show(this, sb.ToString(), "Projeden yerleştir", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Yerleştirilemedi:\n" + ex.Message, "Projeden yerleştir", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    void PanoEksikleriEkle()
    {
        DuzenleyicileriKaydet();
        try
        {
            var eklenen = PanoYerlesim.EksikleriEkle(_proje);
            if (eklenen.Count == 0) { MessageBox.Show(this, "Tablolarda eksik cihaz yok.", "Eksikleri ekle", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            BolumuYenile();
            Durum("Pano yerleşimine eklendi: " + string.Join(", ", eklenen));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Eklenemedi:\n" + ex.Message, "Eksikleri ekle", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    void PanoOnizle()
    {
        if (!KayitliOlsun()) return;
        try
        {
            var mesajlar = new List<string>();
            var html = Uretici.HtmlYaz(_proje, _dosya!, out var cikti, mesajlar);
            _sonCikti = cikti;
            var pano = Uretici.PanoHtml(html);
            if (pano is null)
            {
                MessageBox.Show(this, "Pano yerleşimi kapalı ('Pano yerleşimini çiz' işaretli değil)" + (mesajlar.Count > 0 ? ":\n" + string.Join("\n", mesajlar) : "."), "Pano önizle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Process.Start(new ProcessStartInfo(pano) { UseShellExecute = true });
            Durum("Pano önizlemesi tarayıcıda açıldı" + (mesajlar.Count > 0 ? ": " + string.Join(" · ", mesajlar) : "."));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Önizleme açılamadı:\n" + ex.Message, "Pano önizle", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Delta ASDA-B2 CN1: Akım projelerindeki pals/yön kontrol bağlantısı (pin, sinyal, kablo rengi)
    static JsonArray AsdaB2Sinyalleri()
    {
        (string pin, string ad, string aciklama, string yon, string plc, string renk)[] s =
        {
            ("41", "/PULSE", "Darbe (pals)", "giris", "", "KAHVE_KIRMIZI"),
            ("37", "/SIGN", "Yön", "giris", "", "GRİ_KAHVE"),
            ("35", "PULL HI", "Darbe beslemesi", "giris", "+24V", "GRİ_PEMBE"),
            ("9", "DI1 SON", "Servo enable", "giris", "", "BEYAZ_PEMBE"),
            ("10", "DI2", "Acil stop", "giris", "", "PEMBE_KAHVE"),
            ("33", "DI5 ARST", "Arıza reset", "giris", "", "KAHVE"),
            ("11", "COM+", "DI ortak +24 V", "giris", "+24V", "BEYAZ_MAVİ"),
            ("7", "DO1+", "Servo hazır +", "cikis", "+24V", "PEMBE"),
            ("6", "DO1- SRDY", "Servo hazır", "cikis", "", "GRİ"),
            ("5", "DO2+", "Fren +", "cikis", "+24V", "MAVİ"),
            ("4", "DO2-", "Fren", "cikis", "", "KIRMIZI"),
            ("3", "DO3+", "Yedek +", "cikis", "", "MOR"),
            ("2", "DO3-", "Yedek", "cikis", "", "SİYAH")
        };
        var a = new JsonArray();
        foreach (var r in s) a.Add(new JsonObject { ["pin"] = r.pin, ["ad"] = r.ad, ["aciklama"] = r.aciklama, ["yon"] = r.yon, ["plc"] = r.plc, ["renk"] = r.renk });
        return a;
    }

    static JsonArray PinListesi(int n)
    {
        var a = new JsonArray();
        for (int i = 1; i <= n; i++) a.Add(new JsonObject { ["pin"] = i.ToString(), ["renk"] = "", ["io"] = "", ["ad"] = "", ["not"] = "" });
        return a;
    }

    void AdresOlustur()
    {
        DuzenleyicileriKaydet();
        using var f = new Form { Text = "Adres listesi oluştur", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(420, 210), Font = Font };
        var t = new TableLayoutPanel { Dock = DockStyle.Top, Height = 150, ColumnCount = 2, Padding = new Padding(10) };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        TextBox Kutu(string etiket, string deger) { t.Controls.Add(new Label { Text = etiket, AutoSize = true, Anchor = AnchorStyles.Left }); var tb = new TextBox { Text = deger, Dock = DockStyle.Fill }; t.Controls.Add(tb); return tb; }
        var gOn = Kutu("Giriş öneki", "X0.");
        var gSay = Kutu("Giriş sayısı", "16");
        var cOn = Kutu("Çıkış öneki", "Y0.");
        var cSay = Kutu("Çıkış sayısı", "12");
        var bayt = new CheckBox { Text = "Bayt.bit (I0.0 … I0.7, I1.0 …) — önek yalnız harf", AutoSize = true };
        t.Controls.Add(bayt);
        t.SetColumnSpan(bayt, 2);
        var tamam = new Button { Text = "Oluştur", DialogResult = DialogResult.OK, Location = new Point(230, 170), Width = 85 };
        var iptal = new Button { Text = "Vazgeç", DialogResult = DialogResult.Cancel, Location = new Point(322, 170), Width = 85 };
        f.Controls.AddRange(new Control[] { t, tamam, iptal });
        f.AcceptButton = tamam;
        f.CancelButton = iptal;
        if (f.ShowDialog(this) != DialogResult.OK) return;
        string Adr(string on, int i) => bayt.Checked ? on + (i / 8) + "." + (i % 8) : on + i;
        void Doldur(string key, string on, string sayi)
        {
            if (!int.TryParse(sayi, out var n) || n <= 0) return;
            var dizi = J.Dizi(_proje, key);
            if (dizi.Count > 0 && MessageBox.Show(this, (key == "plcIn" ? "Giriş" : "Çıkış") + " listesi dolu. Silinip yeniden oluşturulsun mu?", "Adres listesi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var a = new JsonArray();
            for (int i = 0; i < n; i++) a.Add(new JsonObject { ["adr"] = Adr(on, i), ["tel"] = "", ["sembol"] = "", ["aciklama"] = "Yedek", ["cihaz"] = "", ["tur"] = "" });
            _proje[key] = a;
        }
        Doldur("plcIn", gOn.Text, gSay.Text);
        Doldur("plcOut", cOn.Text, cSay.Text);
        _aktif.Clear();
        Degisti(this, EventArgs.Empty);
        int s = _bolumler.SelectedIndex;
        _bolumler.SelectedIndex = -1;
        _bolumler.SelectedIndex = s;
    }
}

/// <summary>
/// Odak değişince içeriği kendiliğinden kaydırmayan kaydırmalı panel.
/// WinForms, etkin denetim (ör. tablo) odak aldığında ya da form yeniden etkinleşince (ürün listesinden seçip dönünce)
/// AutoScroll paneli o denetimi gösterecek şekilde kaydırır; uzun tablolarda bu sayfayı aşağı çeker.
/// Denetimin bir kısmı görünüyorsa kaydırılmaz; tamamen dışardaysa (ör. Tab ile geçildi) eskisi gibi kaydırılır.
/// </summary>
public sealed class KaymayanPanel : Panel
{
    protected override Point ScrollToControl(Control activeControl)
    {
        // denetimin bu panelin istemci alanındaki konumu (iç içe denetimlerde ebeveynlerin konumu eklenir)
        var konum = activeControl.Location;
        for (var c = activeControl.Parent; c != null && c != this; c = c.Parent) konum.Offset(c.Location);
        var r = new Rectangle(konum, activeControl.Size);
        return r.IntersectsWith(ClientRectangle) ? DisplayRectangle.Location : base.ScrollToControl(activeControl);
    }
}
