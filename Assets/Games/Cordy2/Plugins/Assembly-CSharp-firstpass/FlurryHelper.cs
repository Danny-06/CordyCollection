using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class FlurryHelper : MonoBehaviour
{
	[StructLayout((LayoutKind)0, Size = 1)]
	public struct keys
	{
		public static string keyControls = "Controls";

		public static string keyPurchases = "Purchases";

		public static string keyDaysPlaying = "DaysPlaying";

		public static string keyPowerUps = "PowerUps";

		public static string keyGears = "Gears";

		public static string keyHeight = "Height";

		public static string keyGamesAndSessions = "GamesAndSessions";
	}

	public class SavedData : IStorable
	{
		public int timesPlayed;

		public int gearCountLifetime;

		public int voltUsedThisGame;

		public int voltUsedLifetime;

		public int voltTokenCollectedThisGame;

		public int voltTokenCollectedLifetime;

		public int tapTokenCollectedThisGame;

		public int tapTokenCollectedLifetime;

		public int boosterUsedThisGame;

		public int boosterUsedLifetime;

		public int blasterUsedThisGame;

		public int blasterUsedLifetime;

		public int bubbleUsedThisGame;

		public int bubbleUsedLifetime;

		public int totalGamePlayedSlider;

		public int totalGamePlayedTilt;

		public int totalGamePlayedClassic;

		public double timeElapsedThisGame;

		public double dateFirstPlayed;

		public double dateLastPlayed;

		public int timesBoosterPurchased;

		public int timesBlasterPurchased;

		public int timesBubblePurchased;

		public int timesBoosterPackPurchased;

		public int timesBlasterPackPurchased;

		public int timesBubblePackPurchased;

		public int timesGearPack1Purchased;

		public int timesGearPack2Purchased;

		public int timesGearPack3Purchased;

		public int timesGearPack4Purchased;

		public int timesGearPack5Purchased;

		public string MaxLevelUnlocked = string.Empty;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	public const string KEY = "Flurry";

	public static FlurryHelper Inst;

	public bool firstPlay;

	public bool forcedPause;

	public bool gameInProgress;

	public float lastGameHeight;

	public int consecutiveGame = -1;

	public int levelsPlayedThisSession;

	public DateTime timeSuspended;

	public int boosterUsedThisSession;

	public int blasterUsedThisSession;

	public int bubbleUsedThisSession;

	public int tapGameTotalRounds;

	public int tapGameGearsEarned;

	public int tapGameBoostersEarned;

	public int tapGameBlastersEarned;

	public int tapGameBubblesEarned;

	public int tapGameTokensEarned;

	public int pausesThisGame;

	public int pausesThisSession;

	public int gameStartsThisSession;

	public ControlScheme prevControls = ControlScheme.Undecided;

	public GraphicSetting prevGraphics = GraphicSetting.Low;

	public bool prevSound = true;

	public bool prevMusic = true;

	public Sensitivity prevSensitivity = Sensitivity.Medium;

	public bool tiltCalibrated;

	public bool achievementsScrolled;

	public string drivenFrom = string.Empty;

	public string selectedWorld = string.Empty;

	public string storeSubMenu = "Store";

	public string drivenFromNotEnoughGears = string.Empty;

	public string atFreeGearLink = string.Empty;

	public SavedData savedData;

	private bool mIsReady;

	public static void StaticInitialize()
	{
		if (Inst == null)
		{
			GameObject gameObject = new GameObject("FlurryHelper");
			Inst = gameObject.AddComponent<FlurryHelper>();
			Inst.mIsReady = true;
			Inst.savedData = GamePrefs.Get("Flurry", new SavedData());
			SceneHelper.Immortalize(gameObject);
		}
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			if ((bool)UpdateMgr.Inst)
			{
				UpdateMgr.Inst.StartSequence(null, flurryLogResumeSessionEvent(), SequenceType.RealTime);
			}
		}
		else
		{
			Save();
			savedData.dateLastPlayed = DateTime.Now.ToOADate();
			timeSuspended = DateTime.Now;
			consecutiveGame = 0;
			pausesThisSession = 0;
		}
	}

	public void Save()
	{
		if (mIsReady)
		{
			GamePrefs.Set("Flurry", savedData);
			GamePrefs.SaveForce();
		}
	}

	public void RecordControlsUsed()
	{
		if (Options.Inst.mControlScheme == ControlScheme.Accelerometer)
		{
			savedData.totalGamePlayedTilt++;
		}
		else if (Options.Inst.mControlScheme == ControlScheme.TouchSlide)
		{
			savedData.totalGamePlayedSlider++;
		}
		else if (Options.Inst.mControlScheme == ControlScheme.VirtualGamePad)
		{
			savedData.totalGamePlayedClassic++;
		}
	}

	public void RecordGearPackPurchase(string packID)
	{
		switch (packID)
		{
		case "pack01":
			savedData.timesGearPack1Purchased++;
			break;
		case "pack02":
			savedData.timesGearPack2Purchased++;
			break;
		case "pack03":
			savedData.timesGearPack3Purchased++;
			break;
		case "pack04":
			savedData.timesGearPack4Purchased++;
			break;
		case "pack05":
			savedData.timesGearPack5Purchased++;
			break;
		}
	}

	public KeyValuePair<string, string> Spender()
	{
		string key = "Spender";
		string text = "Spent:";
		text = ((Purchase.Inst.timesPurchased == 0) ? (text + "False") : ((Purchase.Inst.timesPurchased == 1) ? (text + "Once") : ((Purchase.Inst.moneySpent < 999) ? (text + "True") : (text + "Whale"))));
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> FirstTime()
	{
		string key = "FirstTime";
		string value = firstPlay.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> Paid()
	{
		string key = "Paid";
		string value = Purchase.Inst.IsPreviouslyPurchased().ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> DaysSinceFirstPlay()
	{
		string key = "DaysSinceFirstPlay";
		string text = DateTime.Now.Subtract(DateTime.FromOADate(savedData.dateFirstPlayed)).ToString();
		string[] array = text.Split(' ', ',', '.', ':', '\t');
		text = array[0];
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> DaysSinceLastPlay()
	{
		string key = "DaysSinceLastPlay";
		string text = DateTime.Now.Subtract(DateTime.FromOADate(savedData.dateLastPlayed)).ToString();
		string[] array = text.Split(' ', ',', '.', ':', '\t');
		text = array[0];
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> CurrentGears()
	{
		string key = "CurrentGears";
		string value = ((GameStatusData.Inst == null) ? "0" : ((int)Math.Round((float)GameStatusData.Inst.gearCount / 100f) * 100).ToString());
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> LifetimeGears()
	{
		string key = "LifetimeGears";
		string value = savedData.gearCountLifetime.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> ConsecutiveGames()
	{
		string key = "ConsecutiveGames";
		string value = consecutiveGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> LifetimeGames()
	{
		string key = "LifetimeGames";
		string value = savedData.timesPlayed.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> SessionGearCount()
	{
		string key = "SessionGearCount";
		string value = GameStatusData.Inst.sessionGearEarnedCount.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> SessionGearLostCount()
	{
		string key = "SessionGearLostCount";
		string value = GameStatusData.Inst.sessionGearSpentOrLostCount.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> ForcedPause()
	{
		string key = "ForcedPause";
		string value = forcedPause.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> PausesThisGame()
	{
		string key = "PausesThisGame";
		string value = pausesThisGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> PausesThisSession()
	{
		string key = "PausesThisSession";
		string value = pausesThisSession.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> GameStartsThisSession()
	{
		string key = "GameStartsThisSession";
		string value = gameStartsThisSession.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> AchievementsEarned()
	{
		string key = "AchievementsEarned";
		string text = string.Empty;
		for (int i = 0; i < Achievement.Inst.mPopped.Count; i++)
		{
			if (i > 0)
			{
				text += ", ";
			}
			text += Achievement.Inst.mPopped[i].Title;
		}
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> ControlsBefore()
	{
		string key = "ControlsBefore";
		string value = prevControls.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> GraphicsBefore()
	{
		string key = "GraphicsBefore";
		string value = prevGraphics.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> MusicBefore()
	{
		string key = "MusicBefore";
		string value = prevMusic.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> SoundBefore()
	{
		string key = "SoundBefore";
		string value = prevSound.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> SensitivityBefore()
	{
		string key = "SensitivityBefore";
		string value = prevSensitivity.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TiltCalibrated()
	{
		string key = "TiltCalibrated";
		string value = tiltCalibrated.ToString();
		tiltCalibrated = false;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> AchievementsScrolled()
	{
		string key = "AchievementsScrolled";
		string value = achievementsScrolled.ToString();
		achievementsScrolled = false;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> ControlsNow(string altKey = null)
	{
		string key = ((altKey != null) ? altKey : "ControlsNow");
		string value = Options.Inst.mControlScheme.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> GraphicsNow()
	{
		string key = "GraphicsNow";
		string value = Options.Inst.mGraphicSetting.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> MusicNow()
	{
		string key = "MusicNow";
		string value = Options.Inst.musicOn.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> SoundNow()
	{
		string key = "SoundNow";
		string value = Options.Inst.soundOn.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> SensitivityNow()
	{
		string key = "SensitivityNow";
		string value = Options.Inst.sensitivity.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TotalGamesPlayedSlider()
	{
		string key = "TotalGamesPlayedSlider";
		string value = savedData.totalGamePlayedSlider.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TotalGamesPlayedTilt()
	{
		string key = "TotalGamesPlayedTilt";
		string value = savedData.totalGamePlayedTilt.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TotalGamesPlayedClassic()
	{
		string key = "TotalGamesPlayedClassic";
		string value = savedData.totalGamePlayedClassic.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> DrivenFrom()
	{
		string key = "DrivenFrom";
		string text = drivenFrom;
		if (drivenFromNotEnoughGears != string.Empty)
		{
			text = text + ", " + drivenFromNotEnoughGears;
		}
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> StoreSubMenu()
	{
		string key = "StoreSubMenu";
		string value = storeSubMenu;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> PurchasesPurchased()
	{
		string key = "PurchasesPurchased";
		string text = string.Empty;
		foreach (string ownedPurchase in Purchase.Inst.OwnedPurchases)
		{
			text = text + ownedPurchase + ", ";
		}
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> TimeSuspended()
	{
		string key = "TimeSuspended";
		string value = DateTime.Now.Subtract(timeSuspended).ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TimeElapsedThisGame()
	{
		string key = "TimeElapsedThisGame";
		string value = DateTime.Now.Subtract(DateTime.FromOADate(savedData.timeElapsedThisGame)).ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> CustomParam(string paramKey, string paramVal)
	{
		string key = "DefaultParamKey";
		string value = "DefaultParamVal";
		if (paramKey != null || paramKey != string.Empty)
		{
			key = paramKey;
		}
		if (paramVal != null || paramVal != string.Empty)
		{
			value = paramVal;
		}
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> PossibleDataLoss()
	{
		string key = "PossibleDataLoss:";
		string value = ((!Achievement.Inst.IsThereAchievement() || Purchase.Inst.gearCount != 0) ? "False" : "True");
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> LastLoadedLevelName()
	{
		string key = "LastLoadedSceneName:";
		string loadedSceneName = MetagameHelper.loadedSceneName;
		return new KeyValuePair<string, string>(key, loadedSceneName);
	}

	public KeyValuePair<string, string> TimesLevelPlayed(string levelName = "")
	{
		string key = "TimesLevelPlayed:";
		string value = "0";
		if (levelName != string.Empty)
		{
			string sceneName = LevelDatabase.GetSceneName(MetagameHelper.loadedLevelName);
			LevelStatusData existingLevelStatus = GameStatusData.Inst.GetExistingLevelStatus(sceneName);
			if (existingLevelStatus != null)
			{
				value = existingLevelStatus.timesPlayed.ToString();
			}
		}
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TotalStars()
	{
		string key = "TotalStars:";
		string value = GameStatusData.Inst.starCount.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> LevelStars(string levelName = "")
	{
		string key = "LevelStars:";
		string text = string.Empty;
		if (levelName != string.Empty)
		{
			string sceneName = LevelDatabase.GetSceneName(MetagameHelper.loadedLevelName);
			LevelStatusData existingLevelStatus = GameStatusData.Inst.GetExistingLevelStatus(sceneName);
			if (existingLevelStatus != null)
			{
				if (existingLevelStatus.completed)
				{
					text += "completed,";
				}
				if (existingLevelStatus.collected)
				{
					text += "collected,";
				}
				if (existingLevelStatus.speeded)
				{
					text += "speeded";
				}
			}
		}
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> Zaps(string levelName = "")
	{
		string key = "Zaps:";
		string value = "0";
		int num = 0;
		if (levelName != string.Empty)
		{
			string sceneName = LevelDatabase.GetSceneName(MetagameHelper.loadedLevelName);
			LevelStatusData existingLevelStatus = GameStatusData.Inst.GetExistingLevelStatus(sceneName);
			if (existingLevelStatus != null)
			{
				value = (num + existingLevelStatus.zapsCollected.Length).ToString();
			}
		}
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> LevelsPlayedThisSession()
	{
		string key = "LevelsPlayedThisSession:";
		string value = levelsPlayedThisSession.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> MaxLevelUnlocked()
	{
		string key = "MaxLevelUnlocked:";
		string maxLevelUnlocked = savedData.MaxLevelUnlocked;
		return new KeyValuePair<string, string>(key, maxLevelUnlocked);
	}

	public void flurryLogEvent(string eventId, params KeyValuePair<string, string>[] paramList)
	{
		flurryLogEventInternal(eventId, paramList, false);
	}

	public void flurryLogEventTimed(string eventId, params KeyValuePair<string, string>[] paramList)
	{
		flurryLogEventInternal(eventId, paramList, true);
	}

	public void flurryLogEventInternal(string eventId, KeyValuePair<string, string>[] paramList, bool timed)
	{
		if (eventId.Contains("Store") || eventId.Contains("Funnel") || eventId.Contains("Purchased"))
		{
			AppboyMgr.LogCustomEvent(eventId);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < paramList.Length; i++)
		{
			KeyValuePair<string, string> keyValuePair = paramList[i];
			dictionary.Add(keyValuePair.Key, keyValuePair.Value);
		}
		Flurry.Inst.logEvent(eventId, dictionary, timed);
	}

	private IEnumerator flurryLogResumeSessionEvent()
	{
		yield return null;
		yield return null;
		yield return null;
		if (Inst != null)
		{
			LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
			string levelName = ((currentLevelData == null) ? Application.loadedLevelName : currentLevelData.levelName);
			Inst.flurryLogEvent("Session_Resume_" + levelName, Inst.FirstTime(), Inst.Paid(), Inst.DaysSinceFirstPlay(), Inst.DaysSinceLastPlay(), Inst.MaxLevelUnlocked(), Inst.TimesLevelPlayed(levelName), Inst.LevelStars(levelName), Inst.Zaps(levelName), Inst.CurrentGears(), Inst.LevelsPlayedThisSession());
		}
		yield return null;
		if (atFreeGearLink != null && atFreeGearLink != string.Empty)
		{
			Debug.Log(atFreeGearLink);
			Inst.flurryLogEvent("CrossPromo_" + atFreeGearLink + "_Returned", Inst.Spender(), Inst.DrivenFrom(), Inst.CurrentGears(), Inst.PurchasesPurchased(), Inst.LifetimeGames(), Inst.GameStartsThisSession());
			Flurry.Inst.endTimedEvent("GetGears_" + atFreeGearLink + "_Go");
			Flurry.Inst.endTimedEvent("GetGears_" + atFreeGearLink + "_GoAgain");
			atFreeGearLink = string.Empty;
		}
	}

	public void ClearSessionData()
	{
		savedData.voltUsedThisGame = 0;
		savedData.voltTokenCollectedThisGame = 0;
		savedData.tapTokenCollectedThisGame = 0;
		savedData.boosterUsedThisGame = 0;
		savedData.blasterUsedThisGame = 0;
		savedData.bubbleUsedThisGame = 0;
		pausesThisGame = 0;
	}
}
