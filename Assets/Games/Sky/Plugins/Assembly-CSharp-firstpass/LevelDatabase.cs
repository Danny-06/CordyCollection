using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelDatabase : MonoBehaviour
{
	public LevelData[] data;

	public BuildConfig debugBuildOptions;

	public BuildConfig releaseBuildOptions;

	public SKUData androidMarket;

	public SKUData verizonMarket;

	public BuildConfig liteOptions;

	public BuildConfig HDOptions;

	public BuildConfig phoneOnlyOptions;

	public BuildConfig unlimitedOptions;

	public float buildVersion = 1f;

	public int buildVersionCode = 1;

	private Dictionary<string, LevelData> mLevelDict;

	private static LevelDatabase sInst;

	public static LevelDatabase Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("NoLevelData(Clone)").AddComponent<LevelDatabase>();
			}
			return sInst;
		}
	}

	public LevelData this[string name]
	{
		get
		{
			LevelData value = null;
			if (mLevelDict.TryGetValue(name, out value))
			{
				return value;
			}
			return null;
		}
	}

	public bool IsBuildConfigChanged()
	{
		if (debugBuildOptions.IsChanged() || releaseBuildOptions.IsChanged() || androidMarket.options.IsChanged() || verizonMarket.options.IsChanged() || liteOptions.IsChanged() || HDOptions.IsChanged() || phoneOnlyOptions.IsChanged() || unlimitedOptions.IsChanged())
		{
			return true;
		}
		return false;
	}

	public void ClearBuildConfigChanged()
	{
		debugBuildOptions.Init();
		releaseBuildOptions.Init();
		androidMarket.options.Init();
		verizonMarket.options.Init();
		liteOptions.Init();
		HDOptions.Init();
		phoneOnlyOptions.Init();
		unlimitedOptions.Init();
	}

	public int GetLevelDistance(LevelData from, LevelData to)
	{
		if (from == null || to == null)
		{
			Debug.LogError("form or to is null");
			return 999999;
		}
		if (from == to)
		{
			return 0;
		}
		int num = 0;
		LevelData levelData = from;
		LevelData levelData2 = null;
		int num2 = 0;
		while (true)
		{
			levelData2 = levelData;
			levelData = this[levelData.nextLevel];
			if (levelData == null || levelData == to || (!levelData.isRegularLevel && levelData2.isRegularLevel) || levelData == from)
			{
				break;
			}
			num2++;
			if (num2 > 999)
			{
				Debug.LogError("inifinite loop!!!! " + from.levelName + " => " + to.levelName);
				break;
			}
			num++;
		}
		return (levelData != to) ? 999999 : num;
	}

	private void Awake()
	{
		if (sInst != null)
		{
			Debug.LogError("multiple LevelDatabases!");
			UnityEngine.Object.Destroy(this);
			return;
		}
		sInst = this;
		mLevelDict = new Dictionary<string, LevelData>();
		for (int i = 0; i < data.Length; i++)
		{
			if (data[i].includeInBuild)
			{
				mLevelDict.Add(data[i].levelName, data[i]);
			}
		}
		LevelData[] array = (LevelData[])data.Clone();
		Array.Sort(array, (LevelData a, LevelData b) => GetLevelDistance(a, b).CompareTo(GetLevelDistance(b, a)));
		int num = 1;
		foreach (LevelData levelData in array)
		{
			if (levelData.isRegularLevel && levelData.includeInBuild)
			{
				levelData.globalLevelNumber = num++;
			}
		}
		UnityEngine.Object.DontDestroyOnLoad(sInst);
	}
}
