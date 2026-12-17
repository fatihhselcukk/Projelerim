using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

public sealed class UretimSonucu
{
    public bool Basarili { get; set; }
    public string CiktiKlasoru { get; set; } = "";
    public string? Pdf { get; set; }
    public string? Excel { get; set; }
    public string? Html { get; set; }
    public int SayfaSayisi { get; set; }
    /// <summary>Pano yerleşimi çıktıları (PDF, PNG, DXF); pano çizimi kapalıysa boş.</summary>
    public List<string> PanoDosyalari { get; } = new();
    public List<string> Mesajlar { get; } = new();
}

/// <summary>proje.json → şema HTML (şablon) → Edge ile PDF, hesaplanan listelerden Excel.</summary>
static class Uretici
{
    public static string SablonKlasoru => Path.Combine(AppContext.BaseDirectory, "sablonlar");

    public static string? TarayiciYolu()
    {
        string[] adaylar =
        {
            @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
            @"C:\Program Files\Microsoft\Edge\Application\msedge.exe",
            @"C:\Program Files\Google\Chrome\Application\chrome.exe",
            @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Google\Chrome\Application\chrome.exe")
        };
        return adaylar.FirstOrDefault(File.Exists);
    }

    public static string DosyaAdi(JsonObject proje)
    {
        var no = J.Oku(proje["meta"] as JsonObject, "projeNo").Trim();
        if (no.Length == 0) no = "Proje";
        var sb = new StringBuilder();
        foreach (var c in no) sb.Append(Path.GetInvalidFileNameChars().Contains(c) || char.IsWhiteSpace(c) ? '_' : c);
        return sb.ToString();
    }

    /// <summary>Yalnız HTML'i yazar (önizleme ve üretimin ilk adımı).</summary>
    public static string HtmlYaz(JsonObject proje, string projeDosyasi, out string ciktiKlasoru, List<string>? mesajlar = null)
        => HtmlYaz(proje, projeDosyasi, out ciktiKlasoru, out _, mesajlar);

    /// <summary>
    /// HTML'i yazar. Pano çizilecekse veri, yerleşim tabloları tamamlanmış proje kopyasıdır (panoVeri);
    /// ayrıca pano önizlemesi için kaynak\pano.html yazılır.
    /// </summary>
    public static string HtmlYaz(JsonObject proje, string projeDosyasi, out string ciktiKlasoru, out JsonObject? panoVeri, List<string>? mesajlar)
    {
        panoVeri = null;
        if (PanoYerlesim.Cizilsin(proje))
        {
            try { panoVeri = PanoYerlesim.Tamamla(proje, mesajlar); }
            catch (Exception ex) { mesajlar?.Add("Pano yerleşimi hazırlanamadı: " + ex.Message); }
        }
        var projeKlasoru = Path.GetDirectoryName(Path.GetFullPath(projeDosyasi))!;
        ciktiKlasoru = Path.Combine(projeKlasoru, "cikti");
        var kaynak = Path.Combine(ciktiKlasoru, "kaynak");
        Directory.CreateDirectory(kaynak);

        // görselleri çıktıya kopyala (şema bunları göreli yoldan okur)
        foreach (var g in (proje["gorseller"] as JsonArray ?? new JsonArray()).OfType<JsonObject>())
        {
            var rel = J.Oku(g, "dosya");
            if (rel.Length == 0) continue;
            var src = Path.IsPathRooted(rel) ? rel : Path.Combine(projeKlasoru, rel.Replace('/', Path.DirectorySeparatorChar));
            if (Path.IsPathRooted(rel))
            {
                mesajlar?.Add("Görsel proje klasöründe değil, atlandı: " + rel);
                continue;
            }
            if (!File.Exists(src)) { mesajlar?.Add("Görsel bulunamadı: " + rel); continue; }
            var dst = Path.Combine(kaynak, rel.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
            File.Copy(src, dst, true);
        }

        var sablon = File.ReadAllText(Path.Combine(SablonKlasoru, "sema.html"), Encoding.UTF8);
        // Güvenlik rölelerinin bağlantı tarifi katalogdan (ürün kartı) eklenir; proje dosyasına yazılmaz.
        var veri = GuvenlikBaglanti.VeriyeEkle(panoVeri ?? proje).ToJsonString(J.Yazim).Replace("</", "<\\/");
        var html = sablon.Replace("/*DATA*/null", veri);
        var htmlYolu = Path.Combine(kaynak, "sema.html");
        File.WriteAllText(htmlYolu, html, new UTF8Encoding(false));
        File.Copy(Path.Combine(SablonKlasoru, "logo.js"), Path.Combine(kaynak, "logo.js"), true);
        File.Copy(Path.Combine(SablonKlasoru, "pano.js"), Path.Combine(kaynak, "pano.js"), true);
        var panoHtml = Path.Combine(kaynak, "pano.html");
        if (panoVeri != null)
            File.WriteAllText(panoHtml, html.Replace("<body>", "<body>\n<script>var PANO_MOD = 'onizle';</script>"), new UTF8Encoding(false));
        else Sil(panoHtml);
        File.WriteAllText(Path.Combine(kaynak, "proje.json"), J.Yaz(proje), new UTF8Encoding(false));
        return htmlYolu;
    }

    /// <summary>Pano önizleme sayfası (HtmlYaz'dan sonra; pano çizimi kapalıysa yok).</summary>
    public static string? PanoHtml(string semaHtml)
    {
        var yol = Path.Combine(Path.GetDirectoryName(semaHtml)!, "pano.html");
        return File.Exists(yol) ? yol : null;
    }

    public static async Task<UretimSonucu> Uret(JsonObject proje, string projeDosyasi, bool pdf, bool excel, IProgress<string>? ilerleme)
    {
        var sonuc = new UretimSonucu();
        var tarayici = TarayiciYolu();
        if (tarayici is null)
        {
            sonuc.Mesajlar.Add("Microsoft Edge veya Google Chrome bulunamadı; PDF için biri gerekli.");
            return sonuc;
        }

        ilerleme?.Report("Şema hazırlanıyor…");
        var html = HtmlYaz(proje, projeDosyasi, out var cikti, out var panoVeri, sonuc.Mesajlar);
        sonuc.CiktiKlasoru = cikti;
        sonuc.Html = html;
        var url = new Uri(html).AbsoluteUri;
        var ad = DosyaAdi(proje);

        ilerleme?.Report("Şema kontrol ediliyor…");
        var dom = await Calistir(tarayici, new[] { "--dump-dom", url }, true);
        var hata = Regex.Match(dom, @"Şablon hatası: ([^<]*\(satır \d+:\d+\))");
        if (hata.Success)
        {
            sonuc.Mesajlar.Add("Şema çizilemedi: " + System.Net.WebUtility.HtmlDecode(hata.Groups[1].Value));
            return sonuc;
        }
        var m = Regex.Match(dom, "id=\"listeler\"[^>]*>(.*?)</script>", RegexOptions.Singleline);
        if (!m.Success)
        {
            sonuc.Mesajlar.Add("Şema çıktısı okunamadı (tarayıcı sayfayı açamadı).");
            return sonuc;
        }
        var listeler = JsonNode.Parse(m.Groups[1].Value)!.AsObject();
        sonuc.SayfaSayisi = (int?)listeler["sayfa"] ?? 0;

        if (pdf)
        {
            ilerleme?.Report("PDF yazılıyor…");
            var pdfYolu = Path.Combine(cikti, ad + "_Elektrik_Semasi.pdf");
            if (!Sil(pdfYolu))
            {
                sonuc.Mesajlar.Add("PDF dosyası açık olduğu için yazılamadı. Kapatıp tekrar deneyin: " + pdfYolu);
                return sonuc;
            }
            await Calistir(tarayici, new[] { "--no-pdf-header-footer", "--print-to-pdf=" + pdfYolu, url }, false);
            if (!File.Exists(pdfYolu) || new FileInfo(pdfYolu).Length == 0)
            {
                sonuc.Mesajlar.Add("PDF oluşturulamadı.");
                return sonuc;
            }
            sonuc.Pdf = pdfYolu;

            if (panoVeri != null) await PanoUret(tarayici, url, cikti, ad, panoVeri, sonuc, ilerleme);
        }

        if (excel)
        {
            ilerleme?.Report("Excel listeleri yazılıyor…");
            var xlsx = Path.Combine(cikti, ad + "_Elektrik_Listeleri.xlsx");
            if (!Sil(xlsx))
                sonuc.Mesajlar.Add("Excel dosyası açık olduğu için yazılamadı. Kapatıp tekrar deneyin: " + xlsx);
            else
            {
                var sayfalar = ExcelYazici.Sayfalar(proje, listeler);
                try
                {
                    await Task.Run(() => ExcelYazici.ExcelYaz(sayfalar, xlsx));
                    sonuc.Excel = xlsx;
                }
                catch (Exception ex)
                {
                    var csvKlasor = Path.Combine(cikti, "listeler_csv");
                    ExcelYazici.CsvYaz(sayfalar, csvKlasor);
                    sonuc.Excel = csvKlasor;
                    sonuc.Mesajlar.Add("Excel kullanılamadı (" + ex.Message + "); listeler CSV olarak yazıldı.");
                }
            }
        }

        sonuc.Basarili = true;
        ilerleme?.Report("Hazır.");
        return sonuc;
    }

    /// <summary>Pano yerleşimi: montaj plakası ve kapak DXF, yerleşim PDF (1 sf), görsel PDF (3 sf), görsel ve kapak PNG.</summary>
    static async Task PanoUret(string tarayici, string url, string cikti, string ad, JsonObject panoVeri, UretimSonucu sonuc, IProgress<string>? ilerleme)
    {
        ilerleme?.Report("Pano yerleşimi çiziliyor…");
        var dom = await Calistir(tarayici, new[] { "--dump-dom", url + "?pano=dxf" }, true);
        var hata = Regex.Match(dom, @"Şablon hatası: ([^<]*\(satır \d+:\d+\))");
        if (hata.Success)
        {
            sonuc.Mesajlar.Add("Pano yerleşimi çizilemedi: " + System.Net.WebUtility.HtmlDecode(hata.Groups[1].Value));
            return;
        }
        var oz = Regex.Match(dom, "id=\"panoOzet\"[^>]*>(.*?)</script>", RegexOptions.Singleline);
        if (oz.Success && JsonNode.Parse(oz.Groups[1].Value) is JsonObject o)
        {
            var sigmiyor = (int?)o["sigmiyor"] ?? 0;
            if (sigmiyor > 0) sonuc.Mesajlar.Add($"Pano: raylar montaj plakasına sığmıyor ({sigmiyor} mm eksik). 'Pano yerleşimi' bölümünden düzenleyin.");
            var tasan = (o["tasan"] as JsonArray ?? new JsonArray()).Select(x => x?.ToString()).ToList();
            if (tasan.Count > 0) sonuc.Mesajlar.Add("Pano: ray " + string.Join(", ", tasan) + " taşıyor (cihazlar raya sığmıyor).");
        }
        foreach (var (id, dosya) in new[] { ("dxfPlaka", "_Montaj_Plakasi.dxf"), ("dxfKapak", "_Pano_Kapak.dxf") })
        {
            var m = Regex.Match(dom, "<pre id=\"" + id + "\">(.*?)</pre>", RegexOptions.Singleline);
            var yol = Path.Combine(cikti, ad + dosya);
            if (!m.Success) { sonuc.Mesajlar.Add("Pano DXF okunamadı: " + Path.GetFileName(yol)); continue; }
            if (!Sil(yol)) { sonuc.Mesajlar.Add("DXF dosyası açık olduğu için yazılamadı: " + yol); continue; }
            // tarayıcının stdout'u satır sonlarını \r\r\n yapabiliyor: hepsi \r\n'e
            var metin = System.Net.WebUtility.HtmlDecode(m.Groups[1].Value).Replace("\r", "").Replace("\n", "\r\n");
            File.WriteAllText(yol, metin, Encoding.ASCII);
            sonuc.PanoDosyalari.Add(yol);
        }

        foreach (var (kip, dosya) in new[] { ("yerlesim", "_Pano_Yerlesimi.pdf"), ("gorsel", "_Pano_Gorsel.pdf") })
        {
            var yol = Path.Combine(cikti, ad + dosya);
            if (!Sil(yol)) { sonuc.Mesajlar.Add("PDF dosyası açık olduğu için yazılamadı: " + yol); continue; }
            await Calistir(tarayici, new[] { "--no-pdf-header-footer", "--print-to-pdf=" + yol, url + "?pano=" + kip }, false);
            if (await Bekle(yol)) sonuc.PanoDosyalari.Add(yol);
            else sonuc.Mesajlar.Add("Pano PDF oluşturulamadı: " + Path.GetFileName(yol));
        }

        ilerleme?.Report("Pano görselleri yazılıyor…");
        foreach (var (kip, dosya, kapak) in new[] { ("png", "_Pano_Gorsel.png", false), ("kapakpng", "_Pano_Kapak.png", true) })
        {
            var yol = Path.Combine(cikti, ad + dosya);
            if (!Sil(yol)) { sonuc.Mesajlar.Add("Resim dosyası açık olduğu için yazılamadı: " + yol); continue; }
            var (g, y) = PanoYerlesim.GorselPiksel(panoVeri, kapak);
            await Calistir(tarayici, new[] { "--hide-scrollbars", "--window-size=" + g + "," + y, "--screenshot=" + yol, url + "?pano=" + kip }, false);
            if (await Bekle(yol)) sonuc.PanoDosyalari.Add(yol);
            else sonuc.Mesajlar.Add("Pano resmi oluşturulamadı: " + Path.GetFileName(yol));
        }
    }

    /// <summary>Tarayıcı kapandıktan sonra dosyanın diske düşmesini kısa süre bekler.</summary>
    static async Task<bool> Bekle(string yol)
    {
        for (int i = 0; i < 20; i++)
        {
            if (File.Exists(yol) && new FileInfo(yol).Length > 0) return true;
            await Task.Delay(250);
        }
        return false;
    }

    static bool Sil(string yol)
    {
        try { if (File.Exists(yol)) File.Delete(yol); return true; }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

    static async Task<string> Calistir(string tarayici, string[] ekler, bool ciktiOku)
    {
        var profil = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ElektrikProjeOlusturucu", "tarayici");
        Directory.CreateDirectory(profil);
        var psi = new ProcessStartInfo(tarayici)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8
        };
        foreach (var a in new[] { "--headless=new", "--disable-gpu", "--no-first-run", "--disable-extensions", "--user-data-dir=" + profil, "--virtual-time-budget=10000" })
            psi.ArgumentList.Add(a);
        foreach (var a in ekler) psi.ArgumentList.Add(a);

        using var p = new Process { StartInfo = psi };
        p.ErrorDataReceived += (_, _) => { };
        p.Start();
        p.BeginErrorReadLine();
        var oku = p.StandardOutput.ReadToEndAsync();
        using var zaman = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        try { await p.WaitForExitAsync(zaman.Token); }
        catch (OperationCanceledException) { try { p.Kill(true); } catch { } }
        var cikti = await oku;
        return ciktiOku ? cikti : "";
    }
}
