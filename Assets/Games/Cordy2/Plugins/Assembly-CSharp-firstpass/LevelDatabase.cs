using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelDatabase : ReloadableMonoBehaviour
{
	public LevelData[] data;

	private LevelData[] savedData;

	public BuildConfig debugBuildOptions;

	public BuildConfig releaseBuildOptions;

	public BuildConfig finalBuildOptions;

	public SKUData androidMarket;

	public SKUData verizonMarket;

	public BuildConfig liteOptions;

	public BuildConfig HDOptions;

	public BuildConfig phoneOnlyOptions;

	public BuildConfig unlimitedOptions;

	public BuildConfig globalOptions;

	public float buildVersion = 1f;

	public int buildVersionCode = 1;

	public string buildVersionString = "1.0.";

	private Dictionary<string, LevelData> mLevelDict;

	private Dictionary<string, LevelData> mSceneDict;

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

	public LevelData this[string levelName]
	{
		get
		{
			LevelData value = null;
			if (mLevelDict.TryGetValue(levelName, out value))
			{
				return value;
			}
			return null;
		}
	}

	public bool IsBuildConfigChanged()
	{
		if (debugBuildOptions.IsChanged() || releaseBuildOptions.IsChanged() || finalBuildOptions.IsChanged() || androidMarket.options.IsChanged() || verizonMarket.options.IsChanged() || liteOptions.IsChanged() || HDOptions.IsChanged() || phoneOnlyOptions.IsChanged() || unlimitedOptions.IsChanged() || globalOptions.IsChanged())
		{
			return true;
		}
		return false;
	}

	public void ClearBuildConfigChanged()
	{
		debugBuildOptions.Init();
		releaseBuildOptions.Init();
		finalBuildOptions.Init();
		androidMarket.options.Init();
		verizonMarket.options.Init();
		liteOptions.Init();
		HDOptions.Init();
		phoneOnlyOptions.Init();
		unlimitedOptions.Init();
		globalOptions.Init();
	}

	public LevelData SceneNameToData(string sceneName)
	{
		LevelData value = null;
		if (mSceneDict.TryGetValue(sceneName, out value))
		{
			return value;
		}
		return null;
	}

	public static string GetLevelName(string sceneName)
	{
		LevelDatabase inst = Inst;
		LevelData levelData = inst.SceneNameToData(sceneName);
		if (levelData != null)
		{
			return levelData.levelName;
		}
		return sceneName;
	}

	public static string GetSceneName(string levelName)
	{
		LevelDatabase inst = Inst;
		LevelData levelData = inst[levelName];
		if (levelData != null)
		{
			return levelData.sceneName;
		}
		return levelName;
	}

	public int GetLevelDistance(LevelData from, LevelData to)
	{
		if (from == null || to == null)
		{
			Debug.LogError("form or to is null");
			return 999999;
		}
		if (!from.includeInBuild || !to.includeInBuild)
		{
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
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		sInst = this;
		savedData = new LevelData[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			savedData[i] = data[i].Clone();
		}
		InitializeDatabase();
	}

	private void InitializeDatabase()
	{
		mLevelDict = new Dictionary<string, LevelData>();
		for (int i = 0; i < data.Length; i++)
		{
			mLevelDict.Add(data[i].levelName, data[i]);
		}
		for (int j = 0; j < data.Length; j++)
		{
			if (data[j].includeInBuild)
			{
				LevelData levelData = this[data[j].nextLevel];
				int num = 0;
				while (levelData != null && !levelData.includeInBuild && num < 1000)
				{
					levelData = this[levelData.nextLevel];
					num++;
				}
				data[j].nextLevel = ((levelData == null) ? string.Empty : levelData.levelName);
			}
		}
		mLevelDict = new Dictionary<string, LevelData>();
		mSceneDict = new Dictionary<string, LevelData>();
		for (int k = 0; k < data.Length; k++)
		{
			if (data[k].includeInBuild)
			{
				mLevelDict.Add(data[k].levelName, data[k]);
				mSceneDict.Add(data[k].sceneName, data[k]);
			}
		}
		LevelData[] array = (LevelData[])data.Clone();
		Array.Sort(array, (LevelData a, LevelData b) => GetLevelDistance(a, b).CompareTo(GetLevelDistance(b, a)));
		int num2 = 1;
		foreach (LevelData levelData2 in array)
		{
			if (levelData2.isRegularLevel && levelData2.includeInBuild)
			{
				levelData2.globalLevelNumber = num2++;
			}
		}
	}

	public void RestoreData()
	{
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = savedData[i].Clone();
		}
		InitializeDatabase();
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}
}
