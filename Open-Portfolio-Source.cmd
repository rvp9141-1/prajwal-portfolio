@echo off
rem Open the runnable solution explicitly in Visual Studio 2022.
setlocal
set "IDE=%ProgramFiles%\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe"
if not exist "%IDE%" exit /b 1
start "" "%IDE%" "%~dp0PrajwalPortfolio.sln"
