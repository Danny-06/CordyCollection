using System;
using UnityEngine;

[Serializable]
public class BuildConfig
{
	public Texture2D[] iOSIcons;

	public Texture2D[] AndroidIcons;

	public string[] flags;

	[NonSerialized]
	public string[] preFlags;

	public void Init()
	{
		preFlags = (string[])flags.Clone();
	}

	public bool IsChanged()
	{
		if (preFlags == null)
		{
			return true;
		}
		if (flags.Length != preFlags.Length)
		{
			return true;
		}
		for (int i = 0; i < flags.Length; i++)
		{
			if (i >= preFlags.Length || flags[i] != preFlags[i])
			{
				return true;
			}
		}
		return false;
	}
}
