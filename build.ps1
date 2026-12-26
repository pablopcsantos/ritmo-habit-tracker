param([switch]$Test)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    $fx="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
    if (!(Test-Path assets/Ritmo.ico)) { & ./assets/Generate.ps1; Set-Location $PSScriptRoot }
    New-Item -ItemType Directory -Path bin -Force | Out-Null
    $options=@('/nologo','/codepage:65001','/platform:x64','/optimize+','/win32icon:assets/Ritmo.ico','/win32manifest:src/Ritmo.manifest',
        "/lib:$fx\WPF",'/r:PresentationFramework.dll,WindowsBase.dll,PresentationCore.dll,System.Xaml.dll,System.Web.Extensions.dll,System.Windows.Forms.dll,System.Drawing.dll,Microsoft.CSharp.dll',
        '/resource:src/Theme.xaml,Theme.xaml')
    & "$fx\csc.exe" @options /target:winexe /out:bin/Ritmo.exe src\*.cs
    if($LASTEXITCODE) {throw 'Ritmo build failed'}
    if($Test){
        & "$fx\csc.exe" @options /target:exe /out:bin/Tests.exe /main:Ritmo.DesktopTests src\*.cs tests\*.cs
        if($LASTEXITCODE){throw 'Test build failed'}
        & .\bin\Tests.exe
        if($LASTEXITCODE){throw 'Tests failed'}
    }
} finally {Pop-Location}
