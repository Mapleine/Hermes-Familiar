# Run from the new portable folder. Rollback uses the copy in the timestamped backup.
[CmdletBinding(DefaultParameterSetName='Install')]
param(
    [Parameter(Mandatory,ParameterSetName='Install')][string]$InstallDir,
    [Parameter(ParameterSetName='Install')][string]$PluginDir,
    [Parameter(Mandatory,ParameterSetName='Restore')][switch]$Rollback
)
$ErrorActionPreference='Stop'
function Get-FamiliarDigest([string]$Path) {
    if (!(Test-Path -LiteralPath $Path)) { return '-' }
    $entry=Get-Item -LiteralPath $Path
    if (!$entry.PSIsContainer) { return (Get-FileHash -LiteralPath $Path).Hash }
    $values=foreach($file in Get-ChildItem -LiteralPath $Path -File -Recurse -Force | Sort-Object FullName) {
        $file.FullName.Substring($entry.FullName.Length) + ' ' + (Get-FileHash -LiteralPath $file.FullName).Hash
    }
    return ($values -join "|")
}
function Assert-FamiliarClosed {
    if (Get-Process -Name MoonleafLetter -ErrorAction SilentlyContinue) { throw 'Finish open letters before updating.' }
    if (Get-Process -Name Hermes-chan -ErrorAction SilentlyContinue | Where-Object Path -eq $app) {
        throw 'Close the library using its menu before continuing.'
    }
}
function Move-FamiliarEntry($From,$To) {
    if (Test-Path -LiteralPath $From -PathType Container) { [IO.Directory]::Move($From,$To) }
    else { [IO.File]::Move($From,$To) }
}
if ($Rollback) {
    $backup=$PSScriptRoot
    $record=Import-Clixml -LiteralPath (Join-Path $backup 'inventory.xml')
    $InstallDir=$record.Library
    $PluginDir=$record.Plugin
} else {
    $InstallDir=(Get-Item -LiteralPath $InstallDir).FullName
    if (!$PSBoundParameters.ContainsKey('PluginDir')) {
        # Match the companion's profile selection. Portable-only users don't
        # need a Hermes installation, and an explicit typo must never be ignored.
        $profileRoot=if (![string]::IsNullOrWhiteSpace($env:HERMES_HOME)) { $env:HERMES_HOME }
            elseif (Test-Path -LiteralPath "$env:LOCALAPPDATA\hermes") { "$env:LOCALAPPDATA\hermes" }
            else { "$env:USERPROFILE\.hermes" }
        $candidate=Join-Path $profileRoot 'plugins\moonleaf-cues'
        if (Test-Path -LiteralPath $candidate) { $PluginDir=$candidate }
    } elseif ([string]::IsNullOrWhiteSpace($PluginDir)) { throw 'Supply the installed plugin directory.' }
    if ($PluginDir) {
        $PluginDir=(Get-Item -LiteralPath $PluginDir).FullName
        if (!(Test-Path -LiteralPath "$PluginDir\plugin.yaml" -PathType Leaf) -or
            !(Select-String -LiteralPath "$PluginDir\plugin.yaml" -Pattern '^name:\s*moonleaf-cues\s*$' -Quiet)) {
            throw 'The selected folder does not contain the Moonleaf plugin.'
        }
    }
    if ($InstallDir -eq $PSScriptRoot) { throw 'Extract the new package separately.' }
    $backup=Join-Path $InstallDir ('Familiar-backup-'+(Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
}
if ($PluginDir -and (Split-Path -Leaf $PluginDir) -ne 'moonleaf-cues') { throw 'Select the installed moonleaf-cues folder.' }
$app=Join-Path $InstallDir 'Hermes-chan.exe'
$optional='optional\moonleaf-cues'
$entries=[ordered]@{'Hermes-chan.exe'=$app; 'Radio'=(Join-Path $InstallDir 'Radio'); 'Weather'=(Join-Path $InstallDir 'Weather')}
foreach ($name in @('MoonleafLetter.exe','__init__.py','plugin.yaml')) {
    $entries["$optional\$name"]=Join-Path $InstallDir "$optional\$name"
    if ($PluginDir) {
        $entries["plugin\$name"]=Join-Path $PluginDir $name
        if ($entries["plugin\$name"] -eq $entries["$optional\$name"]) { throw 'Select the profile plugin, not the portable copy.' }
    }
}
foreach ($name in @('LICENSE','ASSET-LICENSE.md','README.md','RELEASE-NOTES.md','VERIFICATION.md','VERSION','docs\Windows.md','docs\Release.md','Update-Familiar.ps1','Familiar-pair.sha256','previews\question.png','previews\moonleaf.gif','previews\first-library.gif','previews\palettes.png','previews\transfers.gif')) { $entries[$name]=Join-Path $InstallDir $name }
Assert-FamiliarClosed
if (!$Rollback) {
    if (!(Test-Path -LiteralPath $app -PathType Leaf)) { throw 'Expected an existing Familiar installation.' }
    $newApp=Get-Item -LiteralPath "$PSScriptRoot\Hermes-chan.exe"
    $helper=Get-Item -LiteralPath "$PSScriptRoot\$optional\MoonleafLetter.exe"
    $version=$newApp.VersionInfo.ProductVersion
    $pair=@(Get-Content -LiteralPath "$PSScriptRoot\Familiar-pair.sha256")
    if (!$version -or $helper.VersionInfo.ProductVersion -ne $version -or
        $newApp.VersionInfo.FileDescription -ne 'Hermes Familiar' -or
        $helper.VersionInfo.FileDescription -ne 'Hermes Familiar letter helper' -or
        $pair.Count -ne 2 -or (Get-FamiliarDigest $newApp.FullName) -ne $pair[0] -or
        (Get-FamiliarDigest $helper.FullName) -ne $pair[1]) {
        throw 'The companion and letter helper do not match this build. Extract the complete package.'
    }
    $music=Get-ChildItem -LiteralPath "$PSScriptRoot\Radio" -Recurse -File -Filter *.mid | Get-FileHash
    if (@($music).Count -ne 20 -or @(Get-ChildItem -LiteralPath "$PSScriptRoot\Weather" -Filter *.wav).Count -ne 6) {
        throw 'Incomplete radio or weather package.'
    }
    # Only exact retired originals can move to the verified rollback backup.
    $retired=@{
        '01 - Apricot Post.mid'='a60e49687356e6986d19cf5f184f4335b85827570121aed0b2f0a9b09446efd7'
        'Skybound\01 - Windmill Passport.mid'='c91166c584a8e9d511a567a48d5414fea8da39b9b3da01bb196c915f413f0c0a'
        'Skybound\04 - The Clockwork Orchard.mid'='80152838cf6f22242fb75f1913821c1e02861daf3b027ce305e40733ae9a1e63'
        'HIATUS.7z'='596c7020f8945e5b9fa5b0f3c5d04f3385d425a877db082726249b6046c67f5a'
    }
    $radioRoot=Get-Item -LiteralPath "$InstallDir\Radio"
    foreach($track in Get-ChildItem -LiteralPath $radioRoot.FullName -Recurse -Force -File | Get-FileHash) {
        $relative=$track.Path.Substring($radioRoot.FullName.Length+1)
        if ($retired[$relative] -eq $track.Hash) { continue }
        if ($track.Hash -notin $music.Hash) { throw "Track or archive absent from new selection. Keep it separately before upgrading. $($track.Path)" }
    }
    New-Item -ItemType Directory -Path $backup | Out-Null
    Copy-Item -LiteralPath $PSCommandPath -Destination $backup
    # Use the same PowerShell host as the successful installation.
    $engine=if ($PSVersionTable.PSEdition -eq 'Core') { Join-Path $PSHOME 'pwsh.exe' } else { Join-Path $PSHOME 'powershell.exe' }
    '@echo off', ('"'+$engine+'" -NoProfile -File "%~dp0Update-Familiar.ps1" -Rollback'), 'pause' |
        Set-Content -LiteralPath "$backup\Restore.cmd" -Encoding Ascii
    $record=@{Library=$InstallDir;Plugin=$PluginDir;Before=@{};After=@{}}
    foreach ($key in $entries.Keys) {
        $target=$entries[$key]
        $record.Before[$key]=Get-FamiliarDigest $target
        if ($record.Before[$key] -ne '-') {
            $saved=Join-Path $backup "before\$key"
            [void][IO.Directory]::CreateDirectory((Split-Path -Parent $saved))
            Copy-Item -LiteralPath $target -Destination $saved -Recurse -Force
            if ((Get-FamiliarDigest $saved) -ne $record.Before[$key]) { throw "Backup failed for $key" }
        }
        $source=Join-Path $PSScriptRoot ($key -replace '^plugin\\','optional\moonleaf-cues\')
        $record.After[$key]=Get-FamiliarDigest $source
        if ($record.After[$key] -eq '-') { throw "Missing $source" }
    }
    if ($record.After['Hermes-chan.exe'] -ne $pair[0] -or $record.After["$optional\MoonleafLetter.exe"] -ne $pair[1] -or
        ($PluginDir -and $record.After['plugin\MoonleafLetter.exe'] -ne $pair[1])) {
        throw 'The companion or helper changed while preparing the update.'
    }
    $record | Export-Clixml -LiteralPath "$backup\inventory.xml" -Depth 6
    Write-Output "Verified rollback backup $backup"
}
# Stage next to each target for same-volume renames. Keep displaced files until success.
$tag=[guid]::NewGuid().ToString('N')
$stages=@()
try {
    foreach ($key in $entries.Keys) {
        $target=$entries[$key]
        $from=$record.Before[$key]
        $to=$record.After[$key]
        $source=Join-Path $PSScriptRoot ($key -replace '^plugin\\','optional\moonleaf-cues\')
        if ($Rollback) {
            $source=Join-Path $backup "before\$key"
            $from=$record.After[$key]
            $to=$record.Before[$key]
        }
        if ((Get-FamiliarDigest $target) -ne $from) { throw "Changed since backup. Keep your changes before continuing. $target" }
        if ($from -eq $to) { continue }
        $item=@{Target=$target;Old="$target.$tag.old";New="$target.$tag.new";From=$from;To=$to;Placed=$false;Moved=$false}
        $stages+=$item
        if ($to -ne '-') {
            [void][IO.Directory]::CreateDirectory((Split-Path -Parent $target))
            Copy-Item -LiteralPath $source -Destination $item.New -Recurse -Force
            if ((Get-FamiliarDigest $item.New) -ne $to) { throw "Staging failed for $key" }
        }
    }
    foreach ($item in $stages) {
        Assert-FamiliarClosed
        if ((Get-FamiliarDigest $item.Target) -ne $item.From) { throw 'Target changed during upgrade.' }
        if ($item.From -ne '-') {
            if ($item.To -ne '-' -and [IO.File]::Exists($item.Target)) {
                [IO.File]::Replace($item.New,$item.Target,$item.Old)
                $item.Moved=$item.Placed=$true
            } else {
                Move-FamiliarEntry $item.Target $item.Old
                $item.Moved=$true
            }
        }
        if ($item.To -ne '-' -and !$item.Placed) {
            Move-FamiliarEntry $item.New $item.Target
            $item.Placed=$true
        }
        if ((Get-FamiliarDigest $item.Target) -ne $item.To) { throw "Verification failed for $($item.Target)" }
    }
    foreach ($key in $entries.Keys) {
        $expected=if ($Rollback) { $record.Before[$key] } else { $record.After[$key] }
        if ((Get-FamiliarDigest $entries[$key]) -ne $expected) { throw "Final verification failed for $key" }
    }
} catch {
    [array]::Reverse($stages)
    foreach ($item in $stages) {
        if ($item.Placed) { Move-FamiliarEntry $item.Target $item.New }
        if ($item.Moved) { Move-FamiliarEntry $item.Old $item.Target }
    }
    throw
} finally {
    foreach ($item in $stages) {
        foreach ($path in @($item.New,$item.Old)) {
            if (!(Test-Path -LiteralPath $path)) { continue }
            $actual=(Get-Item -LiteralPath $path -Force).FullName
            if ($actual -ne $path -or !(($actual.StartsWith($InstallDir+'\') -or $actual.StartsWith($PluginDir+'\')) -and $actual.Contains(".$tag."))) { throw 'Unexpected staging path' }
            if ($path -eq $item.Old -and (Get-FamiliarDigest $item.Target) -ne $item.To) { continue }
            Remove-Item -LiteralPath $actual -Recurse -Force
        }
    }
}
if ($Rollback) { Write-Output 'Restored the previous installation.' }
elseif ($PluginDir) { Write-Output "Verified Familiar $version, portable helper and profile helper in $PluginDir" }
else { Write-Output "Verified portable Familiar $version and helper. No profile plugin was installed." }
