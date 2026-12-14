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
    {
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
        var veri = proje.ToJsonString(J.Yazim).Replace("</", "<\\/");
        var html = sablon.Replace("/*DATA*/null", veri);
        var htmlYolu = Path.Combine(kaynak, "sema.html");
        File.WriteAllText(htmlYolu, html, new UTF8Encoding(false));
        File.Copy(Path.Combine(SablonKlasoru, "logo.js"), Path.Combine(kaynak, "logo.js"), true);
        File.WriteAllText(Path.Combine(kaynak, "proje.json"), J.Yaz(proje), new UTF8Encoding(false));
        return htmlYolu;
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
        var html = HtmlYaz(proje, projeDosyasi, out var cikti, sonuc.Mesajlar);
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
