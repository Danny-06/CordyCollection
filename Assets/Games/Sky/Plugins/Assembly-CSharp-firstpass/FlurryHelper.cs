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

	public string storeSubMenu = "Store";

	public string drivenFromNotEnoughGears = string.Empty;

	public string atFreeGearLink = string.Empty;

	public string lastLoadedTrackerName = string.Empty;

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
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			UpdateMgr.Inst.StartSequence(null, flurryLogResumeSessionEvent(), SequenceType.RealTime);
			return;
		}
		Save();
		savedData.dateLastPlayed = (int)DateTime.Now.ToOADate();
		timeSuspended = DateTime.Now;
		consecutiveGame = 0;
		pausesThisSession = 0;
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
		text += ", ";
		text = text + "GGR:" + Purchase.Inst.IsDoubleGearPurchased() + ", ";
		text = text + savedData.timesGearPack1Purchased + ", ";
		text = text + savedData.timesGearPack2Purchased + ", ";
		text = text + savedData.timesGearPack3Purchased + ", ";
		text = text + savedData.timesGearPack4Purchased + ", ";
		text += savedData.timesGearPack5Purchased;
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> FirstTime()
	{
		string key = "FirstTime";
		string value = firstPlay.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> DaysSinceFirstPlay()
	{
		string key = "DaysSinceFirstPlay";
		string value = DateTime.Now.Subtract(DateTime.FromOADate(savedData.dateFirstPlayed)).ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> DaysSinceLastPlay()
	{
		string key = "DaysSinceLastPlay";
		string value = DateTime.Now.Subtract(DateTime.FromOADate(savedData.dateLastPlayed)).ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> CurrentGears()
	{
		string key = "CurrentGears";
		string value = Purchase.Inst.gearCount.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> LifetimeGears()
	{
		string key = "LifetimeGears";
		string value = savedData.gearCountLifetime.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> CurrentHeight(string altKey = null)
	{
		string key = ((altKey != null) ? altKey : "CurrentHeight");
		string value = CordyStatus.Inst.cordyHeight.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> CurrentMaxHeight(string altKey = null)
	{
		string key = ((altKey != null) ? altKey : "SessionMaxHeight");
		string value = CordyStatus.Inst.cordyMaxHeight.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> AverageHeight()
	{
		string key = "AverageHeight";
		string value = (ResumeData.Inst.lifetimeHeight / (float)savedData.timesPlayed).ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> RecordHeight()
	{
		string key = "RecordHeight";
		string value = ResumeData.Inst.maxMaxHeight.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> HeightLastOrCurrentGame()
	{
		string key = ((!gameInProgress) ? "HeightLastGame" : "HeightCurrentGame");
		string value = ((!gameInProgress) ? lastGameHeight.ToString() : CordyStatus.Inst.cordyHeight.ToString());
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

	public KeyValuePair<string, string> Boosters()
	{
		string key = "Boosters";
		string value = Purchase.Inst.BumperBooster.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> Blasters()
	{
		string key = "Blasters";
		string value = Purchase.Inst.BumperBlaster.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> Bubbles()
	{
		string key = "Bubbles";
		string value = Purchase.Inst.EmergencyBoosters.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> VoltUsedThisGame()
	{
		string key = "VoltUsedThisGame";
		string value = savedData.voltUsedThisGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> VoltUsedLifetime()
	{
		string key = "VoltUsedLifetime";
		string value = savedData.voltUsedThisGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> VoltTokenCollectedThisGame()
	{
		string key = "VoltTokenCollectedThisGame";
		string value = savedData.voltTokenCollectedThisGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> VoltTokenCollectedLifetime()
	{
		string key = "VoltTokenCollectedLifetime";
		string value = savedData.voltTokenCollectedLifetime.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TapTokenCollectedThisGame()
	{
		string key = "TapTokenCollectedThisGame";
		string value = savedData.tapTokenCollectedThisGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TapTokenCollectedLifetime()
	{
		string key = "TapTokenCollectedLifetime";
		string value = savedData.tapTokenCollectedLifetime.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> BoosterUsedThisGame()
	{
		string key = "BoosterUsedThisGame";
		string value = savedData.boosterUsedThisGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> BoosterUsedLifetime()
	{
		string key = "BoosterUsedLifetime";
		string value = savedData.boosterUsedLifetime.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> BlasterUsedThisGame()
	{
		string key = "BlasterUsedThisGame";
		string value = savedData.blasterUsedThisGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> BlasterUsedLifetime()
	{
		string key = "BlasterUsedLifetime";
		string value = savedData.blasterUsedLifetime.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> BubbleUsedThisGame()
	{
		string key = "BubbleUsedThisGame";
		string value = savedData.bubbleUsedThisGame.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> BubbleUsedLifetime()
	{
		string key = "BubbleUsedLifetime";
		string value = savedData.bubbleUsedLifetime.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> SessionGearCount()
	{
		string key = "SessionGearCount";
		string value = CordyStatus.Inst.sessionGearCount.ToString();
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

	public KeyValuePair<string, string> ConsumablesPurchased()
	{
		string key = "ConsumablesPurchased";
		string value = "Boo1:" + savedData.timesBoosterPurchased + ", Bla1:" + savedData.timesBlasterPurchased + ", Bub1:" + savedData.timesBubblePurchased + ", Boo5:" + savedData.timesBoosterPackPurchased + ", Bla5:" + savedData.timesBlasterPackPurchased + ", Bub3:" + savedData.timesBubblePackPurchased;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> GearPacksPurchased()
	{
		string key = "GearPacksPurchased";
		string value = "Pack1:" + savedData.timesGearPack1Purchased + ", Pack2:" + savedData.timesGearPack2Purchased + ", Pack3:" + savedData.timesGearPack3Purchased + ", Pack4:" + savedData.timesGearPack4Purchased + ", Pack5:" + savedData.timesGearPack5Purchased;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> ConsumablesInInventory()
	{
		string key = "ConsumablesInInventory";
		string value = "Boo:" + Purchase.Inst.BumperBooster + ", Bla:" + Purchase.Inst.BumperBlaster + ", Bub:" + Purchase.Inst.EmergencyBoosters;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> ConsumablesUsedSession()
	{
		string key = "ConsumablesUsedSession";
		string value = "Boo:" + boosterUsedThisSession + ", Bla:" + blasterUsedThisSession + ", Bub:" + bubbleUsedThisSession;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> ConsumablesUsedLifetime()
	{
		string key = "ConsumablesUsedLifetime";
		string value = "Boo:" + savedData.boosterUsedLifetime + ", Bla:" + savedData.blasterUsedLifetime + ", Bub:" + savedData.bubbleUsedLifetime;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> ColorsPurchased()
	{
		string key = "ColorsPurchased";
		string text = string.Empty;
		Purchase.ItemData[] colorDB = Purchase.Inst.colorDB;
		foreach (Purchase.ItemData itemData in colorDB)
		{
			if (Purchase.Inst.HasCostume(itemData.ID))
			{
				text = text + itemData.ID + ", ";
			}
		}
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> CostumesPurchased()
	{
		string key = "CostumesPurchased";
		string text = string.Empty;
		Purchase.ItemData[] costumeDB = Purchase.Inst.costumeDB;
		foreach (Purchase.ItemData itemData in costumeDB)
		{
			if (Purchase.Inst.HasCostume(itemData.ID))
			{
				text = text + itemData.ID + ", ";
			}
		}
		return new KeyValuePair<string, string>(key, text);
	}

	public KeyValuePair<string, string> ConsumablesUsedThisGame()
	{
		string key = "ConsumablesUsedThisGame";
		string value = "Boo:" + savedData.boosterUsedThisGame + ", Bla:" + savedData.blasterUsedThisGame + ", Bub:" + savedData.bubbleUsedThisGame;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TotalPowerUps()
	{
		string key = "TotalPowerUps";
		string value = "M:" + Purchase.Inst.MagneticTouch.ToString() + ", V:" + Purchase.Inst.VoltPowerUp.ToString() + ", MV:" + Purchase.Inst.VoltMagneticTouch.ToString() + ", T:" + Purchase.Inst.VoltToken;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TapGameTotalRounds()
	{
		string key = "TapGameTotalRounds";
		string value = tapGameTotalRounds.ToString();
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TapGameGears()
	{
		string key = "TapGameGears";
		string value = "Earned:" + tapGameGearsEarned + ", Current:" + Purchase.Inst.gearCount;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TapGameBoosters()
	{
		string key = "TapGameBoosters";
		string value = "Earned:" + tapGameBoostersEarned + ", Current:" + Purchase.Inst.BumperBooster;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TapGameBlasters()
	{
		string key = "TapGameBlasters";
		string value = "Earned:" + tapGameBlastersEarned + ", Current:" + Purchase.Inst.BumperBlaster;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TapGameBubbles()
	{
		string key = "TapGameBubbles";
		string value = "Earned:" + tapGameBubblesEarned + ", Current:" + Purchase.Inst.EmergencyBoosters;
		return new KeyValuePair<string, string>(key, value);
	}

	public KeyValuePair<string, string> TapGameTokens()
	{
		string key = "TapGameTokens";
		string value = "Earned:" + tapGameTokensEarned;
		return new KeyValuePair<string, string>(key, value);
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

	public KeyValuePair<string, string> LastLoadedTrackerName()
	{
		string key = "LastLoadedTrackerName:";
		string value = lastLoadedTrackerName;
		return new KeyValuePair<string, string>(key, value);
	}

	public List<KeyValuePair<string, string>> paramListMaker(KeyValuePair<string, string>? kvp1, KeyValuePair<string, string>? kvp2 = null, KeyValuePair<string, string>? kvp3 = null, KeyValuePair<string, string>? kvp4 = null, KeyValuePair<string, string>? kvp5 = null, KeyValuePair<string, string>? kvp6 = null, KeyValuePair<string, string>? kvp7 = null, KeyValuePair<string, string>? kvp8 = null, KeyValuePair<string, string>? kvp9 = null, KeyValuePair<string, string>? kvp10 = null)
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		if (kvp1.HasValue)
		{
			list.Add(kvp1.Value);
		}
		if (kvp2.HasValue)
		{
			list.Add(kvp2.Value);
		}
		if (kvp3.HasValue)
		{
			list.Add(kvp3.Value);
		}
		if (kvp4.HasValue)
		{
			list.Add(kvp4.Value);
		}
		if (kvp5.HasValue)
		{
			list.Add(kvp5.Value);
		}
		if (kvp6.HasValue)
		{
			list.Add(kvp6.Value);
		}
		if (kvp7.HasValue)
		{
			list.Add(kvp7.Value);
		}
		if (kvp8.HasValue)
		{
			list.Add(kvp8.Value);
		}
		if (kvp9.HasValue)
		{
			list.Add(kvp9.Value);
		}
		if (kvp10.HasValue)
		{
			list.Add(kvp10.Value);
		}
		return list;
	}

	public void flurryLogEvent(string eventId, List<KeyValuePair<string, string>> paramList, bool timed = false)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> param in paramList)
		{
			dictionary.Add(param.Key, param.Value);
		}
		Flurry.Inst.logEvent(eventId, dictionary, timed);
	}

	private IEnumerator flurryLogResumeSessionEvent()
	{
		yield return null;
		yield return null;
		yield return null;
		flurryLogEvent("SessionResume", paramListMaker(Spender(), CurrentGears(), AverageHeight(), Boosters(), Blasters(), Bubbles(), TotalPowerUps(), TimeSuspended(), PossibleDataLoss(), LastLoadedTrackerName()));
		yield return null;
		if (atFreeGearLink != null && atFreeGearLink != string.Empty)
		{
			Debug.Log(atFreeGearLink);
			Inst.flurryLogEvent("CrossPromo_" + atFreeGearLink + "_Returned", Inst.paramListMaker(Inst.Spender(), Inst.DrivenFrom(), Inst.CurrentGears(), Inst.ColorsPurchased(), Inst.CostumesPurchased(), Inst.TotalPowerUps(), Inst.ConsumablesPurchased(), Inst.LifetimeGames(), Inst.GameStartsThisSession()));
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
