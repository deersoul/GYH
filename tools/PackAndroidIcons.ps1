# Pack existing artwork into Android launcher canvases. Keep the adaptive
# foreground inside the 66 dp safe circle of a 108 dp viewport at xxxhdpi.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$assets = Join-Path $PSScriptRoot '../Assets'
$lamp = [Drawing.Image]::FromFile("$assets/Resources/GyhEmblem.png")
$river = [Drawing.Image]::FromFile("$assets/Resources/GyhMoonbank.png")
try {
    foreach ($size in 432,192) {
        $canvas = [Drawing.Bitmap]::new($size,$size)
        $graphics = [Drawing.Graphics]::FromImage($canvas)
        try {
            $graphics.InterpolationMode = 'HighQualityBicubic'
            $graphics.PixelOffsetMode = 'Half'
            if ($size -eq 432) {
                $name = 'Adaptive'
                $graphics.DrawImage($lamp,66,66,300,300)
            } else {
                $name = 'Legacy'
                $graphics.DrawImage($river,0,0,$size,$size)
                $graphics.DrawImage($lamp,0,0,$size,$size)
            }
            $canvas.Save("$assets/GYH-$name.png",[Drawing.Imaging.ImageFormat]::Png)
        } finally { $graphics.Dispose(); $canvas.Dispose() }
    }
} finally { $lamp.Dispose(); $river.Dispose() }
