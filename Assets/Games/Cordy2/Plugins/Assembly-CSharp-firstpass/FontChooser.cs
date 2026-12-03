using System;
using System.Collections.Generic;
using UnityEngine;

public class FontChooser : ReloadableMonoBehaviour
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

	private Dictionary<Language, FontSet> mDict;

	private FontSet mCurrentFont;

	public static FontChooser Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("FontChooser(Clone)").AddComponent<FontChooser>();
				FontSet fontSet = new FontSet();
				fontSet.fontAsset = new GameObject("TempLazyAsset").AddComponent<LazyAsset>();
				fontSet.fontAsset.resourcePath = "prefab/Default";
				sInst.sets = new FontSet[1] { fontSet };
				sInst.InitSets();
			}
			return sInst;
		}
	}

	public static bool InstExists
	{
		get
		{
			return sInst != null;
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

	public FontSet GetAsciiFont()
	{
		return mDict[Language.English];
	}

	private void InitSets()
	{
		if (sets == null)
		{
			sets = new FontSet[0];
		}
		mDict = new Dictionary<Language, FontSet>();
		for (int i = 0; i < sets.Length; i++)
		{
			mDict.Add(sets[i].lang, sets[i]);
		}
	}

	private void Awake()
	{
		InitSets();
		mCurrentFont = null;
		if (sInst == null)
		{
			sInst = this;
			isReady = true;
		}
		else
		{
			Debug.LogError("There are multiple FontChoosers");
			base.gameObject.SetActive(false);
		}
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}
}
