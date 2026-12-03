using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Purchase : LocalizableText
{
	[Serializable]
	public class ItemData
	{
		public string ID;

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

		public string TitleRussian;   // port

		public string DescriptionRussian;   // port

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
		public bool previousFullGame;

		public bool likeUsOnFacebook;

		public bool hasPurchasedAnything;

		public int timesPurchased;

		public int moneySpent;

		public string equippedCostumeID = string.Empty;

		public string equippedCostumeSubID = string.Empty;

		public string equippedColorID = string.Empty;

		public string equippedColorSubID = string.Empty;

		public string[] purchases;

		public object Clone()
		{
			Data data = new Data();
			data.previousFullGame = previousFullGame;
			data.likeUsOnFacebook = likeUsOnFacebook;
			data.equippedCostumeID = equippedCostumeID;
			data.equippedCostumeSubID = equippedCostumeSubID;
			data.equippedColorID = equippedColorID;
			data.equippedColorSubID = equippedColorSubID;
			if (purchases == null)
			{
				data.purchases = null;
			}
			else
			{
				data.purchases = new string[purchases.Length];
				for (int i = 0; i < purchases.Length; i++)
				{
					data.purchases[i] = purchases[i];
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

	private const string URL = "http://cordygame.appspot.com/cordy2";

	public const string PID_PREFIX = "";

	public const string PID = "fullgame";

	public const string KEY = "PurchasedData";

	public const string KEY_GEAR = "PurchasedDataGear";

	public const string KEY_PRICE_LIST = "PriceList";

	public const string KEY_RESTORE = "RestoreCount";

	private const float kPurchaseTimeoutSeconds = 60f;

	private const string IOS_SUFFIX = "";

	public ItemData[] DB;

	public AssetMapEntry[] assetMap;

	[NonSerialized]
	public Dictionary<string, UnityEngine.Object> assetMapMap;

	private int mPause;

	private string mCurrentPID = string.Empty;

	private State mState;

	private Dictionary<string, string> mPurchasesDict = new Dictionary<string, string>();

	private Dictionary<string, ItemData> mItemDataDict = new Dictionary<string, ItemData>();

	public Data savedData;

	public GearData savedGearData;

	private bool mIsReady;

	private bool mIsAnnouncing;

	private bool mIsDummy;

	private static Purchase sInst;

	private bool announceDeadlockHack;

	public Dictionary<string, string>.KeyCollection OwnedPurchases
	{
		get
		{
			return mPurchasesDict.Keys;
		}
	}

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
			return true;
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

	public ItemData this[string key]
	{
		get
		{
			ItemData value;
			mItemDataDict.TryGetValue(key, out value);
			return value;
		}
	}

	public event Delegates.Action<int, bool> onEarnedGears;

	public event Delegates.Action<int, bool> onEarnSessionGear;

	public void Dummy()
	{
		mIsDummy = true;
	}

	public bool IsReady()
	{
		return mIsReady;
	}

	public bool HasPurchase(string id)
	{
		return true;
	}

	public void BuyPurchase(string id)
	{
		if (!mPurchasesDict.ContainsKey(id))
		{
			mPurchasesDict.Add(id, id);
		}
	}

	public bool IsPreviouslyPurchased()
	{
		return true;
	}

	public bool HasPurchasedCostume()
	{
		if (savedData != null && savedData.purchases != null)
		{
			string[] purchases = savedData.purchases;
			foreach (string text in purchases)
			{
				if (text != "fullgame")
				{
					return true;
				}
			}
		}
		return false;
	}

	public int EarnGears(int count, bool doNotUseDouble, bool doNotCountForAchievement, bool doNotCountSession, bool doNotCountAnalytics)
	{
		if (!doNotCountAnalytics && (bool)FlurryHelper.Inst)
		{
			FlurryHelper.Inst.savedData.gearCountLifetime += count;
		}
		int current = savedGearData.sync_gearCount.current;
		savedGearData.sync_gearCount.current += count;
		if (count > 0 && count < 20000 && !doNotCountSession)
		{
			savedGearData.sync_lifetimeGearCount.current += count;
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
				onEarnSessionGear(GameStatus.Inst.gearCount, doNotCountForAchievement);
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
		UpdateMgr.Inst.StartSequence(base.gameObject, _BuyItem(showDialog, "fullgame", onResult), SequenceType.RealTime);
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
		}
		else
		{
			if (!sInst.mIsDummy)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			mPause = sInst.mPause;
			mCurrentPID = sInst.mCurrentPID;
			mState = sInst.mState;
			UnityEngine.Object.Destroy(sInst.gameObject);
			sInst = this;
		}
		if (DB == null)
		{
			DB = new ItemData[0];
		}
		if (assetMap == null)
		{
			assetMap = new AssetMapEntry[0];
		}
		for (int i = 0; i < DB.Length; i++)
		{
			mItemDataDict.Add(DB[i].ID, DB[i]);
		}
		assetMapMap = new Dictionary<string, UnityEngine.Object>();
		AssetMapEntry[] array = assetMap;
		foreach (AssetMapEntry assetMapEntry in array)
		{
			assetMapMap[assetMapEntry.name] = assetMapEntry.asset;
		}
		assetMap = null;
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	public void CheckPreviousPurchase()
	{
		if (Application.internetReachability != NetworkReachability.NotReachable && BillingMgr.Inst.GetStatus == BillingMgr.Status.SUPPORTED && !BillingMgr.Inst.RestoreTransactions())
		{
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
		mPurchasesDict = StringArrayToDict(savedData.purchases);
		IEnumerator proc = GetPriceList();
		while (proc.MoveNext())
		{
			yield return null;
		}
		ApplyEquipped();
	}

	private IEnumerator GetPriceList()
	{
		float MAX_WAIT_TIME = 30f;
		WWW www = null;
		try
		{
			www = new WWW("http://cordygame.appspot.com/cordy2");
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
			if (mItemDataDict.TryGetValue(id, out itemData))
			{
				Hashtable contents = (Hashtable)next.Value;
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
				int priceInCents = 0;
				string priceInString = contents["Value"] as string;
				if (int.TryParse(priceInString, out priceInCents))
				{
					itemData.Price = priceInCents;
				}
				else
				{
					itemData.Price = -1;
				}
			}
		}
	}

	private void Update()
	{
		if ((mIsAnnouncing && !announceDeadlockHack) || !UpdateMgr.Inst || !BillingMgr.InstExists)
		{
			return;
		}
		BillingMgr.Result result = null;
		if (!BillingMgr.Inst.GetNextResult(out result) || result == null)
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
		if (result.mId == "fullgame")
		{
			if (result.mCode == BillingMgr.ResultCode.PURCHASED && !savedData.previousFullGame)
			{
				savedData.previousFullGame = true;
				Save(true);
				announceDeadlockHack = true;
				while ((mPause != 0 && mState == State.IDLE) || (Time.timeScale == 0f && mState == State.IDLE))
				{
					yield return null;
				}
				announceDeadlockHack = false;
				NewDialog.Alert(Text.Inst["inappTFullGamePurchased"], Text.Inst["inappMFullGamePurchased"], Text.Inst["ok"], DialogIcon.Gear);
				while (NewDialog.IsShowing)
				{
					yield return null;
				}
			}
		}
		else if (result.mCode == BillingMgr.ResultCode.PURCHASED)
		{
			string id = result.mId;
			if (string.Empty.Length != 0 && id.StartsWith(string.Empty))
			{
				id = id.Substring(string.Empty.Length);
			}
			BuyPurchase(id);
		}
		BillingMgr.Inst.ConfirmTransaction(result.mTransactionId);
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
			decimal priceInUSD = 0m;
			string strippedPid = pid.Replace("com.silvertree.cordy2.", string.Empty);
			if (mItemDataDict.ContainsKey(strippedPid))
			{
				ItemData itemData = mItemDataDict[strippedPid];
				priceInUSD = (decimal)itemData.Price * 0.01m;
			}
			if (priceInUSD == 0m && "fullgame".Contains(strippedPid))
			{
				priceInUSD = 4.99m;
			}
			AppboyMgr.LogPurchase(pid, "USD", priceInUSD);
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
		if (savedData == null)
		{
			return;
		}
		savedData.purchases = StringDictToArray(mPurchasesDict);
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
			return l;
		}
		Data data2 = s as Data;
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
		data.purchases = MergeStringArray(data.purchases, data2.purchases);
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

	public void NotifyEquippedCostume(string id, string subId)
	{
		savedData.equippedCostumeID = id;
		savedData.equippedCostumeSubID = subId;
		Save();
	}

	public void NotifyEquippedColor(string id, string subId)
	{
		savedData.equippedColorID = id;
		savedData.equippedColorSubID = subId;
		Save();
	}

	public void ApplyEquipped()
	{
		StoreUI2.Inst.EquipByIds(savedData.equippedColorID, savedData.equippedColorSubID);
		StoreUI2.Inst.EquipByIds(savedData.equippedCostumeID, savedData.equippedCostumeSubID);
	}

	public string GetTitle(string ID)
	{
		ItemData itemData = this[ID];
		if (itemData == null)
		{
			return string.Empty;
		}
		return itemData.GetTitle(Text.Inst.currentLanguage);
	}

	public string GetDescription(string ID)
	{
		ItemData itemData = this[ID];
		if (itemData == null)
		{
			return string.Empty;
		}
		return itemData.GetDescription(Text.Inst.currentLanguage);
	}
}
