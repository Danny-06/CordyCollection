using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Achievement : LocalizableText
{
	public enum State
	{
		Locked = 0,
		Unlocked = 1,
		Popped = 2,
		Reviewed = 3,
		Shared = 4
	}

	public class SavedData : IStorable
	{
		public string ID;

		public State state;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class SavedStats : IStorable
	{
		public int doubleJumpCount;

		public int timedJumpCount;

		public int gearCount;

		public int voltCount;

		public int breakCount;

		public float tiltingMeters;

		public float slidingMeters;

		public float buttonMeters;

		public bool[] tippyLocChecklist = new bool[7];

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	public enum InGameImage
	{
		Special = 0,
		Collection = 1,
		Action = 2,
		Completion = 3
	}

	[Serializable]
	public class Data
	{
		public string ID;

		public string LinkToImage;

		public bool Lite;

		public bool Chrome;

		public int Gears;

		public InGameImage InGameImage;

		public int OpenFeintID;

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

		private State _state;

		public State state
		{
			get
			{
				return _state;
			}
			set
			{
				_state = value;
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

		public void SetFromSavedData(SavedData savedData)
		{
			state = savedData.state;
		}

		public void SetToSavedData(SavedData savedData)
		{
			savedData.ID = ID;
			savedData.state = state;
		}
	}

	private const string DEFAULT_URL = "http://www.silvertreemedia.com/games/";

	public const string KEY = "AchivementSavedData";

	public const string STATS_KEY = "AchivementSavedStats";

	public const string LAST_ASKED_KEY = "AchivementSavedDatamLastAsked";

	public const string GC_ACHIEVEMENT_PREFIX = "com.silvertree.cordy2.achievements.";

	public const int TOTAL_TIPPY_LOCATIONS = 7;

	private const float DELAY = 3f;

	private const int DAY_INTERVAL = 1;

	private const int GEAR_TIME_COUNT = 25;

	public Anim popUpPrefab;

	public Anim iconPrefab;

	public Data[] DB;

	private static Achievement sInst;

	public static bool isReady;

	private Dictionary<string, Data> mDict;

	private List<Data> mPops;

	public List<Data> mPopped;

	private CoroutineHandle mPopHandle;

	public List<string> mCombo;

	private CoroutineHandle mCheckComboHandle;

	private float mDelayTimer;

	private double mLastAsked;

	public SavedStats mStats;

	private int mPause = 1;

	private bool mIsReady;

	private float[] mGearTimes = new float[25];

	private int mGearTimesTail;

	private Anim popAnim;

	private Anim iconsAnim;

	public static Achievement Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("Achievement(Clone)").AddComponent<Achievement>();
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

	public bool MessageShowing
	{
		get
		{
			return mPopHandle != null;
		}
	}

	public void PausePop(bool pause)
	{
		if (pause)
		{
			mPause++;
			return;
		}
		mPause--;
		if (mPause < 0)
		{
			mPause = 0;
		}
	}

	public void Clear()
	{
		for (int i = 0; i < DB.Length; i++)
		{
			DB[i].state = State.Locked;
		}
		Save(true);
		GameCenter.ResetAchievement();
	}

	public bool IsThereAchievement()
	{
		double num = DateTime.Now.ToOADate() - mLastAsked;
		if ((int)num < 1)
		{
			return false;
		}
		for (int i = 0; i < DB.Length; i++)
		{
			if (DB[i].state == State.Popped || DB[i].state == State.Unlocked)
			{
				return true;
			}
		}
		return false;
	}

	public void Unlock(string id)
	{
		Data value;
		if (mDict.TryGetValue(id, out value) && value.state == State.Locked)
		{
			value.state = State.Unlocked;
			Save();
			if (mPops != null)
			{
				mPops.Insert(0, value);
				mPopped.Add(value);
			}
		}
	}

	private void DoubleJumpHandler()
	{
		if (mStats != null)
		{
			mStats.doubleJumpCount++;
			if (mStats.doubleJumpCount == 1)
			{
				Unlock("DoubleJumper");
			}
			if (mStats.doubleJumpCount == 100)
			{
				Unlock("Jumper");
			}
			if (mStats.doubleJumpCount == 1000)
			{
				Unlock("JumpingGenius");
			}
		}
	}

	private void TimedJumpHandler()
	{
		if (mStats != null)
		{
			mStats.timedJumpCount++;
			if (mStats.timedJumpCount == 10)
			{
				Unlock("TimedJumper");
			}
			else if (mStats.timedJumpCount == 100)
			{
				Unlock("BumperJumper");
			}
		}
	}

	private void GearHandler(int count, bool doNotCountForAchievement)
	{
		if (doNotCountForAchievement)
		{
			return;
		}
		if (mStats != null)
		{
			if (mStats.gearCount < 1000000 && count >= 1000000)
			{
				Unlock("Gearllionaire");
			}
			if (mStats.gearCount < 100000 && count >= 100000)
			{
				Unlock("GearGuru");
			}
			if (mStats.gearCount < 10000 && count >= 10000)
			{
				Unlock("GearErDone");
			}
			if (mStats.gearCount < 1000 && count >= 1000)
			{
				Unlock("GearGetter");
			}
			if (mStats.gearCount < 100 && count >= 100)
			{
				Unlock("GearCollector");
			}
			mStats.gearCount = count;
		}
		mGearTimes[mGearTimesTail] = Time.time;
		mGearTimesTail++;
		if (mGearTimesTail >= 25)
		{
			mGearTimesTail = 0;
		}
		if (mGearTimes[mGearTimesTail] >= 0f)
		{
			float num = Time.time - mGearTimes[mGearTimesTail];
			if (num < 25f)
			{
				Unlock("QuickCollector");
			}
		}
	}

	public void BlockBreakingHandler()
	{
		if (MetagameHelper.IsInRegularLevel() && mStats != null)
		{
			Inst.mStats.breakCount++;
			if (mStats.breakCount > 1)
			{
				Inst.Unlock("SmashBot");
			}
			if (mStats.breakCount > 1000)
			{
				Inst.Unlock("WreckinBall");
			}
		}
	}

	public void LevelStart()
	{
		for (int i = 0; i < 25; i++)
		{
			mGearTimes[i] = -1f;
		}
		PausePop(false);
		CordyJump controller = Cordy.Inst.GetController<CordyJump>();
		controller.onDoubleJump += DoubleJumpHandler;
		controller.onJumpAssist += TimedJumpHandler;
		Purchase.Inst.onEarnedGears += GearHandler;
		if (mStats.gearCount >= 100)
		{
			Unlock("GearCollector");
		}
		if (mStats.gearCount >= 1000)
		{
			Unlock("GearGetter");
		}
		if (mStats.gearCount >= 10000)
		{
			Unlock("GearErDone");
		}
		if (mStats.gearCount >= 100000)
		{
			Unlock("GearGuru");
		}
		if (mStats.gearCount >= 1000000)
		{
			Unlock("Gearllionaire");
		}
	}

	public void LevelEnd()
	{
		PausePop(true);
		Save(true);
	}

	private void EventCallback(UnityEngine.Object sender, GameEventType type, string data)
	{
		if (type == GameEventType.Achievement)
		{
			Unlock(data);
		}
	}

	private void HandlePops()
	{
		if (mPops != null && mPops.Count > 0 && mPopHandle == null && Application.loadedLevelName != "Opening")
		{
			Data target = mPops[0];
			mPopHandle = UpdateMgr.Inst.StartSequence(null, DoPop(target), SequenceType.RealTime, true);
		}
	}

	private void Update()
	{
		if (mDelayTimer > 0f)
		{
			mDelayTimer -= Time.deltaTime;
		}
		else if (mPause != 0)
		{
			mDelayTimer = 3f;
		}
		else
		{
			HandlePops();
		}
	}

	private IEnumerator DoPop(Data target)
	{
		if (mPause != 0)
		{
			if (popAnim != null)
			{
				popAnim.EnableRendering(false);
			}
			if (iconsAnim != null)
			{
				iconsAnim.EnableRendering(false);
			}
			mDelayTimer = 3f;
			mPopHandle = null;
			yield break;
		}
		bool addedPop = false;
		if (!popAnim)
		{
			popAnim = SceneHelper.Duplicate(popUpPrefab);
			addedPop = true;
		}
		popAnim.EnableRendering(false);
		if (mPause != 0)
		{
			if (popAnim != null)
			{
				popAnim.EnableRendering(false);
			}
			if (iconsAnim != null)
			{
				iconsAnim.EnableRendering(false);
			}
			mDelayTimer = 3f;
			mPopHandle = null;
			yield break;
		}
		bool addedIcons = false;
		if (!iconsAnim)
		{
			iconsAnim = SceneHelper.Duplicate(iconPrefab);
			addedIcons = true;
		}
		iconsAnim.EnableRendering(false);
		RescaleScreenFX scaler = SceneHelper.FastGetComponentInChildren<RescaleScreenFX>(iconsAnim);
		if (addedIcons)
		{
			scaler.xAnchor = RescaleScreenFX.XAnchor.Center;
			scaler.yAnchor = RescaleScreenFX.YAnchor.FarTop;
			scaler.Apply();
		}
		yield return null;
		if (mPause != 0)
		{
			if (popAnim != null)
			{
				popAnim.EnableRendering(false);
			}
			if (iconsAnim != null)
			{
				iconsAnim.EnableRendering(false);
			}
			mDelayTimer = 3f;
			mPopHandle = null;
			yield break;
		}
		yield return null;
		if (mPause != 0)
		{
			if (popAnim != null)
			{
				popAnim.EnableRendering(false);
			}
			if (iconsAnim != null)
			{
				iconsAnim.EnableRendering(false);
			}
			mDelayTimer = 3f;
			mPopHandle = null;
			yield break;
		}
		popAnim.Batch.GetTextField("txt_achievementYellow").DrawLocalizedText(target.Title);
		if (addedPop)
		{
			popAnim.Batch.GetTextField("txt_achievement").DrawLocalizedText(Text.Inst["AchievementPop"]);
			popAnim.Batch.GetTextField("txt_achievement").transform.localPosition += new Vector3(0f, 16f, 0f);
			popAnim.Batch.GetTextField("txt_achievementYellow").transform.localPosition += new Vector3(0f, 24f, 0f);
		}
		Transform baseT = iconsAnim["base"].transform;
		Transform goT = baseT.Find("Follower");
		GameObject go = ((!goT) ? new GameObject("Follower") : goT.gameObject);
		Follower follower = SceneHelper.GetOrAddComponent<Follower>(go);
		Transform trans = go.transform;
		trans.parent = scaler.transform;
		trans.localPosition = Vector3.zero;
		trans.localRotation = Quaternion.identity;
		trans.localScale = Vector3.one;
		baseT.transform.parent = trans;
		follower.target = popAnim["achievment"].transform;
		follower.offset = new Vector3(-450f, -72f, 0f);
		yield return null;
		yield return null;
		if (mPause != 0)
		{
			if (popAnim != null)
			{
				popAnim.EnableRendering(false);
			}
			if (iconsAnim != null)
			{
				iconsAnim.EnableRendering(false);
			}
			mPopHandle = null;
			yield break;
		}
		popAnim.EnableRendering(true);
		iconsAnim.EnableRendering(true);
		Sprite[] iconSprites = iconsAnim["base"].Sprites;
		for (int i = 0; i < iconSprites.Length; i++)
		{
			if (iconSprites[i].gameObject.name != "base" && iconSprites[i].gameObject.name != target.InGameImage.ToString())
			{
				iconSprites[i].visible = false;
			}
		}
		yield return null;
		popAnim.PlayTrack(0, 1f, LoopType.Clamp);
		iconsAnim.PlayTrack(0, 1f, LoopType.Clamp);
		while (!popAnim.AtEnd)
		{
			yield return null;
		}
		for (float waitTime = 0f; waitTime < 2f; waitTime += RealTime.DeltaTime)
		{
			yield return null;
		}
		if (mPause == 0)
		{
			target.state = State.Popped;
			Save();
			mPops.Remove(target);
		}
		popAnim.PlayTrack(0, -1f, LoopType.Clamp);
		iconsAnim.PlayTrack(0, -1f, LoopType.Clamp);
		while (!popAnim.AtStart)
		{
			yield return null;
		}
		popAnim.EnableRendering(false);
		iconsAnim.EnableRendering(false);
		for (float waitTime = 0f; waitTime < 0.5f; waitTime += RealTime.DeltaTime)
		{
			if (mPause != 0)
			{
				break;
			}
			yield return null;
		}
		mPopHandle = null;
	}

	public void HandleCheckCombo(string enemyName)
	{
		if (MetagameHelper.IsInRegularLevel() && mCombo != null)
		{
			if (mCheckComboHandle == null || mCheckComboHandle.IsDone)
			{
				mCombo.Clear();
				mCombo.Add(enemyName);
				mCheckComboHandle = UpdateMgr.Inst.StartSequence(null, DoCheckCombo(enemyName), SequenceType.RealTime, true);
			}
			else if (mCombo != null)
			{
				mCombo.Add(enemyName);
			}
		}
	}

	public void HandleTippyChecklist(int tippyID)
	{
		if ((tippyID >= 0 || tippyID < 7) && !mStats.tippyLocChecklist[tippyID])
		{
			mStats.tippyLocChecklist[tippyID] = true;
			bool flag = true;
			bool[] tippyLocChecklist = mStats.tippyLocChecklist;
			foreach (bool flag2 in tippyLocChecklist)
			{
				flag &= flag2;
			}
			if (flag)
			{
				Unlock("TippyToes");
			}
		}
	}

	private IEnumerator DoCheckCombo(string enemyName)
	{
		Cordy mCordy = Cordy.Inst;
		while (!(mCordy.CurrentController is CordyWalk))
		{
			CheckAchievementBoogieBounce();
			CheckAchievementBoogieBounder();
			yield return null;
		}
		mCombo.Clear();
	}

	private void CheckAchievementBoogieBounce()
	{
		if (mCombo.Count >= 2)
		{
			Unlock("BoogieBounce");
		}
	}

	private void CheckAchievementBoogieBounder()
	{
		if (mCombo.Count >= 3 && mCombo[mCombo.Count - 1].StartsWith("boogieBee") && mCombo[mCombo.Count - 1] == mCombo[mCombo.Count - 2] && mCombo[mCombo.Count - 1] == mCombo[mCombo.Count - 3])
		{
			Unlock("BoogieBounder");
		}
	}

	private void Awake()
	{
		if (sInst != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		mDict = new Dictionary<string, Data>();
		for (int i = 0; i < DB.Length; i++)
		{
			mDict.Add(DB[i].ID, DB[i]);
		}
		sInst = this;
		isReady = true;
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private IEnumerator Start()
	{
		while (!GamePrefs.sIsLoaded)
		{
			yield return null;
		}
		Load();
		GameCenter.SignIn();
	}

	private void Load()
	{
		mIsReady = true;
		mStats = GamePrefs.Get("AchivementSavedStats", new SavedStats());
		SavedData[] array = GamePrefs.Get<SavedData[]>("AchivementSavedData", null);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Data value;
				if (mDict.TryGetValue(array[i].ID, out value))
				{
					value.SetFromSavedData(array[i]);
				}
			}
		}
		mPops = new List<Data>();
		for (int j = 0; j < DB.Length; j++)
		{
			if (DB[j].state == State.Unlocked)
			{
				mPops.Add(DB[j]);
			}
		}
		mCombo = new List<string>();
		mLastAsked = GamePrefs.Get("AchivementSavedDatamLastAsked", 0.0);
	}

	public static object Merge(object l, object s)
	{
		if (s == null)
		{
			return l;
		}
		if (l == null)
		{
			return s;
		}
		SavedData[] array = l as SavedData[];
		SavedData[] array2 = s as SavedData[];
		Dictionary<string, SavedData> dictionary = new Dictionary<string, SavedData>();
		for (int i = 0; i < array2.Length; i++)
		{
			dictionary[array2[i].ID] = array2[i];
		}
		for (int j = 0; j < array.Length; j++)
		{
			SavedData value = null;
			if (dictionary.TryGetValue(array[j].ID, out value) && value.state > array[j].state)
			{
				array[j].state = value.state;
			}
		}
		return array;
	}

	public void Save(bool saveNow = false)
	{
		if (mIsReady)
		{
			GamePrefs.Set("AchivementSavedStats", mStats);
			SavedData[] array = new SavedData[DB.Length];
			for (int i = 0; i < DB.Length; i++)
			{
				array[i] = new SavedData();
				DB[i].SetToSavedData(array[i]);
			}
			GamePrefs.Set("AchivementSavedData", array);
			GamePrefs.Set("AchivementSavedDatamLastAsked", mLastAsked);
			if (saveNow)
			{
				AutoSaver.SaveNow();
			}
		}
	}

	public void ReUnlockAchieved()
	{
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
		DB = new Data[data.Length];
		for (int i = 0; i < DB.Length; i++)
		{
			DB[i] = data[i] as Data;
		}
	}

	public override Type GetDataType()
	{
		return typeof(Data);
	}
}
