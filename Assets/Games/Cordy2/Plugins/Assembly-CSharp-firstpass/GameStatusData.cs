public class GameStatusData : IStorable
{
	public const string kSaveKey = "GameStatusData";

	public int gearCount;

	public float totalTime;

	public LevelStatusData[] levelData = new LevelStatusData[0];

	private int sessionGearEarnedCount_notsaved;

	private int sessionGearSpentOrLostCount_notsaved;

	public static GameStatusData Inst;

	public int sessionGearEarnedCount
	{
		get
		{
			return sessionGearEarnedCount_notsaved;
		}
		set
		{
			sessionGearEarnedCount_notsaved = value;
		}
	}

	public int sessionGearSpentOrLostCount
	{
		get
		{
			return sessionGearSpentOrLostCount_notsaved;
		}
		set
		{
			sessionGearSpentOrLostCount_notsaved = value;
		}
	}

	public int starCount
	{
		get
		{
			int num = 0;
			LevelStatusData[] array = levelData;
			foreach (LevelStatusData levelStatusData in array)
			{
				num += levelStatusData.starCount;
			}
			return num;
		}
	}

	public int starCountExcludingExtras
	{
		get
		{
			int num = 0;
			LevelStatusData[] array = levelData;
			foreach (LevelStatusData levelStatusData in array)
			{
				num += levelStatusData.starCountExcludingExtras;
			}
			return num;
		}
	}

	public int totalStarCount
	{
		get
		{
			int num = 0;
			LevelData[] data = LevelDatabase.Inst.data;
			foreach (LevelData levelData in data)
			{
				if (levelData.isRegularLevel)
				{
					bool flag = WorldMapLevelNode.IsBonusFromLevelName(levelData.levelName) != 0;
					num += (flag ? 1 : 3);
				}
			}
			return num;
		}
	}

	public int freeLevelCountExcludingBonus
	{
		get
		{
			int num = 0;
			LevelData[] data = LevelDatabase.Inst.data;
			foreach (LevelData levelData in data)
			{
				if (levelData.isRegularLevel && levelData.isFree && WorldMapLevelNode.IsBonusFromLevelName(levelData.levelName) == 0)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int freeBonusLevelCount
	{
		get
		{
			int num = 0;
			LevelData[] data = LevelDatabase.Inst.data;
			foreach (LevelData levelData in data)
			{
				if (levelData.isRegularLevel && levelData.isFree && WorldMapLevelNode.IsBonusFromLevelName(levelData.levelName) != 0)
				{
					num++;
				}
			}
			return num;
		}
	}

	public object Clone()
	{
		GameStatusData gameStatusData = new GameStatusData();
		gameStatusData.gearCount = gearCount;
		gameStatusData.totalTime = totalTime;
		gameStatusData.levelData = LevelStatusData.CloneArray(levelData);
		return gameStatusData;
	}

	public bool Set(GameStatusData copy)
	{
		if (copy == null)
		{
			copy = new GameStatusData();
		}
		gearCount = copy.gearCount;
		totalTime = copy.totalTime;
		levelData = LevelStatusData.CloneArray(copy.levelData);
		return true;
	}

	public static void StaticInitialize()
	{
		if (Inst == null)
		{
			Inst = new GameStatusData();
			if (Inst.Load())
			{
			}
		}
	}

	public void Clear()
	{
		Set(new GameStatusData());
	}

	public void ClearStory()
	{
		Clear();
	}

	public bool Load()
	{
		GamePrefs.Load();
		return Set(GamePrefs.Get<GameStatusData>("GameStatusData", null));
	}

	public void Save()
	{
		GamePrefs.Set("GameStatusData", this);
		AutoSaver.SaveNow();
	}

	public LevelStatusData GetOrCreateLevelStatus(string sceneName)
	{
		LevelStatusData[] array = levelData;
		foreach (LevelStatusData levelStatusData in array)
		{
			if (levelStatusData.sceneName == sceneName)
			{
				return levelStatusData;
			}
		}
		LevelStatusData levelStatusData2 = new LevelStatusData();
		levelStatusData2.sceneName = sceneName;
		ArrayHelper.Add(ref levelData, levelStatusData2);
		return levelStatusData2;
	}

	public LevelStatusData GetExistingLevelStatus(string sceneName)
	{
		LevelStatusData[] array = levelData;
		foreach (LevelStatusData levelStatusData in array)
		{
			if (levelStatusData.sceneName == sceneName)
			{
				return levelStatusData;
			}
		}
		return null;
	}
}
