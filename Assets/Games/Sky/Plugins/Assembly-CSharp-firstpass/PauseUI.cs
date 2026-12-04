using System;
using System.Collections;
using UnityEngine;

public class PauseUI : MonoBehaviour
{
	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackLoop = 2;

	private const int kTrackTap = 3;

	private const int kTrackRelease = 4;

	private const int kTrackVanish = 5;

	public Anim pausePrefab;

	public Iris irisPrefab;

	public bool disableUI;

	private Anim anim;

	private bool mVisible;

	private bool mHideRequested;

	private bool mShouldShowPowerUpUI;

	private static PauseUI sInst;

	public static PauseUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool IsActive
	{
		get
		{
			return mVisible;
		}
	}

	public bool ShouldShowPowerUpUI
	{
		get
		{
			return mShouldShowPowerUpUI;
		}
		set
		{
			mShouldShowPowerUpUI = value;
		}
	}

	public Coroutine Show(Dispatcher sender = null)
	{
		if (!mVisible && (!MetagameHelper.Inst || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay))
		{
			return StartCoroutine(DoShow());
		}
		return null;
	}

	public void Hide(Dispatcher sender = null)
	{
		mHideRequested = true;
	}

	public void ToggleShowMenu(Dispatcher sender = null)
	{
		if (mVisible)
		{
			Hide(sender);
		}
		else
		{
			Show(sender);
		}
	}

	public void ForceShowMenu()
	{
		if (!mVisible)
		{
			StartCoroutine(DoShow());
		}
	}

	private void Awake()
	{
		sInst = this;
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private void OnApplicationPause()
	{
		if ((bool)sInst && MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay && MetagameHelper.Inst.Menu == MetagameHelper.MenuStatus.NotInMenu && !Cordy.Inst.IsDying && !PauseManager.Inst.IsPaused() && Time.timeScale != 0f && !disableUI)
		{
			if ((bool)PowerUpUI.Inst)
			{
				PowerUpUI.Inst.Hide();
			}
			FlurryHelper.Inst.forcedPause = true;
			sInst.Show();
		}
	}

	private void HideQuitEtcButtons(Anim anim)
	{
		anim["btn_leaderboard"].EnableRendering(false);
		anim["txt_leaderboard"].EnableRendering(false);
		if (!PortCompat.ShowMoreGames)   // port: the "games by SilverTree" store link is gone
		{
			anim["btn_otherGames"].EnableRendering(false);
			anim["txt_otherGames"].EnableRendering(false);
		}
	}

	private IEnumerator DoShow()
	{
		Memory.ReleaseUnused();
		FlurryHelper.Inst.pausesThisGame++;
		FlurryHelper.Inst.pausesThisSession++;
		FlurryHelper.Inst.flurryLogEvent("Gameplay_Paused", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.ForcedPause(), FlurryHelper.Inst.PausesThisGame(), FlurryHelper.Inst.PausesThisSession(), FlurryHelper.Inst.LastLoadedTrackerName()));
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.PauseMenu;
		anim = UnityEngine.Object.Instantiate(pausePrefab) as Anim;
		anim.speed = 0f;
		anim.EnableRendering(false);
		anim.gameObject.layer = 13;
		TextField[] fields = anim.GetComponentsInChildren<TextField>();
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].gameObject.layer = 13;
		}
		mVisible = true;
		mHideRequested = false;
		PauseManager.Inst.Pause();
		HUD.Inst.Hide();
		VignetteFX.Enable(true);
		anim["txt_otherGames"].KeyTextField.SetMaxWidth(160f);
		UIButtonInfo btn_options = new UIButtonInfo(anim["btn_options"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_achievements = new UIButtonInfo(anim["btn_achievements"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_controls = new UIButtonInfo(anim["btn_controls"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_upgrades = new UIButtonInfo(anim["btn_upgrades"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_otherGames = new UIButtonInfo(anim["btn_otherGames"], 3, 4, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo btn_continue = new UIButtonInfo(anim["btn_continue"], 3, 4, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo btn_quit = new UIButtonInfo(anim["btn_quit"], 3, 4, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo btn_leaderboard = new UIButtonInfo(anim["btn_leaderboard"], 3, 4, 0.5f, 0.5f, 0.5f, 0.5f);
		btn_otherGames.allowed = PortCompat.ShowMoreGames;   // port: hidden, so not touchable either
		UIButtonInfo[] buttons = new UIButtonInfo[8] { btn_options, btn_achievements, btn_controls, btn_upgrades, btn_otherGames, btn_continue, btn_quit, btn_leaderboard };
		SelectableButtonInfo select_btn_options = btn_options.CreateSelectableInfo();
		SelectableButtonInfo select_btn_achievements = btn_achievements.CreateSelectableInfo();
		SelectableButtonInfo select_btn_controls = btn_controls.CreateSelectableInfo();
		SelectableButtonInfo select_btn_upgrades = btn_upgrades.CreateSelectableInfo();
		SelectableButtonInfo select_btn_otherGames = btn_otherGames.CreateSelectableInfo();
		SelectableButtonInfo select_btn_continue = btn_continue.CreateSelectableInfo();
		SelectableButtonInfo select_btn_quit = btn_quit.CreateSelectableInfo();
		SelectableButtonInfo select_btn_leaderboard = btn_leaderboard.CreateSelectableInfo();
		SelectableButtonInfo select_btn_quit_or_leaderboard = select_btn_quit;
		select_btn_quit_or_leaderboard.down = select_btn_upgrades;
		select_btn_quit_or_leaderboard.right = select_btn_upgrades;
		select_btn_upgrades.up = select_btn_quit_or_leaderboard;
		select_btn_upgrades.left = select_btn_quit_or_leaderboard;
		select_btn_upgrades.left2 = select_btn_otherGames;
		select_btn_upgrades.right = select_btn_continue;
		select_btn_upgrades.down = select_btn_options;
		select_btn_options.up = select_btn_upgrades;
		select_btn_options.left = select_btn_otherGames;
		select_btn_options.left2 = select_btn_quit_or_leaderboard;
		select_btn_options.down = select_btn_achievements;
		select_btn_options.down2 = select_btn_controls;
		select_btn_options.right = select_btn_continue;
		select_btn_achievements.up = select_btn_options;
		select_btn_achievements.down = select_btn_controls;
		select_btn_achievements.down2 = select_btn_continue;
		select_btn_achievements.right = select_btn_continue;
		select_btn_achievements.left = select_btn_otherGames;
		select_btn_controls.up = select_btn_achievements;
		select_btn_controls.up2 = select_btn_options;
		select_btn_controls.right = select_btn_continue;
		select_btn_controls.left = select_btn_otherGames;
		select_btn_otherGames.up = select_btn_controls;
		select_btn_otherGames.up2 = select_btn_achievements;
		select_btn_otherGames.right = select_btn_controls;
		select_btn_otherGames.right2 = select_btn_continue;
		select_btn_continue.up = select_btn_controls;
		select_btn_continue.up2 = select_btn_achievements;
		select_btn_continue.left = select_btn_controls;
		select_btn_continue.left2 = select_btn_otherGames;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[7] { select_btn_options, select_btn_achievements, select_btn_controls, select_btn_upgrades, select_btn_otherGames, select_btn_continue, select_btn_quit_or_leaderboard };
		btn_options.onPressStarted = (Delegates.Action)Delegate.Combine(btn_options.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_options.onPressPaused = (Delegates.Action)Delegate.Combine(btn_options.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_options.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_options.onPressConfirmed, (Delegates.Action)(() =>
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
		btn_otherGames.onPressStarted = (Delegates.Action)Delegate.Combine(btn_otherGames.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_otherGames.onPressPaused = (Delegates.Action)Delegate.Combine(btn_otherGames.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_otherGames.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_otherGames.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_upgrades.onPressStarted = (Delegates.Action)Delegate.Combine(btn_upgrades.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_upgrades.onPressPaused = (Delegates.Action)Delegate.Combine(btn_upgrades.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_upgrades.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_upgrades.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_controls.onPressStarted = (Delegates.Action)Delegate.Combine(btn_controls.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_controls.onPressPaused = (Delegates.Action)Delegate.Combine(btn_controls.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_controls.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_controls.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_quit.onPressStarted = (Delegates.Action)Delegate.Combine(btn_quit.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_quit.onPressPaused = (Delegates.Action)Delegate.Combine(btn_quit.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_quit.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_quit.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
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
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
		}));
		anim["txt_otherGames"].KeyTextField.DrawLocalizedText(Text.Inst["gamesBySilverTree"]);
		anim["txt_gearNumber"].KeyTextField.DrawLocalizedText(Purchase.Inst.gearCount.ToString());
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		anim.EnableRendering(true);
		HideQuitEtcButtons(anim);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim.PlayTrack(2, 1f, LoopType.Loop);
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, string.Empty);
		while (!mHideRequested)
		{
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				btn_continue.clicked = true;
				yield return UpdateMgr.Inst.StartSequence(null, btn_continue.DoFakePress(), SequenceType.RealTime, true);
			}
			else if (ButtonMgr.Inst.menuButton.IsJustPressed)
			{
				btn_options.clicked = true;
				yield return UpdateMgr.Inst.StartSequence(null, btn_options.DoFakePress(), SequenceType.RealTime, true);
			}
			if (btn_options.clicked)
			{
				btn_options.clicked = false;
				FlurryHelper.Inst.prevControls = Options.Inst.mControlScheme;
				FlurryHelper.Inst.prevGraphics = Options.Inst.mGraphicSetting;
				FlurryHelper.Inst.prevSound = Options.Inst.soundOn;
				FlurryHelper.Inst.prevMusic = Options.Inst.musicOn;
				FlurryHelper.Inst.flurryLogEvent("Pause_Options", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsBefore(), FlurryHelper.Inst.GraphicsBefore(), FlurryHelper.Inst.SoundBefore(), FlurryHelper.Inst.MusicBefore()));
				OptionsUI ui = SceneHelper.Find<OptionsUI>();
				if ((bool)ui)
				{
					anim.PlayTrack(0, -1f, LoopType.Clamp);
					while (!anim.AtStart)
					{
						yield return null;
					}
					anim.EnableRendering(false);
					yield return ui.Show();
					if (!mHideRequested)
					{
						anim.PlayTrack(0, 1f, LoopType.Clamp);
						anim.EnableRendering(true);
						HideQuitEtcButtons(anim);
						while (!anim.AtEnd)
						{
							yield return null;
						}
						anim.PlayTrack(2, 1f, LoopType.Loop);
						yield return null;
						SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
					}
				}
			}
			if (btn_achievements.clicked)
			{
				btn_achievements.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Pause_Achievements", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AchievementsEarned()));
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				AchievementList alist = SceneHelper.Find<AchievementList>();
				if (alist != null)
				{
					CoroutineHandle proc = alist.ShowAchievements();
					while (!proc.IsDone)
					{
						yield return null;
					}
				}
				anim.PlayTrack(5, -1f, LoopType.Clamp);
				HideQuitEtcButtons(anim);
				while (!anim.AtStart)
				{
					yield return null;
				}
				anim.PlayTrack(2, 1f, LoopType.Loop);
				yield return null;
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
			}
			if (btn_upgrades.clicked)
			{
				btn_upgrades.clicked = false;
				FlurryHelper.Inst.drivenFrom = "Pause";
				FlurryHelper.Inst.flurryLogEvent("Pause_Prizes", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.SessionGearCount()));
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				anim.EnableRendering(false, false);
				CoroutineHandle proc2 = StoreUI.Inst.Show();
				while (!proc2.IsDone)
				{
					yield return null;
				}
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
				anim.PlayTrack(2, 1f, LoopType.Loop);
				yield return null;
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_upgrades);
			}
			if (btn_controls.clicked)
			{
				btn_controls.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Pause_Controls", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsBefore()));
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				IEnumerator proc3 = TitleSequence.Inst.DoControlScreenUI(true);
				while (proc3.MoveNext())
				{
					yield return null;
				}
				anim.PlayTrack(5, -1f, LoopType.Clamp);
				while (!anim.AtStart)
				{
					yield return null;
				}
				anim.PlayTrack(2, 1f, LoopType.Loop);
				yield return null;
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_controls);
			}
			if (btn_otherGames.clicked)
			{
				btn_otherGames.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Pause_SilverTreeGames", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsBefore(), FlurryHelper.Inst.GraphicsBefore(), FlurryHelper.Inst.SoundBefore(), FlurryHelper.Inst.MusicBefore()));
				Link.GoToGames();
			}
			if (btn_continue.clicked)
			{
				btn_continue.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Pause_Continue", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow(), FlurryHelper.Inst.GraphicsNow(), FlurryHelper.Inst.SoundNow(), FlurryHelper.Inst.MusicNow()));
				break;
			}
			if (btn_quit.clicked)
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
					btn_quit.clicked = false;
					while (!confirm.IsDone)
					{
						yield return null;
					}
					anim.PlayTrack(5, -1f, LoopType.Clamp);
				}
				if (confirmed)
				{
					FlurryHelper.Inst.flurryLogEvent("Gameplay_QuitFrom", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.ConsumablesUsedThisGame(), FlurryHelper.Inst.ConsumablesUsedLifetime(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.CurrentMaxHeight("QuitFromHeight"), FlurryHelper.Inst.LastLoadedTrackerName()));
					IEnumerator proc4 = QuitGame.Quit();
					while (proc4.MoveNext())
					{
						yield return null;
					}
					break;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_quit);
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		if (anim.IsRenderingEnabled())
		{
			anim.PlayTrack(0, -1f, LoopType.Clamp);
			while (!anim.AtStart)
			{
				yield return null;
			}
			anim.EnableRendering(false);
		}
		VignetteFX.Enable(false);
		if (VignetteFX.RefCount == 0)
		{
			while (VignetteFX.IsShowingEffects)
			{
				yield return null;
			}
		}
		HUD.Inst.Show();
		PauseManager.Inst.Unpause();
		if (ShouldShowPowerUpUI)
		{
			PowerUpUI.Inst.Show(PowerUpUI.Inst.lastSender);
		}
		mVisible = false;
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
		anim.Dispose();
		Memory.ReleaseUnused();
	}
}
