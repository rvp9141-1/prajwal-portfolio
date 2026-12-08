> Updated full-application deployment instructions: see [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md). The notes below are older reference material; the new guide takes precedence.

# Public Portfolio Hosting

`localhost`, `127.0.0.1`, `10.x.x.x`, and `192.168.x.x` are local links. They cannot work like GitHub or LinkedIn because they depend on your PC and local network.

To get a public link that works from any phone, laptop, or network, deploy the project to hosting.

## Best Options

Use one of these:

- Azure App Service for ASP.NET Core hosting.
- Render, Railway, or Fly.io using the included `Dockerfile`.
- A VPS with Docker.

After deployment you will get a public URL, for example:

```text
https://prajwal-portfolio.onrender.com
https://prajwal-portfolio.azurewebsites.net
https://www.prajwals.dev
```

## Important

- A public URL works even when your laptop IP changes.
- For 24/7 availability, the app must run on a cloud server, not your PC.
- If the hosting plan sleeps on free tier, the first load may be slow.
- A custom domain needs DNS setup after deployment.

## Docker Deployment

The project now includes:

```text
PrajwalPortfolio/Dockerfile
PrajwalPortfolio/.dockerignore
```

Most Docker-based hosts can deploy directly from a GitHub repository using this Dockerfile.

## Local Publish Check

From the project folder:

```powershell
dotnet restore
dotnet publish -c Release
```

## Resume Link

After deployment, download the resume from:

```text
https://your-public-site/Resume/Pdf
```

The PDF will automatically print the deployed portfolio URL because it uses the current request host.
