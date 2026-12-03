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

		public float tiltingMeters;

		public float slidingMeters;

		public float buttonMeters;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	public enum InGameImage
	{
		CloseCall = 0,
		CloudsFuelBadge = 1,
		CloudsSpeedster = 2,
		FarFromHome = 3,
		Featherweight = 4,
		FlyingSensei = 5,
		FrequentFlyer = 6,
		GearCollector = 7,
		GearEnthusiast = 8,
		GearHoarder = 9,
		GearMountainBadge = 10,
		GearMountainSpeedster = 11,
		GearPackRat = 12,
		GearSensei = 13,
		GreenArenaBadge = 14,
		GreenArenaSpeedster = 15,
		JumpingAficionado = 16,
		JumpingSensei = 17,
		MagneticFeeling = 18,
		OnwardAndUpward = 19,
		Prestige = 20,
		SatelliteFuelBadge = 21,
		SlidingOnUp = 22,
		SpaceFuelBadge = 23,
		SpaceSpeedster = 24,
		SpeedSensei = 25,
		StratosphereSpeedster = 26,
		SupremeSensei = 27,
		TappingOnUp = 28,
		ThatMagneticTouch = 29,
		TheGreatEscape = 30,
		TiltingOnUp = 31,
		ToTheEndOfTheUniverse = 32,
		UnchartedSpace = 33,
		YourBFF = 34,
		YourNewFriend = 35,
		TimedJump = 36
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

		public string TitleRussian;

		public string DescriptionRussian;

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

	private const float DELAY = 10f;

	private const int DAY_INTERVAL = 1;

	private const int GEAR_TIME_COUNT = 25;

	public Anim popUpPrefab;

	public Anim iconPrefab;

	public Anim gearRewardPrefab;

	public Data[] DB;

	private static Achievement sInst;

	public static bool isReady;

	private Dictionary<string, Data> mDict;

	private List<Data> mPops;

	public List<Data> mPopped;

	private CoroutineHandle mPopHandle;

	private float mDelayTimer;

	private double mLastAsked;

	public SavedStats mStats;

	private int mPause = 1;

	private bool mIsReady;

	private float mLastMaxHeight;

	internal float mAnalyticsHeight;

	internal float mAnalyticsHeight2;

	internal float mAnalyticsHeightTutorial;

	internal float mAnalyticsHeightTutorial2;

	private float[] mGearTimes = new float[25];

	private int mGearTimesTail;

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
			Debug.LogError("Pause/Unpause count mis-match");
			mPause = 0;
		}
	}

	public void Clear()
	{
		for (int i = 0; i < DB.Length; i++)
		{
			DB[i].state = State.Locked;
		}
		Save();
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
			GameCenter.SubmitAchievement(value.ID, 100f);
			Save();
			if (mPops != null)
			{
				mPops.Add(value);
			}
			Analytics.Inst.DoEvent("achievement", "achievement_" + id);
		}
	}

	public void GoalHandler(LevelSection section)
	{
		if (CordyStatus.Inst.levelTime < 0f)
		{
			Debug.LogError("error.... in counting level timex3");
		}
		switch (section)
		{
		case LevelSection.Level_1000:
			Unlock("GreenArenaBadge");
			break;
		case LevelSection.Level_2000:
			Unlock("GearMountainBadge");
			break;
		case LevelSection.Level_3000:
			Unlock("CloudsFuelBadge");
			break;
		case LevelSection.Level_4000:
			Unlock("SatelliteFuelBadge");
			break;
		case LevelSection.Level_5000:
			Unlock("SpaceFuelBadge");
			break;
		}
	}

	private void DoubleJumpHandler()
	{
		if (mStats != null)
		{
			mStats.doubleJumpCount++;
			if (mStats.doubleJumpCount == 1)
			{
				Unlock("MagneticFeeling");
			}
			if (mStats.doubleJumpCount == 100)
			{
				Unlock("JumpingAficionado");
			}
			if (mStats.doubleJumpCount == 1000)
			{
				Unlock("JumpingSensei");
			}
		}
		else
		{
			Debug.LogError("Stats is null");
		}
	}

	private void TimedJumpHandler()
	{
		if (mStats != null)
		{
			mStats.timedJumpCount++;
			if (mStats.timedJumpCount == 25)
			{
				Unlock("TimedJumper");
			}
			else if (mStats.timedJumpCount == 100)
			{
				Unlock("BumperJumper");
			}
		}
		else
		{
			Debug.LogError("Stats is null");
		}
	}

	private void GearHandler(int count, bool doNotCountForAchievemnt)
	{
		if (doNotCountForAchievemnt)
		{
			return;
		}
		if (mStats != null)
		{
			if (mStats.gearCount < 100 && count >= 100)
			{
				Unlock("GearCollector");
			}
			if (mStats.gearCount < 1000 && count >= 1000)
			{
				Unlock("GearEnthusiast");
			}
			if (mStats.gearCount < 10000 && count >= 10000)
			{
				Unlock("GearPackRat");
			}
			if (mStats.gearCount < 100000 && count >= 100000)
			{
				Unlock("GearHoarder");
			}
			if (mStats.gearCount < 1000000 && count >= 1000000)
			{
				Unlock("GearSensei");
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
			if (num < 5f)
			{
				Unlock("ThatMagneticTouch");
			}
		}
	}

	private void BoostStartHandler()
	{
		if (!Volt.Inst.Emergency && mStats != null)
		{
			mStats.voltCount++;
			if (mStats.voltCount == 1)
			{
				Unlock("YourNewFriend");
			}
			else if (mStats.voltCount == 100)
			{
				Unlock("YourBFF");
			}
			if (Cordy.Inst.IsDying)
			{
				Unlock("CloseCall");
			}
		}
	}

	private void HeightChangeHandler(float newHeight)
	{
		if (mStats != null && newHeight > mLastMaxHeight)
		{
			float num = newHeight - mLastMaxHeight;
			if (Options.Inst.controlScheme == ControlScheme.VirtualGamePad)
			{
				mStats.buttonMeters += num;
				if (mStats.buttonMeters >= 1500f)
				{
					Unlock("TappingOnUp");
				}
			}
			else if (Options.Inst.controlScheme == ControlScheme.TouchSlide)
			{
				mStats.slidingMeters += num;
				if (mStats.slidingMeters >= 1500f)
				{
					Unlock("SlidingOnUp");
				}
			}
			else if (Options.Inst.controlScheme == ControlScheme.Accelerometer)
			{
				mStats.tiltingMeters += num;
				if (mStats.tiltingMeters >= 1500f)
				{
					Unlock("TiltingOnUp");
				}
			}
			if (mLastMaxHeight < 5100f && 5100f <= newHeight)
			{
				Unlock("OnwardAndUpward");
			}
			if (mLastMaxHeight < 10000f && 10000f <= newHeight)
			{
				Unlock("UnchartedSpace");
			}
			if (mLastMaxHeight < 100000f && 100000f <= newHeight)
			{
				Unlock("FarFromHome");
			}
			if (mLastMaxHeight < 1000000f && 1000000f <= newHeight)
			{
				Unlock("ToTheEndOfTheUniverse");
			}
			mLastMaxHeight = newHeight;
		}
		if (newHeight >= mAnalyticsHeight + 100f)
		{
			mAnalyticsHeight += 100f;
			mAnalyticsHeight2 = mAnalyticsHeight;
		}
		if (Options.Inst != null && Options.Inst.tutorialOn && (CordyStatus.Inst == null || CordyStatus.Inst.maxMaxHeightProgression < 400f) && newHeight >= mAnalyticsHeightTutorial + 10f && newHeight < 500f)
		{
			mAnalyticsHeightTutorial += 10f;
			mAnalyticsHeightTutorial2 = mAnalyticsHeightTutorial;
		}
	}

	public void LevelStart()
	{
		mDelayTimer = 10f;
		mLastMaxHeight = 0f;
		mAnalyticsHeight = 0f;
		mAnalyticsHeightTutorial = 0f;
		for (int i = 0; i < 25; i++)
		{
			mGearTimes[i] = -1f;
		}
		PausePop(false);
		CordyJump controller = Cordy.Inst.GetController<CordyJump>();
		controller.onDoubleJump += DoubleJumpHandler;
		controller.onJumpAssist += TimedJumpHandler;
		Purchase.Inst.onEarnedGears += GearHandler;
		CordyStatus.Inst.onHeightChange += HeightChangeHandler;
		if (mStats.gearCount >= 100)
		{
			Unlock("GearCollector");
		}
		if (mStats.gearCount >= 1000)
		{
			Unlock("GearEnthusiast");
		}
		if (mStats.gearCount >= 10000)
		{
			Unlock("GearPackRat");
		}
		if (mStats.gearCount >= 100000)
		{
			Unlock("GearHoarder");
		}
		if (mStats.gearCount >= 1000000)
		{
			Unlock("GearSensei");
		}
		if (Volt.Inst != null)
		{
			Volt.Inst.onBoostStart += BoostStartHandler;
		}
	}

	public void LevelEnd()
	{
		PausePop(true);
		Save();
	}

	public void ReportFell()
	{
		mAnalyticsHeight = 0f;
		mAnalyticsHeightTutorial = 0f;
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
		if (mPops != null && mPops.Count > 0 && mPopHandle == null)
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
			mDelayTimer = 10f;
		}
		else if (!(Application.loadedLevelName == "Opening"))
		{
			HandlePops();
		}
	}

	private IEnumerator DoPop(Data target)
	{
		Anim anim = null;
		Anim icons = null;
		Anim gears = null;
		if (mPause != 0)
		{
			if (anim != null)
			{
				UnityEngine.Object.Destroy(anim.gameObject);
			}
			if (icons != null)
			{
				UnityEngine.Object.Destroy(icons.gameObject);
			}
			if (gears != null)
			{
				UnityEngine.Object.Destroy(gears.gameObject);
			}
			mDelayTimer = 10f;
			mPopHandle = null;
			yield break;
		}
		anim = SceneHelper.Duplicate(popUpPrefab);
		anim.EnableRendering(false);
		if (mPause != 0)
		{
			if (anim != null)
			{
				UnityEngine.Object.Destroy(anim.gameObject);
			}
			if (icons != null)
			{
				UnityEngine.Object.Destroy(icons.gameObject);
			}
			if (gears != null)
			{
				UnityEngine.Object.Destroy(gears.gameObject);
			}
			mDelayTimer = 10f;
			mPopHandle = null;
			yield break;
		}
		icons = SceneHelper.Duplicate(iconPrefab);
		icons.EnableRendering(false);
		RescaleScreenFX scaler = SceneHelper.FastGetComponentInChildren<RescaleScreenFX>(icons);
		scaler.xAnchor = RescaleScreenFX.XAnchor.Center;
		scaler.yAnchor = RescaleScreenFX.YAnchor.Top;
		scaler.Apply();
		yield return null;
		if (mPause != 0)
		{
			if (anim != null)
			{
				UnityEngine.Object.Destroy(anim.gameObject);
			}
			if (icons != null)
			{
				UnityEngine.Object.Destroy(icons.gameObject);
			}
			if (gears != null)
			{
				UnityEngine.Object.Destroy(gears.gameObject);
			}
			mDelayTimer = 10f;
			mPopHandle = null;
			yield break;
		}
		gears = SceneHelper.Duplicate(gearRewardPrefab);
		gears.EnableRendering(false);
		yield return null;
		if (mPause != 0)
		{
			if (anim != null)
			{
				UnityEngine.Object.Destroy(anim.gameObject);
			}
			if (icons != null)
			{
				UnityEngine.Object.Destroy(icons.gameObject);
			}
			if (gears != null)
			{
				UnityEngine.Object.Destroy(gears.gameObject);
			}
			mDelayTimer = 10f;
			mPopHandle = null;
			yield break;
		}
		anim.Batch.GetTextField("txt_achievement").DrawLocalizedText(Text.Inst["AchievementPop"]);
		anim.Batch.GetTextField("txt_achievementYellow").DrawLocalizedText(target.Title);
		anim.Batch.GetTextField("txt_achievement").transform.localPosition += new Vector3(0f, 16f, 0f);
		anim.Batch.GetTextField("txt_achievementYellow").transform.localPosition += new Vector3(0f, 24f, 0f);
		GameObject go = new GameObject("Follower");
		Follower follower = go.AddComponent<Follower>();
		Transform trans = go.transform;
		trans.parent = scaler.transform;
		trans.localPosition = Vector3.zero;
		trans.localRotation = Quaternion.identity;
		trans.localScale = Vector3.one;
		icons["base"].transform.parent = trans;
		follower.target = anim["achievment"].transform;
		follower.offset = new Vector3(-450f, 0f, 0f);
		yield return null;
		RescaleScreenFX scalerGearsReward = SceneHelper.FastGetComponentInChildren<RescaleScreenFX>(gears);
		scalerGearsReward.xAnchor = RescaleScreenFX.XAnchor.Center;
		scalerGearsReward.yAnchor = RescaleScreenFX.YAnchor.Top;
		GameObject goGearsReward = new GameObject("FollowerGearsReward");
		Follower followerGearsReward = goGearsReward.AddComponent<Follower>();
		Transform transGearsReward = goGearsReward.transform;
		transGearsReward.parent = scalerGearsReward.transform;
		transGearsReward.localPosition = Vector3.zero;
		transGearsReward.localRotation = Quaternion.identity;
		transGearsReward.localScale = Vector3.one;
		gears["gearReward"].transform.parent = transGearsReward;
		Vector3 cordyPosWorldToScreen = PortScreen.WorldToScreenPoint(Camera.main, (!(Cordy.Inst != null)) ? Vector3.zero : Cordy.Inst.transform.position);
		cordyPosWorldToScreen.x /= PortScreen.width;
		cordyPosWorldToScreen.y /= PortScreen.height;
		SpriteBatch gearsSpriteBatch = SceneHelper.FastGetComponentInChildren<SpriteBatch>(gears);
		followerGearsReward.target = gears["gearReward"].transform;
		float popUpOffsetX = cordyPosWorldToScreen.x * gearsSpriteBatch.canvasWidth;
		if (popUpOffsetX < 180f)
		{
			popUpOffsetX = 180f;
		}
		else if (popUpOffsetX > gearsSpriteBatch.canvasWidth - 180f)
		{
			popUpOffsetX = gearsSpriteBatch.canvasWidth - 180f;
		}
		float popUpOffsetY = (-0.85f + cordyPosWorldToScreen.y) * gearsSpriteBatch.canvasHeight;
		if (popUpOffsetY > -400f)
		{
			popUpOffsetY = -400f;
		}
		followerGearsReward.offset = new Vector3(popUpOffsetX, popUpOffsetY, 0f);
		gears["gearReward"].KeyTextField.DrawLocalizedText(target.Gears.ToString());
		yield return null;
		if (mPause != 0)
		{
			if (anim != null)
			{
				UnityEngine.Object.Destroy(anim.gameObject);
			}
			if (icons != null)
			{
				UnityEngine.Object.Destroy(icons.gameObject);
			}
			if (gears != null)
			{
				UnityEngine.Object.Destroy(gears.gameObject);
			}
			mPopHandle = null;
			yield break;
		}
		anim.EnableRendering(true);
		icons.EnableRendering(true);
		gears.EnableRendering(true);
		Sprite[] iconSprites = icons["base"].Sprites;
		for (int i = 0; i < iconSprites.Length; i++)
		{
			if (iconSprites[i].gameObject.name != "base" && iconSprites[i].gameObject.name != target.InGameImage.ToString())
			{
				iconSprites[i].visible = false;
			}
		}
		yield return null;
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		icons.PlayTrack(0, 1f, LoopType.Clamp);
		gears.PlayTrack(0, 1f, LoopType.Clamp);
		Purchase.Inst.EarnGears(target.Gears, false, true, false, false);
		while (!anim.AtEnd)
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
			mPopped.Add(target);
			mPops.Remove(target);
		}
		anim.PlayTrack(0, -1f, LoopType.Clamp);
		icons.PlayTrack(0, -1f, LoopType.Clamp);
		while (!anim.AtStart)
		{
			yield return null;
		}
		UnityEngine.Object.Destroy(anim.gameObject);
		UnityEngine.Object.Destroy(icons.gameObject);
		UnityEngine.Object.Destroy(gears.gameObject);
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
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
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

	public void Save()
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
			AutoSaver.SaveNow();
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
