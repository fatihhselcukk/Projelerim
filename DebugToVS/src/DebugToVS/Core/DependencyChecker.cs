using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using ICSharpCode.Decompiler.Metadata;

namespace DebugToVS.Core;

public sealed record MissingReference(string Name, string Version, string ReferencedBy);
public sealed record GacReference(string Name, string FilePath, string ReferencedBy);
public sealed record MissingNative(string Module, string ReferencedBy);

public sealed class DependencyReport
{
    /// <summary>Hiçbir yerde bulunamayan .NET referansları — derleme hatası verir.</summary>
    public List<MissingReference> Missing { get; } = new();
    /// <summary>Yalnızca bu bilgisayarın GAC'ında bulunan üretici kütüphaneleri — çözümle birlikte taşınmaları gerekir.</summary>
    public List<GacReference> FromGac { get; } = new();
    /// <summary>P/Invoke ile çağrılan ama bulunamayan yerel DLL'ler — çalışma zamanında hata verebilir.</summary>
    public List<MissingNative> MissingNatives { get; } = new();
    public int CheckedReferences { get; set; }

    public bool IsClean => Missing.Count == 0 && MissingNatives.Count == 0;
}

/// <summary>Dönüştürmeden önce: seçilen derlemelerin ihtiyaç duyduğu her dosya mevcut mu?</summary>
public static class DependencyChecker
{
    // Microsoft / .NET çatısının ortak anahtar belirteçleri: GAC'ta bulunsa da her makinede vardır.
    static readonly HashSet<string> FrameworkTokens = new(StringComparer.OrdinalIgnoreCase)
    {
        "b77a5c561934e089", "b03f5f7f11d50a3a", "31bf3856ad364e35", "cc7b13ffcd2ddd51", "adb9793829ddae60", "7cec85d7bea7798e", "71e9bce111e9429c",
    };

    public static DependencyReport Check(IEnumerable<AssemblyEntry> selected, IReadOnlyCollection<string> searchDirs, IEnumerable<string>? extraDirs = null)
    {
        var report = new DependencyReport();
        var allDirs = searchDirs.Concat(extraDirs ?? Enumerable.Empty<string>()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var dirsWithSubs = allDirs
            .Concat(allDirs.SelectMany(SafeDirsRecursive).Where(HasDll))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var seenMissing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenGac = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenNative = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var selectedNames = selected.Select(s => s.AssemblyName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        // Exe'ye gömülü (Costura) DLL'ler eksik sayılmaz: dönüştürmede çıkarılır
        // "costura.newtonsoft.json.dll.compressed" → "newtonsoft.json"
        var embeddedNames = selected.SelectMany(s => s.EmbeddedAssemblies)
            .Select(n => n.Replace(".compressed", "", StringComparison.OrdinalIgnoreCase))
            .Select(n => n[(n.IndexOf('.') + 1)..])
            .Select(n => n.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) ? n[..^4] : n)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in selected)
        {
            try
            {
                using var stream = new FileStream(entry.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var module = new PEFile(entry.FilePath, stream, PEStreamOptions.PrefetchMetadata, MetadataReaderOptions.None);
                var resolver = new UniversalAssemblyResolver(entry.FilePath, false, module.DetectTargetFrameworkId() ?? "", module.DetectRuntimePack(),
                    PEStreamOptions.PrefetchMetadata, MetadataReaderOptions.None);
                foreach (var d in dirsWithSubs) resolver.AddSearchDirectory(d);

                // 1) .NET referansları
                foreach (var r in module.AssemblyReferences)
                {
                    report.CheckedReferences++;
                    if (selectedNames.Contains(r.Name)) continue; // o da dönüştürülüyor → ProjectReference olacak
                    string? file = null;
                    try { file = resolver.FindAssemblyFile(r); } catch { }
                    if (file == null)
                    {
                        if (embeddedNames.Contains(r.Name)) continue;
                        if (seenMissing.Add(r.Name)) report.Missing.Add(new MissingReference(r.Name, r.Version?.ToString() ?? "", entry.FileName));
                        continue;
                    }
                    if (IsGacPath(file) && !FrameworkTokens.Contains(GacToken(file)) && seenGac.Add(r.Name))
                        report.FromGac.Add(new GacReference(r.Name, file, entry.FileName));
                }

                // 2) P/Invoke ile çağrılan yerel DLL'ler
                var md = module.Metadata;
                int rows = md.GetTableRowCount(TableIndex.ModuleRef);
                for (int i = 1; i <= rows; i++)
                {
                    string mod = md.GetString(md.GetModuleReference(MetadataTokens.ModuleReferenceHandle(i)).Name);
                    if (string.IsNullOrWhiteSpace(mod) || IsIgnoredNative(mod)) continue;
                    if (!NativeExists(mod, dirsWithSubs) && seenNative.Add(mod))
                        report.MissingNatives.Add(new MissingNative(mod, entry.FileName));
                }
            }
            catch
            {
                // okunamayan derleme: dönüştürme sırasında ayrıca raporlanır
            }
        }
        return report;
    }

    public static IEnumerable<string> Describe(DependencyReport r)
    {
        if (r.IsClean && r.FromGac.Count == 0)
        {
            yield return $"✔ Ön kontrol: {r.CheckedReferences} referansın hepsi bulundu, eksik dosya yok.";
            yield break;
        }
        yield return $"Ön kontrol: {r.CheckedReferences} referans incelendi.";
        foreach (var m in r.Missing)
            yield return $"  ✗ EKSİK .NET DLL: {m.Name} {m.Version} ({m.ReferencedBy} kullanıyor) — bu DLL'i Debug klasörüne ekleyin, yoksa derleme hata verir.";
        foreach (var g in r.FromGac)
            yield return $"  ℹ {g.Name} yalnızca bu bilgisayarın GAC'ında var ({g.ReferencedBy} kullanıyor) — çözümün lib\\ klasörüne kopyalanacak.";
        foreach (var n in r.MissingNatives)
            yield return $"  ⚠ Yerel DLL bulunamadı: {n.Module} ({n.ReferencedBy} çağırıyor) — derleme etkilenmez ama program çalışırken gerekebilir.";
    }

    static bool IsGacPath(string path) =>
        path.Contains("\\assembly\\GAC", StringComparison.OrdinalIgnoreCase);

    /// <summary>...\GAC_MSIL\Ad\v4.0_1.2.3.4__b77a5c561934e089\Ad.dll → b77a5c561934e089</summary>
    static string GacToken(string path)
    {
        string dir = Path.GetFileName(Path.GetDirectoryName(path) ?? "") ?? "";
        int i = dir.LastIndexOf("__", StringComparison.Ordinal);
        return i >= 0 ? dir[(i + 2)..] : "";
    }

    static bool IsIgnoredNative(string module)
    {
        string m = module.ToLowerInvariant();
        return m.StartsWith("api-ms-") || m.StartsWith("ext-ms-") || m is "__internal" or "libc" or "libdl" or "libsystem" or "libobjc"
               || m.StartsWith("libc.") || m.StartsWith("/") || m.EndsWith(".so") || m.EndsWith(".dylib");
    }

    static bool NativeExists(string module, List<string> dirs)
    {
        var names = new List<string> { module };
        if (!Path.HasExtension(module) || !module.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) names.Add(module + ".dll");
        string sys = Environment.SystemDirectory;
        string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var probe = dirs.Concat(new[] { sys, Path.Combine(win, "SysWOW64"), win })
                        .Concat((Environment.GetEnvironmentVariable("PATH") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries));
        foreach (var d in probe)
            foreach (var n in names)
            {
                try { if (File.Exists(Path.Combine(d, n))) return true; } catch { }
            }
        return false;
    }

    internal static IEnumerable<string> SafeDirsRecursive(string dir)
    {
        try { return Directory.GetDirectories(dir, "*", SearchOption.AllDirectories); }
        catch { return Array.Empty<string>(); }
    }

    internal static bool HasDll(string dir)
    {
        try { return Directory.EnumerateFiles(dir, "*.dll").Any(); }
        catch { return false; }
    }
}
