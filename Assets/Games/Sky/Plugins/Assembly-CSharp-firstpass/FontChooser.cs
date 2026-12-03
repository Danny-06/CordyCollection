using System;
using System.Collections.Generic;
using UnityEngine;

public class FontChooser : MonoBehaviour
{
	[Serializable]
	public class FontSet
	{
		public Language lang;

		public LazyAsset fontAsset;

		public int sizeAdjust;

		public FontAtlas font
		{
			get
			{
				return fontAsset.GetAsset<FontAtlas>();
			}
		}
	}

	public FontSet[] sets;

	public static bool isReady;

	private static FontChooser sInst;

	private Dictionary<Language, FontSet> mDict = new Dictionary<Language, FontSet>();

	private FontSet mCurrentFont;

	public static FontChooser Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("FontChooser(Clone)").AddComponent<FontChooser>();
			}
			return sInst;
		}
	}

	public FontSet GetCurrentFont()
	{
		if (mCurrentFont == null)
		{
			mCurrentFont = mDict[Text.Inst.currentLanguage];
		}
		return mCurrentFont;
	}

	private void Awake()
	{
		sInst = this;
		for (int i = 0; i < sets.Length; i++)
		{
			mDict.Add(sets[i].lang, sets[i]);
		}
		mCurrentFont = null;
		isReady = true;
		UnityEngine.Object.DontDestroyOnLoad(sInst);
	}
}
