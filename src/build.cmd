@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" exit /b 1
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:PawParade3D.ico /out:PawParadise.exe Animals.cs AssemblyInfo.cs Flat.cs Studio.cs Desktop.cs Team.cs Main.cs Win.cs Ink.cs Panel.cs Cursor.cs Bonds.cs Album.cs Updates.cs
exit /b %errorlevel%
