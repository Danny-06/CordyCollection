# Usage: keep_main_shape.ps1 <png> [<png> ...]
# Clears every pixel that is not connected to the largest opaque shape (alpha > 8). Sprites cut from the
# games' atlases sometimes carry fragments of their neighbours (dark bits above the orange button).
param([Parameter(ValueFromRemainingArguments = $true)][string[]]$files)
Add-Type -AssemblyName System.Drawing
$code = @"
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Imaging; using System.Runtime.InteropServices;
public static class KeepMain {
  public static string Run(string path) {
    Bitmap src = new Bitmap(path);
    Bitmap b = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
    using (Graphics g = Graphics.FromImage(b)) { g.DrawImage(src, 0, 0, src.Width, src.Height); }
    src.Dispose();
    int w = b.Width, h = b.Height;
    BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
    byte[] px = new byte[d.Stride * h];
    Marshal.Copy(d.Scan0, px, 0, px.Length);
    int[] label = new int[w * h];
    int best = 0, bestSize = 0, next = 0;
    var stack = new Stack<int>();
    for (int i = 0; i < w * h; i++) {
      if (label[i] != 0 || px[(i / w) * d.Stride + (i % w) * 4 + 3] <= 8) continue;
      next++; int size = 0; label[i] = next; stack.Push(i);
      while (stack.Count > 0) {
        int p = stack.Pop(); size++;
        int x = p % w, y = p / w;
        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) {
          int nx = x + dx, ny = y + dy;
          if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
          int q = ny * w + nx;
          if (label[q] == 0 && px[ny * d.Stride + nx * 4 + 3] > 8) { label[q] = next; stack.Push(q); }
        }
      }
      if (size > bestSize) { bestSize = size; best = next; }
    }
    int cleared = 0;
    for (int i = 0; i < w * h; i++) {
      int o = (i / w) * d.Stride + (i % w) * 4;
      if (label[i] != best && px[o + 3] != 0) { px[o] = px[o + 1] = px[o + 2] = px[o + 3] = 0; cleared++; }
    }
    Marshal.Copy(px, 0, d.Scan0, px.Length);
    b.UnlockBits(d);
    b.Save(path + ".tmp.png", ImageFormat.Png); b.Dispose();
    System.IO.File.Copy(path + ".tmp.png", path, true); System.IO.File.Delete(path + ".tmp.png");
    return path + ": " + next + " shapes, kept " + bestSize + " px, cleared " + cleared + " px";
  }
}
"@
Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing
foreach ($f in $files) { [KeepMain]::Run($f) }
