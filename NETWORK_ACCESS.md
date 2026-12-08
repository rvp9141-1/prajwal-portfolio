# Portfolio Network Access

Run the site:

```powershell
.\Start-PortfolioNetwork.ps1
```

If another phone or PC shows "site unreachable":

1. Open PowerShell as Administrator.
2. Run:

```powershell
.\Setup-PortfolioNetworkAccess.ps1
```

Stable same link:

- A normal Wi-Fi router can change your PC IP after restart. To keep one link, reserve this PC's IPv4 address in the router DHCP settings.
- If your router supports a local hostname, use `http://DESKTOP-UGE8RF6:5248/`.
- If a phone still cannot open it after firewall access, the Wi-Fi may have client isolation enabled. Turn off AP/client isolation or use a different hotspot/router.
- A link that works everywhere, even outside your Wi-Fi, needs hosting or a tunnel. A link that works offline can only work inside the local network while this PC is running the app.
