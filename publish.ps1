# ============================================
# Kahya - Production Publish Script
# kahya.izdiba.com
# ============================================

param(
    [string]$OutputPath = ".\publish",
    [switch]$SkipBuild,
    [switch]$CreateZip
)

$ErrorActionPreference = "Stop"
$ProjectPath = "Kahya\Kahya.csproj"
$SolutionRoot = $PSScriptRoot
$RequiredDotnetMajor = 10

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Kahya - Production Publish" -ForegroundColor Cyan
Write-Host "  kahya.izdiba.com" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# 0. .NET 10 Runtime kontrolu
Write-Host "[0/6] .NET $RequiredDotnetMajor runtime kontrol ediliyor..." -ForegroundColor Yellow

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host "    HATA: 'dotnet' komutu bulunamadi! .NET SDK yuklu degil." -ForegroundColor Red
    Write-Host "    Indirmek icin: https://dotnet.microsoft.com/download/dotnet/10.0" -ForegroundColor Cyan
    exit 1
}

$installedRuntimes = dotnet --list-runtimes 2>$null
$hasRuntime = $installedRuntimes | Where-Object { $_ -match "Microsoft\.AspNetCore\.App\s+$RequiredDotnetMajor\." }

if ($hasRuntime) {
    $runtimeVersion = ($hasRuntime | Select-Object -Last 1) -replace "Microsoft\.AspNetCore\.App\s+", "" -replace "\s+\[.*", ""
    Write-Host "    .NET $RequiredDotnetMajor runtime mevcut: $runtimeVersion" -ForegroundColor Green
} else {
    Write-Host "    UYARI: .NET $RequiredDotnetMajor ASP.NET Core Runtime bulunamadi!" -ForegroundColor Red
    Write-Host "    Mevcut runtime'lar:" -ForegroundColor Yellow
    $installedRuntimes | ForEach-Object { Write-Host "      $_" -ForegroundColor DarkGray }
    Write-Host "    Indirmek icin: https://dotnet.microsoft.com/download/dotnet/10.0" -ForegroundColor Cyan
    Write-Host ""
    $confirm = Read-Host "    Yine de devam etmek istiyor musunuz? (e/H)"
    if ($confirm -ne "e" -and $confirm -ne "E") {
        Write-Host "    Iptal edildi." -ForegroundColor Red
        exit 1
    }
}

# 1. Temizlik
Write-Host "[1/6] Onceki publish temizleniyor..."
if (Test-Path $OutputPath) {
    Remove-Item $OutputPath -Recurse -Force
}

# 2. Build & Publish
if (-not $SkipBuild) {
    Write-Host "[2/6] Production build yapiliyor..."
    dotnet publish $ProjectPath `
        --configuration Release `
        --output $OutputPath `
        --self-contained true `
        --runtime win-x64 `
        /p:EnvironmentName=Production

    if ($LASTEXITCODE -ne 0) {
        Write-Host "BUILD BASARISIZ!" -ForegroundColor Red
        exit 1
    }
    Write-Host "    Build basarili!" -ForegroundColor Green
} else {
    Write-Host "[2/6] Build atlandi (SkipBuild)"
}

# 3. web.config kontrol
Write-Host "[3/6] web.config kontrol ediliyor..."
$webConfig = Join-Path $OutputPath "web.config"
if (Test-Path $webConfig) {
    Write-Host "    web.config mevcut" -ForegroundColor Green
} else {
    Write-Host "    UYARI: web.config bulunamadi!" -ForegroundColor Red
}

# 4. Gereksiz dosyalari temizle
Write-Host "[4/6] Gereksiz dosyalar temizleniyor..."
$removePatterns = @(
    "*.pdb",
    "appsettings.Development.json"
)
foreach ($pattern in $removePatterns) {
    Get-ChildItem -Path $OutputPath -Filter $pattern -Recurse -ErrorAction SilentlyContinue |
        ForEach-Object {
            Remove-Item $_.FullName -Force
            Write-Host "    Silindi: $($_.Name)" -ForegroundColor DarkGray
        }
}

# 5. ZIP olustur
if ($CreateZip) {
    Write-Host "[5/6] ZIP dosyasi olusturuluyor..."
    $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
    $zipName = "Kahya_Production_$timestamp.zip"
    Compress-Archive -Path "$OutputPath\*" -DestinationPath ".\$zipName" -Force
    Write-Host "    ZIP olusturuldu: $zipName" -ForegroundColor Green
} else {
    Write-Host "[6/6] ZIP atlandi (-CreateZip ile aktif edin)"
}

# Ozet
Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  PUBLISH TAMAMLANDI!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Publish klasoru: $((Resolve-Path $OutputPath).Path)" -ForegroundColor White
Write-Host ""
Write-Host "Sunucuya yuklemek icin:" -ForegroundColor Cyan
Write-Host "  1. '$OutputPath' klasorunu sunucuya kopyala" -ForegroundColor White
Write-Host "  2. IIS'te site olustur -> kahya.izdiba.com" -ForegroundColor White
Write-Host "  3. Application Pool -> .NET CLR Version: No Managed Code" -ForegroundColor White
Write-Host "  4. SSL sertifikasi bagla" -ForegroundColor White
Write-Host ""
