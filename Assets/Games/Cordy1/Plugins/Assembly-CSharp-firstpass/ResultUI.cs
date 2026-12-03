using System.Collections;
using UnityEngine;

public class ResultUI : Dispatcher
{
	private class Result
	{
		public int gearCount;

		public int gearMaxCount;

		public bool isNewGearRecord;

		public int gearStars;

		public int gearMaxStars;

		public int gearGainedStars;

		public int gearRecordStars;

		public float playTime;

		public int goalTime;

		public bool isNewTimeRecord;

		public int timeStars;

		public int timeMaxStars;

		public int timeGainedStars;

		public int timeRecordStars;

		public int completionGainedStars;

		public bool isPerfect;

		public int score;

		public int highScore;

		public int currentStars;
	}

	public Anim resultPrefab;

	public AudioSource transitionIn;

	public AudioSource transitionOut;

	public AudioSource starSound1;

	public AudioSource starSound2;

	public AudioSource starSound3;

	public AudioSource ribbonSound;

	public AudioClip music;

	public GameObject confettiPrefab;

	public bool forceHideResultScreen;

	private static ResultUI mInst;

	private Anim mResultMenu;

	private bool mShowPurchaseDialog;

	private bool cancelPlayMusic;

	public static ResultUI Inst
	{
		get
		{
			return mInst;
		}
	}

	private Result CalculateResult(SaveManager.DataV2 saveData, SaveManager.DataV2.LevelRecord record, LevelData levelData)
	{
		CordyStatus component = Cordy.Inst.GetComponent<CordyStatus>();
		Result result = new Result();
		result.gearCount = component.gearCount;
		result.gearMaxCount = levelData.goalCollection;
		if (record.completed)
		{
			result.isNewGearRecord = component.gearCount > record.collection;
		}
		else
		{
			result.isNewGearRecord = component.gearCount >= levelData.goalCollection;
		}
		if (component.gearCount >= levelData.goalCollection)
		{
			result.gearStars = levelData.collectionStars;
			result.gearRecordStars = levelData.collectionStars;
			if (record.gearBeated)
			{
				result.gearGainedStars = 0;
			}
			else
			{
				result.gearGainedStars = levelData.collectionStars;
			}
		}
		else
		{
			result.gearStars = 0;
			result.gearGainedStars = 0;
			if (record.gearBeated)
			{
				result.gearRecordStars = levelData.collectionStars;
			}
			else
			{
				result.gearRecordStars = 0;
			}
		}
		result.gearMaxStars = levelData.collectionStars;
		result.playTime = component.playSeconds;
		result.goalTime = levelData.goalTime;
		if (record.completed)
		{
			result.isNewTimeRecord = record.time > (int)component.playSeconds;
		}
		else
		{
			result.isNewTimeRecord = false;
		}
		if ((int)component.playSeconds <= levelData.goalTime)
		{
			result.timeStars = levelData.timeTrialStars;
			result.timeRecordStars = levelData.timeTrialStars;
			if (record.timeBeated)
			{
				result.timeGainedStars = 0;
			}
			else
			{
				result.timeGainedStars = levelData.timeTrialStars;
			}
		}
		else
		{
			result.timeStars = 0;
			result.timeGainedStars = 0;
			if (record.timeBeated)
			{
				result.timeRecordStars = levelData.timeTrialStars;
			}
			else
			{
				result.timeRecordStars = 0;
			}
		}
		result.timeMaxStars = levelData.timeTrialStars;
		result.isPerfect = result.timeStars == result.timeMaxStars && result.gearStars == result.gearMaxStars;
		result.highScore = record.highScore;
		result.currentStars = saveData.currentStars;
		if (record.completed)
		{
			result.completionGainedStars = 0;
		}
		else
		{
			result.completionGainedStars = 1;
		}
		int num = 0;
		num += result.gearCount * 350;
		num += ((result.gearCount == result.gearMaxCount) ? 4000 : 0);
		float num2 = ((float)result.goalTime - result.playTime) * 0.3f;
		float num3 = 4000f;
		num3 += num2 * num2 * num2 * 7f;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		else if (num3 >= 9000000f)
		{
			num3 = 9000000f;
		}
		num += (int)num3;
		if (result.isPerfect)
		{
			num += 10000;
		}
		if ((record.gearBeated && !record.timeBeated && result.timeStars == result.timeMaxStars) || (record.timeBeated && !record.gearBeated && result.gearStars == result.gearMaxStars) || (record.gearBeated && record.timeBeated && result.isNewTimeRecord))
		{
			result.isPerfect = true;
		}
		result.score = num;
		return result;
	}

	private IEnumerator SaveData(SaveManager.DataV2 saveData, SaveManager.DataV2.LevelRecord record, Result res)
	{
		saveData.currentStars += res.timeGainedStars + res.gearGainedStars + res.completionGainedStars;
		saveData.totalStars += res.timeGainedStars + res.gearGainedStars + res.completionGainedStars;
		if (res.gearGainedStars > 0)
		{
			record.gearBeated = true;
		}
		if (res.timeGainedStars > 0)
		{
			record.timeBeated = true;
		}
		if (res.score > res.highScore)
		{
			record.highScore = res.score;
		}
		if (res.gearCount > record.collection)
		{
			record.collection = res.gearCount;
		}
		if (record.time > (int)res.playTime || record.time == 0)
		{
			record.time = (int)res.playTime;
		}
		SaveManager.Inst.StartSavingData(null);
		while (SaveManager.Inst.IsProcessing)
		{
			yield return null;
		}
	}

	private void HideUnneeded(Result res, Sprite[] gearStar, Sprite[] timeStar)
	{
		if (res.completionGainedStars != 0)
		{
			mResultMenu["icon_starBig2"].KeySprite.visible = false;
		}
		else
		{
			mResultMenu["icon_starBig2"].KeySprite.visible = true;
		}
		Sprite[] array = new Sprite[4]
		{
			mResultMenu["icon_gearStar1Empty"].KeySprite,
			mResultMenu["icon_gearStar2Empty"].KeySprite,
			mResultMenu["icon_gearStar3Empty"].KeySprite,
			mResultMenu["icon_gearStar4Empty"].KeySprite
		};
		for (int num = 3; num >= res.gearMaxStars; num--)
		{
			array[num].visible = false;
		}
		if (res.gearGainedStars != 0)
		{
			for (int i = 0; i < 4; i++)
			{
				gearStar[i].visible = false;
			}
		}
		else
		{
			for (int num2 = 3; num2 >= res.gearRecordStars; num2--)
			{
				gearStar[num2].visible = false;
			}
		}
		Sprite[] array2 = new Sprite[4]
		{
			mResultMenu["icon_timeStar1Empty"].KeySprite,
			mResultMenu["icon_timeStar2Empty"].KeySprite,
			mResultMenu["icon_timeStar3Empty"].KeySprite,
			mResultMenu["icon_timeStar4Empty"].KeySprite
		};
		for (int num3 = 3; num3 >= res.timeMaxStars; num3--)
		{
			array2[num3].visible = false;
		}
		if (res.timeGainedStars != 0)
		{
			for (int j = 0; j < 4; j++)
			{
				timeStar[j].visible = false;
			}
		}
		else
		{
			for (int num4 = 3; num4 >= res.timeRecordStars; num4--)
			{
				timeStar[num4].visible = false;
			}
		}
		if (!res.isNewGearRecord)
		{
			mResultMenu["stamp_newRecord"].KeySprite.visible = false;
		}
		if (!res.isNewTimeRecord)
		{
			mResultMenu["stamp_bestTime"].KeySprite.visible = false;
		}
		if (!res.isPerfect)
		{
			mResultMenu["ribbon_perfect"].KeySprite.visible = false;
		}
		if (res.completionGainedStars != 0)
		{
			mResultMenu["icon_starBig2"].KeySprite.visible = false;
		}
		if (Title.IsTitleCinematicPending())
		{
			mResultMenu["UI_btn_map"].KeySprite.visible = false;
			mResultMenu["UI_btn_replay"].KeySprite.visible = false;
		}
	}

	public int CountUp(int target, int current)
	{
		float curr = current;
		float num = target;
		float num2 = Ease.Towards(curr, num, 0.99f, RealTime.DeltaTime * 5f) + 10f;
		if (num - num2 <= 1f)
		{
			num2 = num;
		}
		return (int)num2;
	}

	public IEnumerator ShowResult()
	{
		Dialog.KillTutorials();
		CordyStatus status = Cordy.Inst.GetComponent<CordyStatus>();
		LevelData levelData = MetagameHelper.Inst.GetCurrentLevelData();
		if (levelData == null)
		{
			yield break;
		}
		SaveManager.DataV2 saveData = SaveManager.Inst.data;
		SaveManager.DataV2.LevelRecord record = SaveManager.Inst.GetCurrentLevelRecord();
		Result res = CalculateResult(saveData, record, levelData);
		mShowPurchaseDialog = false;
		if (!forceHideResultScreen)
		{
			string[] levelsToUnlock = levelData.levelsToUnlock;
			string[] array = levelsToUnlock;
			foreach (string levelToUnlock in array)
			{
				SaveManager.DataV2.LevelRecord unlockRecord = SaveManager.Inst.GetLevelRecord(levelToUnlock);
				if (unlockRecord != null)
				{
					if (!unlockRecord.IsPurchased())
					{
						mShowPurchaseDialog = true;
					}
					else
					{
						unlockRecord._unlocked = true;
					}
				}
			}
		}
		saveData.totalPlayTime += status.playSeconds;
		saveData.totalGears += status.gearCount;
		record.played = true;
		record._unlocked = true;
		if (levelData == null || !levelData.showResultScreen || forceHideResultScreen)
		{
			SaveManager.Inst.StartSavingData(null);
			Analytics.Inst.LevelFinished(false);
			yield break;
		}
		SceneHelper.Duplicate(confettiPrefab, Camera.main.transform.TransformPoint(new Vector3(0f, 5f, 5f)));
		mResultMenu = Object.Instantiate(resultPrefab) as Anim;
		mResultMenu.speed = 0f;
		mResultMenu.EnableRendering(false);
		Jukebox.StopMusic(1f);
		record.completed = true;
		UIButtonInfo btn_play = new UIButtonInfo(mResultMenu["UI_btn_play"], 0.2f, 0.2f);
		UIButtonInfo btn_replay = new UIButtonInfo(mResultMenu["UI_btn_replay"], 0.2f, 0.2f);
		UIButtonInfo btn_map = new UIButtonInfo(mResultMenu["UI_btn_map"], 0.2f, 0.2f);
		UIButtonInfo[] buttons = new UIButtonInfo[3] { btn_play, btn_replay, btn_map };
		SelectableButtonInfo select_btn_play = btn_play.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo select_btn_replay = btn_replay.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo select_btn_map = btn_map.CreateSelectableInfoFromUIInfo();
		select_btn_play.left = select_btn_replay;
		select_btn_play.left2 = select_btn_map;
		select_btn_replay.left = select_btn_map;
		select_btn_replay.right = select_btn_play;
		select_btn_map.right = select_btn_replay;
		select_btn_map.right2 = select_btn_play;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[3] { select_btn_play, select_btn_replay, select_btn_map };
		ChainOfCommand.Callback touchCb = (TouchRef touchRef) =>
		{
			UIButtonInfo.OnTouched(buttons, touchRef);
			return false;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb);
		IEnumerator save = SaveData(saveData, record, res);
		while (save.MoveNext())
		{
			yield return null;
		}
		Sprite[] gearStar = new Sprite[4]
		{
			mResultMenu["icon_starBig1"].KeySprite,
			mResultMenu["icon_gearStar2Full"].KeySprite,
			mResultMenu["icon_gearStar3Full"].KeySprite,
			mResultMenu["icon_gearStar4Full"].KeySprite
		};
		Sprite[] timeStar = new Sprite[4]
		{
			mResultMenu["icon_starBig"].KeySprite,
			mResultMenu["icon_timeStar2Full"].KeySprite,
			mResultMenu["icon_timeStar3Full"].KeySprite,
			mResultMenu["icon_timeStar4Full"].KeySprite
		};
		mResultMenu["txt_lvl"].KeyTextField.DrawText(levelData.levelDisplayName);
		mResultMenu["txt_goalNum"].KeyTextField.DrawText(UIHelper.FormatTime(levelData.goalTime));
		mResultMenu["txt_hightScoreNum"].KeyTextField.DrawText(UIHelper.FormatNumber(res.highScore));
		mResultMenu["txt_scoreNum"].KeyTextField.DrawText(UIHelper.FormatNumber(res.score));
		mResultMenu["txt_timeNum"].KeyTextField.DrawText(UIHelper.FormatTime((int)res.playTime));
		mResultMenu["txt_collectedNum"].KeyTextField.DrawText(res.gearCount + "/" + res.gearMaxCount);
		transitionIn.Play();
		mResultMenu.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		mResultMenu.EnableRendering(true);
		HideUnneeded(res, gearStar, timeStar);
		mResultMenu.PlayTrack(1, 1f, LoopType.Clamp);
		while (!mResultMenu.AtEnd)
		{
			yield return null;
		}
		if (res.completionGainedStars != 0)
		{
			starSound1.Play();
			mResultMenu["icon_starBig2"].KeySprite.visible = true;
			mResultMenu.PlayTrack(2, 1f, LoopType.Clamp);
			while (!mResultMenu.AtEnd)
			{
				yield return null;
			}
			Analytics.Inst.LevelFinished(true);
		}
		else
		{
			Analytics.Inst.LevelFinished(false);
		}
		if (res.gearGainedStars != 0)
		{
			Analytics.Inst.LevelEvent("CollectionBeated");
			starSound2.Play();
			for (int i2 = 0; i2 < res.gearRecordStars; i2++)
			{
				gearStar[i2].visible = true;
			}
			mResultMenu.PlayTrack(3, 1f, LoopType.Clamp);
			while (!mResultMenu.AtEnd)
			{
				yield return null;
			}
		}
		if (res.timeGainedStars != 0)
		{
			Analytics.Inst.LevelEvent("TimeTrialBeated");
			starSound3.Play();
			for (int i3 = 0; i3 < res.timeRecordStars; i3++)
			{
				timeStar[i3].visible = true;
			}
			mResultMenu.PlayTrack(4, 1f, LoopType.Clamp);
			while (!mResultMenu.AtEnd)
			{
				yield return null;
			}
		}
		mResultMenu.PlayTrack(5, 1f, LoopType.Clamp);
		while (!mResultMenu.AtEnd)
		{
			yield return null;
		}
		if (res.isPerfect)
		{
			starSound1.Play();
			starSound2.Play();
			starSound3.Play();
			ribbonSound.Play();
		}
		mResultMenu.PlayTrack(6, 1f, LoopType.Clamp);
		while (!mResultMenu.AtEnd)
		{
			yield return null;
		}
		if (res.score > res.highScore)
		{
			int current = res.highScore;
			while (current != res.score)
			{
				current = CountUp(res.score, current);
				mResultMenu["txt_hightScoreNum"].KeyTextField.DrawText(UIHelper.FormatNumber(current));
				for (float t = 0f; t < 0.05f; t += RealTime.DeltaTime)
				{
					yield return null;
				}
			}
		}
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_play);
		mResultMenu.PlayTrack(7, 1f, LoopType.Clamp);
		while (!mResultMenu.AtEnd)
		{
			yield return null;
		}
		StartCoroutine(PlayMusicAfter(2f));
		while (((!GameInput.GetKeyDown(KeyCode.Return) && !GameInput.GetKeyDown((KeyCode)10) && !GameInput.GetKeyDown(KeyCode.JoystickButton0)) || UpdateMgr.Inst.ConfirmedHasNavigationKeyboard) && !GameInput.GetKeyDown(GameScope.BackKey) && !GameInput.GetKeyDown(KeyCode.JoystickButton3))
		{
			if (btn_play.clicked)
			{
				btn_play.clicked = false;
				break;
			}
			if (btn_replay.clicked)
			{
				btn_replay.clicked = false;
				mShowPurchaseDialog = false;
				MetagameHelper.Inst.ReloadCurrentLevel();
				break;
			}
			if (btn_map.clicked)
			{
				btn_map.clicked = false;
				mShowPurchaseDialog = false;
				MetagameHelper.Inst.ShowMapAtEnd();
				break;
			}
			yield return null;
		}
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		cancelPlayMusic = true;
		if (!mShowPurchaseDialog && !MetagameHelper.Inst.WillShowMapAtEnd())
		{
			Jukebox.PlayMusic(null, 1f);
		}
		transitionOut.Play();
		mResultMenu.PlayTrack(1, -2f, LoopType.Clamp);
		while (!mResultMenu.AtStart)
		{
			yield return null;
		}
		mResultMenu.PlayTrack(0, -2f, LoopType.Clamp);
		while (!mResultMenu.AtStart)
		{
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		mResultMenu.EnableRendering(false);
		if (mShowPurchaseDialog)
		{
			mShowPurchaseDialog = false;
			IEnumerator flow = PurchaseUI.Inst.PurchaseFullGameFlow(true);
			while (flow.MoveNext())
			{
				yield return null;
			}
		}
		SaveManager.DataV2.LevelRecord lvl = SaveManager.Inst.GetLevelRecord("Puzzle02-01");
		if (lvl != null && lvl.completed && RateMe.DidSignificantEvent())
		{
			yield return null;
			while (RateMe.IsRating())
			{
				yield return null;
			}
		}
	}

	private IEnumerator PlayMusicAfter(float delay)
	{
		for (float t = 0f; t < delay; t += RealTime.DeltaTime)
		{
			yield return null;
		}
		if (!cancelPlayMusic)
		{
			Jukebox.PlayMusic(music);
		}
	}

	private void Start()
	{
		mInst = this;
	}
}
