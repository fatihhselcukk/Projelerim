using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ElektrikProjeOlusturucu;

/// <summary>
/// EPLAN aktarımında malzemeler:
/// 1) Ürün listesi satırlarının düzeltilmesi: tip alanındaki "(Manufacturer: SIEMENS)" notu, tip yerine yazılmış seri / marka adı,
///    üretici yazım hataları (SCM → SMC, Pizaato → Pizzato) ve EPLAN önekli ürün numarası (SE.A9F04363).
/// 2) Çizimde olup ürün listesinde olmayan malzemeler: sayfalardaki cihaz etiketlerinin altındaki bilgi bloğundan (marka, kod)
///    okunur ve cihaz listesine "çizimden" notuyla eklenir. Kodun yazımı, aynı PDF'in ürün listesinde ya da katalogda karşılığı
///    varsa oradan alınır ("34.51.7" + "024.0010" → 34.51.7.024.0010).
/// </summary>
static partial class EplanAktarici
{
    // Harf ve rakamdan başka her şey atılmış büyük harfli biçim (noktalama ve boşluk farkını yok saymak için)
    static string Sik(string t)
    {
        var n = Katalog.Norm(t);
        var sb = new StringBuilder(n.Length);
        foreach (var ch in n) if (ch is >= 'A' and <= 'Z' or >= '0' and <= '9') sb.Append(ch);
        return sb.ToString();
    }

    // =====================================================================================================
    // Marka
    static Dictionary<string, string>? _markaYazim;
    static Dictionary<string, string> MarkaYazim
    {
        get
        {
            if (_markaYazim != null) return _markaYazim;
            var d = new Dictionary<string, string>();
            foreach (var (k, v) in KatalogAktarici.BilinenMarkalar)
            {
                d.TryAdd(Sik(v), v);
                if (Sik(k).Length >= 2) d.TryAdd(Sik(k), v);
            }
            foreach (var m in EkMarkalar.Select(x => x.Ad).Concat(Onekler.Values))
                if (Sik(m).Length >= 2) d.TryAdd(Sik(m), m);
            d.TryAdd("ALLENBRADLEY", "Allen-Bradley");
            d.TryAdd("RSOEMAX", "RS Automation");
            d.TryAdd("OEMAX", "RS Automation");
            d.TryAdd("RS", "RS Automation");   // Akım projelerinde "RS" yalnız RS Automation servosu
            return _markaYazim = d;
        }
    }

    // Katalogdaki marka adları (yalnız tam eşleşme için; katalogda yazım hatalı adlar da olabilir)
    static Dictionary<string, string>? _katalogMarka;
    static Dictionary<string, string> KatalogMarkalari()
    {
        if (_katalogMarka != null) return _katalogMarka;
        var d = new Dictionary<string, string>();
        foreach (var g in Katalog.Urunler.Where(u => u.Marka.Length > 0).GroupBy(u => Sik(u.Marka)))
            if (g.Key.Length >= 2) d.TryAdd(g.Key, g.GroupBy(u => u.Marka).OrderByDescending(x => x.Count()).First().Key);
        return _katalogMarka = d;
    }

    // Üretici sütununa marka yerine yazılmış genel sözcükler ve şirket eki
    static readonly Regex GenelSozcuk = new(@"^(HMI|CPU|PLC|SENSOR\w*|SENSÖR|EMI|FILTRE|FILTER|X|-+|YOK|DIGER|OTHER|RELAY|ROLE|MODUL\w*|MODULE|DI/DO|BUTON|BUTTON|PANEL)$", RO);
    static readonly Regex SirketEki = new(@"^(AUTOMATION|OTOMASYON|ELECTRONIC|ELECTRONICS|ELEKTRONIK|ELECTRIC|ELEKTRIK|GMBH|AG|INC|LTD|CO|KG|AS|A\.S\.?|SAN|TIC|SPA|S\.P\.A\.?|CORP)$", RO);

    /// <summary>Üretici sütunundaki adın bilinen marka karşılığı; tanınmazsa (baş harfleri büyük ad, false).</summary>
    static (string Ad, bool Tanindi) MarkaTani(string uretici, bool kesin = false)
    {
        // kodlu üretici ("Kraus&Naimer KG80", "Smc Ise-N-25-Mla"): rakamlı sözcükler atılır
        var u = Temizle(string.Join(" ", Temizle(uretici).Split(' ').Where(w => !w.Any(char.IsDigit)))).Trim(',', ';', '.', ' ', '-');
        var w = u.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (w.Length == 0 || w.All(x => GenelSozcuk.IsMatch(Katalog.Norm(x).Trim(',', '.')) || SirketEki.IsMatch(Katalog.Norm(x).Trim(','))) && !MarkaYazim.ContainsKey(Sik(u)))
            return ("", false);
        if (MarkaYazim.TryGetValue(Sik(u), out var m)) return (m, true);
        var oz = w.Where(x => !SirketEki.IsMatch(Katalog.Norm(x).Trim(',')) && !GenelSozcuk.IsMatch(Katalog.Norm(x).Trim(','))).ToArray();
        var so = Sik(string.Concat(oz));
        if (so.Length >= 2 && MarkaYazim.TryGetValue(so, out m)) return (m, true);   // "Leuze Electronic", "Schneider Electric"
        // katalogdaki marka adı tam ("Murr Plastik" Murr Elektronik değil)
        var kat = KatalogMarkalari();
        if (kat.TryGetValue(Sik(u), out m) || so.Length >= 2 && kat.TryGetValue(so, out m)) return (m, true);
        if (Onekler.TryGetValue(w[0], out var on)) return (on, true);                // "SIE CPU", "Sie"
        foreach (var x in oz)
            if (Sik(x).Length >= 3 && MarkaYazim.TryGetValue(Sik(x), out m)) return (m, true);   // "SMC ISE"
        // yazım hatası (SCM → SMC, Pizaato → Pizzato, Mindnman → Mindman, Simens → Siemens, Shmalz → Schmalz): tek aday olmalı
        // kesin (çizim bloğu, tip alanı): kısa sözcükte benzerlik aranmaz ("OEM" → OEZ, "ABS" → ABB olmasın)
        foreach (var s in new[] { so }.Concat(oz.Select(Sik).Where(x => x.Length >= 5)).Distinct())
        {
            if (s.Length < (kesin ? 5 : 3)) continue;
            var aday = MarkaYazim.Where(x => x.Key.Length >= 3 && Math.Abs(x.Key.Length - s.Length) <= 2)
                                 .Select(x => (x.Value, D: Uzaklik(s, x.Key), Ilk: x.Key[0] == s[0]))
                                 .Where(x => x.D <= (s.Length <= 5 || !x.Ilk ? 1 : 2)).GroupBy(x => x.Value).Select(g => g.OrderBy(x => x.D).First())
                                 .OrderBy(x => x.D).ToList();
            if (aday.Count > 0 && (aday.Count == 1 || aday[0].D < aday[1].D)) return (aday[0].Value, true);
        }
        if (u == u.ToUpperInvariant() && u.Length > 3 || u == u.ToLowerInvariant())
        {
            var kul = u.IndexOfAny("İŞĞÜÖÇışğüöç".ToCharArray()) >= 0 ? Tr : CultureInfo.InvariantCulture;   // ZIMMER → Zimmer, ÖZDİSAN → Özdisan
            u = kul.TextInfo.ToTitleCase(u.ToLower(kul));
        }
        return (u, false);
    }

    // İki sözcük arasındaki Damerau-Levenshtein uzaklığı (yer değiştirme 1 sayılır: SCM ↔ SMC)
    static int Uzaklik(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) d[0, j] = j;
        for (int i = 1; i <= a.Length; i++)
            for (int j = 1; j <= b.Length; j++)
            {
                int c = a[i - 1] == b[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + c);
                if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1]) d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + 1);
            }
        return d[a.Length, b.Length];
    }

    /// <summary>
    /// Üretici adının doğru yazımı. Sıra: kodun marka kuralı (3RT → Siemens), bilinen marka (Allen Bradley → Allen-Bradley),
    /// EPLAN öneki (SIE CPU → Siemens), yazım hatası (SCM → SMC, Pizaato → Pizzato, Mindnman → Mindman), katalogdaki marka,
    /// metindeki marka. <paramref name="kesin"/> ise tanınmayan ad için "" döner; değilse ad olduğu gibi (baş harfleri büyük) kalır.
    /// </summary>
    static string MarkaDuzelt(string uretici, string kod, string metin, bool kesin = false)
    {
        var km = kod.Length > 0 ? KatalogAktarici.MarkaTahmin(kod) : "";
        var (ad, tanindi) = MarkaTani(uretici, kesin);
        // kod kuralı: üretici boş / tanınmıyorsa ya da metin kodun markasını söylüyorsa (Üretici = OEZ, Tip = 3RV…, açıklama "SIEMENS …")
        if (km.Length > 0 && (!tanindi || ad == km || Regex.IsMatch(Katalog.Norm(metin), @"\b" + Regex.Escape(Katalog.Norm(km)) + @"\b"))) return km;
        if (tanindi) return ad;
        // üretici boş ya da genel sözcük: metindeki marka
        if (ad.Length == 0 || kesin)
        {
            var mt = KatalogAktarici.MarkaTahmin("", metin);
            if (mt.Length == 0) mt = MarkaMetinden(metin);
            if (mt.Length > 0 || kesin) return mt;
        }
        return ad;
    }

    // Sözcük tümüyle bir marka adı mı ("MINDMAN", "omron", "Mindnman")
    static string MarkaAdi(string t)
    {
        var st = Sik(t);
        if (st.Length >= 2 && (MarkaYazim.TryGetValue(st, out var m) || KatalogMarkalari().TryGetValue(st, out m))) return m;   // takma ad: RS, ROCKWELL, MURR
        var (ad, tanindi) = MarkaTani(t, kesin: true);
        return tanindi && t.Trim().Split(' ').Length <= 3 && Uzaklik(Sik(ad), st) <= 2 ? ad : "";
    }

    // =====================================================================================================
    // Ürün listesi satırının düzeltilmesi
    static readonly Regex KodBenzeri = new(@"^(?=.*\d)(?=.*[A-Za-z])[A-Za-z0-9][A-Za-z0-9\-_/.,()+]*$", RO);
    // değer / ölçü sözcükleri (kod değil): 24VDC, 230VAC/24VDC, 0.63...1A, 4-20MA, 3x10A, 50/60HZ, M12, M12D, IP67, DC24V, 2NO+2NC,
    // E24V, 24V_DC (potansiyel adı), C63A / B16 (sigorta eğrisi), 1450/min (devir), 1/L1, 2/T1 (uç adı)
    static readonly Regex DegerSozcuk = new(@"^(?=.*[A-Z°])((?>[\d.,]+)(V|VAC|VDC|A|MA|KW|W|HZ|MM|MM2|M|NM|BAR|C|°C|K|RPM|KVA|VA)?(\.\.\.?|[/~\-X×+])?)+$"
        + @"|^M(5|8|12|18|23|30)[A-Z]{0,2}$|^(AC|DC|UC)[\d.,/]+V?(AC|DC)?$|^IP\d\d[KX]?$|^\d+(NO|NC|P|POL|PIN|CO)([+/]\d+(NO|NC|CO))*$"
        + @"|^[A-Z]?[+-]?\d+([.,]\d+)?V(_?(AC|DC))?$|^[BCDKZ]\d{1,3}A?$|^\d+(/MIN|MIN-1|1/MIN|RPM|D/DK?)$|^\d{1,2}/[A-Z]{1,2}\d{0,2}$", RO);

    static bool KodMu(string w) => w.Length >= 4 && KodBenzeri.IsMatch(w) && !DegerSozcuk.IsMatch(Katalog.Norm(w).TrimEnd(',', '.', ')').TrimStart('('))
                                   && !CaprazRef.IsMatch(w) && !AdresRe.IsMatch(Katalog.Norm(w));

    // açıklama metninin içindeki kod: en az iki harf ve iki rakam ("LRD05", "DNF09-3PH-3x10A"; "3P+N+E" değil)
    static bool MetinKoduMu(string w) => KodMu(w) && w.Count(char.IsDigit) >= 2 && w.Count(char.IsLetter) >= 2 && !w.Contains('+');

    /// <summary>EPLAN önekli parça numarası ("SE.A9F04363", "PXC.2961105") → (marka, kod); yoksa boş.</summary>
    static (string Marka, string Kod) OnekliKod(string t)
    {
        var m = Regex.Match(t.Trim(), @"^([A-Za-z]{2,5})\.([0-9A-Za-z][0-9A-Za-z\-_/.]*)$");
        return m.Success && Onekler.TryGetValue(m.Groups[1].Value, out var mk) ? (mk, m.Groups[2].Value) : ("", "");
    }

    static (string Tip, string Uretici, string Aciklama) UrunAlanlari(string tip, string uretici, string aciklama, string urunNo)
    {
        // "OEZ:39113 (Manufacturer: SIEMENS)": tip alanında üretici notu
        var mf = Regex.Match(tip, @"\(\s*(?:MANUFACTURER|HERSTELLER|URETICI|ÜRETİCİ)\s*:\s*([^)]+)\)", RegexOptions.IgnoreCase);
        // EPLAN önekli parça numarası: ürün numarası sütunu ya da açıklamanın içi ("Schneider SE.A9F04363 … IC60N 63A")
        var (pm, pk) = OnekliKod(urunNo);
        if (pk.Length == 0)
            foreach (var w in aciklama.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                if (OnekliKod(w) is { Kod.Length: > 0 } ok) { (pm, pk) = ok; break; }
        if (mf.Success)
        {
            uretici = mf.Groups[1].Value.Trim();
            tip = KodMu(pk) ? pk : Temizle(tip.Remove(mf.Index, mf.Length));
        }
        // tip alanına karışmış marka ve değer sözcükleri: "800FMF3MX1 Rockwell", "CSD5_08BX1 RS", "20A 2502V DNF055-G-20A", "020414 TELEMECANIQUE"
        var ts = Temizle(tip).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool markaKarisik = false;
        if (ts.Length > 1)
        {
            var kalan = ts.Where(x => !(x.Any(char.IsLetter) && !x.Any(char.IsDigit) && MarkaAdi(x).Length > 0) && !DegerSozcuk.IsMatch(Katalog.Norm(x).Trim(',', '(', ')'))).ToList();
            var kj = string.Join(" ", kalan);
            if (kalan.Count > 0 && kalan.Count < ts.Length && (kalan.Any(KodMu) || Regex.IsMatch(kj, @"^\d{5,}$")))
            {
                var mk = ts.Where(x => x.Any(char.IsLetter) && !x.Any(char.IsDigit) && MarkaAdi(x).Length > 0).Select(MarkaAdi).FirstOrDefault();
                markaKarisik = mk != null;
                if (mk != null && MarkaAdi(uretici).Length == 0) uretici = mk;
                tip = string.Join(" ", kalan);
            }
        }
        // marka ayıklanınca yalnız sayı kaldı ("020414"): açıklamadaki tam kod ("XCKP2118M12CA") tip olur, sayı açıklamada kalır
        if (markaKarisik && !tip.Any(char.IsLetter)
            && aciklama.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => w.TrimEnd(',', ';')).FirstOrDefault(MetinKoduMu) is { } ak0)
        {
            if (!aciklama.Contains(tip)) aciklama = Temizle(aciklama + " " + tip);
            tip = ak0;
        }
        var tn = Katalog.Norm(tip).Trim();
        if (tn is "-" or "X" or "--" or "YOK" or "?") { tip = ""; tn = ""; }
        if (tn.Length > 0 && !tip.Any(char.IsDigit) && MarkaAdi(tip) is { Length: > 0 } tm && MarkaAdi(uretici).Length == 0)
        {
            // tip alanında marka: "MINDMAN" | "RCI" → RCI | Mindman; "omron" | "" → "" | Omron
            var eskiU = Temizle(uretici);
            uretici = tm;
            tip = eskiU.Length > 0 && !GenelSozcuk.IsMatch(Katalog.Norm(eskiU)) ? eskiU : "";
            tn = Katalog.Norm(tip);
        }
        if (!tip.Any(char.IsDigit))
        {
            // tip boş ya da rakamsız (seri / ürün adı: "TESYS LRD", "EMI FILTER", "DELTA PLC"): tam kod ürün no'da ya da açıklamada
            string yeni = "";
            var ac = aciklama.Trim();
            if (KodMu(pk)) yeni = pk;
            else if (ac.Length > 0 && !ac.Contains(' ') && KodMu(ac)) { yeni = ac; aciklama = tip; tip = ""; }   // "DELTA PLC" | "DVP28SV11T"
            else if (ac.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => w.TrimEnd(',', ';')).FirstOrDefault(w => MetinKoduMu(w) && OnekliKod(w).Kod.Length == 0) is { } ak)
                yeni = ak;   // "TESYS LRD" | "SCHNEIDER Thermic Circuit Breaker LRD05 0.63...1A" → LRD05
            if (yeni.Length > 0)
            {
                if (tn.Length > 0 && !Katalog.Norm(aciklama).Contains(tn)) aciklama = Temizle(aciklama + " " + tip);
                tip = yeni;
            }
        }
        // seri adı ("iC60N") yazılmış, açıklamada / ürün no'da tam kod var ("SE.A9F04363"); sipariş numarası ("079065") seri değildir
        else if (KodMu(pk) && Sik(pk) != Sik(tip) && !Regex.IsMatch(tip, @"[-./ _]") && tip.Length <= 6 && pk.Length > tip.Length && tip.Count(char.IsLetter) >= 2)
        {
            if (!Katalog.Norm(aciklama).Contains(Katalog.Norm(tip))) aciklama = Temizle(aciklama + " " + tip);
            tip = pk;
        }
        if (uretici.Length == 0 && pm.Length > 0 && pm != "OEZ") uretici = pm;
        // üretici boş: katalogdaki aynı kodlu ürünün markası
        if (MarkaTani(uretici).Ad.Length == 0 && Sik(tip).Length >= 5 && Katalog.Urunler.FirstOrDefault(u => Sik(u.Kod) == Sik(tip)) is { Marka.Length: > 0 } ku
            && KatalogAktarici.MarkaTahmin(tip).Length == 0)
            uretici = ku.Marka;
        uretici = MarkaDuzelt(uretici, tip, aciklama);
        return (tip, uretici, aciklama);
    }

    // =====================================================================================================
    // Çizimdeki malzemeler
    sealed record CizimMalzeme(string Bmk, string Marka, string Kod, string Metin, Sayfa Sf);

    static readonly Regex CizimEtiketRe = new(@"^-?\d{0,3}[A-Z]{1,5}\d{1,3}$", RO);
    static readonly Regex KodOnSozcuk = new(@"^[A-Z]{2,5}$", RO);   // "IS 212MM/…", "HRTR 3B/66-…"
    static readonly Regex MlfbRe = new(@"^\d[A-Z]{2}\d{4}-\d[A-Z0-9]{4}-\d[A-Z0-9]{3}$", RO);   // Siemens sipariş numarası
    // haberleşme portu / soket adları: malzeme kodu değil
    static readonly Regex PortAdi = new(@"^(RS-?\d{3}|RJ-?\d{2}|USB\d?|CAN(OPEN)?\d?|ETH(ERNET)?\d?|PROFI(NET|BUS)\d?|PN\d?|COM\d|PORT\d?|CN\d+|LAN\d?|EN\d?|P\d|X\d{1,3}P?\d?)$", RO);

    /// <summary>
    /// Sayfalardaki cihaz etiketlerinin bilgi bloklarından malzemeler. <paramref name="bilinen"/>: noktalama farkı yok sayılmış kod → (yazım, marka).
    /// </summary>
    static List<CizimMalzeme> CizimMalzemeleri(List<Sayfa> sayfalar, Dictionary<string, (string Kod, string Marka, bool Liste)> bilinen)
    {
        var l = new List<CizimMalzeme>();
        foreach (var sf in sayfalar.Where(x => x.Tur is "gc" or "gorsel"))
        {
            var kel = Govde(sf);
            bool EtiketMi(K k) => (CizimEtiketRe.IsMatch(k.N) || ModEtiketRe.IsMatch(k.N)) && !DegerSozcuk.IsMatch(k.N);
            // iki sözcük yazılmış sürücü etiketi: "DRV" "1" → DRV1
            var ayrik = new List<K>();
            foreach (var a in kel.Where(k => Regex.IsMatch(k.N, @"^-?(DRV|SRV|INV|VFD)$")))
                if (kel.FirstOrDefault(k => Regex.IsMatch(k.N, @"^\d{1,2}$") && k.X0 >= a.X1 - 1 && k.X0 - a.X1 < 8 && Math.Abs(k.Y0 - a.Y0) < 3) is { } n)
                    ayrik.Add(new K(a.T + n.T, a.X0, n.X1, Math.Min(a.Y0, n.Y0), Math.Max(a.Y1, n.Y1)));
            var etiketler = kel.Where(k => EtiketMi(k) && !KablosRe.IsMatch(k.N) && !Regex.IsMatch(k.N, @"^-?\d{0,3}BU\d")).Concat(ayrik).ToList();
            var kutuda = new List<K>();
            foreach (var et in etiketler)
            {
                var blok = BlokOku(kel, et, EtiketMi);
                var (kod, marka) = blok.Count > 0 ? BlokKodu(blok, bilinen) : ("", "");
                var metin = Temizle(string.Join(" ", Satirlar(blok, 2.5).Select(s => string.Join(" ", s.OrderBy(k => k.X0).Select(k => k.T)))));
                // çapraz referans ("/16.7:B", ".8:D") ve baştaki uç numaraları ("14 Telemecanique …") açıklama değil
                metin = Temizle(Regex.Replace(metin, @"(^|\s)[/.]?[\d.]*\d(\.[A-Za-z0-9]+)*:[A-F](?=\s|$)", " "));
                metin = Regex.Replace(metin, @"^(\d{1,3}\s+)+", "");
                if (kod.Length == 0)
                {
                    if (Regex.IsMatch(et.N, @"^-\d{0,3}[AUGT]\d{1,3}$")) kutuda.Add(et);
                    // kodu yazmayan cihaz ("-F10" "C10A"): yalnız değeriyle, ürün listesindeki benzerine bakılır
                    // klemens (-X1), PLC adresi (Y1), motor (M1: motor tablosunda), Siemens kod parçası ("5SV4 314-0") ve çok değerli blok değil
                    if (blok.Count > 0 && !ModEtiketRe.IsMatch(et.N) && !AdresRe.IsMatch(et.N) && !Regex.IsMatch(et.N, @"^-\d{0,3}X[A-Z]{0,2}\d+$|^-?\d{0,3}M\d")
                        && !Regex.IsMatch(et.N, @"^(5S[A-Z]|3R[A-Z]|3L[A-Z]|3V[A-Z]|5T[A-Z]|6E[SP]|6SL|6AV)\d") && Imza(metin) is { Var: true, Akim.Count: <= 2 })
                        l.Add(new CizimMalzeme(et.T, "", "", metin, sf));
                    continue;
                }
                // "CPU DI2" iki sözcük yazılmış: CPU'nun ikinci giriş sayfası
                var bmk = et.T;
                if (ModEtiketRe.IsMatch(et.N) && !et.N.StartsWith("CPU")
                    && kel.Any(k => k.N == "CPU" && k.X1 <= et.X0 + 1 && et.X0 - k.X1 < 10 && Math.Abs(k.Y0 - et.Y0) < 3))
                    bmk = "CPU " + et.T;
                l.Add(new CizimMalzeme(bmk, marka, kod, metin, sf));
            }
            // modül kutusu: kod etiketin altında değil kutunun içinde ("-A3" … "6SL3120-1TE23-0AA4"). Yakındaki tek Siemens sipariş numarası,
            // başka "-" önekli etikete daha yakın değilse ve sayfada başka etiketin bloğunda geçmiyorsa
            var sayfaKod = l.Where(m => m.Sf == sf).Select(m => Sik(m.Kod)).ToHashSet();
            var tireli = etiketler.Where(k => k.T.StartsWith('-')).ToList();
            static double Uz(K a, K b) => Math.Sqrt(Math.Pow(a.Xm - b.Xm, 2) + Math.Pow(a.Ym - b.Ym, 2));
            foreach (var et in kutuda)
            {
                var aday = kel.Where(k => MlfbRe.IsMatch(OnekliKod(k.T) is { Kod.Length: > 0 } o ? Katalog.Norm(o.Kod) : k.N)
                                          && k.X0 > et.X0 - 50 && k.X0 < et.X1 + 500 && k.Y0 > et.Y0 - 30 && k.Y0 < et.Y1 + 150
                                          && tireli.All(t => t == et || t.Y0 > k.Y0 + 5 || t.X0 > k.X1 || Uz(t, k) > Uz(et, k)))   // kutu etiketi kodun sol üstünde
                              .Select(k => OnekliKod(k.T) is { Kod.Length: > 0 } o ? o.Kod : k.T)
                              .Where(t => !sayfaKod.Contains(Sik(t))).Distinct().ToList();
                if (aday.Count == 1)
                    l.Add(new CizimMalzeme(et.T, "Siemens", aday[0], "", sf));
            }
            // PLC modül sayfasında etiket yok ama modül kodu çizili ("AS16AN01P"): etiket antetteki sayfa başlığından ("DO2-1")
            if (sf.Tur == "gc" && !l.Any(m => m.Sf == sf && m.Kod.Length > 0 && ModEtiketRe.IsMatch(Katalog.Norm(m.Bmk).TrimStart('-'))))
            {
                var bm = Regex.Match(Katalog.Norm(sf.Baslik), @"(?<![A-Z0-9])(CPU[-_ ]?)?D[IOQ][-_ ]?\d+(?:[-_]\d+)?(?![A-Z0-9])");
                var kodlar = kel.Where(k => ModelRe.IsMatch(k.N)).GroupBy(k => Sik(k.T)).ToList();
                if (bm.Success && kodlar.Count == 1)
                {
                    var t = kodlar[0].First().T;
                    bool var_ = bilinen.TryGetValue(Sik(t), out var b);
                    var kod = var_ ? b.Kod : t;
                    var marka = var_ && b.Marka.Length > 0 ? b.Marka : KatalogAktarici.MarkaTahmin(kod);
                    l.Add(new CizimMalzeme(bm.Value, marka, kod, "", sf));
                }
            }
        }
        return l;
    }

    // Bilgi bloğundaki kod ve marka. Önce bilinen kodlar (ardışık 1-3 sözcük birleşik; ürün listesindekiler katalogdakilerden önce),
    // yoksa kod biçimli sözcük.
    static (string Kod, string Marka) BlokKodu(List<K> blok, Dictionary<string, (string Kod, string Marka, bool Liste)> bilinen)
    {
        var satirlar = Satirlar(blok, 2.5).Select(s => s.OrderBy(k => k.X0).ToList()).ToList();
        var w = satirlar.SelectMany(s => s.Select(k => k.T)).ToList();
        string onekMarka = "";
        var sade = w.Select(t => { var o = OnekliKod(t); if (o.Kod.Length > 0) { onekMarka = o.Marka; return o.Kod; } return t; }).ToList();
        var satirNo = satirlar.SelectMany((s, si) => s.Select(_ => si)).ToList();
        string kod = "", bilMarka = "";
        int enIyi = 0, son = -1;
        for (int i = 0; i < sade.Count; i++)
            for (int n = 1; n <= 3 && i + n <= sade.Count; n++)
            {
                var s = Sik(string.Concat(sade.Skip(i).Take(n)));
                if (!bilinen.TryGetValue(s, out var b) || s.Length < 4 && n > 1) continue;
                int puan = s.Length * 2 + (b.Liste ? 1 : 0);   // en uzun eşleşme; eşitse ürün listesindeki
                if (puan > enIyi) { enIyi = puan; kod = b.Kod; bilMarka = b.Marka; son = i + n; }
            }
        // bilinen kısa seri adının ardından gelen kod: "800FM" + "LSR25MX311" (aynı satırda ya da seri adı satır sonundaysa alt satırın başında)
        if (kod.Length > 0 && Sik(kod).Length <= 6 && son < sade.Count && KodMu(sade[son]) && !PortAdi.IsMatch(Katalog.Norm(sade[son]))
            && (satirNo[son] == satirNo[son - 1] || satirNo[son] == satirNo[son - 1] + 1))
            kod += SeriAyrac(kod, bilinen) + sade[son].TrimEnd(',', ';');
        var tum = string.Join(" ", w);
        if (kod.Length == 0)
        {
            // bilinmeyen kod: kod biçimli ilk sözcük
            foreach (var sat in satirlar)
            {
                for (int i = 0; i < sat.Count && kod.Length == 0; i++)
                {
                    var t = sat[i].T.TrimEnd(',', ';');
                    var o = OnekliKod(t);
                    if (o.Kod.Length > 0) { kod = o.Kod; onekMarka = o.Marka; break; }
                    if (!KodMu(t) || PortAdi.IsMatch(Katalog.Norm(t)) || CizimEtiketRe.IsMatch(Katalog.Norm(t)) && !Regex.IsMatch(t, @"[-./_]")) continue;
                    kod = t;
                    // önünde (aynı satırda ya da bir üst satırın sonunda) büyük harfli kısa ön ad: "HRTR 3B/66-XL-S8", "PSEN hs1.2p", "CS AR-08V024"
                    int si = satirlar.IndexOf(sat);
                    var p = i > 0 ? sat[i - 1].T : si > 0 && satirlar[si - 1].Count > 0 ? satirlar[si - 1][^1].T : "";
                    if (p.Length > 0)
                    {
                        if (KodOnSozcuk.IsMatch(p) && MarkaDuzelt(p, "", "", kesin: true).Length == 0 && p is not ("TIP" or "TYP" or "TYPE" or "NO" or "REF" or "DC" or "AC" or "PNP" or "NPN")
                            && (char.IsDigit(t[0]) || char.IsLower(t[0]) || KatalogAktarici.MarkaTahmin(p + " " + t).Length > 0 && KatalogAktarici.MarkaTahmin(t).Length == 0))
                            kod = p + " " + t;
                    }
                    // kısa seri adının ardından gelen kod: "800FM LSR25MX311"
                    if (t.Length <= 6 && i + 1 < sat.Count && KodMu(sat[i + 1].T) && !PortAdi.IsMatch(Katalog.Norm(sat[i + 1].T)))
                        kod += SeriAyrac(kod, bilinen) + sat[i + 1].T.TrimEnd(',', ';');
                    else if (t.Length <= 6 && i == sat.Count - 1 && kod == t)
                    {
                        var sonraki = satirlar.SkipWhile(x => x != sat).Skip(1).FirstOrDefault();
                        if (sonraki is { Count: > 0 } && KodMu(sonraki[0].T) && !PortAdi.IsMatch(Katalog.Norm(sonraki[0].T)))
                            kod += SeriAyrac(kod, bilinen) + sonraki[0].T.TrimEnd(',', ';');
                    }
                    // satır sonu tireyle bölünmüş kod ("SY5120-" + "5YO-01F-Q")
                    if (t.EndsWith('-') && i == sat.Count - 1)
                    {
                        var sonraki = satirlar.SkipWhile(x => x != sat).Skip(1).FirstOrDefault();
                        if (sonraki is { Count: > 0 } && KodBenzeri.IsMatch(sonraki[0].T)) kod += sonraki[0].T;
                    }
                }
                if (kod.Length > 0) break;
            }
            if (kod.Length == 0) return ("", "");
        }
        // marka: EPLAN öneki → blokta yazan marka (ilk satır "BALLUFF", "Leuze Electronic", "MINDNMAN"; metinde "AERODEV …")
        // → ürün listesi / katalogdaki marka → kod kuralı
        var ilk = satirlar.Count > 0 ? string.Join(" ", satirlar[0].Select(k => k.T)) : "";
        string yazi = !ilk.Any(char.IsDigit) ? MarkaDuzelt(ilk, "", "", kesin: true) : "";
        if (yazi.Length == 0) yazi = KatalogAktarici.MarkaTahmin("", tum);
        if (yazi.Length == 0) yazi = MarkaMetinden(tum);
        var marka = onekMarka.Length > 0 && onekMarka != "OEZ" ? onekMarka
                  : yazi.Length > 0 ? yazi
                  : bilMarka.Length > 0 ? bilMarka
                  : KatalogAktarici.MarkaTahmin(kod);
        return (kod, marka);
    }

    // =====================================================================================================
    // Kodu çizimde yazmayan cihaz ("-F10" altında yalnız "C10A"): değer imzası ve ürün listesindeki benzeri
    sealed record DegerImza(string Aralik, HashSet<string> Akim, string Kar, HashSet<string> Volt, string MiliAmper)
    {
        public bool Var => Aralik.Length > 0 || Akim.Count > 0 || Volt.Count > 0 || MiliAmper.Length > 0;
        public override string ToString() =>
            Aralik.Length > 0 ? Aralik + " A" : Akim.Count > 0 ? Kar + string.Join("/", Akim) + "A" + (MiliAmper.Length > 0 ? " " + MiliAmper + "mA" : "")
            : MiliAmper.Length > 0 ? MiliAmper + "mA" : string.Join("/", Volt) + "V";
    }

    static string Sayi(string s) => double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d)
        ? d.ToString("0.###", CultureInfo.InvariantCulture) : s;

    // "C10A", "6A", "1-1,6A", "0,9…1,25 A", "25A 30mA", "24VDC", "24V 5A"
    static DegerImza Imza(string metin)
    {
        var n = " " + Katalog.Norm(metin) + " ";
        string aralik = "", ma = "", kar = "";
        var r = Regex.Match(n, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*A?\s*(?:-|…|\.\.\.?)\s*(\d+(?:[.,]\d+)?)\s*A(?![A-Z0-9])");
        if (r.Success) { aralik = Sayi(r.Groups[1].Value) + "-" + Sayi(r.Groups[2].Value); n = n.Remove(r.Index, r.Length).Insert(r.Index, " "); }
        var m = Regex.Match(n, @"(?<![\d.,])(\d+)\s*MA(?![A-Z0-9])");
        if (m.Success) { ma = m.Groups[1].Value; n = n.Remove(m.Index, m.Length).Insert(m.Index, " "); }
        var akim = new HashSet<string>();
        foreach (Match x in Regex.Matches(n, @"(?<![A-Z0-9.,/\-])([BCD])\s?(\d{1,3}(?:[.,]\d+)?)\s?A?(?![A-Z0-9.,])"))
        { akim.Add(Sayi(x.Groups[2].Value)); kar = x.Groups[1].Value; }
        foreach (Match x in Regex.Matches(n, @"(?<![A-Z0-9.,/])(\d+(?:[.,]\d+)?)\s?A(?![A-Z0-9])"))
            akim.Add(Sayi(x.Groups[1].Value));
        var volt = new HashSet<string>();
        foreach (Match x in Regex.Matches(n, @"(?<![A-Z0-9.,/])(\d+(?:[.,]\d+)?)\s?V(?:AC|DC|UC)?(?![A-Z0-9])"))
            volt.Add(Sayi(x.Groups[1].Value));
        return new(aralik, akim, kar, volt, ma);
    }

    // çizimdeki değer listedeki satırın değeriyle aynı mı (yalnız gerilim: röle, kontaktör, lamba)
    static bool DegerUyar(DegerImza c, DegerImza l, string kat)
    {
        if (c.Aralik.Length > 0) return l.Aralik == c.Aralik;
        if (c.Akim.Count > 0)
            return c.Akim.Overlaps(l.Akim) && (c.Kar.Length == 0 || l.Kar.Length == 0 || c.Kar == l.Kar)
                   && (c.MiliAmper.Length == 0 || l.MiliAmper == c.MiliAmper) && (c.Volt.Count == 0 || l.Volt.Count == 0 || c.Volt.Overlaps(l.Volt));
        if (c.MiliAmper.Length > 0) return l.MiliAmper == c.MiliAmper;
        return c.Volt.Count > 0 && kat is "röle" or "kontaktör" or "lamba" && c.Volt.Overlaps(l.Volt);
    }

    static string Onek(string bmk) => Regex.Match(Katalog.Norm(bmk).TrimStart('-'), @"^\d{0,3}([A-Z]+)\d").Groups[1].Value;

    // etiket önekinden cihaz türü (Akım: -F otomat, -K kontaktör, R röle, H lamba …); -Q ana şalter / kaçak akım / motor koruma olabilir
    static string OnekKategori(string onek) => onek switch
    {
        "F" or "FU" => "sigorta", "K" or "KM" => "kontaktör", "KA" or "R" => "röle", "H" or "HL" => "lamba", "S" or "SB" => "buton",
        "V" or "Y" or "YV" => "valf", "PSU" or "G" or "GS" or "TC" => "güç kaynağı", "EMI" or "Z" => "EMI filtre", "T" or "TR" => "trafo", _ => ""
    };

    // seri adı ile kodun arası: listede / katalogda bu seri tireyle yazılıyorsa ("800FM-LF3MX311") tire, yoksa boşluk
    static string SeriAyrac(string seri, Dictionary<string, (string Kod, string Marka, bool Liste)> bilinen) =>
        bilinen.Values.Any(v => v.Kod.StartsWith(seri + "-", StringComparison.OrdinalIgnoreCase)) ? "-" : " ";

    static int Adet(JsonObject c) => int.TryParse(J.Oku(c, "adet"), out var n) && n > 0 ? n : 1;

    /// <summary>
    /// Ürün listesindeki BMK alanının etiketleri: "F1-F3" → F1 F2 F3, "X31-32" → X31 X32, "R7-R11" (adet 2) → R7 R11, "X22 X37", "P1-P2-P3",
    /// "11R1-12R1". Etiket olmayan yazı ("CPU 1511-1 PN", "DI/DO") olduğu gibi kalır.
    /// </summary>
    static List<string> BmkAc(string bmk, int adet)
    {
        var t = Temizle(bmk);
        if (t.Length == 0) return new();
        var l = new List<string>();
        foreach (var p in Regex.Split(t, @"[\s,;]+").Where(x => x.Length > 0))
        {
            if (ModEtiketRe.IsMatch(Katalog.Norm(p).TrimStart('-'))) { l.Add(p); continue; }   // "DI2-1": modül etiketi, aralık değil
            var r = Regex.Match(p, @"^(-?)(\d{0,3}[A-Za-z]{1,4})(\d{1,3})-(?:-?\2)?(\d{1,3})$");
            if (r.Success && int.Parse(r.Groups[4].Value) < int.Parse(r.Groups[3].Value)) r = Match.Empty;
            if (r.Success)
            {
                string on = r.Groups[1].Value + r.Groups[2].Value;
                int a = int.Parse(r.Groups[3].Value), b = int.Parse(r.Groups[4].Value);
                if (b > a && b - a < 40 && !(adet == 2 && b - a + 1 > 2))
                    for (int i = a; i <= b; i++) l.Add(on + i);
                else { l.Add(on + a); l.Add(on + b); }
                continue;
            }
            var tp = p.TrimStart('-').Split('-');
            if (tp.Length > 1 && tp.All(x => BmkRe.IsMatch(Katalog.Norm(x)))) { l.AddRange(tp); continue; }
            l.Add(p);
        }
        if (l.Count > 1 && !l.All(x => BmkRe.IsMatch(Katalog.Norm(x).TrimStart('-')) || AdresRe.IsMatch(Katalog.Norm(x)))) return new() { t };
        return l;
    }

    /// <summary>
    /// Çizimde olup ürün listesinde olmayan malzemeleri <paramref name="cihazlar"/>'a ve <paramref name="parca"/>'ya ekler.
    /// Listede aynı kodun boşta kalan adedi (BMK'sı çizimde geçmeyen satır: "DRV" ×2, "MOTOR", "DI/DO", BMK'sız satır) çizimdeki
    /// malzemeyi karşılar, eklenmez. Kodu çizimde yazmayan cihaz ("C10A") yalnız listedeki benzeri (aynı tür ve değer) kabul edilerek alınır.
    /// Döner: eklenenler, uyarılar, benzeriyle alınan kodsuzlar, benzeri olmadığı için eklenmeyen kodsuzlar.
    /// </summary>
    static (List<JsonObject> Eklenen, List<string> Uyari, List<string> Benzerle, List<string> Eklenmeyen) CizimMalzemeleriEkle(List<Sayfa> sayfalar, List<JsonObject> cihazlar, Dictionary<string, JsonObject> parca)
    {
        var bilinen = new Dictionary<string, (string Kod, string Marka, bool Liste)>();
        foreach (var c in cihazlar)
        {
            // rakamsız tip yalnız kısa büyük harfli kodsa ("RCI", "PMT"); "SENSOR", "BUTON", marka adı değil
            var tip = J.Oku(c, "tip").Trim();
            var s = Sik(tip);
            if (s.Length < 3) continue;
            if (!tip.Any(char.IsDigit) && (s.Length > 8 || tip != tip.ToUpperInvariant() || tip.Contains(' ') || GenelSozcuk.IsMatch(s) || MarkaAdi(tip).Length > 0
                                           || Regex.IsMatch(s, @"^(SENSOR|BUTON|BUTTON|LAMBA|LAMP|VALF|VALVE|ROLE|RELAY|MOTOR|KABLO|CABLE|FAN|PRIZ|SOCKET|FILTRE|FILTER|KLEMENS|SIGORTA|PANO|SWITCH)\w*$")))
                continue;
            bilinen.TryAdd(s, (tip, J.Oku(c, "uretici"), true));
        }
        foreach (var u in Katalog.Urunler)
        {
            var s = Sik(u.Kod);
            if (s.Length >= 5) bilinen.TryAdd(s, (u.Kod, u.Marka, false));
        }
        // "DRV-1" ↔ "DRV1" aynı etiket
        string Anahtar(string b) => Regex.Replace(Katalog.Norm(b).TrimStart('-'), @"^([A-Z]{2,5})[-_ ](\d{1,3})$", "$1$2");
        // listedeki etiketler (aralıklar açılmış) ve çizimde geçen sözcükler (ürün listesi sayfaları hariç)
        var satirBmk = cihazlar.ToDictionary(c => c, c => BmkAc(J.Oku(c, "bmk"), Adet(c)).Select(Anahtar).ToList());
        var listeBmk = satirBmk.Values.SelectMany(x => x).ToHashSet();
        var cizimSoz = sayfalar.Where(x => x.Tur is "gc" or "gorsel").SelectMany(Govde).Select(k => Anahtar(k.T)).ToHashSet();
        var tumu = CizimMalzemeleri(sayfalar, bilinen);
        cizimSoz.UnionWith(tumu.Select(m => Anahtar(m.Bmk)));   // iki sözcük yazılmış etiketler ("DRV" "1") de çizimde var
        var bulunan = tumu.Where(m => m.Kod.Length > 0).ToList();
        var kodsuz = tumu.Where(m => m.Kod.Length == 0).ToList();

        // listede olmayan etiketler (etiket başına ilk görüldüğü yer)
        var yeni = new List<CizimMalzeme>();
        var gorulen = new HashSet<string>();
        foreach (var m in bulunan)
        {
            var a = Anahtar(m.Bmk);
            if (listeBmk.Contains(a) || !gorulen.Add(a)) continue;
            // sayfa önekli etiket ("2K1" ↔ "-K1", "Q2" ↔ "1Q2") ve kodu aynı: aynı cihaz
            static string Oneksiz(string x) => Regex.Replace(x, @"^\d+", "");
            if (satirBmk.Any(kv => Sik(J.Oku(kv.Key, "tip")) == Sik(m.Kod) && kv.Value.Any(v => Oneksiz(v) == Oneksiz(a)))) continue;
            yeni.Add(m);
        }
        // PLC modülü: son harf farkı (DVP16SP11T ↔ DVP16SP11R) ya da kısa yazım (DVP28SV ↔ DVP28SV11T) aynı modül sayılır, uyarılır
        static bool Benzer(string a, string b)
        {
            string x = Sik(a), y = Sik(b);
            if (Math.Min(x.Length, y.Length) >= 10 && (x.EndsWith(y) || y.EndsWith(x))) return true;   // "215-1AG40-0XB0" ↔ "6ES7215-1AG40-0XB0"
            if (!ModelRe.IsMatch(Katalog.Norm(a)) || !ModelRe.IsMatch(Katalog.Norm(b))) return false;
            return Uzaklik(x, y) <= 1 || Math.Min(x.Length, y.Length) >= 6 && (x.StartsWith(y) || y.StartsWith(x));
        }
        // Siemens modül ailesi (6ES752… S7-1500 dijital G/Ç): listedeki genel satır ("DI/DO" ×2) farklı kodla yazılmış olabilir
        static bool AyniAile(string a, string b)
        {
            string x = Sik(a), y = Sik(b);
            return x.Length >= 10 && y.Length >= 10 && x.StartsWith("6ES7") && x[..6] == y[..6];
        }
        // PLC modülü DI ve DO sayfalarında ayrı etiketle çizilir (CPU-DI1, DI2, CPU-DO1 …): kodun giriş / çıkış sayısına göre
        // kaç modül olduğu bulunur (DVP28SV11T 16 DI → iki DI sayfası bir modül; DVP16SP11T: DI3 + DO3 bir modül)
        var birimler = new List<List<CizimMalzeme>>();
        var modul = yeni.Where(m => ModEtiketRe.IsMatch(Anahtar(m.Bmk))).ToList();
        var listeKod = cihazlar.Select(c => Sik(J.Oku(c, "tip"))).Where(x => x.Length > 0).ToHashSet();
        // CPU sayfaları (CPU-DI1, CPU-DO2 …) tek CPU'dur; sayfalarda kod farklı yazılmış olabilir (A228P, CPU çıkış sayfasında DVP16SP11R).
        // CPU önekli etiketin kodunu taşıyan modül etiketi ("DI2" DVP28SV11T) de CPU'nun sayfasıdır.
        var cpuTum = bulunan.Where(m => ModEtiketRe.IsMatch(Anahtar(m.Bmk)) && Anahtar(m.Bmk).StartsWith("CPU")).ToList();
        var cpuKod = cpuTum.Select(m => Sik(m.Kod)).ToHashSet();
        var cpu = modul.Where(m => Anahtar(m.Bmk).StartsWith("CPU") || cpuKod.Contains(Sik(m.Kod))).ToList();
        List<CizimMalzeme>? cpuBirim = null;
        if (cpu.Count > 0)
        {
            var bas = cpu.OrderBy(m => listeKod.Contains(Sik(m.Kod)) ? 0 : cihazlar.Any(c => Benzer(J.Oku(c, "tip"), m.Kod)) ? 1 : ModelRe.IsMatch(Katalog.Norm(m.Kod)) ? 2 : 3).First();
            // ürün listesinde ayrı satırı olan başka kodlu CPU (aynı PDF'te ikinci makine: DVP14SS211T) kendi birimidir
            var ayri = cpu.Where(m => m != bas && Anahtar(m.Bmk).StartsWith("CPU") && Sik(m.Kod) != Sik(bas.Kod) && listeKod.Contains(Sik(m.Kod))).ToList();
            cpuBirim = new List<CizimMalzeme> { bas }.Concat(cpu.Where(m => m != bas && !ayri.Contains(m))).ToList();
            birimler.Add(cpuBirim);
            foreach (var g in ayri.GroupBy(m => Sik(m.Kod))) birimler.Add(g.ToList());
        }
        // listede CPU etiketiyle (CPU-DI1) yazılmış satır: CPU'nun diğer sayfaları onundur
        var cpuSatir = cihazlar.FirstOrDefault(c => satirBmk[c].Any(x => cpuTum.Any(y => Anahtar(y.Bmk) == x)));
        // diğer modüller: aynı ya da benzer kodlar bir küme
        var kumeler = new List<List<CizimMalzeme>>();
        foreach (var m in modul.Except(cpu))
        {
            var k = kumeler.FirstOrDefault(x => Sik(x[0].Kod) == Sik(m.Kod) || Benzer(x[0].Kod, m.Kod));
            if (k != null) k.Add(m); else kumeler.Add(new() { m });
        }
        foreach (var g in kumeler)
        {
            var nok = KatalogAktarici.PlcNoktalari(g.First().Kod);
            int SayfaBasina(string tur) { var x = Regex.Match(nok, @"(\d+) " + tur); return x.Success ? Math.Max(1, (int.Parse(x.Groups[1].Value) + 7) / 8) : 1; }
            var gir = g.Where(m => Regex.IsMatch(Anahtar(m.Bmk), @"DI[-_ ]?\d")).ToList();
            var cik = g.Where(m => !gir.Contains(m)).ToList();
            int adet = Math.Max(1, Math.Max((gir.Count + SayfaBasina("DI") - 1) / SayfaBasina("DI"), (cik.Count + SayfaBasina("DO") - 1) / SayfaBasina("DO")));
            for (int i = 0; i < adet; i++) birimler.Add(new());
            // etiketler modüllere sırayla dağıtılır (aynı numara aynı modüle)
            var sira = g.OrderBy(m => int.Parse(ModEtiketRe.Match(Anahtar(m.Bmk)).Groups[2].Value)).ToList();
            var numara = sira.Select(m => ModEtiketRe.Match(Anahtar(m.Bmk)).Groups[2].Value).Distinct().ToList();
            foreach (var m in sira)
            {
                int n = numara.IndexOf(ModEtiketRe.Match(Anahtar(m.Bmk)).Groups[2].Value);
                birimler[birimler.Count - adet + Math.Min(adet - 1, n * adet / Math.Max(1, numara.Count))].Add(m);
            }
        }
        birimler.RemoveAll(b => b.Count == 0);
        foreach (var m in yeni.Where(m => !ModEtiketRe.IsMatch(Anahtar(m.Bmk)))) birimler.Add(new() { m });

        // listede boşta kalan adet: etiketi çizimde geçmeyen satırlar. Etiket olmayan BMK ("CPU", "MOTOR", "DI/DO", "DRV") çizimde geçse de sayılmaz.
        static bool EtiketBicimi(string b) => BmkRe.IsMatch(b) || AdresRe.IsMatch(b);
        var bosta = cihazlar.ToDictionary(c => c, c => Math.Max(0, Adet(c) - satirBmk[c].Count(b => EtiketBicimi(b) && cizimSoz.Contains(b))));
        var eklenen = new List<JsonObject>();
        var uyari = new List<string>();
        foreach (var b in birimler)
        {
            var m = b[0];
            var sk = Sik(m.Kod);
            var etiketler = string.Join(", ", b.Select(x => x.Bmk));
            // aynı modülün sayfalarında farklı kod yazıyor (CPU çıkış sayfasında genişleme modülü kodu, "A228P")
            var farkli = b.Where(x => Sik(x.Kod) != sk).ToList();
            if (farkli.Count > 0)
                uyari.Add($"{string.Join(", ", farkli.Select(x => x.Bmk))} (s. {string.Join(", ", farkli.Select(x => SayfaNo(x.Sf)).Distinct())}): sayfada {string.Join(" / ", farkli.Select(x => x.Kod).Distinct())} yazıyor; aynı modül {m.Bmk} {m.Kod} sayıldı, kontrol edin.");
            bool modulMu = ModEtiketRe.IsMatch(Anahtar(m.Bmk));
            var kars = bosta.Keys.FirstOrDefault(c => bosta[c] > 0 && Sik(J.Oku(c, "tip")) == sk)
                       ?? bosta.Keys.FirstOrDefault(c => bosta[c] > 0 && Benzer(J.Oku(c, "tip"), m.Kod))
                       ?? (modulMu ? bosta.Keys.FirstOrDefault(c => bosta[c] > 0 && AyniAile(J.Oku(c, "tip"), m.Kod) && !satirBmk[c].Any(EtiketBicimi)) : null);
            bool ayniCpu = kars == null && b == cpuBirim && cpuSatir != null;
            if (ayniCpu) kars = cpuSatir;
            if (kars != null)
            {
                if (!ayniCpu) bosta[kars]--;
                if (J.Oku(kars, "bmk").Length == 0 && Adet(kars) == 1)
                {
                    kars["bmk"] = m.Bmk;
                    kars["not"] = Temizle(J.Oku(kars, "not") + $" BMK çizimden (s. {SayfaNo(m.Sf)})");
                }
                else kars["not"] = Temizle(J.Oku(kars, "not") + $" Çizimde: {etiketler} (s. {SayfaNo(m.Sf)})");
                foreach (var x in b) parca.TryAdd(x.Bmk, kars);
                // kısaltma farkı ("AS228P" ↔ "AS228P-A", "DVP28SV" ↔ "DVP28SV11T") uyarılmaz; harf farkı (DVP16SP11T ↔ DVP16SP11R) uyarılır
                var lk = Sik(J.Oku(kars, "tip"));
                if (lk != sk && !(Math.Min(lk.Length, sk.Length) >= 6 && (lk.StartsWith(sk) || sk.StartsWith(lk))))
                    uyari.Add($"{etiketler} (s. {SayfaNo(m.Sf)}): çizimde {m.Kod}, ürün listesinde {J.Oku(kars, "bmk")} {J.Oku(kars, "tip")} yazıyor; kontrol edin.");
                continue;
            }
            // aynı kod listede başka etiketle var ama o etiketin çizimdeki bloğunda bu kod yok: liste eski olabilir
            var baska = satirBmk.Keys.Where(c => Sik(J.Oku(c, "tip")) == sk && J.Oku(c, "bmk").Length > 0).ToList();
            if (baska.Count > 0 && baska.All(x => !bulunan.Any(y => satirBmk[x].Contains(Anahtar(y.Bmk)) && Sik(y.Kod) == sk)))
            {
                var bl = string.Join(", ", baska.Select(x => J.Oku(x, "bmk")));
                uyari.Add($"{etiketler} ({m.Marka} {m.Kod}, s. {SayfaNo(m.Sf)}) ürün listesinde yok; listede aynı malzeme {bl} BMK'sıyla var ama çizimde {bl} etiketinin yanında bu kod yazmıyor. Ürün listesi eski olabilir, kontrol edin.");
                foreach (var x in baska.Where(x => !J.Oku(x, "not").Contains("etiketinde bu kod yok")))
                    x["not"] = Temizle(J.Oku(x, "not") + $" Çizimde {J.Oku(x, "bmk")} etiketinde bu kod yok; aynı kod {m.Bmk} etiketinde (s. {SayfaNo(m.Sf)}). Ürün listesi eski olabilir.");
            }
            var c = new JsonObject
            {
                ["bmk"] = m.Bmk, ["yer"] = "", ["aciklama"] = m.Metin, ["uretici"] = m.Marka, ["tip"] = m.Kod,
                ["kart"] = "", ["adet"] = "1", ["sayfa"] = SayfaNo(m.Sf), ["not"] = $"Çizimden (s. {SayfaNo(m.Sf)}); ürün listesinde yok"
            };
            if (b.Count > 1) c["not"] = $"Çizimden ({etiketler}, s. {string.Join(", ", b.Select(x => SayfaNo(x.Sf)).Distinct())}); ürün listesinde yok";
            // listede aynı modülün tam kodu var ("AS16AM10N" → "AS16AM10N-A"): o yazılır
            var tam = satirBmk.Keys.FirstOrDefault(x => Sik(J.Oku(x, "tip")) is var lt && lt.Length > sk.Length && lt.StartsWith(sk) && Benzer(J.Oku(x, "tip"), m.Kod));
            if (tam != null)
            {
                c["tip"] = J.Oku(tam, "tip");
                if (m.Marka.Length == 0) c["uretici"] = J.Oku(tam, "uretici");
                c["kart"] = J.Oku(tam, "kart");
                sk = Sik(J.Oku(tam, "tip"));
            }
            var ku = sk.Length >= 4 ? Katalog.Urunler.FirstOrDefault(u => Sik(u.Kod) == sk) : null;
            if (ku is { Stok.Length: > 0 }) c["kart"] = ku.Stok;
            cihazlar.Add(c);
            foreach (var x in b) parca.TryAdd(x.Bmk, c);
            eklenen.Add(c);
        }

        // Kodu çizimde yazmayan cihazlar ("-F10" "C10A"): ürün listesinde aynı türde (etiket öneki ya da kategori) ve aynı değerde
        // kodlu bir satır varsa o kabul edilir (boşta adedi varsa ona sayılır, yoksa onun koduyla eklenir); yoksa eklenmez.
        var benzerle = new List<string>();
        var eklenmeyen = new List<string>();
        var kodluEtiket = bulunan.Select(m => Anahtar(m.Bmk)).ToHashSet();
        // listedeki satır: kodu ya da yalnız değeri yazılmış olabilir ("CAM SİGORTA 5*20" tip "6A"): benzeri odur
        var listeImza = satirBmk.Keys.Where(c => J.Oku(c, "tip").Length > 0 || J.Oku(c, "aciklama").Length > 0)
            .Select(c =>
            {
                var tip = J.Oku(c, "tip");
                var ku = Sik(tip).Length >= 4 ? Katalog.Urunler.FirstOrDefault(u => Sik(u.Kod) == Sik(tip)) : null;
                var sn = KatalogAktarici.Siniflandir("", J.Oku(c, "uretici"), J.Oku(c, "aciklama") + " " + tip);
                var im = Imza(string.Join(" ", J.Oku(c, "aciklama"), tip, sn?.Deger ?? "", ku?.Deger ?? ""));
                return (Satir: c, Imza: im, Kat: Kategori(c), Onekler: satirBmk[c].Select(Onek).Where(o => o.Length > 0).ToHashSet());
            }).Where(x => x.Imza.Var).ToList();
        var kodsuzGorulen = new HashSet<string>();
        foreach (var m in kodsuz)
        {
            var a = Anahtar(m.Bmk);
            if (listeBmk.Contains(a) || kodluEtiket.Contains(a) || gorulen.Contains(a) || !kodsuzGorulen.Add(a)) continue;
            static string Oneksiz(string x) => Regex.Replace(x, @"^\d+", "");
            if (listeBmk.Any(v => Oneksiz(v) == Oneksiz(a))) continue;   // "1F2" ↔ "F2": aynı cihaz olabilir
            var im = Imza(m.Metin);
            string on = Onek(m.Bmk), kat = KatalogAktarici.Siniflandir("", "", m.Metin)?.Kategori ?? "";
            if (kat.Length == 0) kat = OnekKategori(on);
            if (kat.Length == 0 && on == "Q" && im.Aralik.Length > 0) kat = "motor koruma";
            var aday = listeImza.Where(x => (x.Onekler.Contains(on) || kat.Length > 0 && x.Kat == kat) && DegerUyar(im, x.Imza, x.Kat.Length > 0 ? x.Kat : kat))
                .OrderByDescending(x => (x.Onekler.Contains(on) ? 2 : 0) + (kat.Length > 0 && x.Kat == kat ? 1 : 0))
                .ThenByDescending(x => listeImza.Where(y => Sik(J.Oku(y.Satir, "tip")) == Sik(J.Oku(x.Satir, "tip"))).Sum(y => Adet(y.Satir)))
                .Select(x => x.Satir).FirstOrDefault();
            if (aday == null) { eklenmeyen.Add($"{m.Bmk} ({im}, s. {SayfaNo(m.Sf)})"); continue; }
            string SatirAdi(JsonObject c) => (J.Oku(c, "bmk").Length > 0 ? J.Oku(c, "bmk") + " " : "listedeki ") + Temizle($"{J.Oku(c, "uretici")} {J.Oku(c, "tip")} {J.Oku(c, "aciklama")}");
            // aynı ürünün boşta adedi (BMK'sı çizimde geçmeyen satır) varsa ona sayılır
            var kars = bosta.Keys.FirstOrDefault(c => bosta[c] > 0 && Sik(J.Oku(c, "tip")) == Sik(J.Oku(aday, "tip")) && Katalog.Norm(J.Oku(c, "aciklama")) == Katalog.Norm(J.Oku(aday, "aciklama")));
            if (kars != null)
            {
                bosta[kars]--;
                var ad = SatirAdi(kars);
                if (J.Oku(kars, "bmk").Length == 0 && Adet(kars) == 1)
                {
                    kars["bmk"] = m.Bmk;
                    kars["not"] = Temizle(J.Oku(kars, "not") + $" BMK çizimden (s. {SayfaNo(m.Sf)}, {im})");
                }
                else kars["not"] = Temizle(J.Oku(kars, "not") + $" Çizimde: {m.Bmk} (s. {SayfaNo(m.Sf)})");
                parca.TryAdd(m.Bmk, kars);
                benzerle.Add($"{m.Bmk} ({im}) → {ad} satırına sayıldı");
                continue;
            }
            var y = new JsonObject
            {
                ["bmk"] = m.Bmk, ["yer"] = "", ["aciklama"] = J.Oku(aday, "aciklama").Length > 0 ? J.Oku(aday, "aciklama") : m.Metin,
                ["uretici"] = J.Oku(aday, "uretici"), ["tip"] = J.Oku(aday, "tip"), ["kart"] = J.Oku(aday, "kart"), ["adet"] = "1", ["sayfa"] = SayfaNo(m.Sf),
                ["not"] = $"Çizimden (s. {SayfaNo(m.Sf)}); çizimde kod yok ({im}), ürün listesindeki benzeri alındı: {SatirAdi(aday)}"
            };
            cihazlar.Add(y);
            parca.TryAdd(m.Bmk, y);
            eklenen.Add(y);
            benzerle.Add($"{m.Bmk} ({im}) → {SatirAdi(aday)}");
        }
        return (eklenen, uyari, benzerle, eklenmeyen);
    }

    static string SayfaNo(Sayfa s) => s.No.Length > 0 ? s.No : "s" + s.Sira;
}
