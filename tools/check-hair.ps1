$ErrorActionPreference='Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    New-Item -ItemType Directory -Force -Path tmp | Out-Null
    $compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    & $compiler /nologo /optimize+ /define:HAIR /out:tmp\HairCheck.exe tools\CheckLayers.cs tools\CheckHair.cs 'Assets\Scripts\Core\*.cs'
    if ($LASTEXITCODE) {throw 'Hair test compilation failed'}
    foreach ($hz in 20,30,48,60,90,120,144) {
        & .\tmp\HairCheck.exe $hz
        if ($LASTEXITCODE) { throw "Hair contact test failed at $hz Hz" }
    }
} finally {
    Pop-Location
}
