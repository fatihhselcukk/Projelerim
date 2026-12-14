using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using ICSharpCode.Decompiler.Metadata;

namespace DebugToVS.Core;

/// <summary>Debug klasöründeki bir dosyanın ne olduğu.</summary>
public enum AssemblyKind
{
    /// <summary>.NET uygulaması (.exe; .NET 5+ için asıl kodu içeren .dll) — dönüştürülmesi önerilir.</summary>
    Application,
    /// <summary>Büyük ihtimalle ürünün kendi .NET kütüphanesi.</summary>
    OwnLibrary,
    /// <summary>3. parti / harici .NET kütüphanesi — referans olarak kalır.</summary>
    ThirdParty,
    /// <summary>C++/CLI karma derleme: .NET meta verisi var ama içinde yerel kod da var — C#'a çevrilemez.</summary>
    MixedMode,
    /// <summary>.NET 5+ başlatıcı exe'si (apphost) veya içi çıkarılmış tek dosya paketi — derlemede yeniden üretilir.</summary>
    Launcher,
    /// <summary>C/C++ gibi yerel (native) dosya — C#'a dönüştürülemez.</summary>
    Native,
}

public enum PdbKind { None, Portable, Windows, Embedded }

public sealed class AssemblyEntry
{
    public required string FilePath { get; init; }
    public string FileName => Path.GetFileName(FilePath);
    public string AssemblyName { get; init; } = "";
    public string Version { get; init; } = "";
    public string TargetFramework { get; init; } = "";
    public string TargetFrameworkId { get; init; } = "";
    public string Platform { get; init; } = "";
    public AssemblyKind Kind { get; set; }
    public PdbKind Pdb { get; init; }
    public string Company { get; init; } = "";
    public byte[] PublicKey { get; init; } = Array.Empty<byte>();
    public bool HasEntryPoint { get; init; }
    /// <summary>Pencereli (WinExe) uygulama mı? .NET 5+ için apphost exe'sinden okunur.</summary>
    public bool GuiSubsystem { get; set; }
    public bool IsObfuscated { get; init; }
    /// <summary>Costura.Fody ile exe'ye gömülmüş DLL kaynakları.</summary>
    public List<string> EmbeddedAssemblies { get; init; } = new();
    /// <summary>Kültür alt klasörlerindeki uydu kaynak derlemeleri (tr\X.resources.dll …).</summary>
    public List<string> SatelliteAssemblies { get; init; } = new();
    public DateTime LastWriteUtc { get; init; }
    /// <summary>Sınıflandırma gerekçeleri (arayüzde "Notlar" sütunu).</summary>
    public List<string> Reasons { get; } = new();
    /// <summary>Kullanıcıya gösterilecek uyarı/bilgiler.</summary>
    public List<string> Notes { get; } = new();

    public bool IsManaged => Kind is AssemblyKind.Application or AssemblyKind.OwnLibrary or AssemblyKind.ThirdParty;
    public bool IsApplication => Kind == AssemblyKind.Application;
    public bool IsNetCore => TargetFrameworkId.StartsWith(".NETCoreApp", StringComparison.OrdinalIgnoreCase);
    public bool Recommended => Kind is AssemblyKind.Application or AssemblyKind.OwnLibrary;

    public string KindText => Kind switch
    {
        AssemblyKind.Application => "Uygulama (önerilen)",
        AssemblyKind.OwnLibrary => "Ürünün kendi kütüphanesi (tahmini)",
        AssemblyKind.ThirdParty => "3. parti / harici kütüphane",
        AssemblyKind.MixedMode => "C++/CLI karma – dönüştürülemez",
        AssemblyKind.Launcher => "Başlatıcı – derlemede yeniden oluşur",
        _ => "Yerel (C/C++) – dönüştürülemez",
    };

    public string PdbText => Pdb switch
    {
        PdbKind.Portable => "Var (Portable)",
        PdbKind.Windows => "Var (Windows)",
        PdbKind.Embedded => "Gömülü",
        _ => "Yok",
    };

    public string NotesText => string.Join("; ", Notes.Concat(Reasons));
}

public sealed class ScanResult
{
    public List<AssemblyEntry> Entries { get; } = new();
    /// <summary>Taranan klasörler (paket içi çıkarıldıysa çıkarılan klasör de dahil).</summary>
    public List<string> InputDirectories { get; } = new();
    /// <summary>Kullanıcıya gösterilecek tarama bilgileri.</summary>
    public List<string> Messages { get; } = new();
}

/// <summary>Bırakılan klasör/dosyaları inceler ve neyin dönüştürülebileceğini belirler. Hiçbir ürüne özel kural içermez.</summary>
public static class AssemblyScanner
{
    // Çok bilinen kütüphane önekleri: sınıflandırmada yalnızca bir işarettir, tek başına karar vermez.
    static readonly string[] KnownVendorPrefixes =
    {
        "System.", "Microsoft.", "Windows.", "netstandard", "mscorlib", "WindowsBase", "PresentationCore", "PresentationFramework",
        "Newtonsoft.", "log4net", "NLog", "Serilog", "Dapper", "EntityFramework", "Npgsql", "MySql.", "MySqlConnector", "Oracle.", "SQLite",
        "DevExpress.", "Telerik.", "Syncfusion.", "Infragistics", "ComponentOne.", "C1.", "Guna.", "Bunifu.", "MetroFramework", "MaterialSkin",
        "MaterialDesign", "MahApps.", "ControlzEx", "Xceed.", "Emgu.", "OpenCvSharp", "SharpDX", "Vortice.", "OpenTK", "SkiaSharp", "HarfBuzzSharp",
        "Accord.", "AForge.", "MathNet.", "ZedGraph", "ScottPlot", "OxyPlot", "LiveCharts", "ClosedXML", "EPPlus", "OfficeOpenXml", "DocumentFormat.",
        "NPOI", "ExcelDataReader", "itext", "iTextSharp", "PdfSharp", "MigraDoc", "Spire.", "QuestPDF", "ICSharpCode.", "Mono.", "BouncyCastle",
        "RestSharp", "Polly", "AutoMapper", "FluentValidation", "Humanizer", "Castle.", "Autofac", "Ninject", "Unity.", "Prism", "CommunityToolkit.",
        "Tesseract", "ZXing", "zxing", "NAudio", "Google.", "Grpc.", "protobuf", "K4os.", "Hardcodet.", "Interop.", "AxInterop.", "stdole",
        "nunit", "NUnit", "xunit", "Moq", "FluentAssertions", "Costura", "Fody", "Ookii.", "WindowsAPICodePack", "Svg", "Markdig", "YamlDotNet",
        "CsvHelper", "Renci.", "SSH.NET", "MQTTnet", "Opc.", "OpcLabs", "Workstation.UaClient", "S7.Net", "Sharp7", "NModbus", "EasyModbus",
        "HslCommunication", "Basler.", "Matrox.", "Cognex.", "Euresys.", "Halcon", "halcondotnet", "MvCamCtrl", "MvCameraControl", "TIS.Imaging",
        "Thorlabs.", "uEye", "Spinnaker", "SpinnakerNET", "PylonC", "IronBarCode", "IronOcr", "IronPdf", "Aspose.", "GemBox.",
    };

    // Obfuscator'ların derlemeye eklediği bilinen işaret tipleri.
    static readonly string[] ObfuscatorMarkers =
    {
        "ConfusedByAttribute", "DotfuscatorAttribute", "PoweredByAttribute", "BabelAttribute", "BabelObfuscatorAttribute", "ObfuscatedByGoliath",
        "CryptoObfuscator", "Xenocode", "NETGuard", "ZYXDNGuarder", "YanoAttribute", "ObfuscatedByAgileDotNet", "SecureTeam.Attributes",
        "BeeByteObfuscator", "EazfuscatorAttribute", "SmartAssembly.Attributes", "DNGuard", "ObfuscatorAttribute",
    };

    public static ScanResult Scan(IEnumerable<string> paths)
    {
        var result = new ScanResult();
        var files = new List<string>();
        foreach (var raw in paths)
        {
            string p = Path.GetFullPath(raw);
            if (Directory.Exists(p))
            {
                files.AddRange(SafeFiles(p).Where(IsCandidate));
                AddDir(result, p);
            }
            else if (File.Exists(p) && IsCandidate(p))
            {
                files.Add(p);
                AddDir(result, Path.GetDirectoryName(p)!);
                // .NET 5+ : apphost exe bırakıldıysa asıl kod aynı adlı .dll'dedir
                if (p.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    string dll = Path.ChangeExtension(p, ".dll");
                    if (File.Exists(dll)) files.Add(dll);
                }
            }
        }

        var unique = files.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var entries = new List<AssemblyEntry>();
        foreach (var f in unique)
        {
            // Tek dosya (single-file) yayınlanmış .NET uygulaması: içini çıkar ve onu tara
            if (f.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && BundleExtractor.IsBundle(f))
            {
                try
                {
                    var (folder, count) = BundleExtractor.Extract(f);
                    result.Messages.Add($"📦 {Path.GetFileName(f)} tek dosya paketi: içindeki {count} dosya çıkarıldı → {folder}");
                    // Paketin yanındaki .pdb'ler (değişken adları için) çıkarılan DLL'lerin yanına
                    foreach (var dll in SafeFiles(folder).Where(x => x.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)))
                    {
                        string pdb = Path.Combine(Path.GetDirectoryName(f)!, Path.GetFileNameWithoutExtension(dll) + ".pdb");
                        if (File.Exists(pdb)) File.Copy(pdb, Path.ChangeExtension(dll, ".pdb"), true);
                    }
                    AddDir(result, folder);
                    var launcher = new AssemblyEntry { FilePath = f, Kind = AssemblyKind.Launcher, AssemblyName = Path.GetFileNameWithoutExtension(f) };
                    launcher.Reasons.Add("tek dosya paketi, içi çıkarıldı");
                    entries.Add(launcher);
                    foreach (var inner in SafeFiles(folder).Where(IsCandidate))
                        entries.Add(Inspect(inner));
                    continue;
                }
                catch (Exception ex)
                {
                    result.Messages.Add($"⚠ {Path.GetFileName(f)} tek dosya paketi açılamadı: {ex.Message}");
                }
            }
            entries.Add(Inspect(f));
        }

        PairAppHosts(entries, result);
        Classify(entries);
        FindSatellites(entries);

        foreach (var e in entries.Where(x => x.IsObfuscated))
            result.Messages.Add($"⚠ {e.FileName} karıştırılmış (obfuscated) görünüyor: çıkan kod okunaksız olabilir ve derlenmeyebilir.");
        foreach (var e in entries.Where(x => x.EmbeddedAssemblies.Count > 0))
            result.Messages.Add($"📎 {e.FileName} içinde {e.EmbeddedAssemblies.Count} gömülü DLL var (Costura.Fody); dönüştürmede çıkarılıp lib\\ klasörüne konacak.");
        foreach (var e in entries.Where(x => x.SatelliteAssemblies.Count > 0))
            result.Messages.Add($"🌐 {e.FileName} için {e.SatelliteAssemblies.Count} dil paketi bulundu ({string.Join(", ", e.SatelliteAssemblies.Select(s => Path.GetFileName(Path.GetDirectoryName(s))))}); .resx olarak projeye eklenecek.");
        foreach (var e in entries.Where(x => x.Kind == AssemblyKind.MixedMode))
            result.Messages.Add($"ℹ {e.FileName} C++/CLI karma derleme: C#'a çevrilemez, referans olarak kullanılacak.");

        result.Entries.AddRange(entries
            .OrderBy(e => e.Kind)
            .ThenBy(e => e.FileName, StringComparer.OrdinalIgnoreCase));

        if (!result.Entries.Any(e => e.IsManaged) && result.Entries.Count > 0)
            result.Messages.Add("✗ Burada .NET derlemesi yok. Bu ürün C/C++ gibi yerel bir dille yazılmış olabilir; bu tür programlar kaynak koda çevrilemez.");
        return result;
    }

    static void AddDir(ScanResult r, string dir)
    {
        if (!r.InputDirectories.Contains(dir, StringComparer.OrdinalIgnoreCase)) r.InputDirectories.Add(dir);
    }

    static bool IsCandidate(string path)
    {
        var ext = Path.GetExtension(path);
        if (!ext.Equals(".exe", StringComparison.OrdinalIgnoreCase) && !ext.Equals(".dll", StringComparison.OrdinalIgnoreCase))
            return false;
        return !path.EndsWith(".vshost.exe", StringComparison.OrdinalIgnoreCase);
    }

    // ------------------------------------------------------------------ tek dosya inceleme

    public static AssemblyEntry Inspect(string path)
    {
        DateTime lastWrite = DateTime.MinValue;
        try { lastWrite = File.GetLastWriteTimeUtc(path); } catch { }
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var pe = new PEReader(stream, PEStreamOptions.LeaveOpen);
            bool gui = pe.PEHeaders.PEHeader?.Subsystem == Subsystem.WindowsGui;
            if (!pe.HasMetadata)
                return new AssemblyEntry { FilePath = path, Kind = AssemblyKind.Native, AssemblyName = Path.GetFileNameWithoutExtension(path), GuiSubsystem = gui, LastWriteUtc = lastWrite };

            var md = pe.GetMetadataReader();
            if (!md.IsAssembly)
                return new AssemblyEntry { FilePath = path, Kind = AssemblyKind.Native, AssemblyName = Path.GetFileNameWithoutExtension(path), LastWriteUtc = lastWrite };

            var def = md.GetAssemblyDefinition();
            string name = md.GetString(def.Name);
            byte[] publicKey = def.PublicKey.IsNil ? Array.Empty<byte>() : md.GetBlobBytes(def.PublicKey);

            string tfm = "";
            try { tfm = md.DetectTargetFrameworkId(path) ?? ""; } catch { }

            bool hasEmbeddedPdb = false;
            try { hasEmbeddedPdb = pe.ReadDebugDirectory().Any(d => d.Type == DebugDirectoryEntryType.EmbeddedPortablePdb); } catch { }

            var cor = pe.PEHeaders.CorHeader!;
            bool ilOnly = (cor.Flags & CorFlags.ILOnly) != 0;
            bool hasEntry = cor.EntryPointTokenOrRelativeVirtualAddress != 0;

            var costura = md.ManifestResources
                .Select(h => md.GetString(md.GetManifestResource(h).Name))
                .Where(n => n.StartsWith("costura", StringComparison.OrdinalIgnoreCase)
                            && (n.EndsWith(".dll.compressed", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)))
                .ToList();

            bool isExe = path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
            var entry = new AssemblyEntry
            {
                FilePath = path,
                AssemblyName = name,
                Version = def.Version.ToString(),
                TargetFrameworkId = tfm,
                TargetFramework = FriendlyFramework(tfm),
                Platform = DetectPlatform(pe.PEHeaders),
                Kind = !ilOnly ? AssemblyKind.MixedMode : isExe ? AssemblyKind.Application : AssemblyKind.ThirdParty,
                Pdb = hasEmbeddedPdb ? PdbKind.Embedded : DetectPdb(path),
                Company = ReadAssemblyAttributeString(md, "AssemblyCompanyAttribute") ?? "",
                PublicKey = publicKey,
                HasEntryPoint = hasEntry,
                GuiSubsystem = gui,
                IsObfuscated = LooksObfuscated(md),
                EmbeddedAssemblies = costura,
                LastWriteUtc = lastWrite,
            };
            return entry;
        }
        catch (BadImageFormatException)
        {
            return new AssemblyEntry { FilePath = path, Kind = AssemblyKind.Native, AssemblyName = Path.GetFileNameWithoutExtension(path), LastWriteUtc = lastWrite };
        }
        catch (Exception ex)
        {
            var e = new AssemblyEntry { FilePath = path, Kind = AssemblyKind.Native, AssemblyName = Path.GetFileNameWithoutExtension(path), LastWriteUtc = lastWrite };
            e.Notes.Add("okunamadı: " + ex.Message);
            return e;
        }
    }

    // ------------------------------------------------------------------ sınıflandırma

    /// <summary>.NET 5+ : X.exe (yerel başlatıcı) + X.dll (asıl kod) eşleşmesi.</summary>
    static void PairAppHosts(List<AssemblyEntry> entries, ScanResult result)
    {
        foreach (var dll in entries.Where(e => e.Kind is AssemblyKind.ThirdParty && e.FilePath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)).ToList())
        {
            string exePath = Path.ChangeExtension(dll.FilePath, ".exe");
            string runtimeConfig = Path.ChangeExtension(dll.FilePath, ".runtimeconfig.json");
            var exe = entries.FirstOrDefault(e => e.FilePath.Equals(exePath, StringComparison.OrdinalIgnoreCase));
            bool isApp = dll.HasEntryPoint && (exe?.Kind == AssemblyKind.Native || File.Exists(runtimeConfig));
            if (!isApp) continue;

            dll.Kind = AssemblyKind.Application;
            dll.Reasons.Add(".NET 5+ uygulamasının asıl kodu");
            if (exe != null && exe.Kind == AssemblyKind.Native)
            {
                exe.Kind = AssemblyKind.Launcher;
                exe.Reasons.Add($"{dll.FileName} için başlatıcı (apphost)");
                dll.GuiSubsystem = exe.GuiSubsystem;
            }
            result.Messages.Add($"ℹ {dll.FileName}: .NET 5+ uygulaması algılandı" + (exe != null ? $" ({exe.FileName} yalnızca başlatıcı, derlemede yeniden oluşur)." : "."));
        }
    }

    /// <summary>
    /// DLL'leri "ürünün kendi kütüphanesi" / "3. parti" olarak ayırır. Ürüne özel kural yok; puanlamada şu işaretler kullanılır:
    /// PDB varlığı, uygulamayla aynı imza (strong-name) ve şirket adı, aynı anda derlenmiş olması, bilinen kütüphane adı, NuGet önbelleği.
    /// </summary>
    static void Classify(List<AssemblyEntry> entries)
    {
        var apps = entries.Where(e => e.Kind == AssemblyKind.Application).ToList();
        var appCompanies = apps.Select(a => a.Company).Where(c => c.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var appKeys = apps.Where(a => a.PublicKey.Length > 0).Select(a => Convert.ToBase64String(a.PublicKey)).ToHashSet();
        var appTimes = apps.Select(a => a.LastWriteUtc).Where(t => t > DateTime.MinValue).ToList();

        foreach (var e in entries.Where(x => x.Kind == AssemblyKind.ThirdParty))
        {
            int score = 0;
            if (e.Pdb != PdbKind.None) { score += 3; e.Reasons.Add("PDB var"); }

            bool sameKey = e.PublicKey.Length > 0 && appKeys.Contains(Convert.ToBase64String(e.PublicKey));
            if (sameKey) { score += 3; e.Reasons.Add("uygulamayla aynı imza"); }
            else if (e.PublicKey.Length > 0) { score -= 3; e.Reasons.Add("başka imzalı (strong-name)"); }

            if (e.Company.Length > 0)
            {
                if (appCompanies.Contains(e.Company)) { score += 3; e.Reasons.Add($"aynı şirket: {e.Company}"); }
                else if (appCompanies.Count > 0) { score -= 2; e.Reasons.Add($"şirket: {e.Company}"); }
                if (e.Company.Contains("Microsoft", StringComparison.OrdinalIgnoreCase) && !appCompanies.Contains(e.Company)) score -= 3;
            }

            if (appTimes.Any(t => Math.Abs((t - e.LastWriteUtc).TotalMinutes) < 15))
            {
                score += 1; e.Reasons.Add("uygulamayla aynı anda derlenmiş");
            }

            if (IsKnownVendor(e.AssemblyName)) { score -= 5; e.Reasons.Add("bilinen kütüphane"); }
            if (IsInNuGetCache(e.AssemblyName)) { score -= 3; e.Reasons.Add("NuGet paketi"); }

            if (score >= 3) e.Kind = AssemblyKind.OwnLibrary;
        }
    }

    /// <summary>tr\X.resources.dll gibi dil paketlerini ilgili derlemeye bağlar.</summary>
    static void FindSatellites(List<AssemblyEntry> entries)
    {
        foreach (var e in entries.Where(x => x.IsManaged))
        {
            string dir = Path.GetDirectoryName(e.FilePath)!;
            foreach (var sub in SafeDirs(dir))
            {
                string sat = Path.Combine(sub, e.AssemblyName + ".resources.dll");
                if (File.Exists(sat) && IsCultureName(Path.GetFileName(sub)))
                    e.SatelliteAssemblies.Add(sat);
            }
        }
    }

    public static bool IsCultureName(string name)
    {
        try { return name.Length > 0 && System.Globalization.CultureInfo.GetCultureInfo(name).Name.Equals(name, StringComparison.OrdinalIgnoreCase); }
        catch { return false; }
    }

    static bool IsKnownVendor(string name) =>
        KnownVendorPrefixes.Any(p => name.StartsWith(p, StringComparison.OrdinalIgnoreCase));

    static bool IsInNuGetCache(string name)
    {
        string root = Environment.GetEnvironmentVariable("NUGET_PACKAGES")
                      ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");
        try { return Directory.Exists(Path.Combine(root, name.ToLowerInvariant())); } catch { return false; }
    }

    static bool LooksObfuscated(MetadataReader md)
    {
        int total = 0, weird = 0;
        foreach (var h in md.TypeDefinitions)
        {
            var td = md.GetTypeDefinition(h);
            string n = md.GetString(td.Name);
            string ns = md.GetString(td.Namespace);
            if (ObfuscatorMarkers.Any(m => n.Equals(m, StringComparison.Ordinal) || (ns + "." + n).Contains(m, StringComparison.Ordinal)))
                return true;
            if (n == "<Module>" || n.StartsWith('<')) continue;
            total++;
            if (n.Any(IsWeirdIdentifierChar))
                weird++;
        }
        return total >= 10 && weird * 10 >= total * 3; // tip adlarının %30'undan fazlası okunamaz karakterli
    }

    /// <summary>Görünmez, kontrol veya özel kullanım alanı karakterleri (obfuscator'ların tipik ürünü). Türkçe/Çince harfler normaldir.</summary>
    static bool IsWeirdIdentifierChar(char c)
    {
        if (c is '_' or '`' or '$' or '@' or '-' or '.') return false;
        var cat = char.GetUnicodeCategory(c);
        if (cat is System.Globalization.UnicodeCategory.Format or System.Globalization.UnicodeCategory.Control
            or System.Globalization.UnicodeCategory.PrivateUse or System.Globalization.UnicodeCategory.Surrogate
            or System.Globalization.UnicodeCategory.OtherNotAssigned) return true;
        return !char.IsLetterOrDigit(c);
    }

    static string? ReadAssemblyAttributeString(MetadataReader md, string attributeName)
    {
        foreach (var h in md.GetAssemblyDefinition().GetCustomAttributes())
        {
            var ca = md.GetCustomAttribute(h);
            string? typeName = ca.Constructor.Kind switch
            {
                HandleKind.MemberReference when md.GetMemberReference((MemberReferenceHandle)ca.Constructor).Parent.Kind == HandleKind.TypeReference
                    => md.GetString(md.GetTypeReference((TypeReferenceHandle)md.GetMemberReference((MemberReferenceHandle)ca.Constructor).Parent).Name),
                HandleKind.MethodDefinition
                    => md.GetString(md.GetTypeDefinition(md.GetMethodDefinition((MethodDefinitionHandle)ca.Constructor).GetDeclaringType()).Name),
                _ => null,
            };
            if (typeName != attributeName) continue;
            try
            {
                var br = md.GetBlobReader(ca.Value);
                if (br.Length < 3 || br.ReadUInt16() != 1) continue;
                return br.ReadSerializedString()?.Trim();
            }
            catch { }
        }
        return null;
    }

    static PdbKind DetectPdb(string assemblyPath)
    {
        string pdb = Path.ChangeExtension(assemblyPath, ".pdb");
        if (!File.Exists(pdb)) return PdbKind.None;
        try
        {
            using var fs = File.OpenRead(pdb);
            var buf = new byte[4];
            if (fs.Read(buf, 0, 4) < 4) return PdbKind.None;
            if (buf[0] == (byte)'B' && buf[1] == (byte)'S' && buf[2] == (byte)'J' && buf[3] == (byte)'B') return PdbKind.Portable;
            return PdbKind.Windows; // "Microsoft C/C++ MSF 7.00"
        }
        catch { return PdbKind.None; }
    }

    static string DetectPlatform(PEHeaders headers)
    {
        var cor = headers.CorHeader;
        var machine = headers.CoffHeader.Machine;
        if (cor == null) return "";
        return machine switch
        {
            Machine.Amd64 => "x64",
            Machine.Arm64 => "ARM64",
            Machine.I386 when (cor.Flags & CorFlags.Requires32Bit) != 0 => "x86",
            Machine.I386 when (cor.Flags & CorFlags.Prefers32Bit) != 0 => "AnyCPU (32-bit tercihli)",
            Machine.I386 => "AnyCPU",
            _ => machine.ToString(),
        };
    }

    /// <summary>".NETFramework,Version=v4.8" → ".NET Framework 4.8"</summary>
    public static string FriendlyFramework(string tfm)
    {
        if (string.IsNullOrEmpty(tfm)) return "";
        var parts = tfm.Split(',');
        string id = parts[0];
        string ver = parts.FirstOrDefault(p => p.StartsWith("Version=", StringComparison.OrdinalIgnoreCase))?.Substring(8).TrimStart('v') ?? "";
        return id switch
        {
            ".NETFramework" => ".NET Framework " + ver,
            ".NETCoreApp" => (Version.TryParse(ver, out var v) && v.Major >= 5 ? ".NET " : ".NET Core ") + ver,
            ".NETStandard" => ".NET Standard " + ver,
            _ => tfm,
        };
    }

    // ------------------------------------------------------------------ örnek klasörler

    /// <summary>Örnek olarak sunulacak bin\...\Debug (ve Release) klasörlerini bulur.</summary>
    public static List<(string Label, string Folder)> FindSampleFolders(string root, int maxDepth = 7)
    {
        var result = new List<(string, string)>();
        if (!Directory.Exists(root)) return result;
        string[] skip = { ".git", ".vs", "node_modules", "obj", "packages", "TestResults" };

        void Walk(string dir, int depth)
        {
            if (depth > maxDepth) return;
            foreach (var sub in SafeDirs(dir))
            {
                string name = Path.GetFileName(sub);
                if (skip.Contains(name, StringComparer.OrdinalIgnoreCase)) continue;
                bool isBuildDir = (name.Equals("Debug", StringComparison.OrdinalIgnoreCase) || name.Equals("Release", StringComparison.OrdinalIgnoreCase))
                                  && sub.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
                if (isBuildDir)
                {
                    // net8.0-windows gibi alt klasörler dahil, exe içeren her çıktı klasörü
                    foreach (var candidate in new[] { sub }.Concat(SafeDirs(sub)))
                    {
                        string? exe = SafeFiles(candidate).FirstOrDefault(f => f.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && !f.EndsWith(".vshost.exe", StringComparison.OrdinalIgnoreCase));
                        if (exe == null) continue;
                        string rel = Path.GetRelativePath(root, candidate);
                        string repo = rel.Split(Path.DirectorySeparatorChar)[0];
                        result.Add(($"{Path.GetFileName(exe)}  —  {repo}  ({rel})", candidate));
                    }
                    continue;
                }
                Walk(sub, depth + 1);
            }
        }

        Walk(root, 0);
        return result.OrderBy(r => r.Item1, StringComparer.OrdinalIgnoreCase).ToList();
    }

    internal static string[] SafeFiles(string dir) { try { return Directory.GetFiles(dir); } catch { return Array.Empty<string>(); } }
    internal static string[] SafeDirs(string dir) { try { return Directory.GetDirectories(dir); } catch { return Array.Empty<string>(); } }
}
