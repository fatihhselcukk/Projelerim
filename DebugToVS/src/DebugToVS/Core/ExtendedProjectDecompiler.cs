using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Xml.Linq;
using ICSharpCode.BamlDecompiler;
using ICSharpCode.Decompiler;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.CSharp.OutputVisitor;
using ICSharpCode.Decompiler.CSharp.ProjectDecompiler;
using ICSharpCode.Decompiler.DebugInfo;
using ICSharpCode.Decompiler.Disassembler;
using ICSharpCode.Decompiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using ICSharpCode.Decompiler.Util;
using Syntax = ICSharpCode.Decompiler.CSharp.Syntax;

namespace DebugToVS.Core;

/// <summary>WinForms tasarımcısı için ayrılan dosya üçlüsü (proje klasörüne göreli yollar).</summary>
public sealed record DesignerSplit(string TypeName, string MainFile, string DesignerFile, string? ResxFile, string SubType, string LogicalName)
{
    /// <summary>Bu projede tanımlı olup InitializeComponent'te oluşturulan tipler ve taban sınıf (tasarımcı bunları derlenmiş çıktıdan yükler).</summary>
    public IReadOnlyList<string> ProjectTypes { get; init; } = Array.Empty<string>();
    /// <summary>InitializeComponent'te oluşturulan, başka derlemelerdeki tipler ve taban sınıf: tip adı → derleme adı.</summary>
    public IReadOnlyDictionary<string, string> ExternalTypes { get; init; } = new Dictionary<string, string>();
    /// <summary>InitializeComponent'te statik üyesi kullanılan, bu projedeki tipler (ör. X.Properties.Resources).</summary>
    public IReadOnlyList<string> StaticTypes { get; init; } = Array.Empty<string>();
    /// <summary>InitializeComponent'te tasarımcının okuyamadığı kod: lambda, döngü, formun kendi metot çağrıları…</summary>
    public IReadOnlyList<string> UnsupportedCode { get; init; } = Array.Empty<string>();
    /// <summary>InitializeComponent formun kendi .resx'ini (ComponentResourceManager) okuyor mu.</summary>
    public bool UsesComponentResources { get; init; }
}

/// <summary>
/// VS'nin özel aracının (custom tool) ürettiği sınıf ve kaynağı: Properties\Resources.resx → Resources.Designer.cs,
/// Properties\Settings.settings → Settings.Designer.cs. Kind: "Resources" veya "Settings". Yollar proje klasörüne görelidir.
/// </summary>
public sealed record GeneratedClassFile(string Kind, string TypeName, string Namespace, string CodeFile, string SourceFile, string Generator, string? LogicalName);

/// <summary>
/// ILSpy'ın proje çözücüsüne üç şey ekler:
///  1) WPF: derlenmiş .baml kaynaklarını okunabilir .xaml dosyalarına geri çevirir (Page / ApplicationDefinition),
///     XAML derleyicisinin yeniden üreteceği üyeleri (InitializeComponent, x:Name alanları…) .cs'den çıkarır.
///  2) WinForms: her form / kullanıcı kontrolünü Visual Studio tasarımcısının beklediği üçlüye ayırır:
///     X.cs (kullanıcı kodu) + X.Designer.cs (InitializeComponent, kontrol alanları, components, Dispose) + X.resx.
///  3) Dil paketleri: kültür klasörlerindeki uydu derlemelerden (tr\X.resources.dll) .tr.resx dosyaları üretir.
/// </summary>
sealed class ExtendedProjectDecompiler : WholeProjectDecompiler
{
    readonly PEFile mainModule;
    readonly IAssemblyResolver resolver;
    readonly IReadOnlyList<string> satellites;
    readonly IProgress<string> log;
    BamlDecompilerTypeSystem? bamlTypeSystem;

    public int XamlFiles { get; private set; }
    public int SatelliteResxFiles { get; private set; }
    public List<DesignerSplit> DesignerSplits { get; } = new();
    public List<GeneratedClassFile> GeneratedClasses { get; } = new();
    /// <summary>Kaynağına (.resx) bağlanamayan kaynak sınıfları ve nedeni; tasarımcı kontrolü bunları raporlar.</summary>
    public Dictionary<string, string> UnwiredResourceClasses { get; } = new();
    /// <summary>Projedeki her gömülü kaynak dosyasının derlemedeki adı (proje klasörüne göreli dosya → LogicalName).</summary>
    public Dictionary<string, string> ResourceLogicalNames { get; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>
    /// Projenin özgün kök ad alanı (RootNamespace) ya da çıkarılamadıysa null. ILSpy RootNamespace'i boş bırakır ve
    /// kaynak adlarını dosya adlarına gömer; ama VS Resources.Designer.cs / Settings.Designer.cs'i yeniden üretirken
    /// (.resx'e resim eklenince…) ad alanını ve kaynak adını "RootNamespace + klasör"den alır. Boş kalırsa yeniden üretilen
    /// kod kaynağı yanlış adla arar. Yalnızca bütün kaynak adları LogicalName ile sabitlenebildiyse verilir.
    /// </summary>
    public string? RootNamespace { get; private set; }

    readonly HashSet<string> satelliteFiles = new(StringComparer.OrdinalIgnoreCase);

    DecompilerTypeSystem? sharedTypeSystem;
    DecompilerTypeSystem TypeSystemFor(MetadataFile module) => sharedTypeSystem ??= new DecompilerTypeSystem(module, AssemblyResolver, Settings);

    public ExtendedProjectDecompiler(DecompilerSettings settings, IAssemblyResolver resolver, IProjectFileWriter writer,
        IAssemblyReferenceClassifier classifier, IDebugInfoProvider? debugInfo, PEFile mainModule, IReadOnlyList<string> satellites, IProgress<string> log)
        : base(settings, resolver, writer, classifier, debugInfo!)
    {
        this.mainModule = mainModule;
        this.resolver = resolver;
        this.satellites = satellites;
        this.log = log;
    }

    protected override IEnumerable<ProjectItemInfo> WriteResourceToFile(string fileName, string resourceName, Stream entryStream)
    {
        if (fileName.EndsWith(".baml", StringComparison.OrdinalIgnoreCase))
        {
            ProjectItemInfo? xaml = null;
            try { xaml = DecompileBaml(fileName, entryStream); }
            catch (Exception ex)
            {
                log.Report($"  ⚠ XAML'e çevrilemedi, .baml olarak bırakıldı: {fileName} ({ex.Message})");
                entryStream.Position = 0;
            }
            if (xaml.HasValue) return new[] { xaml.Value };
        }
        return base.WriteResourceToFile(fileName, resourceName, entryStream);
    }

    /// <summary>
    /// Boş .resources kaynakları (VS her forma bir .resx ekler, çoğu boştur): ILSpy bunları "girdisi olmayan" sayıp hiç
    /// yazmaz, kaynak yeni derlemeden düşer. Boş .resx olarak geri yazılır; tasarımcı da her formun .resx'ini bekler.
    /// </summary>
    IEnumerable<ProjectItemInfo> WriteEmptyResources(MetadataFile module, List<ProjectItemInfo> items)
    {
        var result = new List<ProjectItemInfo>();
        foreach (var r in module.Resources)
        {
            if (r.ResourceType != ResourceType.Embedded || !r.Name.EndsWith(".resources", StringComparison.OrdinalIgnoreCase)
                || IsWpfGeneratedResourceContainer(r.Name))
                continue;
            string baseName = r.Name[..^".resources".Length];
            if (FindNeutralIndex(items, baseName) >= 0) continue;
            using (var stream = r.TryOpenStream())
                if (stream == null || !IsEmptyResources(stream)) continue;

            string resx = PathUtilities.CleanUpFileName(baseName, ".resx");
            string full = Path.Combine(TargetDirectory, resx);
            if (File.Exists(full)) continue;
            using (var outFile = new FileStream(full, FileMode.Create, FileAccess.Write))
            using (var writer = new ResXResourceWriter(outFile))
                writer.Generate();
            result.Add(new ProjectItemInfo("EmbeddedResource", resx).With("LogicalName", r.Name));
        }
        return result;
    }

    static bool IsEmptyResources(Stream stream)
    {
        try
        {
            using var resources = new ResourcesFile(stream, true);
            return !resources.Any();
        }
        catch { return false; }
    }

    ProjectItemInfo DecompileBaml(string fileName, Stream stream)
    {
        bamlTypeSystem ??= new BamlDecompilerTypeSystem(mainModule, resolver);
        var decompiler = new XamlDecompiler(bamlTypeSystem, new BamlDecompilerSettings { ThrowOnAssemblyResolveErrors = false });
        stream.Position = 0;
        var result = decompiler.Decompile(stream);

        var typeDef = result.TypeName.HasValue ? bamlTypeSystem.MainModule.GetTypeDefinition(result.TypeName.Value.TopLevelTypeName) : null;
        string itemType = "Page";
        List<PartialTypeInfo>? partials = null;
        if (typeDef != null)
        {
            fileName = PathUtilities.NamespaceToDirectoryPath(typeDef.ReflectionName) + ".xaml";
            var partial = new PartialTypeInfo(typeDef);
            foreach (var member in result.GeneratedMembers) partial.AddDeclaredMember(member);
            partials = new List<PartialTypeInfo> { partial };
            if (IsApplicationDefinition(typeDef, mainModule)) itemType = "ApplicationDefinition";
        }
        else
        {
            fileName = Path.ChangeExtension(fileName, ".xaml");
        }

        string save = Path.Combine(TargetDirectory, fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(save)!);
        result.Xaml.Save(save);
        XamlFiles++;
        return new ProjectItemInfo(itemType, fileName) { PartialTypes = partials };
    }

    protected override IEnumerable<ProjectItemInfo> WriteResourceFilesInProject(MetadataFile module)
    {
        var items = base.WriteResourceFilesInProject(module).ToList();
        try { items.AddRange(WriteEmptyResources(module, items)); }
        catch (Exception ex) { log.Report($"  ⚠ Boş kaynak dosyaları yazılamadı: {ex.Message}"); }
        // Kaynaklardan sonra, kod dosyalarından önce: buradan dönen PartialTypes bilgisi ana .cs yazılırken kullanılır.
        try { SplitWinFormsDesigners(module, items); }
        catch (Exception ex) { log.Report($"  ⚠ Form tasarımcı dosyaları ayrılamadı, formlar tek dosya kalacak: {ex.Message}"); }
        // Uydu kaynaklardan önce: Properties\Resources.tr.resx gibi dil dosyaları taşınan .resx'in yanına yazılsın
        try { NormalizeGeneratedClasses(module, items); }
        catch (Exception ex) { log.Report($"  ⚠ Properties (Resources / Settings) VS düzenine getirilemedi: {ex.Message}"); }
        if (satellites.Count > 0)
        {
            try { items.AddRange(WriteSatelliteResources(items)); }
            catch (Exception ex) { log.Report($"  ⚠ Dil paketleri okunamadı: {ex.Message}"); }
        }
        try
        {
            if (PinResourceNames(module, items)) RootNamespace = DeriveRootNamespace();
        }
        catch (Exception ex) { log.Report($"  ⚠ Kaynak adları sabitlenemedi, RootNamespace boş kalıyor: {ex.Message}"); }
        return items;
    }

    /// <summary>
    /// Her gömülü kaynak öğesinin derlemedeki adını kaydeder. LogicalName'i olmayanların adı, ILSpy'ın boş RootNamespace
    /// düzeninde dosya yolundan çıkar (Klasör\Ad.resx → Klasör.Ad.resources). Hepsi doğrulanabildiyse true.
    /// </summary>
    bool PinResourceNames(MetadataFile module, List<ProjectItemInfo> items)
    {
        var names = module.Resources.Where(r => r.ResourceType == ResourceType.Embedded).Select(r => r.Name).ToHashSet(StringComparer.Ordinal);
        bool all = true;
        foreach (var it in items)
        {
            if (!it.ItemType.Equals("EmbeddedResource", StringComparison.OrdinalIgnoreCase)) continue;
            if (it.AdditionalProperties != null && it.AdditionalProperties.TryGetValue("LogicalName", out var logical))
            {
                ResourceLogicalNames[it.FileName] = logical;
                continue;
            }
            string path = it.FileName.Replace('/', '\\');
            string name = path.EndsWith(".resx", StringComparison.OrdinalIgnoreCase)
                ? path[..^".resx".Length].Replace('\\', '.') + ".resources"
                : path.Replace('\\', '.');
            // Uydu kaynaklar ana derlemede değil, dil paketinde: adları nötr karşılığından gelir, ayrıca doğrulanmaz
            if (names.Contains(name) || satelliteFiles.Contains(it.FileName)) ResourceLogicalNames[it.FileName] = name;
            else all = false;
        }
        return all;
    }

    /// <summary>
    /// Kök ad alanı = VS'ye bağlanan Properties sınıfının ad alanından klasör kısmı çıkarılmış hali
    /// (YeniUrun.Properties + Properties\ → YeniUrun). Bağlanan sınıf yoksa ya da klasörle uyuşmuyorsa null.
    /// </summary>
    string? DeriveRootNamespace()
    {
        foreach (var g in GeneratedClasses.OrderByDescending(g => g.Namespace.EndsWith(".Properties", StringComparison.Ordinal) || g.Namespace == "Properties"))
        {
            string folderNs = (Path.GetDirectoryName(g.SourceFile) ?? "").Replace('\\', '.');
            if (folderNs.Length == 0) return g.Namespace;
            if (g.Namespace == folderNs) return "";
            if (g.Namespace.EndsWith("." + folderNs, StringComparison.Ordinal)) return g.Namespace[..^(folderNs.Length + 1)];
        }
        return null;
    }

    IEnumerable<ProjectItemInfo> WriteSatelliteResources(List<ProjectItemInfo> neutralItems)
    {
        var result = new List<ProjectItemInfo>();
        foreach (var satPath in satellites)
        {
            string culture = Path.GetFileName(Path.GetDirectoryName(satPath)!)!;
            using var fs = new FileStream(satPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var pe = new PEReader(fs);
            var md = pe.GetMetadataReader();
            foreach (var h in md.ManifestResources)
            {
                var res = md.GetManifestResource(h);
                if (!res.Implementation.IsNil) continue; // yalnızca gömülü kaynaklar
                string name = md.GetString(res.Name);
                byte[] data = ReadEmbedded(pe, res);

                if (!name.EndsWith(".resources", StringComparison.OrdinalIgnoreCase))
                {
                    // .resources dışı gömülü dosya: olduğu gibi yaz
                    string raw = Path.Combine(culture, PathUtilities.CleanUpFileName(name, ""));
                    string rawFull = Path.Combine(TargetDirectory, raw);
                    Directory.CreateDirectory(Path.GetDirectoryName(rawFull)!);
                    File.WriteAllBytes(rawFull, data);
                    result.Add(new ProjectItemInfo("EmbeddedResource", raw).With("LogicalName", name).With("WithCulture", "true").With("Culture", culture));
                    satelliteFiles.Add(raw);
                    continue;
                }

                // "Ad.Alan.Form1.tr.resources" → nötr karşılığı "Ad.Alan.Form1"
                string baseName = name[..^".resources".Length];
                if (baseName.EndsWith("." + culture, StringComparison.OrdinalIgnoreCase))
                    baseName = baseName[..^(culture.Length + 1)];

                var neutral = FindNeutral(neutralItems, baseName);
                string relPath = neutral.HasValue
                    ? Path.Combine(Path.GetDirectoryName(neutral.Value.FileName) ?? "", Path.GetFileNameWithoutExtension(neutral.Value.FileName) + "." + culture + ".resx")
                    : PathUtilities.CleanUpFileName(baseName + "." + culture, ".resx");

                string full = Path.Combine(TargetDirectory, relPath);
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                using (var resources = new ResourcesFile(new MemoryStream(data), false))
                using (var outFile = new FileStream(full, FileMode.Create, FileAccess.Write))
                using (var writer = new ResXResourceWriter(outFile))
                {
                    foreach (var kv in resources)
                        writer.AddResource(kv.Key, kv.Value);
                }
                SatelliteResxFiles++;

                var item = new ProjectItemInfo("EmbeddedResource", relPath);
                if (neutral?.AdditionalProperties is { } props)
                    foreach (var (k, v) in props)
                    {
                        // Özel araç (Resources.Designer.cs üreteci) yalnızca nötr .resx'e bağlanır; dil dosyasında olursa
                        // VS her dil için ayrı, çakışan bir Resources.tr.Designer.cs üretir.
                        if (k is "Generator" or "LastGenOutput" or "CustomToolNamespace") continue;
                        item = item.With(k, k == "LogicalName" && v.EndsWith(".resources", StringComparison.OrdinalIgnoreCase)
                            ? v[..^".resources".Length] + "." + culture + ".resources"
                            : v);
                    }
                result.Add(item);
                satelliteFiles.Add(relPath);
            }
        }
        return result;
    }

    // ------------------------------------------------------------------ Properties: Resources / Settings

    const string ResourceBuilderTool = "System.Resources.Tools.StronglyTypedResourceBuilder";
    const string SettingsTool = "Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator";

    /// <summary>
    /// ILSpy'a tipin kodunu kendi seçtiği yer yerine <paramref name="codeRel"/> dosyasına yazdırır. Tip dışlanıp kodu ayrıca
    /// yazılamaz: ILSpy 11, kodda başvurulan ama dışlanmış tipleri sonradan eski yerine yine yazar (Properties.Resources'ı
    /// kullanan her formda iki kez tanımlanır). Not: ILSpy bu tipi "partial" işaretler; derlemeyi ve VS'yi etkilemez.
    /// </summary>
    static PartialTypeInfo CompanionFile(TypeDefinitionHandle handle, string codeRel) =>
        new(handle) { CompanionFileName = codeRel[..^".cs".Length] };

    /// <summary>
    /// VS'nin .resx / .settings dosyasından ürettiği sınıfları (Properties.Resources, Properties.Settings) özgün düzene getirir:
    /// Properties\Resources.resx + Resources.Designer.cs (ResXFileCodeGenerator) ve Properties\Settings.settings + Settings.Designer.cs.
    /// Form tasarımcısı "Properties.Resources.Resim" gibi başvuruları yalnızca bu düzende çözebilir; aksi halde
    /// "'X.Properties.Resources' türünde 'Resim' adını taşıyan bir özellik yok" hatası verip formu açmaz.
    /// </summary>
    void NormalizeGeneratedClasses(MetadataFile module, List<ProjectItemInfo> items)
    {
        var md = module.Metadata;
        string asmName = md.IsAssembly ? md.GetString(md.GetAssemblyDefinition().Name) : "";
        var resourceNames = module.Resources.Where(r => r.ResourceType == ResourceType.Embedded).Select(r => r.Name)
            .ToHashSet(StringComparer.Ordinal);
        var placed = items.Where(i => i.PartialTypes != null).SelectMany(i => i.PartialTypes!)
            .Where(p => p.CompanionFileName != null).Select(p => p.DeclaringTypeDefinitionHandle).ToHashSet();
        foreach (var handle in md.GetTopLevelTypeDefinitions())
        {
            var td = md.GetTypeDefinition(handle);
            string? tool = GeneratedCodeTool(md, td);
            bool isResources = tool == ResourceBuilderTool;
            bool isSettings = tool == SettingsTool;
            if ((!isResources && !isSettings) || placed.Contains(handle) || !IncludeTypeWhenDecompilingProject(module, handle)) continue;

            string ns = md.GetString(td.Namespace), name = md.GetString(td.Name);
            string fullName = ns.Length > 0 ? ns + "." + name : name;
            if (isSettings && name == "MySettings") continue; // VB'nin My.Settings'i: C# projesinde üreteci yok, kod olarak kalır
            string oldCode = GetProjectFileNameForType(ns, name, ".cs");
            string folder = GeneratedClassFolder(ns, asmName, oldCode);
            string codeRel = Path.Combine(folder, name + ".Designer.cs");
            if (items.Any(i => SamePath(i.FileName, codeRel)) || File.Exists(Path.Combine(TargetDirectory, codeRel)))
            {
                if (isResources) UnwiredResourceClasses[fullName] = $"{codeRel} zaten var";
                continue;
            }
            try
            {
                if (isResources) WireResources(module, handle, fullName, ns, name, folder, codeRel, resourceNames, items);
                else WireSettings(module, handle, fullName, ns, name, folder, codeRel, items);
            }
            catch (Exception ex)
            {
                if (isResources) UnwiredResourceClasses[fullName] = ex.Message;
                log.Report($"  ⚠ {fullName}: Properties düzenine getirilemedi, kod dosyası olarak kalıyor ({ex.Message})");
            }
        }
        var moved = GeneratedClasses.Select(g => Path.GetFileName(g.SourceFile)).ToList();
        if (moved.Count > 0)
            log.Report($"  Properties düzeni VS'deki gibi kuruldu: {string.Join(", ", moved)} + .Designer.cs (form tasarımcısı resimleri buradan okur)");
    }

    void WireResources(MetadataFile module, TypeDefinitionHandle handle, string fullName, string ns, string name, string folder,
        string codeRel, HashSet<string> resourceNames, List<ProjectItemInfo> items)
    {
        string logicalName = fullName + ".resources";
        if (!resourceNames.Contains(logicalName))
        {
            UnwiredResourceClasses[fullName] = $"derlemede '{logicalName}' kaynağı yok (sınıf başka bir ada bağlı)";
            return;
        }
        int idx = FindNeutralIndex(items, fullName);
        if (idx < 0)
        {
            UnwiredResourceClasses[fullName] = ".resx dosyası yazılmamış";
            return;
        }
        var old = items[idx];
        string resxRel = Path.Combine(folder, name + ".resx");
        if (!SamePath(old.FileName, resxRel) && File.Exists(Path.Combine(TargetDirectory, resxRel)))
        {
            UnwiredResourceClasses[fullName] = $"{resxRel} zaten var";
            return;
        }
        bool isPublic = (module.Metadata.GetTypeDefinition(handle).Attributes & System.Reflection.TypeAttributes.VisibilityMask) == System.Reflection.TypeAttributes.Public;
        string generator = isPublic ? "PublicResXFileCodeGenerator" : "ResXFileCodeGenerator";

        // Generator / LastGenOutput (ve gerekirse CustomToolNamespace) .csproj'a ProjectConverter'da yazılır: SDK biçimli
        // proje yazıcısı .resx öğelerini hiç yazmaz, ayrıca ad alanı uyumu son RootNamespace'e göre belirlenir.
        var props = old.AdditionalProperties != null ? new Dictionary<string, string>(old.AdditionalProperties) : new Dictionary<string, string>();
        props["LogicalName"] = logicalName;
        props.Remove("DependentUpon");
        var resxItem = new ProjectItemInfo(old.ItemType, resxRel).With(props);
        resxItem.PartialTypes = (old.PartialTypes ?? new List<PartialTypeInfo>()).Append(CompanionFile(handle, codeRel)).ToList();

        Directory.CreateDirectory(Path.Combine(TargetDirectory, folder));
        if (!SamePath(old.FileName, resxRel))
            File.Move(Path.Combine(TargetDirectory, old.FileName), Path.Combine(TargetDirectory, resxRel));
        items[idx] = resxItem;
        GeneratedClasses.Add(new GeneratedClassFile("Resources", fullName, ns, codeRel, resxRel, generator, logicalName));
    }

    void WireSettings(MetadataFile module, TypeDefinitionHandle handle, string fullName, string ns, string name, string folder,
        string codeRel, List<ProjectItemInfo> items)
    {
        string settingsRel = Path.Combine(folder, name + ".settings");
        if (items.Any(i => SamePath(i.FileName, settingsRel)) || File.Exists(Path.Combine(TargetDirectory, settingsRel))) return;
        var type = TypeSystemFor(module).MainModule.GetDefinition(handle) ?? throw new InvalidOperationException("tip bulunamadı");
        string settingsXml = BuildSettingsFile(type, ns, name);

        Directory.CreateDirectory(Path.Combine(TargetDirectory, folder));
        File.WriteAllText(Path.Combine(TargetDirectory, settingsRel), settingsXml, new System.Text.UTF8Encoding(true));
        var settingsItem = new ProjectItemInfo("None", settingsRel)
            .With("Generator", "SettingsSingleFileGenerator").With("LastGenOutput", name + ".Designer.cs");
        settingsItem.PartialTypes = new List<PartialTypeInfo> { CompanionFile(handle, codeRel) };
        items.Add(settingsItem);
        GeneratedClasses.Add(new GeneratedClassFile("Settings", fullName, ns, codeRel, settingsRel, "SettingsSingleFileGenerator", null));
    }

    /// <summary>
    /// Üretilmiş sınıfın klasörü: ad alanı "….Properties" ise Properties\ (VS'nin varsayılanı); derleme adıyla başlıyorsa
    /// kalan kısım (Ad.Diller → Diller\); değilse ILSpy'ın seçtiği klasör.
    /// </summary>
    static string GeneratedClassFolder(string ns, string asmName, string ilspyFile)
    {
        if (ns == "Properties" || ns.EndsWith(".Properties", StringComparison.Ordinal)) return "Properties";
        if (asmName.Length > 0 && ns == asmName) return "";
        if (asmName.Length > 0 && ns.StartsWith(asmName + ".", StringComparison.Ordinal))
            return string.Join("\\", ns[(asmName.Length + 1)..].Split('.').Select(s => PathUtilities.CleanUpDirectoryName(s)));
        return Path.GetDirectoryName(ilspyFile) ?? "";
    }

    /// <summary>Settings sınıfının özniteliklerinden (UserScopedSetting, DefaultSettingValue…) .settings dosyasını geri kurar.</summary>
    static string BuildSettingsFile(ITypeDefinition type, string ns, string name)
    {
        XNamespace x = "http://schemas.microsoft.com/VisualStudio/2004/01/settings";
        var settings = new XElement(x + "Settings");
        foreach (var p in type.Properties.Where(p => !p.IsStatic && p.CanGet))
        {
            var attrs = p.GetAttributes().ToList();
            IAttribute? Attr(string n) => attrs.FirstOrDefault(a => a.AttributeType.FullName == "System.Configuration." + n);
            string? scope = Attr("UserScopedSettingAttribute") != null ? "User"
                : Attr("ApplicationScopedSettingAttribute") != null ? "Application" : null;
            if (scope == null) continue;
            string typeName = p.ReturnType.FullName;
            string? value = Attr("DefaultSettingValueAttribute") is { FixedArguments.Length: > 0 } dv ? dv.FixedArguments[0].Value as string : null;
            if (Attr("SpecialSettingAttribute") is { FixedArguments.Length: > 0 } special)
            {
                int kind = System.Convert.ToInt32(special.FixedArguments[0].Value);
                typeName = kind == 0 ? "(Connection string)" : "(Web Service URL)";
                if (kind == 0 && value != null)
                    value = new XDocument(new XElement("SerializableConnectionString",
                        new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"),
                        new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                        new XElement("ConnectionString", value))).ToString();
            }
            var setting = new XElement(x + "Setting", new XAttribute("Name", p.Name), new XAttribute("Type", typeName), new XAttribute("Scope", scope));
            if (Attr("SettingsDescriptionAttribute") is { FixedArguments.Length: > 0 } desc && desc.FixedArguments[0].Value is string d)
                setting.Add(new XAttribute("Description", d));
            if (Attr("SettingsManageabilityAttribute") != null) setting.Add(new XAttribute("Roaming", "true"));
            if (value == null) setting.Add(new XAttribute("GenerateDefaultValueInCode", "false"));
            setting.Add(new XElement(x + "Value", new XAttribute("Profile", "(Default)"), value ?? ""));
            settings.Add(setting);
        }
        var doc = new XDocument(new XDeclaration("1.0", "utf-8", null),
            new XElement(x + "SettingsFile",
                new XAttribute("CurrentProfile", "(Default)"),
                new XAttribute("GeneratedClassNamespace", ns),
                new XAttribute("GeneratedClassName", name),
                new XElement(x + "Profiles"),
                settings));
        using var sw = new Utf8StringWriter();
        doc.Save(sw);
        return sw.ToString();
    }

    sealed class Utf8StringWriter : StringWriter
    {
        public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;
    }

    /// <summary>[GeneratedCode("araç", "sürüm")] özniteliğindeki araç adı.</summary>
    static string? GeneratedCodeTool(MetadataReader md, TypeDefinition td)
    {
        foreach (var h in td.GetCustomAttributes())
        {
            var attr = md.GetCustomAttribute(h);
            EntityHandle parent = attr.Constructor.Kind switch
            {
                HandleKind.MemberReference => md.GetMemberReference((MemberReferenceHandle)attr.Constructor).Parent,
                HandleKind.MethodDefinition => md.GetMethodDefinition((MethodDefinitionHandle)attr.Constructor).GetDeclaringType(),
                _ => default,
            };
            bool match = parent.Kind switch
            {
                HandleKind.TypeReference => md.GetTypeReference((TypeReferenceHandle)parent) is var tr
                    && md.StringComparer.Equals(tr.Name, "GeneratedCodeAttribute") && md.StringComparer.Equals(tr.Namespace, "System.CodeDom.Compiler"),
                HandleKind.TypeDefinition => md.GetTypeDefinition((TypeDefinitionHandle)parent) is var t
                    && md.StringComparer.Equals(t.Name, "GeneratedCodeAttribute") && md.StringComparer.Equals(t.Namespace, "System.CodeDom.Compiler"),
                _ => false,
            };
            if (!match) continue;
            try
            {
                var blob = md.GetBlobReader(attr.Value);
                if (blob.ReadUInt16() != 1) return null;
                return blob.ReadSerializedString();
            }
            catch { return null; }
        }
        return null;
    }

    // ------------------------------------------------------------------ WinForms tasarımcı dosyaları

    /// <summary>
    /// InitializeComponent'i olan her Component türevini (Form, UserControl, bileşen) VS tasarımcısının düzenine ayırır.
    /// Ana .cs'den çıkarılacak üyeler PartialTypes ile bildirilir; ILSpy ana dosyayı yazarken bunları atlar ve sınıfı partial yapar.
    /// </summary>
    void SplitWinFormsDesigners(MetadataFile module, List<ProjectItemInfo> items)
    {
        var md = module.Metadata;
        var alreadyPartial = items.Where(i => i.PartialTypes != null).SelectMany(i => i.PartialTypes!)
            .Select(p => p.DeclaringTypeDefinitionHandle).ToHashSet();
        DecompilerTypeSystem? ts = null;
        foreach (var handle in md.GetTopLevelTypeDefinitions())
        {
            if (alreadyPartial.Contains(handle) || !HasInitializeComponent(md, handle) || !IncludeTypeWhenDecompilingProject(module, handle))
                continue;
            ts ??= TypeSystemFor(module);
            var type = ts.MainModule.GetDefinition(handle);
            if (type == null || type.Kind != TypeKind.Class) continue;
            string? subType = DesignerSubType(type);
            if (subType == null) continue;
            try { SplitOne(module, ts, type, subType, items); }
            catch (Exception ex) { log.Report($"  ⚠ {type.FullName}: tasarımcı dosyası ayrılamadı, tek dosya kalıyor ({ex.Message})"); }
        }
        if (DesignerSplits.Count > 0)
            log.Report($"  {DesignerSplits.Count} form / kontrol tasarımcı düzenine ayrıldı (X.cs + X.Designer.cs"
                + (DesignerSplits.Any(s => s.ResxFile != null) ? " + X.resx)" : ")"));
    }

    static bool HasInitializeComponent(MetadataReader md, TypeDefinitionHandle h) =>
        md.GetTypeDefinition(h).GetMethods().Any(m => md.StringComparer.Equals(md.GetMethodDefinition(m).Name, "InitializeComponent"));

    /// <summary>VS'nin .csproj'a yazdığı SubType: Form / UserControl / Component. Tasarımcıya ait değilse null.</summary>
    static string? DesignerSubType(ITypeDefinition type)
    {
        var bases = type.GetNonInterfaceBaseTypes().Select(t => t.FullName).ToHashSet();
        bool component = bases.Contains("System.ComponentModel.Component")
            || type.Fields.Any(f => f.Name == "components" && f.Type.FullName == "System.ComponentModel.IContainer");
        if (!component) return null;
        if (bases.Contains("System.Windows.Forms.Form")) return "Form";
        if (bases.Contains("System.Windows.Forms.UserControl")) return "UserControl";
        return "Component";
    }

    void SplitOne(MetadataFile module, DecompilerTypeSystem ts, ITypeDefinition type, string subType, List<ProjectItemInfo> items)
    {
        var md = module.Metadata;
        var typeHandle = (TypeDefinitionHandle)type.MetadataToken;
        var init = type.Methods.FirstOrDefault(m => m.Name == "InitializeComponent" && m.Parameters.Count == 0 && !m.IsStatic && m.HasBody);
        if (init == null) return;

        // 1) Tasarımcıya ait üyeler: InitializeComponent'in atadığı alanlar (VB kaynaklıysa WithEvents özellikleri),
        //    components alanı ve onu kapatan Dispose(bool)
        var designer = new HashSet<EntityHandle> { init.MetadataToken };
        foreach (var (op, token) in ReadIL(module, (MethodDefinitionHandle)init.MetadataToken))
        {
            if (op == ILOpCode.Stfld && token.Kind == HandleKind.FieldDefinition)
            {
                if (md.GetFieldDefinition((FieldDefinitionHandle)token).GetDeclaringType() == typeHandle)
                    designer.Add(token);
            }
            else if ((op == ILOpCode.Call || op == ILOpCode.Callvirt) && token.Kind == HandleKind.MethodDefinition
                && md.GetMethodDefinition((MethodDefinitionHandle)token).GetDeclaringType() == typeHandle
                && ts.MainModule.GetDefinition((MethodDefinitionHandle)token) is { AccessorKind: MethodSemanticsAttributes.Setter, AccessorOwner: IProperty { IsStatic: false } prop })
            {
                designer.Add(prop.MetadataToken);
            }
        }
        var components = type.Fields.FirstOrDefault(f => f.Name == "components" && !f.IsStatic);
        if (components != null) designer.Add(components.MetadataToken);
        var dispose = type.Methods.FirstOrDefault(m => m.Name == "Dispose" && m.IsOverride && m.Parameters.Count == 1
            && m.Parameters[0].Type.IsKnownType(KnownTypeCode.Boolean));
        if (dispose != null && components != null) designer.Add(dispose.MetadataToken);
        // Tasarımcı InitializeComponent'te atanan her alanı bileşen sayar; ana dosyada kalanlar dahil (kontrol için)
        var assignedInInit = new HashSet<EntityHandle>(designer);

        // Alan başlatıcıları (ör. "components = null") kurucunun IL'indedir. "= null" olanlar tasarımcı dosyasındaki alana
        // yazılır ve ana dosyadaki kurucudan kaldırılır; başka bir değerle başlatılan alan güvenli tarafta kalıp ana dosyada durur.
        var nullInitialized = new HashSet<EntityHandle>();
        foreach (var (field, isNull) in ReadFieldInitializers(module, type))
        {
            if (!designer.Contains(field)) continue;
            if (isNull) nullInitialized.Add(field);
            else designer.Remove(field);
        }

        // 2) Yollar: ana dosya ILSpy'ın bu tip için kullandığı yol; .Designer.cs ve .resx aynı klasörde, aynı adla
        var td = md.GetTypeDefinition(typeHandle);
        string mainRel = GetProjectFileNameForType(md.GetString(td.Namespace), md.GetString(td.Name), ".cs");
        string dir = Path.GetDirectoryName(mainRel) ?? "";
        string baseName = Path.GetFileNameWithoutExtension(mainRel);
        string mainName = baseName + ".cs";
        string designerRel = Path.Combine(dir, baseName + ".Designer.cs");
        if (File.Exists(Path.Combine(TargetDirectory, designerRel))) return; // aynı adlı başka bir tip var: dokunma

        // 3) X.Designer.cs içeriği: aynı ayarlarla, yalnızca tasarımcı üyeleri (diğerleri "başka dosyada" bildirilir)
        var decompiler = CreateDecompiler(ts);
        var others = new PartialTypeInfo(type);
        foreach (var m in type.Members)
            if (!designer.Contains(m.MetadataToken) && !(m is IMethod { AccessorOwner: { } owner } && designer.Contains(owner.MetadataToken)))
                others.AddDeclaredMember(m);
        decompiler.AddPartialTypeDefinition(others);
        var tree = decompiler.DecompileTypes(new[] { typeHandle });
        var decl = tree.Descendants.OfType<Syntax.TypeDeclaration>().FirstOrDefault(t => t.Name == type.Name)
            ?? throw new InvalidOperationException("tip bildirimi bulunamadı");
        foreach (var nested in decl.Members.Where(m => m is Syntax.TypeDeclaration or Syntax.DelegateDeclaration).ToList())
            nested.Remove();
        foreach (var attribute in decl.Attributes.ToList()) attribute.Remove();   // öznitelikler ana dosyada kalır
        foreach (var baseType in decl.BaseTypes.ToList()) baseType.Remove();      // taban sınıf ana dosyada yazılı
        decl.Modifiers = Syntax.Modifiers.Partial;
        var nullNames = type.Fields.Where(f => nullInitialized.Contains(f.MetadataToken)).Select(f => f.Name).ToHashSet();
        foreach (var variable in decl.Members.OfType<Syntax.FieldDeclaration>().SelectMany(f => f.Variables))
            if (nullNames.Contains(variable.Name) && variable.Initializer is not Syntax.NullReferenceExpression)
                variable.Initializer = new Syntax.NullReferenceExpression();
        var usage = AnalyzeInitializeComponent(decl, type, assignedInInit);
        var designerText = new StringWriter();
        tree.AcceptVisitor(new CSharpOutputVisitor(designerText, Settings.CSharpFormattingOptions));

        // 4) .resx: tasarımcı onu X.cs'in yanında X.resx adıyla arar; derlemedeki kaynak adı LogicalName ile korunur
        string logicalName = type.ReflectionName + ".resources";
        int resxIndex = FindNeutralIndex(items, type.ReflectionName);
        string? resxRel = null;
        ProjectItemInfo? newResxItem = null;
        if (resxIndex >= 0)
        {
            var old = items[resxIndex];
            string target = Path.Combine(dir, baseName + ".resx");
            resxRel = SamePath(old.FileName, target) || !File.Exists(Path.Combine(TargetDirectory, target)) ? target : old.FileName;
            var props = old.AdditionalProperties != null ? new Dictionary<string, string>(old.AdditionalProperties) : new Dictionary<string, string>();
            props["LogicalName"] = logicalName;
            props["DependentUpon"] = mainName;
            var moved = new ProjectItemInfo(old.ItemType, resxRel).With(props);
            moved.PartialTypes = old.PartialTypes;
            newResxItem = moved;
        }
        var mainPart = new PartialTypeInfo(type);
        foreach (var h in designer) mainPart.AddDeclaredMember(h);
        var designerItem = new ProjectItemInfo("Compile", designerRel).With("DependentUpon", mainName);
        designerItem.PartialTypes = new List<PartialTypeInfo> { mainPart };

        // 5) Yaz. Buraya kadar diskte ve listede hiçbir şey değişmedi; yazarken hata olursa geri alınır, form tek dosya kalır.
        string designerFull = Path.Combine(TargetDirectory, designerRel);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(designerFull)!);
            using (var w = CreateFile(designerFull)) w.Write(designerText.ToString());
            if (newResxItem != null && !SamePath(items[resxIndex].FileName, resxRel!))
                File.Move(Path.Combine(TargetDirectory, items[resxIndex].FileName), Path.Combine(TargetDirectory, resxRel!));
        }
        catch
        {
            try { File.Delete(designerFull); } catch { /* yoksay */ }
            throw;
        }
        if (newResxItem.HasValue) items[resxIndex] = newResxItem.Value;
        items.Add(designerItem);
        movedNullInitializers.UnionWith(nullInitialized);
        DesignerSplits.Add(new DesignerSplit(type.FullName, mainRel, designerRel, resxRel, subType, logicalName)
        {
            ProjectTypes = usage.ProjectTypes.ToList(),
            ExternalTypes = usage.ExternalTypes,
            StaticTypes = usage.StaticTypes.ToList(),
            UnsupportedCode = usage.Unsupported.ToList(),
            UsesComponentResources = usage.UsesComponentResources,
        });
    }

    sealed class DesignerUsage
    {
        public readonly SortedSet<string> ProjectTypes = new(StringComparer.Ordinal);
        public readonly Dictionary<string, string> ExternalTypes = new(StringComparer.Ordinal);
        public readonly SortedSet<string> StaticTypes = new(StringComparer.Ordinal);
        public readonly SortedSet<string> Unsupported = new(StringComparer.Ordinal);
        public bool UsesComponentResources;

        public void NoteType(ITypeDefinition t, IModule ownModule, string? note)
        {
            if (t.ParentModule == ownModule) ProjectTypes.Add(t.Name + (note != null ? $" ({note})" : ""));
            else if (t.ParentModule?.AssemblyName is { Length: > 0 } asm) ExternalTypes[t.FullName] = asm;
        }
    }

    /// <summary>
    /// InitializeComponent'e tasarımcının gözüyle bakar. Tasarımcı formun kendisini değil taban sınıfını oluşturur ve
    /// InitializeComponent'i satır satır yorumlar: projenin kendi tiplerini ancak derlenmiş çıktıdan yükleyebilir;
    /// lambda, döngü, koşul ve formun kendi üyelerine erişimi okuyamaz.
    /// </summary>
    static DesignerUsage AnalyzeInitializeComponent(Syntax.TypeDeclaration decl, ITypeDefinition type, HashSet<EntityHandle> designerMembers)
    {
        var usage = new DesignerUsage();
        var module = type.ParentModule!;
        if (type.DirectBaseTypes.FirstOrDefault(t => t.Kind == TypeKind.Class)?.GetDefinition() is { } baseType)
            usage.NoteType(baseType, module, "taban sınıf");

        var method = decl.Members.OfType<Syntax.MethodDeclaration>().FirstOrDefault(m => m.Name == "InitializeComponent" && m.Parameters.Count == 0);
        if (method?.Body == null) return usage;
        foreach (var node in method.Body.Descendants)
        {
            string? construct = node switch
            {
                Syntax.LambdaExpression or Syntax.AnonymousMethodExpression => "lambda / anonim metot",
                Syntax.ForStatement or Syntax.ForeachStatement or Syntax.WhileStatement or Syntax.DoWhileStatement => "döngü",
                Syntax.IfElseStatement => "if",
                Syntax.SwitchStatement => "switch",
                Syntax.TryCatchStatement => "try/catch",
                Syntax.ConditionalExpression => "?: koşul ifadesi",
                Syntax.LocalFunctionDeclarationStatement => "yerel fonksiyon",
                _ => null,
            };
            if (construct != null) { usage.Unsupported.Add(construct); continue; }
            if (node.Ancestors.Any(a => a is Syntax.LambdaExpression or Syntax.AnonymousMethodExpression or Syntax.LocalFunctionDeclarationStatement))
                continue; // gövdesi zaten "lambda" olarak raporlandı

            var symbol = node.GetSymbol();
            switch (node)
            {
                case Syntax.ObjectCreateExpression when symbol is IMethod { DeclaringTypeDefinition: { } created }:
                    if (created.FullName == "System.ComponentModel.ComponentResourceManager") usage.UsesComponentResources = true;
                    else if (!created.Equals(type)) usage.NoteType(created, module, null);
                    break;
                case Syntax.InvocationExpression when symbol is IMethod { DeclaringTypeDefinition: { } owner, IsOverride: false } called
                                                     && owner.Equals(type) && called.Name != "InitializeComponent":
                    usage.Unsupported.Add($"formun kendi metodu {called.Name}()");
                    break;
                case Syntax.MemberReferenceExpression or Syntax.IdentifierExpression when symbol is IField or IProperty:
                    var member = (IMember)symbol;
                    if (member.DeclaringTypeDefinition is not { } declaring) break;
                    if (member.IsStatic && declaring.ParentModule == module && !declaring.Equals(type))
                        usage.StaticTypes.Add(declaring.FullName);
                    else if (declaring.Equals(type) && !member.IsOverride && !designerMembers.Contains(member.MetadataToken))
                        usage.Unsupported.Add($"formun kendi {(member is IField ? "alanı" : "özelliği")} {member.Name}");
                    break;
            }
        }
        return usage;
    }

    /// <summary>
    /// Ana dosya yazılırken kullanılan çözücüye, tasarımcı dosyasına taşınan "= null" başlatıcılarını kurucudan
    /// kaldıran dönüşümü ekler. Kaldırılmazsa ILSpy temel kurucu çağrısını ": base()" yerine geçersiz bir
    /// "base..ctor();" satırı olarak yazar (başlatıcının ait olduğu alan bu dosyada bildirilmediği için).
    /// </summary>
    protected override CSharpDecompiler CreateDecompiler(DecompilerTypeSystem ts)
    {
        var decompiler = base.CreateDecompiler(ts);
        if (movedNullInitializers.Count > 0)
            decompiler.AstTransforms.Insert(0, new RemoveMovedFieldInitializers(movedNullInitializers));
        return decompiler;
    }

    readonly HashSet<EntityHandle> movedNullInitializers = new();

    sealed class RemoveMovedFieldInitializers(HashSet<EntityHandle> fields) : ICSharpCode.Decompiler.CSharp.Transforms.IAstTransform
    {
        public void Run(Syntax.AstNode rootNode, ICSharpCode.Decompiler.CSharp.Transforms.TransformContext context)
        {
            foreach (var ctor in rootNode.Descendants.OfType<Syntax.ConstructorDeclaration>().ToList())
                foreach (var statement in ctor.Body?.Statements.ToList() ?? new List<Syntax.Statement>())
                {
                    if (statement is not Syntax.ExpressionStatement { Expression: var expression }) break;
                    if (expression is Syntax.InvocationExpression call && call.GetSymbol() is IMethod { IsConstructor: true })
                        break; // temel kurucu çağrısına gelindi: başlatıcılar bitti
                    if (expression is Syntax.AssignmentExpression { Right: Syntax.NullReferenceExpression } assignment
                        && assignment.Left.GetSymbol() is IField field && fields.Contains(field.MetadataToken))
                        statement.Remove();
                }
        }
    }

    /// <summary>
    /// Kurucularda temel kurucu çağrısından ÖNCE yapılan alan atamaları = C# alan başlatıcıları.
    /// Değer: alan her kurucuda yalnızca "null" ile mi başlatılıyor.
    /// </summary>
    static Dictionary<EntityHandle, bool> ReadFieldInitializers(MetadataFile module, ITypeDefinition type)
    {
        var md = module.Metadata;
        var result = new Dictionary<EntityHandle, bool>();
        foreach (var ctor in type.Methods.Where(m => m.IsConstructor && !m.IsStatic && m.HasBody))
        {
            var def = md.GetMethodDefinition((MethodDefinitionHandle)ctor.MetadataToken);
            if (def.RelativeVirtualAddress == 0) continue;
            var reader = module.GetMethodBody(def.RelativeVirtualAddress).GetILReader();
            var previous = ILOpCode.Nop;
            while (reader.RemainingBytes > 0)
            {
                var op = ILParser.DecodeOpCode(ref reader);
                if (op == ILOpCode.Stfld)
                {
                    var field = MetadataTokens.EntityHandle(reader.ReadInt32());
                    if (field.Kind == HandleKind.FieldDefinition)
                        result[field] = (!result.TryGetValue(field, out var wasNull) || wasNull) && previous == ILOpCode.Ldnull;
                }
                else if (op == ILOpCode.Call)
                {
                    var target = MetadataTokens.EntityHandle(reader.ReadInt32());
                    string name = target.Kind switch
                    {
                        HandleKind.MethodDefinition => md.GetString(md.GetMethodDefinition((MethodDefinitionHandle)target).Name),
                        HandleKind.MemberReference => md.GetString(md.GetMemberReference((MemberReferenceHandle)target).Name),
                        _ => "",
                    };
                    if (name == ".ctor") break; // base(...) / this(...) çağrısı: başlatıcı bölümü bitti
                }
                else
                {
                    ILParser.SkipOperand(ref reader, op);
                }
                previous = op;
            }
        }
        return result;
    }

    /// <summary>Bir metodun IL'indeki alan atamalarını ve çağrıları (opcode + hedef) okur.</summary>
    static List<(ILOpCode Op, EntityHandle Token)> ReadIL(MetadataFile module, MethodDefinitionHandle h)
    {
        var list = new List<(ILOpCode, EntityHandle)>();
        var def = module.Metadata.GetMethodDefinition(h);
        if (def.RelativeVirtualAddress == 0) return list;
        var reader = module.GetMethodBody(def.RelativeVirtualAddress).GetILReader();
        while (reader.RemainingBytes > 0)
        {
            var op = ILParser.DecodeOpCode(ref reader);
            if (op is ILOpCode.Stfld or ILOpCode.Call or ILOpCode.Callvirt)
                list.Add((op, MetadataTokens.EntityHandle(reader.ReadInt32())));
            else
                ILParser.SkipOperand(ref reader, op);
        }
        return list;
    }

    static bool SamePath(string a, string b) =>
        string.Equals(a.Replace('/', '\\'), b.Replace('/', '\\'), StringComparison.OrdinalIgnoreCase);

    /// <summary>Uydu kaynağın nötr .resx karşılığını bul (dosya adı veya LogicalName üzerinden).</summary>
    static ProjectItemInfo? FindNeutral(List<ProjectItemInfo> items, string baseName)
    {
        int i = FindNeutralIndex(items, baseName);
        return i >= 0 ? items[i] : null;
    }

    /// <summary>
    /// Kesin eşleşme (LogicalName ya da tam yol) önceliklidir; "Ad.Alan.Form1" için yalnızca "Form1.resx" gibi kısa adlı
    /// bir dosya ancak kesin eşleşme yoksa kabul edilir (yoksa "Resources.resx" yanlışlıkla X.Properties.Resources'a bağlanabilir).
    /// </summary>
    static int FindNeutralIndex(List<ProjectItemInfo> items, string baseName)
    {
        int suffixMatch = -1;
        for (int i = 0; i < items.Count; i++)
        {
            var it = items[i];
            if (!it.ItemType.Equals("EmbeddedResource", StringComparison.OrdinalIgnoreCase) || !it.FileName.EndsWith(".resx", StringComparison.OrdinalIgnoreCase))
                continue;
            if (it.AdditionalProperties != null && it.AdditionalProperties.TryGetValue("LogicalName", out var ln))
            {
                if (ln.Equals(baseName + ".resources", StringComparison.OrdinalIgnoreCase)) return i;
                continue; // başka bir kaynağa sabitlenmiş
            }
            string noExt = it.FileName[..^".resx".Length];
            string dotted = noExt.Replace('\\', '.').Replace('/', '.');
            if (dotted.Equals(baseName, StringComparison.OrdinalIgnoreCase)) return i;
            if (suffixMatch < 0 && baseName.EndsWith("." + dotted, StringComparison.OrdinalIgnoreCase)) suffixMatch = i;
        }
        return suffixMatch;
    }

    static byte[] ReadEmbedded(PEReader pe, ManifestResource res)
    {
        var dir = pe.PEHeaders.CorHeader!.ResourcesDirectory;
        var block = pe.GetSectionData(dir.RelativeVirtualAddress + (int)res.Offset);
        var reader = block.GetReader();
        int length = reader.ReadInt32();
        return reader.ReadBytes(length);
    }
}
