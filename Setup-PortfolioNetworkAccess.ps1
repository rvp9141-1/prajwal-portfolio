$ErrorActionPreference = "Stop"

Write-Host "This script opens Windows Firewall for the portfolio on TCP port 5248."
Write-Host "Run it from PowerShell as Administrator."
Write-Host ""

$profiles = Get-NetConnectionProfile
foreach ($profile in $profiles) {
    if ($profile.NetworkCategory -eq "Public") {
        Write-Host ("Changing network '{0}' from Public to Private." -f $profile.Name)
        Set-NetConnectionProfile -InterfaceIndex $profile.InterfaceIndex -NetworkCategory Private
    }
}

$existing = Get-NetFirewallRule -DisplayName "Prajwal Portfolio Local Web 5248" -ErrorAction SilentlyContinue
if (-not $existing) {
    New-NetFirewallRule `
        -DisplayName "Prajwal Portfolio Local Web 5248" `
        -Direction Inbound `
        -Action Allow `
        -Protocol TCP `
        -LocalPort 5248 `
        -Profile Private,Domain | Out-Null
}

Write-Host ""
Write-Host "Done. Start the site with Start-PortfolioNetwork.ps1 and open one of the printed links."
Write-Host "For the same link every time, reserve this PC's IPv4 address in your router DHCP settings."
