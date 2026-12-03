using System;
using System.Collections;
using UnityEngine;

public class TitleSequence : MonoBehaviour
{
	private enum UIScreenIndex
	{
		Title = 0,
		Done = 1
	}

	private const int kTitleTrackAppear = 0;

	private const int kTitleTrackPulse = 1;

	private const int kTitleTrackLoop = 2;

	private const int kTitleTrackPress = 3;

	private const int kTitleTrackRelease = 4;

	private const int kTitleTrackVanish = 5;

	private const int kControlsTrackAppear = 0;

	private const int kControlsTrackPulse = 1;

	private const int kControlsTrackLoop = 2;

	private const int kControlsTrackPress = 3;

	private const int kControlsTrackRelease = 4;

	private const int kControlsTrackVanish = 5;

	private const int kResultsTrackFaceIdle = 0;

	private const int kResultsTrackFaceDisappear = 1;

	private const int kResultsTrackResults1Appear = 2;

	private const int kResultsTrackResults2Appear = 3;

	private const int kResultsTrackLevelCompleted = 4;

	private const int kResultsTrackResults3Appear = 5;

	private const int kResultsTrackTutorialGears = 6;

	private const int kResultsTrackTutorialJump = 7;

	private const int kResultsTrackTutorialDoubleJump = 8;

	private const int kResultsTrackTutorialMagnetic = 9;

	private const int kResultsTrackTutorialVolt = 10;

	private const int kResultsTrackTutorialPushBlock = 11;

	private const int kResultsTrackTutorialMove4 = 12;

	private const int kResultsTrackTutorialMove3 = 13;

	private const int kResultsTrackTextDisappear = 14;

	private const int kResultsTrackFaceReturn = 15;

	private const int kResultsV2TrackAppear = 0;

	private const int kResultsV2TrackButtonPress = 1;

	private const int kResultsV2TrackButtonRelease = 2;

	private const int kAchievementLPSTrackAppear = 0;

	private const int kAchievementLPSButtonPress = 1;

	private const int kAchievementLPSButtonRelease = 2;

	private const int kNumTips = 17;

	public AnimationPlayer logo;

	public Cutscene cutscene;

	public Transform curtain;

	public GameObject cameraRegion;

	public Transform resultsRoot;

	public GameObject[] nonInfinityDecos;

	public Anim titleScreenPrefab;

	public Anim controlSelectionPrefab;

	public Anim resultsPrefab;

	public Anim achievementLPSPrefab;

	public Anim achievementLPSBannerPrefab;

	public Anim achievementIconPrefab;

	public Cutscene firstFallCutscenePrefab;

	public static TitleSequence Inst;

	private bool skipOptions;

	private bool isReset;

	private bool isActive;

	private bool touchSkipRequested;

	private bool buttonsMovedDown;

	private bool isCurtainOpen;

	private bool resultsV2Visible;

	private CoroutineHandle runInCoro;

	private UIScreenIndex currentUIScreen;

	private CoroutineHandle ShowAchievementReview(Dispatcher sender = null)
	{
		return UpdateMgr.Inst.StartSequence(null, DoAchievementReview(), SequenceType.RealTime, true);
	}

	private CoroutineHandle ShowResultsV2(Dispatcher sender = null)
	{
		return UpdateMgr.Inst.StartSequence(null, DoResultsV2(), SequenceType.RealTime, true);
	}

	public void Restart()
	{
		if (!isActive)
		{
			skipOptions = true;
			isReset = true;
			SceneMgr.Inst.PauseStreams();
			UpdateMgr.Inst.StartSequence(null, DoTitleSequence(), SequenceType.RealTime, true);
			if (cameraRegion != null)
			{
				cameraRegion.active = true;
			}
		}
	}

	private void Awake()
	{
		Inst = this;
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	private void Start()
	{
		if (!ResumeData.Inst.resume || !ResumeSequence.Inst.active)
		{
			SceneMgr.Inst.PauseStreams();
			MetagameHelper.Inst.onCustomIntro += OnCustomIntro;
			UpdateMgr.Inst.StartSequence(ref runInCoro, null, DoCordyRunIn());
			HideObjects();
			Flurry.Inst.endTimedEvent("FunnelBootToPlay_Loading");
			FlurryHelper.Inst.flurryLogEvent("FunnelBootToPlay_Title", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay()));
		}
	}

	private void OnCustomIntro(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTitleSequence(), SequenceType.RealTime, true);
	}

	public void OnDeathStarted()
	{
		Animation[] componentsInChildren = curtain.GetComponentsInChildren<Animation>();
		foreach (Animation animation in componentsInChildren)
		{
			foreach (AnimationState item in animation)
			{
				item.normalizedTime = 0f;
			}
		}
	}

	public bool IsOnTitleScreen()
	{
		return isActive && !isReset;
	}

	private void HideObjects()
	{
		if (logo != null)
		{
			SceneHelper.EnableRenderersRecursively(logo, false);
		}
		Anim anim = null;
		if (resultsRoot != null)
		{
			if (CordyStatus.Inst.tapChanceGameTokenCount > 0)
			{
				Anim[] componentsInChildren = resultsRoot.GetComponentsInChildren<Anim>(true);
				if (componentsInChildren.Length > 0)
				{
					anim = componentsInChildren[0];
				}
				anim.PlayTrack(14, 1f, LoopType.Clamp);
				anim.EnableRendering(false);
			}
			else
			{
				resultsRoot.gameObject.SetActiveRecursively(false);
			}
		}
		SceneHelper.EnableRenderersRecursively(Volt.Inst, false);
	}

	private IEnumerator DoTitleSequence()
	{
		Memory.ReleaseUnused();
		Purchase.Inst.PauseNotification(true);
		Achievement.Inst.PausePop(true);
		isActive = true;
		CordyInput.Inst.enabled = false;
		CoroutineHandle disableInputCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, DoForceDisableInputHack(), SequenceType.RealTime, true);
		SceneHelper.EnableRenderersRecursively(Volt.Inst, false);
		if (StoreUI.Inst != null)
		{
			StoreUI.Inst.enabled = true;
		}
		HideObjects();
		CordyStatus.Inst.voltTokenCount = Purchase.Inst.VoltInitialTokenCount;
		HUD.Inst.SetVoltText();
		Jukebox.Inst.PlayMusic("BGM_CS_Title");
		if (!isReset)
		{
			Purchase.Inst.CheckPreviousPurchase();
		}
		yield return null;
		yield return null;
		yield return null;
		Anim resultsAnim = null;
		if (resultsRoot != null)
		{
			Anim[] resultsAnims = resultsRoot.GetComponentsInChildren<Anim>(true);
			if (resultsAnims.Length > 0)
			{
				resultsAnim = resultsAnims[0];
			}
			if (isReset)
			{
				GameCenter.ReportScore((int)(CordyStatus.Inst.leaderboardHeight * 100f), "com.silvertree.cordysky.height");
				if (History.Inst != null)
				{
					History.Inst.Reset(CordyStatus.Inst.leaderboardHeight);
				}
				CordyStatus.Inst.leaderboardHeight = 0f;
			}
		}
		if (isReset)
		{
			for (float t = 0f; t < 3f; t += RealTime.DeltaTime)
			{
				yield return null;
			}
			Achievement.Inst.Save();
			GamePrefs.SaveForce();
		}
		if (isReset && CordyStatus.Inst.tapChanceGameTokenCount > 0)
		{
			Analytics.Inst.Track1stRun("funnel_1st_tapGame");
			yield return UpdateMgr.Inst.StartSequence(null, DoOpenCurtains(), SequenceType.RealTime, true);
			yield return UpdateMgr.Inst.StartSequence(null, DoMoveScreen(), SequenceType.RealTime, true);
			yield return TapChanceGameUI.Inst.Show();
			UpdateMgr.Inst.StartSequence(null, DoMoveScreen(false), SequenceType.RealTime, true);
		}
		if (isReset)
		{
			Analytics.Inst.ReportGaerCountGamePlay();
			Achievement.Inst.ReportFell();
		}
		if (isReset && !Options.Inst.showedFirstFallCutscene && firstFallCutscenePrefab != null && Purchase.Inst.CanBuyMagneticTouchLevel1())
		{
			Analytics.Inst.Track1stRun("funnel_1st_voltSpeaks");
			Options.Inst.showedFirstFallCutscene = true;
			Cutscene firstFallCutscene = SceneHelper.Duplicate(firstFallCutscenePrefab);
			yield return firstFallCutscene.Show();
			UnityEngine.Object.Destroy(firstFallCutscene.gameObject);
			Options.Inst.Save();
		}
		if ((isReset && Achievement.Inst.mPopped.Count > 0) || isReset)
		{
			VignetteFX.Enable(true);
			VignetteFX.EnableRender(false);
			Camera cam = Camera.main;
			Color savedBackgroundColor = cam.backgroundColor;
			CameraClearFlags savedClearFlags = cam.clearFlags;
			cam.backgroundColor = new Color32(0, 38, 58, byte.MaxValue);
			cam.clearFlags = CameraClearFlags.Color;
			SkyPanelFX.forcePause = true;
			if (isReset && Achievement.Inst.mPopped.Count > 0)
			{
				yield return ShowAchievementReview();
			}
			if (isReset)
			{
				yield return ShowResultsV2();
			}
			while (resultsV2Visible)
			{
				yield return null;
			}
			SkyPanelFX.forcePause = false;
			cam.backgroundColor = savedBackgroundColor;
			cam.clearFlags = savedClearFlags;
			VignetteFX.Enable(false);
			VignetteFX.EnableRender(true);
		}
		yield return null;
		ChainOfCommand.Callback touchSkipCb = (TouchRef touchRef) =>
		{
			touchSkipRequested = true;
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchSkipCb, 19900, string.Empty);
		CoroutineHandle skipCheckCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, CheckTouchSkipButtons(), SequenceType.RealTime, true);
		if (!isReset)
		{
			yield return UpdateMgr.Inst.StartSequence(null, WaitForSecondsInterruptible(1.15f), SequenceType.RealTime, true);
		}
		if (logo != null)
		{
			logo.BlendTo("skyLogoShowUp");
			yield return null;
			SceneHelper.EnableRenderersRecursively(logo, true);
		}
		if (!isReset || Options.Inst.tutorialOn)
		{
			OpenCurtains();
		}
		if (!isReset)
		{
			yield return UpdateMgr.Inst.StartSequence(null, WaitForSecondsInterruptible(1.35f), SequenceType.RealTime, true);
		}
		currentUIScreen = UIScreenIndex.Title;
		if (!isReset)
		{
			while (currentUIScreen == UIScreenIndex.Title)
			{
				IEnumerator seq = DoTitleScreenUI();
				yield return UpdateMgr.Inst.StartSequence(null, seq, SequenceType.RealTime, true);
			}
		}
		if (logo != null)
		{
			logo.BlendTo("skyLogoFlyOut");
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchSkipCb);
		UpdateMgr.Inst.StopSequence(skipCheckCoroutine);
		CoroutineHandle closeCurtainsSequence = null;
		if (!isReset || Options.Inst.tutorialOn)
		{
			closeCurtainsSequence = UpdateMgr.Inst.StartSequence(null, DoCloseCurtains(), SequenceType.RealTime, true);
		}
		else
		{
			SnapCurtainsOpen();
		}
		UpdateMgr.Inst.StartSequence(null, DoKillLogo(), SequenceType.RealTime, true);
		bool justShowedCutscene = false;
		if (Options.Inst.tutorialOn && !Options.Inst.infiniteMode)
		{
			if (!skipOptions && !Options.Inst.showedFirstCutscene)
			{
				yield return UpdateMgr.Inst.StartSequence(null, WaitForSecondsInterruptible(1f), SequenceType.RealTime, true);
				yield return cutscene.Show();
				Options.Inst.showedFirstCutscene = true;
				Options.Inst.Save();
				justShowedCutscene = true;
			}
			UpdateMgr.Inst.StopSequence(closeCurtainsSequence);
			closeCurtainsSequence = null;
			OpenCurtains();
			UpdateMgr.Inst.StartSequence(null, DoMoveTutorial(resultsAnim), SequenceType.Normal, true);
			if (justShowedCutscene)
			{
				yield return WaitTimer.Wait(2f);
			}
		}
		CordyInput.Inst.enabled = true;
		UpdateMgr.Inst.StopSequence(disableInputCoroutine);
		if (Options.Inst.tutorialOn && !Options.Inst.infiniteMode)
		{
			yield return WaitTimer.Wait(1f);
		}
		if (!isReset)
		{
			if (FlurryHelper.Inst.gameStartsThisSession == 0)
			{
				FlurryHelper.Inst.flurryLogEvent("FunnelBootToPlay_GameStart", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay()));
			}
			FlurryHelper.Inst.savedData.timeElapsedThisGame = DateTime.Now.ToOADate();
			FlurryHelper.Inst.flurryLogEvent("Gameplay_GameStart", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.ConsecutiveGames(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles()));
			FlurryHelper.Inst.flurryLogEvent("FunnelBootToPlay_ControlSelect", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay()), true);
			FlurryHelper.Inst.savedData.timesPlayed++;
			FlurryHelper.Inst.consecutiveGame++;
			FlurryHelper.Inst.gameStartsThisSession++;
			FlurryHelper.Inst.RecordControlsUsed();
			FlurryHelper.Inst.gameInProgress = true;
		}
		OnTitleSequenceDone();
		Purchase.Inst.PauseNotification(false);
		Achievement.Inst.PausePop(false);
	}

	private IEnumerator DoAchievementReview()
	{
		if (achievementIconPrefab == null || achievementLPSPrefab == null || achievementLPSBannerPrefab == null)
		{
			yield break;
		}
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.AchievementReviewMenu;
		Anim achievementLPSAnim = null;
		Anim achievementLPSBannerAnim = null;
		achievementLPSAnim = UnityEngine.Object.Instantiate(achievementLPSPrefab) as Anim;
		achievementLPSBannerAnim = UnityEngine.Object.Instantiate(achievementLPSBannerPrefab) as Anim;
		UIButtonInfo btn_next = new UIButtonInfo(achievementLPSBannerAnim["btn_next"], 1, 2, 0.2f, 0.2f, 0.2f, 0.2f);
		UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_next };
		SelectableButtonInfo select_btn_next = btn_next.CreateSelectableInfo();
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[1] { select_btn_next };
		btn_next.onPressStarted = (Delegates.Action)Delegate.Combine(btn_next.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_next.onPressPaused = (Delegates.Action)Delegate.Combine(btn_next.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_next.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_next.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_next);
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, "DoAchievementReview");
		achievementLPSAnim.EnableRendering(true);
		achievementLPSAnim.PlayTrack(0, 1f, LoopType.Clamp);
		achievementLPSBannerAnim.EnableRendering(true);
		achievementLPSBannerAnim.PlayTrack(0, 1f, LoopType.Clamp);
		AnimLayer slot0Layer = achievementLPSAnim["panel_achievement"];
		Transform template = slot0Layer.Root;
		GameObject sliderGO = new GameObject("slider");
		Transform slider = sliderGO.transform;
		slider.parent = template.parent;
		slider.localPosition = Vector3.zero;
		slider.localRotation = Quaternion.identity;
		slider.localScale = Vector3.one;
		template.parent = slider;
		Anim icons = SceneHelper.Duplicate(achievementIconPrefab);
		icons.EnableRendering(false);
		RescaleScreenFX scaler = icons.GetComponentInChildren<RescaleScreenFX>();
		scaler.xAnchor = RescaleScreenFX.XAnchor.Center;
		scaler.yAnchor = RescaleScreenFX.YAnchor.Center;
		GameObject goFollower = new GameObject("Follower");
		Follower follower = goFollower.AddComponent<Follower>();
		Transform transFollower = goFollower.transform;
		transFollower.parent = scaler.transform;
		transFollower.localPosition = Vector3.zero;
		transFollower.localRotation = Quaternion.identity;
		transFollower.localScale = Vector3.one;
		icons["base"].transform.parent = transFollower;
		AchievementSlot[] slots = new AchievementSlot[Achievement.Inst.mPopped.Count];
		for (int i = 0; i < Achievement.Inst.mPopped.Count; i++)
		{
			if (i == 0)
			{
				GameObject go = new GameObject("slot0");
				Transform trans = go.transform;
				trans.parent = template.parent;
				trans.localPosition = Vector3.zero;
				trans.localRotation = Quaternion.identity;
				trans.localScale = Vector3.one;
				template.parent = trans;
				slots[0] = go.AddComponent<AchievementSlot>();
				slots[0].description = slot0Layer.FindTextField("txt_achievementDiscription");
				slots[0].title = slot0Layer.FindTextField("txt_achievementTitle");
				follower.target = slider;
				follower.offset = new Vector3(218.65f, -394f - 230f * (float)i, 0f);
				follower.doNotFollow = true;
				slots[0].icons = follower.GetComponentsInChildren<Sprite>();
				slots[0].follower = follower;
				slots[0].panel = slots[0].GetComponentInChildren<Sprite>();
			}
			else
			{
				Transform trans2 = SceneHelper.Duplicate(slots[0].transform);
				trans2.gameObject.name = "slot" + i;
				trans2.parent = slider;
				trans2.localPosition = new Vector3(0f, -230f * (float)i, 0f);
				trans2.localRotation = Quaternion.identity;
				trans2.localScale = Vector3.one;
				slots[i] = trans2.GetComponent<AchievementSlot>();
				Transform dupFollower = SceneHelper.Duplicate(transFollower);
				dupFollower.gameObject.name = "Follower" + i;
				dupFollower.parent = transFollower.parent;
				dupFollower.localPosition = Vector3.zero;
				dupFollower.localRotation = Quaternion.identity;
				dupFollower.localScale = Vector3.one;
				Follower follower2 = dupFollower.GetComponent<Follower>();
				follower2.target = slider;
				follower2.offset = new Vector3(218.65f, -394f - 230f * (float)i, 0f);
				follower2.doNotFollow = true;
				slots[i].icons = dupFollower.GetComponentsInChildren<Sprite>();
				slots[i].follower = follower2;
				slots[i].panel = slots[i].GetComponentInChildren<Sprite>();
			}
			yield return null;
		}
		achievementLPSAnim.Batch.Reinitialize();
		icons.Batch.Reinitialize();
		achievementLPSAnim.EnableRendering(false);
		icons.EnableRendering(false);
		yield return null;
		for (int i2 = 0; i2 < slots.Length; i2++)
		{
			slots[i2].title.transform.localPosition += new Vector3(0f, 16f, 0f);
			slots[i2].title.maxWidth = 300f;
			slots[i2].title.ForceTextOutlineColor();
			slots[i2].title.DrawLocalizedText(Achievement.Inst.mPopped[i2].Title);
			slots[i2].description.transform.localPosition += new Vector3(0f, 16f, 0f);
			slots[i2].description.width = 300f;
			slots[i2].description.maxLines = 3;
			slots[i2].description.ForceTextOutlineColor();
			slots[i2].description.DrawLocalizedText(Achievement.Inst.mPopped[i2].Description);
			yield return null;
		}
		NewDialog.EnableSpinner(false);
		while (NewDialog.IsShowingSpin)
		{
			yield return null;
		}
		achievementLPSBannerAnim["btn_next"].KeyTextField.DrawLocalizedText(Text.Inst["NEXT"]);
		yield return null;
		achievementLPSAnim.PlayTrack(0, 1f, LoopType.Clamp);
		achievementLPSAnim.EnableRendering(true);
		while (!achievementLPSAnim.AtEnd)
		{
			yield return null;
		}
		icons.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		icons.EnableRendering(true);
		for (int i3 = 0; i3 < slots.Length; i3++)
		{
			for (int j = 0; j < slots[i3].icons.Length; j++)
			{
				if (slots[i3].icons[j].gameObject.name != "base" && slots[i3].icons[j].gameObject.name != Achievement.Inst.mPopped[i3].InGameImage.ToString())
				{
					slots[i3].icons[j].visible = false;
				}
			}
		}
		achievementLPSAnim.Batch.MarkDirty();
		float slideSpeed = 0f;
		ChainOfCommand.Callback customTouchCb = (TouchRef touchRef) =>
		{
			Vector2 normalizedPosition = touchRef.NormalizedPosition;
			float slidePrevY = normalizedPosition.y;
			if (0.15f < normalizedPosition.x && normalizedPosition.x < 0.85f && 0.15f < normalizedPosition.y && normalizedPosition.y < 0.85f)
			{
				touchRef.onMove += (TouchRef touchRef2) =>
				{
					Vector2 normalizedPosition2 = touchRef2.NormalizedPosition;
					float num = normalizedPosition2.y - slidePrevY;
					slidePrevY = normalizedPosition2.y;
					slideSpeed = num * achievementLPSAnim.Batch.canvasHeight / RealTime.DeltaTime;
				};
				return false;
			}
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20048, string.Empty);
		InputMgr.Inst.onTouchBegin.Subscribe(customTouchCb, 20049, string.Empty);
		float slidePos = 0f;
		float slidePosMax = 230f * (float)(slots.Length - 2);
		float slideCurrentSpeed = 0f;
		if (slidePosMax < 0f)
		{
			slidePosMax = 0f;
		}
		while (true)
		{
			MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.AchievementReviewMenu;
			yield return null;
			if (btn_next.clicked)
			{
				break;
			}
			if (ButtonMgr.Inst.downButton.IsPressed)
			{
				slideSpeed = 400f;
			}
			else if (ButtonMgr.Inst.upButton.IsPressed)
			{
				slideSpeed = -400f;
			}
			slideCurrentSpeed = Ease.Towards(slideCurrentSpeed, slideSpeed * 2f, 0.9f, RealTime.DeltaTime);
			if (slideCurrentSpeed < 0f && slidePos < 230f)
			{
				slideCurrentSpeed *= 0.98f;
			}
			if (slideCurrentSpeed > 0f && slidePos > slidePosMax - 230f)
			{
				slideCurrentSpeed *= 0.98f;
			}
			if (MathUtil.Abs(slideCurrentSpeed) > 0.0001f)
			{
				slidePos += slideCurrentSpeed * RealTime.DeltaTime;
				if (slidePos < 0f)
				{
					slidePos = 0f;
				}
				if (slidePos > slidePosMax)
				{
					slidePos = slidePosMax;
				}
				Vector3 localPosition = (slider.localPosition = new Vector3(0f, slidePos, 0f));
				achievementLPSAnim.Batch.MarkDirty();
				icons.Batch.MarkDirty();
				for (int i4 = 0; i4 < slots.Length; i4++)
				{
					slots[i4].follower.Set(localPosition);
				}
			}
			yield return null;
		}
		btn_next.clicked = false;
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		achievementLPSAnim.PlayTrack(0, -1f, LoopType.Clamp);
		achievementLPSBannerAnim.PlayTrack(0, -1f, LoopType.Clamp);
		icons.PlayTrack(0, -1f, LoopType.Clamp);
		while (!achievementLPSAnim.AtStart || !achievementLPSBannerAnim)
		{
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(customTouchCb);
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		achievementLPSBannerAnim.Dispose();
		achievementLPSAnim.Dispose();
		icons.Dispose();
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
		Memory.ReleaseUnused();
	}

	private IEnumerator DoResultsV2()
	{
		resultsV2Visible = true;
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.ResultsMenu;
		FlurryHelper.Inst.flurryLogEvent("FunnelPostGame_Results", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.CurrentMaxHeight("FellFromHeight"), FlurryHelper.Inst.AchievementsEarned(), FlurryHelper.Inst.FirstTime()), true);
		Anim resultsV2Anim = null;
		if (resultsPrefab != null && isReset)
		{
			resultsV2Anim = UnityEngine.Object.Instantiate(resultsPrefab) as Anim;
			resultsV2Anim.speed = 0f;
			resultsV2Anim.EnableRendering(false);
			UIButtonInfo btn_leaderboard = new UIButtonInfo(resultsV2Anim["btn_leaderboard"], 1, 2, 0.2f, 0.2f, 0.2f, 0.2f);
			UIButtonInfo btn_achievements = new UIButtonInfo(resultsV2Anim["btn_achievements"], 1, 2, 0.2f, 0.2f, 0.2f, 0.2f);
			UIButtonInfo btn_playAgain = new UIButtonInfo(resultsV2Anim["btn_playAgain"], 1, 2, 0.2f, 0.5f, 0.05f, 0.2f);
			UIButtonInfo btn_store = new UIButtonInfo(resultsV2Anim["btn_store"], 1, 2, 0.2f, 0.5f, 0.05f, 0.2f);
			UIButtonInfo[] buttons = new UIButtonInfo[4] { btn_leaderboard, btn_achievements, btn_playAgain, btn_store };
			SelectableButtonInfo select_btn_leaderboard = btn_leaderboard.CreateSelectableInfo();
			SelectableButtonInfo select_btn_achievements = btn_achievements.CreateSelectableInfo();
			SelectableButtonInfo select_btn_playAgain = btn_playAgain.CreateSelectableInfo();
			SelectableButtonInfo select_btn_store = btn_store.CreateSelectableInfo();
			select_btn_leaderboard.right = select_btn_achievements;
			select_btn_leaderboard.down = select_btn_playAgain;
			select_btn_achievements.left = select_btn_leaderboard;
			select_btn_achievements.down = select_btn_playAgain;
			select_btn_playAgain.right = select_btn_store;
			select_btn_playAgain.up = select_btn_leaderboard;
			select_btn_store.left = select_btn_playAgain;
			select_btn_store.up = select_btn_achievements;
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[4] { select_btn_leaderboard, select_btn_achievements, select_btn_playAgain, select_btn_store };
			select_btn_playAgain.sizeAdjust = new Vector3(-20f, -16f, 0f);
			select_btn_store.sizeAdjust = new Vector3(-20f, -16f, 0f);
			btn_leaderboard.onPressStarted = (Delegates.Action)Delegate.Combine(btn_leaderboard.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			btn_leaderboard.onPressPaused = (Delegates.Action)Delegate.Combine(btn_leaderboard.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			btn_leaderboard.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_leaderboard.onPressConfirmed, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
			}));
			btn_achievements.onPressStarted = (Delegates.Action)Delegate.Combine(btn_achievements.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			btn_achievements.onPressPaused = (Delegates.Action)Delegate.Combine(btn_achievements.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			btn_achievements.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_achievements.onPressConfirmed, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
			}));
			btn_playAgain.onPressStarted = (Delegates.Action)Delegate.Combine(btn_playAgain.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			btn_playAgain.onPressPaused = (Delegates.Action)Delegate.Combine(btn_playAgain.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			btn_playAgain.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_playAgain.onPressConfirmed, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
			}));
			btn_store.onPressStarted = (Delegates.Action)Delegate.Combine(btn_store.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			btn_store.onPressPaused = (Delegates.Action)Delegate.Combine(btn_store.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			btn_store.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_store.onPressConfirmed, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
			}));
			SelectableButtonInfo first_select_btn = select_btn_playAgain;
			bool directToMagneticTouch1 = false;
			SelectableButtonInfo[] arrowSelectInfos = null;
			if (Purchase.Inst.CanBuyMagneticTouchLevel1())
			{
				directToMagneticTouch1 = true;
				SelectableButtonInfo arrow_btn_store = btn_store.CreateSelectableInfo();
				arrow_btn_store.pressOverlayTrack = -1;
				arrow_btn_store.releaseOverlayTrack = -1;
				arrow_btn_store.sizeAdjust = new Vector3(16f, 64f, 0f);
				arrowSelectInfos = new SelectableButtonInfo[1] { arrow_btn_store };
				SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
				first_select_btn = select_btn_store;
			}
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, first_select_btn);
			ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, "DoResultsV2");
			resultsV2Anim["txt_height"].KeyTextField.DrawLocalizedText(Text.Inst["HEIGHT:"]);
			resultsV2Anim["txt_bestHeight"].KeyTextField.DrawLocalizedText(Text.Inst["BEST_HEIGHT"]);
			resultsV2Anim["txt_totalGears"].KeyTextField.DrawLocalizedText(Text.Inst["TOTAL_GEARS:"]);
			resultsV2Anim["txt_gearsCollected"].KeyTextField.DrawLocalizedText(Text.Inst["GEARS_COLLECTED"]);
			resultsV2Anim["btn_playAgain"].KeyTextField.DrawLocalizedText(Text.Inst["PLAY_AGAIN"]);
			resultsV2Anim["btn_store"].KeyTextField.DrawLocalizedText(Text.Inst["STORE"]);
			resultsV2Anim["txt_heightNumber"].KeyTextField.DrawLocalizedText(((int)CordyStatus.Inst.cordyMaxHeight).ToString());
			resultsV2Anim["txt_bestHeightNumber"].KeyTextField.DrawLocalizedText(((int)CordyStatus.Inst.maxMaxHeight).ToString());
			resultsV2Anim["txt_gearsCollectedNumber"].KeyTextField.DrawLocalizedText(CordyStatus.Inst.displaySessionGearCount.ToString());
			resultsV2Anim["txt_totalGearsNumber"].KeyTextField.DrawLocalizedText(Purchase.Inst.gearCount.ToString());
			int currentTipIndex = 0;
			string[] tipStringIDs = new string[17];
			for (int i = 0; i < 17; i++)
			{
				tipStringIDs[i] = "tip" + (i + 1).ToString("00");
			}
			MathUtil.Shuffle(tipStringIDs);
			string currentTipID = "txt_tips";
			string nextTipID = "txt_tips2";
			string tempReshuffleCurrentTipIDString = tipStringIDs[currentTipIndex];
			resultsV2Anim["txt_tips"].KeyTextField.DrawLocalizedText(Text.Inst[tipStringIDs[currentTipIndex]]);
			TextField keyTextField = resultsV2Anim["txt_tips2"].KeyTextField;
			Text inst = Text.Inst;
			int num;
			currentTipIndex = (num = currentTipIndex + 1);
			keyTextField.DrawLocalizedText(inst[tipStringIDs[num]]);
			string tempReshuffleNextTipIDString = tipStringIDs[currentTipIndex];
			resultsV2Anim["txt_tips"].KeyTextField.transform.position += new Vector3(resultsV2Anim["txt_tips"].KeyTextField.canvasWidth - resultsV2Anim["txt_tips"].KeyTextField.transform.position.x + resultsV2Anim["txt_tips"].KeyTextField.ComputeWidthOf(Text.Inst[tipStringIDs[currentTipIndex - 1]]) * 0.5f, 0f, 0f);
			resultsV2Anim["txt_tips2"].KeyTextField.transform.position = resultsV2Anim["txt_tips"].KeyTextField.transform.position;
			resultsV2Anim["txt_tips2"].KeyTextField.transform.position += new Vector3(resultsV2Anim["txt_tips2"].KeyTextField.ComputeWidthOf(Text.Inst[tipStringIDs[currentTipIndex]]) * 0.5f + resultsV2Anim["txt_tips"].KeyTextField.ComputeWidthOf(Text.Inst[tipStringIDs[currentTipIndex - 1]]) * 0.5f, 0f, 0f);
			resultsV2Anim.EnableRendering(true);
			resultsV2Anim.PlayTrack(0, 1f, LoopType.Clamp);
			resultsV2Anim["btn_leaderboard"].EnableRendering(false);
			while (true)
			{
				MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.ResultsMenu;
				if (btn_leaderboard.clicked)
				{
					btn_leaderboard.clicked = false;
					Debug.Log("IOS device only!");
				}
				if (btn_achievements.clicked)
				{
					btn_achievements.clicked = false;
					SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
					resultsV2Anim.PlayTrack(0, -1f, LoopType.Clamp);
					while (!resultsV2Anim.AtStart)
					{
						yield return null;
					}
					resultsV2Anim.EnableRendering(false);
					AchievementList alist = SceneHelper.Find<AchievementList>();
					if (alist != null)
					{
						CoroutineHandle proc = alist.ShowAchievements();
						while (!proc.IsDone)
						{
							yield return null;
						}
					}
					resultsV2Anim.EnableRendering(true);
					resultsV2Anim["btn_leaderboard"].EnableRendering(false);
					resultsV2Anim.PlayTrack(0, 1f, LoopType.Clamp);
					while (!resultsV2Anim.AtEnd)
					{
						yield return null;
					}
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_achievements);
					if (directToMagneticTouch1)
					{
						SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
					}
					Flurry.Inst.endTimedEvent("FunnelPostGame_Achievements");
				}
				if (btn_playAgain.clicked)
				{
					btn_playAgain.clicked = false;
					Flurry.Inst.endTimedEvent("FunnelPostGame_Results");
					FlurryHelper.Inst.flurryLogEvent("FunnelPostGame_Play", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.CurrentMaxHeight("FellFromHeight"), FlurryHelper.Inst.AchievementsEarned(), FlurryHelper.Inst.FirstTime()));
					FlurryHelper.Inst.savedData.timeElapsedThisGame = DateTime.Now.ToOADate();
					FlurryHelper.Inst.flurryLogEvent("Gameplay_GameStart", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.ConsecutiveGames(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles()));
					FlurryHelper.Inst.savedData.timesPlayed++;
					FlurryHelper.Inst.consecutiveGame++;
					FlurryHelper.Inst.gameStartsThisSession++;
					FlurryHelper.Inst.RecordControlsUsed();
					FlurryHelper.Inst.gameInProgress = true;
					Achievement.Inst.mPopped.Clear();
					resultsV2Visible = false;
					Jukebox.Inst.PlayMusic("BGM_CS_GreenArena");
					break;
				}
				if (btn_store.clicked)
				{
					btn_store.clicked = false;
					FlurryHelper.Inst.drivenFrom = "PostGame";
					FlurryHelper.Inst.flurryLogEvent("FunnelPostGame_Prizes", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.CurrentMaxHeight("FellFromHeight"), FlurryHelper.Inst.AchievementsEarned(), FlurryHelper.Inst.FirstTime()), true);
					SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
					resultsV2Anim.PlayTrack(0, -1f, LoopType.Clamp);
					while (!resultsV2Anim.AtStart)
					{
						yield return null;
					}
					resultsV2Anim.EnableRendering(false, false);
					yield return StoreUI.Inst.Show();
					if (!StoreUI.Inst.backedOut)
					{
						resultsV2Visible = false;
						break;
					}
					Flurry.Inst.endTimedEvent("FunnelPostGame_Prizes");
					resultsV2Anim.EnableRendering(true, false);
					resultsV2Anim["btn_leaderboard"].EnableRendering(false);
					resultsV2Anim.PlayTrack(0, 1f, LoopType.Clamp);
					while (!resultsV2Anim.AtEnd)
					{
						yield return null;
					}
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_store);
					if (directToMagneticTouch1 && !Purchase.Inst.CanBuyMagneticTouchLevel1())
					{
						directToMagneticTouch1 = false;
					}
					if (directToMagneticTouch1)
					{
						SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
					}
				}
				resultsV2Anim["txt_tips"].KeyTextField.transform.position -= new Vector3(200f * RealTime.DeltaTime, 0f, 0f);
				resultsV2Anim["txt_tips2"].KeyTextField.transform.position -= new Vector3(200f * RealTime.DeltaTime, 0f, 0f);
				if (resultsV2Anim[currentTipID].KeyTextField.transform.position.x + resultsV2Anim[currentTipID].KeyTextField.ComputeWidthOf(Text.Inst[tempReshuffleCurrentTipIDString]) * 0.5f < 0f)
				{
					if (currentTipIndex < 16)
					{
						tempReshuffleCurrentTipIDString = tempReshuffleNextTipIDString;
						TextField keyTextField2 = resultsV2Anim[currentTipID].KeyTextField;
						Text inst2 = Text.Inst;
						currentTipIndex = (num = currentTipIndex + 1);
						keyTextField2.DrawLocalizedText(inst2[tipStringIDs[num]]);
						tempReshuffleNextTipIDString = tipStringIDs[currentTipIndex];
						if (resultsV2Anim[nextTipID].KeyTextField.transform.position.x + resultsV2Anim[nextTipID].KeyTextField.ComputeWidthOf(Text.Inst[tipStringIDs[currentTipIndex - 1]]) > resultsV2Anim[nextTipID].KeyTextField.canvasWidth)
						{
							resultsV2Anim[currentTipID].KeyTextField.transform.position = resultsV2Anim[nextTipID].KeyTextField.transform.position;
							resultsV2Anim[currentTipID].KeyTextField.transform.position += new Vector3(resultsV2Anim[nextTipID].KeyTextField.ComputeWidthOf(Text.Inst[tipStringIDs[currentTipIndex]]) * 0.5f + resultsV2Anim[currentTipID].KeyTextField.ComputeWidthOf(Text.Inst[tipStringIDs[currentTipIndex - 1]]) * 0.5f, 0f, 0f);
						}
						else
						{
							resultsV2Anim[currentTipID].KeyTextField.transform.position = new Vector3(resultsV2Anim[currentTipID].KeyTextField.canvasWidth + resultsV2Anim[currentTipID].KeyTextField.ComputeWidthOf(Text.Inst[tipStringIDs[currentTipIndex]]), resultsV2Anim[currentTipID].KeyTextField.transform.position.y, resultsV2Anim[currentTipID].KeyTextField.transform.position.z);
						}
					}
					else
					{
						tempReshuffleNextTipIDString = tipStringIDs[16];
						do
						{
							MathUtil.Shuffle(tipStringIDs);
						}
						while (tipStringIDs[0] != tempReshuffleNextTipIDString);
						currentTipIndex = 0;
						tempReshuffleCurrentTipIDString = tipStringIDs[0];
						resultsV2Anim[currentTipID].KeyTextField.DrawLocalizedText(Text.Inst[tempReshuffleCurrentTipIDString]);
						if (resultsV2Anim[nextTipID].KeyTextField.transform.position.x + resultsV2Anim[nextTipID].KeyTextField.ComputeWidthOf(Text.Inst[tempReshuffleNextTipIDString]) > resultsV2Anim[nextTipID].KeyTextField.canvasWidth)
						{
							resultsV2Anim[currentTipID].KeyTextField.transform.position = resultsV2Anim[nextTipID].KeyTextField.transform.position;
							resultsV2Anim[currentTipID].KeyTextField.transform.position += new Vector3(resultsV2Anim[nextTipID].KeyTextField.ComputeWidthOf(Text.Inst[tempReshuffleNextTipIDString]) * 0.5f + resultsV2Anim[currentTipID].KeyTextField.ComputeWidthOf(Text.Inst[tempReshuffleCurrentTipIDString]) * 0.5f, 0f, 0f);
						}
						else
						{
							resultsV2Anim[currentTipID].KeyTextField.transform.position = new Vector3(resultsV2Anim[currentTipID].KeyTextField.canvasWidth + resultsV2Anim[currentTipID].KeyTextField.ComputeWidthOf(Text.Inst[tempReshuffleCurrentTipIDString]), resultsV2Anim[currentTipID].KeyTextField.transform.position.y, resultsV2Anim[currentTipID].KeyTextField.transform.position.z);
						}
					}
					string tempTipID = currentTipID;
					currentTipID = nextTipID;
					nextTipID = tempTipID;
				}
				yield return null;
			}
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			if (resultsV2Anim.IsRenderingEnabled())
			{
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				resultsV2Anim.PlayTrack(0, -1f, LoopType.Clamp);
				while (!resultsV2Anim.AtStart)
				{
					yield return null;
				}
				resultsV2Anim.EnableRendering(false);
			}
			PauseUI.Inst.disableUI = false;
			resultsV2Anim.Dispose();
		}
		yield return null;
	}

	private IEnumerator DoMoveTutorial(Anim resultsAnim)
	{
		if (!(resultsRoot != null))
		{
			yield break;
		}
		resultsRoot.gameObject.SetActiveRecursively(true);
		resultsAnim["txt_tut00_moveleftright3Lines"].KeyTextField.SetMaxLines(4);
		TextFieldModifier[] componentsInChildren = resultsRoot.GetComponentsInChildren<TextFieldModifier>();
		foreach (TextFieldModifier mod in componentsInChildren)
		{
			mod.AddMissingTextFieldHack(resultsAnim["txt_tut00_moveLeftAndRight"].KeyTextField);
			mod.UpdateOrigKeys();
			mod.Apply();
		}
		UpdateMgr.Inst.StartSequence(null, DoMoveScreen(), SequenceType.RealTime, true);
		resultsAnim.EnableRendering(true);
		while (Cordy.Inst.Root.position.y < 15f)
		{
			resultsAnim.PlayTrack(13, 1f, LoopType.Clamp);
			while (!resultsAnim.AtEnd)
			{
				yield return null;
			}
			yield return WaitTimer.Wait(3f);
			resultsAnim.PlayTrack(13, -1f, LoopType.Clamp);
			while (!resultsAnim.AtStart)
			{
				yield return null;
			}
			resultsAnim.PlayTrack(7, 1f, LoopType.Clamp);
			while (!resultsAnim.AtEnd)
			{
				yield return null;
			}
			yield return WaitTimer.Wait(2.5f);
			resultsAnim.PlayTrack(7, -1f, LoopType.Clamp);
			while (!resultsAnim.AtStart)
			{
				yield return null;
			}
		}
	}

	private IEnumerator DoOpenCurtains()
	{
		if (!isCurtainOpen)
		{
			isCurtainOpen = true;
			yield return WaitTimer.Wait(0.5f);
			OpenCurtains();
		}
	}

	private void OpenCurtains()
	{
		isCurtainOpen = true;
		Animation[] componentsInChildren = curtain.GetComponentsInChildren<Animation>();
		foreach (Animation animation in componentsInChildren)
		{
			foreach (AnimationState item in animation)
			{
				item.speed = 1f;
			}
			animation.Play();
		}
	}

	private IEnumerator DoCloseCurtains()
	{
		if (isCurtainOpen)
		{
			isCurtainOpen = false;
			yield return WaitTimer.Wait(0.5f);
			CloseCurtains();
		}
	}

	private void CloseCurtains()
	{
		isCurtainOpen = false;
		Animation[] componentsInChildren = curtain.GetComponentsInChildren<Animation>();
		foreach (Animation animation in componentsInChildren)
		{
			foreach (AnimationState item in animation)
			{
				item.normalizedTime = 0.999f;
				item.speed = -1f;
			}
			animation.Play();
		}
	}

	private void SnapCurtainsOpen()
	{
		isCurtainOpen = true;
		Animation[] componentsInChildren = curtain.GetComponentsInChildren<Animation>();
		foreach (Animation animation in componentsInChildren)
		{
			foreach (AnimationState item in animation)
			{
				item.normalizedTime = 1f;
			}
		}
	}

	private IEnumerator DoMoveScreen(bool moveForward = true)
	{
		if (moveForward)
		{
			resultsRoot.gameObject.SetActiveRecursively(true);
			if (resultsRoot.position.z > 2.5f)
			{
				resultsRoot.position = new Vector3(resultsRoot.position.x, resultsRoot.position.y, 4.465312f);
				resultsRoot.gameObject.SetActiveRecursively(true);
				for (float amt = 0f; amt < 2f; amt += 0.0625f)
				{
					resultsRoot.position += new Vector3(0f, 0f, -0.0625f);
					yield return null;
				}
			}
		}
		else if (resultsRoot.position.z < 2.5f)
		{
			for (float amt2 = 0f; amt2 < 2f; amt2 += 0.0625f)
			{
				resultsRoot.position += new Vector3(0f, 0f, 0.0625f);
				yield return null;
			}
			resultsRoot.gameObject.SetActiveRecursively(false);
		}
	}

	private IEnumerator DoKillLogo()
	{
		yield return WaitTimer.Wait(1f);
		if (logo != null)
		{
			SceneHelper.EnableRenderersRecursively(logo, false);
		}
	}

	private void OnTitleSequenceDone()
	{
		SceneMgr.Inst.UnpauseStreams();
		if (isReset)
		{
			HUD.Inst.Show();
			CordyInput.Inst.enabled = true;
			SceneMgr.Inst.ResetStreams();
			CordyStatus.Inst.OnReset();
			isReset = false;
		}
		else
		{
			CordyStatus.Inst.voltTokenCount = Purchase.Inst.VoltInitialTokenCount;
			HUD.Inst.SetVoltText();
			MetagameHelper.Inst.CompleteCustomIntro(null);
		}
		if (StoreUI.Inst != null)
		{
			StoreUI.Inst.enabled = false;
		}
		CordyStatus.Inst.StartCountingTime();
		Jukebox.Inst.PlayMusic("BGM_CS_GreenArena", 1f);
		isActive = false;
	}

	private IEnumerator DoTitleScreenUI()
	{
		Anim anim = SceneHelper.Duplicate(titleScreenPrefab);
		if (Text.Inst.currentLanguage == Language.Russian)
		{
			anim["btn_play"].KeyTextField.transform.localPosition += new Vector3(10f, 0f, 0f);
		}
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		UIButtonInfo btn_play = new UIButtonInfo(anim["btn_play"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f);
		UIButtonInfo btn_store = new UIButtonInfo(anim["btn_store"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f);
		btn_store.layer.KeyTextField.SetMaxWidth(180f);
		btn_play.collisionSprite = null;
		btn_store.collisionSprite = null;
		UIButtonInfo[] buttons = new UIButtonInfo[2] { btn_play, btn_store };
		SelectableButtonInfo select_btn_play = btn_play.CreateSelectableInfo();
		SelectableButtonInfo select_btn_store = (select_btn_play.down = btn_store.CreateSelectableInfo());
		select_btn_store.up = select_btn_play;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[2] { select_btn_play, select_btn_store };
		SelectableButtonInfo first_select_btn = select_btn_play;
		bool directToMagneticTouch1 = false;
		SelectableButtonInfo[] arrowSelectInfos = null;
		if (Purchase.Inst.CanBuyMagneticTouchLevel1())
		{
			directToMagneticTouch1 = true;
			SelectableButtonInfo arrow_btn_store = btn_store.CreateSelectableInfo();
			arrow_btn_store.pressOverlayTrack = -1;
			arrow_btn_store.releaseOverlayTrack = -1;
			arrow_btn_store.sizeAdjust = new Vector3(16f, 64f, 0f);
			arrowSelectInfos = new SelectableButtonInfo[1] { arrow_btn_store };
			SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
			first_select_btn = select_btn_store;
		}
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, first_select_btn);
		btn_play.onPressStarted = (Delegates.Action)Delegate.Combine(btn_play.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_play.onPressPaused = (Delegates.Action)Delegate.Combine(btn_play.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_play.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_play.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_store.onPressStarted = (Delegates.Action)Delegate.Combine(btn_store.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_store.onPressPaused = (Delegates.Action)Delegate.Combine(btn_store.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_store.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_store.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20000, string.Empty);
		touchSkipRequested = false;
		while (!anim.AtEnd && !touchSkipRequested && !btn_play.clicked && !btn_store.clicked)
		{
			yield return null;
		}
		anim.PlayTrack(2, 1f, LoopType.Loop);
		bool alreadyFunnelPlay = false;
		while (true)
		{
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				bool confirmed = false;
				bool canceled = false;
				CoroutineHandle confirm = NewDialog.Confirm(callback: (bool result) =>
				{
					if (result)
					{
						confirmed = true;
					}
					else
					{
						canceled = true;
					}
				}, title: Text.Inst["exitGameTitle"], msg: Text.Inst["exitGameDescription"], confirmLabel: Text.Inst["yes"], cancelLabel: Text.Inst["no"], showIcon: DialogIcon.Alert);
				while (!confirmed && !canceled)
				{
					yield return null;
				}
				if (canceled)
				{
					while (!confirm.IsDone)
					{
						yield return null;
					}
					anim.PlayTrack(5, -1f, LoopType.Clamp);
					while (!anim.AtStart)
					{
						yield return null;
					}
				}
				if (confirmed)
				{
					IEnumerator proc = QuitGame.Quit();
					while (proc.MoveNext())
					{
						yield return null;
					}
					break;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_play);
				anim.PlayTrack(2, 1f, LoopType.Loop);
			}
			if (btn_store.clicked)
			{
				btn_store.clicked = false;
				FlurryHelper.Inst.drivenFrom = "Title";
				FlurryHelper.Inst.flurryLogEvent("Title_Prizes", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.RecordHeight()));
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				anim.EnableRendering(false, false);
				yield return StoreUI.Inst.Show();
				if (!StoreUI.Inst.backedOut)
				{
					break;
				}
				anim.EnableRendering(true, false);
				anim.PlayTrack(5, -1f, LoopType.Clamp);
				while (!anim.AtStart)
				{
					yield return null;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_store);
				if (directToMagneticTouch1 && !Purchase.Inst.CanBuyMagneticTouchLevel1())
				{
					directToMagneticTouch1 = false;
				}
				if (directToMagneticTouch1)
				{
					SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
				}
				anim.PlayTrack(2, 1f, LoopType.Loop);
			}
			if (btn_play.clicked)
			{
				if (!alreadyFunnelPlay)
				{
					alreadyFunnelPlay = true;
				}
				Options.Inst.infiniteMode = false;
				break;
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		anim.PlayTrack(5, 1f, LoopType.Clamp);
		touchSkipRequested = false;
		if (anim.IsRenderingEnabled())
		{
			while (!anim.AtEnd && !touchSkipRequested)
			{
				yield return null;
			}
		}
		UnityEngine.Object.Destroy(anim.gameObject);
		currentUIScreen++;
	}

	public IEnumerator DoControlScreenUI(bool fromPauseMenu = false)
	{
		if (skipOptions && !fromPauseMenu)
		{
			currentUIScreen++;
			yield break;
		}
		VignetteFX.Enable(true);
		Anim anim = SceneHelper.Duplicate(controlSelectionPrefab);
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		TextField[] fields = anim["txt_chooseAControl"].Texts;
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].SetMaxWidth(500f);
		}
		if (fromPauseMenu)
		{
			anim["txt_switchPanel"].EnableRendering(false);
		}
		touchSkipRequested = false;
		while (!anim.AtEnd && !touchSkipRequested)
		{
			yield return null;
		}
		anim.PlayTrack(2, 1f, LoopType.Loop);
		UIButtonInfo btn_classic = new UIButtonInfo(anim["btn_classic"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f);
		UIButtonInfo btn_tilt = new UIButtonInfo(anim["btn_tilt"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f);
		UIButtonInfo btn_slider = new UIButtonInfo(anim["btn_slider"], 3, 4, 0f, 0.3f, 0.1f, 0.3f);
		UIButtonInfo btn_back = new UIButtonInfo(anim["btn_back"], 3, 4, 0.6f, 0.6f, 0.2f, 0.2f);
		UIButtonInfo[] buttons = new UIButtonInfo[4] { btn_back, btn_tilt, btn_slider, btn_classic };
		SelectableButtonInfo select_btn_classic = btn_classic.CreateSelectableInfo();
		SelectableButtonInfo select_btn_tilt = btn_tilt.CreateSelectableInfo();
		SelectableButtonInfo select_btn_slider = btn_slider.CreateSelectableInfo();
		SelectableButtonInfo select_btn_back = btn_back.CreateSelectableInfo();
		SelectableButtonInfo select_btn_curScheme = select_btn_tilt;
		if (Options.Inst.controlScheme == ControlScheme.VirtualGamePad)
		{
			select_btn_curScheme = select_btn_classic;
		}
		if (Options.Inst.controlScheme == ControlScheme.TouchSlide)
		{
			select_btn_curScheme = select_btn_slider;
		}
		select_btn_classic.down = select_btn_tilt;
		select_btn_classic.left = select_btn_back;
		select_btn_tilt.up = select_btn_classic;
		select_btn_tilt.down = select_btn_slider;
		select_btn_tilt.left = select_btn_back;
		select_btn_slider.up = select_btn_tilt;
		select_btn_slider.left = select_btn_back;
		select_btn_back.right = select_btn_curScheme;
		select_btn_back.up = select_btn_curScheme;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[4] { select_btn_back, select_btn_classic, select_btn_tilt, select_btn_slider };
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_curScheme);
		btn_classic.onPressStarted = (Delegates.Action)Delegate.Combine(btn_classic.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_classic.onPressPaused = (Delegates.Action)Delegate.Combine(btn_classic.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_classic.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_classic.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_tilt.onPressStarted = (Delegates.Action)Delegate.Combine(btn_tilt.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_tilt.onPressPaused = (Delegates.Action)Delegate.Combine(btn_tilt.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_tilt.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_tilt.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_slider.onPressStarted = (Delegates.Action)Delegate.Combine(btn_slider.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_slider.onPressPaused = (Delegates.Action)Delegate.Combine(btn_slider.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_slider.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_slider.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_back.onPressStarted = (Delegates.Action)Delegate.Combine(btn_back.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_back.onPressPaused = (Delegates.Action)Delegate.Combine(btn_back.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_back.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_back.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
		}));
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20000, string.Empty);
		while (true)
		{
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				btn_back.clicked = true;
				yield return UpdateMgr.Inst.StartSequence(null, btn_back.DoFakePress(), SequenceType.RealTime);
			}
			if (btn_classic.clicked)
			{
				FlurryHelper.Inst.flurryLogEvent("Controls_Classic", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow("PreviousControl"), FlurryHelper.Inst.TotalGamesPlayedSlider(), FlurryHelper.Inst.TotalGamesPlayedTilt(), FlurryHelper.Inst.TotalGamesPlayedClassic(), FlurryHelper.Inst.GameStartsThisSession()));
				Options.Inst.controlScheme = ControlScheme.VirtualGamePad;
				break;
			}
			if (btn_tilt.clicked)
			{
				FlurryHelper.Inst.flurryLogEvent("Controls_Tilt", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow("PreviousControl"), FlurryHelper.Inst.TotalGamesPlayedSlider(), FlurryHelper.Inst.TotalGamesPlayedTilt(), FlurryHelper.Inst.TotalGamesPlayedClassic(), FlurryHelper.Inst.GameStartsThisSession()));
				Options.Inst.controlScheme = ControlScheme.Accelerometer;
				break;
			}
			if (btn_slider.clicked)
			{
				FlurryHelper.Inst.flurryLogEvent("Controls_Slider", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow("PreviousControl"), FlurryHelper.Inst.TotalGamesPlayedSlider(), FlurryHelper.Inst.TotalGamesPlayedTilt(), FlurryHelper.Inst.TotalGamesPlayedClassic(), FlurryHelper.Inst.GameStartsThisSession()));
				Options.Inst.controlScheme = ControlScheme.TouchSlide;
				break;
			}
			if (btn_back.clicked)
			{
				FlurryHelper.Inst.flurryLogEvent("Controls_Back", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow("PreviousControl"), FlurryHelper.Inst.TotalGamesPlayedSlider(), FlurryHelper.Inst.TotalGamesPlayedTilt(), FlurryHelper.Inst.TotalGamesPlayedClassic(), FlurryHelper.Inst.GameStartsThisSession()));
				break;
			}
			if (SelectionUI.Inst[SelectionUI.Index.Menu].GetCurrentActiveButton() == select_btn_classic)
			{
				select_btn_curScheme = select_btn_classic;
			}
			if (SelectionUI.Inst[SelectionUI.Index.Menu].GetCurrentActiveButton() == select_btn_tilt)
			{
				select_btn_curScheme = select_btn_tilt;
			}
			if (SelectionUI.Inst[SelectionUI.Index.Menu].GetCurrentActiveButton() == select_btn_slider)
			{
				select_btn_curScheme = select_btn_slider;
			}
			select_btn_back.right = select_btn_curScheme;
			select_btn_back.up = select_btn_curScheme;
			yield return null;
		}
		Options.Inst.Save();
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		VignetteFX.Enable(false);
		anim.PlayTrack(5, 1f, LoopType.Clamp);
		touchSkipRequested = false;
		while (!anim.AtEnd && !touchSkipRequested)
		{
			yield return null;
		}
		UnityEngine.Object.Destroy(anim.gameObject);
		currentUIScreen += ((!btn_back.clicked) ? 1 : (-1));
		if (!btn_back.clicked && VignetteFX.RefCount == 0)
		{
			while (VignetteFX.IsShowingEffects)
			{
				yield return null;
			}
		}
	}

	private IEnumerator DoCordyRunIn()
	{
		Cordy.Inst.Body.position = new Vector3(-5f, 2f, 0f);
		yield return WaitTimer.Wait(0.4f);
		CordyFX cordyfx = Cordy.Inst.GetComponentInChildren<CordyFX>();
		Cordy.Inst.Body.isKinematic = false;
		Cordy.Inst.Body.position = new Vector3(-5f, 2f, 0f);
		Cordy.Inst.Body.velocity = new Vector3(0f, 8.7f, 0f);
		while (Cordy.Inst.Body.position.x + Cordy.Inst.Body.velocity.x * 0.125f < 0f)
		{
			if (Cordy.Inst.Body.position.x > 0f)
			{
				Cordy.Inst.Body.position = Vector3.zero;
				Cordy.Inst.Root.position = Vector3.zero;
			}
			Cordy.Inst.inputDirection = Cordy.InputDirection.Right;
			Cordy.Inst.inputDirectionAnalog = 1f;
			yield return null;
		}
		Cordy.Inst.inputDirection = Cordy.InputDirection.None;
		Cordy.Inst.inputDirectionAnalog = 0f;
		while (Cordy.Inst.Body.velocity.x > 0.1f && Cordy.Inst.Body.position.x < 0f)
		{
			if (Cordy.Inst.Body.position.x > 0f)
			{
				Cordy.Inst.Body.position = Vector3.zero;
				Cordy.Inst.Root.position = Vector3.zero;
			}
			yield return null;
		}
		for (float t = 0f; t < 0.25f; t += Time.deltaTime)
		{
			if (Cordy.Inst.Body.position.x > 0f)
			{
				Cordy.Inst.Body.position = Vector3.zero;
				Cordy.Inst.Root.position = Vector3.zero;
			}
			else
			{
				Cordy.Inst.Body.position *= 0.5f;
			}
			Cordy.Inst.Body.velocity = Vector3.zero;
			Cordy.Inst.HiddenVelocity = Vector3.zero;
			yield return null;
		}
		Cordy.Inst.Rig.Player.BlendTo("dance3");
		cordyfx.LockTurnForward();
		for (float t2 = 0f; t2 < 2f; t2 += Time.deltaTime)
		{
			if (Cordy.Inst.Body.position.x > 0f)
			{
				Cordy.Inst.Body.position = Vector3.zero;
				Cordy.Inst.Root.position = Vector3.zero;
			}
			else
			{
				Cordy.Inst.Body.position *= 0.5f;
			}
			Cordy.Inst.Body.velocity = Vector3.zero;
			Cordy.Inst.HiddenVelocity = Vector3.zero;
			yield return null;
		}
		cordyfx.UnlockTurn();
	}

	private IEnumerator DoForceDisableInputHack()
	{
		while (true)
		{
			CordyInput.Inst.enabled = false;
			yield return null;
		}
	}

	private IEnumerator WaitForSecondsInterruptible(float time)
	{
		touchSkipRequested = false;
		for (float t = 0f; t < time; t += RealTime.DeltaTime)
		{
			if (touchSkipRequested)
			{
				break;
			}
			yield return null;
		}
	}

	private IEnumerator CheckTouchSkipButtons()
	{
		while (true)
		{
			if (ButtonMgr.Inst.confirmButton.IsJustPressed || ButtonMgr.Inst.cancelButton.IsJustPressed || GameInput.GetKey(GameScope.BackKey))
			{
				touchSkipRequested = true;
			}
			yield return null;
		}
	}
}
