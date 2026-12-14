using System.Diagnostics;
using System.Text.RegularExpressions;

namespace DebugToVS.Core;

public sealed record BuildResult(int ExitCode, int Errors, int Warnings, List<string> ErrorLines, Dictionary<string, string> Outputs)
{
    public bool Succeeded => ExitCode == 0 && Errors == 0;
}

/// <summary>Oluşturulan çözümü Visual Studio'nun MSBuild'i ile derlemeyi dener.</summary>
public static partial class BuildTester
{
    public static string? FindMSBuild()
    {
        // 1) vswhere (Visual Studio Installer ile gelir)
        string vswhere = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            "Microsoft Visual Studio", "Installer", "vswhere.exe");
        if (File.Exists(vswhere))
        {
            try
            {
                var psi = new ProcessStartInfo(vswhere,
                    "-latest -prerelease -products * -requires Microsoft.Component.MSBuild -find MSBuild\\**\\Bin\\MSBuild.exe")
                { RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true };
                using var p = Process.Start(psi)!;
                string? first = p.StandardOutput.ReadToEnd()
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault(l => l.EndsWith("MSBuild.exe", StringComparison.OrdinalIgnoreCase) && !l.Contains("\\amd64\\") && !l.Contains("\\arm64\\"));
                p.WaitForExit(10000);
                if (first != null && File.Exists(first)) return first;
            }
            catch { }
        }

        // 2) Bilinen kurulum yolları
        foreach (var pf in new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) })
        {
            string vs = Path.Combine(pf, "Microsoft Visual Studio");
            if (!Directory.Exists(vs)) continue;
            var hit = Directory.EnumerateDirectories(vs)
                .SelectMany(ver => SafeDirs(ver))
                .Select(ed => Path.Combine(ed, "MSBuild", "Current", "Bin", "MSBuild.exe"))
                .Where(File.Exists)
                .OrderByDescending(x => x, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
            if (hit != null) return hit;
        }
        return null;
    }

    public static async Task<BuildResult> BuildAsync(string solutionPath, IProgress<string> log, CancellationToken ct)
    {
        string? msbuild = FindMSBuild();
        string exe; string args;
        string quoted = "\"" + solutionPath + "\"";
        if (msbuild != null)
        {
            exe = msbuild;
            args = $"{quoted} -restore -m -nologo -v:minimal -p:Configuration=Debug";
        }
        else
        {
            log.Report("Visual Studio MSBuild bulunamadı, 'dotnet build' deneniyor (WinForms .NET Framework projelerinde eksik kalabilir).");
            exe = "dotnet";
            args = $"build {quoted} -nologo -v:minimal -c Debug";
        }
        log.Report($"> {Path.GetFileName(exe)} {args}");

        var psi = new ProcessStartInfo(exe, args)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(solutionPath)!,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
        };

        int errors = 0, warnings = 0;
        var errorLines = new List<string>();
        var outputs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var seen = new HashSet<string>();
        using var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };

        void OnLine(string? line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;
            if (!seen.Add(line)) return; // -m ile aynı satır iki kez gelebilir
            var om = OutputRegex().Match(line);
            if (om.Success) outputs[om.Groups["name"].Value] = om.Groups["path"].Value.Trim();
            if (ErrorRegex().IsMatch(line))
            {
                Interlocked.Increment(ref errors);
                lock (errorLines) if (errorLines.Count < 200) errorLines.Add(line.Trim());
                log.Report("  ✗ " + Shorten(line, solutionPath));
            }
            else if (WarningRegex().IsMatch(line))
            {
                Interlocked.Increment(ref warnings);
            }
            else if (!line.Contains("warning", StringComparison.OrdinalIgnoreCase))
            {
                log.Report("  " + line.Trim());
            }
        }

        proc.OutputDataReceived += (_, e) => { lock (seen) OnLine(e.Data); };
        proc.ErrorDataReceived += (_, e) => { lock (seen) OnLine(e.Data); };
        proc.Start();
        proc.BeginOutputReadLine();
        proc.BeginErrorReadLine();

        using (ct.Register(() => { try { proc.Kill(true); } catch { } }))
            await proc.WaitForExitAsync(ct).ConfigureAwait(false);

        return new BuildResult(proc.ExitCode, errors, warnings, errorLines, outputs);
    }

    static string Shorten(string line, string solutionPath)
    {
        string dir = Path.GetDirectoryName(solutionPath)! + "\\";
        line = line.Replace(dir, "", StringComparison.OrdinalIgnoreCase).Trim();
        // Satır sonundaki " [proje.csproj]" kısmını at
        int i = line.LastIndexOf(" [", StringComparison.Ordinal);
        return i > 0 && line.EndsWith(']') ? line[..i] : line;
    }

    static string[] SafeDirs(string dir) { try { return Directory.GetDirectories(dir); } catch { return Array.Empty<string>(); } }

    /// <summary>MSBuild özeti: "  ProjeAdı -> C:\...\bin\Debug\ProjeAdı.exe"</summary>
    [GeneratedRegex(@"^\s*(?<name>[^\s]+) -> (?<path>[A-Za-z]:\\.+)$")]
    private static partial Regex OutputRegex();

    [GeneratedRegex(@":\s*(error|hata)\s+[A-Z]+\d+", RegexOptions.IgnoreCase)]
    private static partial Regex ErrorRegex();

    [GeneratedRegex(@":\s*(warning|uyarı)\s+[A-Z]+\d+", RegexOptions.IgnoreCase)]
    private static partial Regex WarningRegex();
}
