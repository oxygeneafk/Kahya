# ============================================================
# Kahya — Build & Deploy Script
# Hedef: 78.135.66.128 (Windows Server / IIS veya servis)
# ============================================================

param(
	[string]$RemoteHost   = "78.135.66.128",
	[string]$RemoteUser   = "Administrator",
	[string]$RemotePath   = "C:\inetpub\wwwroot\kahya",   # Sunucudaki hedef klasör
	[string]$ServiceName  = "Kahya",                       # Windows servisi varsa adı
	[switch]$SkipBuild
)

$ErrorActionPreference = "Stop"
$PublishDir = "$PSScriptRoot\publish_output"

# ── 1. Publish ──────────────────────────────────────────────
if (-not $SkipBuild) {
	Write-Host "`n[1/4] Publish alınıyor..." -ForegroundColor Cyan
	dotnet publish "$PSScriptRoot\Kahya\Kahya.csproj" `
		-c Release `
		-r win-x64 `
		--self-contained false `
		-o $PublishDir
	if ($LASTEXITCODE -ne 0) { throw "Publish başarısız!" }
	Write-Host "      Publish tamam -> $PublishDir" -ForegroundColor Green
} else {
	Write-Host "`n[1/4] Publish atlandı (SkipBuild)." -ForegroundColor Yellow
}

# ── 2. Sunucuya bağlan ve servisi durdur ────────────────────
Write-Host "`n[2/4] Sunucuya bağlanılıyor ($RemoteHost)..." -ForegroundColor Cyan

$session = New-PSSession -ComputerName $RemoteHost -Credential (Get-Credential -UserName $RemoteUser -Message "Sunucu şifresi") -ErrorAction Stop

Invoke-Command -Session $session -ScriptBlock {
	param($svc)
	$s = Get-Service -Name $svc -ErrorAction SilentlyContinue
	if ($s -and $s.Status -eq 'Running') {
		Write-Host "  Servis durduruluyor: $svc"
		Stop-Service -Name $svc -Force
		Start-Sleep -Seconds 3
	} else {
		Write-Host "  Servis zaten durmuş veya bulunamadı: $svc"
	}
} -ArgumentList $ServiceName

# ── 3. Dosyaları kopyala ────────────────────────────────────
Write-Host "`n[3/4] Dosyalar kopyalanıyor..." -ForegroundColor Cyan

Copy-Item -Path "$PublishDir\*" `
		  -Destination $RemotePath `
		  -ToSession $session `
		  -Recurse -Force

Write-Host "      Kopyalama tamam." -ForegroundColor Green

# ── 4. Servisi yeniden başlat ───────────────────────────────
Write-Host "`n[4/4] Servis başlatılıyor..." -ForegroundColor Cyan

Invoke-Command -Session $session -ScriptBlock {
	param($svc, $path)
	$s = Get-Service -Name $svc -ErrorAction SilentlyContinue
	if ($s) {
		Start-Service -Name $svc
		Start-Sleep -Seconds 2
		$s.Refresh()
		Write-Host "  Servis durumu: $($s.Status)"
	} else {
		Write-Host "  Uyarı: '$svc' servisi bulunamadı. IIS kullanıyorsanız uygulama havuzunu elle başlatın." -ForegroundColor Yellow
	}
} -ArgumentList $ServiceName, $RemotePath

Remove-PSSession $session

Write-Host "`nDeploy tamamlandı!" -ForegroundColor Green
Write-Host "Site: https://kahya.izdiba.com" -ForegroundColor Cyan
