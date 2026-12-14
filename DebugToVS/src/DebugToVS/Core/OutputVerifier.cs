namespace DebugToVS.Core;

public sealed record VerificationResult(int OriginalFiles, int Present, List<string> Missing, List<string> MissingDataFolders);

/// <summary>
/// Orijinal Debug klasöründeki her dosyanın, yeniden derlenen çıktıda da bulunup bulunmadığını kontrol eder
/// ("hiçbir dosya eksik kalmasın" doğrulaması).
/// </summary>
public static class OutputVerifier
{
    // Derleme ortamına ait, ürünün parçası olmayan dosyalar
    static readonly string[] IgnoredSuffixes = { ".vshost.exe", ".vshost.exe.config", ".vshost.exe.manifest", ".InstallLog", ".InstallState", ".lastcodeanalysissucceeded" };

    public static VerificationResult Compare(IEnumerable<string> originalDirs, string outputDir, IEnumerable<string> ignoredFiles)
    {
        var ignored = new HashSet<string>(ignoredFiles, StringComparer.OrdinalIgnoreCase);
        var missing = new List<string>();
        int total = 0, present = 0;
        foreach (var dir in originalDirs.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            string[] files;
            try { files = Directory.GetFiles(dir, "*", SearchOption.AllDirectories); } catch { continue; }
            foreach (var f in files)
            {
                if (ignored.Contains(f) || IgnoredSuffixes.Any(s => f.EndsWith(s, StringComparison.OrdinalIgnoreCase))) continue;
                string rel = Path.GetRelativePath(dir, f);
                total++;
                if (File.Exists(Path.Combine(outputDir, rel))) present++;
                else missing.Add(rel);
            }
        }
        var dataFolders = missing.Where(m => m.Contains('\\')).Select(m => m[..m.IndexOf('\\')])
                                 .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
        return new VerificationResult(total, present, missing, dataFolders);
    }

    /// <summary>Derleme sonrası: her uygulama projesinin çıktı klasörünü orijinal klasörle karşılaştırır.</summary>
    public static IEnumerable<string> VerifyBuild(ConversionResult r, BuildResult b)
    {
        foreach (var app in r.Projects.Where(p => p.IsApplication))
        {
            if (!b.Outputs.TryGetValue(app.Name, out var outFile))
            {
                yield return $"  ({app.Name} çıktı klasörü bulunamadı, dosya karşılaştırması atlandı)";
                continue;
            }
            string outDir = Path.GetDirectoryName(outFile)!;
            var v = Compare(r.InputDirectories, outDir, Array.Empty<string>());
            yield return $"Çıktı: {outDir}";
            foreach (var line in Describe(v, r.RuntimeDataCopied && r.DependenciesCopied)) yield return line;
        }
        foreach (var line in VerifyResources(r, b)) yield return line;
    }

    /// <summary>
    /// Orijinal derlemedeki gömülü kaynakların (form .resx'leri, resimler, metinler, XAML…) adları yeni derlemede de var mı.
    /// Ad aynı değilse program çalışırken kaynağı bulamaz. Costura kaynakları hariç: o DLL'ler lib\'e çıkarılıp dosya olarak gelir.
    /// </summary>
    public static IEnumerable<string> VerifyResources(ConversionResult r, BuildResult b)
    {
        int total = 0;
        var missing = new List<string>();
        foreach (var p in r.Projects)
        {
            if (!b.Outputs.TryGetValue(p.Name, out var outFile) || !File.Exists(outFile)) continue;
            var original = ReadResourceNames(p.Source.FilePath).Where(n => !n.StartsWith("costura.", StringComparison.OrdinalIgnoreCase)).ToList();
            var rebuilt = ReadResourceNames(outFile).ToHashSet(StringComparer.Ordinal);
            total += original.Count;
            missing.AddRange(original.Where(n => !rebuilt.Contains(n)).Select(n => $"{p.Name}: {n}"));

            // Dil paketleri (tr\X.resources.dll …): içlerindeki adlar da aynı olmalı, yoksa çeviri yerine varsayılan dil görünür
            string outDir = Path.GetDirectoryName(outFile)!;
            foreach (var sat in p.Source.SatelliteAssemblies)
            {
                string culture = Path.GetFileName(Path.GetDirectoryName(sat)!)!;
                string rebuiltSat = Path.Combine(outDir, culture, Path.GetFileName(sat));
                var satOriginal = ReadResourceNames(sat);
                var satRebuilt = ReadResourceNames(rebuiltSat).ToHashSet(StringComparer.Ordinal);
                total += satOriginal.Count;
                missing.AddRange(satOriginal.Where(n => !satRebuilt.Contains(n)).Select(n => $"{p.Name} ({culture}): {n}"));
            }
        }
        if (total == 0) yield break;
        if (missing.Count == 0)
        {
            yield return $"✔ Gömülü kaynaklar: orijinaldeki {total} kaynağın tamamı yeni derlemede aynı adla var.";
            yield break;
        }
        yield return $"⚠ Gömülü kaynaklar: {total} kaynaktan {missing.Count} tanesi yeni derlemede yok (program çalışırken bulamayabilir):";
        foreach (var m in missing.Take(15)) yield return "  - " + m;
        if (missing.Count > 15) yield return $"  … ve {missing.Count - 15} kaynak daha";
    }

    static List<string> ReadResourceNames(string path)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var pe = new System.Reflection.PortableExecutable.PEReader(fs);
            if (!pe.HasMetadata) return new();
            var md = System.Reflection.Metadata.PEReaderExtensions.GetMetadataReader(pe);
            return md.ManifestResources.Select(h => md.GetString(md.GetManifestResource(h).Name)).ToList();
        }
        catch { return new(); }
    }

    public static IEnumerable<string> Describe(VerificationResult v, bool runtimeDataCopied)
    {
        if (v.Missing.Count == 0)
        {
            yield return $"✔ Dosya karşılaştırması: orijinal klasördeki {v.OriginalFiles} dosyanın tamamı yeni derleme çıktısında var.";
            yield break;
        }
        yield return $"⚠ Dosya karşılaştırması: {v.OriginalFiles} dosyadan {v.Present} tanesi yeni çıktıda var, {v.Missing.Count} eksik"
                     + (runtimeDataCopied ? "." : " (çalışma verileri kopyalanmadığı için beklenen bir durum).");
        if (v.MissingDataFolders.Count > 0)
            yield return "  Eksik klasörler: " + string.Join(", ", v.MissingDataFolders.Take(15)) + (v.MissingDataFolders.Count > 15 ? "…" : "");
        foreach (var m in v.Missing.Where(m => !m.Contains('\\')).Take(15))
            yield return "  - " + m;
        int topLevel = v.Missing.Count(m => !m.Contains('\\'));
        if (topLevel > 15) yield return $"  … ve {topLevel - 15} dosya daha";
        if (!runtimeDataCopied)
            yield return "  Hepsinin gelmesi için 'Çalışma verilerini de kopyala' seçeneğini açıp yeniden dönüştürün.";
    }
}
