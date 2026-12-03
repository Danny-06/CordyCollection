# usage: crop_art.ps1 <out folder> <in.png> <x> <y> <w> <h> <out name> [trim] [maxwidth]
# Cuts a rectangle out of an image; with "trim", shrinks it to the pixels that are not transparent;
# with maxwidth, scales it down to at most that width.
param([string]$OutDir, [string]$In, [int]$X, [int]$Y, [int]$W, [int]$H, [string]$Name, [string]$Trim = "", [int]$MaxWidth = 0)
Add-Type -AssemblyName System.Drawing
$src = New-Object System.Drawing.Bitmap $In
if ($Trim -eq "trim") {
  $x0 = $X + $W; $y0 = $Y + $H; $x1 = $X - 1; $y1 = $Y - 1
  for ($j = $Y; $j -lt $Y + $H; $j++) { for ($i = $X; $i -lt $X + $W; $i++) {
    if ($src.GetPixel($i, $j).A -gt 8) { if ($i -lt $x0) {$x0=$i}; if ($i -gt $x1) {$x1=$i}; if ($j -lt $y0) {$y0=$j}; if ($j -gt $y1) {$y1=$j} } } }
  $X = $x0; $Y = $y0; $W = $x1 - $x0 + 1; $H = $y1 - $y0 + 1
}
$ow = $W; $oh = $H
if ($MaxWidth -gt 0 -and $W -gt $MaxWidth) { $ow = $MaxWidth; $oh = [int][Math]::Round($H * $MaxWidth / $W) }
$dst = New-Object System.Drawing.Bitmap $ow, $oh, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($dst)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
$attr = New-Object System.Drawing.Imaging.ImageAttributes
$attr.SetWrapMode([System.Drawing.Drawing2D.WrapMode]::TileFlipXY)
$g.DrawImage($src, (New-Object System.Drawing.Rectangle 0, 0, $ow, $oh), $X, $Y, $W, $H, [System.Drawing.GraphicsUnit]::Pixel, $attr)
$dst.Save((Join-Path $OutDir $Name), [System.Drawing.Imaging.ImageFormat]::Png)
"$Name ${ow}x${oh} from $X,$Y ${W}x${H}"
