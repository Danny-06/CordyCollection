using System.Collections.Generic;
using UnityEngine;

public class LevelDatabase : MonoBehaviour
{
	public LevelData[] data;

	public HubData[] hubData;

	public BuildConfig debugBuildOptions;

	public BuildConfig releaseBuildOptions;

	public SKUData androidMarket;

	public SKUData verizonMarket;

	public SKUData nookMarket;

	public SKUData amazonMarket;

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
				Debug.Log("size: " + sInst.data.Length);
			}
			return sInst;
		}
	}

	public LevelData this[string name]
	{
		get
		{
			if (mLevelDict == null)
			{
				mLevelDict = new Dictionary<string, LevelData>();
			}
			if (mLevelDict.ContainsKey(name))
			{
				return mLevelDict[name];
			}
			if (data != null)
			{
				for (int i = 0; i < data.Length; i++)
				{
					if (data[i].levelName == name)
					{
						mLevelDict.Add(name, data[i]);
						return data[i];
					}
				}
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

	public HubData FindHub(string name)
	{
		if (hubData != null)
		{
			for (int i = 0; i < hubData.Length; i++)
			{
				if (hubData[i].name == name)
				{
					return hubData[i];
				}
			}
		}
		return null;
	}

	public HubData FindHubByLevelName(string name)
	{
		if (hubData != null)
		{
			for (int i = 0; i < hubData.Length; i++)
			{
				if (hubData[i].hubLevel == name)
				{
					return hubData[i];
				}
			}
		}
		return null;
	}

	public HubData FindHubForLevel(string id)
	{
		if (hubData != null)
		{
			for (int i = 0; i < hubData.Length; i++)
			{
				if (hubData[i].hubLevel == id)
				{
					return hubData[i];
				}
				for (int j = 0; j < hubData[i].innerLevels.Length; j++)
				{
					if (hubData[i].innerLevels[j] == id)
					{
						return hubData[i];
					}
				}
			}
		}
		return null;
	}

	public int ComputeCurrentHub(out HubData data)
	{
		if (hubData != null)
		{
			string loadedLevelName = MetagameHelper.loadedLevelName;
			for (int i = 0; i < hubData.Length; i++)
			{
				if (hubData[i] == null)
				{
					continue;
				}
				if (hubData[i].hubLevel == loadedLevelName)
				{
					data = hubData[i];
					return i;
				}
				if (hubData[i].innerLevels == null)
				{
					continue;
				}
				for (int j = 0; j < hubData[i].innerLevels.Length; j++)
				{
					if (hubData[i].innerLevels[j] == loadedLevelName)
					{
						data = hubData[i];
						return i;
					}
				}
			}
		}
		data = null;
		return 0;
	}

	private void Awake()
	{
		sInst = this;
		CalculateUnlockedByLevels();
		Object.DontDestroyOnLoad(sInst);
	}

	private void CalculateUnlockedByLevels()
	{
		if (data == null)
		{
			Debug.LogError("leveldatabase is null ");
			return;
		}
		LevelData[] array = data;
		foreach (LevelData levelData in array)
		{
			if (levelData.levelsToUnlock == null)
			{
				continue;
			}
			string[] levelsToUnlock = levelData.levelsToUnlock;
			foreach (string text in levelsToUnlock)
			{
				LevelData levelData2 = this[text];
				if (levelData2 != null)
				{
					List<string> list = ((levelData2.unlockedByLevels != null) ? new List<string>(levelData2.unlockedByLevels) : new List<string>());
					list.Add(levelData.levelName);
					levelData2.unlockedByLevels = list.ToArray();
				}
			}
		}
		LevelData[] array2 = data;
		foreach (LevelData levelData3 in array2)
		{
			if (levelData3.unlockedByLevels == null)
			{
				levelData3.unlockedByLevels = new string[0];
			}
		}
	}

	public static LevelData GetNextLevelData()
	{
		LevelDatabase inst = Inst;
		if (inst == null || inst.hubData == null)
		{
			return null;
		}
		LevelData result = null;
		LevelData levelData = null;
		LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
		bool flag = false;
		int num = inst.hubData.Length;
		for (int i = 0; i < num; i++)
		{
			HubData hubData = inst.hubData[i];
			int num2 = hubData.innerLevels.Length;
			for (int j = 0; j < num2; j++)
			{
				string levelName = hubData.innerLevels[j];
				LevelData levelData2 = Inst[levelName];
				if (levelData2 == null || !levelData2.includeInBuild)
				{
					continue;
				}
				SaveManager.DataV2.LevelRecord levelRecord = SaveManager.Inst.GetLevelRecord(levelName);
				if (levelRecord == null || !levelRecord.IsReached())
				{
					continue;
				}
				if (!levelRecord.completed)
				{
					return levelData2;
				}
				result = levelData2;
				if (!flag)
				{
					if (currentLevelData == levelData2)
					{
						flag = true;
					}
				}
				else if (levelData == null)
				{
					levelData = levelData2;
				}
			}
		}
		if (levelData != null)
		{
			return levelData;
		}
		return result;
	}
}
