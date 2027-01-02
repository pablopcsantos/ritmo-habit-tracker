param(
    [string]$MakeAppx,
    [string]$Identity='pablopcdsantos.Ritmo',
    [string]$Publisher='CN=A3E973B8-1411-4314-B754-F3DADD99C070',
    [string]$PublisherName='pablopcdsantos',
    [string]$DisplayName='Ritmo_',
    [string]$Version='1.2.0.0'
)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    if(!$MakeAppx) {
        $MakeAppx = Get-ChildItem -Path "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\makeappx.exe" |
            Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
    }
    if(!$MakeAppx) {throw 'Pass -MakeAppx with the full path to makeappx.exe'}
    & ./build.ps1
    $stage = Join-Path $PSScriptRoot ("bin\msix-"+[guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory "$stage\Assets" | Out-Null
    Copy-Item bin/Ritmo.exe $stage
    Copy-Item assets/Logo44.png,assets/Logo50.png,assets/Logo150.png "$stage\Assets"
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /target:winexe /optimize+ /win32icon:assets/Ritmo.ico "/out:$stage\RitmoStartup.exe" packaging\Startup.cs
    if($LASTEXITCODE){throw 'Failed to build startup launcher'}
    [xml]$xml=Get-Content packaging/AppxManifest.xml -Raw -Encoding UTF8
    $xml.Package.Identity.Name=$Identity
    $xml.Package.Identity.Publisher=$Publisher
    $xml.Package.Identity.Version=$Version
    $xml.Package.Properties.PublisherDisplayName=$PublisherName
    $xml.Package.Properties.DisplayName=$DisplayName
    $xml.Package.Applications.Application.VisualElements.DisplayName=$DisplayName
    $xml.Save("$stage\AppxManifest.xml")
    $pri=Join-Path (Split-Path (Resolve-Path $MakeAppx)) 'makepri.exe'
    & $pri createconfig /cf bin/priconfig.xml /dq pt-BR /o | Out-Null
    if($LASTEXITCODE){throw 'MakePri configuration failed'}
    [xml]$config=Get-Content bin/priconfig.xml -Raw
    $null=$config.resources.RemoveChild($config.resources.packaging)
    $config.Save("$PSScriptRoot\bin\priconfig.xml")
    & $pri new /pr "$PSScriptRoot\packaging\Strings" /in $Identity /cf bin/priconfig.xml /of "$stage\resources.pri" /o | Out-Null
    if($LASTEXITCODE){throw 'MakePri failed'}
    & $MakeAppx pack /d $stage /p bin/Ritmo-x64.msix /o
    if($LASTEXITCODE){throw 'MSIX build failed'}
} finally {Pop-Location}
