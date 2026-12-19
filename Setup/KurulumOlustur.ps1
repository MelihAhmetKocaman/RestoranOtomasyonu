# Restoran Otomasyonu kurulum dosyasını (setup .exe) oluşturur.
#   1) Uygulamayı self-contained win-x64 olarak yayınlar (publish\win-x64)
#   2) Inno Setup derleyicisi (ISCC) ile Setup\Cikti\RestoranOtomasyonu-Kurulum-<sürüm>.exe dosyasını üretir
# Kullanım (repo kökünden):  powershell -ExecutionPolicy Bypass -File Setup\KurulumOlustur.ps1
# Inno Setup yoksa:          winget install --id JRSoftware.InnoSetup -e
$ErrorActionPreference = 'Stop'
$kok = Split-Path -Parent $PSScriptRoot
$proje = Join-Path $kok 'RestoranOtomasyonu.WinUI\RestoranOtomasyonu.WinUI.csproj'

# Sürüm numarası tek yerden, proje dosyasından okunur.
$surum = ([xml](Get-Content $proje -Raw)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
if (-not $surum) { $surum = '1.0.0' }
Write-Host "Sürüm: $surum"

Write-Host 'Uygulama yayınlanıyor (dotnet publish)...'
dotnet publish $proje -p:PublishProfile=win-x64 -nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish başarısız oldu.' }

$iscc = @(
    (Get-Command ISCC.exe -ErrorAction SilentlyContinue).Source,
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
) | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup (ISCC.exe) bulunamadı. Kurmak için: winget install --id JRSoftware.InnoSetup -e' }

Write-Host 'Kurulum dosyası derleniyor (Inno Setup)...'
& $iscc "/DSurum=$surum" /Q (Join-Path $PSScriptRoot 'RestoranOtomasyonu.iss')
if ($LASTEXITCODE -ne 0) { throw 'Inno Setup derlemesi başarısız oldu.' }

$cikti = Join-Path $PSScriptRoot "Cikti\RestoranOtomasyonu-Kurulum-$surum.exe"
Write-Host ('Hazır: {0} ({1:N1} MB)' -f $cikti, ((Get-Item $cikti).Length / 1MB))
