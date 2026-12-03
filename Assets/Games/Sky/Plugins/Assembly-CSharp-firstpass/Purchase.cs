using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Purchase : LocalizableText
{
	public enum ItemCurrencyType
	{
		RealMoney = 0,
		Gears = 1
	}

	public enum ItemCategory
	{
		Gear = 0,
		PowerUps = 1,
		Outfits = 2,
		Wallpapers = 3
	}

	public enum ItemSubCategory
	{
		DoubleGear = 0,
		LikeUsOnFacebook = 1,
		FreeGearCordy = 2,
		FreeGearSleepyJack = 3,
		GearPack = 4,
		Magnet = 5,
		BumperBooster = 6,
		BumperBlaster = 7,
		VoltMagnet = 8,
		EmergencyBooster = 9,
		VoltPowerUp = 10,
		VoltTokenUpgrade = 11,
		Color = 12,
		Hat = 13,
		Wallpaper = 14,
		None = 15,
		FreeGearCordy2 = 16
	}

	[Serializable]
	public class ItemData
	{
		public string ID;

		public string Icon;

		public ItemCategory Category;

		public ItemSubCategory SubCategory;

		public int Amount;

		public ItemCurrencyType CurrencyType;

		public int Price;

		public string TitleEnglish;

		public string DescriptionEnglish;

		public string TitleJapanese;

		public string DescriptionJapanese;

		public string TitleKorean;

		public string DescriptionKorean;

		public string TitleChinese;

		public string DescriptionChinese;

		public string TitleFrench;

		public string DescriptionFrench;

		public string TitleGerman;

		public string DescriptionGerman;

		public string TitleItalian;

		public string DescriptionItalian;

		public string TitleSpanish;

		public string DescriptionSpanish;

		public string TitleRussian;

		public string DescriptionRussian;

		private ItemData _nextLevel;

		private string realPrice = string.Empty;

		public ItemData NextLevel
		{
			get
			{
				return _nextLevel;
			}
			set
			{
				_nextLevel = value;
			}
		}

		public string RealPrice
		{
			get
			{
				return realPrice;
			}
			set
			{
				realPrice = value;
			}
		}

		public string Title
		{
			get
			{
				return GetTitle(Text.Inst.currentLanguage);
			}
		}

		public string Description
		{
			get
			{
				return GetDescription(Text.Inst.currentLanguage);
			}
		}

		public string GetTitle(Language lang)
		{
			string text = string.Empty;
			switch (lang)
			{
			case Language.English:
				text = TitleEnglish;
				break;
			case Language.Japanese:
				text = TitleJapanese;
				break;
			case Language.Korean:
				text = TitleKorean;
				break;
			case Language.Chinese:
				text = TitleChinese;
				break;
			case Language.French:
				text = TitleFrench;
				break;
			case Language.German:
				text = TitleGerman;
				break;
			case Language.Italian:
				text = TitleItalian;
				break;
			case Language.Spanish:
				text = TitleSpanish;
				break;
			case Language.Russian:
				text = TitleRussian;
				break;
			}
			if (text == string.Empty)
			{
				text = TitleEnglish;
			}
			return text;
		}

		public string GetDescription(Language lang)
		{
			string text = string.Empty;
			switch (lang)
			{
			case Language.English:
				text = DescriptionEnglish;
				break;
			case Language.Japanese:
				text = DescriptionJapanese;
				break;
			case Language.Korean:
				text = DescriptionKorean;
				break;
			case Language.Chinese:
				text = DescriptionChinese;
				break;
			case Language.French:
				text = DescriptionFrench;
				break;
			case Language.German:
				text = DescriptionGerman;
				break;
			case Language.Italian:
				text = DescriptionItalian;
				break;
			case Language.Spanish:
				text = DescriptionSpanish;
				break;
			case Language.Russian:
				text = DescriptionRussian;
				break;
			}
			if (text == string.Empty)
			{
				text = DescriptionEnglish;
			}
			return text;
		}
	}

	public enum Level
	{
		None = 0,
		lvl1 = 1,
		lvl2 = 2,
		lvl3 = 3
	}

	private enum State
	{
		IDLE = 0,
		WAITING = 1,
		SUCESS = 2,
		CANCEL = 3,
		FAIL = 4,
		ALREADY = 5
	}

	[Serializable]
	public class GearData : IStorable
	{
		public SyncedInt sync_gearCount = new SyncedInt();

		public SyncedInt sync_lifetimeGearCount = new SyncedInt();

		public object Clone()
		{
			GearData gearData = new GearData();
			gearData.sync_gearCount = (SyncedInt)sync_gearCount.Clone();
			gearData.sync_lifetimeGearCount = (SyncedInt)sync_lifetimeGearCount.Clone();
			return gearData;
		}
	}

	[Serializable]
	public class Data : IStorable
	{
		public SyncedInt sync_emergencyBoosters = new SyncedInt();

		public SyncedInt sync_bumperBooster = new SyncedInt();

		public SyncedInt sync_bumperBlaster = new SyncedInt();

		public Level magneticTouch;

		public Level voltMagneticTouch;

		public Level voltPowerUp;

		public Level voltTokens;

		public bool doubleGear;

		public bool previousFullGame;

		public bool likeUsOnFacebook;

		public bool freeGearCordy;

		public bool freeGearSleepyJack;

		public bool hasPurchasedAnything;

		public int timesPurchased;

		public int moneySpent;

		public string hat = string.Empty;

		public string color = string.Empty;

		public string[] hats;

		public string[] colors;

		public bool freeGearCordy2;

		public object Clone()
		{
			Data data = new Data();
			data.sync_emergencyBoosters = (SyncedInt)sync_emergencyBoosters.Clone();
			data.sync_bumperBooster = (SyncedInt)sync_bumperBooster.Clone();
			data.sync_bumperBlaster = (SyncedInt)sync_bumperBlaster.Clone();
			data.magneticTouch = magneticTouch;
			data.voltMagneticTouch = voltMagneticTouch;
			data.voltPowerUp = voltPowerUp;
			data.voltTokens = voltTokens;
			data.doubleGear = doubleGear;
			data.previousFullGame = previousFullGame;
			data.likeUsOnFacebook = likeUsOnFacebook;
			data.freeGearCordy = freeGearCordy;
			data.freeGearCordy2 = freeGearCordy2;
			data.freeGearSleepyJack = freeGearSleepyJack;
			data.hat = hat;
			data.color = color;
			if (hats == null)
			{
				data.hats = null;
			}
			else
			{
				data.hats = new string[hats.Length];
				for (int i = 0; i < hats.Length; i++)
				{
					data.hats[i] = hats[i];
				}
			}
			if (colors == null)
			{
				data.colors = null;
			}
			else
			{
				data.colors = new string[colors.Length];
				for (int j = 0; j < colors.Length; j++)
				{
					data.colors[j] = colors[j];
				}
			}
			return data;
		}
	}

	[Serializable]
	public class AssetMapEntry
	{
		public string name;

		public UnityEngine.Object asset;
	}

	private const string URL = "http://cordygame.appspot.com/cordysky";

	private const string PID = "com.silvertree.cordysky.fullgame";

	public const string KEY = "PurchasedData";

	public const string KEY_GEAR = "PurchasedDataGear";

	public const string KEY_PRICE_LIST = "PriceList";

	public const string KEY_RESTORE = "RestoreCount";

	private const float kPurchaseTimeoutSeconds = 60f;

	public ItemData[] DB;

	[NonSerialized]
	public ItemData[] gearDB;

	[NonSerialized]
	public ItemData[] powerUpDB;

	[NonSerialized]
	public ItemData[] costumeDB;

	[NonSerialized]
	public ItemData[] colorDB;

	public float lvl0MagnetScale;

	public float lvl1MagnetScale = 1f;

	public float lvl2MagnetScale = 3f;

	public float lvl3MagnetScale = 6f;

	public float lvl0VoltMagnetScale;

	public float lvl1VoltMagnetScale = 1f;

	public float lvl2VoltMagnetScale = 3f;

	public float lvl3VoltMagnetScale = 6f;

	public int lvl0VoltToken;

	public int lvl1VoltToken = 1;

	public int lvl2VoltToken = 5;

	public int lvl3VoltToken = 10;

	public float lvl0VoltMeters = 25f;

	public float lvl1VoltMeters = 50f;

	public float lvl2VoltMeters = 75f;

	public float lvl3VoltMeters = 100f;

	public float maxVoltGearCap = 500f;

	public float boostGearsEatenPerMeter = 2f;

	public float emergencyMeters = 25f;

	public float startBumperBoostMeters = 250f;

	public float startBumperBlastMeters = 500f;

	public int previousPurchaseGiveAwayGears = 40000;

	public AssetMapEntry[] assetMap;

	[NonSerialized]
	public Dictionary<string, UnityEngine.Object> assetMapMap;

	private int mPause;

	private string mCurrentPID = string.Empty;

	private State mState;

	private Dictionary<string, string> mHatDict = new Dictionary<string, string>();

	private Dictionary<string, string> mColorDict = new Dictionary<string, string>();

	private Dictionary<string, ItemData> mItemDict = new Dictionary<string, ItemData>();

	public Data savedData;

	public GearData savedGearData;

	private bool mIsReady;

	private bool mIsAnnouncing;

	private static Purchase sInst;

	public static Purchase Inst
	{
		get
		{
			if (sInst == null)
			{
				BillingMgr.Inst.Dummy();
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

	public bool hasPurchasedAnything
	{
		get
		{
			return savedData.hasPurchasedAnything;
		}
		set
		{
			savedData.hasPurchasedAnything = value;
		}
	}

	public int timesPurchased
	{
		get
		{
			return savedData.timesPurchased;
		}
		set
		{
			savedData.timesPurchased = value;
		}
	}

	public int moneySpent
	{
		get
		{
			return savedData.moneySpent;
		}
		set
		{
			savedData.moneySpent = value;
		}
	}

	public bool DidLikeUsOnFacebook
	{
		get
		{
			return savedData.likeUsOnFacebook;
		}
		set
		{
			savedData.likeUsOnFacebook = value;
			Save();
		}
	}

	public bool DidGetFreeGearCordy2
	{
		get
		{
			return savedData.freeGearCordy2;
		}
		set
		{
			savedData.freeGearCordy2 = value;
			Save();
		}
	}

	public bool DidGetFreeGearCordy
	{
		get
		{
			return savedData.freeGearCordy;
		}
		set
		{
			savedData.freeGearCordy = value;
			Save();
		}
	}

	public bool DidGetFreeGearSleepyJack
	{
		get
		{
			return savedData.freeGearSleepyJack;
		}
		set
		{
			savedData.freeGearSleepyJack = value;
			Save();
		}
	}

	public string CurrentHat
	{
		get
		{
			return savedData.hat;
		}
		set
		{
			savedData.hat = value;
			ApplyHat();
			Save();
		}
	}

	public string CurrentColor
	{
		get
		{
			return savedData.color;
		}
		set
		{
			savedData.color = value;
			ApplyColor();
			Save();
		}
	}

	public Level MagneticTouch
	{
		get
		{
			return savedData.magneticTouch;
		}
		set
		{
			savedData.magneticTouch = value;
			Save();
		}
	}

	public Level VoltMagneticTouch
	{
		get
		{
			return savedData.voltMagneticTouch;
		}
		set
		{
			savedData.voltMagneticTouch = value;
			Save();
		}
	}

	public Level VoltPowerUp
	{
		get
		{
			return savedData.voltPowerUp;
		}
		set
		{
			savedData.voltPowerUp = value;
			Save();
		}
	}

	public Level VoltToken
	{
		get
		{
			return savedData.voltTokens;
		}
		set
		{
			savedData.voltTokens = value;
			Save();
		}
	}

	public int EmergencyBoosters
	{
		get
		{
			return savedData.sync_emergencyBoosters.current;
		}
		set
		{
			savedData.sync_emergencyBoosters.current = value;
			Save();
		}
	}

	public int BumperBooster
	{
		get
		{
			return savedData.sync_bumperBooster.current;
		}
		set
		{
			savedData.sync_bumperBooster.current = value;
			Save();
		}
	}

	public int BumperBlaster
	{
		get
		{
			return savedData.sync_bumperBlaster.current;
		}
		set
		{
			savedData.sync_bumperBlaster.current = value;
			Save();
		}
	}

	public float MagneticScale
	{
		get
		{
			if (savedData.magneticTouch == Level.lvl1)
			{
				return lvl1MagnetScale;
			}
			if (savedData.magneticTouch == Level.lvl2)
			{
				return lvl2MagnetScale;
			}
			if (savedData.magneticTouch == Level.lvl3)
			{
				return lvl3MagnetScale;
			}
			return lvl0MagnetScale;
		}
	}

	public float VoltMagneticScale
	{
		get
		{
			if (savedData.voltMagneticTouch == Level.lvl1)
			{
				return lvl1VoltMagnetScale;
			}
			if (savedData.voltMagneticTouch == Level.lvl2)
			{
				return lvl2VoltMagnetScale;
			}
			if (savedData.voltMagneticTouch == Level.lvl3)
			{
				return lvl3VoltMagnetScale;
			}
			return lvl0VoltMagnetScale;
		}
	}

	public float VoltMeters
	{
		get
		{
			if (savedData.voltPowerUp == Level.lvl1)
			{
				return lvl1VoltMeters;
			}
			if (savedData.voltPowerUp == Level.lvl2)
			{
				return lvl2VoltMeters;
			}
			if (savedData.voltPowerUp == Level.lvl3)
			{
				return lvl3VoltMeters;
			}
			return lvl0VoltMeters;
		}
	}

	public int VoltInitialTokenCount
	{
		get
		{
			if (savedData.voltTokens == Level.lvl1)
			{
				return lvl1VoltToken;
			}
			if (savedData.voltTokens == Level.lvl2)
			{
				return lvl2VoltToken;
			}
			if (savedData.voltTokens == Level.lvl3)
			{
				return lvl3VoltToken;
			}
			return lvl0VoltToken;
		}
	}

	public int gearCount
	{
		get
		{
			if (savedData != null)
			{
				return savedGearData.sync_gearCount.current;
			}
			return 0;
		}
	}

	public int lifetimeGearCount
	{
		get
		{
			if (savedData != null)
			{
				return savedGearData.sync_lifetimeGearCount.current;
			}
			return 0;
		}
	}

	public event Delegates.Action<int, bool> onEarnedGears;

	public event Delegates.Action<int, bool> onEarnSessionGear;

	public bool IsReady()
	{
		return mIsReady;
	}

	public bool HasCostume(string id)
	{
		if (mHatDict.ContainsKey(id) || mColorDict.ContainsKey(id))
		{
			return true;
		}
		return false;
	}

	public void BuyHat(string id)
	{
		if (!mHatDict.ContainsKey(id))
		{
			mHatDict.Add(id, id);
		}
	}

	public void BuyColor(string id)
	{
		if (!mColorDict.ContainsKey(id))
		{
			mColorDict.Add(id, id);
		}
	}

	public bool IsPreviouslyPurchased()
	{
		return savedData.previousFullGame;
	}

	public bool IsDoubleGearPurchased()
	{
		return savedData.doubleGear;
	}

	public int EarnGears(int count, bool doNotUseDouble, bool doNotCountForAchievement, bool doNotCountSession, bool doNotCountAnalytics)
	{
		if (savedData.doubleGear && !doNotUseDouble && count > 0)
		{
			count *= 2;
		}
		if (!doNotCountAnalytics && (bool)FlurryHelper.Inst)
		{
			FlurryHelper.Inst.savedData.gearCountLifetime += count;
		}
		int current = savedGearData.sync_gearCount.current;
		savedGearData.sync_gearCount.current += count;
		if (count > 0 && count < 20000 && !doNotCountSession)
		{
			savedGearData.sync_lifetimeGearCount.current += count;
			CordyStatus.Inst.sessionGearCount += count;
		}
		if (savedGearData.sync_gearCount.current < 0)
		{
			savedGearData.sync_gearCount.current = 0;
		}
		if (savedGearData.sync_gearCount.current != current)
		{
			if (onEarnedGears != null)
			{
				onEarnedGears(savedGearData.sync_gearCount.current, doNotCountForAchievement);
			}
			if (onEarnSessionGear != null)
			{
				onEarnSessionGear(CordyStatus.Inst.sessionGearCount, doNotCountForAchievement);
			}
		}
		SaveGear();
		return savedGearData.sync_gearCount.current - current;
	}

	public void SpendMoney(int amount)
	{
		savedData.moneySpent += amount;
	}

	public void PauseNotification(bool pause)
	{
		if (pause)
		{
			mPause++;
			return;
		}
		mPause--;
		if (mPause < 0)
		{
			Debug.LogError("pause/unpause mismatch");
			mPause = 0;
		}
	}

	public void BuyFullGame(bool showDialog, Delegates.Action<bool> onResult)
	{
		UpdateMgr.Inst.StartSequence(base.gameObject, _BuyItem(showDialog, "com.silvertree.cordysky.fullgame", onResult), SequenceType.RealTime);
	}

	public void Buy(string id, Delegates.Action<bool> onResult)
	{
		UpdateMgr.Inst.StartSequence(base.gameObject, _BuyItem(false, id, onResult), SequenceType.RealTime);
	}

	public void RestoreTransaction(Delegates.Action<bool> onResult)
	{
		UpdateMgr.Inst.StartSequence(base.gameObject, _RestoreTransaction(onResult), SequenceType.RealTime);
	}

	private void Awake()
	{
		if (sInst == null)
		{
			sInst = this;
			List<ItemData> list = new List<ItemData>();
			List<ItemData> list2 = new List<ItemData>();
			List<ItemData> list3 = new List<ItemData>();
			List<ItemData> list4 = new List<ItemData>();
			ItemData itemData = null;
			ItemData itemData2 = null;
			ItemData itemData3 = null;
			ItemData itemData4 = null;
			ItemData itemData5 = null;
			ItemData itemData6 = null;
			ItemData itemData7 = null;
			ItemData itemData8 = null;
			ItemData itemData9 = null;
			for (int i = 0; i < DB.Length; i++)
			{
				mItemDict.Add(DB[i].ID, DB[i]);
				if (DB[i].Category == ItemCategory.Gear)
				{
					if (DB[i].SubCategory == ItemSubCategory.DoubleGear)
					{
						if (DB[i].Amount == 1)
						{
							itemData5 = DB[i];
							list.Add(DB[i]);
							continue;
						}
						ItemData itemData10 = itemData5;
						while (itemData10.NextLevel != null)
						{
							itemData10 = itemData10.NextLevel;
						}
						itemData10.NextLevel = DB[i];
					}
					else if (DB[i].SubCategory == ItemSubCategory.LikeUsOnFacebook)
					{
						if (DB[i].Amount != 0)
						{
							itemData6 = DB[i];
							list.Add(DB[i]);
							continue;
						}
						ItemData itemData11 = itemData6;
						while (itemData11.NextLevel != null)
						{
							itemData11 = itemData11.NextLevel;
						}
						itemData11.NextLevel = DB[i];
					}
					else if (DB[i].SubCategory == ItemSubCategory.FreeGearCordy2)
					{
						if (DB[i].Amount != 0)
						{
							itemData8 = DB[i];
							list.Add(DB[i]);
							continue;
						}
						ItemData itemData12 = itemData8;
						while (itemData12.NextLevel != null)
						{
							itemData12 = itemData12.NextLevel;
						}
						itemData12.NextLevel = DB[i];
					}
					else if (DB[i].SubCategory == ItemSubCategory.FreeGearCordy)
					{
						if (DB[i].Amount != 0)
						{
							itemData7 = DB[i];
							list.Add(DB[i]);
							continue;
						}
						ItemData itemData13 = itemData7;
						while (itemData13.NextLevel != null)
						{
							itemData13 = itemData13.NextLevel;
						}
						itemData13.NextLevel = DB[i];
					}
					else if (DB[i].SubCategory == ItemSubCategory.FreeGearSleepyJack)
					{
						if (DB[i].Amount != 0)
						{
							itemData9 = DB[i];
							list.Add(DB[i]);
							continue;
						}
						ItemData itemData14 = itemData9;
						while (itemData14.NextLevel != null)
						{
							itemData14 = itemData14.NextLevel;
						}
						itemData14.NextLevel = DB[i];
					}
					else
					{
						list.Add(DB[i]);
					}
				}
				else if (DB[i].Category == ItemCategory.PowerUps)
				{
					if (DB[i].SubCategory == ItemSubCategory.Magnet)
					{
						if (DB[i].Amount == 1)
						{
							itemData = DB[i];
							list2.Add(DB[i]);
							continue;
						}
						ItemData itemData15 = itemData;
						while (itemData15.NextLevel != null)
						{
							itemData15 = itemData15.NextLevel;
						}
						itemData15.NextLevel = DB[i];
					}
					else if (DB[i].SubCategory == ItemSubCategory.VoltMagnet)
					{
						if (DB[i].Amount == 1)
						{
							itemData4 = DB[i];
							list2.Add(DB[i]);
							continue;
						}
						ItemData itemData16 = itemData4;
						while (itemData16.NextLevel != null)
						{
							itemData16 = itemData16.NextLevel;
						}
						itemData16.NextLevel = DB[i];
					}
					else if (DB[i].SubCategory == ItemSubCategory.VoltPowerUp)
					{
						if (DB[i].Amount == 1)
						{
							itemData2 = DB[i];
							list2.Add(DB[i]);
							continue;
						}
						ItemData itemData17 = itemData2;
						while (itemData17.NextLevel != null)
						{
							itemData17 = itemData17.NextLevel;
						}
						itemData17.NextLevel = DB[i];
					}
					else if (DB[i].SubCategory == ItemSubCategory.VoltTokenUpgrade)
					{
						if (DB[i].Amount == 1)
						{
							itemData3 = DB[i];
							list2.Add(DB[i]);
							continue;
						}
						ItemData itemData18 = itemData3;
						while (itemData18.NextLevel != null)
						{
							itemData18 = itemData18.NextLevel;
						}
						itemData18.NextLevel = DB[i];
					}
					else
					{
						list2.Add(DB[i]);
					}
				}
				else if (DB[i].Category == ItemCategory.Outfits)
				{
					if (DB[i].SubCategory == ItemSubCategory.Color)
					{
						list4.Add(DB[i]);
					}
					else
					{
						list3.Add(DB[i]);
					}
				}
			}
			gearDB = list.ToArray();
			powerUpDB = list2.ToArray();
			costumeDB = list3.ToArray();
			colorDB = list4.ToArray();
			assetMapMap = new Dictionary<string, UnityEngine.Object>();
			AssetMapEntry[] array = assetMap;
			foreach (AssetMapEntry assetMapEntry in array)
			{
				assetMapMap[assetMapEntry.name] = assetMapEntry.asset;
			}
			assetMap = null;
		}
		else
		{
			Debug.LogError("There multiple Purchase object");
		}
	}

	public void CheckPreviousPurchase()
	{
		int num = GamePrefs.Get("RestoreCount", 3);
		if (!savedData.previousFullGame && num > 0 && Application.internetReachability != NetworkReachability.NotReachable && BillingMgr.Inst.GetStatus == BillingMgr.Status.SUPPORTED && BillingMgr.Inst.RestoreTransactions())
		{
			num--;
			GamePrefs.Set("RestoreCount", num);
		}
	}

	private IEnumerator Start()
	{
		yield return null;
		savedData = GamePrefs.Get("PurchasedData", new Data());
		savedGearData = GamePrefs.Get("PurchasedDataGear", new GearData());
		if (hasPurchasedAnything && savedData.moneySpent == 0)
		{
			if (savedGearData.sync_gearCount.current > 500000)
			{
				SpendMoney(999);
			}
			else
			{
				SpendMoney(99);
			}
		}
		mIsReady = true;
		mHatDict = StringArrayToDict(savedData.hats);
		mColorDict = StringArrayToDict(savedData.colors);
		IEnumerator proc = GetPriceList();
		while (proc.MoveNext())
		{
			yield return null;
		}
		ApplyColor();
		ApplyHat();
	}

	private IEnumerator GetPriceList()
	{
		float MAX_WAIT_TIME = 30f;
		WWW www = null;
		try
		{
			www = new WWW("http://cordygame.appspot.com/cordysky");
		}
		catch
		{
		}
		string json = GamePrefs.Get("PriceList", string.Empty);
		if (www != null)
		{
			bool isTimedOut = false;
			float startTime = Time.realtimeSinceStartup;
			while (!www.isDone && www.error == null)
			{
				yield return null;
				float diff = Time.realtimeSinceStartup - startTime;
				if (diff > MAX_WAIT_TIME)
				{
					isTimedOut = true;
					break;
				}
			}
			if (!isTimedOut && www.error == null && www.text != string.Empty && www.text.Length > 0 && www.text[0] == '{')
			{
				GamePrefs.Set("PriceList", www.text);
				GamePrefs.SaveForce();
				json = www.text;
			}
		}
		if (!(json != string.Empty))
		{
			yield break;
		}
		Hashtable root = JSON.JsonDecode(json) as Hashtable;
		foreach (DictionaryEntry next in root)
		{
			string id = (string)next.Key;
			ItemData itemData = null;
			if (!mItemDict.TryGetValue(id, out itemData))
			{
				continue;
			}
			Hashtable contents = (Hashtable)next.Value;
			if (itemData.CurrencyType == ItemCurrencyType.RealMoney)
			{
				string currencyCode = DeviceInfo.GetCurrencyCode();
				string price = string.Empty;
				if (contents.ContainsKey(currencyCode))
				{
					price = (string)contents[currencyCode];
				}
				else if (contents.ContainsKey("USD"))
				{
					price = (string)contents["USD"];
				}
				else
				{
					Debug.LogError("unknown price " + id);
				}
				itemData.RealPrice = price;
			}
			else if (contents.ContainsKey("Value"))
			{
				int gears = -1;
				try
				{
					gears = int.Parse((string)contents["Value"]);
				}
				catch
				{
					Debug.Log("Error Parsing " + id + " =>" + (string)contents["Value"] + "<=");
				}
				if (gears != -1)
				{
					itemData.Price = gears;
				}
			}
			else
			{
				Debug.LogError("missing Value column");
			}
		}
	}

	private void Update()
	{
		if ((mPause != 0 && mState == State.IDLE) || mIsAnnouncing || (Time.timeScale == 0f && mState == State.IDLE))
		{
			return;
		}
		BillingMgr.Result result = null;
		if (!BillingMgr.Inst.GetNextResult(out result))
		{
			return;
		}
		switch (result.mType)
		{
		case BillingMgr.ResultType.PURCHASE_STATE_CHANGED:
			mIsAnnouncing = true;
			UpdateMgr.Inst.StartSequence(base.gameObject, Announce(result), SequenceType.RealTime);
			break;
		case BillingMgr.ResultType.PURCHASE_REQUEST_RECEIVED:
			if (mState == State.WAITING && result.mId == mCurrentPID)
			{
				if (result.mCode == BillingMgr.ResultCode.RESULT_USER_CANCELED)
				{
					mState = State.CANCEL;
				}
				else if (result.mCode == BillingMgr.ResultCode.RESULT_ITEM_ALREADY_OWNED)
				{
					mState = State.ALREADY;
				}
				else if (result.mCode != BillingMgr.ResultCode.RESULT_OK)
				{
					mState = State.FAIL;
				}
			}
			break;
		case BillingMgr.ResultType.RESTORE_REQUEST_RECEIVED:
			break;
		}
	}

	private IEnumerator Announce(BillingMgr.Result result)
	{
		while (NewDialog.IsShowing)
		{
			yield return null;
		}
		if (mState == State.WAITING && result.mId == mCurrentPID)
		{
			if (result.mCode == BillingMgr.ResultCode.PURCHASED)
			{
				mState = State.SUCESS;
			}
			else
			{
				mState = State.FAIL;
			}
		}
		bool confirmedEarly = false;
		if (result.mId == "com.silvertree.cordysky.fullgame")
		{
			if (result.mCode == BillingMgr.ResultCode.PURCHASED && !savedData.previousFullGame)
			{
				EarnGears(previousPurchaseGiveAwayGears, true, true, false, true);
				savedData.previousFullGame = true;
				Save(true);
				NewDialog.Alert(Text.Inst["EARLY_REWARD"], string.Format(Text.Inst["REWARD01"], previousPurchaseGiveAwayGears), Text.Inst["ok"], DialogIcon.Gear);
				while (NewDialog.IsShowing)
				{
					yield return null;
				}
			}
		}
		else
		{
			ItemData item = mItemDict[result.mId];
			if (result.mCode == BillingMgr.ResultCode.PURCHASED)
			{
				if (item.SubCategory == ItemSubCategory.DoubleGear)
				{
					if (!savedData.doubleGear)
					{
						savedData.doubleGear = true;
						Save(true);
						if (!PortCompat.NoInAppPurchases) NewDialog.Alert(Text.Inst["inappTFullGamePurchased"], string.Format(Text.Inst["inappMItemPurchased"], item.Title), Text.Inst["ok"], DialogIcon.Gear);
						while (NewDialog.IsShowing)
						{
							yield return null;
						}
					}
				}
				else if (item.SubCategory == ItemSubCategory.GearPack)
				{
					EarnGears(item.Amount, true, false, false, true);
					Save(true);
					BillingMgr.Inst.ConfirmTransaction(result.mTransactionId);
					confirmedEarly = true;
					if (!PortCompat.NoInAppPurchases) NewDialog.Alert(Text.Inst["inappTFullGamePurchased"], string.Format(Text.Inst["inappMItemPurchased"], item.Title), Text.Inst["ok"], DialogIcon.Gear);
					while (NewDialog.IsShowing)
					{
						yield return null;
					}
				}
			}
		}
		if (!confirmedEarly)
		{
			BillingMgr.Inst.ConfirmTransaction(result.mTransactionId);
		}
		mIsAnnouncing = false;
	}

	private IEnumerator _BuyItem(bool showDialog, string pid, Delegates.Action<bool> onResult)
	{
		bool confirm = false;
		if (showDialog)
		{
			NewDialog.Confirm(Text.Inst["inappTBuyGame"], Text.Inst["inappMBuyGame"], Text.Inst["yes"], Text.Inst["no"], DialogIcon.Gear, (bool aconfirm) =>
			{
				confirm = aconfirm;
			});
		}
		else
		{
			confirm = true;
		}
		while (NewDialog.IsShowing)
		{
			yield return null;
		}
		if (!confirm)
		{
			if (onResult != null)
			{
				onResult(false);
			}
			yield break;
		}
		if (!PortCompat.NoInAppPurchases && Options.Inst != null && !Options.Inst.purchaseEnabled)
		{
			NewDialog.Alert(Text.Inst["inappTPurchaeTitle"], Text.Inst["inappMInAppDisabled"], Text.Inst["ok"], DialogIcon.Alert);
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			if (onResult != null)
			{
				onResult(false);
			}
			yield break;
		}
		if (!PortCompat.NoInAppPurchases && Application.internetReachability == NetworkReachability.NotReachable)
		{
			NewDialog.Alert(Text.Inst["inappTNoNetwork"], Text.Inst["inappMNoNetwork"], Text.Inst["ok"], DialogIcon.Alert);
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			if (onResult != null)
			{
				onResult(false);
			}
			yield break;
		}
		if (BillingMgr.Inst.GetStatus != BillingMgr.Status.SUPPORTED)
		{
			NewDialog.Alert(Text.Inst["inappTFullGameFailed"], Text.Inst["inappMInAppNotSupported"], Text.Inst["ok"], DialogIcon.Alert);
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			if (onResult != null)
			{
				onResult(false);
			}
			yield break;
		}
		NewDialog.EnableSpinner(true);
		mState = State.WAITING;
		mCurrentPID = pid;
		if (!BillingMgr.Inst.RequestPurchase(pid))
		{
			if (onResult != null)
			{
				onResult(false);
			}
			NewDialog.EnableSpinner(false);
			mState = State.IDLE;
			mCurrentPID = string.Empty;
			yield break;
		}
		for (float time = 0f; time < 60f; time += RealTime.DeltaTime)
		{
			if (mState != State.WAITING)
			{
				break;
			}
			yield return null;
		}
		mCurrentPID = string.Empty;
		NewDialog.EnableSpinner(false);
		while (NewDialog.IsShowing)
		{
			yield return null;
		}
		if (mState == State.SUCESS)
		{
			if (onResult != null)
			{
				onResult(true);
			}
		}
		else if (mState == State.ALREADY)
		{
			if (onResult != null)
			{
				onResult(true);
			}
		}
		else if (mState == State.CANCEL)
		{
			NewDialog.Alert(Text.Inst["inappTCanceled"], Text.Inst["inappMCanceled"], Text.Inst["ok"], DialogIcon.None);
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			if (onResult != null)
			{
				onResult(false);
			}
		}
		else
		{
			NewDialog.Alert(Text.Inst["inappTFullGameFailed"], Text.Inst["inappMFullGameFailed"], Text.Inst["ok"], DialogIcon.Alert);
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			if (onResult != null)
			{
				onResult(false);
			}
		}
		mState = State.IDLE;
	}

	public IEnumerator _RestoreTransaction(Delegates.Action<bool> onResult)
	{
		if (!PortCompat.NoInAppPurchases && Options.Inst != null && !Options.Inst.purchaseEnabled)
		{
			NewDialog.Alert(Text.Inst["inappTPurchaeTitle"], Text.Inst["inappMInAppDisabled"], Text.Inst["ok"], DialogIcon.Alert);
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			if (onResult != null)
			{
				onResult(false);
			}
		}
		else if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			NewDialog.Alert(Text.Inst["inappTNoNetwork"], Text.Inst["inappMNoNetwork"], Text.Inst["ok"], DialogIcon.Alert);
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			if (onResult != null)
			{
				onResult(false);
			}
		}
		else if (BillingMgr.Inst.GetStatus != BillingMgr.Status.SUPPORTED)
		{
			NewDialog.Alert(Text.Inst["inappTFullGameFailed"], Text.Inst["inappMInAppNotSupported"], Text.Inst["ok"], DialogIcon.Alert);
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			if (onResult != null)
			{
				onResult(false);
			}
		}
		else if (BillingMgr.Inst.RestoreTransactions())
		{
			NewDialog.EnableSpinner(true);
			yield return null;
			float time = 0f;
			float start = Time.realtimeSinceStartup;
			while (BillingMgr.Inst.RestoreCount == 0 && time < 15f)
			{
				yield return null;
				time = Time.realtimeSinceStartup - start;
			}
			start = Time.realtimeSinceStartup;
			time = 0f;
			while (time < 3f || BillingMgr.Inst.GetResultCount() > 0)
			{
				yield return null;
				time = Time.realtimeSinceStartup - start;
			}
			while (NewDialog.IsShowing)
			{
				yield return null;
			}
			NewDialog.EnableSpinner(false);
			if (BillingMgr.Inst.RestoreCount == 0)
			{
				NewDialog.Alert(Text.Inst["inappTPurchaeTitle"], Text.Inst["inappMNoPurchaseHistory"], Text.Inst["ok"], DialogIcon.None);
				while (NewDialog.IsShowing)
				{
					yield return null;
				}
				if (onResult != null)
				{
					onResult(false);
				}
			}
			else if (onResult != null)
			{
				onResult(true);
			}
		}
		else if (onResult != null)
		{
			onResult(false);
		}
	}

	public void SaveGear(bool forceNow = false)
	{
		if (mIsReady)
		{
			GamePrefs.Set("PurchasedDataGear", savedGearData);
			if (forceNow)
			{
				GamePrefs.SaveForce();
			}
		}
	}

	public void Save(bool forceNow = false)
	{
		savedData.hats = StringDictToArray(mHatDict);
		savedData.colors = StringDictToArray(mColorDict);
		if (mIsReady)
		{
			GamePrefs.Set("PurchasedData", savedData);
			SaveGear();
			if (forceNow)
			{
				GamePrefs.SaveForce();
			}
		}
	}

	public static object MergeGear(object l, object s)
	{
		if (l == null)
		{
			return s;
		}
		GearData gearData = l as GearData;
		if (s == null)
		{
			gearData.sync_gearCount.Sync("gear");
			gearData.sync_lifetimeGearCount.Sync("lifegear");
			return l;
		}
		GearData gearData2 = s as GearData;
		gearData.sync_gearCount.Merge("gear", gearData2.sync_gearCount);
		gearData.sync_lifetimeGearCount.Merge("lifeGear", gearData2.sync_lifetimeGearCount);
		return gearData;
	}

	public static object Merge(object l, object s)
	{
		if (l == null)
		{
			return s;
		}
		Data data = l as Data;
		if (s == null)
		{
			data.sync_emergencyBoosters.Sync("emergency");
			data.sync_bumperBooster.Sync("booster");
			data.sync_bumperBlaster.Sync("blaster");
			return l;
		}
		Data data2 = s as Data;
		data.sync_emergencyBoosters.Merge("emergency", data2.sync_emergencyBoosters);
		data.sync_bumperBooster.Merge("booster", data2.sync_bumperBooster);
		data.sync_bumperBlaster.Merge("blaster", data2.sync_bumperBlaster);
		if (data.magneticTouch < data2.magneticTouch)
		{
			data.magneticTouch = data2.magneticTouch;
		}
		if (data.voltMagneticTouch < data2.voltMagneticTouch)
		{
			data.voltMagneticTouch = data2.voltMagneticTouch;
		}
		if (data.voltPowerUp < data2.voltPowerUp)
		{
			data.voltPowerUp = data2.voltPowerUp;
		}
		if (data.voltTokens < data2.voltTokens)
		{
			data.voltTokens = data2.voltTokens;
		}
		if (data2.doubleGear)
		{
			data.doubleGear = data2.doubleGear;
		}
		if (data2.previousFullGame)
		{
			data.previousFullGame = data2.previousFullGame;
		}
		if (data2.likeUsOnFacebook)
		{
			data.likeUsOnFacebook = data2.likeUsOnFacebook;
		}
		if (data2.hasPurchasedAnything)
		{
			data.hasPurchasedAnything = data2.hasPurchasedAnything;
		}
		if (data.timesPurchased < data2.timesPurchased)
		{
			data.timesPurchased = data2.timesPurchased;
		}
		if (data.moneySpent < data2.moneySpent)
		{
			data.moneySpent = data2.moneySpent;
		}
		data.hats = MergeStringArray(data.hats, data2.hats);
		data.colors = MergeStringArray(data.colors, data2.colors);
		return data;
	}

	private static string[] MergeStringArray(string[] local, string[] server)
	{
		if (server == null)
		{
			return local;
		}
		if (local == null)
		{
			return server;
		}
		Dictionary<string, string> dictionary = StringArrayToDict(local);
		for (int i = 0; i < server.Length; i++)
		{
			if (!dictionary.ContainsKey(server[i]))
			{
				dictionary.Add(server[i], server[i]);
			}
		}
		return StringDictToArray(dictionary);
	}

	private static Dictionary<string, string> StringArrayToDict(string[] a)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (a != null)
		{
			for (int i = 0; i < a.Length; i++)
			{
				dictionary.Add(a[i], a[i]);
			}
		}
		return dictionary;
	}

	private static string[] StringDictToArray(Dictionary<string, string> dict)
	{
		string[] array = null;
		int count = dict.Count;
		if (count > 0)
		{
			array = new string[count];
			int num = 0;
			foreach (KeyValuePair<string, string> item in dict)
			{
				array[num] = item.Key;
				num++;
			}
		}
		return array;
	}

	public override string[] GetTexts(Language lang)
	{
		string[] array = new string[DB.Length * 2];
		for (int i = 0; i < DB.Length; i++)
		{
			array[i] = DB[i].GetTitle(lang);
			array[i + DB.Length] = DB[i].GetDescription(lang);
		}
		return array;
	}

	public override void SetDataFromGoogleDoc(object[] data)
	{
		DB = new ItemData[data.Length];
		for (int i = 0; i < DB.Length; i++)
		{
			DB[i] = data[i] as ItemData;
		}
	}

	public override Type GetDataType()
	{
		return typeof(ItemData);
	}

	public ItemData[] GetItemsForCategory(ItemCategory category, ItemSubCategory sub = ItemSubCategory.None)
	{
		switch (category)
		{
		case ItemCategory.Gear:
			return gearDB;
		case ItemCategory.PowerUps:
			return powerUpDB;
		case ItemCategory.Outfits:
			if (sub == ItemSubCategory.Color)
			{
				return colorDB;
			}
			return costumeDB;
		default:
			return null;
		}
	}

	public void ApplyColor()
	{
		UnityEngine.Object value;
		assetMapMap.TryGetValue(savedData.color, out value);
		EquipMgr.Inst.SetMaterial(value as Material);
	}

	public void ApplyHat()
	{
		UnityEngine.Object value;
		assetMapMap.TryGetValue(savedData.hat, out value);
		EquipMgr.Inst.SetProp(value as GameObject);
	}

	public ItemData GetMagneticTouchLevel1Info()
	{
		ItemData[] array = powerUpDB;
		foreach (ItemData itemData in array)
		{
			if (itemData.SubCategory == ItemSubCategory.Magnet && itemData.Amount == 1)
			{
				return itemData;
			}
		}
		return null;
	}

	public bool CanBuyMagneticTouchLevel1()
	{
		if (MagneticTouch == Level.None)
		{
			ItemData magneticTouchLevel1Info = GetMagneticTouchLevel1Info();
			if (magneticTouchLevel1Info != null && gearCount >= magneticTouchLevel1Info.Price)
			{
				return true;
			}
		}
		return false;
	}
}
