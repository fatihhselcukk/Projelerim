using System.Diagnostics;
using DebugToVS.Core;

namespace DebugToVS;

public partial class MainForm : Form
{
    readonly string[] startupArgs;
    List<AssemblyEntry> entries = new();
    List<string> inputDirs = new();
    CancellationTokenSource? cts;
    string? lastSolution;
    bool busy;
    bool populating;

    static readonly string DefaultOutputRoot =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DebugToVS");

    public MainForm(string[] args)
    {
        startupArgs = args;
        InitializeComponent();

        lvAssemblies.Groups.Add(new ListViewGroup(nameof(AssemblyKind.Application), "Uygulamalar"));
        lvAssemblies.Groups.Add(new ListViewGroup(nameof(AssemblyKind.OwnLibrary), "Ürünün kendi kütüphaneleri (tahmini — 'Notlar' sütununda nedeni yazar)"));
        lvAssemblies.Groups.Add(new ListViewGroup(nameof(AssemblyKind.ThirdParty), "3. parti / harici .NET kütüphaneleri — referans olarak kalır (isterseniz işaretleyip dönüştürebilirsiniz)"));
        lvAssemblies.Groups.Add(new ListViewGroup(nameof(AssemblyKind.MixedMode), "C++/CLI karma derlemeler — C#'a çevrilemez, referans olarak kalır"));
        lvAssemblies.Groups.Add(new ListViewGroup(nameof(AssemblyKind.Launcher), "Başlatıcılar / paketler — derlemede yeniden oluşur"));
        lvAssemblies.Groups.Add(new ListViewGroup(nameof(AssemblyKind.Native), "Yerel (C/C++) dosyalar — dönüştürülemez, olduğu gibi kopyalanır"));

        toolTip.SetToolTip(chkUsePdb, "Debug klasöründeki .pdb dosyasından yerel değişken adlarını okur. Kapalıysa 'num', 'text' gibi otomatik adlar verilir.");
        toolTip.SetToolTip(chkSdkStyle, "Açık: kısa, modern .csproj (VS 2019+).\nKapalı: eski tip .csproj (her dosya tek tek listelenir).");
        toolTip.SetToolTip(chkCopyDeps, "3. parti ve yerel DLL'ler çözümdeki lib\\ klasörüne kopyalanır ve projeler oraya bağlanır.\nBöylece çözüm, orijinal Debug klasörü silinse bile derlenir.");
        toolTip.SetToolTip(chkCopyData, "Debug klasöründeki diğer dosya/klasörler (ayarlar, kalibrasyon, modeller…) de kopyalanır.\nProgramı Visual Studio'dan F5 ile çalıştırmak için gerekir.");
        toolTip.SetToolTip(chkBuildAfter, "Oluşan çözüm Visual Studio'nun MSBuild'i ile derlenir; hatalar aşağıdaki günlükte listelenir.");
        toolTip.SetToolTip(btnSamples, "Belgeler\\GitHub altındaki bin\\...\\Debug klasörleri (SiLite, Akim Vision vb.)");
    }

    // ------------------------------------------------------------------ açılış

    async void MainForm_Load(object? sender, EventArgs e)
    {
        splitMain.SplitterDistance = (int)(splitMain.Height * 0.62);
        Log("DebugToVS hazır. Bir Debug klasörünü pencereye sürükleyin veya 'Örnek projeler'den birini seçin.");
        if (startupArgs.Length > 0)
            await LoadInputsAsync(startupArgs);
        await LoadSamplesAsync();
    }

    async Task LoadSamplesAsync()
    {
        var roots = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "GitHub"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "source", "repos"),
        };
        var found = await Task.Run(() => roots.SelectMany(r => AssemblyScanner.FindSampleFolders(r)).ToList());

        samplesMenu.Items.Clear();
        foreach (var (label, folder) in found)
        {
            var item = new ToolStripMenuItem(label) { ToolTipText = folder };
            item.Click += async (_, _) => await LoadInputsAsync(new[] { folder });
            samplesMenu.Items.Add(item);
        }
        if (found.Count == 0)
            samplesMenu.Items.Add(new ToolStripMenuItem("Belgeler\\GitHub altında bin\\Debug klasörü bulunamadı") { Enabled = false });
        btnSamples.Text = $"⭐ Örnek projeler ({found.Count}) ▾";
    }

    void btnSamples_Click(object? sender, EventArgs e) =>
        samplesMenu.Show(btnSamples, new Point(0, btnSamples.Height));

    // ------------------------------------------------------------------ girdi seçimi

    void OnDragEnter(object? sender, DragEventArgs e)
    {
        if (!busy && e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
            panelDrop.BackColor = Color.FromArgb(214, 232, 252);
        }
        else e.Effect = DragDropEffects.None;
    }

    void OnDragLeave(object? sender, EventArgs e) => panelDrop.BackColor = Color.FromArgb(240, 245, 252);

    async void OnDragDrop(object? sender, DragEventArgs e)
    {
        OnDragLeave(sender, e);
        if (busy) return;
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] paths && paths.Length > 0)
            await LoadInputsAsync(paths);
    }

    async void btnBrowseFolder_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Derlenmiş programın bulunduğu klasörü seçin (ör. bin\\x64\\Debug)",
            UseDescriptionForTitle = true,
        };
        if (inputDirs.Count > 0) dlg.InitialDirectory = inputDirs[0];
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadInputsAsync(new[] { dlg.SelectedPath });
    }

    async void btnBrowseFiles_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Dönüştürülecek .exe / .dll dosyalarını seçin",
            Filter = ".NET programları (*.exe;*.dll)|*.exe;*.dll|Tüm dosyalar (*.*)|*.*",
            Multiselect = true,
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadInputsAsync(dlg.FileNames);
    }

    async Task LoadInputsAsync(string[] paths)
    {
        if (busy) return;
        SetStatus("Dosyalar inceleniyor…");
        ScanResult scan;
        try
        {
            scan = await Task.Run(() => AssemblyScanner.Scan(paths));
        }
        catch (Exception ex)
        {
            Log("✗ Okuma hatası: " + ex.Message);
            SetStatus("Okuma hatası");
            return;
        }

        if (scan.Entries.Count == 0)
        {
            Log($"Bu konumda .exe / .dll bulunamadı: {string.Join(", ", paths)}");
            SetStatus("Dosya bulunamadı");
            return;
        }

        entries = scan.Entries;
        inputDirs = scan.InputDirectories;
        lastSolution = null;
        btnOpenVS.Enabled = btnOpenFolder.Enabled = false;

        populating = true;
        lvAssemblies.BeginUpdate();
        lvAssemblies.Items.Clear();
        foreach (var en in entries)
        {
            var item = new ListViewItem(en.FileName)
            {
                Tag = en,
                Checked = en.Recommended,
                ToolTipText = en.FilePath,
                Group = lvAssemblies.Groups[en.Kind.ToString()],
            };
            item.SubItems.Add(en.KindText);
            item.SubItems.Add(en.TargetFramework);
            item.SubItems.Add(en.Platform);
            item.SubItems.Add(en.Version);
            item.SubItems.Add(en.PdbText);
            item.SubItems.Add(en.NotesText);
            if (!en.IsManaged) item.ForeColor = SystemColors.GrayText;
            if (en.IsObfuscated) item.ForeColor = Color.DarkOrange;
            if (en.Kind == AssemblyKind.Application) item.Font = new Font(lvAssemblies.Font, FontStyle.Bold);
            lvAssemblies.Items.Add(item);
        }
        lvAssemblies.EndUpdate();
        populating = false;

        // Varsayılan çözüm adı ve çıktı klasörü
        var main = entries.FirstOrDefault(x => x.Kind == AssemblyKind.Application) ?? entries.FirstOrDefault(x => x.IsManaged);
        string name = main?.AssemblyName ?? Path.GetFileName(inputDirs[0]);
        txtSolutionName.Text = name;
        txtOutput.Text = UniqueFolder(Path.Combine(DefaultOutputRoot, name));

        int managed = entries.Count(x => x.IsManaged), other = entries.Count - managed;
        Log("");
        Log($"📂 {string.Join(", ", inputDirs)}");
        Log($"   {managed} .NET dosyası, {other} dönüştürülemeyen dosya (yerel / C++/CLI / başlatıcı) bulundu.");
        foreach (var m in scan.Messages) Log("   " + m);
        if (entries.Any(x => x.Recommended))
            Log($"   Önerilenler işaretlendi: {string.Join(", ", entries.Where(x => x.Recommended).Select(x => x.FileName))}");
        else if (managed > 0)
            Log("   Önerilen dosya yok — dönüştürmek istediğiniz .NET dosyalarını listeden işaretleyin.");

        UpdateSelectionInfo();
        SetStatus("Hazır — dönüştürülecek dosyaları kontrol edip 'Dönüştür'e basın");
        await RunPreflightAsync();
    }

    /// <summary>Seçili dosyaların ihtiyaç duyduğu her DLL mevcut mu? (dönüştürmeden önce bilgi amaçlı)</summary>
    async Task RunPreflightAsync()
    {
        var sel = SelectedEntries();
        if (sel.Count == 0) return;
        var dirs = inputDirs.ToList();
        var report = await Task.Run(() => DependencyChecker.Check(sel, dirs));
        foreach (var line in DependencyChecker.Describe(report)) Log("   " + line);
    }

    List<string> LauncherFiles() =>
        entries.Where(x => x.Kind == AssemblyKind.Launcher).Select(x => x.FilePath).ToList();

    static string UniqueFolder(string path)
    {
        if (!Directory.Exists(path) || !Directory.EnumerateFileSystemEntries(path).Any()) return path;
        for (int i = 2; ; i++)
        {
            string p = $"{path}_{i}";
            if (!Directory.Exists(p) || !Directory.EnumerateFileSystemEntries(p).Any()) return p;
        }
    }

    // ------------------------------------------------------------------ liste

    void lvAssemblies_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (populating) return;
        if (busy || lvAssemblies.Items[e.Index].Tag is AssemblyEntry { IsManaged: false })
            e.NewValue = e.CurrentValue; // yerel / C++/CLI / başlatıcı dosyalar seçilemez
    }

    void lvAssemblies_ItemChecked(object? sender, ItemCheckedEventArgs e)
    {
        if (!populating) UpdateSelectionInfo();
    }

    void btnSelectRecommended_Click(object? sender, EventArgs e) => SetChecks(en => en.Recommended);
    void btnSelectNone_Click(object? sender, EventArgs e) => SetChecks(_ => false);

    void SetChecks(Func<AssemblyEntry, bool> predicate)
    {
        populating = true;
        foreach (ListViewItem item in lvAssemblies.Items)
            item.Checked = item.Tag is AssemblyEntry en && en.IsManaged && predicate(en);
        populating = false;
        UpdateSelectionInfo();
    }

    List<AssemblyEntry> SelectedEntries() =>
        lvAssemblies.Items.Cast<ListViewItem>()
            .Where(i => i.Checked && i.Tag is AssemblyEntry { IsManaged: true })
            .Select(i => (AssemblyEntry)i.Tag!)
            .ToList();

    CancellationTokenSource? sizeCts;

    async void UpdateSelectionInfo()
    {
        var sel = SelectedEntries();
        int managed = entries.Count(x => x.IsManaged);
        lblSelection.Text = entries.Count == 0
            ? "Dönüştürülecek dosyaları işaretleyin"
            : $"Seçili: {sel.Count} / {managed} .NET dosyası";
        btnConvert.Enabled = !busy && sel.Count > 0;

        // Kopyalanacak boyutları arka planda hesapla (seçim değiştikçe yenilenir)
        sizeCts?.Cancel();
        if (inputDirs.Count == 0) return;
        var my = sizeCts = new CancellationTokenSource();
        var dirs = inputDirs.ToList();
        var exclude = ProjectConverter.BuildExcludeSet(sel, LauncherFiles());
        try
        {
            var (dep, data, folders) = await Task.Run(() => ProjectConverter.EstimateCopySizes(dirs, exclude), my.Token);
            if (my.IsCancellationRequested) return;
            chkCopyDeps.Text = $"Referans DLL'lerini çözüme kopyala (lib\\, ≈ {FormatSize(dep)})";
            chkCopyData.Text = $"Çalışma verilerini de kopyala (≈ {FormatSize(data)}, F5 için)";
            toolTip.SetToolTip(chkCopyData,
                "Debug klasöründeki diğer dosya/klasörler de kopyalanır; programı Visual Studio'dan F5 ile çalıştırmak için gerekir.\n" +
                (folders.Count > 0 ? "Klasörler: " + string.Join(", ", folders) : "Ek klasör yok, yalnızca ayar dosyaları."));
        }
        catch (OperationCanceledException) { }
    }

    static string FormatSize(long bytes) =>
        bytes >= 1L << 30 ? $"{bytes / (double)(1L << 30):N1} GB"
        : bytes >= 1L << 20 ? $"{bytes / (double)(1L << 20):N0} MB"
        : $"{Math.Max(1, bytes / 1024):N0} KB";

    // ------------------------------------------------------------------ çıktı

    void btnBrowseOutput_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog { Description = "Visual Studio çözümünün oluşturulacağı klasör", UseDescriptionForTitle = true };
        if (!string.IsNullOrWhiteSpace(txtOutput.Text))
        {
            string? parent = Directory.Exists(txtOutput.Text) ? txtOutput.Text : Path.GetDirectoryName(txtOutput.Text);
            if (parent != null && Directory.Exists(parent)) dlg.InitialDirectory = parent;
        }
        if (dlg.ShowDialog(this) == DialogResult.OK)
            txtOutput.Text = dlg.SelectedPath;
    }

    // ------------------------------------------------------------------ dönüştürme

    async void btnConvert_Click(object? sender, EventArgs e)
    {
        var selected = SelectedEntries();
        if (selected.Count == 0) return;

        string output = txtOutput.Text.Trim();
        string slnName = txtSolutionName.Text.Trim();
        if (output.Length == 0 || slnName.Length == 0)
        {
            MessageBox.Show(this, "Çıktı klasörü ve çözüm adı boş olamaz.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try { output = Path.GetFullPath(output); }
        catch
        {
            MessageBox.Show(this, "Çıktı klasörü geçerli bir yol değil.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (inputDirs.Any(d => output.StartsWith(d.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase) || output.Equals(d, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(this, "Çıktı klasörü, dönüştürülen Debug klasörünün içinde olamaz. Başka bir klasör seçin.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any())
        {
            var answer = MessageBox.Show(this,
                $"Çıktı klasörü boş değil:\n{output}\n\nAynı adlı dosyaların üzerine yazılacak (başka dosyalar silinmez). Devam edilsin mi?",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;
        }

        var options = new ConversionOptions
        {
            OutputDirectory = output,
            SolutionName = slnName,
            InputDirectories = inputDirs.ToList(),
            ExcludedFiles = LauncherFiles(),
            UsePdb = chkUsePdb.Checked,
            SdkStyleProject = chkSdkStyle.Checked,
            CopyDependencies = chkCopyDeps.Checked,
            CopyRuntimeData = chkCopyData.Checked,
        };
        bool buildAfter = chkBuildAfter.Checked;

        SetBusy(true);
        cts = new CancellationTokenSource();
        var token = cts.Token;
        var log = new Progress<string>(Log);
        var progress = new Progress<ConversionProgress>(p =>
        {
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Maximum = Math.Max(1, p.Total);
            progressBar.Value = Math.Clamp(p.Done, 0, progressBar.Maximum);
            SetStatus(p.Text);
        });

        Log("");
        Log($"══════ Dönüştürme başladı: {string.Join(", ", selected.Select(x => x.FileName))} → {output}");
        try
        {
            var converter = new ProjectConverter(log, progress);
            var result = await Task.Run(() => converter.Convert(selected, options, token), token);
            lastSolution = result.SolutionPath;
            btnOpenVS.Enabled = btnOpenFolder.Enabled = true;
            progressBar.Value = progressBar.Maximum;

            Log($"✔ Çözüm oluşturuldu ({result.Elapsed.TotalSeconds:N0} sn): {result.SolutionPath}");
            if (result.TotalErrors > 0)
                Log($"  {result.TotalErrors} tip tam çözülemedi; ilgili dosyalarda hata açıklaması var.");

            if (buildAfter)
            {
                Log("");
                Log("══════ Derleme deneniyor (Visual Studio MSBuild)…");
                SetStatus("Derleniyor…");
                progressBar.Style = ProgressBarStyle.Marquee;
                var b = await BuildTester.BuildAsync(result.SolutionPath, log, token);
                progressBar.Style = ProgressBarStyle.Continuous;
                if (b.Succeeded)
                {
                    Log($"✔ Derleme BAŞARILI ({b.Warnings} uyarı). Çözüm Visual Studio'da açılmaya hazır.");
                    Log("");
                    Log("══════ Eksik dosya kontrolü (orijinal klasör ↔ yeni derleme çıktısı)");
                    foreach (var line in OutputVerifier.VerifyBuild(result, b)) Log(line);
                    SetStatus("✔ Tamamlandı — derleme başarılı");
                }
                else
                {
                    Log($"✘ Derleme {b.Errors} hatayla bitti. Hatalar yukarıda listelendi; decompile edilmiş kodda");
                    Log("  bunlar genelde birkaç satırlık elle düzeltme gerektirir. Çözümü Visual Studio'da açıp Error List'e bakın.");
                    SetStatus($"Tamamlandı — derlemede {b.Errors} hata var");
                }
            }
            else
            {
                SetStatus("✔ Tamamlandı");
            }

            // Yapılacaklar en sonda: derleme çıktısının altında kalmasın
            if (result.ToDo.Count > 0)
            {
                Log("");
                foreach (var line in DesignerChecker.Describe(result.ToDo)) Log(line);
            }
        }
        catch (OperationCanceledException)
        {
            Log("■ İptal edildi.");
            SetStatus("İptal edildi");
        }
        catch (Exception ex)
        {
            Log("✗ HATA: " + ex.Message);
            Log(ex.ToString());
            SetStatus("Hata oluştu");
            MessageBox.Show(this, "Dönüştürme sırasında hata oluştu:\n\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            progressBar.Style = ProgressBarStyle.Continuous;
            cts?.Dispose();
            cts = null;
            SetBusy(false);
            if (closeWhenIdle) Close();
        }
    }

    void btnCancel_Click(object? sender, EventArgs e)
    {
        cts?.Cancel();
        SetStatus("İptal ediliyor…");
    }

    void btnOpenVS_Click(object? sender, EventArgs e)
    {
        if (lastSolution == null || !File.Exists(lastSolution)) return;
        try { Process.Start(new ProcessStartInfo(lastSolution) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(this, "Visual Studio açılamadı: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    void btnOpenFolder_Click(object? sender, EventArgs e)
    {
        if (lastSolution == null) return;
        Process.Start("explorer.exe", $"/select,\"{lastSolution}\"");
    }

    bool closeWhenIdle;

    void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!busy) return;
        e.Cancel = true; // iş bitmeden kapatma: arka plan görevi kontrollere yazmaya devam eder
        var answer = MessageBox.Show(this, "Dönüştürme devam ediyor. İptal edip çıkılsın mı?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer == DialogResult.Yes)
        {
            closeWhenIdle = true;
            cts?.Cancel();
            SetStatus("İptal ediliyor, ardından kapanacak…");
        }
    }

    // ------------------------------------------------------------------ yardımcılar

    void SetBusy(bool value)
    {
        busy = value;
        btnCancel.Enabled = value;
        btnConvert.Enabled = !value && SelectedEntries().Count > 0;
        btnBrowseFolder.Enabled = btnBrowseFiles.Enabled = btnSamples.Enabled = !value;
        btnSelectRecommended.Enabled = btnSelectNone.Enabled = !value;
        grpOptions.Enabled = !value;
        if (value) { progressBar.Value = 0; btnOpenVS.Enabled = btnOpenFolder.Enabled = false; }
        UseWaitCursor = false;
    }

    void SetStatus(string text) => lblStatus.Text = text;

    void Log(string line)
    {
        if (txtLog.TextLength > 2_000_000) txtLog.Clear();
        txtLog.AppendText(line + Environment.NewLine);
    }
}
