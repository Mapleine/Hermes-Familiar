# Windows PowerShell 5.1 or PowerShell 7. No restore or network access.
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
& $compiler /nologo /target:winexe /optimize+ /platform:anycpu /define:LETTER_HELPER /win32icon:src\Moonleaf.ico /out:optional\moonleaf-cues\MoonleafLetter.exe src\*.cs
if ($LASTEXITCODE -ne 0) { throw 'Letter helper build failed.' }
& $compiler /nologo /target:winexe /optimize+ /platform:anycpu /win32icon:src\Moonleaf.ico /out:Hermes-chan.exe `
    /resource:optional\moonleaf-cues\MoonleafLetter.exe,MoonleafLetter.exe `
    /resource:optional\moonleaf-cues\__init__.py,__init__.py `
    /resource:optional\moonleaf-cues\plugin.yaml,plugin.yaml src\*.cs
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
# Pin the pair, including builds made twice with the same version number.
$paths = @('.\Hermes-chan.exe', '.\optional\moonleaf-cues\MoonleafLetter.exe')
$paths | ForEach-Object { (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash } |
    Set-Content -LiteralPath .\Familiar-pair.sha256 -Encoding Ascii
Get-Item -LiteralPath .\Hermes-chan.exe


} finally {
    Pop-Location
}
