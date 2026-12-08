# Prajwal Portfolio

A responsive Angular 21 homepage powered by ASP.NET Core 10. The profile JSON supplies the project cards, skills, experience, contact links, and downloadable résumé.

## Run the complete site

On this Windows checkout, double-click **Run-Portfolio.cmd**. It builds the Angular source, starts the ASP.NET Core project with the workspace SDK, and opens the local address. Keep the console open while using the site. To run from the Visual Studio 2022 terminal, enter `.\Run-Portfolio.cmd` from the repository root. Use `-NoBrowser` to print the address without opening a tab.

Use the .NET 10 SDK and Node.js 24. Run these PowerShell commands from the repository root.

Open `Open-Portfolio-Source.cmd` to launch the root solution in Visual Studio 2022. Select the **http** launch profile and press **F5**. The project targets .NET 9 with Visual Studio 2022 17.14 or the .NET 9 SDK. The .NET 10 SDK and Visual Studio 2026 build the .NET 10 target used for deployment.

```powershell
# One-time setup if pnpm is missing.
npm install --global pnpm@11.25.0

# Install the locked packages and compile Angular into ASP.NET Core's static folder.
Push-Location PrajwalPortfolio/ClientApp
pnpm install --frozen-lockfile
pnpm build
Pop-Location

# Start the ASP.NET Core server on a predictable local port.
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Hosting__HttpsRedirect = 'false'
dotnet run --project PrajwalPortfolio --no-launch-profile --urls http://127.0.0.1:5080
```

Open [http://127.0.0.1:5080](http://127.0.0.1:5080). The last two environment variables apply to this PowerShell session and allow local HTTP. Existing production HTTPS behavior is configured separately.

## Edit Angular with live reload

Keep the ASP.NET Core server running on port 5080. In a second terminal, run:

```powershell
Set-Location PrajwalPortfolio/ClientApp
pnpm start
```

Open [http://127.0.0.1:4200/portfolio/](http://127.0.0.1:4200/portfolio/). The Angular dev proxy forwards profile API, résumé, and engineering case-study requests to ASP.NET Core.

## Follow the code

| File | What it does |
| --- | --- |
| `PrajwalPortfolio/ClientApp/src/main.ts` | Starts Angular, requests the profile, and stores the UI state in signals. |
| `PrajwalPortfolio/ClientApp/src/portfolio.html` | Renders sections, navigation, and expandable project and skill details. |
| `PrajwalPortfolio/ClientApp/src/styles.css` | Controls the dark cyan theme, portrait crop, and responsive grids. |
| `PrajwalPortfolio/ClientApp/public/prajwal-professional-portrait.png` | The portrait used on the homepage. |
| `PrajwalPortfolio/Controllers/PortfolioApiController.cs` | Returns the public profile as JSON at `/api/portfolio`. |
| `PrajwalPortfolio/Controllers/HomeController.cs` | Serves the compiled Angular homepage at `/`. |
| `PrajwalPortfolio/App_Data/portfolio.json` | Content source for the website and generated résumé. |

Use [the local editor](http://127.0.0.1:5080/Resume/Edit) in Development, or edit the profile JSON. `/Resume/Pdf` generates the résumé from that same profile. The project card graphics are illustrations.

In **Edit résumé**, paste a job description and select **Download tailored PDF**. The generator uses the current form values, matches terms against your existing skills and project technologies, and prioritizes relevant content. It keeps your job history in its original order. Use **Save all changes** to update the portfolio independently. The job description is used only for the current request.

## Publish and verify

Build Angular first using the commands above, then run these commands from the repository root.

```powershell
# Create the deployable ASP.NET Core output, including the compiled Angular files.
dotnet publish PrajwalPortfolio/PrajwalPortfolio.csproj -c Release -o tmp/publish

# Check the published site, API, static assets and résumé over HTTP.
python tools/smoke_test.py tmp/publish

# Optionally build the deployment image. Docker compiles Angular as part of this build.
docker build -t portfolio -f PrajwalPortfolio/Dockerfile PrajwalPortfolio
```

Set `ASPNETCORE_ENVIRONMENT=Production`, `Portfolio__PublicUrl`, and `AllowedHosts` for the deployed app. Set `Hosting__HttpsRedirect=false` if your hosting edge already enforces HTTPS. The container listens on port 8080. The existing `docs/` directory is a separate legacy static export.
