# Windows PowerShell 5.1 or PowerShell 7. No restore or network access.
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
& $compiler /nologo /target:winexe /optimize+ /platform:anycpu /win32icon:src\Moonleaf.ico /out:Hermes-chan.exe src\*.cs
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
Copy-Item -LiteralPath .\Hermes-chan.exe -Destination .\optional\moonleaf-cues\MoonleafLetter.exe
Get-Item -LiteralPath .\Hermes-chan.exe


} finally {
    Pop-Location
}
