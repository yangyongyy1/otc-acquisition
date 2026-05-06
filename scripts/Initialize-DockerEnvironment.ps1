param(
    [switch]$StartAppHost
)

$ErrorActionPreference = "Stop"

$dockerDesktop = "C:\Program Files\Docker\Docker\Docker Desktop.exe"
$dockerBin = "C:\Program Files\Docker\Docker\resources\bin"
$docker = Join-Path $dockerBin "docker.exe"

if (-not (Test-Path $dockerDesktop)) {
    throw "Docker Desktop is not installed at $dockerDesktop"
}

if (-not (Test-Path $docker)) {
    throw "Docker CLI is not installed at $docker"
}

$machinePath = [Environment]::GetEnvironmentVariable("Path", "Machine")
if ($machinePath -notlike "*$dockerBin*") {
    [Environment]::SetEnvironmentVariable("Path", "$machinePath;$dockerBin", "Machine")
}

$env:Path = "$env:Path;$dockerBin"

Write-Host "Configuring WSL..."
wsl --update
wsl --set-default-version 2

Write-Host "Starting Docker Desktop..."
Start-Process -FilePath $dockerDesktop -WindowStyle Hidden

Write-Host "Waiting for Docker Engine..."
$deadline = (Get-Date).AddMinutes(5)
do {
    Start-Sleep -Seconds 5
    & $docker info *> $null
    $ready = $LASTEXITCODE -eq 0
} while (-not $ready -and (Get-Date) -lt $deadline)

if (-not $ready) {
    throw "Docker Engine did not become ready within 5 minutes. Open Docker Desktop once and finish its first-run setup."
}

& $docker --version
& $docker compose version

Write-Host "Pulling infrastructure images used by Aspire..."
& $docker pull postgres:17
& $docker pull redis:7.4
& $docker pull rabbitmq:4-management

Write-Host "Building solution..."
dotnet build .\MicroOtcAcquisition.sln

if ($StartAppHost) {
    dotnet run --project .\MicroOtcAcquisition.AppHost\MicroOtcAcquisition.AppHost.csproj
}
