# Only operate on fresh test copies. Supply an extracted older Windows release.
param([Parameter(Mandatory)][string]$Previous)
$ErrorActionPreference='Stop'
$oldHome=$env:HERMES_HOME
$root=Join-Path $PSScriptRoot ('tmp-upgrade-'+[guid]::NewGuid().ToString('N'))
$old=Get-Item -LiteralPath $Previous
if (!(Test-Path -LiteralPath "$old\Hermes-chan.exe")) { throw 'Expected an extracted Windows build.' }
[void][IO.Directory]::CreateDirectory($root)
function Get-TestInventory([string]$folder) {
    (Get-ChildItem -LiteralPath $folder -Recurse -File -Force |
        Where-Object { $_.FullName -notmatch '\\Familiar-backup-[^\\]+\\' } |
        Sort-Object FullName | ForEach-Object {
            $_.FullName.Substring($folder.Length)+' '+(Get-FileHash -LiteralPath $_.FullName).Hash
        }) -join '|'
}
try {
    $scenarios=@('portable')
    if (Test-Path -LiteralPath "$old\optional\moonleaf-cues\plugin.yaml") { $scenarios+='paired','missing' }
    foreach ($scenario in $scenarios) {
        $target=Join-Path $root $scenario
        $env:HERMES_HOME=Join-Path $root "$scenario-home"
        $profilePlugin=Join-Path $env:HERMES_HOME 'plugins\moonleaf-cues'
        Copy-Item -LiteralPath $old.FullName -Destination $target -Recurse
        [void][IO.Directory]::CreateDirectory("$env:HERMES_HOME\plugins")
        if ($scenario -eq 'paired') {
            Copy-Item -LiteralPath "$old\optional\moonleaf-cues" -Destination $profilePlugin -Recurse
        } elseif ($scenario -eq 'missing') {
            [void][IO.Directory]::CreateDirectory($profilePlugin)
            Copy-Item -LiteralPath "$old\optional\moonleaf-cues\plugin.yaml" -Destination $profilePlugin
        }
        Set-Content -LiteralPath "$env:HERMES_HOME\config.yaml" -Value 'test: preserve'
        $before=Get-TestInventory $target
        $profileBefore=Get-TestInventory $env:HERMES_HOME
        & "$PSScriptRoot\Update-Familiar.ps1" -InstallDir $target
        $expected=Get-Content -LiteralPath "$PSScriptRoot\Familiar-pair.sha256"
        if ((Get-FileHash -LiteralPath "$target\Hermes-chan.exe").Hash -ne $expected[0] -or
            (Get-FileHash -LiteralPath "$target\optional\moonleaf-cues\MoonleafLetter.exe").Hash -ne $expected[1]) { throw 'Portable pair mismatch' }
        if ($scenario -eq 'portable') {
            if (Test-Path -LiteralPath $profilePlugin) { throw 'Unrequested plugin installation' }
        } elseif ((Get-FileHash -LiteralPath "$profilePlugin\MoonleafLetter.exe").Hash -ne $expected[1]) { throw 'Stale profile helper' }
        $backup=Get-ChildItem -LiteralPath $target -Directory -Filter 'Familiar-backup-*'
        & "$($backup.FullName)\Update-Familiar.ps1" -Rollback
        if ((Get-TestInventory $target) -ne $before -or (Get-TestInventory $env:HERMES_HOME) -ne $profileBefore) {
            throw "Rollback mismatch in $scenario"
        }
        Write-Output "PASS $scenario upgrade and full hash rollback"
    }
} finally {
    $env:HERMES_HOME=$oldHome
    Write-Output "Test copies in $root"
}
