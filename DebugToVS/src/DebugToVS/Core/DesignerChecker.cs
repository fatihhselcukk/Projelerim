namespace DebugToVS.Core;

/// <summary>Yapılacaklar listesinin bir maddesi: açıklama + (varsa) ilgili formlar / dosyalar.</summary>
public sealed record DesignerTodo(string Text, IReadOnlyList<string> Items);

/// <summary>
/// Dönüştürmeden sonra formların Visual Studio tasarımcısında açılmasını engelleyebilecek durumları bulur ve
/// kullanıcıya "Yapmanız gerekenler" listesi olarak verir (log + OKUBENI.md). Programın derlenip çalışmasını
/// etkileyen bir şey değildir; yalnızca tasarımcıyla ilgilidir.
/// </summary>
public static class DesignerChecker
{
    public static List<DesignerTodo> Check(ConversionResult r)
    {
        var todo = new List<DesignerTodo>();
        var solutionAssemblies = r.Projects.Select(p => p.Source.AssemblyName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var p in r.Projects)
        {
            string prefix = r.Projects.Count > 1 ? p.Name + ": " : "";

            // 1) Formların kullandığı ama .resx'ine bağlanamayan kaynak sınıfı (Properties.Resources…)
            foreach (var group in p.DesignerSplits
                         .SelectMany(s => s.StaticTypes.Where(p.UnwiredResourceClasses.ContainsKey).Select(t => (Split: s, Type: t)))
                         .GroupBy(x => x.Type))
            {
                string type = group.Key;
                todo.Add(new DesignerTodo(
                    $"{prefix}`{type}` kaynak sınıfı .resx dosyasına bağlanamadı ({p.UnwiredResourceClasses[type]}). Onu kullanan şu formlarda "
                    + $"tasarımcı \"'{type}' türünde '…' adını taşıyan bir özellik yok\" hatası verebilir; program yine derlenir ve çalışır:",
                    group.Select(x => x.Split.MainFile).Distinct().ToList()));
            }

            // 2) Bu çözümde tanımlı kontrol / taban form kullanan formlar: tasarımcı onları derlenmiş çıktıdan yükler
            var needsBuild = new List<string>();
            foreach (var s in p.DesignerSplits)
            {
                var types = s.ProjectTypes
                    .Concat(s.ExternalTypes.Where(e => solutionAssemblies.Contains(e.Value)).Select(e => $"{ShortName(e.Key)} ({e.Value})"))
                    .ToList();
                if (types.Count > 0) needsBuild.Add($"{s.MainFile}: {string.Join(", ", types)}");
            }
            if (needsBuild.Count > 0)
                todo.Add(new DesignerTodo(
                    $"{prefix}Formları tasarımcıda açmadan önce çözümü bir kez derleyin (Build > Build Solution). Şu formlar bu çözümde tanımlı "
                    + "kontrolleri / taban sınıfları kullanıyor; VS bunları derlenmiş çıktıdan yükler, derlemeden açarsanız tasarımcı "
                    + "\"tip bulunamadı\" hatası verir:",
                    needsBuild));

            // 3) InitializeComponent'te tasarımcının okuyamadığı kod
            var unsupported = p.DesignerSplits.Where(s => s.UnsupportedCode.Count > 0)
                .Select(s => $"{s.DesignerFile}: {string.Join(", ", s.UnsupportedCode)}").ToList();
            if (unsupported.Count > 0)
                todo.Add(new DesignerTodo(
                    $"{prefix}Şu formların InitializeComponent'inde tasarımcının okuyamadığı kod var. Program derlenir ve çalışır; ama tasarımcı "
                    + "bu formlarda hata verirse ilgili satırları InitializeComponent'ten çıkarıp formun kurucusuna, InitializeComponent() "
                    + "çağrısının arkasına taşıyın:",
                    unsupported));

            // 4) Kendi .resx'ini okuyan ama .resx'i bulunamayan formlar
            var noResx = p.DesignerSplits.Where(s => s.UsesComponentResources && s.ResxFile == null).Select(s => s.MainFile).ToList();
            if (noResx.Count > 0)
                todo.Add(new DesignerTodo(
                    $"{prefix}Şu formlar kendi .resx kaynaklarını kullanıyor ama derlemede karşılığı bulunamadı; tasarımcı resimleri / metinleri gösteremeyebilir:",
                    noResx));

            // 5) Proje düzeltmeleri sırasında çıkan notlar
            foreach (var note in p.Notes)
                todo.Add(new DesignerTodo(prefix + note, Array.Empty<string>()));
        }
        return todo;
    }

    /// <summary>
    /// Log için: her maddenin en fazla <paramref name="maxItems"/> alt satırı gösterilir (tamamı OKUBENI.md'de). Uzun açıklamalar
    /// <paramref name="width"/> karakterde bölünür; günlük kutusu satır kaydırmadığı için yoksa sağ kenarda kesilir.
    /// </summary>
    public static IEnumerable<string> Describe(IReadOnlyList<DesignerTodo> todo, int maxItems = 8, int width = 110)
    {
        if (todo.Count == 0) yield break;
        yield return $"══════ Yapmanız gerekenler ({todo.Count} madde, tamamı OKUBENI.md'de)";
        int n = 0;
        foreach (var t in todo)
        {
            foreach (var line in Wrap($"{++n}) {t.Text}", width, "   ")) yield return line;
            foreach (var item in t.Items.Take(maxItems)) yield return "   - " + item;
            if (t.Items.Count > maxItems) yield return $"   … ve {t.Items.Count - maxItems} tane daha";
        }
    }

    static IEnumerable<string> Wrap(string text, int width, string indent)
    {
        var line = new System.Text.StringBuilder();
        bool empty = true; // satırda henüz kelime yok (yalnızca girinti)
        foreach (var word in text.Split(' '))
        {
            if (!empty && line.Length + 1 + word.Length > width)
            {
                yield return line.ToString();
                line.Clear().Append(indent);
                empty = true;
            }
            if (!empty) line.Append(' ');
            line.Append(word);
            empty = false;
        }
        if (!empty) yield return line.ToString();
    }

    static string ShortName(string fullName)
    {
        int dot = fullName.LastIndexOf('.');
        return dot >= 0 ? fullName[(dot + 1)..] : fullName;
    }
}
