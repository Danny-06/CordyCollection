using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConnectionStationSequence : ReloadableMonoBehaviour
{
	private Transform resultsRoot;

	private Transform root;

	private AnimationPlayer resultsBoardAnim;

	private Transform star1;

	private Transform star2;

	private Transform star3;

	private Anim resultsFlashAnim;

	private TextField txt_level;

	private TextField txt_achievementTitle;

	private TextField txt_unlocks;

	private TextField txt_zaps;

	private TextField txt_powerLevel;

	private TextField txt_playerTime;

	private TextField txt_timeDescription;

	private Sprite line;

	private bool postpone;

	private bool postpone2;

	private bool reachedResultsEnd;

	public string starTag;

	public bool requireLiveOps;

	private string levelTagID;

	private static int whichDemoIndex;

	private void Start()
	{
		root = base.transform;
		UnloadTextures();
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private void UnloadTextures()
	{
		Transform transform = root.Find("billBoardSJ/prop_results");
		Transform transform2 = root.Find("billBoardSJ/prop_pipeThin");
		Transform transform3 = root.Find("billBoardSJ/prop_results/root/ring/Hoop");
	}

	private IEnumerator DoStart()
	{
		if (starTag != null && starTag.Length != 0)
		{
			if (!requireLiveOps)
			{
				levelTagID = starTag;
			}
			LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
			string levelName = ((currentLevelData == null) ? Application.loadedLevelName : currentLevelData.sceneName);
			levelTagID = LiveOps.GetActiveTagID(levelName, starTag);
			if (requireLiveOps && levelTagID == starTag)
			{
				levelTagID = string.Empty;
			}
		}
		resultsRoot = root.Find("billBoardSJ/prop_results");
		if ((bool)resultsRoot)
		{
			resultsBoardAnim = resultsRoot.GetComponentsInChildren<AnimationPlayer>(true)[0];
			star1 = resultsRoot.Find("root/star_completion/star_Power1");
			star2 = resultsRoot.Find("root/star_collection/star_Power");
			star3 = resultsRoot.Find("root/star_time/star_Power2");
			resultsFlashAnim = resultsRoot.GetComponentsInChildren<Anim>(true)[0];
			txt_level = resultsFlashAnim["txt_level"].KeyTextField;
			txt_achievementTitle = resultsFlashAnim["txt_achievementTitle"].KeyTextField;
			txt_unlocks = resultsFlashAnim["txt_unlocks"].KeyTextField;
			txt_zaps = resultsFlashAnim["txt_zaps"].KeyTextField;
			txt_powerLevel = resultsFlashAnim["txt_powerLevel"].KeyTextField;
			txt_playerTime = resultsFlashAnim["txt_playerTime"].KeyTextField;
			txt_timeDescription = resultsFlashAnim["txt_timeDescription"].KeyTextField;
			line = resultsFlashAnim["line"].KeySprite;
			resultsRoot.gameObject.SetActive(true);
			ClipState a = resultsBoardAnim.GetAnimation<ClipState>("popup");
			resultsBoardAnim.BlendTo(a);
			yield return null;
			resultsRoot.gameObject.SetActive(false);
		}
	}

	public void OnConnectionPreStarted(Dispatcher sender)
	{
		if ((bool)HUD.Inst)
		{
			HUD.Inst.Hide();
		}
		if (Jukebox.Inst.LastPlayedMusic != "Music_BigBossWin")
		{
			Jukebox.Inst.PlayNoMusic();
		}
		Jukebox.Inst.PlaySFX("Flourish_Results3");
	}

	public void OnConnectionStarted(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(base.gameObject, DoResultsScreen(), SequenceType.RealTime, true);
		UpdateMgr.Inst.StartSequence(base.gameObject, DoALittleDance(), SequenceType.RealTime, true);
	}

	public void OnConnectionComplete(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(base.gameObject, DoGoToNextLevel(), SequenceType.RealTime, true);
	}

	private IEnumerator DoGoToNextLevel()
	{
		while (postpone || postpone2)
		{
			yield return null;
		}
		bool purchased = Purchase.Inst.IsPreviouslyPurchased();
		bool isBonus = false;
		LevelStatusData lsd = null;
		if (GameStatusData.Inst != null)
		{
			lsd = GameStatusData.Inst.GetExistingLevelStatus(MetagameHelper.loadedSceneName);
		}
		if (lsd != null)
		{
			isBonus = WorldMapLevelNode.IsBonusFromLevelName(lsd.sceneName) != 0;
		}
		if (purchased || isBonus)
		{
			MetagameHelper.Inst.ShowMapAtEnd();
		}
		else
		{
			PreVideoSequence.loadSceneNameOverride = "DemoVideo" + (whichDemoIndex + 1);
			whichDemoIndex++;
			if (whichDemoIndex >= 3)
			{
				whichDemoIndex = 0;
			}
			MetagameHelper.Inst.ShowVideoAtEnd();
		}
		MetagameHelper.Inst.EndLevel();
		CordyCamera.Inst.PopAttribs(null);
		CordyCamera.Inst.ZoomIn();
	}

	private IEnumerator DoResultsScreen()
	{
		postpone2 = true;
		if ((bool)HUD.Inst)
		{
			HUD.Inst.Hide();
		}
		if ((bool)IndicatorUI.Inst && IndicatorUI.Inst.Exists(IndicatorUI.Index.Tap))
		{
			IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap).InstantForceHide();
		}
		bool showCollectionScreen = (bool)GameStatus.Inst && (bool)HUD.Inst && HUD.Inst.maxZaps > 0;
		bool showTimeScreen = (bool)HUD.Inst && HUD.Inst.goalSeconds > 0;
		List<Achievement.Data> newAchievements = null;
		string unlockedWorldString = null;
		bool gotAllStar = false;
		LevelStatusData lsd = null;
		if (GameStatusData.Inst != null)
		{
			lsd = GameStatusData.Inst.GetOrCreateLevelStatus(MetagameHelper.loadedSceneName);
		}
		if (lsd != null && !lsd.completed)
		{
			switch (MetagameHelper.loadedLevelName)
			{
			case "level1-10":
				unlockedWorldString = "world2";
				WorldMapSequence.forceAutoRotateQueuedIndex = 2;
				break;
			case "level2-10":
				unlockedWorldString = "world3";
				WorldMapSequence.forceAutoRotateQueuedIndex = 3;
				break;
			}
		}
		if ((bool)Achievement.Inst && (starTag == null || starTag.Length == 0))
		{
			if (MetagameHelper.loadedLevelName == "level1-2" && (int)GameStatus.Inst.levelTime <= 65)
			{
				Achievement.Inst.Unlock("QuickerThanQuick");
				yield return null;
			}
			if (!SceneHelper.FastGetComponentInChildren<CordyStunned>(Cordy.Inst).GetHadLostGears())
			{
				if (lsd != null && WorldMapLevelNode.IsBonusFromLevelName(lsd.sceneName) == 0)
				{
					Achievement.Inst.Unlock("Untouchable");
				}
				yield return null;
			}
			if (MetagameHelper.loadedLevelName == "level3-10")
			{
				Achievement.Inst.Unlock("Prestige");
				yield return null;
			}
			if (!showCollectionScreen && !showTimeScreen)
			{
				int totalBonusLevelCount = 0;
				LevelData[] data = LevelDatabase.Inst.data;
				foreach (LevelData data2 in data)
				{
					if (data2.isRegularLevel && WorldMapLevelNode.IsBonusFromLevelName(data2.levelName) == 1)
					{
						totalBonusLevelCount++;
					}
				}
				int bonusLevelCount = 0;
				bool completedAllBonus = true;
				if (lsd != null)
				{
					lsd.completed = true;
				}
				LevelStatusData[] levelData = GameStatusData.Inst.levelData;
				foreach (LevelStatusData lvl in levelData)
				{
					if (WorldMapLevelNode.IsBonusFromLevelName(lvl.sceneName) == 1)
					{
						if (!lvl.completed)
						{
							completedAllBonus = false;
							break;
						}
						bonusLevelCount++;
					}
				}
				if (completedAllBonus && bonusLevelCount >= totalBonusLevelCount)
				{
					Achievement.Inst.Unlock("PuzzlePerfectionist");
				}
				yield return null;
			}
			if (CheckAllStar(ref gotAllStar, starTag, ref newAchievements))
			{
				yield return null;
			}
			newAchievements = Achievement.Inst.mPopped;
		}
		if (FlurryHelper.Inst != null)
		{
			LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
			string levelName = ((currentLevelData == null) ? Application.loadedLevelName : currentLevelData.levelName);
			if (WorldMapLevelNode.IsBonusFromLevelName(levelName) == 0 && currentLevelData != null)
			{
				FlurryHelper.Inst.savedData.MaxLevelUnlocked = currentLevelData.nextLevel;
			}
			FlurryHelper.Inst.flurryLogEvent("Level_Complete_" + levelName + ((starTag != null && starTag.Length != 0) ? ("_" + starTag) : string.Empty), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelName), FlurryHelper.Inst.LevelStars(levelName), FlurryHelper.Inst.Zaps(levelName), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
		}
		if (newAchievements == null)
		{
			newAchievements = new List<Achievement.Data>();
		}
		int numNewAchievements = newAchievements.Count;
		if (starTag == null || starTag.Length == 0)
		{
			ClipState a = resultsBoardAnim.GetAnimation<ClipState>("popup");
			resultsFlashAnim.PlayTrack(0, 0f, LoopType.Clamp);
			resultsRoot.gameObject.SetActive(true);
			star1.gameObject.SetActive(false);
			star2.gameObject.SetActive(false);
			star3.gameObject.SetActive(false);
			txt_level.DrawNonLocalizedText(MetagameHelper.loadedLevelName);
			yield return WaitTimer.Wait(a.GetLength() / a.speed);
			if (lsd != null && !lsd.completed)
			{
				lsd.completed = true;
				if (CheckAllStar(ref gotAllStar, starTag, ref newAchievements))
				{
					yield return null;
				}
			}
			bool notBonus = showCollectionScreen || showTimeScreen;
			((!notBonus) ? star2 : star1).gameObject.SetActive(true);
			a = resultsBoardAnim.GetAnimation<ClipState>((!notBonus) ? "starCollection" : "starCompletion");
			resultsBoardAnim.BlendTo(a);
			Jukebox.Inst.PlaySFX("Flourish_Star1");
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.checkpoint, ((!notBonus) ? star2 : star1).parent.position + new Vector3(0f, -0.25f, -1f));
			}
			resultsFlashAnim.PlayTrack(0, 1f, LoopType.Clamp);
			yield return WaitTimer.Wait(a.GetLength() / a.speed);
			if (!showCollectionScreen && !showTimeScreen && numNewAchievements == 0 && unlockedWorldString == null)
			{
				reachedResultsEnd = true;
			}
			yield return WaitTimer.Wait(1.75f);
			if (Jukebox.Inst.LastPlayedMusic != "Music_BigBossWin")
			{
				Jukebox.Inst.PlayMusic("Music_Intermission");
			}
			if (showCollectionScreen)
			{
				int zapCount = GameStatus.Inst.zapCount;
				int maxZaps = HUD.Inst.maxZaps;
				txt_zaps.DrawLocalizedText(string.Format("{0} / {1}", zapCount, maxZaps));
				string powerDesc;
				if (zapCount == maxZaps)
				{
					powerDesc = "FULL_POWER";
					Cordy.Inst.Rig.Player.BlendTo("dance2");
				}
				else if (zapCount == 0)
				{
					powerDesc = "NO_POWER";
					Cordy.Inst.Rig.Player.BlendTo("shock");
				}
				else if (zapCount != maxZaps - 1)
				{
					powerDesc = ((zapCount >= maxZaps >> 1) ? "MID_POWER" : "LOW_POWER");
				}
				else
				{
					powerDesc = "HIGH_POWER";
					Cordy.Inst.Rig.Player.BlendTo("land");
				}
				powerDesc = Text.Inst[powerDesc];
				bool showDesc = powerDesc.Trim().Length > 1;
				if (showDesc)
				{
					txt_powerLevel.width += 16f;
					txt_powerLevel.DrawLocalizedText(powerDesc);
				}
				txt_powerLevel.EnableRendering(showDesc);
				line.visible = showDesc;
				resultsFlashAnim["icon_achievement"].KeySprite.dirty = true;
				a = resultsBoardAnim.GetAnimation<ClipState>("starCollection");
				resultsFlashAnim.PlayTrack(1, 1f, LoopType.Clamp);
				if (zapCount >= maxZaps)
				{
					if (lsd != null && !lsd.collected)
					{
						lsd.collected = true;
						if (CheckAllStar(ref gotAllStar, starTag, ref newAchievements))
						{
							yield return null;
						}
					}
					star2.gameObject.SetActive(true);
					resultsBoardAnim.BlendTo(a);
					Jukebox.Inst.PlaySFX("Flourish_Star2");
					if (GlobalEmitters.Inst != null)
					{
						GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.checkpoint, star2.parent.position + new Vector3(0f, -0.25f, -1f));
					}
				}
				yield return WaitTimer.Wait(a.GetLength() / a.speed);
				if (!showTimeScreen && numNewAchievements == 0 && unlockedWorldString == null)
				{
					reachedResultsEnd = true;
				}
				yield return WaitTimer.Wait(2.25f);
			}
			if (showTimeScreen)
			{
				int goalSeconds = HUD.Inst.goalSeconds;
				int levelTime = (int)GameStatus.Inst.levelTime;
				txt_playerTime.DrawLocalizedText(string.Format("{0} / {1}", UIHelper.FormatTime(levelTime), UIHelper.FormatTime(goalSeconds)));
				string timeDesc;
				if (levelTime <= goalSeconds - 60)
				{
					timeDesc = "CRAZY_TIME";
					Cordy.Inst.Rig.Player.BlendTo("dance3");
				}
				else if (levelTime <= goalSeconds)
				{
					timeDesc = "FAST_TIME";
					Cordy.Inst.Rig.Player.BlendTo("dance3");
				}
				else if (levelTime <= goalSeconds + 30)
				{
					timeDesc = "NORMAL_TIME";
					Cordy.Inst.Rig.Player.BlendTo("land");
				}
				else
				{
					timeDesc = "SLOW_TIME";
					if (levelTime >= goalSeconds + 480)
					{
						Cordy.Inst.Rig.Player.BlendTo("shock");
					}
				}
				timeDesc = Text.Inst[timeDesc];
				bool showDesc2 = timeDesc.Trim().Length > 1;
				if (showDesc2)
				{
					txt_timeDescription.width += 16f;
					txt_timeDescription.DrawLocalizedText(timeDesc);
				}
				txt_timeDescription.EnableRendering(showDesc2);
				line.visible = showDesc2;
				a = resultsBoardAnim.GetAnimation<ClipState>("starTime");
				resultsFlashAnim.PlayTrack(2, 1f, LoopType.Clamp);
				if (levelTime <= goalSeconds)
				{
					if (lsd != null && !lsd.speeded)
					{
						lsd.speeded = true;
						if (CheckAllStar(ref gotAllStar, starTag, ref newAchievements))
						{
							yield return null;
						}
					}
					star3.gameObject.SetActive(true);
					resultsBoardAnim.BlendTo(a);
					Jukebox.Inst.PlaySFX("Flourish_Star3");
					if (GlobalEmitters.Inst != null)
					{
						GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.checkpoint, star3.parent.position + new Vector3(0f, -0.25f, -1f));
					}
				}
				yield return WaitTimer.Wait(a.GetLength() / a.speed);
				if (numNewAchievements == 0 && unlockedWorldString == null)
				{
					reachedResultsEnd = true;
				}
				yield return WaitTimer.Wait(2.25f);
			}
		}
		else
		{
			if (lsd != null && levelTagID != null && levelTagID.Length != 0)
			{
				ArrayHelper.AddIfUnique(ref lsd.tagStars, levelTagID);
			}
			Jukebox.Inst.PlaySFX("Flourish_Star1");
			yield return WaitTimer.Wait(0.25f);
			Jukebox.Inst.PlaySFX("Flourish_Star2");
			yield return WaitTimer.Wait(0.25f);
			Jukebox.Inst.PlaySFX("Flourish_Star3");
		}
		numNewAchievements = newAchievements.Count;
		if (numNewAchievements != 0)
		{
			line.visible = true;
			float totalAchievementTime = 1f + (float)MathUtil.Min(3, numNewAchievements);
			float timePerAchievement = totalAchievementTime / (float)numNewAchievements;
			ClipState dance1 = Cordy.Inst.Rig.Player.GetAnimation<ClipState>("dance1");
			Cordy.Inst.Rig.Player.BlendTo(dance1);
			WrapMode prevWrap = dance1.wrapMode;
			dance1.wrapMode = WrapMode.Loop;
			for (int k = 0; k < numNewAchievements; k++)
			{
				resultsFlashAnim["icon_achievement"].FindSprite("achievement_action").EnableRendering(false);
				resultsFlashAnim["icon_achievement"].FindSprite("achievement_collection").EnableRendering(false);
				resultsFlashAnim["icon_achievement"].FindSprite("achievement_completion").EnableRendering(false);
				resultsFlashAnim["icon_achievement"].FindSprite("achievement_special").EnableRendering(false);
				switch (newAchievements[k].InGameImage)
				{
				case Achievement.InGameImage.Special:
					resultsFlashAnim["icon_achievement"].FindSprite("achievement_special").EnableRendering(true);
					break;
				case Achievement.InGameImage.Collection:
					resultsFlashAnim["icon_achievement"].FindSprite("achievement_collection").EnableRendering(true);
					break;
				case Achievement.InGameImage.Action:
					resultsFlashAnim["icon_achievement"].FindSprite("achievement_action").EnableRendering(true);
					break;
				case Achievement.InGameImage.Completion:
					resultsFlashAnim["icon_achievement"].FindSprite("achievement_completion").EnableRendering(true);
					break;
				}
				resultsFlashAnim.PlayTrack(3, 1f, LoopType.Clamp);
				Achievement.Data achievement = newAchievements[k];
				txt_achievementTitle.DrawLocalizedText(achievement.Title);
				if (achievement.state == Achievement.State.Unlocked)
				{
					achievement.state = Achievement.State.Popped;
				}
				yield return WaitTimer.Wait(timePerAchievement * 0.5f);
				if (k == numNewAchievements - 1 && unlockedWorldString == null)
				{
					reachedResultsEnd = true;
				}
				yield return WaitTimer.Wait(timePerAchievement * 0.5f);
				numNewAchievements = newAchievements.Count;
			}
			dance1.wrapMode = prevWrap;
			newAchievements.Clear();
			Achievement.Inst.Save(true);
		}
		if (unlockedWorldString != null)
		{
			Cordy.Inst.Rig.Player.BlendTo("amazed");
			string unlockMsg = string.Format(Text.Inst["WORLD_UNLOCKED"], Text.Inst[unlockedWorldString]);
			txt_unlocks.width += 32f;
			txt_unlocks.DrawLocalizedText(unlockMsg);
			resultsFlashAnim.PlayTrack(4, 1f, LoopType.Clamp);
			yield return WaitTimer.Wait(0.75f);
			reachedResultsEnd = true;
			yield return WaitTimer.Wait(2.25f);
		}
		reachedResultsEnd = true;
		if ((bool)resultsFlashAnim)
		{
			resultsFlashAnim.speed = -1f;
		}
		if (DeviceInfo.IsDecent && ((showCollectionScreen && (bool)star2 && (bool)star2.gameObject && star2.gameObject.activeInHierarchy) || (Purchase.InstExists && Purchase.Inst.IsPreviouslyPurchased() && showTimeScreen && (bool)star3 && (bool)star3.gameObject && star3.gameObject.activeInHierarchy) || unlockedWorldString != null) && RateMe.DidSignificantEvent())
		{
			yield return null;
			while (RateMe.IsRating())
			{
				yield return null;
			}
		}
		postpone2 = false;
	}

	private static bool CheckAllStar(ref bool gotAllStar, string starTag, ref List<Achievement.Data> newAchievements)
	{
		if (!gotAllStar && (bool)Achievement.Inst && (starTag == null || starTag.Length == 0) && GameStatus.Inst.starCountExcludingExtras >= GameStatus.TotalStarCount)
		{
			Achievement.Inst.Unlock("AllStar");
			gotAllStar = true;
			newAchievements = Achievement.Inst.mPopped;
			return true;
		}
		return false;
	}

	private IEnumerator DoALittleDance()
	{
		CordyFX fx = Cordy.Inst.GetComponent<CordyFX>();
		fx.disableAllFX = false;
		CordyInput.Inst.enabled = false;
		postpone = true;
		if (Cordy.Inst.Throw.IsLifting)
		{
			Cordy.Inst.Throw.TossHeldObject();
		}
		PoiResponder poiResponder = Cordy.Inst.GetComponent<PoiResponder>();
		if ((bool)poiResponder)
		{
			poiResponder.disable = true;
			poiResponder.nextTargetUpdate = 0f;
		}
		if (!Cordy.Inst.IsGrounded && Volt.Inst != null)
		{
			Volt.Inst.simulateBoostButton = true;
		}
		Quaternion prevRotorTargetRotation = Cordy.Inst.Rig.GetRotorTargetRotation();
		for (float t = 0f; t < 0.25f; t += RealTime.DeltaTime)
		{
			Cordy.Inst.Rig.SetRotorTarget(Vector3.zero, prevRotorTargetRotation);
			fx.moveSpeed = 1f;
			fx.SetIdleWeight(0f);
			yield return null;
		}
		float t2 = 0f;
		while (!reachedResultsEnd)
		{
			if (t2 < 0.5f)
			{
				Cordy.Inst.Rig.Player.BlendTo("talkToVolt");
			}
			Vector3 targetPos = resultsRoot.position;
			Vector3 localDiff = Cordy.Inst.Root.InverseTransformDirection(targetPos - Cordy.Inst.Root.position);
			localDiff.y = 0f;
			Cordy.Inst.Rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(localDiff) * Quaternion.Inverse(Cordy.Inst.Rig.Root.localRotation));
			float idleWeight = MathUtil.Min(1f, t2 * 0.35f);
			Cordy.Inst.Rig.SetRotorBlend((!(idleWeight < 0.99f)) ? 1f : MathUtil.Min(0.999999f, 0.99f + t2 * 0.01f));
			fx.moveSpeed = MathUtil.Max(0f, 1f - t2);
			fx.SetIdleWeight(idleWeight);
			yield return null;
			t2 += RealTime.DeltaTime;
		}
		fx.moveSpeed = 0f;
		Cordy.Inst.Rig.ResetRotorTarget();
		Cordy.Inst.Rig.ResetRotorBlend();
		fx.SetIdleWeight(1f);
		fx.disableAllFX = true;
		Jukebox.Inst.PlaySFX("SFX_CS_Reward");
		Cordy.Inst.Rig.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
		Cordy.Inst.Rig.Player.BlendTo("getCell");
		for (float t3 = 0f; t3 < 2f; t3 += RealTime.DeltaTime)
		{
			yield return null;
		}
		postpone = false;
	}

	public void WinLevelNow(Dispatcher sender)
	{
		PlanarStream.DisableAutomaticDespawn(base.transform);
		OnConnectionPreStarted(null);
		OnConnectionStarted(null);
		OnConnectionComplete(null);
		postpone2 = false;
		reachedResultsEnd = true;
	}
}
