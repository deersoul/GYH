$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    New-Item -ItemType Directory -Force -Path tmp | Out-Null
    & $compiler /nologo /codepage:65001 /optimize+ /out:tmp\CheckLayers.exe tools\CheckLayers.cs 'Assets\Scripts\Core\*.cs'
    if ($LASTEXITCODE) { throw 'Layer test compilation failed' }
    $failed = @()
    foreach ($hz in 20,30,48,60,90,120,144) {
        & .\tmp\CheckLayers.exe $hz
        if ($LASTEXITCODE) { $failed += $hz }
    }
    if ($failed.Count) { throw "Cloth test failed at $failed Hz" }
} finally {
    Pop-Location
}
