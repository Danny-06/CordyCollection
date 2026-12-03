# usage: rgbb_decode.ps1 <in.png> <out.png>
# Turns one of the games' "RGBB" textures (colour and transparency packed the way the SilverTree RGBB
# shaders unpack them) into an ordinary RGBA PNG, doing what the shader's fragment program does.
param([string]$In, [string]$Out)
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
public static class RgbbDecoder
{
    public static void Decode(string inPath, string outPath)
    {
        using (Bitmap src = new Bitmap(inPath))
        using (Bitmap dst = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb))
        {
            Rectangle r = new Rectangle(0, 0, src.Width, src.Height);
            BitmapData sd = src.LockBits(r, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData dd = dst.LockBits(r, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            byte[] px = new byte[sd.Stride * src.Height];
            Marshal.Copy(sd.Scan0, px, 0, px.Length);
            for (int i = 0; i < px.Length; i += 4)
            {
                float b = px[i] / 255f, g = px[i + 1] / 255f, red = px[i + 2] / 255f;
                float key = g + g;
                float or = b, og = red, ob = key - 1f, oa = key;
                if (key < 1f) { or -= 0.125f * key; og -= 0.125f * key; ob = red; }
                // stored straight (not premultiplied): colour as drawn, alpha separate
                oa = Math.Max(0f, Math.Min(1f, oa));
                px[i] = (byte)(Math.Max(0f, Math.Min(1f, ob)) * 255f + 0.5f);
                px[i + 1] = (byte)(Math.Max(0f, Math.Min(1f, og)) * 255f + 0.5f);
                px[i + 2] = (byte)(Math.Max(0f, Math.Min(1f, or)) * 255f + 0.5f);
                px[i + 3] = (byte)(oa * 255f + 0.5f);
            }
            Marshal.Copy(px, 0, dd.Scan0, px.Length);
            src.UnlockBits(sd);
            dst.UnlockBits(dd);
            dst.Save(outPath, ImageFormat.Png);
        }
    }
}
"@
[RgbbDecoder]::Decode((Resolve-Path $In).Path, $Out)
