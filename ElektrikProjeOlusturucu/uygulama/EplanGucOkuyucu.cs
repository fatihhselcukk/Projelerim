using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

/// <summary>
/// EPLAN PDF'inin güç devresi sayfaları: motorlar (koruma şalteri, kontaktör, sürücü, klemens, kablo, motor etiketi),
/// ana besleme (kaçak akım, ana şalter, sigortalı devreler ve yükleri), servo eksenleri (sürücü, motor, otomat) ve
/// sürücü bağlantı (CN1) sayfaları. Cihaz etiketi (-Q1, 22K1, DRV3, PSU1 …) ve altındaki yaslı bilgi bloğu
/// (marka, kod, değer) konumlarından okunur; tamamı tablolara okunan sayfa görsel olarak eklenmez.
/// </summary>
static partial class EplanAktarici
{
    sealed class Cihaz
    {
        public required Sayfa Sf { get; init; }
        public required K Et { get; init; }
        public required string Bmk { get; init; }   // PDF'teki etiket (DRV-3 → DRV3)
        public required string On { get; init; }    // Q, K, F, M, U, DRV, PSU …
        public List<K> Blok = new();
        public string Metin = "";
        public bool Kullanildi;
        public string Marka = "", Kod = "", Kategori = "", Deger = "", Kutup = "";
        public string MarkaKod => Kod.Length == 0 ? Marka : Marka.Length == 0 || Marka.Contains(Kod, StringComparison.OrdinalIgnoreCase) ? (Marka.Length == 0 ? Kod : Marka)
                                 : Kod.StartsWith(Marka, StringComparison.OrdinalIgnoreCase) ? Kod : Temizle(Marka + " " + Kod);
    }

    sealed class GucSonuc
    {
        public List<JsonObject> Motorlar = new();
        public List<(JsonObject M, int Sira, double X)> MotorYer = new();   // motorun okunduğu sayfa ve sütun (sigorta → motor eşleşmesi)
        public HashSet<string> ServoSayfasi = new(StringComparer.OrdinalIgnoreCase);   // servo güç sayfası olan DRV anahtarları
        public List<JsonObject> Devreler = new();
        public List<(string Anahtar, JsonObject Satir)> Servolar = new();
        public Cihaz? AnaSalter, KacakAkim;
        public List<string> BeslemeNot = new();
        public HashSet<int> Okunan = new();   // tamamı tablolara okunan sayfalar: görsel eklenmez
        public Dictionary<int, List<string>> Kismen = new();   // bir kısmı okunan sayfalar (okunmayan etiketler): görsel de eklenir
        public bool UcFaz;
        public bool BeslemeOkundu;   // güç sayfasında ana şalter, kaçak akım ya da sigorta bulundu
        public int Sinyal;
        public int GucSayfa;
    }

    // Cihaz etiketi: -F1, Q2, 22K1, -4Q1, M5, DRV-3, PSU1, EMI1, FAN1, P1 …
    static readonly Regex EtiketRe = new(@"^-?(\d{0,3})(DRV|PSU|PS|EMI|FAN|VFD|INV|SFTS|SFT|SST|SS|FC|[QKFMUTP])[-_]?(\d{1,3})$", RO);
    static readonly Regex YolVericiRe = new(@"SOFT|YOL VERICI|\b3RW|\bATS\d|\bSFTS?\d|\bSST?\d", RO);
    static readonly Regex KablosRe = new(@"^-?\d{0,3}W\d{1,3}$", RO);
    static readonly Regex KlemensEtRe = new(@"^-?\d{0,3}X[A-Z]?\d{1,3}$", RO);
    // cihaz uç / potansiyel adları: AC, VDC, +24, S0, L1, R-1, PE1 … (açıklama sayılmaz)
    static readonly Regex UcAdi = new(@"^(L\d?|N\d?|PE\d?|AC|DC|VAC|VDC|[+-]V|S?[+-]?\d{1,3}(V|VDC|VAC)?|[A-Z]{1,2}-?\d{1,2}[+-]?|[A-Z]{1,2}[+-])$", RO);
    static readonly Regex KesitRe =new(@"\d+\s*[xXG×]\s*\d+(?:[.,]\d+)?(?:\s*mm²?2?)?", RO);
    static readonly Regex CaprazHedef = new(@"^/?(\d+(?:\.[A-Za-z0-9]+)*)\.(\d):([A-F])$", RO);
    static readonly Regex ServoModelRe = new(@"^(ASDA?-?[A-Z]\d-?\d{4}-?[A-Z0-9]*|ASD-[A-Z0-9-]+|CSD\d[_-][0-9A-Z]+|SGD[V7][A-Z0-9-]+|MR-J\d[A-Z0-9-]*|6SL3210-[0-9A-Z-]+|LXM\d\d[A-Z0-9]+|MADH?T\d+[A-Z0-9]*|MBDH?T\d+[A-Z0-9]*|MCDH?T\d+[A-Z0-9]*|SD\d{3}[A-Z0-9-]*|DS\d-[A-Z0-9-]+|EL\d-[A-Z0-9-]+)$", RO);
    static readonly Regex ServoMotorRe = new(@"^(ECM[A-Z]?-[A-Z0-9]+|APM-[A-Z0-9]+|1F[KL]\d[0-9A-Z-]+|HG-[A-Z0-9]+|HF-[A-Z0-9]+|SGM[A-Z0-9-]+|MSM[A-Z0-9]+|MHM[A-Z0-9]+|BCH[A-Z0-9]+|MS\d-[A-Z0-9-]+)$", RO);
    static readonly (string Re, string Ad)[] EkMarkalar =
    {
        (@"\bRS ?AUTOMATION\b", "RS Automation"), (@"\bYASKAWA\b", "Yaskawa"), (@"\bMITSUBISHI\b", "Mitsubishi"), (@"\bPANASONIC\b", "Panasonic"),
        (@"\bLENZE\b", "Lenze"), (@"\bINOVANCE\b", "Inovance"), (@"\bKINCO\b", "Kinco"), (@"\bLEADSHINE\b", "Leadshine"), (@"\bTECO\b", "Teco"),
        (@"\bFUJI\b", "Fuji"), (@"\bLS\b", "LS"), (@"\bDANFOSS\b", "Danfoss"), (@"\bAERODEV\b", "Aerodev"), (@"\bGAMAK\b", "Gamak"), (@"\bOPAC\b", "Opaç"),
        (@"\bSCHNEIDER\b", "Schneider"), (@"\bSIEMENS\b", "Siemens"), (@"\bDELTA\b", "Delta"), (@"\bOMRON\b", "Omron"), (@"\bABB\b", "ABB"),
        (@"\bMEAN ?WELL\b", "Mean Well"), (@"\bEATON\b", "Eaton"), (@"\bLEGRAND\b", "Legrand")
    };
    static readonly Regex AnaSalterRe = new(@"\bOPAC\b|\bYKL\d|YUK AYIRICI|LOAD BREAK|MAIN SWITCH|ANA SALTER|\bPAKO\b|\b3L[DF]\d|\bVCF\d|\bKG\d\d", RO);
    static readonly Regex KorumaRe = new(@"THERM|TERMIK|MOTOR KORUMA|MOTOR PROTECT|\bGV2|\bGV3|\bLRD|\b3RV|\b3RU|\bMS1[16]|\bPKZ", RO);
    static readonly Regex SigortaRe = new(@"SIGORTA|CIRCUIT BREAKER|\b5S[LYQJ]\d|\bA9F|\bIC60|\bOTOMAT|\bMCB\b|\b[BCD] ?\d{1,2} ?A?\b", RO);

    // Etiket varyantları: ürün listesinde -F1 / F1 / 4Q1 / Q1 olarak geçebilir
    static JsonObject? ParcaBul(Dictionary<string, JsonObject> parca, string bmk)
    {
        var t = bmk.TrimStart('-');
        foreach (var v in new[] { bmk, "-" + t, t, Regex.Replace(t, @"^\d+", ""), "-" + Regex.Replace(t, @"^\d+", "") })
            if (v.Length > 0 && v != "-" && parca.TryGetValue(v, out var p)) return p;
        return null;
    }

    static string SayiTr(string s) => double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d)
        ? d.ToString("0.###", CultureInfo.InvariantCulture).Replace('.', ',') : s;

    static string Cumle(string t)
    {
        t = Temizle(t);
        if (t.Length == 0 || t != t.ToUpper(Tr)) return t;
        // sözcük sözcük: Türkçe harfli sözcük Türkçe küçültülür, diğerleri (PRIZ, SPINDLE) "prız", "spındle" olmasın
        var k = string.Join(" ", t.Split(' ').Select(w => w.ToLower(w.IndexOfAny("İŞĞÜÖÇ".ToCharArray()) >= 0 ? Tr : CultureInfo.InvariantCulture)));
        k = Regex.Replace(k, @"(?<![\p{L}\d])(\p{L})(?![\p{L}\d])", m => m.Value.ToUpper(Tr));   // tek harf (eksen adı) büyük kalır
        return char.ToUpper(k[0], Tr) + k[1..];
    }

    // Metinden parçaları çıkarır (boş parça atlanır; büyük / küçük harf ayrımsız)
    static string Cikar(string t, params string[] parcalar)
    {
        foreach (var p in parcalar.Where(x => x.Length > 0))
            t = Regex.Replace(t, Regex.Escape(p), " ", RegexOptions.IgnoreCase);
        return Temizle(t);
    }

    // Türkçe kısım: "GÜÇ KAYNAĞI (POWER SUPPLY)" → "GÜÇ KAYNAĞI"; "SOCKET (PRİZ)" → "PRİZ"
    static string Turkce(string t)
    {
        var i = t.IndexOf('(');
        if (i < 0) return Temizle(t);
        var dis = Temizle(t[..i]);
        var ic = Temizle(t[(i + 1)..].TrimEnd(')', ' '));
        static bool Tr(string s) => s.IndexOfAny("İŞĞÜÖÇışğüöç".ToCharArray()) >= 0;
        return dis.Length == 0 || ic.Length > 0 && Tr(ic) && !Tr(dis) ? ic : dis;
    }

    static List<List<K>> Obekle(IEnumerable<K> satir, double bosluk = 8)
    {
        var l = new List<List<K>>();
        foreach (var k in satir.OrderBy(k => k.X0))
            if (l.Count > 0 && k.X0 - l[^1][^1].X1 < bosluk) l[^1].Add(k); else l.Add(new List<K> { k });
        return l;
    }

    static List<K> Govde(Sayfa sf) => sf.Kel.Where(k => k.Y1 < sf.AntetY - 2 && k.Y0 > 26).ToList();

    // =====================================================================================================
    // Sayfadaki cihaz etiketleri ve bilgi blokları
    static List<Cihaz> Etiketler(Sayfa sf, Dictionary<string, JsonObject> parca)
    {
        var kel = Govde(sf);
        var l = new List<Cihaz>();
        var kullanilan = new HashSet<K>();
        foreach (var k in kel.OrderBy(k => k.Ym).ThenBy(k => k.X0))
        {
            if (kullanilan.Contains(k)) continue;
            var et = k;
            if (k.N == "DRV")
            {
                // "DRV 1" iki sözcük
                var n = kel.FirstOrDefault(x => Math.Abs(x.Ym - k.Ym) < 3 && x.X0 >= k.X1 - 1 && x.X0 - k.X1 < 10 && Regex.IsMatch(x.T, @"^-?\d{1,2}$"));
                if (n is null) continue;
                et = new K("DRV" + n.T.TrimStart('-'), k.X0, n.X1, Math.Min(k.Y0, n.Y0), Math.Max(k.Y1, n.Y1));
                kullanilan.Add(n);
            }
            var m = EtiketRe.Match(et.N);
            if (!m.Success) continue;
            var on = m.Groups[2].Value;
            if (m.Groups[1].Value.Length > 0 && on is "T" or "P" or "U") continue;           // 2T1 kutup etiketi
            if (on is "U" or "T" && kel.Any(x => x != k && Math.Abs(x.Ym - k.Ym) < 3 && Math.Abs(x.Xm - k.Xm) < 70
                                              && Regex.IsMatch(x.N, @"^-?[VW]\d$|^\d?[LT]\d$"))) continue;   // U1 V1 W1 motor uçları
            // "X150 P1": soket / port adı (sürücü resmindeki PROFINET portu), cihaz değil
            if (!et.T.StartsWith('-') && kel.Any(x => x != k && Math.Abs(x.Ym - k.Ym) < 3 && x.X1 <= k.X0 + 1 && k.X0 - x.X1 < 12
                                                   && Regex.IsMatch(x.N, @"^-?X\d{1,3}[A-Z]?$"))) continue;
            var bmk = on == "DRV" ? "DRV" + m.Groups[3].Value : et.T;
            l.Add(new Cihaz { Sf = sf, Et = et, Bmk = bmk, On = on });
        }
        var etSet = l.Select(c => c.Et).ToHashSet();
        bool EtiketMi(K k) => etSet.Contains(k) || EtiketRe.IsMatch(k.N) && !Regex.IsMatch(k.N, @"^\d+[TPU]\d");
        foreach (var c in l)
        {
            c.Blok = BlokOku(kel, c.Et, EtiketMi);
            c.Metin = Temizle(string.Join(" ", Satirlar(c.Blok, 2.5).Select(s => string.Join(" ", s.Select(k => k.T)))));
            Coz(c, parca);
        }
        return l;
    }

    // Etiketin altındaki bilgi bloğu: etiketle aynı sağ ya da sol kenara yaslı, aralıksız satırlar
    static List<K> BlokOku(List<K> kel, K et, Func<K, bool> etiketMi)
    {
        var aday = kel.Where(k => k != et && k.Ym > et.Ym + 2 && k.Y0 < et.Y1 + 90 && k.X1 > et.X0 - 220 && k.X0 < et.X1 + 220).ToList();
        var blok = new List<K>();
        double son = et.Y1;
        int hiza = 0;   // 1 sağa, 2 sola yaslı
        foreach (var sat in Satirlar(aday, 2.5))
        {
            double ust = sat.Min(k => k.Y0);
            if (ust - son > 11) break;
            List<K>? sec = null;
            foreach (var o in Obekle(sat))
            {
                bool sag = Math.Abs(o[^1].X1 - et.X1) <= 5, sol = Math.Abs(o[0].X0 - et.X0) <= 5;
                if (hiza == 1 ? sag : hiza == 2 ? sol : sag || sol)
                {
                    sec = o;
                    if (hiza == 0 && sag != sol) hiza = sag ? 1 : 2;
                    break;
                }
            }
            if (sec is null)
            {
                if (ust - son > 3) break;
                continue;
            }
            if (sec.Any(etiketMi)) break;
            blok.AddRange(sec);
            son = Math.Max(son, sec.Max(k => k.Y1));
        }
        return blok;
    }

    // Blok metninden marka, kod, kategori, değer (ürün listesindeki bilgiyle birlikte)
    static void Coz(Cihaz c, Dictionary<string, JsonObject> parca)
    {
        var pc = ParcaBul(parca, c.Bmk);
        // ürün listesinde aynı etiketle başka tür bir ürün varsa (ör. kontaktör -K1 ↔ listede PLC) alınmaz
        if (pc != null && c.On is "Q" or "K" or "F" or "M" or "U" or "SFTS" or "SFT" or "SS"
            && Kategori(pc) is "PLC" or "PLC modülü" or "operatör paneli" or "sensör" or "valf" or "buton" or "lamba" or "konnektör" or "kablo" or "klemens" or "ethernet switch")
            pc = null;
        string onekMarka = "";
        // EPLAN parça no öneki: SIE.5SL6110-7 → Siemens 5SL6110-7
        var metin = Regex.Replace(c.Metin, @"(?<![A-Za-z0-9])([A-Za-z]{2,5})\.([0-9A-Za-z][0-9A-Za-z\-_/.]+)", m =>
        {
            if (!Onekler.TryGetValue(m.Groups[1].Value, out var u)) return m.Value;
            onekMarka = u;
            return m.Groups[2].Value;
        });
        // yalnız çapraz referanslar ("/16.7:B") kod sayılmaz
        metin = Temizle(Regex.Replace(metin, @"(^|\s)/?\d+(\.[A-Za-z0-9]+)*:[A-F](?=\s|$)", " "));
        var ptip = pc is null ? "" : J.Oku(pc, "tip");
        var tam = Temizle(metin + (pc is null ? "" : " " + J.Oku(pc, "aciklama") + " " + ptip));
        var pmarka = pc is null ? "" : J.Oku(pc, "uretici");
        var u = KatalogAktarici.Siniflandir("", pmarka.Length > 0 ? pmarka : onekMarka, tam);
        c.Kategori = u?.Kategori ?? "";
        c.Kod = u?.Kod is { Length: > 0 } kk ? kk : KatalogAktarici.KodTahmin(metin);
        // blokta harf + rakamlı tek sözcük (LRD05, GV2ME07): genel kurallarda olmayan kod
        if (c.Kod.Length == 0)
            c.Kod = metin.Split(' ').FirstOrDefault(w => w.Length >= 4 && Regex.IsMatch(w, @"^[A-Za-z][A-Za-z0-9\-_/.]*\d[A-Za-z0-9\-_/.]*$") && Regex.IsMatch(w, @"[A-Za-z]{2}")
                                                         && !Regex.IsMatch(w, @"^\d|(?i)^(TYP|TIP)$|(?i)\d+(kw|w|a|v|hz|ma)$")) ?? "";
        if (c.Kod.Length == 0 && ptip.Length > 0) c.Kod = ptip;
        if (!Regex.IsMatch(c.Kod, @"[A-Za-z0-9]")) c.Kod = "";   // ürün listesinde tip "-"
        // servo sürücü kodu (CSD5_08BX1, ASD-B2-0421-B) genel kurallarda yoksa
        var sm = c.Blok.Select(k => k.N).FirstOrDefault(n => ServoModelRe.IsMatch(n));
        if (sm != null && !ServoModelRe.IsMatch(Katalog.Norm(c.Kod))) c.Kod = c.Blok.First(k => k.N == sm).T;
        c.Marka = u?.Marka is { Length: > 0 } um ? um : pmarka.Length > 0 ? pmarka : onekMarka.Length > 0 ? onekMarka : MarkaMetinden(tam);
        if (!Regex.IsMatch(c.Marka, @"\p{L}")) c.Marka = "";   // ürün listesinde üretici "-"
        if (c.Marka.Length == 0) c.Marka = KatalogAktarici.MarkaTahmin(c.Kod);
        // ürün listesinde üretici yanlış girilmiş (Üretici = OEZ, Tip = 3RV1021-1HA10, açıklama "SIEMENS …"):
        // kod kuralının ve açıklamanın gösterdiği marka birbirini tutuyorsa o alınır
        else if (c.Kod.Length > 0 && KatalogAktarici.MarkaTahmin(c.Kod) is { Length: > 0 } km && !km.Equals(c.Marka, StringComparison.OrdinalIgnoreCase)
                 && Regex.IsMatch(Katalog.Norm(tam), @"\b" + Regex.Escape(Katalog.Norm(km)) + @"\b"))
            c.Marka = km;
        c.Deger = u?.Deger ?? "";
        c.Kutup = u?.Kutup ?? "";
        // "5SQ21-C4" → C4
        var kar = Regex.Match(Katalog.Norm(c.Kod), @"-([BCD])(\d{1,2})$");
        if ((c.Kategori == "sigorta" || c.On == "F") && kar.Success && !Regex.IsMatch(c.Deger, @"^[BCD]\d")) c.Deger = kar.Groups[1].Value + kar.Groups[2].Value;
        if (c.Deger.Length == 0 && (c.Kategori == "sigorta" || c.On == "F" && SigortaRe.IsMatch(Katalog.Norm(tam))))
        {
            var a = Regex.Match(Katalog.Norm(tam), @"(?<![\d.,])([BCD])?\s?(\d{1,2})\s*A\b");
            if (a.Success) c.Deger = a.Groups[1].Success && a.Groups[1].Value.Length > 0 ? a.Groups[1].Value + a.Groups[2].Value : a.Groups[2].Value + " A";
        }
    }

    static string MarkaMetinden(string metin)
    {
        var n = Katalog.Norm(metin);
        foreach (var (re, ad) in EkMarkalar)
            if (Regex.IsMatch(n, re)) return ad;
        return "";
    }

    // Değerler: güç, akım, devir, gerilim; kalan sözcükler
    static (string Guc, string Akim, string Devir, string Gerilim, string Kalan) Degerler(string t)
    {
        string guc = "", akim = "", devir = "", ger = "";
        var g = Regex.Match(t, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*(kW|KW|Kw|kw|W)\b");
        if (g.Success) { guc = SayiTr(g.Groups[1].Value) + (g.Groups[2].Value.Equals("W", StringComparison.Ordinal) ? " W" : " kW"); t = t.Remove(g.Index, g.Length); }
        var d = Regex.Match(t, @"(?<![\d.,])(\d{3,4})\s*(rpm|RPM|d/d|d/dk|dev/dk|min-1|1/min)", RegexOptions.IgnoreCase);
        if (d.Success) { devir = d.Groups[1].Value + " d/d"; t = t.Remove(d.Index, d.Length); }
        var a = Regex.Match(t, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*A\b");
        if (a.Success) { akim = SayiTr(a.Groups[1].Value) + " A"; t = t.Remove(a.Index, a.Length); }
        var v = Regex.Match(t, @"(?<![\d.,])(\d{2,3}(?:/\d{2,3})?)\s*V(AC)?\b", RegexOptions.IgnoreCase);
        var hz = Regex.Match(t, @"(?<![\d.,])(\d{2})\s*Hz\b", RegexOptions.IgnoreCase);
        if (v.Success) ger = v.Groups[1].Value + " V" + (hz.Success ? " " + hz.Groups[1].Value + " Hz" : "");
        t = Regex.Replace(t, @"(?<![\d.,])\d{2,3}(?:/\d{2,3})?\s*V(AC)?\b|(?<![\d.,])\d{2}\s*Hz\b", " ", RegexOptions.IgnoreCase);
        return (guc, akim, devir, ger, Temizle(t));
    }

    static string Ayar(Cihaz c)
    {
        if (c.Kategori == "motor koruma" && c.Deger.Contains('…')) return c.Deger;
        var m = Regex.Match(c.Metin, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*A?\s*(?:-|–|…|\.{2,3})\s*(\d+(?:[.,]\d+)?)\s*A\b");
        if (m.Success) return SayiTr(m.Groups[1].Value) + "…" + SayiTr(m.Groups[2].Value) + " A";
        return c.Kategori == "motor koruma" ? c.Deger : "";
    }

    // =====================================================================================================
    static string GucTuru(Sayfa s, List<Cihaz> cl)
    {
        var b = Katalog.Norm(s.Baslik);
        bool servo = Regex.IsMatch(b, @"SERVO|\bDRV|SURUCU|DRIVER");
        if (servo && Regex.IsMatch(b, @"BAGLANTI|CONNECTION")) return "servoBag";
        if (Regex.IsMatch(b, @"\bHMI\b|CPU BESLEME|DI ?/ ?DO|24 ?V|PANO|PANEL VIEW|EMNIYET|SAFETY|ACIL|EMG|HARDWARE|DONANIM")) return "";
        bool guc = Regex.IsMatch(b, @"\bGUC\b|POWER|MOTOR|BESLEME|SUPPLY");
        if (!guc) return "";
        // başlığında "servo" geçmeyen eksen sayfası (ör. "A EKSENI GÜÇ DEVRESİ"): sürücü bloğu varsa servo sayfasıdır.
        // Ana besleme sayfasında yük olarak yazılan "DRV1" (bloksuz; ürün listesinde servo olsa da) sayfayı servo yapmaz:
        // kanıt sayfadaki bilgi bloğunun kendisinden gelmelidir.
        if (servo || cl.Any(ServoBlogu)) return "servo";
        return "guc";
    }

    static bool ServoBlogu(Cihaz c)
    {
        if (c.Blok.Count == 0) return false;
        if (c.Blok.Any(k => ServoModelRe.IsMatch(k.N)) || Regex.IsMatch(Katalog.Norm(c.Metin), @"SERVO ?(DRIVER|SURUCU)")) return true;
        return KatalogAktarici.Siniflandir("", MarkaMetinden(c.Metin), c.Metin)?.Kategori == "servo sürücü";
    }

    /// <summary>Güç devresi sayfalarını okur. <paramref name="gc"/> ve <paramref name="sayfalar"/> CN1 PLC adreslerini bulmak içindir.</summary>
    static GucSonuc GucOku(List<Sayfa> sayfalar, Dictionary<string, JsonObject> parca, List<GcSayfa> gc)
    {
        var g = new GucSonuc();
        var liste = new Dictionary<int, List<Cihaz>>();
        var tur = new Dictionary<int, string>();
        foreach (var sf in sayfalar.Where(x => x.Tur == "gorsel"))
        {
            var t0 = GucTuru(sf, new List<Cihaz>());
            var b = Katalog.Norm(sf.Baslik);
            if (t0.Length == 0 && !Regex.IsMatch(b, @"EKSEN|AXIS")) continue;
            var cl = Etiketler(sf, parca);
            var t = GucTuru(sf, cl);
            if (t.Length == 0) continue;
            liste[sf.Sira] = cl;
            tur[sf.Sira] = t;
        }
        g.GucSayfa = tur.Count;
        var noSayfa = sayfalar.Where(x => x.No.Length > 0).GroupBy(x => x.No, StringComparer.OrdinalIgnoreCase).ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

        // 1) servo güç sayfaları
        foreach (var (sira, t) in tur.Where(x => x.Value == "servo"))
            ServoOku(sayfalar.First(x => x.Sira == sira), liste[sira], g);
        // 2) motorlar
        foreach (var (sira, t) in tur.Where(x => x.Value == "guc"))
            MotorOku(sayfalar.First(x => x.Sira == sira), liste[sira], g);
        // 3) ana besleme: kaçak akım, ana şalter, sigortalı devreler
        BeslemeOku(tur.Where(x => x.Value == "guc").Select(x => sayfalar.First(s => s.Sira == x.Key)).ToList(), liste, noSayfa, parca, g);
        // 4) sürücü bağlantı (CN1) sayfaları
        foreach (var (sira, t) in tur.Where(x => x.Value == "servoBag"))
            ServoBagOku(sayfalar.First(x => x.Sira == sira), liste[sira], g, noSayfa, gc);

        // 5) motor BMK'sı PDF'te yoksa sıradaki -M
        int mNo = g.Motorlar.Select(m => Regex.Match(J.Oku(m, "bmk"), @"M(\d+)$")).Where(x => x.Success).Select(x => int.Parse(x.Groups[1].Value)).DefaultIfEmpty(0).Max();
        foreach (var m in g.Motorlar.Where(m => J.Oku(m, "bmk").Length == 0))
        {
            m["bmk"] = "-M" + ++mNo;
            m["not"] = Temizle(J.Oku(m, "not") + " · BMK PDF'te yok, verildi").TrimStart('·', ' ');
        }

        // 6) sayfalar: tamamı okunan → görsel eklenmez; bağlantı (CN1) sayfaları kablo / soket ayrıntısı taşıdığı için görsel kalır
        // Tanınmayan "-ABC1" biçimli etiket (ör. bilinmeyen cihaz türü) varsa sayfa tam okunmuş sayılmaz.
        foreach (var (sira, t) in tur)
        {
            var cl = liste[sira];
            int ok = cl.Count(c => c.Kullanildi);
            if (ok == 0) continue;
            var sf = sayfalar.First(x => x.Sira == sira);
            var okunmayan = cl.Where(c => !c.Kullanildi).Select(c => c.Bmk)
                .Concat(Govde(sf).Where(k => Regex.IsMatch(k.N, @"^-\d{0,3}[A-Z]{1,5}\d{1,3}$") && !KlemensEtRe.IsMatch(k.N) && !KablosRe.IsMatch(k.N)
                                             && !cl.Any(c => Math.Abs(c.Et.X0 - k.X0) < 1.5 && Math.Abs(c.Et.Ym - k.Ym) < 3)).Select(k => k.T))
                .Distinct().ToList();
            if (t != "servoBag" && okunmayan.Count == 0) g.Okunan.Add(sira); else g.Kismen[sira] = okunmayan;
        }
        return g;
    }

    // =====================================================================================================
    // Motor sütunları: "M" + "3~" sembolü; üstünde aynı sütunda koruma (Q), kontaktör (K), sürücü (U), klemens ve kablo
    static void MotorOku(Sayfa sf, List<Cihaz> cl, GucSonuc g)
    {
        var kel = Govde(sf);
        if (kel.Any(k => k.N == "L3")) g.UcFaz = true;
        K? Fazi(K s) => kel.FirstOrDefault(n => n.T.EndsWith('~') && n.Y0 >= s.Y0 - 1 && n.Y0 - s.Y1 < 16 && Math.Abs(n.Xm - s.Xm) < 14);
        var sembol = kel.Where(k => k.T == "M" && Fazi(k) != null).OrderBy(k => k.X0).ToList();
        var kolon = new List<(K S, double L, double R, bool Tek)>();
        foreach (var s in sembol)
        {
            var uvw = kel.Where(k => k.T is "U" or "V" or "W" or "U1" or "V1" or "W1" && k.Y1 <= s.Y0 + 2 && s.Y0 - k.Y1 < 50 && Math.Abs(k.Xm - s.Xm) < 60).ToList();
            bool tek = Fazi(s)!.T.StartsWith('1');
            kolon.Add((s, uvw.Count >= 2 ? uvw.Min(k => k.X0) : s.X0 - 30, uvw.Count >= 2 ? uvw.Max(k => k.X1) : s.X1 + 30, tek));
        }
        if (kolon.Count == 0) return;

        // etiketler en yakın sağdaki sütuna (etiket sütunun solunda yazılır)
        var atanan = kolon.Select(_ => new List<Cihaz>()).ToList();
        foreach (var c in cl.Where(c => !c.Kullanildi && c.On is "Q" or "K" or "F" or "U" or "FC" or "VFD" or "INV" or "SFTS" or "SFT" or "SST" or "SS"))
        {
            int en = -1;
            double enD = 999;
            for (int i = 0; i < kolon.Count; i++)
            {
                if (c.Et.Y1 > kolon[i].S.Y0) continue;
                double d = kolon[i].L - c.Et.X1;
                if (d < -8 || d > 95 || d >= enD) continue;
                enD = d;
                en = i;
            }
            if (en >= 0) atanan[en].Add(c);
        }

        for (int i = 0; i < kolon.Count; i++)
        {
            var (s, L, R, tek) = kolon[i];
            var cs = atanan[i];
            var q = cs.Where(c => c.On == "Q" && c.Kategori is not ("kontaktör" or "ana şalter")).OrderBy(c => c.Et.Y0).FirstOrDefault()
                    ?? cs.Where(c => c.On == "F").OrderBy(c => c.Et.Y0).FirstOrDefault();
            var ks = cs.Where(c => c.On == "K" || c.On == "Q" && c.Kategori == "kontaktör").OrderBy(c => c.Et.Y0).ToList();
            var u = cs.FirstOrDefault(c => c.On is "U" or "FC" or "VFD" or "INV" or "SFTS" or "SFT" or "SST" or "SS" || c.Kategori is "invertör" or "servo sürücü");
            if (u != null && u.Kod.Length == 0)
            {
                // sürücü / yol verici kodu etiket bloğunda değilse sütundaki sembolün yanında yazar (Siemens / 3RW3018-1BB14)
                var bolge = kel.Where(k => k.Y0 > u.Et.Y0 - 10 && k.Y1 < s.Y0 && k.Xm >= L - 80 && k.Xm <= R + 20).ToList();
                var kod = bolge.Select(k => KatalogAktarici.KodTahmin(k.T)).FirstOrDefault(x => x.Length >= 5 && x.Any(char.IsDigit) && x.Any(char.IsLetter));
                if (kod != null)
                {
                    u.Kod = bolge.First(k => KatalogAktarici.KodTahmin(k.T) == kod).T;
                    if (u.Marka.Length == 0) u.Marka = KatalogAktarici.MarkaTahmin(kod) is { Length: > 0 } mk ? mk : MarkaMetinden(string.Join(" ", bolge.Select(k => k.T)));
                }
            }
            var mEt = cl.Where(c => c.On == "M" && !c.Kullanildi && c.Et.X1 <= s.X0 + 4 && s.X0 - c.Et.X1 < 70 && Math.Abs(c.Et.Ym - s.Ym) < 22)
                        .OrderBy(c => s.X0 - c.Et.X1).FirstOrDefault();
            if (q is null && ks.Count == 0 && u is null && mEt is null) continue;

            // motor yazıları: etiketin altındaki blok ya da sembolün solunda sağa yaslı satırlar
            List<K> yazi;
            if (mEt != null) yazi = mEt.Blok;
            else
            {
                var aday = kel.Where(k => k.X1 <= s.X0 - 3 && k.X1 >= s.X0 - 75 && k.Y0 >= s.Y0 - 22 && k.Y0 < s.Y1 + 75 && k.T != "PE" && !EtiketRe.IsMatch(k.N)).ToList();
                var capa = aday.OrderBy(k => Math.Abs(k.Ym - s.Ym) + (s.X0 - k.X1) * 0.2).FirstOrDefault();
                yazi = new List<K>();
                if (capa != null)
                {
                    double son = capa.Y0 - 1;
                    foreach (var sat in Satirlar(aday.Where(k => k.Y0 >= capa.Y0 - 1), 2.5))
                    {
                        var ob = Obekle(sat).FirstOrDefault(x => Math.Abs(x[^1].X1 - capa.X1) <= 6);
                        if (ob is null || ob[0].Y0 - son > 12) break;
                        yazi.AddRange(ob);
                        son = ob.Max(k => k.Y1);
                    }
                }
            }
            string ad = "", tip = "", guc = "", akim = "", devir = "", ger = "";
            foreach (var sat in Satirlar(yazi, 2.5))
            {
                var (gu, ak, dv, ge, kalan) = Degerler(string.Join(" ", sat.Select(k => k.T)));
                if (gu.Length > 0 && guc.Length == 0) guc = gu;
                if (ak.Length > 0 && akim.Length == 0) akim = ak;
                if (dv.Length > 0 && devir.Length == 0) devir = dv;
                if (ge.Length > 0 && ger.Length == 0) ger = ge;
                if (kalan.Length == 0 || gu.Length + ak.Length + dv.Length + ge.Length > 0 && kalan.Length <= 3) continue;
                if (ad.Length == 0) ad = kalan;
                else if (kalan.StartsWith('(') && !ad.Contains('(')) ad += " " + kalan;
                // "BANT" + "MOTORU" + "(BAND)": rakamsız ikinci satır adın devamıdır, tip değil
                else if (tip.Length == 0 && !ad.Contains('(') && !kalan.Any(char.IsDigit) && Regex.IsMatch(Katalog.Norm(kalan), @"^[A-Z ]+$")
                         && MarkaMetinden(kalan).Length == 0 && KatalogAktarici.MarkaTahmin("", kalan).Length == 0) ad += " " + kalan;
                else if (tip.Length == 0) tip = kalan;
            }
            if (ad.Length == 0 && mEt is null && q is null && ks.Count == 0 && u is null) continue;

            // klemens: -X etiketli satırda sütuna düşen uçlar (etiket şeridin başında, başka sütunun solunda olabilir)
            double ust0 = q?.Et.Ym ?? ks.FirstOrDefault()?.Et.Ym ?? u?.Et.Ym ?? 0;
            K? klEt = null;
            string klemens = "";
            foreach (var et in kel.Where(k => KlemensEtRe.IsMatch(k.N) && k.Ym > ust0 && k.Y1 < s.Y0 && k.X1 <= L + 6).OrderByDescending(k => k.Y0))
            {
                var satir = kel.Where(k => Math.Abs(k.Ym - et.Ym) < 4 && k.X0 > et.X1).ToList();
                // aynı satırda bu etiketle sütun arasında başka klemens etiketi varsa o şerit
                if (satir.Any(k => KlemensEtRe.IsMatch(k.N) && k.X1 <= L + 6)) continue;
                var uc = satir.Where(k => k.Xm >= L - 10 && (Regex.IsMatch(k.T, @"^\d{1,3}$") && k.Xm <= R + 10 || k.T is "PE" or "N" && k.Xm <= R + 60))
                              .OrderBy(k => k.X0).Select(k => k.T).ToList();
                if (!uc.Any(x => char.IsDigit(x[0]))) continue;
                klEt = et;
                klemens = et.T + ":" + string.Join(",", uc);
                break;
            }
            var wEt = kel.Where(k => KablosRe.IsMatch(k.N) && k.X0 >= L - 80 && k.X0 <= R + 140 && k.Y0 < s.Y1 + 30 && k.Y0 > (klEt?.Y0 ?? q?.Et.Y0 ?? 0) - 5)
                         .OrderBy(k => Math.Abs(k.Ym - s.Ym)).FirstOrDefault();
            string kabloTip = "";
            if (wEt != null)
            {
                var bl = string.Join(" ", BlokOku(kel, wEt, x => EtiketRe.IsMatch(x.N)).Select(k => k.T));
                var km = KesitRe.Match(bl);
                if (km.Success) kabloTip = Regex.Replace(km.Value, @"\s+", " ");
            }
            double telSinir = klEt?.Y0 ?? wEt?.Y0 ?? s.Y0;
            double telUst = q?.Et.Y0 ?? ks.FirstOrDefault()?.Et.Y0 ?? u?.Et.Y0 ?? 0;
            var telSat = Satirlar(kel.Where(k => k.Xm >= L - 8 && k.Xm <= R + 8 && k.Y1 < telSinir - 1 && k.Y0 > telUst && Regex.IsMatch(k.T, @"^\d{1,4}$")), 3)
                .Where(r => r.Count >= (tek ? 1 : 2) && !(r.Count <= 3 && r.All(k => k.T.Length == 1 && k.T[0] <= '6')))
                .Select(r => string.Join(",", r.Select(k => k.T))).Distinct().ToList();

            string tur = u != null ? (YolVericiRe.IsMatch(Katalog.Norm(u.Bmk + " " + u.Metin + " " + u.Kod)) ? "yolVerici" : "surucu")
                       : ks.Count >= 2 ? "ileriGeri" : ks.Count == 1 ? "kontaktor" : "direkt";
            var o = new JsonObject
            {
                ["bmk"] = mEt?.Bmk ?? "", ["ad"] = ad, ["tur"] = tur, ["faz"] = tek ? "L1" : "3",
                ["qBmk"] = q?.Bmk ?? "", ["qTip"] = q?.MarkaKod ?? "", ["qAyar"] = q is null ? "" : Ayar(q),
                ["kBmk"] = ks.ElementAtOrDefault(0)?.Bmk ?? "", ["kTip"] = ks.ElementAtOrDefault(0)?.MarkaKod ?? "", ["k2Bmk"] = ks.ElementAtOrDefault(1)?.Bmk ?? "",
                ["uBmk"] = u?.Bmk ?? "", ["uTip"] = u?.MarkaKod ?? "", ["uKontrol"] = u is null ? "" : Cikar(u.Metin, u.Kod, u.Marka).Trim(',', ' '),
                ["klemens"] = klemens, ["kablo"] = wEt?.T ?? "", ["kabloTip"] = kabloTip,
                ["guc"] = guc, ["akim"] = akim, ["devir"] = devir, ["gerilim"] = ger, ["tip"] = tip,
                ["tel1"] = telSat.ElementAtOrDefault(0) ?? "", ["tel2"] = telSat.Count > 1 ? telSat[^1] : "",
                ["not"] = "EPLAN s. " + (sf.No.Length > 0 ? sf.No : sf.Sira.ToString())
            };
            if (!tek) g.UcFaz = true;
            foreach (var c in new[] { q, u, mEt }.Concat(ks)) if (c != null) c.Kullanildi = true;
            g.Motorlar.Add(o);
            g.MotorYer.Add((o, sf.Sira, s.Xm));
        }
    }

    // =====================================================================================================
    // Ana besleme: kaçak akım, ana şalter, EMI filtre ve sigortalı devreler (yükleriyle)
    static void BeslemeOku(List<Sayfa> sayfalar, Dictionary<int, List<Cihaz>> liste, Dictionary<string, Sayfa> noSayfa, Dictionary<string, JsonObject> parca, GucSonuc g)
    {
        var sigortalar = new List<(Cihaz F, double Cx)>();
        foreach (var sf in sayfalar)
        {
            var kel = Govde(sf);
            if (kel.Any(k => k.N == "L3")) g.UcFaz = true;
            foreach (var c in liste[sf.Sira].Where(c => !c.Kullanildi))
            {
                var n = Katalog.Norm(c.Metin);
                if (c.Kategori == "kaçak akım" || Regex.IsMatch(n, @"KACAK AKIM|RESIDUAL|\bRCCB|\bRCD\b|\bTYP ?AC\b|\b30 ?MA\b"))
                {
                    if (g.KacakAkim is null) { g.KacakAkim = c; c.Kullanildi = true; }
                }
                else if (c.On is "Q" or "S" && (c.Kategori == "ana şalter" || AnaSalterRe.IsMatch(n)))
                {
                    if (g.AnaSalter is null) { g.AnaSalter = c; c.Kullanildi = true; }
                }
                else if (c.On == "EMI" || c.Kategori == "EMI filtre")
                {
                    g.BeslemeNot.Add($"EMI filtre {c.Bmk}: {Temizle(c.MarkaKod + " " + Degerler(c.Metin).Gerilim)}");
                    c.Kullanildi = true;
                }
                else if ((c.On is "F" or "Q" && (c.Kategori == "sigorta" || SigortaRe.IsMatch(n))
                          || c.On == "F" && Regex.IsMatch(n, @"(?<![\d.,])\d{1,3} ?A\b")) && !KorumaRe.IsMatch(n))   // "F6 · Z EKSEN SÜRÜCÜ · 6A"
                {
                    if (c.Deger.Length == 0 && Regex.Match(n, @"(?<![\d.,])(\d{1,3}) ?A\b") is { Success: true } am) c.Deger = am.Groups[1].Value + " A";
                    // sigorta kutbu: etiketin yanındaki 1 / 2 uç numarası; yoksa etiketin ortası
                    var uc = kel.Where(k => k.T is "1" or "2" or "3" or "4" or "5" or "6" && Math.Abs(k.Xm - c.Et.Xm) < 60 && k.Y0 > c.Et.Y0 - 25 && k.Y0 < c.Et.Y1 + 25)
                                .OrderBy(k => Math.Abs(k.Xm - c.Et.Xm) + Math.Abs(k.Ym - c.Et.Ym)).FirstOrDefault();
                    sigortalar.Add((c, uc?.Xm ?? c.Et.Xm));
                }
            }
        }
        // aynı sayfada aynı sigorta etiketi birkaç yerde (sağdaki "F1 N1" potansiyel / besleme yazısı): bilgi bloğu olan asıl sigortadır
        var cift = sigortalar.GroupBy(x => (x.F.Sf.Sira, Katalog.Norm(x.F.Bmk).TrimStart('-'))).Where(gr => gr.Count() > 1)
                             .SelectMany(gr => gr.OrderByDescending(x => x.F.Blok.Count).Skip(1)).ToList();
        foreach (var x in cift) { sigortalar.Remove(x); x.F.Kullanildi = true; }
        g.BeslemeOkundu = sigortalar.Count > 0 || g.AnaSalter != null || g.KacakAkim != null;
        foreach (var (f, cx) in sigortalar)
        {
            var komsu = sigortalar.Where(x => x.F != f && x.F.Sf == f.Sf && Math.Abs(x.F.Et.Ym - f.Et.Ym) < 150).Select(x => Math.Abs(x.Cx - cx)).DefaultIfEmpty(200).Min();
            double w = Math.Min(70, komsu / 2);
            var kel = Govde(f.Sf);
            double alt = f.Blok.Count > 0 ? f.Blok.Max(k => k.Y1) : f.Et.Y1;
            var bant = kel.Where(k => k.Y0 > alt + 2 && k.Xm >= cx - w && k.Xm <= cx + w).OrderBy(k => k.Ym).ThenBy(k => k.X0).ToList();
            // tel: sigorta altındaki ilk sayı satırı (uç numaraları hariç); 3 kutupta satırdaki üç sayı
            var tel1 = bant.FirstOrDefault(k => Regex.IsMatch(k.T, @"^\d{1,4}$") && k.Y0 > f.Et.Y1 + 25 && Math.Abs(k.Xm - cx) < 16);
            var tel = tel1 is null ? "" : string.Join(",", bant.Where(k => Math.Abs(k.Ym - tel1.Ym) < 3 && Regex.IsMatch(k.T, @"^\d{1,4}$") && k.X0 >= tel1.X0 - 2).OrderBy(k => k.X0).Take(f.Kutup.StartsWith('3') ? 3 : 1).Select(k => k.T));
            // yük: sütundaki ilk etiket; yoksa potansiyelin çapraz referansındaki sayfada uygun cihaz
            var tum = liste[f.Sf.Sira];
            Cihaz? yuk = null;
            string yukBmk = "";
            var yEt = bant.FirstOrDefault(k => (EtiketRe.IsMatch(k.N) || k.N == "DRV") && k.Y0 > f.Et.Y1 + 4);
            // açıklama: sütundaki serbest yazı; cihaz etiketleri ve bilgi blokları (komşu güç kaynağının yazısı gibi) hariç
            var bloklar = tum.SelectMany(c => c.Blok).ToHashSet();
            var metin = Temizle(string.Join(" ", Satirlar(bant.Where(k => !bloklar.Contains(k) && !EtiketRe.IsMatch(k.N) && k.N != "DRV" && !tum.Any(c => c.Et.X0 <= k.X0 + 1 && c.Et.X1 >= k.X1 - 1 && Math.Abs(c.Et.Ym - k.Ym) < 3)
                                                                         && !Regex.IsMatch(k.T, @"^\d{1,4}$|^/$|^PE$|^N$") && !CaprazHedef.IsMatch(k.T) && !k.T.Contains('_')
                                                                         && !KlemensEtRe.IsMatch(k.N) && !KablosRe.IsMatch(k.N) && !UcAdi.IsMatch(k.N)
                                                                         && !Regex.IsMatch(k.N, @"^(INPUT|OUTPUT|IN|OUT|M)$|^(?=[A-Z0-9-]*\d)(?=[A-Z0-9-]*[A-Z])[A-Z0-9]+-[A-Z0-9-]{3,}$"
                                                                                                + @"|^-[A-Z]|^[^A-Z0-9]*$|^\d+([.,]\d+)?[A-Z]{1,2}\d*\.?$|^\d~$|'")), 3)
                                                     .Select(s => string.Join(" ", s.Select(k => k.T)))));
            if (SigortaAdiMi(metin)) metin = "";
            // sigortanın altında yazı yoksa yükün adı sigortanın kendi bloğunda olabilir ("F6 · Z EKSEN SÜRÜCÜ · 6A").
            // O durumda yük potansiyelin çapraz referansındaki sayfadadır; sütunun altındaki etiket (ör. ortak fan hattı) alınmaz.
            var cref = bant.Select(k => CaprazHedef.Match(k.T)).FirstOrDefault(m => m.Success);
            if (metin.Length == 0 && BlokAciklama(f) is { Length: > 0 } fb)
            {
                metin = fb;
                if (cref != null) yEt = null;
            }
            if (yEt != null)
            {
                yuk = tum.FirstOrDefault(c => Math.Abs(c.Et.X0 - yEt.X0) < 1.5 && Math.Abs(c.Et.Ym - yEt.Ym) < 3);
                yukBmk = yuk?.Bmk ?? yEt.T;
            }
            string YukTuru()
            {
                var n = Katalog.Norm(metin + " " + (yuk?.Metin ?? "") + " " + yukBmk);
                // "SERVO SÜRÜCÜ FANLARI": servo değil fan hattı
                return Regex.IsMatch(Katalog.Norm(metin), @"\bFAN") ? "fan"
                     : Regex.IsMatch(n, @"\bDRV|SERVO|EKSEN|AXIS") || yuk?.On == "DRV" || yuk?.Kategori == "servo sürücü" ? "servo"
                     : Regex.IsMatch(n, @"GUC KAYNA|POWER SUPPLY|\bPSU?\d|\bS8VK|\bDRP-|\b(SDR|NDR|EDR|HDR|DRL)-") || yuk?.Kategori == "güç kaynağı" || yuk?.On is "PSU" or "PS" ? "guc"
                     : Regex.IsMatch(n, @"\bPRIZ|SOCKET|\bP\d+\b") || yuk?.Kategori == "priz" ? "prizIc"
                     : Regex.IsMatch(n, @"\bFAN") || yuk?.Kategori == "fan" ? "fan"
                     : Regex.IsMatch(n, @"\bMOTOR|^-?M\d") ? "motor"
                     : "diger";
            }
            string tur = YukTuru();
            // Potansiyelin çapraz referansı bir motor sayfasına gidiyorsa (ör. "DRV1" yazan yumuşak yol verici beslemesi)
            // sigorta o motorun korumasıdır: motor satırına yazılır, ayrı devre açılmaz.
            if (cref != null && tur is "servo" or "motor" or "diger" && noSayfa.TryGetValue(cref.Groups[1].Value, out var hedef))
            {
                double hx = 26 + (int.Parse(cref.Groups[2].Value) - 0.5) * 141.7;
                var mot = g.MotorYer.Where(x => x.Sira == hedef.Sira && J.Oku(x.M, "qBmk").Length == 0).OrderBy(x => Math.Abs(x.X - hx)).Select(x => x.M).FirstOrDefault();
                if (mot != null)
                {
                    mot["qBmk"] = f.Bmk;
                    mot["qTip"] = f.MarkaKod;
                    mot["qAyar"] = f.Deger;
                    Doldur(mot, "tel1", tel);
                    if (J.Oku(mot, "ad").Length == 0 && Turkce(metin).Length > 0) mot["ad"] = Cumle(Turkce(metin));
                    f.Kullanildi = true;
                    if (yuk != null) yuk.Kullanildi = true;
                    continue;
                }
            }
            if (yuk is null)
            {
                // F6_L → 3.b.2:A: hedef sayfada sütundaki uygun cihaz
                var ref_ = cref;
                if (ref_ != null && noSayfa.TryGetValue(ref_.Groups[1].Value, out var hs))
                {
                    if (!liste.TryGetValue(hs.Sira, out var hl)) liste[hs.Sira] = hl = Etiketler(hs, parca);
                    double x0 = 26 + (int.Parse(ref_.Groups[2].Value) - 1) * 141.7, x1 = x0 + 141.7;
                    bool Uygun(Cihaz c) => tur switch
                    {
                        "guc" => c.Kategori == "güç kaynağı" || c.On is "PSU" or "PS" or "T",
                        "prizIc" => c.Kategori == "priz" || c.On == "P",
                        "fan" => c.Kategori == "fan" || c.On == "FAN",
                        "servo" => c.On == "DRV" || c.Kategori == "servo sürücü",
                        "motor" => c.On == "M",
                        _ => c.On is not ("Q" or "K" or "F")
                    };
                    // servo sürücü kendi sayfasında okunmuş (kullanılmış) olur; otomatı yine ona yazılır
                    yuk = hl.Where(c => (tur is "diger" or "servo" || !c.Kullanildi) && Uygun(c)).OrderBy(c => c.Et.Xm >= x0 - 40 && c.Et.Xm <= x1 + 40 ? 0 : 1).ThenBy(c => Math.Abs(c.Et.Xm - (x0 + x1) / 2)).FirstOrDefault();
                    if (yuk != null)
                    {
                        yukBmk = yuk.Bmk;
                        if (tur == "diger") tur = YukTuru();   // bulunan cihaz servo sürücü / güç kaynağı olabilir
                    }
                }
            }
            f.Kullanildi = true;
            if (yuk != null) yuk.Kullanildi = true;
            string kutup = f.Kutup.StartsWith('3') ? "3" : "1";
            // servo otomatı: sürücü etiketi ya da eksen adı olmalı; ikisi de yoksa (yazı komşu sütundan gelmiş olabilir) devre olarak yazılır
            if (tur == "servo" && (yuk?.On == "DRV" || yukBmk.Length > 0 || EksenAdi(Turkce(metin), "").Length > 0))
            {
                var anahtar = yuk?.On == "DRV" ? yuk.Bmk : Regex.Match(Katalog.Norm(yukBmk), @"DRV[-_ ]?\d+").Value.Replace("-", "").Replace("_", "").Replace(" ", "");
                if (anahtar.Length == 0) anahtar = yukBmk;
                // sürücü etiketi yok ("X EKSEN SÜRÜCÜ"): aynı eksenin satırı, yoksa o eksene yeni satır (eksenler birbirine karışmaz;
                // eksenin ikinci sigortası, ör. 2 A kontrol beslemesi, aynı satıra gider)
                if (anahtar.Length == 0 && EksenAdi(Turkce(metin), "") is { Length: > 0 } ex0)
                    anahtar = g.Servolar.FirstOrDefault(x => string.Equals(J.Oku(x.Satir, "eksen"), ex0, StringComparison.OrdinalIgnoreCase)).Anahtar ?? "EKSEN:" + ex0;
                var sv = ServoSatir(g, anahtar, yukBmk);
                Doldur(sv, "sigortaBmk", f.Bmk);
                Doldur(sv, "sigortaDeger", f.Deger);
                Doldur(sv, "sigortaTip", f.MarkaKod);
                Doldur(sv, "tel", tel);
                Doldur(sv, "besleme", kutup);
                var ex = EksenAdi(Turkce(metin), "");
                Doldur(sv, "eksen", ex);
                continue;
            }
            if (tur == "servo") tur = "diger";   // şablonda devre yükü olarak servo yok
            string satir1 = Cumle(Turkce(metin));
            if (satir1.Length == 0 && yuk != null) satir1 = Cumle(Turkce(Cikar(yuk.Metin, yuk.Kod, yuk.Marka)));
            if (satir1.Length == 0) satir1 = tur switch { "guc" => "Güç kaynağı", "prizIc" => "Priz", "fan" => "Fan", "motor" => "Motor", _ => "" };
            g.Devreler.Add(new JsonObject
            {
                ["sigorta"] = f.Bmk, ["deger"] = f.Deger, ["kutup"] = kutup, ["faz"] = "", ["tip"] = f.MarkaKod,
                ["yuk"] = tur, ["yukBmk"] = yukBmk, ["yukSatir1"] = satir1,
                ["yukSatir2"] = yuk is null ? "" : Temizle(yuk.MarkaKod + (tur == "guc" && yuk.Deger.Length > 0 && !yuk.MarkaKod.Contains(yuk.Deger) ? " " + yuk.Deger : "")),
                ["kablo"] = "", ["kabloTip"] = "", ["roleBmk"] = "", ["roleTip"] = "", ["tel"] = tel, ["telRole"] = ""
            });
        }
    }

    // Bilgi bloğundaki açıklama: marka, kod, EPLAN önekli parça no, akım / karakteristik değerleri çıkarılır
    static string BlokAciklama(Cihaz c)
    {
        var nk = Katalog.Norm(c.Kod);
        var nm = Katalog.Norm(c.Marka);
        var w = c.Metin.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(s =>
        {
            var ns = Katalog.Norm(s);
            return !(nk.Length > 0 && ns.Contains(nk) || nm.Length > 0 && ns == nm || MarkaMetinden(s).Length > 0
                     || Regex.IsMatch(ns, @"^[A-Z]{2,5}\.[0-9A-Z]|^[BCD]?\d{1,3}([.,]\d+)?A?,?$|^(TYP|TIP)$|^\d+P$|^/?\d+(\.[A-Z0-9]+)*:[A-F]$"));
        });
        var t = Temizle(string.Join(" ", w)).Trim('-', ',', ' ');
        return SigortaAdiMi(t) ? "" : t;
    }

    // sigortanın kendi adı ("OTOMATİK SİGORTA", "CIRCUIT BREAKER") yükün adı değildir
    static bool SigortaAdiMi(string t) =>
        Regex.IsMatch(Katalog.Norm(t), @"^((OTOMATIK|AUTOMATIC|MINIATURE|ANAHTARLI|TIP|TYPE|[BCD]|\d+ ?P|SIGORTA(SI)?|CIRCUIT|BREAKER|MCB|FUSE|KARAKTERISTIK|[-(),.])\s*)*$");

    static void Doldur(JsonObject o, string k, string v)
    {
        if (v.Length > 0 && J.Oku(o, k).Length == 0) o[k] = v;
    }

    static JsonObject ServoSatir(GucSonuc g, string anahtar, string bmk)
    {
        var i = g.Servolar.FindIndex(x => string.Equals(x.Anahtar, anahtar, StringComparison.OrdinalIgnoreCase));
        if (i >= 0) return g.Servolar[i].Satir;
        var o = new JsonObject
        {
            ["bmk"] = bmk, ["eksen"] = "", ["marka"] = "", ["model"] = "", ["guc"] = "", ["besleme"] = "",
            ["sigortaBmk"] = "", ["sigortaDeger"] = "", ["sigortaTip"] = "", ["tel"] = "",
            ["motorBmk"] = "", ["motorTip"] = "", ["motorGuc"] = "", ["fren"] = false, ["direnc"] = "",
            ["gucKablo"] = "", ["gucKabloTip"] = "", ["enkKablo"] = "", ["enkKabloTip"] = "", ["cn1Kablo"] = "", ["not"] = "",
            ["sinyaller"] = new JsonArray()
        };
        g.Servolar.Add((anahtar, o));
        return o;
    }

    // Sayfa başlığından eksen: "DRV2 X EKSENİ GÜÇ DEVRESİ(…)" → X; "DRV1 PRES GÜÇ DEVRESİ" → Pres
    static string EksenAdi(string baslik, string anahtar)
    {
        var n = Katalog.Norm(baslik);
        var m = Regex.Match(n, @"(?:^|\s)([XYZABCUVW])\s*(?:EKSENI|EKSEN|AXIS)\b");
        if (m.Success) return m.Groups[1].Value;
        var tr = baslik;
        var kes = Regex.Match(Katalog.Norm(tr), @"\(|\bGUC\b|\bSURUCU\b|\bBAGLANTI\b|POWER|SERVO DRIVER");
        if (kes.Success) tr = tr[..kes.Index];
        tr = Temizle(Regex.Replace(tr, @"(?i)\bDRV[-_ ]?\d+\b|\bEKSEN[İI]?\b", " "));
        return tr.Length is > 0 and <= 40 ? tr : "";
    }

    // =====================================================================================================
    // Servo güç sayfası: sürücü (DRV etiketi ve bloğu: marka, model, güç), motor gücü / tipi, eksen
    static void ServoOku(Sayfa sf, List<Cihaz> cl, GucSonuc g)
    {
        var kel = Govde(sf);
        var surucu = cl.Where(c => c.On == "DRV").OrderBy(c => c.Et.Y0).ToList();
        if (surucu.Count == 0) surucu = cl.Where(c => c.Kategori == "servo sürücü" || ServoModelRe.IsMatch(Katalog.Norm(c.Kod))).ToList();
        string baslikAnahtar = Regex.Match(Katalog.Norm(sf.Baslik), @"\bDRV[-_ ]?(\d+)").Groups[1].Value;
        if (surucu.Count == 0 && baslikAnahtar.Length == 0) return;
        var d = surucu.FirstOrDefault(c => baslikAnahtar.Length == 0 || c.Bmk == "DRV" + baslikAnahtar) ?? surucu.FirstOrDefault();
        string anahtar = d?.On == "DRV" ? d.Bmk : baslikAnahtar.Length > 0 ? "DRV" + baslikAnahtar : d!.Bmk;
        var sv = ServoSatir(g, anahtar, d?.Bmk ?? anahtar);
        g.ServoSayfasi.Add(anahtar);

        var sayfaMetin = string.Join(" ", kel.Select(k => k.T));
        var model = d != null && ServoModelRe.IsMatch(Katalog.Norm(d.Kod)) ? d.Kod : kel.FirstOrDefault(k => ServoModelRe.IsMatch(k.N))?.T ?? d?.Kod ?? "";
        Doldur(sv, "model", model);
        var marka = d?.Marka is { Length: > 0 } dm ? dm : KatalogAktarici.MarkaTahmin(model, sayfaMetin);
        if (marka.Length == 0) marka = MarkaMetinden(sayfaMetin);
        Doldur(sv, "marka", marka);
        var guc = d is null ? "" : Degerler(d.Metin).Guc;
        if (guc.Length == 0 && model.Length > 0) guc = KatalogAktarici.Siniflandir("", marka, "SERVO SURUCU " + model)?.Deger ?? "";
        Doldur(sv, "guc", guc);
        Doldur(sv, "eksen", EksenAdi(sf.Baslik, anahtar));
        if (d != null) d.Kullanildi = true;
        foreach (var c in cl.Where(c => c.On == "DRV" && c.Bmk == anahtar)) c.Kullanildi = true;   // "DRV3 CN1 / 12.a.5:A" gibi atıflar

        // motor: "750W SERVO MOTOR" satırı, motor kodu (ECMA-…), M etiketi
        var mSat = Satirlar(kel, 3).FirstOrDefault(s => Regex.IsMatch(Katalog.Norm(string.Join(" ", s.Select(k => k.T))), @"SERVO ?MOTOR|\bMOTOR\b.*\d+\s*K?W|\d+\s*K?W.*\bMOTOR\b"));
        if (mSat != null)
        {
            var mg = Degerler(string.Join(" ", mSat.Select(k => k.T))).Guc;
            Doldur(sv, "motorGuc", mg);
        }
        var mKod = kel.FirstOrDefault(k => ServoMotorRe.IsMatch(k.N))?.T ?? "";
        Doldur(sv, "motorTip", mKod);
        var mEt = cl.FirstOrDefault(c => c.On == "M" && !c.Kullanildi);
        if (mEt != null) { Doldur(sv, "motorBmk", mEt.Bmk); mEt.Kullanildi = true; if (mKod.Length == 0) Doldur(sv, "motorTip", mEt.MarkaKod); }
        if (Regex.IsMatch(Katalog.Norm(sayfaMetin), @"\bFREN\b|\bBRAKE\b")) sv["fren"] = true;
        if (J.Oku(sv, "besleme").Length == 0)
        {
            var v = Regex.Match(sayfaMetin, @"(?<![\d.,])(220|230|380|400)\s*V");
            if (v.Success) sv["besleme"] = v.Groups[1].Value is "380" or "400" ? "3" : "1";
        }
        // otomat ve kablolar sayfadaysa
        foreach (var f in cl.Where(c => c.On == "F" && !c.Kullanildi && (c.Kategori == "sigorta" || SigortaRe.IsMatch(Katalog.Norm(c.Metin)))).Take(1))
        {
            Doldur(sv, "sigortaBmk", f.Bmk);
            Doldur(sv, "sigortaDeger", f.Deger);
            Doldur(sv, "sigortaTip", f.MarkaKod);
            f.Kullanildi = true;
        }
        foreach (var w in kel.Where(k => KablosRe.IsMatch(k.N)))
        {
            var bl = Katalog.Norm(string.Join(" ", BlokOku(kel, w, x => EtiketRe.IsMatch(x.N)).Select(k => k.T)) + " " + string.Join(" ", kel.Where(k => Math.Abs(k.Ym - w.Ym) < 4 && k.X0 > w.X1 && k.X0 - w.X1 < 120).Select(k => k.T)));
            var alan = Regex.IsMatch(bl, @"ENKODER|ENCODER|FEEDBACK|GERI ?BESLEME") ? "enkKablo" : Regex.IsMatch(bl, @"CN1|SINYAL|SIGNAL|I/O") ? "cn1Kablo" : "gucKablo";
            Doldur(sv, alan, w.T);
            var km = KesitRe.Match(bl);
            if (km.Success && alan != "cn1Kablo") Doldur(sv, alan + "Tip", km.Value);
        }
        Doldur(sv, "not", "EPLAN " + anahtar + ", s. " + (sf.No.Length > 0 ? sf.No : sf.Sira.ToString()));
    }

    // =====================================================================================================
    // Sürücü bağlantı (CN1) sayfası: pin sütunları + aynı yükseklikteki sinyal etiketleri (DRV3_PULL HI KAHVE(BROWN) / 20.7:C)
    static readonly (string Tr, string En)[] Renkler =
    {
        ("KAHVERENGİ", "BROWN"), ("KAHVE", "BROWN"), ("BEYAZ", "WHITE"), ("SARI", "YELLOW"), ("YEŞİL", "GREEN"), ("MAVİ", "BLUE"), ("SİYAH", "BLACK"),
        ("KIRMIZI", "RED"), ("MOR", "VIOLET"), ("GRİ", "GREY"), ("PEMBE", "PINK"), ("TURUNCU", "ORANGE"), ("LACİVERT", "NAVY")
    };

    static void ServoBagOku(Sayfa sf, List<Cihaz> cl, GucSonuc g, Dictionary<string, Sayfa> noSayfa, List<GcSayfa> gc)
    {
        var kel = Govde(sf);
        // pin sütunları: aynı x'te alt alta artan sayılar (en az 6)
        var sayilar = kel.Where(k => Regex.IsMatch(k.T, @"^\d{1,2}$")).ToList();
        var sutunlar = new List<List<K>>();
        foreach (var grp in sayilar.OrderBy(k => k.X1).GroupBy(k => Math.Round(k.X1 / 6)))
        {
            var s = grp.OrderBy(k => k.Ym).ToList();
            if (s.Count >= 6 && s.Zip(s.Skip(1), (a, b) => int.Parse(b.T) > int.Parse(a.T)).Count(x => x) >= s.Count - 2) sutunlar.Add(s);
        }
        if (sutunlar.Count == 0) return;
        double sag = sutunlar.Max(s => s.Max(k => k.X1));
        var etiketler = Satirlar(kel.Where(k => k.X0 > sag + 60), 4).ToList();
        var pinler = sutunlar.SelectMany(s => s).ToList();

        // eksen anahtarı: başlıktaki DRVn ya da etiketlerde en sık geçen DRVn_
        var anahtar = Regex.Match(Katalog.Norm(sf.Baslik), @"\bDRV[-_ ]?(\d+)").Groups[1].Value is { Length: > 0 } bn ? "DRV" + bn
                    : etiketler.SelectMany(s => s).Select(k => Regex.Match(k.N, @"^(DRV\d+)_").Groups[1].Value).Where(x => x.Length > 0)
                               .GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).FirstOrDefault() ?? "";
        if (anahtar.Length == 0) return;
        var sv = ServoSatir(g, anahtar, anahtar);
        if (J.Oku(sv, "eksen").Length == 0) Doldur(sv, "eksen", EksenAdi(sf.Baslik, anahtar));
        var sin = sv["sinyaller"] as JsonArray ?? new JsonArray();
        sv["sinyaller"] = sin;
        if (sin.Count > 0) return;   // aynı eksenin ikinci bağlantı sayfası: ilk okunan kalır

        // Etiketler çoğunlukla "DRV1_" önekliyse yalnız önekli satırlar alınır (sayfadaki röle, 24 VDC gibi başka yazılar karışmasın);
        // önekli ya da değilse etiket sütununun hizasında başlayan satırlar.
        bool onekli = etiketler.Count(s => Regex.IsMatch(s[0].N, @"^DRV\d+_")) >= 3;
        if (onekli) etiketler = etiketler.Where(s => Regex.IsMatch(s[0].N, @"^DRV\d+_")).ToList();
        if (etiketler.Count > 0)
        {
            var bas = etiketler.Select(s => s[0].X0).OrderBy(x => x).ToList();
            double ort = bas[bas.Count / 2];
            etiketler = etiketler.Where(s => Math.Abs(s[0].X0 - ort) <= 14).ToList();
        }
        int adet = 0;
        foreach (var sat in etiketler)
        {
            var p = pinler.Where(k => Math.Abs(k.Ym - sat.Average(x => x.Ym)) <= 4.5).OrderBy(k => Math.Abs(k.Ym - sat.Average(x => x.Ym))).FirstOrDefault();
            if (p is null) continue;
            var t = Temizle(string.Join(" ", sat.Select(k => k.T)));
            // çapraz referans → PLC adresi
            string plc = "";
            var cr = Regex.Match(t, @"/?\s*(\d+(?:\.[A-Za-z0-9]+)*)\.(\d):([A-F])\s*$");
            if (cr.Success) t = t[..cr.Index];
            // PLC adresi: çapraz referansın G/Ç sayfasından (EPLAN'ın ürettiği bağ); bulunamazsa satırda yazan adres ("Y0"),
            // o da yoksa çapraz referansın kendisi
            double ym = sat.Average(x => x.Ym);
            if (cr.Success) plc = PlcAdresi(cr.Groups[1].Value, int.Parse(cr.Groups[2].Value), noSayfa, gc, anahtar, t, J.Oku(sv, "eksen"));
            if (plc.Length == 0)
                plc = kel.Where(k => AdresRe.IsMatch(k.T) && Math.Abs(k.Ym - ym) <= 6 && k.X0 > p.X1 && k.X1 < sat[0].X0).OrderBy(k => Math.Abs(k.Ym - ym)).FirstOrDefault()?.T
                      ?? (cr.Success ? "/" + cr.Value.Trim().TrimStart('/').Trim() : "");
            t = Temizle(t.TrimEnd('/', ' '));
            // renk: KAHVE(BROWN), KIRMIZI_MAVİ(RED_BLUE), DRV7_DRV3_SARI(YELLOW)
            string renk = "";
            // renk adları ASCII de yazılmış olabilir (SIYAH, YESIL, GRI): Norm ile aranır, Türkçe yazılır. Norm harf harf çevirir, konumlar aynıdır.
            var adlar = string.Join("|", Renkler.Select(r => Katalog.Norm(r.Tr)));
            var rm = Regex.Match(Katalog.Norm(t), @"(?<![A-Z])((?:" + adlar + @")(?:_(?:" + adlar + @"))*)(?![A-Z])");
            string once = t, sonra = "";
            if (rm.Success)
            {
                renk = string.Join("_", rm.Groups[1].Value.Split('_').Select(r => Renkler.First(x => Katalog.Norm(x.Tr) == r).Tr));
                once = t[..rm.Index];
                sonra = t[(rm.Index + rm.Length)..];
                // hemen ardından gelen İngilizce renk parantezi: (BROWN), (RED_BLUE); "(YELLOW BRAKE)" → "(BRAKE)"
                var en = string.Join("|", Renkler.Select(r => r.En).Distinct());
                sonra = Regex.Replace(sonra, @"^\s*\(((?:" + en + @")(?:[_ ](?:" + en + @"))*)\)", "", RegexOptions.IgnoreCase);
                sonra = Regex.Replace(sonra, @"\((?:" + en + @")(?:_(?:" + en + @"))*\s+", "(", RegexOptions.IgnoreCase);
            }
            // sinyal adı: kendi öneki (DRV3_) atılır
            var parca = once.Split('_', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => !string.Equals(x, anahtar, StringComparison.OrdinalIgnoreCase)).ToList();
            var ad = Temizle(string.Join(" ", parca));
            var aciklama = Temizle(sonra.Replace("( ", "(").Replace(" )", ")"));
            if (Regex.IsMatch(aciklama, @"^\([^()]*\)$")) aciklama = Temizle(aciklama[1..^1]);
            var n = Katalog.Norm(ad + " " + aciklama);
            string yon = Regex.IsMatch(n, @"\bDO\d|READY|\bALM|ALARM|ZSPD|TPOS|BRKR|HOME|\bOK\b|FAULT|HAZIR") ? "cikis"
                       : Regex.IsMatch(n, @"\bDI\d|\bSON\b|ENABLE|PULSE|PULL|SIGN|RESET|ARST|CWL|CCWL|\bEMG|TRQLM|\bPL\b|\bSG\b") ? "giris" : "";
            sin.Add(new JsonObject { ["pin"] = p.T, ["ad"] = ad, ["aciklama"] = aciklama, ["yon"] = yon, ["plc"] = plc, ["renk"] = renk });
            adet++;
        }
        g.Sinyal += adet;
        Doldur(sv, "not", "EPLAN " + anahtar);
        if (adet > 0) foreach (var c in cl.Where(c => c.On == "DRV" && c.Bmk == anahtar)) c.Kullanildi = true;
    }

    // Çapraz referans (sayfa no + sütun) → o G/Ç sayfasında sütundaki PLC adresi
    // Sinyal adı → G/Ç açıklamasında beklenen sözcükler
    static readonly (Regex Sinyal, Regex Aciklama)[] SinyalEs =
    {
        (new(@"PUL", RO), new(@"PULS|PALS|DARBE", RO)),
        (new(@"SIGN|\bDIR", RO), new(@"\bPOS\b|\bYON\b|DIR|SIGN", RO)),
        (new(@"SV-?ON|\bSON\b|ENABLE", RO), new(@"ENABLE|AKTIF|SERVO ?ON|SV-?ON", RO)),
        (new(@"ALM|ALARM|FAULT|HATA", RO), new(@"ALARM|HATA|FAULT|ARIZA", RO)),
        (new(@"READY|RDY|HAZIR", RO), new(@"READY|HAZIR", RO)),
        (new(@"RESET|ARST", RO), new(@"RESET", RO)),
        (new(@"BRAKE|FREN|\bBK\b|BRKR", RO), new(@"FREN|BRAKE", RO)),
        (new(@"HOME|ORG|REF", RO), new(@"HOME|REF|ORJIN|ORIGIN", RO))
    };

    static string PlcAdresi(string sayfaNo, int sutun, Dictionary<string, Sayfa> noSayfa, List<GcSayfa> gc, string anahtar, string sinyal, string eksen)
    {
        if (!noSayfa.TryGetValue(sayfaNo, out var sf)) return "";
        var g = gc.FirstOrDefault(x => x.Sira == sf.Sira);
        if (g is null) return "";
        double x0 = 26 + (sutun - 1) * 141.7, x1 = x0 + 141.7;
        var aday = g.Kolon.Where(k => k.X >= x0 - 4 && k.X <= x1 + 4).Select(k => k.Adr).ToList();
        if (aday.Count <= 1) return aday.FirstOrDefault() ?? "";
        // aynı sütunda birden çok adres: cihaz / açıklama eşleşmesi (X PULSE ↔ PULS-, X POS ↔ SIGN-)
        var num = Regex.Match(anahtar, @"\d+").Value;
        var ns = Katalog.Norm(sinyal);
        var ne = Katalog.Norm(eksen);
        int Puan(string a)
        {
            var r = g.Satirlar.FirstOrDefault(x => x.Adr == a);
            if (r is null) return 0;
            var na = Katalog.Norm(r.Aciklama);
            int p = 0;
            if (r.Cihaz.Contains(anahtar, StringComparison.OrdinalIgnoreCase) || na.Contains("DRV" + num)) p += 2;
            if (ne.Length == 1 && Regex.IsMatch(na, @"(^|[\s(])" + ne + @"(\s|$|[)\-])")) p += 2;
            foreach (var (s, ac) in SinyalEs)
                if (s.IsMatch(ns) && ac.IsMatch(na)) p += 3;
            return p;
        }
        return aday.OrderByDescending(Puan).First();
    }
}
