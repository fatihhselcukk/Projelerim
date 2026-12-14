using DebugToVS.Core;

// Kullanım: TestHarness <girdi klasörü> <çıktı klasörü> [classic] [build] [data] [log=<dosya>] [+ek.dll ...]
//   classic : klasik .csproj biçimi (varsayılan: SDK-style)
//   build   : dönüştürdükten sonra MSBuild ile derle ve dosya karşılaştırması yap
//   data    : çalışma verilerini de kopyala
// Çıkış kodu: 0 = başarılı, 1 = derleme hatası, 2 = dönüştürülecek dosya yok
var input = args[0];
var output = args[1];
bool sdk = !args.Contains("classic");
bool build = args.Contains("build");
bool data = args.Contains("data");
string? logPath = args.FirstOrDefault(a => a.StartsWith("log="))?[4..];
using var logFile = logPath != null ? new StreamWriter(logPath, false, new System.Text.UTF8Encoding(true)) : null;

void Write(string line)
{
    Console.WriteLine(line);
    lock (Console.Out) logFile?.WriteLine(line);
}
var log = new Prog<string>(Write);

var scan = AssemblyScanner.Scan(new[] { input });
foreach (var m in scan.Messages) Write("[tarama] " + m);
foreach (var e in scan.Entries.Where(e => e.Kind != AssemblyKind.Native))
    Write($"{(e.Recommended ? "[x]" : "[ ]")} {e.FileName,-40} {e.KindText,-36} {e.TargetFramework,-20} {e.Platform,-7} {e.PdbText,-14} {e.NotesText}");
Write($"   (+{scan.Entries.Count(e => e.Kind == AssemblyKind.Native)} yerel dosya)");

var extra = args.Where(a => a.StartsWith("+")).Select(a => a[1..]).ToList();
var sel = scan.Entries.Where(e => e.IsManaged && (e.Recommended || extra.Contains(e.FileName, StringComparer.OrdinalIgnoreCase))).ToList();
if (sel.Count == 0) { Write("SONUÇ: dönüştürülecek .NET dosyası yok"); return 2; }

var result = new ProjectConverter(log).Convert(sel, new ConversionOptions
{
    OutputDirectory = output,
    SolutionName = sel[0].AssemblyName,
    SdkStyleProject = sdk,
    CopyDependencies = true,
    CopyRuntimeData = data,
    InputDirectories = scan.InputDirectories,
    ExcludedFiles = scan.Entries.Where(e => e.Kind == AssemblyKind.Launcher).Select(e => e.FilePath).ToList(),
}, CancellationToken.None);
Write($"SLN: {result.SolutionPath}  çözülemeyen tip={result.TotalErrors}  süre={result.Elapsed.TotalSeconds:N1} sn");
foreach (var l in DesignerChecker.Describe(result.ToDo, int.MaxValue)) Write(l);
Write($"YAPILACAK: {result.ToDo.Count}");

if (!build) return 0;
var b = await BuildTester.BuildAsync(result.SolutionPath, log, CancellationToken.None);
Write($"DERLEME: çıkış={b.ExitCode} hata={b.Errors} uyarı={b.Warnings}");
if (!b.Succeeded) return 1;
foreach (var l in OutputVerifier.VerifyBuild(result, b)) Write(l);
return 0;

sealed class Prog<T>(Action<T> a) : IProgress<T> { public void Report(T v) => a(v); }
