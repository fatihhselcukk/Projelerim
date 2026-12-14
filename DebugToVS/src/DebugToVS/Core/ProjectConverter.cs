using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Xml.Linq;
using ICSharpCode.Decompiler;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.CSharp.ProjectDecompiler;
using ICSharpCode.Decompiler.DebugInfo;
using ICSharpCode.Decompiler.Metadata;
using ICSharpCode.Decompiler.Solution;
using ICSharpCode.ILSpyX.PdbProvider;

namespace DebugToVS.Core;

public sealed class ConversionOptions
{
    public required string OutputDirectory { get; init; }
    public required string SolutionName { get; init; }
    /// <summary>Taramada bulunan tüm klasörler (seçili dosyaların klasörleri her durumda eklenir).</summary>
    public IReadOnlyCollection<string> InputDirectories { get; init; } = Array.Empty<string>();
    /// <summary>Kopyalanmayacak dosyalar (başlatıcı exe'ler, tek dosya paketleri — derlemede yeniden oluşurlar).</summary>
    public IReadOnlyCollection<string> ExcludedFiles { get; init; } = Array.Empty<string>();
    /// <summary>PDB varsa yerel değişken adlarını oradan al.</summary>
    public bool UsePdb { get; init; } = true;
    /// <summary>Yeni (SDK-style) .csproj biçimi; kapalıysa klasik biçim.</summary>
    public bool SdkStyleProject { get; init; } = true;
    /// <summary>Referans/yerel DLL'leri çözümdeki lib klasörüne kopyala ve projeleri oraya bağla.</summary>
    public bool CopyDependencies { get; init; } = true;
    /// <summary>Debug klasöründeki diğer dosya ve klasörleri de (Calib, Models, ayar dosyaları…) kopyala.</summary>
    public bool CopyRuntimeData { get; init; }
}

public sealed record ConvertedProject(string Name, string ProjectFile, AssemblyEntry Source, int ErrorCount)
{
    public bool IsApplication => Source.IsApplication;
    /// <summary>Tasarımcı düzenine ayrılan formlar / kontroller (X.cs + X.Designer.cs + X.resx).</summary>
    public IReadOnlyList<DesignerSplit> DesignerSplits { get; init; } = Array.Empty<DesignerSplit>();
    /// <summary>Çözüm dosyasında bu projeye eşlenen platform (AnyCPU, x86, x64…).</summary>
    public string SolutionPlatform { get; init; } = "AnyCPU";
    /// <summary>VS özel araçlarına bağlanan Properties sınıfları (Resources.resx → Resources.Designer.cs, Settings.settings → …).</summary>
    public IReadOnlyList<GeneratedClassFile> GeneratedClasses { get; init; } = Array.Empty<GeneratedClassFile>();
    /// <summary>.resx'ine bağlanamayan kaynak sınıfları → neden.</summary>
    public IReadOnlyDictionary<string, string> UnwiredResourceClasses { get; init; } = new Dictionary<string, string>();
    /// <summary>Gömülü kaynak dosyası → derlemedeki adı.</summary>
    public IReadOnlyDictionary<string, string> ResourceLogicalNames { get; init; } = new Dictionary<string, string>();
    /// <summary>Projenin özgün kök ad alanı; çıkarılamadıysa null (ILSpy'ın yazdığı kalır).</summary>
    public string? RootNamespace { get; init; }
    /// <summary>Proje düzeltmeleri sırasında çıkan, kullanıcının yapması gereken işler (yapılacaklar listesine eklenir).</summary>
    public List<string> Notes { get; } = new();
}

public sealed class ConversionResult
{
    public required string SolutionPath { get; init; }
    public List<ConvertedProject> Projects { get; } = new();
    public List<string> InputDirectories { get; } = new();
    public HashSet<string> ExcludedFiles { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public DependencyReport? Dependencies { get; set; }
    public bool RuntimeDataCopied { get; set; }
    public bool DependenciesCopied { get; set; }
    public int TotalErrors => Projects.Sum(p => p.ErrorCount);
    public TimeSpan Elapsed { get; set; }
    /// <summary>Tasarımcı kontrolünün çıkardığı "Yapmanız gerekenler" listesi (OKUBENI.md'ye de yazılır).</summary>
    public List<DesignerTodo> ToDo { get; } = new();
}

public readonly record struct ConversionProgress(int Done, int Total, string Text);

/// <summary>Seçilen .NET derlemelerini Visual Studio çözümüne (.sln + .csproj + .cs) çevirir.</summary>
public sealed class ProjectConverter
{
    public const string LibFolderName = "lib";

    readonly IProgress<string> log;
    readonly IProgress<ConversionProgress>? progress;

    public ProjectConverter(IProgress<string> log, IProgress<ConversionProgress>? progress = null)
    {
        this.log = log;
        this.progress = progress;
    }

    public ConversionResult Convert(IReadOnlyList<AssemblyEntry> selected, ConversionOptions o, CancellationToken ct)
    {
        var started = DateTime.Now;
        if (selected.Count == 0) throw new InvalidOperationException("Dönüştürülecek .NET dosyası seçilmedi.");
        Directory.CreateDirectory(o.OutputDirectory);

        var inputDirs = o.InputDirectories
            .Concat(selected.Select(e => Path.GetDirectoryName(e.FilePath)!))
            .Select(d => Path.GetFullPath(d).TrimEnd('\\'))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        string libDir = Path.Combine(o.OutputDirectory, LibFolderName);

        var result = new ConversionResult { SolutionPath = Path.Combine(o.OutputDirectory, Sanitize(o.SolutionName) + ".sln") };
        result.InputDirectories.AddRange(inputDirs);
        result.ExcludedFiles = BuildExcludeSet(selected, o.ExcludedFiles);
        result.RuntimeDataCopied = o.CopyRuntimeData;
        result.DependenciesCopied = o.CopyDependencies;

        // 0) Exe'ye gömülü (Costura) DLL'leri çıkar — ön kontrol ve decompiler da onları görsün diye önce
        var extraSearchDirs = new List<string>();
        var gacCopied = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        int embedded = selected.Sum(e => ExtractEmbeddedAssemblies(e, libDir));

        // Ön kontrol: eksik / yalnızca GAC'ta bulunan referanslar
        var deps = DependencyChecker.Check(selected, inputDirs, embedded > 0 ? new[] { libDir } : null);
        result.Dependencies = deps;
        foreach (var line in DependencyChecker.Describe(deps)) log.Report(line);

        // Derleme için gereken ama Debug klasöründe olmayan (yalnızca GAC'ta olan) DLL'ler lib\'e konur
        if (o.CopyDependencies)
            foreach (var g in deps.FromGac)
            {
                Directory.CreateDirectory(libDir);
                string dst = Path.Combine(libDir, Path.GetFileName(g.FilePath));
                File.Copy(g.FilePath, dst, true);
                gacCopied[g.Name] = dst;
                log.Report($"  GAC → lib\\: {Path.GetFileName(g.FilePath)}");
            }
        if (embedded > 0 || (o.CopyDependencies && deps.FromGac.Count > 0)) extraSearchDirs.Add(libDir);

        // 1) Kod çözme
        var slnProjects = new List<ProjectItem>();
        var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < selected.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            var entry = selected[i];
            string projName = UniqueName(Sanitize(entry.AssemblyName), usedNames);
            string projDir = Path.Combine(o.OutputDirectory, projName);
            Directory.CreateDirectory(projDir);

            log.Report($"▶ {entry.FileName} çözülüyor → {projName}\\");
            var converted = DecompileOne(entry, projName, projDir, inputDirs.Concat(extraSearchDirs).ToList(), o, i, selected.Count, slnProjects, ct);
            result.Projects.Add(converted);
            log.Report($"  ✓ {projName}.csproj yazıldı" + (converted.ErrorCount > 0 ? $" ({converted.ErrorCount} tip çözülemedi, ayrıntılar yukarıda)" : ""));
        }

        ct.ThrowIfCancellationRequested();
        log.Report("Çözüm dosyası yazılıyor (projeler arası referanslar bağlanıyor)…");
        SolutionCreator.WriteSolutionFile(result.SolutionPath, slnProjects);

        // 2) Bağımlılık ve veri kopyalama, proje düzeltmeleri
        if (o.CopyDependencies || o.CopyRuntimeData)
            CopyInputs(inputDirs, libDir, result.ExcludedFiles, o, ct);
        foreach (var p in result.Projects)
            PostProcessProject(p, inputDirs, o, libDir, gacCopied);
        if (!o.CopyRuntimeData && result.Projects.Any(p => p.IsApplication))
            log.Report("Not: çalışma verileri (ayar dosyaları, veri klasörleri…) kopyalanmadı. Programı VS'den F5 ile çalıştıracaksanız bu seçeneği açın.");

        // 3) Tasarımcı kontrolü: formların VS'de açılmasını engelleyebilecek durumlar → "Yapmanız gerekenler"
        try { result.ToDo.AddRange(DesignerChecker.Check(result)); }
        catch (Exception ex) { log.Report($"⚠ Tasarımcı kontrolü yapılamadı: {ex.Message}"); }
        log.Report(result.ToDo.Count == 0
            ? "Tasarımcı kontrolü: formların açılmasını engelleyecek bir durum bulunmadı."
            : $"Tasarımcı kontrolü: {result.ToDo.Count} madde 'Yapmanız gerekenler' listesine yazıldı (OKUBENI.md; liste işlem sonunda da gösterilir).");

        WriteReadme(o, result, selected);
        result.Elapsed = DateTime.Now - started;
        return result;
    }

    ConvertedProject DecompileOne(AssemblyEntry entry, string projName, string projDir, List<string> searchDirs,
        ConversionOptions o, int index, int count, List<ProjectItem> slnProjects, CancellationToken ct)
    {
        using var stream = new FileStream(entry.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var module = new PEFile(entry.FilePath, stream, PEStreamOptions.PrefetchEntireImage, MetadataReaderOptions.ApplyWindowsRuntimeProjections);

        string tfm = module.DetectTargetFrameworkId() ?? "";
        var resolver = new UniversalAssemblyResolver(entry.FilePath, false, tfm, module.DetectRuntimePack(),
            PEStreamOptions.PrefetchMetadata, MetadataReaderOptions.ApplyWindowsRuntimeProjections);
        foreach (var dir in searchDirs)
        {
            resolver.AddSearchDirectory(dir);
            foreach (var sub in DependencyChecker.SafeDirsRecursive(dir).Where(DependencyChecker.HasDll))
                resolver.AddSearchDirectory(sub);
        }

        var langVersion = ChooseLanguageVersion(tfm);
        log.Report(langVersion == LanguageVersion.CSharp7_3
            ? "  Dil sürümü: C# 7.3 (.NET Framework varsayılanı; 4.8'de bulunmayan yeni özellikler kullanılmaz)"
            : "  Dil sürümü: en güncel C#");

        var settings = new DecompilerSettings(langVersion)
        {
            ThrowOnAssemblyResolveErrors = false,
            UseSdkStyleProjectFormat = o.SdkStyleProject,
            UseNestedDirectoriesForNamespaces = false,
        };

        IDebugInfoProvider? debugInfo = o.UsePdb ? TryLoadPdb(module, entry) : null;

        // Klasik .csproj yalnızca .NET Framework içindir; .NET 5+/.NET Standard her zaman yeni biçimle yazılır.
        bool isNetFramework = tfm.Length == 0 || tfm.StartsWith(".NETFramework", StringComparison.OrdinalIgnoreCase);
        bool useSdk = o.SdkStyleProject || !isNetFramework;
        if (!o.SdkStyleProject && !isNetFramework)
            log.Report("  (Klasik .csproj biçimi .NET 5+/.NET Standard'ı desteklemez; bu proje yeni biçimle yazılıyor)");
        settings.UseSdkStyleProjectFormat = useSdk;
        IProjectFileWriter writer = useSdk && WholeProjectDecompiler.CanUseSdkStyleProjectFormat(module)
            ? ProjectFileWriterSdkStyle.Default
            : ProjectFileWriterDefault.Instance;
        if (useSdk && writer is ProjectFileWriterDefault)
            log.Report("  (Bu derleme yeni proje biçimini desteklemiyor, klasik .csproj kullanılıyor)");

        var decompiler = new ExtendedProjectDecompiler(settings, resolver, writer, resolver, debugInfo, module, entry.SatelliteAssemblies, log)
        {
            MaxDegreeOfParallelism = Environment.ProcessorCount,
            ProgressIndicator = new SyncProgress<DecompilationProgress>(p =>
            {
                if (p.TotalUnits > 0)
                {
                    // Genel ilerleme: her proje eşit pay alır.
                    int scaledTotal = count * 1000;
                    int scaledDone = index * 1000 + (int)(1000L * p.UnitsCompleted / p.TotalUnits);
                    progress?.Report(new ConversionProgress(scaledDone, scaledTotal, $"{entry.FileName}: {p.UnitsCompleted}/{p.TotalUnits} {p.Status}"));
                }
            }),
        };

        string projFile = Path.Combine(projDir, projName + ".csproj");
        ProjectId pid;
        using (var w = new StreamWriter(projFile, false, new System.Text.UTF8Encoding(true)))
            pid = decompiler.DecompileProject(module, projDir, w, ct);

        foreach (var err in decompiler.Errors.Take(20))
            log.Report($"  ⚠ {err.DecompiledEntity?.FullName ?? err.FileName}: {err.InnerException?.Message ?? err.Message}");
        if (decompiler.Errors.Count > 20)
            log.Report($"  ⚠ … ve {decompiler.Errors.Count - 20} hata daha");
        if (decompiler.XamlFiles > 0)
            log.Report($"  {decompiler.XamlFiles} XAML dosyası (WPF) geri oluşturuldu");
        if (decompiler.SatelliteResxFiles > 0)
            log.Report($"  {decompiler.SatelliteResxFiles} dil kaynağı (.resx) {entry.SatelliteAssemblies.Count} dil paketinden eklendi");

        slnProjects.Add(new ProjectItem(projFile, pid.PlatformName, pid.Guid, pid.TypeGuid));

        if (debugInfo is IDisposable d) d.Dispose();
        return new ConvertedProject(projName, projFile, entry, decompiler.Errors.Count)
        {
            DesignerSplits = decompiler.DesignerSplits.ToList(),
            SolutionPlatform = pid.PlatformName,
            GeneratedClasses = decompiler.GeneratedClasses.ToList(),
            UnwiredResourceClasses = new Dictionary<string, string>(decompiler.UnwiredResourceClasses),
            ResourceLogicalNames = new Dictionary<string, string>(decompiler.ResourceLogicalNames, StringComparer.OrdinalIgnoreCase),
            RootNamespace = decompiler.RootNamespace,
        };
    }

    /// <summary>
    /// .NET Framework / .NET Standard 2.0 için C# 7.3: bu çatılarda System.Index/Range, IsExternalInit gibi
    /// yeni dil özelliklerinin ihtiyaç duyduğu tipler yok; en yeni sürümle üretilen kod (ör. arr[^1]) derlenmez.
    /// </summary>
    static LanguageVersion ChooseLanguageVersion(string tfm)
    {
        if (tfm.StartsWith(".NETCoreApp", StringComparison.OrdinalIgnoreCase)) return LanguageVersion.Latest;
        if (tfm.StartsWith(".NETStandard", StringComparison.OrdinalIgnoreCase) && tfm.Contains("Version=v2.1")) return LanguageVersion.Latest;
        return LanguageVersion.CSharp7_3;
    }

    IDebugInfoProvider? TryLoadPdb(PEFile module, AssemblyEntry entry)
    {
        try
        {
            string pdb = Path.ChangeExtension(entry.FilePath, ".pdb");
            IDebugInfoProvider? info = File.Exists(pdb) ? DebugInfoUtils.FromFile(module, pdb) : DebugInfoUtils.LoadSymbols(module);
            if (info != null) log.Report($"  PDB kullanılıyor: {info.Description}");
            return info;
        }
        catch (Exception ex)
        {
            log.Report($"  PDB okunamadı, değişken adları otomatik verilecek ({ex.Message})");
            return null;
        }
    }

    /// <summary>
    /// Costura.Fody ile exe'ye gömülmüş .NET DLL'lerini lib\ klasörüne çıkarır; böylece derleme referansları bulunur.
    /// (costura32./costura64. yerel DLL'ler gerekmez: yeniden derlenen exe onları kaynak olarak taşımaya devam eder.)
    /// </summary>
    int ExtractEmbeddedAssemblies(AssemblyEntry entry, string libDir)
    {
        if (entry.EmbeddedAssemblies.Count == 0) return 0;
        int n = 0;
        using var fs = new FileStream(entry.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var pe = new PEReader(fs);
        var md = pe.GetMetadataReader();
        foreach (var h in md.ManifestResources)
        {
            var res = md.GetManifestResource(h);
            string name = md.GetString(res.Name);
            if (!res.Implementation.IsNil || !name.StartsWith("costura.", StringComparison.OrdinalIgnoreCase)) continue;
            bool compressed = name.EndsWith(".compressed", StringComparison.OrdinalIgnoreCase);
            string inner = name["costura.".Length..];
            if (compressed) inner = inner[..^".compressed".Length];
            if (!inner.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) continue;

            try
            {
                byte[] data = ReadEmbedded(pe, res);
                if (compressed)
                {
                    using var input = new DeflateStream(new MemoryStream(data), CompressionMode.Decompress);
                    using var ms = new MemoryStream();
                    input.CopyTo(ms);
                    data = ms.ToArray();
                }
                // Costura adları küçük harfe çevirir; gerçek derleme adını meta veriden al
                string fileName = inner;
                try
                {
                    using var peInner = new PEReader(new MemoryStream(data));
                    if (peInner.HasMetadata)
                    {
                        var mdi = peInner.GetMetadataReader();
                        if (mdi.IsAssembly) fileName = mdi.GetString(mdi.GetAssemblyDefinition().Name) + ".dll";
                    }
                }
                catch { }
                Directory.CreateDirectory(libDir);
                File.WriteAllBytes(Path.Combine(libDir, fileName), data);
                n++;
            }
            catch (Exception ex)
            {
                log.Report($"  ⚠ Gömülü DLL çıkarılamadı: {name} ({ex.Message})");
            }
        }
        if (n > 0) log.Report($"  {entry.FileName}: {n} gömülü DLL (Costura) lib\\ klasörüne çıkarıldı");
        return n;
    }

    static byte[] ReadEmbedded(PEReader pe, ManifestResource res)
    {
        var dir = pe.PEHeaders.CorHeader!.ResourcesDirectory;
        var reader = pe.GetSectionData(dir.RelativeVirtualAddress + (int)res.Offset).GetReader();
        int length = reader.ReadInt32();
        return reader.ReadBytes(length);
    }

    // ---------------------------------------------------------------- kopyalama

    /// <summary>
    /// Kaynak koddan yeniden derlenecek dosyalar lib\'e kopyalanmaz: dönüştürülen derlemelerin kendisi ve yan dosyaları,
    /// dil paketleri, .NET 5+ başlatıcı/çalışma zamanı dosyaları ve ayrıca verilen dosyalar.
    /// </summary>
    public static HashSet<string> BuildExcludeSet(IEnumerable<AssemblyEntry> selected, IEnumerable<string>? extra = null)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in selected)
        {
            set.Add(e.FilePath);
            set.Add(Path.ChangeExtension(e.FilePath, ".pdb"));
            set.Add(Path.ChangeExtension(e.FilePath, ".xml"));
            set.Add(e.FilePath + ".config");
            set.Add(e.FilePath + ".manifest");
            foreach (var s in e.SatelliteAssemblies) set.Add(s);
            if (e.IsApplication && e.FilePath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                set.Add(Path.ChangeExtension(e.FilePath, ".exe"));
                set.Add(Path.ChangeExtension(e.FilePath, ".runtimeconfig.json"));
                set.Add(Path.ChangeExtension(e.FilePath, ".deps.json"));
            }
        }
        if (extra != null)
            foreach (var x in extra)
            {
                set.Add(x);
                set.Add(Path.ChangeExtension(x, ".pdb")); // başlatıcı / paketin sembolleri de yeniden üretilir
            }
        return set;
    }

    /// <summary>Girdi klasörlerinin içeriğini tek bir lib\ klasöründe birleştirir (çıktıda exe'nin yanına aynı düzende gelir).</summary>
    void CopyInputs(List<string> inputDirs, string libDir, HashSet<string> exclude, ConversionOptions o, CancellationToken ct)
    {
        long bytes = 0; int files = 0, skipped = 0;
        var written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var src in inputDirs)
        {
            log.Report($"Dosyalar kopyalanıyor: {src} → {LibFolderName}\\");
            foreach (var (f, isDependency) in EnumerateCopyCandidates(src, exclude))
            {
                ct.ThrowIfCancellationRequested();
                if (!(isDependency ? o.CopyDependencies : o.CopyRuntimeData)) continue;
                string dst = Path.Combine(libDir, Path.GetRelativePath(src, f));
                if (!written.Add(dst)) { skipped++; continue; } // aynı ad iki klasörde: ilk gelen kalır
                bytes += CopyFile(f, dst, ref files);
            }
        }
        log.Report($"  {files} dosya kopyalandı ({bytes / 1024.0 / 1024.0:N1} MB)" + (skipped > 0 ? $", {skipped} aynı adlı dosya atlandı" : ""));
    }

    /// <summary>
    /// Debug klasöründeki dosyaları "bağımlılık" (DLL'ler, yan dosyaları, DLL içeren alt klasörler — derlemek için gerekli)
    /// ve "çalışma verisi" (diğer dosyalar ve klasörler: ayarlar, veri, modeller… — yalnızca çalıştırmak için) olarak ayırır.
    /// </summary>
    public static IEnumerable<(string File, bool IsDependency)> EnumerateCopyCandidates(string src, HashSet<string> exclude)
    {
        foreach (var f in SafeFiles(src))
        {
            if (exclude.Contains(f)) continue;
            yield return (f, f.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) || IsDllSidecar(f, src));
        }
        foreach (var sub in SafeDirs(src))
        {
            var all = SafeFilesRecursive(sub);
            bool hasDll = all.Any(f => f.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) && !exclude.Contains(f));
            foreach (var f in all)
                if (!exclude.Contains(f)) yield return (f, hasDll);
        }
    }

    /// <summary>Arayüzde göstermek için: kopyalanacak bağımlılık ve çalışma verisi boyutları ile veri klasörlerinin adları.</summary>
    public static (long DependencyBytes, long DataBytes, List<string> DataFolders) EstimateCopySizes(IEnumerable<string> inputDirs, HashSet<string> exclude)
    {
        long dep = 0, data = 0;
        var folders = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var dir in inputDirs)
            foreach (var (f, isDep) in EnumerateCopyCandidates(dir, exclude))
            {
                long len = 0;
                try { len = new FileInfo(f).Length; } catch { }
                if (isDep) dep += len;
                else
                {
                    data += len;
                    string rel = Path.GetRelativePath(dir, f);
                    int slash = rel.IndexOf('\\');
                    if (slash > 0) folders.Add(rel[..slash]);
                }
            }
        return (dep, data, folders.ToList());
    }

    /// <summary>X.dll.config, X.pdb, X.xml gibi bir DLL'e ait yan dosyalar.</summary>
    static bool IsDllSidecar(string file, string dir)
    {
        string name = Path.GetFileName(file);
        if (name.EndsWith(".dll.config", StringComparison.OrdinalIgnoreCase)) return true;
        string ext = Path.GetExtension(name).ToLowerInvariant();
        if (ext is ".pdb" or ".xml")
            return File.Exists(Path.Combine(dir, Path.GetFileNameWithoutExtension(name) + ".dll"));
        return false;
    }

    static long CopyFile(string src, string dst, ref int count)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
        var fi = new FileInfo(src);
        var di = new FileInfo(dst);
        if (!di.Exists || di.Length != fi.Length || di.LastWriteTimeUtc != fi.LastWriteTimeUtc)
            File.Copy(src, dst, true);
        count++;
        return fi.Length;
    }

    // ---------------------------------------------------------------- proje düzeltmeleri

    // ILSpy'ın yazdığı çok eski .NET Framework sürümleri (1.0–3.5) güncel Visual Studio'da derlenmez.
    static readonly Dictionary<string, string> OldSdkFrameworks = new(StringComparer.OrdinalIgnoreCase)
    { ["net10"] = "net48", ["net11"] = "net48", ["net20"] = "net48", ["net30"] = "net48", ["net35"] = "net48" };
    static readonly HashSet<string> OldClassicFrameworks = new(StringComparer.OrdinalIgnoreCase)
    { "v1.0", "v1.1", "v2.0", "v3.0", "v3.5" };

    /// <summary>
    /// Oluşan .csproj'u Visual Studio'da sorunsuz açılıp derlenecek hale getirir: eski çatıları yükseltir, .NET 5+ uygulamasının
    /// çıktı tipini düzeltir, HintPath'leri lib\ klasörüne göreli bağlar, GAC'tan kopyalanan referansları bağlar ve
    /// uygulama projelerinde lib\ içeriğinin çıktı klasörüne kopyalanmasını sağlar (F5 ile çalışsın diye).
    /// </summary>
    void PostProcessProject(ConvertedProject p, List<string> inputDirs, ConversionOptions o, string libDir, Dictionary<string, string> gacCopied)
    {
        var doc = XDocument.Load(p.ProjectFile);
        var root = doc.Root!;
        XNamespace ns = root.Name.Namespace;
        bool sdkStyle = root.Attribute("Sdk") != null;
        string projDir = Path.GetDirectoryName(p.ProjectFile)!;

        // 1) Eski çatıları yükselt
        foreach (var tf in root.Descendants(ns + "TargetFramework"))
            if (OldSdkFrameworks.TryGetValue(tf.Value.Trim(), out var newTf))
            {
                log.Report($"  {p.Name}: hedef çatı {tf.Value} → {newTf} yükseltildi (eski sürüm güncel VS'de derlenmez)");
                tf.Value = newTf;
            }
        foreach (var tfv in root.Descendants(ns + "TargetFrameworkVersion"))
            if (OldClassicFrameworks.Contains(tfv.Value.Trim()))
            {
                log.Report($"  {p.Name}: hedef çatı {tfv.Value} → v4.8 yükseltildi (eski sürüm güncel VS'de derlenmez)");
                tfv.Value = "v4.8";
            }

        // 2) .NET 5+ uygulaması .dll olarak dağıtılır; ILSpy bunu "Library" yazar → çalıştırılabilir yap
        if (p.IsApplication)
            foreach (var ot in root.Descendants(ns + "OutputType").Where(x => x.Value.Trim().Equals("Library", StringComparison.OrdinalIgnoreCase)))
            {
                ot.Value = p.Source.GuiSubsystem || root.Descendants(ns + "UseWindowsForms").Any() || root.Descendants(ns + "UseWPF").Any() ? "WinExe" : "Exe";
                log.Report($"  {p.Name}: çıktı tipi Library → {ot.Value} (uygulama olarak derlensin)");
            }

        // 3) app.config: ILSpy var olmayan "X.exe.config" adıyla tanımsız bir "ApplicationConfig" öğesi yazar.
        //    Onu kaldır; SDK-style app.config'i kendisi bulur, klasik projeye açıkça "None" olarak ekle.
        foreach (var ac in root.Descendants(ns + "ApplicationConfig").ToList())
        {
            var parent = ac.Parent;
            ac.Remove();
            if (parent != null && !parent.HasElements) parent.Remove();
        }
        string? appConfig = Directory.EnumerateFiles(projDir, "app.config").FirstOrDefault();
        if (!sdkStyle && appConfig != null
            && !root.Descendants().Any(e => string.Equals((string?)e.Attribute("Include"), Path.GetFileName(appConfig), StringComparison.OrdinalIgnoreCase)))
            root.Add(new XElement(ns + "ItemGroup", new XElement(ns + "None", new XAttribute("Include", Path.GetFileName(appConfig)))));

        // 3b) Klasik WPF projesi: XAML derleyicisi bu çatı referanslarını şart koşar (yoksa MC6000)
        if (!sdkStyle && root.Descendants().Any(e => e.Name.LocalName is "Page" or "ApplicationDefinition"))
        {
            var refGroup = root.Descendants(ns + "Reference").FirstOrDefault()?.Parent;
            if (refGroup == null) { refGroup = new XElement(ns + "ItemGroup"); root.Add(refGroup); }
            foreach (var wpfRef in new[] { "WindowsBase", "PresentationCore", "PresentationFramework", "System.Xaml" })
                if (!root.Descendants(ns + "Reference").Any(r => ((string?)r.Attribute("Include") ?? "").Split(',')[0].Trim().Equals(wpfRef, StringComparison.OrdinalIgnoreCase)))
                {
                    refGroup.Add(new XElement(ns + "Reference", new XAttribute("Include", wpfRef)));
                    log.Report($"  {p.Name}: WPF için gerekli '{wpfRef}' referansı eklendi");
                }
        }

        // 3b2) SDK-style projede platform bildirimi: çözüm projeyi "Debug|x64" gibi bir platformla eşler, ama SDK projesi
        //      varsayılan olarak yalnızca AnyCPU bildirir. VS bu eşlemeyi tanımaz ("bilinmeyen proje yapılandırma
        //      eşlemeleri"), derlenmiş çıktıyı bulamaz ve form tasarımcısı projenin kendi tiplerini yükleyemez.
        if (sdkStyle && !p.SolutionPlatform.Replace(" ", "").Equals("AnyCPU", StringComparison.OrdinalIgnoreCase)
            && !root.Descendants(ns + "Platforms").Any())
        {
            var firstGroup = root.Elements(ns + "PropertyGroup").FirstOrDefault();
            if (firstGroup == null) { firstGroup = new XElement(ns + "PropertyGroup"); root.AddFirst(firstGroup); }
            firstGroup.Add(new XElement(ns + "Platforms", p.SolutionPlatform));
        }

        // 3c) WinForms tasarımcısı: X.cs'e SubType (Form/UserControl/Component), X.Designer.cs ve X.resx'e DependentUpon.
        //     Böylece Solution Explorer'da form simgesiyle görünür, çift tıklanınca tasarımcıda açılır.
        var editor = new ProjectItemEditor(root, ns, sdkStyle);
        if (p.DesignerSplits.Count > 0)
            ApplyDesignerItems(editor, projDir, p);

        // 3d) Kök ad alanı ve Properties\Resources.resx / Settings.settings'in VS özel araçlarına bağlanması
        string rootNamespace = ApplyRootNamespace(root, ns, sdkStyle, editor, p);
        if (p.GeneratedClasses.Count > 0)
            ApplyGeneratedItems(editor, projDir, p, rootNamespace);

        // 4) HintPath'ler: girdi klasöründekiler lib\'e, çıktı klasöründekiler (gömülü/GAC'tan çıkarılan) göreli yola
        int changed = 0;
        string outPrefix = Path.GetFullPath(o.OutputDirectory).TrimEnd('\\') + "\\";
        foreach (var hint in root.Descendants(ns + "HintPath").ToList())
        {
            string raw = hint.Value.Trim();
            string full;
            try { full = Path.GetFullPath(Path.IsPathRooted(raw) ? raw : Path.Combine(projDir, raw)); } catch { continue; }

            string? target = null;
            if (o.CopyDependencies)
                foreach (var dir in inputDirs)
                    if (full.StartsWith(dir + "\\", StringComparison.OrdinalIgnoreCase))
                    {
                        string t = Path.Combine(libDir, Path.GetRelativePath(dir, full));
                        if (File.Exists(t)) target = t;
                        break;
                    }
            if (target == null && full.StartsWith(outPrefix, StringComparison.OrdinalIgnoreCase) && Path.IsPathRooted(raw))
                target = full;
            if (target != null)
            {
                hint.Value = Path.GetRelativePath(projDir, target);
                changed++;
            }
        }

        // 5) Yalnızca GAC'ta olup lib\'e kopyalanan üretici kütüphaneleri: HintPath'siz referansları bağla
        if (gacCopied.Count > 0)
            foreach (var reference in root.Descendants(ns + "Reference").Where(r => !r.Elements(ns + "HintPath").Any()).ToList())
            {
                string refName = ((string?)reference.Attribute("Include") ?? "").Split(',')[0].Trim();
                if (!gacCopied.TryGetValue(refName, out var candidate)) continue;
                if (File.Exists(candidate))
                {
                    reference.Add(new XElement(ns + "HintPath", Path.GetRelativePath(projDir, candidate)));
                    changed++;
                }
            }

        // 6) Kaynak üreticileri (source generator) kapat: üreticilerin çıktısı derlenmiş koda gömülüdür ve
        //    decompile edilen kodda zaten vardır; yeniden üretilirse "aynı tip/üye iki kez" hataları çıkar
        //    (ör. .NET WinForms ApplicationConfiguration, GeneratedRegex, LibraryImport, JSON kaynak üretimi).
        root.Add(new XComment(" DebugToVS: decompile edilen kod kaynak üreticilerin çıktısını zaten içerir; tekrar üretilip çakışmasın diye kapatılır "));
        root.Add(new XElement(ns + "Target",
            new XAttribute("Name", "DebugToVS_DisableSourceGenerators"),
            new XAttribute("BeforeTargets", "CoreCompile"),
            new XElement(ns + "ItemGroup",
                new XElement(ns + "Analyzer", new XAttribute("Remove", "@(Analyzer)")))));

        // 7) Uygulama projesi: lib\ içeriği (yerel DLL'ler, veri, ayarlar…) çıktı klasörüne aynı düzende kopyalansın
        if (p.IsApplication && Directory.Exists(libDir) && (o.CopyDependencies || o.CopyRuntimeData))
        {
            string relLib = Path.GetRelativePath(projDir, libDir);
            root.Add(new XComment(" DebugToVS: orijinal Debug klasöründen kopyalanan bağımlılık ve çalışma dosyaları (lib\\) derlemede çıktı klasörüne kopyalanır "));
            root.Add(new XElement(ns + "ItemGroup",
                new XElement(ns + "None",
                    new XAttribute("Include", relLib + "\\**\\*"),
                    new XElement(ns + "Link", "%(RecursiveDir)%(Filename)%(Extension)"),
                    new XElement(ns + "CopyToOutputDirectory", "PreserveNewest"),
                    new XElement(ns + "Visible", "false"))));
        }

        doc.Save(p.ProjectFile);
        if (changed > 0) log.Report($"  {p.Name}: {changed} referans lib\\ klasörüne bağlandı");

        FixKnownSourceIssues(p, projDir);
    }

    /// <summary>.csproj öğesini bulur ya da ekler (SDK biçiminde "Update", klasikte "Include") ve öğe metadata'sını yazar.</summary>
    sealed class ProjectItemEditor(XElement root, XNamespace ns, bool sdkStyle)
    {
        XElement? group;

        public XElement Item(string itemType, string path)
        {
            var el = root.Descendants(ns + itemType).FirstOrDefault(e =>
                SameProjectPath((string?)e.Attribute("Include") ?? (string?)e.Attribute("Update"), path));
            if (el != null) return el;
            if (group == null) { group = new XElement(ns + "ItemGroup"); root.Add(group); }
            el = new XElement(ns + itemType, new XAttribute(sdkStyle ? "Update" : "Include", path));
            group.Add(el);
            return el;
        }

        /// <summary>Metadata'yı yazar. ILSpy bazı öğelerde metadata'yı öznitelik olarak yazar (Generator="…"); öyleyse o güncellenir.</summary>
        public void Meta(XElement el, string name, string value)
        {
            if (el.Attribute(name) is { } attribute) { attribute.Value = value; return; }
            var child = el.Element(ns + name);
            if (child == null) el.Add(new XElement(ns + name, value)); else child.Value = value;
        }

        public void RemoveMeta(XElement el, string name)
        {
            el.Attribute(name)?.Remove();
            el.Element(ns + name)?.Remove();
        }
    }

    /// <summary>Tasarımcı dosya üçlüsünü .csproj'da birbirine bağlar (öğe varsa günceller, yoksa ekler).</summary>
    void ApplyDesignerItems(ProjectItemEditor editor, string projDir, ConvertedProject p)
    {
        int missing = 0;
        foreach (var s in p.DesignerSplits)
        {
            if (!File.Exists(Path.Combine(projDir, s.MainFile))) { missing++; continue; }
            string mainName = Path.GetFileName(s.MainFile);
            editor.Meta(editor.Item("Compile", s.MainFile), "SubType", s.SubType);
            editor.Meta(editor.Item("Compile", s.DesignerFile), "DependentUpon", mainName);
            if (s.ResxFile == null) continue;

            var resx = editor.Item("EmbeddedResource", s.ResxFile);
            editor.Meta(resx, "DependentUpon", mainName);
            editor.Meta(resx, "LogicalName", s.LogicalName);
            // Formun dil paketleri (X.tr.resx …) da aynı forma bağlanır; derlemedeki adları X.tr.resources
            foreach (var (cultureFile, culture) in CultureSiblings(projDir, s.ResxFile))
            {
                var item = editor.Item("EmbeddedResource", cultureFile);
                editor.Meta(item, "DependentUpon", mainName);
                editor.Meta(item, "LogicalName", s.LogicalName[..^".resources".Length] + "." + culture + ".resources");
            }
        }
        if (missing > 0)
            log.Report($"  ⚠ {p.Name}: {missing} formun ana dosyası beklenen yerde değil, tasarımcı bağlantısı eklenemedi");
    }

    /// <summary>X.resx'in yanındaki dil dosyaları (X.tr.resx, X.en-US.resx …): proje klasörüne göreli yol + kültür adı.</summary>
    static IEnumerable<(string File, string Culture)> CultureSiblings(string projDir, string resxFile)
    {
        string dir = Path.GetDirectoryName(resxFile) ?? "";
        string baseName = Path.GetFileNameWithoutExtension(resxFile);
        string fullDir = Path.Combine(projDir, dir);
        if (!Directory.Exists(fullDir)) yield break;
        foreach (var file in Directory.EnumerateFiles(fullDir, baseName + ".*.resx"))
        {
            string culture = Path.GetFileNameWithoutExtension(file)[(baseName.Length + 1)..];
            if (IsCultureName(culture)) yield return (Path.Combine(dir, Path.GetFileName(file)), culture);
        }
    }

    /// <summary>
    /// RootNamespace'i projenin özgün kök ad alanına çeker (gerekçe: ExtendedProjectDecompiler.RootNamespace). Önce bütün
    /// gömülü kaynakların adları LogicalName ile sabitlenir; böylece değişiklik derlemedeki kaynak adlarını etkilemez.
    /// Geçerli kök ad alanını döndürür.
    /// </summary>
    string ApplyRootNamespace(XElement root, XNamespace ns, bool sdkStyle, ProjectItemEditor editor, ConvertedProject p)
    {
        var element = root.Descendants(ns + "RootNamespace").FirstOrDefault();
        string current = element?.Value.Trim()
            ?? (sdkStyle ? root.Descendants(ns + "AssemblyName").FirstOrDefault()?.Value.Trim() ?? Path.GetFileNameWithoutExtension(p.ProjectFile) : "");
        if (p.RootNamespace == null || p.RootNamespace == current) return current;

        foreach (var (file, logicalName) in p.ResourceLogicalNames)
            editor.Meta(editor.Item("EmbeddedResource", file), "LogicalName", logicalName);
        if (element == null)
        {
            var group = root.Elements(ns + "PropertyGroup").FirstOrDefault();
            if (group == null) { group = new XElement(ns + "PropertyGroup"); root.AddFirst(group); }
            group.Add(element = new XElement(ns + "RootNamespace"));
        }
        element.Value = p.RootNamespace;
        log.Report($"  {p.Name}: RootNamespace = {(p.RootNamespace.Length > 0 ? p.RootNamespace : "(boş)")} — VS, Properties kaynaklarını yeniden üretirken "
            + "doğru ad alanını kullansın diye; kaynak adları LogicalName ile sabitlendi");
        return p.RootNamespace;
    }

    /// <summary>
    /// Properties\Resources.resx ve Settings.settings'i VS'nin özel araçlarına bağlar (Generator / LastGenOutput / DependentUpon),
    /// tıpkı VS'nin yeni projede yazdığı gibi. Form tasarımcısı "Properties.Resources.Resim" gibi başvuruları ancak bu
    /// bağlantıyla çözebilir; yoksa "'X.Properties.Resources' türünde 'Resim' adını taşıyan bir özellik yok" hatası verir.
    /// </summary>
    void ApplyGeneratedItems(ProjectItemEditor editor, string projDir, ConvertedProject p, string rootNamespace)
    {
        var wired = new List<string>();
        foreach (var g in p.GeneratedClasses)
        {
            if (!File.Exists(Path.Combine(projDir, g.SourceFile)) || !File.Exists(Path.Combine(projDir, g.CodeFile))) continue;
            bool isResources = g.Kind == "Resources";
            string folder = Path.GetDirectoryName(g.SourceFile) ?? "";
            string codeName = Path.GetFileName(g.CodeFile);

            // VS'nin yeniden üretirken kullanacağı ad alanı "RootNamespace.Klasör"; sınıfınkinden farklıysa sabitlenir
            string expected = string.Join(".", new[] { rootNamespace, folder.Replace('\\', '.') }.Where(s => s.Length > 0));
            bool namespaceDiffers = expected != g.Namespace;

            var source = editor.Item(isResources ? "EmbeddedResource" : "None", g.SourceFile);
            editor.Meta(source, "Generator", g.Generator);
            editor.Meta(source, "LastGenOutput", codeName);
            if (namespaceDiffers) editor.Meta(source, "CustomToolNamespace", g.Namespace);
            else editor.RemoveMeta(source, "CustomToolNamespace");
            var code = editor.Item("Compile", g.CodeFile);
            editor.Meta(code, "AutoGen", "True");
            editor.Meta(code, isResources ? "DesignTime" : "DesignTimeSharedInput", "True");
            editor.Meta(code, "DependentUpon", Path.GetFileName(g.SourceFile));
            wired.Add($"{g.SourceFile} → {g.Generator}");

            if (!isResources || g.LogicalName == null) continue;
            editor.Meta(source, "LogicalName", g.LogicalName);
            string resourceBase = g.LogicalName[..^".resources".Length];
            // Dil dosyaları (Resources.tr.resx …) özel araçsız kalır; derlemedeki adları X.tr.resources
            foreach (var (cultureFile, culture) in CultureSiblings(projDir, g.SourceFile))
            {
                var item = editor.Item("EmbeddedResource", cultureFile);
                editor.Meta(item, "LogicalName", resourceBase + "." + culture + ".resources");
                editor.RemoveMeta(item, "Generator");
                editor.RemoveMeta(item, "LastGenOutput");
            }
            if (namespaceDiffers)
                p.Notes.Add($"`{g.SourceFile}` dosyasını VS'de düzenlerseniz (resim/metin eklemek gibi) VS `{codeName}` dosyasını yeniden üretir. "
                    + $"Ardından o dosyadaki `new ResourceManager(\"…\")` satırında kaynak adının `{resourceBase}` olduğunu kontrol edin; "
                    + "farklıysa düzeltin, yoksa program çalışırken resimleri / metinleri bulamaz.");
        }
        if (wired.Count > 0)
            log.Report($"  {p.Name}: Properties dosyaları VS özel araçlarına bağlandı: {string.Join(", ", wired)}");
    }

    static bool SameProjectPath(string? a, string b) =>
        a != null && string.Equals(a.Replace('/', '\\'), b.Replace('/', '\\'), StringComparison.OrdinalIgnoreCase);

    static bool IsCultureName(string name)
    {
        try { return !string.IsNullOrEmpty(System.Globalization.CultureInfo.GetCultureInfo(name, predefinedOnly: true).Name); }
        catch (System.Globalization.CultureNotFoundException) { return false; }
    }

    /// <summary>Decompiler çıktısında bilinen, derlemeyi bozan küçük kalıpları düzeltir.</summary>
    void FixKnownSourceIssues(ConvertedProject p, string projDir)
    {
        int fixedFiles = 0;
        foreach (var file in Directory.EnumerateFiles(projDir, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Contains("\\obj\\") || file.Contains("\\bin\\")) continue;
            string text = File.ReadAllText(file);
            string original = text;

            // Gömülü COM (Embed Interop Types, ör. Excel) olay arayüzleri: [TypeIdentifier(...)] + [ComImport] var ama [Guid] yok
            // → CS0596. Bu arayüzler boştur; [ComImport] kaldırılınca derlenir ve davranış değişmez.
            if (text.Contains("[TypeIdentifier(\"") && text.Contains("[ComImport]") && !text.Contains("[Guid("))
                text = text.Replace("[ComImport]\r\n", "").Replace("[ComImport]\n", "");

            if (text != original)
            {
                File.WriteAllText(file, text, new System.Text.UTF8Encoding(true));
                fixedFiles++;
            }
        }
        if (fixedFiles > 0)
            log.Report($"  {p.Name}: {fixedFiles} dosyada bilinen derleme sorunu otomatik düzeltildi (gömülü COM arayüzleri)");
    }

    void WriteReadme(ConversionOptions o, ConversionResult r, IReadOnlyList<AssemblyEntry> selected)
    {
        var lines = new List<string>
        {
            $"# {o.SolutionName}",
            "",
            $"Bu çözüm **DebugToVS** ile {DateTime.Now:dd.MM.yyyy HH:mm} tarihinde derlenmiş dosyalardan geri oluşturuldu.",
            "",
            "## Kaynak dosyalar",
        };
        foreach (var e in selected)
            lines.Add($"- `{e.FilePath}` — {e.AssemblyName} {e.Version}, {e.TargetFramework}, {e.Platform}, PDB: {e.PdbText}");
        if (r.Dependencies != null)
        {
            lines.Add("");
            lines.Add("## Ön kontrol");
            lines.AddRange(DependencyChecker.Describe(r.Dependencies).Select(l => "- " + l.Trim()));
        }
        lines.Add("");
        lines.Add("## Yapmanız gerekenler");
        if (r.ToDo.Count == 0)
            lines.Add("- Tasarımcı kontrolünde ek bir iş çıkmadı; formlar Visual Studio'da doğrudan açılabilir.");
        foreach (var t in r.ToDo)
        {
            lines.Add("- " + t.Text);
            lines.AddRange(t.Items.Select(i => "  - " + i));
        }
        lines.Add("");
        lines.Add("## Bilmeniz gerekenler");
        lines.Add("- Kod derlenmiş IL'den geri çevrildi: yorumlar, `#region`'lar ve bazı özgün biçimlendirmeler geri gelmez.");
        lines.Add("- PDB varsa yerel değişken adları korunur; yoksa `num`, `text` gibi otomatik adlar verilir.");
        lines.Add("- WinForms formları Visual Studio düzenindedir: `X.cs` (sizin kodunuz) + `X.Designer.cs` (`InitializeComponent`, kontroller) + `X.resx`. "
            + "`Properties\\Resources.resx` ve `Settings.settings` VS'nin özel araçlarına bağlıdır. WPF ekranları .xaml olarak geri oluşturulur.");
        lines.Add($"- `{LibFolderName}\\` klasörü orijinal Debug klasöründeki bağımlılıkları içerir; uygulama projesi bunları derlerken çıktı klasörüne kopyalar.");
        if (!r.RuntimeDataCopied)
            lines.Add("- Çalışma verileri (ayar/veri klasörleri) kopyalanmadı; programı F5 ile çalıştırmak için orijinal klasörden tamamlayın.");
        if (r.TotalErrors > 0)
            lines.Add($"- {r.TotalErrors} tip tam çözülemedi; ilgili dosyalarda hata yorumu bulunur.");
        // BOM'lu UTF-8: BOM'suz dosyayı bazı düzenleyiciler (Not Defteri'nin eski sürümleri, VS'nin bazı ayarları) Türkçe karakterleri bozarak açar
        File.WriteAllLines(Path.Combine(o.OutputDirectory, "OKUBENI.md"), lines, new System.Text.UTF8Encoding(true));
    }

    // ---------------------------------------------------------------- yardımcılar

    static string Sanitize(string name)
    {
        var bad = Path.GetInvalidFileNameChars();
        var s = new string(name.Select(c => bad.Contains(c) ? '_' : c).ToArray()).Trim();
        return string.IsNullOrEmpty(s) ? "Proje" : s;
    }

    static string UniqueName(string name, HashSet<string> used)
    {
        string n = name; int k = 2;
        while (!used.Add(n)) n = $"{name}_{k++}";
        return n;
    }

    static string[] SafeFiles(string dir) { try { return Directory.GetFiles(dir); } catch { return Array.Empty<string>(); } }
    static string[] SafeDirs(string dir) { try { return Directory.GetDirectories(dir); } catch { return Array.Empty<string>(); } }
    static string[] SafeFilesRecursive(string dir) { try { return Directory.GetFiles(dir, "*", SearchOption.AllDirectories); } catch { return Array.Empty<string>(); } }

    /// <summary>Progress&lt;T&gt; gibi ama SynchronizationContext'e bağlı değil (arka plan iş parçacığından güvenli).</summary>
    sealed class SyncProgress<T>(Action<T> handler) : IProgress<T>
    {
        public void Report(T value) => handler(value);
    }
}
