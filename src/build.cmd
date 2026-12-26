@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:atlas.ico /win32manifest:app.manifest /resource:wan_template.py,wan_template.py /r:System.Windows.Forms.dll,System.Drawing.dll,System.Web.Extensions.dll,System.Core.dll,System.Security.dll,System.IO.Compression.dll,System.IO.Compression.FileSystem.dll "/out:..\KNM Atlas.exe" Atlas.cs
if errorlevel 1 pause
