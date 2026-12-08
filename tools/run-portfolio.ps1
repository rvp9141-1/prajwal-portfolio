param([switch] $NoBrowser)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'PrajwalPortfolio'
$dotnet = Join-Path $root 'tmp\dotnet10\dotnet.exe'
if (!(Test-Path $dotnet)) {
    $dotnet = (Get-Command dotnet.exe).Source
    if (!(& $dotnet --list-sdks | Select-String '^10\.')) {
        throw 'The source launcher requires the .NET 10 SDK.'
    }
}
$env:DOTNET_ROOT = Split-Path $dotnet
$env:Path = "$env:DOTNET_ROOT;$env:Path"
$env:DOTNET_CLI_HOME = Join-Path $root '.dotnet_home'
$env:NUGET_PACKAGES = Join-Path $root '.nuget'

# A regular terminal can use the Node runtime bundled with Codex if Node is off PATH.
if (!(Get-Command node.exe -ErrorAction SilentlyContinue)) {
    $runtime = Get-AppxPackage 'OpenAI.CodexPrimaryRuntime*' | Sort-Object Version -Descending | Select-Object -First 1
    if ($runtime) {
        $bin = Join-Path $runtime.InstallLocation 'dependencies\node\bin'
        $env:Path = "$bin;$env:Path"
    }
}
Push-Location (Join-Path $project 'ClientApp')
try {
    if (!(Test-Path 'node_modules\@angular\cli\bin\ng.js')) {
        & pnpm.cmd install --frozen-lockfile
        if ($LASTEXITCODE) { throw 'Angular dependency installation failed.' }
    }
    Write-Host 'Building the Angular frontend from source...'
    & node.exe 'node_modules\@angular\cli\bin\ng.js' build
    if ($LASTEXITCODE) { throw 'Angular build failed.' }
} finally { Pop-Location }

# Let Windows select a free loopback port so another preview can keep running.
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Hosting__HttpsRedirect = 'false'
Push-Location $project
try {
    Write-Host 'Starting the portfolio. Press Ctrl+C in this window to stop it.'
    & $dotnet run --project 'PrajwalPortfolio.csproj' --no-launch-profile --urls 'http://127.0.0.1:0' |
        ForEach-Object {
            Write-Host $_
            if (!$NoBrowser -and $_ -match 'Now listening on: (http://127\.0\.0\.1:\d+)') {
                Start-Process $Matches[1]
            }
        }
    if ($LASTEXITCODE) { throw 'ASP.NET Core failed to run.' }
} finally { Pop-Location }
