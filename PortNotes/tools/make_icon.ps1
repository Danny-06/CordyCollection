# Usage: make_icon.ps1 <face png> <out png> [size]
# Draws the collection launcher icon in the games' style: a rounded square with a thick bevelled frame
# (the three games use green, orange and blue; the collection uses gold) around the picture.
# Proportions measured on the games' 144 px icons: corner radius 38, frame 8, picture corner radius 30.
param([string]$face, [string]$out, [int]$size = 288)
Add-Type -AssemblyName System.Drawing
$k = $size / 144.0
function RoundRect([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
	$p = New-Object System.Drawing.Drawing2D.GraphicsPath
	$d = 2 * $r
	$p.AddArc($x, $y, $d, $d, 180, 90); $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
	$p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90); $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
	$p.CloseFigure(); return $p
}
$bmp = New-Object System.Drawing.Bitmap $size, $size, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'; $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'
$g.Clear([System.Drawing.Color]::Transparent)
$C = { param($r, $gg, $b, $a = 255) [System.Drawing.Color]::FromArgb($a, $r, $gg, $b) }
# outer frame: light gold at the top to deep amber at the bottom
$outer = RoundRect 0.5 0.5 ($size - 1) ($size - 1) (38 * $k)
$rect = New-Object System.Drawing.RectangleF 0, 0, $size, $size
$grad = New-Object System.Drawing.Drawing2D.LinearGradientBrush $rect, (& $C 255 222 110), (& $C 222 140 24), 90
$g.FillPath($grad, $outer)
# soft highlight on the outer rim
$pen = New-Object System.Drawing.Pen (& $C 255 246 200 150), (1.6 * $k)
$rim = RoundRect (1.5 * $k) (1.5 * $k) ($size - 3 * $k) ($size - 3 * $k) (37 * $k)
$g.DrawPath($pen, $rim)
# groove: darker band just outside the picture
$f = 8 * $k
$groove = RoundRect ($f - 2 * $k) ($f - 2 * $k) ($size - 2 * $f + 4 * $k) ($size - 2 * $f + 4 * $k) (32 * $k)
$gb = New-Object System.Drawing.Drawing2D.LinearGradientBrush $rect, (& $C 176 104 14), (& $C 128 66 8), 90
$g.FillPath($gb, $groove)
# the picture, cropped to fill
$pic = RoundRect $f $f ($size - 2 * $f) ($size - 2 * $f) (30 * $k)
$src = New-Object System.Drawing.Bitmap $face
$g.SetClip($pic)
$g.DrawImage($src, (New-Object System.Drawing.RectangleF $f, $f, ($size - 2 * $f), ($size - 2 * $f)))
# inner shadow along the picture's top edge, as in the games' icons
$g.ResetClip(); $g.SetClip($pic)
$sh = New-Object System.Drawing.Pen (& $C 70 36 0 110), (3 * $k)
$g.DrawPath($sh, $pic)
$g.ResetClip()
$g.Dispose(); $src.Dispose()
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
"icon written: $out ($size px)"
