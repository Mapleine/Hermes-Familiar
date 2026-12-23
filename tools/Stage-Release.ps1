# Copy tracked sources to a fresh sibling directory. Never overwrite a running pair.
param([Parameter(Mandatory=$true)][string]$Destination, [switch]$Test)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$stage = (New-Item -Path $Destination -ItemType Directory -ErrorAction Stop).FullName
$files = git -C $root -c core.quotePath=false ls-files
if ($LASTEXITCODE -ne 0) { throw 'Could not list tracked files.' }
foreach ($file in $files) {
    $target = Join-Path $stage $file
    [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target))
    Copy-Item -LiteralPath (Join-Path $root $file) -Destination $target
}
& (Join-Path $stage 'Build.ps1')
if ($Test) { & (Join-Path $stage 'Test.ps1') }
