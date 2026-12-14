<#
.SYNOPSIS
  DebugToVS'in her ürün tipine hazır olduğunu sınamak için 7 farklı örnek .NET ürünü oluşturur ve derler.

  1 NetFxWinForms  .NET Framework 4.8 WinForms (x86) + kendi DLL'i + NuGet + Türkçe dil paketi + app.config + Data\ klasörü + P/Invoke + gömülü kaynak
                   + Properties\Resources.resx (formda resim) / Settings.settings + InitializeComponent'te lambda
  2 NetFxWpf       .NET Framework 4.8 WPF (XAML, kendi UserControl'ü, StaticResource)
  3 Net10WinForms  .NET 10 WinForms (apphost exe + asıl kod dll, kaynak üreticisi)
  4 Net10Wpf       .NET 10 WPF
  5 CosturaApp     .NET Framework 4.8, bağımlılıkları Costura.Fody ile exe'ye gömülü
  6 SingleFile     .NET 10 tek dosya (PublishSingleFile) yayını
  7 VbWinForms     VB.NET WinForms (.NET 10) — C#'a çevrilir
#>
param([Parameter(Mandatory)] [string]$Hedef)

$ErrorActionPreference = 'Continue'
$root = $Hedef
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = if (Test-Path $vswhere) { & $vswhere -latest -prerelease -products * -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Where-Object { $_ -notmatch '\\(amd64|arm64)\\' } | Select-Object -First 1 } else { $null }
if (-not $msbuild) { throw 'Visual Studio MSBuild bulunamadı (örnek .NET Framework ürünlerini derlemek için gerekli).' }

if (Test-Path $root) { Remove-Item $root -Recurse -Force }
New-Item -ItemType Directory $root | Out-Null
$utf8 = New-Object Text.UTF8Encoding($false)
function Write-Src($rel, $text) { $p = Join-Path $root $rel; New-Item -ItemType Directory -Force (Split-Path $p) | Out-Null; [IO.File]::WriteAllText($p, $text, $utf8) }

$resxHead = @'
<?xml version="1.0" encoding="utf-8"?>
<root>
  <resheader name="resmimetype"><value>text/microsoft-resx</value></resheader>
  <resheader name="version"><value>2.0</value></resheader>
  <resheader name="reader"><value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value></resheader>
  <resheader name="writer"><value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value></resheader>
'@

# ---------------------------------------------------------------- 1) .NET Framework WinForms
Write-Src 'NetFxWinForms\NetFxLib\NetFxLib.csproj' @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net48</TargetFramework><LangVersion>7.3</LangVersion><Company>Ornek Firma</Company></PropertyGroup>
</Project>
'@
Write-Src 'NetFxWinForms\NetFxLib\Hesap.cs' @'
namespace NetFxLib
{
    public static class Hesap
    {
        public static int Topla(int ilkSayi, int ikinciSayi)
        {
            int sonuc = ilkSayi + ikinciSayi;
            return sonuc;
        }
    }
}
'@
Write-Src 'NetFxWinForms\NetFxWinForms\NetFxWinForms.csproj' @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <PlatformTarget>x86</PlatformTarget>
    <LangVersion>7.3</LangVersion>
    <Company>Ornek Firma</Company>
    <RootNamespace>NetFxWinForms</RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
    <ProjectReference Include="..\NetFxLib\NetFxLib.csproj" />
    <Reference Include="System.Configuration" />
    <EmbeddedResource Include="Gomulu.txt" />
    <None Update="Data\ayar.xml" CopyToOutputDirectory="PreserveNewest" />
    <Compile Update="Properties\Resources.Designer.cs" DesignTime="True" AutoGen="True" DependentUpon="Resources.resx" />
    <EmbeddedResource Update="Properties\Resources.resx" Generator="ResXFileCodeGenerator" LastGenOutput="Resources.Designer.cs" />
    <Compile Update="Properties\Settings.Designer.cs" DesignTimeSharedInput="True" AutoGen="True" DependentUpon="Settings.settings" />
    <None Update="Properties\Settings.settings" Generator="SettingsSingleFileGenerator" LastGenOutput="Settings.Designer.cs" />
  </ItemGroup>
</Project>
'@
# VS'nin Properties düzeni: Resources.resx (resim + metin, Türkçe dil dosyası) + Resources.Designer.cs, Settings.settings + Settings.Designer.cs.
# Form tasarımcısı Properties.Resources.Logo gibi başvuruları ancak bu düzende çözer (dönüştürmede korunması sınanır).
Add-Type -AssemblyName System.Drawing
$bmp = New-Object Drawing.Bitmap 4, 4
$bmp.SetPixel(0, 0, [Drawing.Color]::SteelBlue)
$ms = New-Object IO.MemoryStream
$bmp.Save($ms, [Drawing.Imaging.ImageFormat]::Png)
$logoPng = [Convert]::ToBase64String($ms.ToArray())
Write-Src 'NetFxWinForms\NetFxWinForms\Properties\Resources.resx' ($resxHead + @"
  <assembly alias="System.Drawing" name="System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" />
  <data name="Logo" type="System.Drawing.Bitmap, System.Drawing" mimetype="application/x-microsoft.net.object.bytearray.base64"><value>$logoPng</value></data>
  <data name="Hosgeldin" xml:space="preserve"><value>Welcome</value></data>
</root>
"@)
Write-Src 'NetFxWinForms\NetFxWinForms\Properties\Resources.tr.resx' ($resxHead + '  <data name="Hosgeldin" xml:space="preserve"><value>Hos geldiniz</value></data>' + "`n</root>")
Write-Src 'NetFxWinForms\NetFxWinForms\Properties\Resources.Designer.cs' @'
namespace NetFxWinForms.Properties {
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    internal class Resources {
        private static global::System.Resources.ResourceManager resourceMan;
        private static global::System.Globalization.CultureInfo resourceCulture;

        [global::System.Diagnostics.CodeAnalysis.SuppressMessageAttribute("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal Resources() {
        }

        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        internal static global::System.Resources.ResourceManager ResourceManager {
            get {
                if (object.ReferenceEquals(resourceMan, null)) {
                    global::System.Resources.ResourceManager temp = new global::System.Resources.ResourceManager("NetFxWinForms.Properties.Resources", typeof(Resources).Assembly);
                    resourceMan = temp;
                }
                return resourceMan;
            }
        }

        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        internal static global::System.Globalization.CultureInfo Culture {
            get { return resourceCulture; }
            set { resourceCulture = value; }
        }

        internal static string Hosgeldin {
            get { return ResourceManager.GetString("Hosgeldin", resourceCulture); }
        }

        internal static System.Drawing.Bitmap Logo {
            get {
                object obj = ResourceManager.GetObject("Logo", resourceCulture);
                return ((System.Drawing.Bitmap)(obj));
            }
        }
    }
}
'@
Write-Src 'NetFxWinForms\NetFxWinForms\Properties\Settings.settings' @'
<?xml version='1.0' encoding='utf-8'?>
<SettingsFile xmlns="http://schemas.microsoft.com/VisualStudio/2004/01/settings" CurrentProfile="(Default)" GeneratedClassNamespace="NetFxWinForms.Properties" GeneratedClassName="Settings">
  <Profiles />
  <Settings>
    <Setting Name="Port" Type="System.String" Scope="User">
      <Value Profile="(Default)">COM3</Value>
    </Setting>
  </Settings>
</SettingsFile>
'@
Write-Src 'NetFxWinForms\NetFxWinForms\Properties\Settings.Designer.cs' @'
namespace NetFxWinForms.Properties {
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.0.0.0")]
    internal sealed partial class Settings : global::System.Configuration.ApplicationSettingsBase {
        private static Settings defaultInstance = ((Settings)(global::System.Configuration.ApplicationSettingsBase.Synchronized(new Settings())));

        public static Settings Default {
            get { return defaultInstance; }
        }

        [global::System.Configuration.UserScopedSettingAttribute()]
        [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
        [global::System.Configuration.DefaultSettingValueAttribute("COM3")]
        public string Port {
            get { return ((string)(this["Port"])); }
            set { this["Port"] = value; }
        }
    }
}
'@
Write-Src 'NetFxWinForms\NetFxWinForms\Gomulu.txt' 'gomulu kaynak metni'
Write-Src 'NetFxWinForms\NetFxWinForms\Data\ayar.xml' '<ayar><port>COM3</port></ayar>'
Write-Src 'NetFxWinForms\NetFxWinForms\App.config' @'
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <appSettings><add key="Hat" value="Montaj-1" /></appSettings>
</configuration>
'@
Write-Src 'NetFxWinForms\NetFxWinForms\Strings.resx' ($resxHead + '  <data name="Selam" xml:space="preserve"><value>Hello</value></data>' + "`n</root>")
Write-Src 'NetFxWinForms\NetFxWinForms\Strings.tr.resx' ($resxHead + '  <data name="Selam" xml:space="preserve"><value>Merhaba</value></data>' + "`n</root>")
Write-Src 'NetFxWinForms\NetFxWinForms\Program.cs' @'
using System;
using System.Windows.Forms;
namespace NetFxWinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new AnaForm());
        }
    }
}
'@
# Visual Studio tasarımcısıyla yapılmış gibi: AnaForm.cs + AnaForm.Designer.cs + AnaForm.resx (+ Türkçe AnaForm.tr.resx)
Write-Src 'NetFxWinForms\NetFxWinForms\AnaForm.cs' @'
using System;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Newtonsoft.Json;
namespace NetFxWinForms
{
    public partial class AnaForm : Form
    {
        [DllImport("user32.dll")]
        static extern bool MessageBeep(uint tip);

        int tikSayisi;

        public AnaForm()
        {
            InitializeComponent();
        }

        private void dugme_Click(object sender, EventArgs e)
        {
            var kaynak = new ResourceManager("NetFxWinForms.Strings", typeof(AnaForm).Assembly);
            int toplam = NetFxLib.Hesap.Topla(2, 3);
            string json = JsonConvert.SerializeObject(new { toplam, hat = ConfigurationManager.AppSettings["Hat"] });
            string ayar = File.ReadAllText(Path.Combine(Application.StartupPath, "Data", "ayar.xml"));
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("NetFxWinForms.Gomulu.txt"))
            using (var r = new StreamReader(s))
                etiket.Text = kaynak.GetString("Selam") + " " + json + " " + ayar.Length + " " + r.ReadToEnd()
                    + " " + Properties.Resources.Hosgeldin + " " + Properties.Settings.Default.Port;
            sayac.Arttir();
            MessageBeep(0);
        }

        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            tikSayisi++;
        }
    }
}
'@
Write-Src 'NetFxWinForms\NetFxWinForms\AnaForm.Designer.cs' @'
namespace NetFxWinForms
{
    partial class AnaForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaForm));
            this.etiket = new System.Windows.Forms.Label();
            this.dugme = new System.Windows.Forms.Button();
            this.sayac = new NetFxWinForms.SayacKontrol();
            this.zamanlayici = new System.Windows.Forms.Timer(this.components);
            this.logo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            //
            // logo
            //
            this.logo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.logo.Image = global::NetFxWinForms.Properties.Resources.Logo;
            this.logo.Location = new System.Drawing.Point(0, 121);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(384, 40);
            this.logo.TabIndex = 3;
            this.logo.TabStop = false;
            //
            // etiket
            //
            this.etiket.Dock = System.Windows.Forms.DockStyle.Top;
            this.etiket.Location = new System.Drawing.Point(0, 0);
            this.etiket.Name = "etiket";
            this.etiket.Size = new System.Drawing.Size(384, 40);
            this.etiket.TabIndex = 0;
            //
            // dugme
            //
            this.dugme.Dock = System.Windows.Forms.DockStyle.Top;
            this.dugme.Location = new System.Drawing.Point(0, 40);
            this.dugme.Name = "dugme";
            this.dugme.Size = new System.Drawing.Size(384, 30);
            this.dugme.TabIndex = 1;
            this.dugme.Text = resources.GetString("dugme.Text");
            this.dugme.UseVisualStyleBackColor = true;
            this.dugme.Click += new System.EventHandler(this.dugme_Click);
            //
            // sayac
            //
            this.sayac.Dock = System.Windows.Forms.DockStyle.Top;
            this.sayac.Location = new System.Drawing.Point(0, 70);
            this.sayac.Name = "sayac";
            this.sayac.Size = new System.Drawing.Size(384, 30);
            this.sayac.TabIndex = 2;
            //
            // zamanlayici
            //
            this.zamanlayici.Interval = 1000;
            this.zamanlayici.Tick += new System.EventHandler(this.zamanlayici_Tick);
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 161);
            this.Controls.Add(this.logo);
            this.Controls.Add(this.sayac);
            this.Controls.Add(this.dugme);
            this.Controls.Add(this.etiket);
            this.Name = "AnaForm";
            this.Text = resources.GetString("$this.Text");
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label etiket;
        private System.Windows.Forms.Button dugme;
        private NetFxWinForms.SayacKontrol sayac;
        private System.Windows.Forms.Timer zamanlayici;
        private System.Windows.Forms.PictureBox logo;
    }
}
'@
Write-Src 'NetFxWinForms\NetFxWinForms\AnaForm.resx' ($resxHead + '  <data name="dugme.Text" xml:space="preserve"><value>Calculate</value></data>' + "`n" + '  <data name="$this.Text" xml:space="preserve"><value>Sample Product</value></data>' + "`n</root>")
Write-Src 'NetFxWinForms\NetFxWinForms\AnaForm.tr.resx' ($resxHead + '  <data name="dugme.Text" xml:space="preserve"><value>Hesapla</value></data>' + "`n" + '  <data name="$this.Text" xml:space="preserve"><value>Ornek Urun</value></data>' + "`n</root>")
Write-Src 'NetFxWinForms\NetFxWinForms\SayacKontrol.cs' @'
using System.Windows.Forms;
namespace NetFxWinForms
{
    public partial class SayacKontrol : UserControl
    {
        int deger;
        public SayacKontrol()
        {
            InitializeComponent();
        }
        public void Arttir()
        {
            deger++;
            degerEtiketi.Text = deger.ToString();
        }
    }
}
'@
Write-Src 'NetFxWinForms\NetFxWinForms\SayacKontrol.Designer.cs' @'
namespace NetFxWinForms
{
    partial class SayacKontrol
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.degerEtiketi = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.degerEtiketi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.degerEtiketi.Location = new System.Drawing.Point(0, 0);
            this.degerEtiketi.Name = "degerEtiketi";
            this.degerEtiketi.Size = new System.Drawing.Size(150, 30);
            this.degerEtiketi.TabIndex = 0;
            this.degerEtiketi.Text = "0";
            // Elle eklenmiş, tasarımcının okuyamadığı kod (gerçek projelerde sık görülür): dönüştürmede uyarılmalı
            this.degerEtiketi.DoubleClick += (s, e) => this.deger = 0;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.degerEtiketi);
            this.Name = "SayacKontrol";
            this.Size = new System.Drawing.Size(150, 30);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label degerEtiketi;
    }
}
'@
Push-Location (Join-Path $root 'NetFxWinForms')
dotnet new sln -n NetFxWinForms --format sln | Out-Null
dotnet sln NetFxWinForms.sln add NetFxLib\NetFxLib.csproj NetFxWinForms\NetFxWinForms.csproj | Out-Null
Pop-Location

# ---------------------------------------------------------------- 2) .NET Framework WPF
Write-Src 'NetFxWpf\NetFxWpf.csproj' @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <UseWPF>true</UseWPF>
    <LangVersion>7.3</LangVersion>
    <Company>Ornek Firma</Company>
  </PropertyGroup>
</Project>
'@
Write-Src 'NetFxWpf\App.xaml' @'
<Application x:Class="NetFxWpf.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             StartupUri="MainWindow.xaml">
  <Application.Resources>
    <SolidColorBrush x:Key="Vurgu" Color="SteelBlue" />
  </Application.Resources>
</Application>
'@
Write-Src 'NetFxWpf\App.xaml.cs' @'
namespace NetFxWpf
{
    public partial class App : System.Windows.Application { }
}
'@
Write-Src 'NetFxWpf\MainWindow.xaml' @'
<Window x:Class="NetFxWpf.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:yerel="clr-namespace:NetFxWpf"
        Title="Ornek WPF" Height="220" Width="320">
  <StackPanel Margin="10">
    <TextBlock x:Name="Mesaj" Text="Merhaba" Foreground="{StaticResource Vurgu}" />
    <Button x:Name="Dugme" Content="Tikla" Click="Dugme_Click" />
    <yerel:SayacKontrol x:Name="Sayac" />
  </StackPanel>
</Window>
'@
Write-Src 'NetFxWpf\MainWindow.xaml.cs' @'
using System.Windows;
namespace NetFxWpf
{
    public partial class MainWindow : Window
    {
        int tiklamaSayisi;
        public MainWindow() { InitializeComponent(); }
        void Dugme_Click(object sender, RoutedEventArgs e)
        {
            tiklamaSayisi++;
            Mesaj.Text = "Tiklandi: " + tiklamaSayisi;
            Sayac.Arttir();
        }
    }
}
'@
Write-Src 'NetFxWpf\SayacKontrol.xaml' @'
<UserControl x:Class="NetFxWpf.SayacKontrol"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
  <Border BorderBrush="Gray" BorderThickness="1" Padding="4">
    <TextBlock x:Name="Deger" Text="0" />
  </Border>
</UserControl>
'@
Write-Src 'NetFxWpf\SayacKontrol.xaml.cs' @'
using System.Windows.Controls;
namespace NetFxWpf
{
    public partial class SayacKontrol : UserControl
    {
        int deger;
        public SayacKontrol() { InitializeComponent(); }
        public void Arttir() { deger++; Deger.Text = deger.ToString(); }
    }
}
'@

# ---------------------------------------------------------------- 5) Costura.Fody
Write-Src 'CosturaApp\CosturaApp.csproj' @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <LangVersion>7.3</LangVersion>
    <Company>Ornek Firma</Company>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
    <PackageReference Include="Costura.Fody" Version="6.0.0" PrivateAssets="all" />
    <PackageReference Include="Fody" Version="6.9.2" PrivateAssets="all" />
  </ItemGroup>
</Project>
'@
Write-Src 'CosturaApp\FodyWeavers.xml' '<Weavers><Costura /></Weavers>'
Write-Src 'CosturaApp\Program.cs' @'
using System;
using Newtonsoft.Json;
namespace CosturaApp
{
    static class Program
    {
        static void Main()
        {
            var veri = new { ad = "costura", sayi = 42 };
            Console.WriteLine(JsonConvert.SerializeObject(veri));
        }
    }
}
'@

# ---------------------------------------------------------------- 3,4,6,7) .NET 10 şablonları
Push-Location $root
dotnet new winforms -n Net10WinForms -o Net10WinForms -f net10.0 | Out-Null
dotnet new wpf -n Net10Wpf -o Net10Wpf -f net10.0 | Out-Null
dotnet new winforms -lang VB -n VbWinForms -o VbWinForms -f net10.0 | Out-Null
dotnet new console -n SingleFile -o SingleFile -f net10.0 | Out-Null
Push-Location SingleFile; dotnet add package Newtonsoft.Json -v 13.0.3 | Out-Null; Pop-Location
[IO.File]::WriteAllText((Join-Path $root 'SingleFile\Program.cs'), 'Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(new { tek = "dosya" }));', $utf8)
Pop-Location

# ---------------------------------------------------------------- derle
$ok = $true
foreach ($p in @('NetFxWinForms\NetFxWinForms.sln', 'NetFxWpf\NetFxWpf.csproj', 'CosturaApp\CosturaApp.csproj', 'Net10WinForms\Net10WinForms.csproj', 'Net10Wpf\Net10Wpf.csproj', 'VbWinForms\VbWinForms.vbproj')) {
    $out = & $msbuild (Join-Path $root $p) -restore -nologo -v:minimal -p:Configuration=Debug 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) { $ok = $false; Write-Warning "Örnek derlenemedi: $p`n$out" }
}
Push-Location (Join-Path $root 'SingleFile')
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o (Join-Path $root 'SingleFile\yayin') -nologo 2>&1 | Out-Null
if ($LASTEXITCODE -ne 0) { $ok = $false; Write-Warning 'SingleFile yayınlanamadı' }
Pop-Location
if (-not $ok) { throw 'Bazı örnek ürünler oluşturulamadı.' }
Write-Host "Örnek ürünler hazır: $root"
