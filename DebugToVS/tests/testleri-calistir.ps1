<#
.SYNOPSIS
  DebugToVS'i 7 farklı örnek ürün tipinde (ve isteğe bağlı gerçek ürün klasörlerinde) uçtan uca sınar:
  tara → dönüştür → MSBuild ile derle → orijinal klasör ile yeni çıktıyı dosya dosya karşılaştır.

.EXAMPLE
  .\tests\testleri-calistir.ps1
.EXAMPLE
  .\tests\testleri-calistir.ps1 -EkKlasor 'C:\...\SiLite\bin\x64\Debug'
#>
param(
    # Örneklerin ve geçici çıktıların konacağı klasör
    [string]$Calisma = (Join-Path $env:TEMP 'DebugToVS_test'),
    # Ayrıca sınanacak gerçek ürün Debug klasörleri (veri kopyalanmaz; yalnızca derleme başarısı aranır)
    [string[]]$EkKlasor = @(),
    # Örnek ürünleri baştan oluştur
    [switch]$OrnekleriYenile,
    # Test sonrası dönüştürülen çözümleri silme (incelemek için)
    [switch]$CiktilariSakla
)

$ErrorActionPreference = 'Stop'
$harnessProj = Join-Path $PSScriptRoot 'TestHarness\TestHarness.csproj'
Write-Host 'Test aracı derleniyor…'
dotnet build $harnessProj -c Debug -nologo -v:q | Out-Null
if ($LASTEXITCODE -ne 0) { throw 'TestHarness derlenemedi.' }
$harness = Join-Path $PSScriptRoot 'TestHarness\bin\Debug\net10.0-windows\TestHarness.exe'

$ornekler = Join-Path $Calisma 'ornekler'
if ($OrnekleriYenile -or -not (Test-Path $ornekler)) {
    Write-Host 'Örnek ürünler oluşturuluyor (ilk seferde birkaç dakika sürer)…'
    & (Join-Path $PSScriptRoot 'ornek-urunleri-olustur.ps1') -Hedef $ornekler
}

# Ürün adı → (Debug klasörü, klasik biçim de denensin mi, veri kopyalansın mı)
$cases = [System.Collections.Generic.List[object]]::new()
# Form: en az kaç form / kullanıcı kontrolünün X.cs + X.Designer.cs + X.resx düzenine ayrılması gerektiği
# Properties: Properties\Resources.resx ve Settings.settings VS özel araçlarına bağlanmalı
# Yapilacak: tasarımcı kontrolünün en az kaç madde bulması gerektiği (1. örnek: kendi kontrolü → önce derle, lambda)
$cases.Add(@{ Ad = '1 NetFx WinForms (DLL+NuGet+dil+veri)'; Yol = "$ornekler\NetFxWinForms\NetFxWinForms\bin\Debug\net48"; Klasik = $true;  Veri = $true; Form = 2; Properties = $true; Yapilacak = 2 })
$cases.Add(@{ Ad = '2 NetFx WPF (XAML)';                    Yol = "$ornekler\NetFxWpf\bin\Debug\net48";                    Klasik = $true;  Veri = $true; Form = 0 })
$cases.Add(@{ Ad = '3 .NET 10 WinForms (apphost)';          Yol = "$ornekler\Net10WinForms\bin\Debug\net10.0-windows";     Klasik = $false; Veri = $true; Form = 1 })
$cases.Add(@{ Ad = '4 .NET 10 WPF';                         Yol = "$ornekler\Net10Wpf\bin\Debug\net10.0-windows";          Klasik = $false; Veri = $true; Form = 0 })
$cases.Add(@{ Ad = '5 Costura (gömülü DLL)';                Yol = "$ornekler\CosturaApp\bin\Debug\net48";                  Klasik = $true;  Veri = $true; Form = 0 })
$cases.Add(@{ Ad = '6 Tek dosya (single-file)';             Yol = "$ornekler\SingleFile\yayin";                            Klasik = $false; Veri = $true; Form = 0 })
$cases.Add(@{ Ad = '7 VB.NET WinForms';                     Yol = "$ornekler\VbWinForms\bin\Debug\net10.0-windows";        Klasik = $false; Veri = $true; Form = 1 })
foreach ($k in $EkKlasor) {
    # Ürün adı: yoldaki son "bin" klasöründen önceki klasör (…\SiLite\bin\x64\Debug → SiLite); yoksa klasör adı
    $parts = $k.TrimEnd('\').Split('\')
    $bin = [Array]::FindLastIndex($parts, [Predicate[string]] { param($p) $p -ieq 'bin' })
    $ad = if ($bin -gt 0) { $parts[$bin - 1] } else { $parts[-1] }
    $cases.Add(@{ Ad = "Gerçek ürün: $ad"; Yol = $k; Klasik = $false; Veri = $false; Form = 0 })
}

$logs = Join-Path $Calisma 'loglar'
New-Item -ItemType Directory -Force $logs | Out-Null
$results = @()
$i = 0
foreach ($c in $cases) {
    foreach ($bicim in @('SDK') + $(if ($c.Klasik) { @('Klasik') } else { @() })) {
        $i++
        $out = Join-Path $Calisma "cikti\$i"
        if (Test-Path $out) { Remove-Item $out -Recurse -Force }
        $log = Join-Path $logs "$i.log"
        $argv = @($c.Yol, $out, 'build', "log=$log")
        if ($bicim -eq 'Klasik') { $argv += 'classic' }
        if ($c.Veri) { $argv += 'data' }
        Write-Host ("[{0}] {1} ({2})…" -f $i, $c.Ad, $bicim)
        & $harness @argv | Out-Null
        $code = $LASTEXITCODE
        $text = if (Test-Path $log) { Get-Content $log -Encoding UTF8 } else { @() }
        $build = ($text | Where-Object { $_ -like 'DERLEME:*' } | Select-Object -Last 1)
        $files = ($text | Where-Object { $_ -match 'Dosya karşılaştırması' } | Select-Object -Last 1)
        $res = ($text | Where-Object { $_ -match 'Gömülü kaynaklar' } | Select-Object -Last 1)
        $formLine = ($text | Where-Object { $_ -match '(\d+) form / kontrol tasarımcı düzenine ayrıldı' } | Select-Object -Last 1)
        $forms = if ($formLine -and $formLine -match '(\d+) form') { [int]$Matches[1] } else { 0 }
        $propLine = ($text | Where-Object { $_ -match 'Properties dosyaları VS özel araçlarına bağlandı' } | Select-Object -Last 1)
        $propOk = (-not $c.Properties) -or ($propLine -and $propLine -match 'ResXFileCodeGenerator' -and $propLine -match 'SettingsSingleFileGenerator')
        $todoLine = ($text | Where-Object { $_ -like 'YAPILACAK:*' } | Select-Object -Last 1)
        $todo = if ($todoLine -and $todoLine -match '(\d+)') { [int]$Matches[1] } else { 0 }
        $todoOk = $todo -ge [int]$c.Yapilacak

        $filesOk = $files -and $files.StartsWith('✔')
        $resOk = -not ($res -and $res.StartsWith('⚠'))
        $pass = ($code -eq 0) -and ($filesOk -or -not $c.Veri) -and $resOk -and ($forms -ge $c.Form) -and $propOk -and $todoOk

        # Kısa gösterim: "var / toplam"
        $filesShort = if ($files -match 'klasördeki (\d+) dosyanın tamamı') { "$($Matches[1])/$($Matches[1])" } elseif ($files -match '(\d+) dosyadan (\d+) tanesi') { "$($Matches[2])/$($Matches[1])" } else { '-' }
        $resShort = if ($res -match 'orijinaldeki (\d+) kaynağın tamamı') { "$($Matches[1])/$($Matches[1])" } elseif ($res -match '(\d+) kaynaktan (\d+) tanesi') { "$([int]$Matches[1] - [int]$Matches[2])/$($Matches[1])" } else { '-' }
        $results += [pscustomobject]@{
            Sonuc    = $(if ($pass) { 'GEÇTİ' } else { 'KALDI' })
            Urun     = $c.Ad
            Bicim    = $bicim
            Derleme  = $(if ($build) { $build.Replace('DERLEME: ', '') } else { "çıkış kodu $code" })
            Dosyalar = $filesShort
            Kaynaklar = $resShort
            Formlar  = $(if ($c.Form -gt 0) { "$forms (en az $($c.Form))" } else { "$forms" })
            Properties = $(if ($c.Properties) { if ($propOk) { 'bağlı' } else { 'BAĞLANMADI' } } else { '-' })
            Yapilacak = $(if ($c.Yapilacak) { "$todo (≥$($c.Yapilacak))" } else { "$todo" })
        }
        if (-not $CiktilariSakla) { Remove-Item $out -Recurse -Force -ErrorAction SilentlyContinue }
    }
}

$results | Format-Table -AutoSize -Wrap
$failed = @($results | Where-Object Sonuc -eq 'KALDI').Count
Write-Host ("Toplam {0} test: {1} geçti, {2} kaldı. Ayrıntılı loglar: {3}" -f $results.Count, ($results.Count - $failed), $failed, $logs)
if ($failed -gt 0) { exit 1 }
