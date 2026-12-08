$ErrorActionPreference = "Stop"

$projectPath = Join-Path $PSScriptRoot "PrajwalPortfolio"
$env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot ".dotnet_home"
$env:APPDATA = Join-Path $PSScriptRoot ".appdata"
$env:NUGET_PACKAGES = Join-Path $PSScriptRoot ".nuget\packages"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"

Write-Host "Starting Prajwal Portfolio on http://0.0.0.0:5248 ..."
Write-Host ""
Write-Host "Open on this PC:"
Write-Host "  http://127.0.0.1:5248/"
Write-Host ""
Write-Host "Try these links from another device on the same Wi-Fi:"
Get-NetIPAddress -AddressFamily IPv4 |
    Where-Object { $_.IPAddress -notlike "127.*" -and $_.PrefixOrigin -ne "WellKnown" } |
    ForEach-Object { Write-Host ("  http://{0}:5248/" -f $_.IPAddress) }
Write-Host ("  http://{0}:5248/" -f $env:COMPUTERNAME)
Write-Host ""
Write-Host "If mobile says site unreachable, run Setup-PortfolioNetworkAccess.ps1 as Administrator."
Write-Host ""

Set-Location $projectPath
dotnet run --no-build --launch-profile network
