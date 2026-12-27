@echo off
cd /d "%~dp0"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /nowarn:0649 /r:System.Web.Extensions.dll /out:SmoothBattery.exe SmoothBattery.cs
