using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;

namespace ElektrikProjeOlusturucu;

public sealed record ListeSayfasi(string Ad, string[] Basliklar, double[] Genislikler, List<object[]> Satirlar, int SayiSutunu = -1);

/// <summary>Şemanın hesapladığı listeleri (sayfa numaralarıyla) Excel'e (yoksa CSV'ye) yazar.</summary>
static class ExcelYazici
{
    static string S(JsonNode? o, string k) => J.Oku(o as JsonObject, k);
    static IEnumerable<JsonObject> Liste(JsonObject l, string k) => (l[k] as JsonArray ?? new JsonArray()).OfType<JsonObject>();

    public static List<ListeSayfasi> Sayfalar(JsonObject proje, JsonObject l)
    {
        var meta = proje["meta"] as JsonObject;
        var tesis = S(meta, "tesis");
        var onayli = S(meta, "durum") != "TASLAK";
        var r = new List<ListeSayfasi>();

        // Ürün bilgisinden gelen bağlantı uçları varsa listenin sonuna sütun eklenir (yoksa liste eskisi gibi).
        var cihazlar = Liste(l, "cihaz").ToList();
        bool uclu = cihazlar.Any(d => S(d, "uclar").Length > 0);
        r.Add(new("Cihaz listesi",
            new[] { "Cihaz etiketi (BMK)", "Tesis (=)", "Yer (+)", "Fonksiyon metni", "Üretici", "Parça no / tip", "Sistem kartı", "Adet", "Şema sayfası", "Not" }.Concat(uclu ? new[] { "Bağlantı uçları" } : Array.Empty<string>()).ToArray(),
            new double[] { 16, 9, 9, 52, 14, 30, 26, 7, 12, 30 }.Concat(uclu ? new double[] { 30 } : Array.Empty<double>()).ToArray(),
            cihazlar.Select(d => new object[] { S(d, "bmk"), tesis, S(d, "yer"), S(d, "aciklama"), S(d, "uretici"), S(d, "tip"), S(d, "kart"), Sayi(S(d, "adet")), S(d, "sayfa"), S(d, "not") }
                .Concat(uclu ? new object[] { S(d, "uclar") } : Array.Empty<object>()).ToArray()).ToList(), 7));

        r.Add(new("PLC G-Ç",
            new[] { "PLC (BMK)", "Yön", "PLC adresi", "Sembolik adres", "Veri tipi", "Fonksiyon metni", "Bağlı cihaz", "Klemens", "Şema sayfası", "Not" },
            new double[] { 10, 8, 11, 22, 9, 40, 14, 18, 12, 44 },
            Liste(l, "plc").Select(d => new object[] { S(d, "bmk"), S(d, "yon"), S(d, "adr"), S(d, "sembol"), "BOOL", S(d, "aciklama"), S(d, "cihaz"), S(d, "klemens"), S(d, "sayfa"),
                S(d, "eskiAdr").Length > 0 ? "sembol tablosunda " + S(d, "eskiAdr") + " → " + S(d, "adr") + " olarak değiştirilmeli" : "" }).ToList()));

        var uzak = Liste(l, "uzak").ToList();
        if (uzak.Count > 0)
            r.Add(new("Uzak G-Ç",
                new[] { "Modül", "Yön", "Adres", "PLC sembolü", "Cihaz etiketi", "Fonksiyon metni", "Bağlantı / tip", "Şema sayfası", "Not" },
                new double[] { 24, 8, 10, 22, 18, 30, 30, 12, 30 },
                uzak.Select(d => new object[] { S(d, "modul"), S(d, "yon"), S(d, "adr"), S(d, "sembol"), S(d, "etiket"), S(d, "aciklama"), S(d, "tip"), S(d, "sayfa"), S(d, "not") }).ToList()));

        r.Add(new("Klemens",
            new[] { "Klemens şeridi", "No", "Kat", "Tel", "Tip", "Potansiyel / sinyal", "İç bağlantı", "Dış bağlantı", "Şema sayfası" },
            new double[] { 12, 7, 7, 7, 30, 16, 22, 60, 12 },
            Liste(l, "klemens").Select(d => new object[] { S(d, "seri"), S(d, "no"), S(d, "kat"), S(d, "tel"), S(d, "tip"), S(d, "pot"), S(d, "ic"), S(d, "dis"), S(d, "sayfa") }).ToList()));

        r.Add(new("Tel listesi",
            new[] { "Tel no", "Potansiyel / açıklama", "Renk", "Kesit", "Bağlantı noktaları", "Şema sayfası" },
            new double[] { 9, 34, 14, 22, 90, 12 },
            Liste(l, "tel").Select(d => new object[] { S(d, "no"), S(d, "pot"), S(d, "renk"), S(d, "kesit"), S(d, "baglanti"), S(d, "sayfa") }).ToList()));

        r.Add(new("Kablo",
            new[] { "Kablo (BMK)", "Tip", "Nereden", "Nereye", "Şema sayfası" },
            new double[] { 12, 40, 50, 50, 12 },
            Liste(l, "kablo").Select(d => new object[] { S(d, "bmk"), S(d, "tip"), S(d, "nereden"), S(d, "nereye"), S(d, "sayfa") }).ToList()));

        var motor = Liste(l, "motor").ToList();
        if (motor.Count > 0)
            r.Add(new("Motorlar",
                new[] { "Motor (BMK)", "Ad", "Yol verme", "Motor koruma", "Kontaktör", "Sürücü / yol verici", "Klemens", "Kablo", "Motor verisi", "Şema sayfası" },
                new double[] { 11, 26, 12, 34, 30, 30, 18, 24, 40, 12 },
                motor.Select(d => new object[] { S(d, "bmk"), S(d, "ad"), S(d, "tur"), S(d, "koruma"), S(d, "kontaktor"), S(d, "surucu"), S(d, "klemens"), S(d, "kablo"), S(d, "motor"), S(d, "sayfa") }).ToList()));

        var servo = Liste(l, "servo").ToList();
        if (servo.Count > 0)
            r.Add(new("Servo sinyalleri",
                new[] { "Sürücü", "Model", "Pin", "Sinyal", "Açıklama", "Yön", "PLC / bağlantı", "Kablo rengi", "Şema sayfası" },
                new double[] { 14, 26, 7, 14, 28, 16, 16, 18, 12 },
                servo.Select(d => new object[] { S(d, "surucu"), S(d, "model"), S(d, "pin"), S(d, "ad"), S(d, "aciklama"), S(d, "yon"), S(d, "plc"), S(d, "renk"), S(d, "sayfa") }).ToList()));

        var fis = Liste(l, "fis").ToList();
        if (fis.Count > 0)
            r.Add(new("Fiş bağlantıları",
                new[] { "Fiş", "Başlık", "Pin", "Kablo rengi", "G/Ç", "G/Ç adı / açıklama", "Not" },
                new double[] { 9, 30, 6, 22, 8, 50, 30 },
                fis.Select(d => new object[] { S(d, "fis"), S(d, "baslik"), S(d, "pin"), S(d, "renk"), S(d, "io"), S(d, "ad"), S(d, "not") }).ToList()));

        var ag = Liste(l, "ag").ToList();
        if (ag.Count > 0)
            r.Add(new("Ağ (IP)", new[] { "Cihaz", "IP adresi", "Not" }, new double[] { 40, 16, 60 },
                ag.Select(d => new object[] { S(d, "cihaz"), S(d, "ip"), S(d, "not") }).ToList()));

        var notlar = (l["notlar"] as JsonArray ?? new JsonArray()).Select(n => n?.ToString() ?? "").Where(s => s.Length > 0).ToList();
        if (notlar.Count > 0)
            r.Add(new(onayli ? "Notlar" : "Doğrulanacaklar", new[] { "No", onayli ? "Not" : "Doğrulanacak nokta" }, new double[] { 5, 150 },
                notlar.Select((n, i) => new object[] { (i + 1).ToString(), n }).ToList()));
        return r;
    }

    static object Sayi(string s) => double.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : s;

    static string Harf(int sutun)
    {
        var s = "";
        while (sutun > 0) { int m = (sutun - 1) % 26; s = (char)('A' + m) + s; sutun = (sutun - 1) / 26; }
        return s;
    }

    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    public static void ExcelYaz(List<ListeSayfasi> sayfalar, string yol)
    {
        var pid = new uint[1];
        try { ExcelIc(sayfalar, yol, pid); }
        finally
        {
            // COM nesneleri bırakılınca Excel kapanır; kapanmazsa yalnız bu programın açtığı gizli Excel sonlandırılır
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); GC.WaitForPendingFinalizers();
            if (pid[0] != 0)
            {
                try
                {
                    using var p = System.Diagnostics.Process.GetProcessById((int)pid[0]);
                    if (!p.WaitForExit(5000)) p.Kill();
                }
                catch (ArgumentException) { /* zaten kapandı */ }
                catch (InvalidOperationException) { }
            }
        }
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static void ExcelIc(List<ListeSayfasi> sayfalar, string yol, uint[] pid)
    {
        var tip = Type.GetTypeFromProgID("Excel.Application") ?? throw new InvalidOperationException("Microsoft Excel kurulu değil");
        dynamic? xl = null, wb = null;
        try
        {
            xl = Activator.CreateInstance(tip)!;
            try { GetWindowThreadProcessId(new IntPtr((long)xl.Hwnd), out pid[0]); } catch { }
            xl.Visible = false;
            xl.DisplayAlerts = false;
            xl.ScreenUpdating = false;
            xl.SheetsInNewWorkbook = sayfalar.Count;
            wb = xl.Workbooks.Add();
            for (int i = 0; i < sayfalar.Count; i++)
            {
                var sp = sayfalar[i];
                dynamic ws = wb.Worksheets[i + 1];
                ws.Name = sp.Ad;
                int nS = sp.Basliklar.Length, nR = sp.Satirlar.Count + 1;
                var son = Harf(nS);
                dynamic hepsi = ws.Range["A1:" + son + nR];
                hepsi.NumberFormat = "@";
                if (sp.SayiSutunu >= 0) ws.Range[Harf(sp.SayiSutunu + 1) + "2:" + Harf(sp.SayiSutunu + 1) + Math.Max(2, nR)].NumberFormat = "General";
                var veri = new object[nR, nS];
                for (int c = 0; c < nS; c++) veri[0, c] = sp.Basliklar[c];
                for (int r = 0; r < sp.Satirlar.Count; r++)
                    for (int c = 0; c < nS; c++) veri[r + 1, c] = c < sp.Satirlar[r].Length ? sp.Satirlar[r][c] ?? "" : "";
                hepsi.Value2 = veri;
                hepsi.Font.Name = "Arial";
                hepsi.Font.Size = 10;
                hepsi.VerticalAlignment = -4160; // xlTop
                hepsi.Borders.LineStyle = 1;
                hepsi.Borders.Color = 0xBFBFBF;
                dynamic bas = ws.Range["A1:" + son + "1"];
                bas.Font.Bold = true;
                bas.Interior.Color = 0xEBE7E5;
                bas.WrapText = true;
                for (int c = 0; c < nS; c++) ws.Columns[c + 1].ColumnWidth = sp.Genislikler[c];
                hepsi.AutoFilter();
                try
                {
                    ws.Activate();
                    xl.ActiveWindow.SplitRow = 1;
                    xl.ActiveWindow.FreezePanes = true;
                }
                catch { /* gizli Excel'de pencere yoksa başlık dondurma atlanır */ }
                ws.PageSetup.Orientation = 2; // yatay
                ws.PageSetup.Zoom = false;
                ws.PageSetup.FitToPagesWide = 1;
                ws.PageSetup.FitToPagesTall = false;
                ws.PageSetup.PrintTitleRows = "$1:$1";
                Marshal.FinalReleaseComObject(bas);
                Marshal.FinalReleaseComObject(hepsi);
                Marshal.FinalReleaseComObject(ws);
            }
            ((dynamic)wb.Worksheets[1]).Activate();
            wb.SaveAs(yol, 51);
        }
        finally
        {
            if (wb is not null) { try { wb.Close(false); } catch { } Marshal.FinalReleaseComObject(wb); }
            if (xl is not null) { try { xl.Quit(); } catch { } Marshal.FinalReleaseComObject(xl); }
        }
    }

    public static void CsvYaz(List<ListeSayfasi> sayfalar, string klasor)
    {
        Directory.CreateDirectory(klasor);
        static string Q(object? v) { var s = Convert.ToString(v, System.Globalization.CultureInfo.CurrentCulture) ?? ""; return "\"" + s.Replace("\"", "\"\"") + "\""; }
        foreach (var sp in sayfalar)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(";", sp.Basliklar.Select(Q)));
            foreach (var r in sp.Satirlar) sb.AppendLine(string.Join(";", r.Select(Q)));
            var ad = string.Concat(sp.Ad.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
            File.WriteAllText(Path.Combine(klasor, ad + ".csv"), sb.ToString(), new UTF8Encoding(true));
        }
    }
}
