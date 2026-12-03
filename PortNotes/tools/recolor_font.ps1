# Usage: recolor_font.ps1 <decoded font png> <out png> [scale]
# Cordy 2's decoded font has a blue outline (R = 0) and a white-to-lavender fill (R close to B). Re-bakes it
# as a pure white fill with the dark navy outline the game's own labels use (outlineColor 0.043, 0.199, 0.3125),
# so text drawn with a white colour is white.
# scale (default 3): the atlas is also enlarged. Coverage (alpha) and fill amount are interpolated with
# Catmull-Rom, blurred slightly to round off the source's pixel steps, and their edges re-sharpened, so large text (the 150 px "CORDY" title) has smooth edges instead
# of magnified pixels. Glyph UVs in font.json are 0..1, so they stay valid.
param([string]$src, [string]$out, [int]$scale = 3)
Add-Type -AssemblyName System.Drawing
$code = @"
using System; using System.Drawing; using System.Drawing.Imaging; using System.Runtime.InteropServices;
public static class FontRecolor {
  static float Cr(float p0, float p1, float p2, float p3, float t) {
    return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t + (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t);
  }
  static float Sample(float[] f, int w, int h, float x, float y) {
    int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
    float tx = x - ix, ty = y - iy;
    float[] col = new float[4];
    for (int j = -1; j <= 2; j++) {
      int yy = Math.Max(0, Math.Min(h - 1, iy + j));
      float[] r = new float[4];
      for (int i = -1; i <= 2; i++) { int xx = Math.Max(0, Math.Min(w - 1, ix + i)); r[i + 1] = f[yy * w + xx]; }
      col[j + 1] = Cr(r[0], r[1], r[2], r[3], tx);
    }
    return Cr(col[0], col[1], col[2], col[3], ty);
  }
  static void Blur(float[] f, int w, int h, float sigma) {
    int r = (int)Math.Ceiling(sigma * 3f);
    float[] k = new float[2 * r + 1]; float sum = 0f;
    for (int i = -r; i <= r; i++) { k[i + r] = (float)Math.Exp(-i * i / (2f * sigma * sigma)); sum += k[i + r]; }
    for (int i = 0; i < k.Length; i++) k[i] /= sum;
    float[] tmp = new float[w * h];
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) {
      float v = 0f; for (int i = -r; i <= r; i++) { int xx = Math.Max(0, Math.Min(w - 1, x + i)); v += f[y * w + xx] * k[i + r]; }
      tmp[y * w + x] = v;
    }
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) {
      float v = 0f; for (int i = -r; i <= r; i++) { int yy = Math.Max(0, Math.Min(h - 1, y + i)); v += tmp[yy * w + x] * k[i + r]; }
      f[y * w + x] = v;
    }
  }
  static float Sharpen(float v, float k) { return Math.Max(0f, Math.Min(1f, (v - 0.5f) * k + 0.5f)); }
  public static void Run(string src, string dst, int scale) {
    Bitmap b = new Bitmap(src);
    int w = b.Width, h = b.Height;
    Bitmap s = new Bitmap(w, h, PixelFormat.Format32bppArgb);
    using (Graphics g = Graphics.FromImage(s)) { g.DrawImage(b, 0, 0, w, h); }
    b.Dispose();
    BitmapData sd = s.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
    byte[] sp = new byte[sd.Stride * h];
    Marshal.Copy(sd.Scan0, sp, 0, sp.Length);
    s.UnlockBits(sd); s.Dispose();
    float[] A = new float[w * h], T = new float[w * h];
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) {
      int o = y * sd.Stride + x * 4;
      float bl = sp[o], rd = sp[o + 2];
      float f = bl > 0 ? rd / bl : 0f;                      // 0 outline, ~0.6..1 fill
      float t = Math.Max(0f, Math.Min(1f, (f - 0.15f) / 0.45f));
      A[y * w + x] = sp[o + 3] / 255f;
      T[y * w + x] = t * t * (3f - 2f * t);
    }
    int W = w * scale, H = h * scale;
    if (scale > 1) {
      // upscale both fields, blur them a little (rounds the source's pixel steps), then re-sharpen the edges
      float[] UA = new float[W * H], UT = new float[W * H];
      for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
        float sx = (x + 0.5f) / scale - 0.5f, sy = (y + 0.5f) / scale - 0.5f;
        UA[y * W + x] = Sample(A, w, h, sx, sy);
        UT[y * W + x] = Sample(T, w, h, sx, sy);
      }
      float sigma = scale * 1.0f;
      Blur(UA, W, H, sigma); Blur(UT, W, H, sigma);
      A = UA; T = UT;
    }
    float k = scale > 1 ? scale * 1.5f : 1f;
    Bitmap o2 = new Bitmap(W, H, PixelFormat.Format32bppArgb);
    BitmapData d = o2.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
    byte[] px = new byte[d.Stride * H];
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
      float a = scale > 1 ? Sharpen(A[y * W + x], k) : A[y * W + x];
      float t = scale > 1 ? Sharpen(T[y * W + x], k) : T[y * W + x];
      int o = y * d.Stride + x * 4;
      px[o] = (byte)(80 + (255 - 80) * t);                  // B
      px[o + 1] = (byte)(51 + (255 - 51) * t);              // G
      px[o + 2] = (byte)(11 + (255 - 11) * t);              // R
      px[o + 3] = (byte)Math.Round(a * 255f);
    }
    Marshal.Copy(px, 0, d.Scan0, px.Length);
    o2.UnlockBits(d);
    o2.Save(dst, ImageFormat.Png); o2.Dispose();
  }
}
"@
Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing
[FontRecolor]::Run($src, $out, $scale)
"font written: $out (x$scale)"
