using System;
using System.Collections.Generic;
using UnityEngine;

public class TextureDecompressor : MonoBehaviour
{
	public Texture2D textureToReplace;

	public TextAsset rgb;

	public TextAsset alpha;

	private static Dictionary<Texture2D, bool> mReplaced;

	private void Awake()
	{
		if (mReplaced == null)
		{
			mReplaced = new Dictionary<Texture2D, bool>();
		}
		if (!mReplaced.ContainsKey(textureToReplace))
		{
			mReplaced[textureToReplace] = true;
			if (!Application.loadedLevelName.StartsWith("Bootstrap"))
			{
				Debug.LogWarning("Decompressed texture outside of Bootstrap: " + textureToReplace.name);
			}
			AssetLoadingHelper.LoadCompressedTexture(textureToReplace, rgb, alpha);
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}
}
