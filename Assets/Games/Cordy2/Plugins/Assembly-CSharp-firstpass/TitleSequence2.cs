using System;
using System.Collections;
using UnityEngine;

public class TitleSequence2 : ReloadableMonoBehaviour
{
	private enum UIScreenIndex
	{
		Title = 0,
		Opening = 1,
		Done = 2
	}

	private const int kTitleTrackAppear = 0;

	private const int kTitleTrackPulse = 1;

	private const int kTitleTrackLoop = 2;

	private const int kTitleTrackPress = 3;

	private const int kTitleTrackRelease = 4;

	private const int kTitleTrackVanish = 5;

	private const int kTitleTrackLoading = 6;

	private const int kOpeningTrackOpening = 0;

	private const int kOpeningTrackAppear = 1;

	private const int kOpeningTrackLoop = 2;

	private const int kOpeningTrackPress = 3;

	private const int kOpeningTrackRelease = 4;

	private const int kOpeningTrackVanish = 5;

	public Anim titleScreenPrefab;

	public Anim openingFlashPrefab;

	public static TitleSequence2 Inst;

	private bool isActive;

	private bool touchSkipRequested;

	private bool touchSkipRequestedFlurry;

	private CoroutineHandle runInCoro;

	private UIScreenIndex currentUIScreen;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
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
		if (FlurryHelper.Inst.savedData.dateFirstPlayed == 0.0)
		{
			FlurryHelper.Inst.firstPlay = true;
			FlurryHelper.Inst.savedData.dateFirstPlayed = DateTime.Now.ToOADate();
			FlurryHelper.Inst.savedData.dateLastPlayed = DateTime.Now.ToOADate();
		}
		else
		{
			FlurryHelper.Inst.firstPlay = false;
		}
		FlurryHelper.Inst.flurryLogEvent("Funnel_Boot", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay());
		FlurryHelper.Inst.flurryLogEventTimed("Funnel_Loading", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid());
		OnCustomIntro(null);
	}

	private void OnCustomIntro(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTitleSequence(), SequenceType.RealTime, true);
	}

	public bool IsOnTitleScreen()
	{
		return isActive;
	}

	private IEnumerator DoTitleSequence()
	{
		Memory.ReleaseUnused();
		Purchase.Inst.PauseNotification(true);
		Achievement.Inst.PausePop(true);
		isActive = true;
		Purchase.Inst.CheckPreviousPurchase();
		yield return null;
		yield return null;
		yield return null;
		RateMe.Initialize();
		ChainOfCommand.Callback touchSkipCb = (TouchRef touchRef) =>
		{
			touchSkipRequested = true;
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchSkipCb, 19900, string.Empty);
		CoroutineHandle skipCheckCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, CheckTouchSkipButtons(), SequenceType.RealTime, true);
		currentUIScreen = UIScreenIndex.Title;
		while (true)
		{
			IEnumerator seq;
			if (currentUIScreen == UIScreenIndex.Title)
			{
				seq = DoTitleScreenUI();
			}
			else
			{
				if (currentUIScreen != UIScreenIndex.Opening)
				{
					break;
				}
				seq = DoOpeningScreenUI();
			}
			yield return UpdateMgr.Inst.StartSequence(null, seq, SequenceType.RealTime, true);
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchSkipCb);
		UpdateMgr.Inst.StopSequence(skipCheckCoroutine);
		Purchase.Inst.PauseNotification(false);
		Achievement.Inst.PausePop(false);
		WorldMapSequence worldMap = WorldMapSequence.Inst;
		if (worldMap == null)
		{
			RootToken levelToken;
			while (true)
			{
				levelToken = RootToken.FindLevelToken("MAP");
				if ((bool)levelToken)
				{
					break;
				}
				yield return null;
				yield return null;
				yield return null;
			}
			if ((bool)levelToken.root)
			{
				WorldMapSequence[] wmss = levelToken.root.GetComponentsInChildren<WorldMapSequence>(true);
				if (wmss.Length != 0)
				{
					worldMap = wmss[0];
				}
			}
		}
		if ((bool)worldMap)
		{
			worldMap.Trigger(null);
			base.enabled = false;
		}
		else
		{
			OnTitleSequenceDone();
		}
	}

	private void OnTitleSequenceDone()
	{
		isActive = false;
	}

	private IEnumerator DoTitleScreenUI()
	{
		Anim anim;
		bool reusingAnim;
		if ((bool)PreOpeningSequence.titleAnim)
		{
			anim = PreOpeningSequence.titleAnim;
			reusingAnim = true;
		}
		else
		{
			anim = SceneHelper.Duplicate(titleScreenPrefab);
			reusingAnim = false;
		}
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		UIButtonInfo btn_play = new UIButtonInfo(anim["btn_play"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f);
		UIButtonInfo btn_playFreeLevels = new UIButtonInfo(anim["btn_playFreeLevels"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f);
		UIButtonInfo btn_buyFullGame = new UIButtonInfo(anim["btn_buyFullGame"], 3, 4, 0.25f, 0.3f, 0.1f, 0.3f);
		UIButtonInfo btn_moreGames = new UIButtonInfo(anim["btn_moreGames"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f);
		UIButtonInfo btn_settings = new UIButtonInfo(anim["btn_settings"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f);
		btn_play.collisionSprite = null;
		UIButtonInfo[] buttons = new UIButtonInfo[5] { btn_play, btn_playFreeLevels, btn_buyFullGame, btn_moreGames, btn_settings };
		SelectableButtonInfo select_btn_play = btn_play.CreateSelectableInfo();
		SelectableButtonInfo select_btn_playFreeLevels = btn_playFreeLevels.CreateSelectableInfo();
		SelectableButtonInfo select_btn_buyFullGame = btn_buyFullGame.CreateSelectableInfo();
		SelectableButtonInfo select_btn_moreGames = btn_moreGames.CreateSelectableInfo();
		SelectableButtonInfo select_btn_settings = btn_settings.CreateSelectableInfo();
		select_btn_playFreeLevels.down = select_btn_buyFullGame;
		select_btn_buyFullGame.up = select_btn_playFreeLevels;
		select_btn_play.right = select_btn_moreGames;
		select_btn_playFreeLevels.right = select_btn_moreGames;
		select_btn_buyFullGame.right = select_btn_moreGames;
		select_btn_play.left = select_btn_settings;
		select_btn_playFreeLevels.left = select_btn_settings;
		select_btn_buyFullGame.left = select_btn_settings;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[5] { select_btn_play, select_btn_playFreeLevels, select_btn_buyFullGame, select_btn_moreGames, select_btn_settings };
		bool wasPurchased = Purchase.Inst.IsPreviouslyPurchased();
		btn_play.layer.EnableRendering(wasPurchased);
		btn_playFreeLevels.layer.EnableRendering(!wasPurchased);
		btn_buyFullGame.layer.EnableRendering(!wasPurchased);
		anim["icon_shoppingCart"].EnableRendering(!wasPurchased);
		btn_moreGames.layer.EnableRendering(PortCompat.ShowMoreGames && !DeviceInfo.IsTV);
		if ((bool)anim["txt_moreGames"])
		{
			anim["txt_moreGames"].EnableRendering(PortCompat.ShowMoreGames && !DeviceInfo.IsTV);
		}
		UIButtonInfo cur_play_btn = ((!wasPurchased) ? btn_playFreeLevels : btn_play);
		SelectableButtonInfo orig_select_btn = ((!wasPurchased) ? select_btn_playFreeLevels : select_btn_play);
		SelectableButtonInfo cur_select_btn = (select_btn_settings.up = (select_btn_settings.right = (select_btn_moreGames.up = (select_btn_moreGames.left = orig_select_btn))));
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, cur_select_btn);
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
		btn_playFreeLevels.onPressStarted = (Delegates.Action)Delegate.Combine(btn_playFreeLevels.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_playFreeLevels.onPressPaused = (Delegates.Action)Delegate.Combine(btn_playFreeLevels.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_playFreeLevels.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_playFreeLevels.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_buyFullGame.onPressStarted = (Delegates.Action)Delegate.Combine(btn_buyFullGame.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_buyFullGame.onPressPaused = (Delegates.Action)Delegate.Combine(btn_buyFullGame.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_buyFullGame.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_buyFullGame.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_moreGames.onPressStarted = (Delegates.Action)Delegate.Combine(btn_moreGames.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_moreGames.onPressPaused = (Delegates.Action)Delegate.Combine(btn_moreGames.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_moreGames.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_moreGames.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_settings.onPressStarted = (Delegates.Action)Delegate.Combine(btn_settings.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_settings.onPressPaused = (Delegates.Action)Delegate.Combine(btn_settings.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_settings.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_settings.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		int numLevelsFree = GameStatus.FreeLevelCountExcludingBonus;
		int numBonusLevelsFree = GameStatus.FreeBonusLevelCount;
		btn_playFreeLevels.layer.KeyTextField.DrawLocalizedText(string.Format(Text.Inst["PLAY_FREE_LEVELS"], numLevelsFree + ((numBonusLevelsFree == 0) ? string.Empty : "+")));
		if ((bool)anim["txt_loading"])
		{
			anim["txt_loading"].EnableRendering(false);
		}
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20000, string.Empty);
		touchSkipRequested = false;
		while (!anim.AtEnd && !touchSkipRequested && !cur_play_btn.clicked && !btn_buyFullGame.clicked)
		{
			yield return null;
		}
		anim.PlayTrack(2, 1f, LoopType.Loop);
		Flurry.Inst.endTimedEvent("Funnel_Loading");
		FlurryHelper.Inst.flurryLogEvent("Funnel_Title", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid());
		while (true)
		{
			if (ButtonMgr.Inst.confirmButton.IsJustPressed && SelectionUI.Inst[SelectionUI.Index.Menu].state == SelectionFX.State.Gone)
			{
				cur_play_btn.clicked = true;
				yield return UpdateMgr.Inst.StartSequence(null, cur_play_btn.DoFakePress(), SequenceType.RealTime, true);
			}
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
				NewDialog.Inst.requestWaitAtEndHack = true;
				while (!confirmed && !canceled)
				{
					yield return null;
				}
				if (canceled)
				{
					NewDialog.Inst.requestWaitAtEndHack = false;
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
					int i = 0;
					for (float t = 0f; t < 0.325f || i < 3; i++)
					{
						yield return null;
						t += RealTime.DeltaTime;
					}
					IEnumerator proc = QuitGame.Quit();
					while (proc.MoveNext())
					{
						yield return null;
					}
					yield break;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, (!Purchase.Inst.IsPreviouslyPurchased()) ? select_btn_playFreeLevels : select_btn_play);
				anim.PlayTrack(2, 1f, LoopType.Loop);
			}
			if (btn_buyFullGame.clicked)
			{
				btn_buyFullGame.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("FullGame_MainMenu_Select", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				bool purchased = Purchase.Inst.IsPreviouslyPurchased();
				bool isDone = false;
				Delegates.Action<bool> OnResult = (bool aresult) =>
				{
					isDone = true;
				};
				Purchase.Inst.BuyFullGame(false, OnResult);
				while (!isDone)
				{
					yield return null;
				}
				FlurryHelper.Inst.flurryLogEvent((purchased == Purchase.Inst.IsPreviouslyPurchased()) ? "FullGame_MainMenu_Cancel" : "FullGame_MainMenu_Confirm", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
				anim.PlayTrack(5, -1f, LoopType.Clamp);
				purchased = Purchase.Inst.IsPreviouslyPurchased();
				btn_play.layer.EnableRendering(purchased);
				btn_playFreeLevels.layer.EnableRendering(!purchased);
				btn_buyFullGame.layer.EnableRendering(!purchased);
				anim["icon_shoppingCart"].EnableRendering(!purchased);
				btn_moreGames.layer.EnableRendering(PortCompat.ShowMoreGames && !DeviceInfo.IsTV);
				if ((bool)anim["txt_moreGames"])
				{
					anim["txt_moreGames"].EnableRendering(PortCompat.ShowMoreGames && !DeviceInfo.IsTV);
				}
				while (!anim.AtStart)
				{
					yield return null;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, (!purchased) ? select_btn_playFreeLevels : select_btn_play);
				anim.PlayTrack(2, 1f, LoopType.Loop);
			}
			if (btn_moreGames.clicked)
			{
				btn_moreGames.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Title_SilverTreeGames");
				Link.GoToGames();
			}
			if (btn_settings.clicked)
			{
				btn_settings.clicked = false;
				FlurryHelper.Inst.prevControls = Options.Inst.mControlScheme;
				FlurryHelper.Inst.prevGraphics = Options.Inst.mGraphicSetting;
				FlurryHelper.Inst.prevSound = Options.Inst.soundOn;
				FlurryHelper.Inst.prevMusic = Options.Inst.musicOn;
				FlurryHelper.Inst.flurryLogEvent("Pause_Options", FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsBefore(), FlurryHelper.Inst.GraphicsBefore(), FlurryHelper.Inst.SoundBefore(), FlurryHelper.Inst.MusicBefore());
				OptionsUI ui = SceneHelper.Find<OptionsUI>();
				if ((bool)ui)
				{
					anim.PlayTrack(5, 1f, LoopType.Clamp);
					while (!anim.AtEnd)
					{
						yield return null;
					}
					anim.PlayTrack(6, 0f, LoopType.Clamp);
					yield return ui.Show();
					bool purchased2 = Purchase.Inst.IsPreviouslyPurchased();
					if (wasPurchased != purchased2)
					{
						wasPurchased = purchased2;
						btn_play.layer.EnableRendering(purchased2);
						btn_playFreeLevels.layer.EnableRendering(!purchased2);
						btn_buyFullGame.layer.EnableRendering(!purchased2);
						anim["icon_shoppingCart"].EnableRendering(!purchased2);
						btn_moreGames.layer.EnableRendering(PortCompat.ShowMoreGames && !DeviceInfo.IsTV);
						if ((bool)anim["txt_moreGames"])
						{
							anim["txt_moreGames"].EnableRendering(PortCompat.ShowMoreGames && !DeviceInfo.IsTV);
						}
						cur_play_btn = ((!purchased2) ? btn_playFreeLevels : btn_play);
					}
					anim.PlayTrack(5, -1f, LoopType.Clamp);
					while (!anim.AtStart)
					{
						yield return null;
					}
					anim.PlayTrack(2, 1f, LoopType.Loop);
					yield return null;
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_settings);
				}
			}
			if (cur_play_btn.clicked)
			{
				break;
			}
			bool purchased3 = Purchase.Inst.IsPreviouslyPurchased();
			if (wasPurchased != purchased3)
			{
				wasPurchased = purchased3;
				btn_play.layer.EnableRendering(purchased3);
				btn_playFreeLevels.layer.EnableRendering(!purchased3);
				btn_buyFullGame.layer.EnableRendering(!purchased3);
				anim["icon_shoppingCart"].EnableRendering(!purchased3);
				btn_moreGames.layer.EnableRendering(PortCompat.ShowMoreGames && !DeviceInfo.IsTV);
				if ((bool)anim["txt_moreGames"])
				{
					anim["txt_moreGames"].EnableRendering(PortCompat.ShowMoreGames && !DeviceInfo.IsTV);
				}
				cur_play_btn = ((!purchased3) ? btn_playFreeLevels : btn_play);
			}
			SelectableButtonInfo curActiveInfo = SelectionUI.Inst[SelectionUI.Index.Menu].GetCurrentActiveButton();
			if (curActiveInfo == select_btn_play || curActiveInfo == select_btn_playFreeLevels || curActiveInfo == select_btn_buyFullGame)
			{
				cur_select_btn = curActiveInfo;
				if (curActiveInfo != select_btn_buyFullGame)
				{
					orig_select_btn = curActiveInfo;
				}
				select_btn_moreGames.left = cur_select_btn;
				select_btn_moreGames.up = orig_select_btn;
				select_btn_settings.right = cur_select_btn;
				select_btn_settings.up = cur_select_btn;
			}
			yield return null;
		}
		FlurryHelper.Inst.flurryLogEvent("GameStart_Play", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay());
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
		if (reusingAnim)
		{
			PreOpeningSequence.titleAnim = null;
		}
		UnityEngine.Object.Destroy(anim.gameObject);
		currentUIScreen++;
	}

	private IEnumerator DoOpeningScreenUI()
	{
		FlurryHelper.Inst.flurryLogEvent("Funnel_IntroComic", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid());
		Anim anim = SceneHelper.Duplicate(openingFlashPrefab);
		if (!anim)
		{
			currentUIScreen++;
			yield break;
		}
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		UIButtonInfo btn_continue = new UIButtonInfo(anim["btn_continue"], 3, 4, 0.1f, 0.3f, 0.1f, 0.3f)
		{
			collisionSprite = null
		};
		UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_continue };
		SelectableButtonInfo select_btn_continue = btn_continue.CreateSelectableInfo();
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[1] { select_btn_continue };
		SelectableButtonInfo first_select_btn = select_btn_continue;
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, first_select_btn);
		btn_continue.onPressStarted = (Delegates.Action)Delegate.Combine(btn_continue.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_continue.onPressPaused = (Delegates.Action)Delegate.Combine(btn_continue.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_continue.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_continue.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20000, string.Empty);
		ChainOfCommand.Callback touchSkipCb = (TouchRef touchRef) =>
		{
			touchSkipRequested = true;
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchSkipCb, 19900, string.Empty);
		CoroutineHandle skipCheckCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, CheckTouchSkipButtons(), SequenceType.RealTime, true);
		touchSkipRequestedFlurry = false;
		touchSkipRequested = false;
		while (!anim.AtEnd)
		{
			if (touchSkipRequested)
			{
				touchSkipRequestedFlurry = true;
				touchSkipRequested = false;
				break;
			}
			yield return null;
		}
		anim.PlayTrack(1, 1f, LoopType.Clamp);
		touchSkipRequested = false;
		bool startTimer = false;
		float autoSkipTime = 5f;
		float autoSkipTimer = 0f;
		while (true)
		{
			if (touchSkipRequested || (ButtonMgr.Inst.confirmButton.IsJustPressed && SelectionUI.Inst[SelectionUI.Index.Menu].state == SelectionFX.State.Gone))
			{
				btn_continue.clicked = true;
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
				yield return UpdateMgr.Inst.StartSequence(null, btn_continue.DoFakePress(), SequenceType.RealTime, true);
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
			}
			if (btn_continue.clicked)
			{
				break;
			}
			if (anim.AtEnd)
			{
				anim.PlayTrack(2, 1f, LoopType.Loop);
				startTimer = true;
			}
			if (startTimer)
			{
				autoSkipTimer += Time.deltaTime;
				if (autoSkipTimer > autoSkipTime)
				{
					break;
				}
			}
			yield return null;
		}
		FlurryHelper.Inst.flurryLogEvent("GameStart_IntroComic_Play", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.CustomParam("Skipped", touchSkipRequestedFlurry.ToString()));
		FlurryHelper.Inst.drivenFrom = "Title";
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchSkipCb);
		UpdateMgr.Inst.StopSequence(skipCheckCoroutine);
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
