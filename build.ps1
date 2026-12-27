param(
    [switch]$Tests
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "C# compiler not found: $csc" }

$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Force -Path $dist | Out-Null

function Invoke-Csc([string[]]$Arguments) {
    & $csc @Arguments
    if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE" }
}

$common = @('/nologo', '/optimize+', '/platform:x64', '/codepage:65001', '/debug-')

Write-Host 'Building WinStageManager.exe ...'
Invoke-Csc ($common + @(
    '/target:winexe',
    "/out:$(Join-Path $dist 'WinStageManager.exe')",
    "/win32icon:$(Join-Path $root 'assets\app.ico')",
    "/win32manifest:$(Join-Path $root 'app.manifest')",
    "/resource:$(Join-Path $root 'assets\tray-16.png'),WinStageManager.tray16.png",
    "/resource:$(Join-Path $root 'assets\app-32.png'),WinStageManager.app32.png",
    '/r:System.dll',
    '/r:System.Core.dll',
    '/r:System.Drawing.dll',
    '/r:System.Windows.Forms.dll',
    (Join-Path $root 'WinStageManager.cs')
))

if ($Tests) {
    Write-Host 'Building tests\WinStageManagerTest.exe ...'
    Invoke-Csc ($common + @(
        '/target:winexe',
        "/out:$(Join-Path $root 'tests\WinStageManagerTest.exe')",
        "/win32icon:$(Join-Path $root 'assets\app.ico')",
        '/r:System.dll',
        '/r:System.Drawing.dll',
        '/r:System.Windows.Forms.dll',
        (Join-Path $root 'tests\WinStageManagerTest.cs')
    ))
    Write-Host 'Building tests\NewWindowRaceTest.exe ...'
    Invoke-Csc ($common + @(
        '/target:winexe',
        "/out:$(Join-Path $root 'tests\NewWindowRaceTest.exe')",
        '/r:System.dll',
        '/r:System.Drawing.dll',
        '/r:System.Windows.Forms.dll',
        (Join-Path $root 'tests\NewWindowRaceTest.cs')
    ))
}

Get-Item (Join-Path $dist 'WinStageManager.exe') | Select-Object FullName, Length, LastWriteTime
