# Requires Windows and Python 3 for the mock plugin test. Pass -Log explicitly for read-only replay.
param([string]$Log)
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
& $compiler /nologo /target:exe /optimize+ /out:test.exe /main:Test test.cs src\*.cs
if ($LASTEXITCODE -ne 0) { throw 'Test build failed.' }
if ($Log) { & .\test.exe $Log } else { & .\test.exe }
if ($LASTEXITCODE -ne 0) { throw 'Tests failed.' }


} finally {
    Pop-Location
}

