using System.Text.Json.Nodes;

namespace ElektrikProjeOlusturucu;

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        // Komut satırı: ElektrikProjeOlusturucu.exe --olustur proje.json  (arayüzsüz üretim, sonuç cikti\olusturma.log)
        if (args.Length >= 2 && args[0] == "--olustur")
            return KomutSatiriUret(args[1]);
        // ElektrikProjeOlusturucu.exe --katalog-al liste.xlsx [--ekle]  (malzeme listesinden ürün kataloğu, sonuç katalog_al.log)
        if (args.Length >= 2 && args[0] == "--katalog-al")
            return KatalogAl(args[1], args.Contains("--ekle"));
        // ElektrikProjeOlusturucu.exe --belge-oku veri_sayfasi.pdf [kod] [marka]  (döküman okuma testi, sonuç belge_oku.log)
        if (args.Length >= 2 && args[0] == "--belge-oku")
            return BelgeOku(args[1], args.Length > 2 ? args[2] : "", args.Length > 3 ? args[3] : "");
        // ElektrikProjeOlusturucu.exe --eplan-al proje.pdf [hedef_klasör] [--gorselsiz]  (EPLAN PDF → proje.json, rapor eplan_aktarim.txt)
        if (args.Length >= 2 && args[0] == "--eplan-al")
            return EplanAl(args[1], args.Length > 2 && !args[2].StartsWith("--") ? args[2] : null, !args.Contains("--gorselsiz"));

        ApplicationConfiguration.Initialize();
        Application.Run(new AnaForm(args.Length > 0 ? args[0] : null));
        return 0;
    }

    static int KatalogAl(string dosya, bool ekle)
    {
        var log = new List<string>();
        int kod;
        try
        {
            var tam = Path.GetFullPath(dosya);
            var s = KatalogAktarici.Oku(tam);
            var kok = ekle ? Katalog.KokOku() : new JsonObject { ["surum"] = 1, ["urunler"] = new JsonArray() };
            int eklenen = Katalog.Birlestir(kok, s.Urunler, Path.GetFileName(tam));
            Katalog.Kaydet(kok);
            log.Add($"{s.Toplam} kalem okundu, {s.Urunler.Count} ürün sınıflandı, {eklenen} ürün eklendi → {Katalog.KullaniciYolu}");
            foreach (var g in s.Urunler.GroupBy(u => u.Kategori).OrderByDescending(g => g.Count())) log.Add($"  {g.Key}: {g.Count()}");
            log.Add($"Sınıflandırılamayan {s.Siniflanamayan.Count} kalem:");
            log.AddRange(s.Siniflanamayan.Select(x => "  " + x));
            kod = 0;
        }
        catch (Exception ex)
        {
            log.Add("HATA: " + ex);
            kod = 2;
        }
        File.WriteAllLines(Path.Combine(AppContext.BaseDirectory, "katalog_al.log"), log);
        return kod;
    }

    static int BelgeOku(string dosya, string kod, string marka)
    {
        var log = new List<string>();
        int sonuc;
        try
        {
            var metin = BelgeOkuyucu.MetinOku(Path.GetFullPath(dosya), out _);
            var b = BelgeOkuyucu.Coz(metin, kod, marka);
            log.Add(BelgeOkuyucu.Rapor(b));
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "belge_oku_metin.txt"), metin);
            sonuc = 0;
        }
        catch (Exception ex)
        {
            log.Add("HATA: " + ex);
            sonuc = 2;
        }
        File.WriteAllLines(Path.Combine(AppContext.BaseDirectory, "belge_oku.log"), log);
        return sonuc;
    }

    static int EplanAl(string pdf, string? klasor, bool gorsel)
    {
        var tam = Path.GetFullPath(pdf);
        klasor = Path.GetFullPath(klasor ?? EplanAktarici.VarsayilanKlasor(tam));
        Directory.CreateDirectory(klasor);
        var log = new List<string>();
        int kod;
        try
        {
            var s = EplanAktarici.Aktar(tam, klasor, AnaForm.BosProje(), gorsel, new Progress<string>(log.Add));
            File.WriteAllText(Path.Combine(klasor, "proje.json"), J.Yaz(s.Proje), new System.Text.UTF8Encoding(false));
            log.AddRange(s.Rapor);
            kod = 0;
        }
        catch (Exception ex)
        {
            log.Add("HATA: " + ex);
            kod = 2;
        }
        File.WriteAllLines(Path.Combine(klasor, "eplan_aktarim.txt"), log);
        return kod;
    }

    static int KomutSatiriUret(string dosya)
    {
        var tam = Path.GetFullPath(dosya);
        var log = new List<string>();
        int kod;
        try
        {
            var proje = JsonNode.Parse(File.ReadAllText(tam))!.AsObject();
            var sonuc = Uretici.Uret(proje, tam, pdf: true, excel: true, new Progress<string>(log.Add)).GetAwaiter().GetResult();
            log.AddRange(sonuc.Mesajlar);
            foreach (var d in sonuc.PanoDosyalari) log.Add("Pano: " + d);
            kod = sonuc.Basarili ? 0 : 1;
        }
        catch (Exception ex)
        {
            log.Add("HATA: " + ex);
            kod = 2;
        }
        var cikti = Path.Combine(Path.GetDirectoryName(tam)!, "cikti");
        Directory.CreateDirectory(cikti);
        File.WriteAllLines(Path.Combine(cikti, "olusturma.log"), log);
        return kod;
    }
}
