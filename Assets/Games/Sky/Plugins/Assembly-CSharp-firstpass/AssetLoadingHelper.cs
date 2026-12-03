using System;
using UnityEngine;

public class AssetLoadingHelper
{
	private static Texture2D sScratchRGBTexture;

	private static Texture2D scratchRGBTexture
	{
		get
		{
			if (sScratchRGBTexture == null)
			{
				sScratchRGBTexture = new Texture2D(4, 4, TextureFormat.RGB24, false);
			}
			return sScratchRGBTexture;
		}
	}

	public static void LoadCompressedTexture(Texture2D textureToReplace, TextAsset textRGB, TextAsset textAlpha)
	{
		if (textAlpha == null)
		{
			LoadCompressedTexture(textureToReplace, textRGB);
			return;
		}
		Texture2D texture2D = scratchRGBTexture;
		textureToReplace.LoadImage(textRGB.bytes);
		texture2D.LoadImage(textAlpha.bytes);
		ReplaceWithCombinedTextures(textureToReplace, textureToReplace, texture2D);
	}

	public static void LoadCompressedTexture(Texture2D textureToReplace, TextAsset textRGB)
	{
		textureToReplace.LoadImage(textRGB.bytes);
	}

	private static void ReplaceWithCombinedTextures(Texture2D textureToReplace, Texture2D rgb, Texture2D alpha)
	{
		int width = rgb.width;
		int height = rgb.height;
		Color32[] pixels = rgb.GetPixels32();
		if (textureToReplace != rgb)
		{
			rgb.Reinitialize(4, 4, TextureFormat.RGB24, false);
		}
		else
		{
			textureToReplace.Reinitialize(width, height, TextureFormat.ARGB32, false);
		}
		Color32[] pixels2 = alpha.GetPixels32();
		alpha.Reinitialize(4, 4, TextureFormat.RGB24, false);
		int num = pixels.Length;
		for (int i = 0; i < num; i++)
		{
			pixels[i].a = pixels2[i].g;
		}
		GC.Collect();
		GC.WaitForPendingFinalizers();
		if (textureToReplace != rgb)
		{
			textureToReplace.Reinitialize(width, height, TextureFormat.ARGB32, false);
		}
		textureToReplace.SetPixels32(pixels);
		textureToReplace.Apply(false, false);
		GC.Collect();
		GC.WaitForPendingFinalizers();
	}
}
