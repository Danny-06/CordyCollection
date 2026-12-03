using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
	public enum LicenseType
	{
		PHONE = 0,
		TABLET = 1,
		UPGRADE = 2,
		MAX = 3
	}

	[Serializable]
	public class DataV2 : IStorable
	{
		[Serializable]
		public class LevelRecord : IStorable
		{
			public string name;

			public bool _unlocked;

			public bool played;

			public bool completed;

			public bool gearBeated;

			public bool timeBeated;

			public bool seenFlourish;

			public int highScore;

			public int collection;

			public int time;

			public void InitializeData(object userdata, int arrayIndex)
			{
				LevelDatabase levelDatabase = (LevelDatabase)userdata;
				name = levelDatabase.data[arrayIndex].levelName;
				_unlocked = levelDatabase.data[arrayIndex].defaultUnlocked;
				played = false;
				completed = false;
				gearBeated = false;
				timeBeated = false;
				seenFlourish = false;
				highScore = 0;
				collection = 0;
				time = 0;
			}

			public bool IsReached()
			{
				string[] unlockedByLevels = LevelDatabase.Inst[name].unlockedByLevels;
				foreach (string levelName in unlockedByLevels)
				{
					LevelRecord levelRecord = Inst.GetLevelRecord(levelName);
					if (levelRecord != null && levelRecord.completed)
					{
						return true;
					}
				}
				return name.Contains("Puzzle01-01");
			}

			public bool IsUnlocked()
			{
				if (_unlocked)
				{
					return true;
				}
				HubData hubData = LevelDatabase.Inst.FindHubForLevel(name);
				if (hubData == null)
				{
					return false;
				}
				if (!hubData.isPremium)
				{
					return false;
				}
				HubRecord hubRecord = Inst.GetHubRecord(hubData.hubLevel);
				if (hubRecord == null)
				{
					return false;
				}
				return hubRecord.unlocked;
			}

			public bool IsPurchased()
			{
				if (Inst.HasPurchasedFullGame())
				{
					return true;
				}
				if (name.Contains("Hub") || name.Contains("Title"))
				{
					return true;
				}
				if (Inst.data._isOldUser)
				{
					if (name.Contains("Puzzle01-") || name.Contains("Puzzle02-") || name == "Maze" || name == "Maze02")
					{
						return true;
					}
				}
				else if (name.Contains("Puzzle01-01") || name.Contains("Puzzle01-02") || name.Contains("Puzzle01-03") || name.Contains("Puzzle01-04"))
				{
					return true;
				}
				if (IsXoom() && (name.Contains("Puzzle01-") || name.Contains("Puzzle02-") || name == "Maze"))
				{
					return true;
				}
				return false;
			}
		}

		[Serializable]
		public class HubRecord : IStorable
		{
			public string id;

			public bool unlocked;

			public void InitializeData(object userdata, int arrayIndex)
			{
				LevelDatabase levelDatabase = (LevelDatabase)userdata;
				id = levelDatabase.hubData[arrayIndex].hubLevel;
				unlocked = false;
			}
		}

		[Serializable]
		public class FullGameRecord : IStorable
		{
			public string id;

			public bool unlocked;

			public void InitializeData(object userdata, int arrayIndex)
			{
				switch (arrayIndex)
				{
				case 0:
					id = "fullgame_phone";
					break;
				case 2:
					id = "fullgame_upgrade";
					break;
				default:
					id = "fullgame_tablet";
					break;
				}
				unlocked = false;
			}
		}

		public float totalPlayTime;

		public int currentStars;

		public int totalStars;

		public int totalGears;

		public int lastPlayedDate;

		public int pendingRequest;

		public int readNewsVersion;

		public bool needsToRestoreTransactions;

		public bool hasBoughtSomething;

		public float _dataVersion;

		public bool _isOldUser;

		public IStorable[] levelData;

		public IStorable[] hubData;

		public IStorable[] fullGameData;

		public void InitializeData(object userdata, int arrayIndex)
		{
			LevelDatabase levelDatabase = (LevelDatabase)userdata;
			totalPlayTime = 0f;
			currentStars = 0;
			totalStars = 0;
			totalGears = 0;
			lastPlayedDate = 0;
			pendingRequest = 0;
			readNewsVersion = 0;
			needsToRestoreTransactions = true;
			hasBoughtSomething = false;
			_dataVersion = 2f;
			_isOldUser = false;
			levelData = new LevelRecord[(levelDatabase != null && levelDatabase.data != null) ? levelDatabase.data.Length : 0];
			for (int i = 0; i < levelData.Length; i++)
			{
				levelData[i] = new LevelRecord();
				levelData[i].InitializeData(userdata, i);
			}
			hubData = new HubRecord[(levelDatabase.hubData != null) ? levelDatabase.hubData.Length : 0];
			for (int j = 0; j < hubData.Length; j++)
			{
				hubData[j] = new HubRecord();
				hubData[j].InitializeData(userdata, j);
			}
			fullGameData = new FullGameRecord[3];
			for (int k = 0; k < 3; k++)
			{
				fullGameData[k] = new FullGameRecord();
				fullGameData[k].InitializeData(null, k);
			}
		}
	}

	private const string kDataType = "_DataType";

	private const string kFileName = "cordy.bin";

	private const float CURRENT_DATA_VERSION = 2.1f;

	private const float PREVIOUS_DATA_VERSION = 2f;

	public const string FULLGAME_PHONE = "fullgame_phone";

	public const string FULLGAME_TABLET = "fullgame_tablet";

	public const string FULLGAME_UPGRADE = "fullgame_upgrade";

	public DataV2 data;

	private static SaveManager mInst;

	private static bool sIsDataLoaded;

	private bool mIsAnalyticsSent;

	private StorageHandle mHandle;

	private Dictionary<string, DataV2.LevelRecord> mNameToLevelRecord = new Dictionary<string, DataV2.LevelRecord>();

	private Dictionary<string, DataV2.HubRecord> mNameToHubRecord = new Dictionary<string, DataV2.HubRecord>();

	public bool IsDataLoaded
	{
		get
		{
			return sIsDataLoaded;
		}
	}

	public static SaveManager Inst
	{
		get
		{
			if (mInst == null)
			{
				if (MetagameHelper.loadedLevelName == "Bootstrap" || Application.isEditor)
				{
					mInst = SceneHelper.Find<SaveManager>();
					if ((bool)mInst)
					{
						goto IL_0073;
					}
				}
				mInst = new GameObject("SaveManager:", typeof(SaveManager)).GetComponent<SaveManager>();
				goto IL_0073;
			}
			goto IL_0082;
			IL_0073:
			UnityEngine.Object.DontDestroyOnLoad(mInst.gameObject);
			goto IL_0082;
			IL_0082:
			return mInst;
		}
	}

	public bool IsEverythingCompleted
	{
		get
		{
			foreach (DataV2.LevelRecord value in mNameToLevelRecord.Values)
			{
				if (LevelDatabase.Inst[value.name].showResultScreen && !value.completed)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool IsProcessing
	{
		get
		{
			return mHandle != null;
		}
	}

	public event Action onDataInitialized;

	public event Action onDataLoaded;

	public event Action onDataSaved;

	private static bool IsXoom()
	{
		if (JavaHelper.PhoneModel.Contains("Xoom") || JavaHelper.PhoneModel.Contains("MZ6"))
		{
			return true;
		}
		return false;
	}

	public bool HasBoughtAnyIndivisualLevel()
	{
		if (data != null && data.levelData != null)
		{
			for (int i = 0; i < data.levelData.Length; i++)
			{
				DataV2.LevelRecord levelRecord = (DataV2.LevelRecord)data.levelData[i];
				LevelData levelData = LevelDatabase.Inst[levelRecord.name];
				if (levelData != null && levelData.isPremium && levelRecord._unlocked && LevelDatabase.Inst.FindHubByLevelName(levelRecord.name) == null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool NeedsToUpgradeLicense()
	{
		if (PortCompat.GameUnlocked)
		{
			return false;
		}
		DataV2.FullGameRecord fullGameRecord = (DataV2.FullGameRecord)data.fullGameData[0];
		DataV2.FullGameRecord fullGameRecord2 = (DataV2.FullGameRecord)data.fullGameData[1];
		DataV2.FullGameRecord fullGameRecord3 = (DataV2.FullGameRecord)data.fullGameData[2];
		if (!JavaHelper.IsTablet)
		{
			return false;
		}
		if (fullGameRecord2.unlocked)
		{
			return false;
		}
		if (fullGameRecord.unlocked && !fullGameRecord3.unlocked)
		{
			return true;
		}
		return false;
	}

	public bool HasPurchasedFullGame()
	{
		// Port: this is the full version of the game (see PortCompat.GameUnlocked).
		if (PortCompat.GameUnlocked)
		{
			return true;
		}
		DataV2.FullGameRecord fullGameRecord = (DataV2.FullGameRecord)data.fullGameData[0];
		DataV2.FullGameRecord fullGameRecord2 = (DataV2.FullGameRecord)data.fullGameData[1];
		DataV2.FullGameRecord fullGameRecord3 = (DataV2.FullGameRecord)data.fullGameData[2];
		if (fullGameRecord2.unlocked)
		{
			return true;
		}
		if (fullGameRecord.unlocked && fullGameRecord3.unlocked)
		{
			return true;
		}
		if (!JavaHelper.IsTablet && fullGameRecord.unlocked)
		{
			return true;
		}
		DataV2.HubRecord hubRecord = GetHubRecord("Hub03");
		if (hubRecord.unlocked)
		{
			return true;
		}
		for (int i = 1; i <= 5; i++)
		{
			DataV2.LevelRecord levelRecord = GetLevelRecord("Puzzle03-0" + i);
			if (levelRecord._unlocked)
			{
				return true;
			}
		}
		DataV2.LevelRecord levelRecord2 = GetLevelRecord("Maze03");
		if (levelRecord2._unlocked)
		{
			return true;
		}
		return false;
	}

	public DataV2.LevelRecord GetCurrentLevelRecord()
	{
		string key = ProductId.From(MetagameHelper.loadedLevelName);
		if (mNameToLevelRecord.ContainsKey(key))
		{
			return mNameToLevelRecord[key];
		}
		int num = data.levelData.Length;
		DataV2.LevelRecord[] array = new DataV2.LevelRecord[num + 1];
		Array.Copy(data.levelData, array, num);
		array[num].InitializeData(LevelDatabase.Inst, num);
		array[num]._unlocked = true;
		data.levelData = array;
		mNameToLevelRecord.Add(key, array[num]);
		return array[num];
	}

	public DataV2.LevelRecord GetLevelRecord(string levelName)
	{
		string key = ProductId.From(levelName);
		if (mNameToLevelRecord.ContainsKey(key))
		{
			return mNameToLevelRecord[key];
		}
		return null;
	}

	public DataV2.HubRecord GetHubRecord(string hubName)
	{
		string key = ProductId.From(hubName);
		if (mNameToHubRecord.ContainsKey(key))
		{
			return mNameToHubRecord[key];
		}
		return null;
	}

	public DataV2.FullGameRecord GetFullGameRecord(string name)
	{
		switch (name)
		{
		case "fullgame_phone":
			return (DataV2.FullGameRecord)data.fullGameData[0];
		case "fullgame_tablet":
			return (DataV2.FullGameRecord)data.fullGameData[1];
		case "fullgame_upgrade":
			return (DataV2.FullGameRecord)data.fullGameData[2];
		default:
			Debug.LogError("unknown type!: " + name);
			return null;
		}
	}

	public DataV2.FullGameRecord GetFullGameRecord(LicenseType type)
	{
		switch (type)
		{
		case LicenseType.PHONE:
			return (DataV2.FullGameRecord)data.fullGameData[0];
		case LicenseType.TABLET:
			return (DataV2.FullGameRecord)data.fullGameData[1];
		case LicenseType.UPGRADE:
			return (DataV2.FullGameRecord)data.fullGameData[2];
		default:
			Debug.LogError("unknown type!: " + type);
			return null;
		}
	}

	public void StartLoadingData(Dispatcher sender)
	{
		if (mHandle != null)
		{
			Debug.LogError("Other task is being executed");
		}
		else
		{
			StartCoroutine(_LoadData());
		}
	}

	public void StartSavingData(Dispatcher sender)
	{
		if (mHandle != null)
		{
			Debug.LogError("Other task is being executed");
		}
		else
		{
			StartCoroutine(_SaveData());
		}
	}

	public void InitializeDataSync(bool force)
	{
		IEnumerator enumerator = _InitializeData(force);
		while (enumerator.MoveNext())
		{
		}
	}

	public void LoadDataSync()
	{
		IEnumerator enumerator = _LoadData();
		while (enumerator.MoveNext())
		{
		}
	}

	public void SaveDataSync()
	{
		IEnumerator enumerator = _SaveData();
		while (enumerator.MoveNext())
		{
		}
	}

	private void ConvertGameData()
	{
		FieldInfo[] fields = data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (ScopedPrefs.HasKey(fieldInfo.Name))
			{
				Type fieldType = fieldInfo.FieldType;
				if (fieldType == typeof(bool))
				{
					fieldInfo.SetValue(data, ScopedPrefs.GetInt(fieldInfo.Name) == 1);
				}
				else if (fieldType == typeof(float))
				{
					fieldInfo.SetValue(data, ScopedPrefs.GetFloat(fieldInfo.Name));
				}
				else if (fieldType == typeof(int))
				{
					fieldInfo.SetValue(data, ScopedPrefs.GetInt(fieldInfo.Name));
				}
				else if (fieldType == typeof(string))
				{
					fieldInfo.SetValue(data, ScopedPrefs.GetString(fieldInfo.Name));
				}
			}
		}
		string[] array2 = new string[14]
		{
			"Title", "Maze", "Hub01", "Hub02", "Puzzle01-01", "Puzzle01-02", "Puzzle01-03", "Puzzle01-04", "Puzzle01-05", "Puzzle02-01",
			"Puzzle02-02", "Puzzle02-03", "Puzzle02-04", "Puzzle02-05"
		};
		for (int j = 0; j < array2.Length; j++)
		{
			DataV2.LevelRecord levelRecord = GetLevelRecord(array2[j]);
			levelRecord._unlocked = ScopedPrefs.GetInt(array2[j] + ".unlocked") == 1;
			levelRecord.played = ScopedPrefs.GetInt(array2[j] + ".played") == 1;
			levelRecord.completed = ScopedPrefs.GetInt(array2[j] + ".completed") == 1;
			levelRecord.gearBeated = ScopedPrefs.GetInt(array2[j] + ".gearBeated") == 1;
			levelRecord.timeBeated = ScopedPrefs.GetInt(array2[j] + ".timeBeated") == 1;
			levelRecord.seenFlourish = ScopedPrefs.GetInt(array2[j] + ".seenFlourish") == 1;
			levelRecord.highScore = ScopedPrefs.GetInt(array2[j] + ".highScore");
			levelRecord.collection = ScopedPrefs.GetInt(array2[j] + ".collection");
			levelRecord.time = ScopedPrefs.GetInt(array2[j] + ".time");
		}
	}

	public void UnlockLevelsOnPurchase(bool unlock)
	{
		if (unlock)
		{
			DataV2.LevelRecord levelRecord = GetLevelRecord("Puzzle01-04");
			if (levelRecord._unlocked)
			{
				DataV2.LevelRecord levelRecord2 = GetLevelRecord("Puzzle01-05");
				levelRecord2._unlocked = true;
			}
			DataV2.LevelRecord levelRecord3 = GetLevelRecord("Maze02");
			if (levelRecord3._unlocked)
			{
				DataV2.LevelRecord levelRecord4 = GetLevelRecord("Puzzle03-01");
				levelRecord4._unlocked = true;
				return;
			}
			DataV2.LevelRecord levelRecord5 = GetLevelRecord("Puzzle02-05");
			if (levelRecord5._unlocked)
			{
				levelRecord3._unlocked = true;
			}
			return;
		}
		DataV2.FullGameRecord fullGameRecord = (DataV2.FullGameRecord)data.fullGameData[0];
		DataV2.FullGameRecord fullGameRecord2 = (DataV2.FullGameRecord)data.fullGameData[1];
		DataV2.FullGameRecord fullGameRecord3 = (DataV2.FullGameRecord)data.fullGameData[2];
		if (fullGameRecord2.unlocked || (fullGameRecord.unlocked && fullGameRecord3.unlocked) || (!JavaHelper.IsTablet && fullGameRecord.unlocked))
		{
			return;
		}
		for (int i = 1; i <= 5; i++)
		{
			DataV2.LevelRecord levelRecord6 = GetLevelRecord("Puzzle03-0" + i);
			levelRecord6._unlocked = false;
		}
		DataV2.LevelRecord levelRecord7 = GetLevelRecord("Maze03");
		levelRecord7._unlocked = false;
		if (!Inst.data._isOldUser && !IsXoom())
		{
			for (int j = 1; j <= 5; j++)
			{
				DataV2.LevelRecord levelRecord8 = GetLevelRecord("Puzzle02-0" + j);
				levelRecord8._unlocked = false;
			}
			DataV2.LevelRecord levelRecord9 = GetLevelRecord("Puzzle01-05");
			levelRecord9._unlocked = false;
			DataV2.LevelRecord levelRecord10 = GetLevelRecord("Maze");
			levelRecord10._unlocked = false;
			DataV2.LevelRecord levelRecord11 = GetLevelRecord("Maze02");
			levelRecord11._unlocked = false;
		}
		else if (!Inst.data._isOldUser && IsXoom())
		{
			DataV2.LevelRecord levelRecord12 = GetLevelRecord("Maze02");
			levelRecord12._unlocked = false;
		}
	}

	private IEnumerator _InitializeData(bool force)
	{
		if (data == null)
		{
			data = new DataV2();
		}
		data.InitializeData(LevelDatabase.Inst, -1);
		mNameToLevelRecord.Clear();
		mNameToHubRecord.Clear();
		for (int i = 0; i < data.levelData.Length; i++)
		{
			DataV2.LevelRecord record = (DataV2.LevelRecord)data.levelData[i];
			string id = ProductId.From(record.name);
			mNameToLevelRecord.Add(id, record);
		}
		for (int j = 0; j < data.hubData.Length; j++)
		{
			DataV2.HubRecord record2 = (DataV2.HubRecord)data.hubData[j];
			string id2 = ProductId.From(record2.id);
			mNameToHubRecord.Add(id2, record2);
		}
		if (!force && Storage<DataV2, EncryptedIO<DataV2>>.DoesFileExist("cordy.bin"))
		{
			IEnumerator process = _LoadData();
			while (process.MoveNext())
			{
				yield return null;
			}
			if (data._dataVersion < 2.1f)
			{
				data._dataVersion = 2.1f;
				data._isOldUser = true;
			}
		}
		else if (!force && ScopedPrefs.HasKey("_DataType"))
		{
			ConvertGameData();
			IEnumerator process2 = _SaveData();
			while (process2.MoveNext())
			{
				yield return null;
			}
			if (data._dataVersion < 2.1f)
			{
				data._dataVersion = 2.1f;
				data._isOldUser = true;
			}
		}
		else
		{
			data._dataVersion = 2.1f;
			data._isOldUser = false;
			IEnumerator process3 = _SaveData();
			while (process3.MoveNext())
			{
				yield return null;
			}
		}
		mHandle = null;
		if (onDataInitialized != null)
		{
			onDataInitialized();
		}
		sIsDataLoaded = true;
	}

	private IEnumerator _LoadData()
	{
		mHandle = Storage<DataV2, EncryptedIO<DataV2>>.StartRead("cordy.bin", data);
		while (mHandle.MoveNext())
		{
			yield return null;
		}
		if (mHandle.GetResult() != StorageHandle.Result.OK)
		{
			Debug.LogError("error loading data");
		}
		mHandle = null;
		if (onDataLoaded != null)
		{
			onDataLoaded();
		}
	}

	private IEnumerator _SaveData()
	{
		mHandle = Storage<DataV2, EncryptedIO<DataV2>>.StartWrite("cordy.bin", data);
		while (mHandle.MoveNext())
		{
			yield return null;
		}
		if (mHandle.GetResult() != StorageHandle.Result.OK)
		{
			Debug.LogError("error saving data");
		}
		mHandle = null;
		if (onDataSaved != null)
		{
			onDataSaved();
		}
	}

	private void Awake()
	{
		if (mInst != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		mInst = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		InitializeDataSync(false);
	}

	private void Update()
	{
		if (mIsAnalyticsSent || !(MetagameHelper.loadedLevelName != "Bootstrap"))
		{
			return;
		}
		int num = (int)DateTime.Today.ToOADate();
		if (data.lastPlayedDate == 0)
		{
			Analytics.Inst.GlobalEvent("New User");
		}
		else
		{
			int num2 = num - data.lastPlayedDate;
			if (num2 > 0)
			{
				string action = "Returned User " + num2 + " Days";
				Analytics.Inst.GlobalEvent(action);
			}
			else
			{
				Analytics.Inst.GlobalEvent("Multiple Played On The Same Day");
			}
		}
		data.lastPlayedDate = num;
		mIsAnalyticsSent = true;
	}
}
