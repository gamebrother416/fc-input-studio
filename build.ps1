$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$sourceFiles = (Get-ChildItem -LiteralPath $PSScriptRoot -Filter *.cs).FullName
$outputFile = Join-Path $PSScriptRoot 'FCInputOverlay.exe'
$iconFile = Join-Path $PSScriptRoot 'app.ico'
$logoFile = Join-Path $PSScriptRoot 'logo.jpg'
& $compiler /nologo /target:winexe /platform:x64 "/out:$outputFile" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/win32icon:$iconFile" "/resource:$logoFile,FCInput.Logo.jpg" $sourceFiles
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }


