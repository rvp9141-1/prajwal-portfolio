from pathlib import Path
from xml.sax.saxutils import escape
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, Preformatted
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.pagesizes import A4
ROOT=Path.cwd(); OUT=ROOT/'output/pdf';OUT.mkdir(parents=True,exist_ok=True)
P=[]
def page(title,kicker,blocks):P.append((title,kicker,blocks))
def p(t):return ('p',t)
def h(t):return ('h',t)
def li(*items):return ('list',items)
def code(t):return ('code',t)
def table(head,rows):return ('table',(head,rows))
def note(t):return ('note',t)
def source(t):return ('source',t)
page('From local project\nto a public website','DEPLOYMENT PLAYBOOK / PRAJWAL S',[
p('A practical deployment guide for your ASP.NET Core portfolio, with professional delivery settings and realistic explanations of CCTV recording, replay, and reporting.'),
note('Prepared 21 September 2026. The application has been updated and tested locally. No cloud service, domain, GitHub repository, or public deployment has been created by this task.'),
h('The recommended route'),
p('Local code → GitHub → automated checks → Docker build → Render web service → HTTPS address → optional custom domain. This is a normal managed-cloud delivery workflow; your laptop does not need to stay on.'),
table(['Deliverable','Included'],[['Application','Full ASP.NET Core MVC app, not only an HTML export.'],['Configuration','Compatible Dockerfile, Render Blueprint, environment example and CI workflow.'],['Operational basics','Health check, production editor restriction, response headers, public URL, robots and sitemap.'],['Portfolio','CCTV experience summary and a detailed engineering use-case page.']]),
h('Read this in order'),
p('Pages 2-7: deploy and share. Page 8: Azure alternative. Pages 9-10: data and CCTV architecture. Pages 11-13: project presentation, troubleshooting and launch checks. Page 14: official references.'),
p('Replace every YOUR-* placeholder with your actual value. Hosting account creation and paid resource selection are actions you perform after reviewing the provider dashboard.')])
page('Choose the right hosting shape','01 / ARCHITECTURE',[
p('A website becomes public when a cloud server runs its application and an internet-facing hostname routes requests to it. DNS maps your domain to the host; TLS provides HTTPS; the server returns the page to each visitor.'),
table(['Component','For this project'],[['Source control','GitHub stores reviewed source and change history.'],['CI','GitHub Actions compiles the app, runs HTTP checks, and builds the container.'],['Runtime','Render runs the ASP.NET Core Docker container on port 8080.'],['Public endpoint','The hosting edge receives HTTPS traffic and forwards it to the app.'],['Content','App_Data/portfolio.json is packaged into each release.'],['Domain','An optional domain points to the same cloud service.']]),
h('Recommended starting scope'),
p('Deploy the portfolio as a read-only public application. Edit your profile locally and redeploy. The existing project does not need a cloud database for this release because it does not accept public writes.'),
h('Where alternatives fit'),
li('Azure App Service: a strong fit when you want Microsoft cloud experience alongside C#/.NET. See page 8.','Static hosting: suitable for the separate docs folder, but it does not execute MVC controllers or server-side PDF generation.','VPS or dedicated media host: useful for CCTV streaming processes and protocols that a basic web-app service may not support.'),
note('The included Blueprint selects a paid web instance. Review current prices before creating it. Free services can sleep and have other limits; they are not a promise of continuous availability.'),
source('References: [1] Render Docker; [2] web services; [3] free-service limits; [4] Azure deployment.')])
page('Prepare and test the source','02 / SOURCE AND BUILD',[
h('1. Confirm the tools'),
p('Use Git, a supported .NET SDK capable of building net8.0, and Python 3 for the smoke checks. Docker Desktop is optional locally but required for the local container test.'),
code('dotnet --info\ngit --version\npython --version'),
h('2. Run from the project root'),
code('dotnet publish PrajwalPortfolio/PrajwalPortfolio.csproj -c Release -o tmp/publish\npython tools/smoke_test.py tmp/publish'),
p('Expected: publish succeeds and the script prints PASS. It starts a temporary local server, checks production behavior, and shuts it down.'),
h('3. Create the GitHub repository'),
p('Create an empty private GitHub repository named prajwal-portfolio without a README. This folder currently has no valid Git repository, although an empty .git directory exists. Initialize it below. If you already have valid history elsewhere, use that checkout instead.'),
code('git init -b main\ngit add .\ngit diff --cached --stat\ngit status\ngit commit -m "Prepare portfolio for cloud deployment"\ngit remote add origin https://github.com/YOUR-USER/prajwal-portfolio.git\ngit push -u origin main'),
p('Review staged files before committing. Keep only shareable portfolio material. The supplied .gitignore excludes build outputs, caches, local environment files, archives and generated output. If origin already exists, inspect git remote -v instead of adding another.'),
source('Reference: [5] GitHub import instructions. Commands are tailored to this folder.')])
page('Deploy the complete app on Render','03 / FIRST CLOUD RELEASE',[
h('1. Connect the repository'),
p('Sign in to Render. Create a Web Service using your connected GitHub account, then select prajwal-portfolio. Grant access to that repository. Choose branch main and Docker runtime.'),
h('2. Enter these values'),
table(['Setting','Value'],[['Root directory','Leave empty (repository root).'],['Dockerfile path','./PrajwalPortfolio/Dockerfile'],['Docker build context','./PrajwalPortfolio'],['Health check','/health'],['Container port','8080, set by ASPNETCORE_URLS.'],['Auto-deploy','After CI Checks Pass.'],['Region','Choose a suitable nearby region.'],['Instance','A suitable paid instance for steady availability.']]),
h('3. Add the environment settings'),
p('Use page 5. Initially leave Portfolio__PublicUrl empty if your final hostname is unknown. AllowedHosts can temporarily be * during setup; replace it with your assigned hostname before announcing the site.'),
h('4. Build and open'),
p('Create the service after reviewing its plan. Wait for build and health checks. Copy the generated HTTPS address, enter it in Portfolio__PublicUrl, set AllowedHosts, and redeploy. Test the homepage and /Resume/Pdf from a phone on mobile data.'),
h('Optional: the included Blueprint'),
p('Instead of the manual form, create a Blueprint from the repository using render.yaml. It requests the public URL and allowed hosts. Use the same empty-URL/bootstrap approach if needed. Review its paid plan and choose the region before creation. Do not create both a Blueprint service and a duplicate manual service.'),
source('References: [1] Docker; [2] web services; [6] Blueprint; [7] health checks.')])
page('Required production settings','04 / CONFIGURATION',[
table(['Environment key','Production value / purpose'],[['ASPNETCORE_ENVIRONMENT','Production. Disables developer diagnostics and editing.'],['ASPNETCORE_URLS','http://+:8080. Internal container listener.'],['Hosting__HttpsRedirect','false only when the hosting edge enforces HTTPS.'],['Portfolio__PublicUrl','https://YOUR-SERVICE.onrender.com or final domain; no path/query.'],['AllowedHosts','YOUR-SERVICE.onrender.com;yourdomain.example;www.yourdomain.example. Hostnames only.']]),
p('Double underscores map environment variables to nested ASP.NET configuration. .env.example is a reference: the app does not load it automatically. Set the keys in your cloud service environment panel.'),
h('The public origin'),
p('PublicUrl supplies the resume link, homepage canonical tag and sitemap URLs. Invalid values stop startup. Until it is set, the sitemap returns 404 and the resume uses the profile GitHub URL as a fallback. Incoming Host headers do not determine generated public links.'),
h('HTTPS behind the host'),
p('Render terminates public HTTPS at its edge. The container listens on internal HTTP. Application redirection is disabled for this deployment to avoid proxy redirect problems. Do not use that setting for an internet-facing HTTP server without an HTTPS-enforcing edge. No globally trusted forwarded-header setting is added.'),
h('Updating content'),
p('The public editor is unavailable. Edit App_Data/portfolio.json locally, review and redeploy. Local editing requires Development mode and a loopback connection. Remote editing would require administrator authentication, authorization and persistent storage.'),
note('This release needs no database password or camera credentials. Future secrets belong in host-managed settings or a secret manager, never in public pages or source files.'),
source('Reference: [8] environment settings. The keys and behavior describe the supplied application code.')])
page('Domain, HTTPS and Google Search','05 / SHARE YOUR SITE',[
h('1. Start with the generated link'),
p('Your generated host address is already public. Send the HTTPS link to someone outside your Wi-Fi network. Test with your laptop switched off after deployment to confirm the cloud service is serving it.'),
h('2. Connect a domain you own'),
li('Buy a domain from a registrar if you want a personal address. A custom domain is optional.','In the service settings, add the exact custom domain. Follow the DNS records displayed by the host; do not invent an IP address from an example.','For a subdomain, the host will commonly provide a CNAME target. Root-domain configuration depends on the registrar and host instructions.','Verify the domain in the hosting dashboard and wait for certificate issuance. Open the HTTPS URL and confirm there is no certificate warning.'),
h('3. Update the app'),
p('Set Portfolio__PublicUrl to your chosen canonical HTTPS origin. Add the provider and custom hostnames to AllowedHosts. Redeploy. Download the resume again and verify its link. Choose one canonical domain and configure the host redirect for its alternate form.'),
h('4. Make the portfolio discoverable'),
li('Create a Google Search Console property and verify ownership, typically using the requested DNS TXT record.','Submit https://YOUR-DOMAIN/sitemap.xml. Check that /robots.txt and /sitemap.xml return valid responses.','Use URL Inspection to request indexing of the homepage and engineering page.','Use clear titles and real project details. Keep operational cameras, recordings and administrator screens private.'),
note('Opening a shared link and finding a Google result are different outcomes. Google does not guarantee immediate indexing or ranking. Publishing does not immediately make a name search find the site.'),
source('References: [9] Render domains; [10] Google indexing requests.')])
page('Make updates repeatable','06 / CI, RELEASE AND ROLLBACK',[
h('What the workflow does'),
p('.github/workflows/ci.yml runs for main pushes and pull requests. It publishes the app, executes tools/smoke_test.py and builds the Linux container. A compile failure, broken production route or container build failure fails the check.'),
h('Normal update cycle'),
code('git switch -c update-portfolio\n# Edit files and run publish + smoke checks.\ngit add PrajwalPortfolio docs\ngit commit -m "Update project experience"\ngit push -u origin update-portfolio'),
p('Open a GitHub pull request, review changes, wait for Portfolio checks and merge to main. Configure branch rules to require the check where your repository plan supports them. Render should deploy the main commit after CI passes.'),
h('Verify the release'),
li('Compare the deployed commit with the intended GitHub commit.','Check /health, the homepage, engineering page and resume PDF.','Confirm /Resume/Edit remains unavailable and no debug exception page is exposed.','Check phone layout, links, public URL and application logs.'),
h('Rollback'),
p('Record the last known-good commit before releasing. If behavior breaks, stop further releases and deploy that commit using the host dashboard. Alternatively, revert the faulty commit in Git and let checks run. After repair, deliberately re-enable the release flow. A code rollback cannot restore a future database or deleted recordings.'),
note('Local compilation and HTTP checks passed during this task. Docker is not installed here, so the container build must pass in GitHub Actions before launch. Hosted CI and cloud deployment have not run yet.'),
source('References: [11] GitHub .NET CI; [12] Render deployment behavior.')])
page('Azure alternative for .NET roles','07 / MICROSOFT CLOUD PATH',[
p('Choose this route instead of Render if you want Azure experience alongside .NET. Hosting on both services is unnecessary for a first release.'),
h('Deploy from Visual Studio'),
li('Create an Azure account/subscription. Review resource costs and configure a budget alert.','Open PrajwalPortfolio.sln in a compatible Visual Studio. Build Release and run the supplied smoke checks.','Right-click PrajwalPortfolio, choose Publish, then Azure and Azure App Service. Select the Linux or Windows target appropriate for your account.','Create or select a resource group, app, region and App Service plan. Select a supported .NET 8 runtime for this project, or upgrade it before choosing .NET 10.','Publish Release and open the generated Azure hostname.','Set ASPNETCORE_ENVIRONMENT=Production, Portfolio__PublicUrl, AllowedHosts and Hosting__HttpsRedirect=false in app settings. Enable platform HTTPS Only. Let Azure manage the listener for a code deployment; do not copy the container-specific ASPNETCORE_URLS setting into a native code deployment.','Configure /health where your plan supports platform health checks. Enable application logging, connect the domain and certificate, then verify production routes.'),
h('Automate after the first publish'),
p('Connect GitHub through App Service Deployment Center. Review its generated workflow and prefer federated identity for cloud authentication where supported. Run build and smoke checks before deployment. Use staging slots when your plan supports them.'),
h('Runtime lifecycle'),
p('The application targets .NET 8, supported until November 2026. Plan a tested .NET 10 LTS upgrade before that date: update the target framework, Docker SDK/runtime images and CI SDK together. Repeat build, HTTP and container checks. .NET 10 support runs through November 2028.'),
source('References: [4] Azure deployment; [13] app settings; [14] .NET support lifecycle.')])
page('Storage and operational ownership','08 / DATA, BACKUPS AND COST',[
h('This portfolio deployment'),
p('App_Data/portfolio.json ships with the published release. Production editing is disabled; repository history is the source of truth. A new release replaces the file. Do not expect manual changes inside a running cloud container to survive redeployment.'),
h('When you need a database'),
p('Accounts, camera inventory, incidents, report jobs and a remote editor require persistent application data. Introduce a managed SQL database and migrations. Large video files belong in recording storage or object storage; database records hold metadata and object keys.'),
table(['Data','Suggested ownership'],[['Profile and public descriptions','Versioned repository content.'],['Users, roles and incidents','Managed SQL database with backups.'],['Recordings','Persistent recorder volume and/or object storage with retention.'],['Report exports','Private object storage with access checks and expiry.'],['Logs and metrics','Central monitoring with retention limits.']]),
h('Backups must be recoverable'),
p('For a future operational system, choose backup frequency, retention and a recovery owner. Test restoring the database and a recording. Keep schema versions with releases. A restart or code rollback is not a backup.'),
h('Budget for the workload'),
p('CCTV adds recording capacity, upload traffic, viewing traffic and potentially transcoding CPU/GPU. One continuous 2 Mbit/s stream produces about 21.6 GB/day (decimal), excluding overhead. Four such streams retained for 30 days use about 2.59 TB before redundancy. Actual usage depends on bitrate and schedule.'),
note('Render persistent disks need supported paid services and are tied to one service instance. They are not a shared multi-instance database. Review storage limitations before adding a disk.'),
source('References: [15] persistent storage; [16] workers. Capacity figures are illustrative arithmetic, not measured project results.')])
page('How a real CCTV deployment works','09 / LIVE SYSTEM ARCHITECTURE',[
note('This is a design reference for a live system. The portfolio describes your confirmed experience; this repository does not contain an operational CCTV backend.'),
h('Separate video processing from the website'),
p('Cameras on a site network → local gateway/recorder → secure outbound connection → media service → authenticated browser player. ASP.NET Core APIs manage users, metadata, events and report jobs. A database stores searchable records; recording storage holds video.'),
table(['Capability','Production consideration'],[['Live view','Route RTSP input to browser-compatible WebRTC or HLS. Test codecs and network compatibility.'],['Recording','Persist timestamped segments; monitor write failures, free space, retention and disconnects.'],['Replay','List available time ranges; seek by camera and UTC time; display gaps honestly.'],['Reports','Use consistent filters; queue large exports and provide traceable downloads.']]),
h('A practical technology option'),
p('MediaMTX can route protocols, record streams and expose playback. FFmpeg is useful when conversion is required. These are suggestions for a future demo, not claims about your past libraries. A dedicated VM or suitable media host is often better suited to recording than the portfolio web process.'),
h('Define settings before connecting cameras'),
li('Camera identity, source, credentials, codec and network route. Use an outbound gateway or VPN; never put camera credentials in HTML.','Viewer/operator/admin roles, recording policy, retention, display time zone, report filters and audit events.','WebRTC connectivity and TURN if needed, TLS, access checks and storage/egress budgets. Test from another network and mobile browser.'),
p('Useful report fields: report ID, selected period, source, event time, description, review status, generated-by and generated-at. PDF/CSV exports should match the filters shown on screen.'),
source('References: [17] MediaMTX overview; [18] recording; [19] playback; [20] browser streaming.')])
page('Present your experience credibly','10 / PORTFOLIO AND SKILLS',[
h('What was added'),
p('The CCTV Monitoring, Recording & Replay summary describes your experience in live monitoring, recording, replay and reporting. It does not assign this work to an unconfirmed employer or name unconfirmed libraries.'),
p('The engineering.html page explains the operator journey: observe an event, locate its source and time, review recorded activity, then generate a summary for follow-up. It separates experience from illustrative production design considerations.'),
h('A description you can reuse'),
note('Worked on CCTV live monitoring, recording, replay, and report-generation workflows. These capabilities support observing current activity, reviewing recorded events, and preparing operational summaries for follow-up.'),
h('Skills to strengthen next'),
table(['Priority','Practical proof'],[['C# and ASP.NET Core','An API with validation, async I/O and consistent errors.'],['SQL Server and EF Core','Migrations, indexed queries, paging and transactions.'],['Testing and security','Integration tests, authentication, roles and secret handling.'],['Cloud delivery','Public deployment, Docker build, CI and recovery notes.'],['Operational visibility','Structured logs, health checks and failure alerts.'],['Real-time systems','SignalR for status/events; a separate media path for video.']]),
p('These recommendations fit your .NET background; they are not a claimed ranking of all job openings. Keep current skills separate from learning goals. Add metrics only when you can explain their measurement and use only material authorized for public sharing.'),
h('Content consistency'),
p('MVC profile JSON and the static docs site remain separate variants. Both received the CCTV summary and engineering page. Treat MVC as authoritative for this full-app deployment. The static downloadable resume PDF was not regenerated in this task.')])
page('Troubleshoot common failures','11 / DIAGNOSIS',[
table(['Symptom','Check'],[['Docker COPY or restore fails','Use PrajwalPortfolio as the Docker context. Its csproj must be at that context root.'],['Missing framework / SDK','Project, CI and container need compatible .NET versions. Docker images now use 8.0 instead of 2.1.'],['502 or unhealthy service','Read startup logs. Check port 8080, valid PublicUrl and valid profile JSON.'],['HTTP 400 on real domain','AllowedHosts must include the hostname without https:// or a path.'],['Redirect loop','Confirm HTTPS at the host edge and Hosting__HttpsRedirect=false for this deployment.'],['Sitemap 404','Set PublicUrl to an HTTPS origin and redeploy.'],['GitHub link in resume','PublicUrl remains unset; supply the deployed origin.'],['Editor 404','Expected in production. Edit locally and redeploy.'],['Commit does not deploy','Confirm Actions ran on main and passed. Zero checks do not satisfy the gate.'],['Local changes missing online','Commit profile JSON and deploy the new release.'],['Static resume differs','docs/assets is separate; /Resume/Pdf uses current MVC profile data.']]),
h('Use the smallest useful evidence'),
p('Start with the failed build step or first startup exception. Check the commit, environment values and /health before changing several settings. Do not expose secrets in logs or public issues.'),
h('Local Docker check, if installed'),
code('docker build -t prajwal-portfolio -f PrajwalPortfolio/Dockerfile PrajwalPortfolio\ndocker run --rm -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Production -e Hosting__HttpsRedirect=false prajwal-portfolio'),
p('Open http://localhost:8080 and /health. This is a local HTTP test, not a public hosting configuration.'),
source('References: [1] Docker; [7] health checks; [12] deployment gating.')])
page('Launch and maintenance checklist','12 / HANDOVER',[
h('Before sharing'),
li('GitHub contains reviewed source without credentials or non-public material.','Portfolio checks passes, including the Linux container build.','Hosting plan, billing alerts and account ownership are understood.','Production mode is enabled and /Resume/Edit is inaccessible.','PublicUrl and AllowedHosts match the actual hostname.','HTTPS, homepage, engineering page, /health and /Resume/Pdf work.','A phone on another network can open the site.','The generated resume links to the correct site and project wording is accurate.','Record the last known-good commit and recovery steps.'),
h('After launch'),
p('Use an external uptime monitor for /health. Review errors and cost alerts. Patch dependencies and rebuild the runtime regularly. Re-run checks on each change. Test certificate and key user flows after DNS or host changes. Schedule the .NET 10 upgrade before .NET 8 support ends.'),
table(['File','Purpose'],[['render.yaml','Repeatable cloud service settings.'],['.github/workflows/ci.yml','Build, HTTP checks and container build.'],['.env.example','Environment reference without credentials.'],['tools/smoke_test.py','Executable production behavior checks.'],['DEPLOYMENT_GUIDE.md','Editable companion to this PDF.'],['wwwroot/engineering.html','Public recording/replay/reporting use cases.']]),
h('Verification and remaining steps'),
p('Verified locally: Release publish and production HTTP checks. Not verified here: Docker execution, hosted Actions, cloud accounts, domain/DNS, cloud availability or actual cameras. Docker is unavailable locally. Repository creation, hosting setup, real domain values and cloud checks remain the launch steps.')])
refs=[('Render: Docker','https://render.com/docs/docker'),('Render: Web services','https://render.com/docs/web-services'),('Render: Free services','https://render.com/docs/free'),('Microsoft: Deploy ASP.NET to Azure','https://learn.microsoft.com/en-us/azure/app-service/quickstart-dotnetcore'),('GitHub: Import local source','https://docs.github.com/en/migrations/importing-source-code/using-the-command-line-to-import-source-code/adding-locally-hosted-code-to-github'),('Render: Blueprint specification','https://render.com/docs/blueprint-spec'),('Render: Health checks','https://render.com/docs/health-checks'),('Render: Environment variables','https://render.com/docs/configure-environment-variables'),('Render: Custom domains','https://render.com/docs/custom-domains'),('Google: Request indexing','https://developers.google.com/search/docs/crawling-indexing/ask-google-to-recrawl'),('GitHub: Build and test .NET','https://docs.github.com/en/actions/tutorials/build-and-test-code/net'),('Render: Deploys and CI gating','https://render.com/docs/deploys'),('Microsoft: Azure app settings','https://learn.microsoft.com/en-us/azure/app-service/configure-common'),('Microsoft: .NET support','https://learn.microsoft.com/en-us/dotnet/core/releases-and-support'),('Render: Persistent disks','https://render.com/docs/disks'),('Render: Background workers','https://render.com/docs/background-workers'),('MediaMTX: Introduction','https://mediamtx.org/docs/kickoff/introduction'),('MediaMTX: Recording','https://mediamtx.org/docs/features/record'),('MediaMTX: Playback','https://mediamtx.org/docs/features/playback'),('MediaMTX: Browser playback','https://mediamtx.org/docs/read/web-browsers')]
page('Official references','13 / REFERENCE DESK',[
p('Documentation checked on 21 September 2026. Dashboard labels, pricing and versions can change. Use the provider page for final values shown in your account.'),('refs',refs),note('Scope: deployment preparation and portfolio presentation. This guide does not certify a complete production CCTV product. Real streaming, remote administration and incident-data processing require the separate services described earlier.')])
styles=getSampleStyleSheet()
styles.add(ParagraphStyle(name='BodyX',fontName='Helvetica',fontSize=10.2,leading=14.4,textColor=colors.HexColor('#334155'),spaceAfter=9))
styles.add(ParagraphStyle(name='HeadX',fontName='Helvetica-Bold',fontSize=13,leading=17,textColor=colors.HexColor('#122940'),spaceBefore=9,spaceAfter=6))
styles.add(ParagraphStyle(name='TitleX',fontName='Helvetica-Bold',fontSize=27,leading=31,textColor=colors.HexColor('#122940'),spaceAfter=18))
styles.add(ParagraphStyle(name='KickX',fontName='Helvetica-Bold',fontSize=9,leading=12,textColor=colors.HexColor('#1769aa'),spaceAfter=12))
styles.add(ParagraphStyle(name='NoteX',parent=styles['BodyX'],backColor=colors.HexColor('#eaf2fa'),borderPadding=10,spaceBefore=5,spaceAfter=15,fontSize=9.5,leading=13))
styles.add(ParagraphStyle(name='CellX',parent=styles['BodyX'],fontSize=9.2,leading=12,spaceAfter=0))
styles.add(ParagraphStyle(name='SmallX',parent=styles['BodyX'],fontSize=8.1,leading=10.5,textColor=colors.HexColor('#64748b')))
styles.add(ParagraphStyle(name='CodeX',fontName='Courier',fontSize=8.6,leading=12,textColor=colors.HexColor('#172a40'),backColor=colors.HexColor('#f0f3f7'),borderPadding=8,spaceBefore=5,spaceAfter=12))
def clean(t):return t.replace('→',' -> ').replace('—','-').replace('–','-')
def para(text,style='BodyX'):return Paragraph(escape(clean(text)).replace('\n','<br/>'),styles[style])
def chrome(c,doc):
 c.saveState();w,ht=A4;c.setStrokeColor(colors.HexColor('#d8e3ee'));c.line(44,ht-36,w-44,ht-36)
 c.setFont('Helvetica-Bold',8);c.setFillColor(colors.HexColor('#1769aa'));c.drawString(44,ht-27,'PRAJWAL S / CLOUD DEPLOYMENT')
 c.setFont('Helvetica',8);c.setFillColor(colors.HexColor('#64748b'));c.drawRightString(w-44,ht-27,'PROJECT-SPECIFIC GUIDE')
 c.line(44,36,w-44,36);c.drawString(44,23,'21 SEPTEMBER 2026  |  LOCAL BUILD VERIFIED');c.drawRightString(w-44,23,f'{doc.page:02d}');c.restoreState()
story=[];md=['# Production deployment and project guide\n\nPrepared 21 September 2026.\n']
for idx,(title,kicker,blocks) in enumerate(P):
 if idx:story.append(PageBreak())
 story += [para(kicker,'KickX'),para(title,'TitleX')];md += ['\n## '+title.replace('\n',' ')+'\n']
 for kind,v in blocks:
  if kind in ('p','h','note','source'):
   story.append(para(v,{'p':'BodyX','h':'HeadX','note':'NoteX','source':'SmallX'}[kind]));md.append(('### ' if kind=='h' else '> ' if kind=='note' else '')+v+'\n')
  elif kind=='list':
   for item in v:story.append(Paragraph('&#8226; '+escape(clean(item)),styles['BodyX']))
   md.append('\n'.join('- '+x for x in v)+'\n')
  elif kind=='code':
   import textwrap
   display='\n'.join(' `\n'.join(textwrap.wrap(line,width=90,subsequent_indent='  ',break_long_words=False,break_on_hyphens=False)) if line else '' for line in v.splitlines())
   story.append(Preformatted(display,styles['CodeX']));md.append('```powershell\n'+v+'\n```\n')
  elif kind=='table':
   heads,rows=v;cells=[[para(x,'CellX') for x in heads]]+[[para(x,'CellX') for x in row] for row in rows]
   tb=Table(cells,colWidths=[155,A4[0]-88-155],hAlign='LEFT',repeatRows=1)
   tb.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),colors.HexColor('#eaf2fa')),('VALIGN',(0,0),(-1,-1),'TOP'),('LEFTPADDING',(0,0),(-1,-1),9),('RIGHTPADDING',(0,0),(-1,-1),9),('TOPPADDING',(0,0),(-1,-1),8),('BOTTOMPADDING',(0,0),(-1,-1),8),('LINEBELOW',(0,0),(-1,-1),.4,colors.HexColor('#d8e3ee'))]))
   story.extend([tb,Spacer(1,10)]);md.append('| '+' | '.join(heads)+' |\n|---|---|\n'+'\n'.join('| '+' | '.join(row)+' |' for row in rows)+'\n')
  elif kind=='refs':
   for n,(label,url) in enumerate(v,1):story.append(Paragraph(f'<b>[{n:02d}]</b> <a href="{escape(url)}" color="#1769aa">{escape(label)}</a>',styles['BodyX']))
   md += [f'{n}. [{label}]({url})' for n,(label,url) in enumerate(v,1)]
path=OUT/'Production_Deployment_and_Project_Guide.pdf'
SimpleDocTemplate(str(path),pagesize=A4,leftMargin=44,rightMargin=44,topMargin=54,bottomMargin=49,title='Prajwal Portfolio - Production Deployment and Project Guide',author='Prajwal S').build(story,onFirstPage=chrome,onLaterPages=chrome)
(ROOT/'DEPLOYMENT_GUIDE.md').write_text('\n'.join(md)+'\n',encoding='utf-8')
from pypdf import PdfReader
reader=PdfReader(str(path));print('PDF:',path);print('Pages:',len(reader.pages),'Expected:',len(P))
for i,pg in enumerate(reader.pages,1):print(i,len(pg.extract_text()))
