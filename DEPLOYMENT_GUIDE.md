# Production deployment and project guide

Prepared 21 September 2026.


## From local project to a public website

A practical deployment guide for your ASP.NET Core portfolio, with professional delivery settings and realistic explanations of CCTV recording, replay, and reporting.

> Prepared 21 September 2026. The application has been updated and tested locally. No cloud service, domain, GitHub repository, or public deployment has been created by this task.

### The recommended route

Local code → GitHub → automated checks → Docker build → Render web service → HTTPS address → optional custom domain. This is a normal managed-cloud delivery workflow; your laptop does not need to stay on.

| Deliverable | Included |
|---|---|
| Application | Full ASP.NET Core MVC app, not only an HTML export. |
| Configuration | Compatible Dockerfile, Render Blueprint, environment example and CI workflow. |
| Operational basics | Health check, production editor restriction, response headers, public URL, robots and sitemap. |
| Portfolio | CCTV experience summary and a detailed engineering use-case page. |

### Read this in order

Pages 2-7: deploy and share. Page 8: Azure alternative. Pages 9-10: data and CCTV architecture. Pages 11-13: project presentation, troubleshooting and launch checks. Page 14: official references.

Replace every YOUR-* placeholder with your actual value. Hosting account creation and paid resource selection are actions you perform after reviewing the provider dashboard.


## Choose the right hosting shape

A website becomes public when a cloud server runs its application and an internet-facing hostname routes requests to it. DNS maps your domain to the host; TLS provides HTTPS; the server returns the page to each visitor.

| Component | For this project |
|---|---|
| Source control | GitHub stores reviewed source and change history. |
| CI | GitHub Actions compiles the app, runs HTTP checks, and builds the container. |
| Runtime | Render runs the ASP.NET Core Docker container on port 8080. |
| Public endpoint | The hosting edge receives HTTPS traffic and forwards it to the app. |
| Content | App_Data/portfolio.json is packaged into each release. |
| Domain | An optional domain points to the same cloud service. |

### Recommended starting scope

Deploy the portfolio as a read-only public application. Edit your profile locally and redeploy. The existing project does not need a cloud database for this release because it does not accept public writes.

### Where alternatives fit

- Azure App Service: a strong fit when you want Microsoft cloud experience alongside C#/.NET. See page 8.
- Static hosting: suitable for the separate docs folder, but it does not execute MVC controllers or server-side PDF generation.
- VPS or dedicated media host: useful for CCTV streaming processes and protocols that a basic web-app service may not support.

> The included Blueprint selects Render's free web instance. It can sleep while idle, restart, and lose local filesystem changes. It is suitable for this read-only portfolio, but may not be continuously available.

References: [1] Render Docker; [2] web services; [3] free-service limits; [4] Azure deployment.


## Prepare and test the source

### 1. Confirm the tools

Use Git, a supported .NET SDK capable of building net8.0, and Python 3 for the smoke checks. Docker Desktop is optional locally but required for the local container test.

```powershell
dotnet --info
git --version
python --version
```

### 2. Run from the project root

```powershell
dotnet publish PrajwalPortfolio/PrajwalPortfolio.csproj -c Release -o tmp/publish
python tools/smoke_test.py tmp/publish
```

Expected: publish succeeds and the script prints PASS. It starts a temporary local server, checks production behavior, and shuts it down.

### 3. Create the GitHub repository

Create an empty private GitHub repository named prajwal-portfolio without a README. This folder currently has no valid Git repository, although an empty .git directory exists. Initialize it below. If you already have valid history elsewhere, use that checkout instead.

```powershell
git init -b main
git add .
git diff --cached --stat
git status
git commit -m "Prepare portfolio for cloud deployment"
git remote add origin https://github.com/YOUR-USER/prajwal-portfolio.git
git push -u origin main
```

Review staged files before committing. Keep only shareable portfolio material. The supplied .gitignore excludes build outputs, caches, local environment files, archives and generated output. If origin already exists, inspect git remote -v instead of adding another.

Reference: [5] GitHub import instructions. Commands are tailored to this folder.


## Deploy the complete app on Render

### 1. Connect the repository

Sign in to Render. Create a Web Service using your connected GitHub account, then select prajwal-portfolio. Grant access to that repository. Choose branch main and Docker runtime.

### 2. Enter these values

| Setting | Value |
|---|---|
| Root directory | Leave empty (repository root). |
| Dockerfile path | ./PrajwalPortfolio/Dockerfile |
| Docker build context | ./PrajwalPortfolio |
| Health check | /health |
| Container port | 8080, set by ASPNETCORE_URLS. |
| Auto-deploy | After CI Checks Pass. |
| Region | Choose a suitable nearby region. |
| Instance | A suitable paid instance for steady availability. |

### 3. Add the environment settings

Use page 5. Initially leave Portfolio__PublicUrl empty if your final hostname is unknown. AllowedHosts can temporarily be * during setup; replace it with your assigned hostname before announcing the site.

### 4. Build and open

Create the service after reviewing its plan. Wait for build and health checks. Copy the generated HTTPS address, enter it in Portfolio__PublicUrl, set AllowedHosts, and redeploy. Test the homepage and /Resume/Pdf from a phone on mobile data.

### Optional: the included Blueprint

Instead of the manual form, create a Blueprint from the repository using render.yaml. It requests the public URL and allowed hosts. Use the same empty-URL/bootstrap approach if needed. Confirm the free plan and choose the region before creation. Do not create both a Blueprint service and a duplicate manual service.

References: [1] Docker; [2] web services; [6] Blueprint; [7] health checks.


## Required production settings

| Environment key | Production value / purpose |
|---|---|
| ASPNETCORE_ENVIRONMENT | Production. Disables developer diagnostics and editing. |
| ASPNETCORE_URLS | http://+:8080. Internal container listener. |
| Hosting__HttpsRedirect | false only when the hosting edge enforces HTTPS. |
| Portfolio__PublicUrl | https://YOUR-SERVICE.onrender.com or final domain; no path/query. |
| AllowedHosts | YOUR-SERVICE.onrender.com;yourdomain.example;www.yourdomain.example. Hostnames only. |

Double underscores map environment variables to nested ASP.NET configuration. .env.example is a reference: the app does not load it automatically. Set the keys in your cloud service environment panel.

### The public origin

PublicUrl supplies the resume link, homepage canonical tag and sitemap URLs. Invalid values stop startup. Until it is set, the sitemap returns 404 and the resume uses the profile GitHub URL as a fallback. Incoming Host headers do not determine generated public links.

### HTTPS behind the host

Render terminates public HTTPS at its edge. The container listens on internal HTTP. Application redirection is disabled for this deployment to avoid proxy redirect problems. Do not use that setting for an internet-facing HTTP server without an HTTPS-enforcing edge. No globally trusted forwarded-header setting is added.

### Updating content

The public editor is unavailable. Edit App_Data/portfolio.json locally, review and redeploy. Local editing requires Development mode and a loopback connection. Remote editing would require administrator authentication, authorization and persistent storage.

> This release needs no database password or camera credentials. Future secrets belong in host-managed settings or a secret manager, never in public pages or source files.

Reference: [8] environment settings. The keys and behavior describe the supplied application code.


## Domain, HTTPS and Google Search

### 1. Start with the generated link

Your generated host address is already public. Send the HTTPS link to someone outside your Wi-Fi network. Test with your laptop switched off after deployment to confirm the cloud service is serving it.

### 2. Connect a domain you own

- Buy a domain from a registrar if you want a personal address. A custom domain is optional.
- In the service settings, add the exact custom domain. Follow the DNS records displayed by the host; do not invent an IP address from an example.
- For a subdomain, the host will commonly provide a CNAME target. Root-domain configuration depends on the registrar and host instructions.
- Verify the domain in the hosting dashboard and wait for certificate issuance. Open the HTTPS URL and confirm there is no certificate warning.

### 3. Update the app

Set Portfolio__PublicUrl to your chosen canonical HTTPS origin. Add the provider and custom hostnames to AllowedHosts. Redeploy. Download the resume again and verify its link. Choose one canonical domain and configure the host redirect for its alternate form.

### 4. Make the portfolio discoverable

- Create a Google Search Console property and verify ownership, typically using the requested DNS TXT record.
- Submit https://YOUR-DOMAIN/sitemap.xml. Check that /robots.txt and /sitemap.xml return valid responses.
- Use URL Inspection to request indexing of the homepage and engineering page.
- Use clear titles and real project details. Keep operational cameras, recordings and administrator screens private.

> Opening a shared link and finding a Google result are different outcomes. Google does not guarantee immediate indexing or ranking. Publishing does not immediately make a name search find the site.

References: [9] Render domains; [10] Google indexing requests.


## Make updates repeatable

### What the workflow does

.github/workflows/ci.yml runs for main pushes and pull requests. It publishes the app, executes tools/smoke_test.py and builds the Linux container. A compile failure, broken production route or container build failure fails the check.

### Normal update cycle

```powershell
git switch -c update-portfolio
# Edit files and run publish + smoke checks.
git add PrajwalPortfolio docs
git commit -m "Update project experience"
git push -u origin update-portfolio
```

Open a GitHub pull request, review changes, wait for Portfolio checks and merge to main. Configure branch rules to require the check where your repository plan supports them. Render should deploy the main commit after CI passes.

### Verify the release

- Compare the deployed commit with the intended GitHub commit.
- Check /health, the homepage, engineering page and resume PDF.
- Confirm /Resume/Edit remains unavailable and no debug exception page is exposed.
- Check phone layout, links, public URL and application logs.

### Rollback

Record the last known-good commit before releasing. If behavior breaks, stop further releases and deploy that commit using the host dashboard. Alternatively, revert the faulty commit in Git and let checks run. After repair, deliberately re-enable the release flow. A code rollback cannot restore a future database or deleted recordings.

> Local compilation and HTTP checks passed during this task. Docker is not installed here, so the container build must pass in GitHub Actions before launch. Hosted CI and cloud deployment have not run yet.

References: [11] GitHub .NET CI; [12] Render deployment behavior.


## Azure alternative for .NET roles

Choose this route instead of Render if you want Azure experience alongside .NET. Hosting on both services is unnecessary for a first release.

### Deploy from Visual Studio

- Create an Azure account/subscription. Review resource costs and configure a budget alert.
- Open PrajwalPortfolio.sln in a compatible Visual Studio. Build Release and run the supplied smoke checks.
- Right-click PrajwalPortfolio, choose Publish, then Azure and Azure App Service. Select the Linux or Windows target appropriate for your account.
- Create or select a resource group, app, region and App Service plan. Select a supported .NET 8 runtime for this project, or upgrade it before choosing .NET 10.
- Publish Release and open the generated Azure hostname.
- Set ASPNETCORE_ENVIRONMENT=Production, Portfolio__PublicUrl, AllowedHosts and Hosting__HttpsRedirect=false in app settings. Enable platform HTTPS Only. Let Azure manage the listener for a code deployment; do not copy the container-specific ASPNETCORE_URLS setting into a native code deployment.
- Configure /health where your plan supports platform health checks. Enable application logging, connect the domain and certificate, then verify production routes.

### Automate after the first publish

Connect GitHub through App Service Deployment Center. Review its generated workflow and prefer federated identity for cloud authentication where supported. Run build and smoke checks before deployment. Use staging slots when your plan supports them.

### Runtime lifecycle

The application targets .NET 8, supported until November 2026. Plan a tested .NET 10 LTS upgrade before that date: update the target framework, Docker SDK/runtime images and CI SDK together. Repeat build, HTTP and container checks. .NET 10 support runs through November 2028.

References: [4] Azure deployment; [13] app settings; [14] .NET support lifecycle.


## Storage and operational ownership

### This portfolio deployment

App_Data/portfolio.json ships with the published release. Production editing is disabled; repository history is the source of truth. A new release replaces the file. Do not expect manual changes inside a running cloud container to survive redeployment.

### When you need a database

Accounts, camera inventory, incidents, report jobs and a remote editor require persistent application data. Introduce a managed SQL database and migrations. Large video files belong in recording storage or object storage; database records hold metadata and object keys.

| Data | Suggested ownership |
|---|---|
| Profile and public descriptions | Versioned repository content. |
| Users, roles and incidents | Managed SQL database with backups. |
| Recordings | Persistent recorder volume and/or object storage with retention. |
| Report exports | Private object storage with access checks and expiry. |
| Logs and metrics | Central monitoring with retention limits. |

### Backups must be recoverable

For a future operational system, choose backup frequency, retention and a recovery owner. Test restoring the database and a recording. Keep schema versions with releases. A restart or code rollback is not a backup.

### Budget for the workload

CCTV adds recording capacity, upload traffic, viewing traffic and potentially transcoding CPU/GPU. One continuous 2 Mbit/s stream produces about 21.6 GB/day (decimal), excluding overhead. Four such streams retained for 30 days use about 2.59 TB before redundancy. Actual usage depends on bitrate and schedule.

> Render persistent disks need supported paid services and are tied to one service instance. They are not a shared multi-instance database. Review storage limitations before adding a disk.

References: [15] persistent storage; [16] workers. Capacity figures are illustrative arithmetic, not measured project results.


## How a real CCTV deployment works

> This is a design reference for a live system. The portfolio describes your confirmed experience; this repository does not contain an operational CCTV backend.

### Separate video processing from the website

Cameras on a site network → local gateway/recorder → secure outbound connection → media service → authenticated browser player. ASP.NET Core APIs manage users, metadata, events and report jobs. A database stores searchable records; recording storage holds video.

| Capability | Production consideration |
|---|---|
| Live view | Route RTSP input to browser-compatible WebRTC or HLS. Test codecs and network compatibility. |
| Recording | Persist timestamped segments; monitor write failures, free space, retention and disconnects. |
| Replay | List available time ranges; seek by camera and UTC time; display gaps honestly. |
| Reports | Use consistent filters; queue large exports and provide traceable downloads. |

### A practical technology option

MediaMTX can route protocols, record streams and expose playback. FFmpeg is useful when conversion is required. These are suggestions for a future demo, not claims about your past libraries. A dedicated VM or suitable media host is often better suited to recording than the portfolio web process.

### Define settings before connecting cameras

- Camera identity, source, credentials, codec and network route. Use an outbound gateway or VPN; never put camera credentials in HTML.
- Viewer/operator/admin roles, recording policy, retention, display time zone, report filters and audit events.
- WebRTC connectivity and TURN if needed, TLS, access checks and storage/egress budgets. Test from another network and mobile browser.

Useful report fields: report ID, selected period, source, event time, description, review status, generated-by and generated-at. PDF/CSV exports should match the filters shown on screen.

References: [17] MediaMTX overview; [18] recording; [19] playback; [20] browser streaming.


## Present your experience credibly

### What was added

The CCTV Monitoring, Recording & Replay summary describes your experience in live monitoring, recording, replay and reporting. It does not assign this work to an unconfirmed employer or name unconfirmed libraries.

The engineering.html page explains the operator journey: observe an event, locate its source and time, review recorded activity, then generate a summary for follow-up. It separates experience from illustrative production design considerations.

### A description you can reuse

> Worked on CCTV live monitoring, recording, replay, and report-generation workflows. These capabilities support observing current activity, reviewing recorded events, and preparing operational summaries for follow-up.

### Skills to strengthen next

| Priority | Practical proof |
|---|---|
| C# and ASP.NET Core | An API with validation, async I/O and consistent errors. |
| SQL Server and EF Core | Migrations, indexed queries, paging and transactions. |
| Testing and security | Integration tests, authentication, roles and secret handling. |
| Cloud delivery | Public deployment, Docker build, CI and recovery notes. |
| Operational visibility | Structured logs, health checks and failure alerts. |
| Real-time systems | SignalR for status/events; a separate media path for video. |

These recommendations fit your .NET background; they are not a claimed ranking of all job openings. Keep current skills separate from learning goals. Add metrics only when you can explain their measurement and use only material authorized for public sharing.

### Content consistency

MVC profile JSON and the static docs site remain separate variants. Both received the CCTV summary and engineering page. Treat MVC as authoritative for this full-app deployment. The static downloadable resume PDF was not regenerated in this task.


## Troubleshoot common failures

| Symptom | Check |
|---|---|
| Docker COPY or restore fails | Use PrajwalPortfolio as the Docker context. Its csproj must be at that context root. |
| Missing framework / SDK | Project, CI and container need compatible .NET versions. Docker images now use 8.0 instead of 2.1. |
| 502 or unhealthy service | Read startup logs. Check port 8080, valid PublicUrl and valid profile JSON. |
| HTTP 400 on real domain | AllowedHosts must include the hostname without https:// or a path. |
| Redirect loop | Confirm HTTPS at the host edge and Hosting__HttpsRedirect=false for this deployment. |
| Sitemap 404 | Set PublicUrl to an HTTPS origin and redeploy. |
| GitHub link in resume | PublicUrl remains unset; supply the deployed origin. |
| Editor 404 | Expected in production. Edit locally and redeploy. |
| Commit does not deploy | Confirm Actions ran on main and passed. Zero checks do not satisfy the gate. |
| Local changes missing online | Commit profile JSON and deploy the new release. |
| Static resume differs | docs/assets is separate; /Resume/Pdf uses current MVC profile data. |

### Use the smallest useful evidence

Start with the failed build step or first startup exception. Check the commit, environment values and /health before changing several settings. Do not expose secrets in logs or public issues.

### Local Docker check, if installed

```powershell
docker build -t prajwal-portfolio -f PrajwalPortfolio/Dockerfile PrajwalPortfolio
docker run --rm -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Production -e Hosting__HttpsRedirect=false prajwal-portfolio
```

Open http://localhost:8080 and /health. This is a local HTTP test, not a public hosting configuration.

References: [1] Docker; [7] health checks; [12] deployment gating.


## Launch and maintenance checklist

### Before sharing

- GitHub contains reviewed source without credentials or non-public material.
- Portfolio checks passes, including the Linux container build.
- Hosting plan, billing alerts and account ownership are understood.
- Production mode is enabled and /Resume/Edit is inaccessible.
- PublicUrl and AllowedHosts match the actual hostname.
- HTTPS, homepage, engineering page, /health and /Resume/Pdf work.
- A phone on another network can open the site.
- The generated resume links to the correct site and project wording is accurate.
- Record the last known-good commit and recovery steps.

### After launch

Use an external uptime monitor for /health. Review errors and cost alerts. Patch dependencies and rebuild the runtime regularly. Re-run checks on each change. Test certificate and key user flows after DNS or host changes. Schedule the .NET 10 upgrade before .NET 8 support ends.

| File | Purpose |
|---|---|
| render.yaml | Repeatable cloud service settings. |
| .github/workflows/ci.yml | Build, HTTP checks and container build. |
| .env.example | Environment reference without credentials. |
| tools/smoke_test.py | Executable production behavior checks. |
| DEPLOYMENT_GUIDE.md | Editable companion to this PDF. |
| wwwroot/engineering.html | Public recording/replay/reporting use cases. |

### Verification and remaining steps

Verified locally: Release publish and production HTTP checks. Not verified here: Docker execution, hosted Actions, cloud accounts, domain/DNS, cloud availability or actual cameras. Docker is unavailable locally. Repository creation, hosting setup, real domain values and cloud checks remain the launch steps.


## Official references

Documentation checked on 21 September 2026. Dashboard labels, pricing and versions can change. Use the provider page for final values shown in your account.

1. [Render: Docker](https://render.com/docs/docker)
2. [Render: Web services](https://render.com/docs/web-services)
3. [Render: Free services](https://render.com/docs/free)
4. [Microsoft: Deploy ASP.NET to Azure](https://learn.microsoft.com/en-us/azure/app-service/quickstart-dotnetcore)
5. [GitHub: Import local source](https://docs.github.com/en/migrations/importing-source-code/using-the-command-line-to-import-source-code/adding-locally-hosted-code-to-github)
6. [Render: Blueprint specification](https://render.com/docs/blueprint-spec)
7. [Render: Health checks](https://render.com/docs/health-checks)
8. [Render: Environment variables](https://render.com/docs/configure-environment-variables)
9. [Render: Custom domains](https://render.com/docs/custom-domains)
10. [Google: Request indexing](https://developers.google.com/search/docs/crawling-indexing/ask-google-to-recrawl)
11. [GitHub: Build and test .NET](https://docs.github.com/en/actions/tutorials/build-and-test-code/net)
12. [Render: Deploys and CI gating](https://render.com/docs/deploys)
13. [Microsoft: Azure app settings](https://learn.microsoft.com/en-us/azure/app-service/configure-common)
14. [Microsoft: .NET support](https://learn.microsoft.com/en-us/dotnet/core/releases-and-support)
15. [Render: Persistent disks](https://render.com/docs/disks)
16. [Render: Background workers](https://render.com/docs/background-workers)
17. [MediaMTX: Introduction](https://mediamtx.org/docs/kickoff/introduction)
18. [MediaMTX: Recording](https://mediamtx.org/docs/features/record)
19. [MediaMTX: Playback](https://mediamtx.org/docs/features/playback)
20. [MediaMTX: Browser playback](https://mediamtx.org/docs/read/web-browsers)
> Scope: deployment preparation and portfolio presentation. This guide does not certify a complete production CCTV product. Real streaming, remote administration and incident-data processing require the separate services described earlier.

