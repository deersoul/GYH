# Package only the redistributable Unity player, excluding captures and build logs.
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $target = New-Item -ItemType Directory -Path output\unity -Force
    $zip = Join-Path $target.FullName 'GYH-Fringe-Windows-x64.zip'
    $player = (Resolve-Path Builds\Windows).Path
    $items = @('GYH.exe','GYH_Data','UnityPlayer.dll','MonoBleedingEdge','D3D12','UnityCrashHandler64.exe')
    foreach($name in $items) {
        if(!(Test-Path -LiteralPath (Join-Path $player $name))) { throw "Missing $name" }
    }
    $staging = New-Item -ItemType Directory -Path (Join-Path 'tmp' ([Guid]::NewGuid().ToString('N')))
    $guide = Get-Content -Path docs\Windows-Preview.txt -Raw -Encoding utf8
    [IO.File]::WriteAllText((Join-Path $staging.FullName 'README.txt'), $guide, [Text.UTF8Encoding]::new($true))
    $archive = Join-Path $staging.FullName 'preview.zip'
    tar.exe -a -cf $archive -C $player @items -C $staging.FullName README.txt
    if($LASTEXITCODE) { throw 'ZIP creation failed' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $check = [IO.Compression.ZipFile]::OpenRead($archive)
    try {
        foreach($entry in $check.Entries) {
            if(!$entry.Name) {continue}
            if($entry.FullName -eq 'README.txt') {$path=Join-Path $staging.FullName $entry.Name}
            else {$path=Join-Path $player $entry.FullName}
            $stream=$entry.Open()
            try {
                if((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash -LiteralPath $path).Hash) {
                    throw "Archive mismatch $path"
                }
            } finally {$stream.Dispose()}
        }
        foreach($name in 'README.txt','GYH.exe','UnityPlayer.dll','GYH_Data/Managed/Assembly-CSharp.dll','GYH_Data/resources.assets','MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll') {
            if(!$check.GetEntry($name)) {throw "Missing player component $name"}
        }
        "Verified $($check.Entries.Count) entries"
    } finally {$check.Dispose()}
    Copy-Item -LiteralPath $archive -Destination $zip -Force
    Get-Item $zip | Select-Object FullName,Length
} finally {
    Pop-Location
}
