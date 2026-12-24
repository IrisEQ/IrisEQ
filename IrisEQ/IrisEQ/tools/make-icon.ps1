# IrisEQ Icon 4 mic.png -> IrisEQ Icon 4 mic.ico (256px, PNG-compressed)
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot
$src = [Drawing.Image]::FromFile("$root\IrisEQ Icon 4 mic.png")
$bmp = New-Object Drawing.Bitmap $src, 256, 256
$ms = New-Object IO.MemoryStream
$bmp.Save($ms, [Drawing.Imaging.ImageFormat]::Png)
$png = $ms.ToArray()
$w = New-Object IO.BinaryWriter ([IO.File]::Create("$root\IrisEQ Icon 4 mic.ico"))
$w.Write([byte[]](0,0,1,0,1,0, 0,0,0,0,1,0,32,0))
$w.Write([int]$png.Length); $w.Write([int]22); $w.Write($png)
$w.Close(); $src.Dispose(); $bmp.Dispose()
