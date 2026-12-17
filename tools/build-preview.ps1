$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    New-Item -ItemType Directory -Force -Path 'tmp','output\preview' | Out-Null
    & $compiler /nologo /codepage:65001 /optimize+ /out:tmp\Check.exe tools\Check.cs 'Assets\Scripts\Core\*.cs'
    if ($LASTEXITCODE) { throw 'Test compilation failed' }
    & .\tmp\Check.exe
    if ($LASTEXITCODE) { throw 'Core tests failed' }
    & $compiler /nologo /codepage:65001 /target:winexe /optimize+ /out:output\preview\GYH-Ferry.exe tools\Preview.cs 'Assets\Scripts\Core\*.cs'
    if ($LASTEXITCODE) { throw 'Preview build failed' }
} finally {
    Pop-Location
}
