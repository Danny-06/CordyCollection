using System;
using System.Collections;
using UnityEngine;

public class PauseUI : ReloadableMonoBehaviour
{
	private const int kTrackAppear = 0;

	private const int kTrackLoop = 1;

	private const int kTrackPulse = 2;

	private const int kTrackTap = 3;

	private const int kTrackRelease = 4;

	private const int kTrackVanish = 5;

	public Anim pausePrefab;

	public Iris irisPrefab;

	private Anim anim;

	private bool mVisible;

	private bool mHideRequested;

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

	public CoroutineHandle Show(Dispatcher sender = null)
	{
		if (!mVisible && (!MetagameHelper.Inst || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay))
		{
			return UpdateMgr.Inst.StartSequence(base.gameObject, DoShow(), SequenceType.RealTime, true);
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
			UpdateMgr.Inst.StartSequence(base.gameObject, DoShow(), SequenceType.RealTime, true);
		}
	}

	private void Awake()
	{
		if (sInst == null)
		{
			sInst = this;
		}
		UnloadTexture();
	}

	private void UnloadTexture()
	{
		PortCompat.UnloadAsset(pausePrefab.GetComponent<Atlas>().textureSheet);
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
		if ((bool)sInst && (bool)MetagameHelper.Inst && MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay && MetagameHelper.Inst.Menu == MetagameHelper.MenuStatus.NotInMenu && !MetagameHelper.Inst.GetCurrentLevelData().levelName.StartsWith("Pre") && (bool)Cordy.Inst && !Cordy.Inst.IsDying && (bool)CordyInput.Inst && CordyInput.Inst.enabled && (bool)PauseManager.Inst && !PauseManager.Inst.IsPaused() && Time.timeScale != 0f)
		{
			if ((bool)FlurryHelper.Inst)
			{
				FlurryHelper.Inst.forcedPause = true;
			}
			sInst.Show();
		}
	}

	private void HideQuitEtcButtons(Anim anim)
	{
	}

	private IEnumerator DoShow()
	{
		if ((bool)Cordy.Inst && Cordy.Inst.respawning)
		{
			yield break;
		}
		Memory.ReleaseUnused();
		AutoSaver.SaveNow();
		FlurryHelper.Inst.pausesThisGame++;
		FlurryHelper.Inst.pausesThisSession++;
		if (FlurryHelper.Inst != null)
		{
			LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
			string levelName = ((currentLevelData == null) ? Application.loadedLevelName : currentLevelData.levelName);
			FlurryHelper.Inst.flurryLogEvent("Pause", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelName), FlurryHelper.Inst.LevelStars(levelName), FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
		}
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
		if ((bool)HUD.Inst)
		{
			HUD.Inst.Hide();
		}
		VignetteFX.Enable(true);
		UIButtonInfo btn_settings = new UIButtonInfo(anim["btn_settings"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_gameCenter = new UIButtonInfo(anim["btn_achievements"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_controls = new UIButtonInfo(anim["btn_controls"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_store = new UIButtonInfo(anim["btn_store"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_moreGames = null;
		if (PortCompat.ShowMoreGames && !DeviceInfo.IsTV)
		{
			btn_moreGames = new UIButtonInfo(anim["btn_moreGames"], 3, 4, 0.5f, 0.5f, 0.2f, 0.2f);
		}
		UIButtonInfo btn_buyFullGame = new UIButtonInfo(anim["btn_buyFullGame"], 3, 4, 0.5f, 0.5f, 0.2f, 0.2f);
		UIButtonInfo btn_continue = new UIButtonInfo(anim["btn_continue"], 3, 4, 0.5f, 0.5f, 0.2f, 0.2f);
		UIButtonInfo btn_quit = new UIButtonInfo(anim["btn_quit"], 3, 4, 0.5f, 0.5f, 0.2f, 0.2f);
		UIButtonInfo btn_replay = new UIButtonInfo(anim["btn_replay"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_levelSelect = new UIButtonInfo(anim["btn_levelSelect"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo[] buttons = new UIButtonInfo[10] { btn_settings, btn_gameCenter, btn_controls, btn_store, btn_moreGames, btn_buyFullGame, btn_replay, btn_levelSelect, btn_continue, btn_quit };
		SelectableButtonInfo select_btn_settings = btn_settings.CreateSelectableInfo();
		SelectableButtonInfo select_btn_gameCenter = btn_gameCenter.CreateSelectableInfo();
		SelectableButtonInfo select_btn_store = btn_store.CreateSelectableInfo();
		SelectableButtonInfo select_btn_moreGames = ((btn_moreGames == null) ? null : btn_moreGames.CreateSelectableInfo());
		SelectableButtonInfo select_btn_buyFullGame = btn_buyFullGame.CreateSelectableInfo();
		SelectableButtonInfo select_btn_replay = btn_replay.CreateSelectableInfo();
		SelectableButtonInfo select_btn_levelSelect = btn_levelSelect.CreateSelectableInfo();
		SelectableButtonInfo select_btn_continue = btn_continue.CreateSelectableInfo();
		SelectableButtonInfo select_btn_quit = btn_quit.CreateSelectableInfo();
		select_btn_quit.right = select_btn_buyFullGame;
		select_btn_quit.right2 = select_btn_store;
		select_btn_quit.down = select_btn_buyFullGame;
		select_btn_quit.down2 = select_btn_replay;
		select_btn_store.left = select_btn_buyFullGame;
		select_btn_store.left2 = select_btn_quit;
		select_btn_store.down = select_btn_buyFullGame;
		select_btn_store.down2 = select_btn_continue;
		select_btn_replay.left = select_btn_settings;
		select_btn_replay.left2 = select_btn_quit;
		select_btn_replay.up = select_btn_buyFullGame;
		select_btn_replay.up2 = select_btn_quit;
		select_btn_replay.right = select_btn_levelSelect;
		select_btn_replay.right2 = select_btn_continue;
		select_btn_replay.down = select_btn_settings;
		select_btn_replay.down2 = select_btn_gameCenter;
		select_btn_levelSelect.left = select_btn_replay;
		select_btn_levelSelect.left2 = select_btn_settings;
		select_btn_levelSelect.right = select_btn_continue;
		select_btn_levelSelect.right2 = select_btn_store;
		select_btn_levelSelect.down = select_btn_settings;
		select_btn_levelSelect.down2 = select_btn_gameCenter;
		select_btn_levelSelect.up = select_btn_buyFullGame;
		select_btn_levelSelect.up2 = select_btn_store;
		select_btn_continue.left = select_btn_levelSelect;
		select_btn_continue.left2 = select_btn_replay;
		select_btn_continue.up = select_btn_buyFullGame;
		select_btn_continue.up2 = select_btn_store;
		select_btn_continue.right = select_btn_gameCenter;
		select_btn_continue.right2 = select_btn_moreGames;
		select_btn_continue.down = select_btn_gameCenter;
		select_btn_continue.down2 = select_btn_moreGames;
		select_btn_settings.right = select_btn_replay;
		select_btn_settings.right2 = select_btn_levelSelect;
		select_btn_settings.up = select_btn_replay;
		select_btn_settings.up2 = select_btn_buyFullGame;
		if (select_btn_moreGames != null)
		{
			select_btn_moreGames.left = select_btn_gameCenter;
			select_btn_moreGames.left2 = select_btn_continue;
			select_btn_moreGames.up = select_btn_continue;
			select_btn_moreGames.up2 = select_btn_buyFullGame;
		}
		select_btn_gameCenter.left = select_btn_continue;
		select_btn_gameCenter.left2 = select_btn_levelSelect;
		select_btn_gameCenter.up = select_btn_continue;
		select_btn_gameCenter.up2 = select_btn_buyFullGame;
		select_btn_gameCenter.right = select_btn_moreGames;
		select_btn_gameCenter.right2 = select_btn_store;
		select_btn_buyFullGame.left = select_btn_quit;
		select_btn_buyFullGame.left2 = select_btn_replay;
		select_btn_buyFullGame.up = select_btn_store;
		select_btn_buyFullGame.up2 = select_btn_quit;
		select_btn_buyFullGame.right = select_btn_store;
		select_btn_buyFullGame.right2 = select_btn_continue;
		select_btn_buyFullGame.down = select_btn_continue;
		select_btn_buyFullGame.down2 = select_btn_levelSelect;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[9] { select_btn_settings, select_btn_gameCenter, select_btn_store, select_btn_moreGames, select_btn_buyFullGame, select_btn_replay, select_btn_levelSelect, select_btn_continue, select_btn_quit };
		UIButtonInfo[] array = buttons;
		foreach (UIButtonInfo button in array)
		{
			if (button == null)
			{
				continue;
			}
			button.onPressStarted = (Delegates.Action)Delegate.Combine(button.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			button.onPressPaused = (Delegates.Action)Delegate.Combine(button.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			if (button != btn_continue)
			{
				button.onPressConfirmed = (Delegates.Action)Delegate.Combine(button.onPressConfirmed, (Delegates.Action)(() =>
				{
					Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
				}));
			}
			else
			{
				button.onPressConfirmed = (Delegates.Action)Delegate.Combine(button.onPressConfirmed, (Delegates.Action)(() =>
				{
					Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
				}));
			}
		}
		if ((bool)anim["txt_gearNumber"])
		{
			anim["txt_gearNumber"].KeyTextField.DrawLocalizedText(Purchase.Inst.gearCount.ToString());
		}
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		anim.EnableRendering(true);
		btn_buyFullGame.layer.KeyTextField.SetMaxLines(2);
		if (btn_moreGames == null && anim["btn_moreGames"] != null)
		{
			anim["btn_moreGames"].EnableRendering(false);
			if ((bool)anim["txt_moreGames"])
			{
				anim["txt_moreGames"].EnableRendering(false);
			}
		}
		bool wasPurchased = Purchase.Inst.IsPreviouslyPurchased();
		btn_buyFullGame.layer.EnableRendering(!wasPurchased);
		anim["icon_shoppingCart"].EnableRendering(!wasPurchased);
		anim["txt_paused_afterBuying"].EnableRendering(wasPurchased);
		anim["txt_paused"].EnableRendering(!wasPurchased);
		anim["btn_gameCenter"].EnableRendering(false);
		anim["txt_gameCenter"].EnableRendering(false);
		HideQuitEtcButtons(anim);
		if (!MetagameHelper.Inst.IsShowingMapAtEnd())
		{
			while (!anim.AtEnd)
			{
				yield return null;
			}
		}
		anim.PlayTrack(1, 1f, LoopType.Loop);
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
				btn_settings.clicked = true;
				yield return UpdateMgr.Inst.StartSequence(null, btn_settings.DoFakePress(), SequenceType.RealTime, true);
			}
			if (MetagameHelper.Inst.IsShowingMapAtEnd())
			{
				btn_levelSelect.clicked = true;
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
					anim.EnableRendering(false);
					yield return ui.Show();
					if (!mHideRequested)
					{
						anim.PlayTrack(0, 1f, LoopType.Clamp);
						anim.EnableRendering(true);
						if (btn_moreGames == null && anim["btn_moreGames"] != null)
						{
							anim["btn_moreGames"].EnableRendering(false);
							if ((bool)anim["txt_moreGames"])
							{
								anim["txt_moreGames"].EnableRendering(false);
							}
						}
						bool purchased = Purchase.Inst.IsPreviouslyPurchased();
						btn_buyFullGame.layer.EnableRendering(!purchased);
						anim["icon_shoppingCart"].EnableRendering(!purchased);
						anim["txt_paused_afterBuying"].EnableRendering(purchased);
						anim["txt_paused"].EnableRendering(!purchased);
						anim["btn_gameCenter"].EnableRendering(false);
						anim["txt_gameCenter"].EnableRendering(false);
						HideQuitEtcButtons(anim);
						while (!anim.AtEnd)
						{
							yield return null;
						}
						anim.PlayTrack(1, 1f, LoopType.Loop);
						yield return null;
						SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
					}
				}
			}
			if (btn_gameCenter.clicked)
			{
				btn_gameCenter.clicked = false;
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
				bool purchased2 = Purchase.Inst.IsPreviouslyPurchased();
				btn_buyFullGame.layer.EnableRendering(!purchased2);
				anim["icon_shoppingCart"].EnableRendering(!purchased2);
				anim["txt_paused_afterBuying"].EnableRendering(purchased2);
				anim["txt_paused"].EnableRendering(!purchased2);
				anim["btn_gameCenter"].EnableRendering(false);
				anim["txt_gameCenter"].EnableRendering(false);
				if (btn_moreGames == null && anim["btn_moreGames"] != null)
				{
					anim["btn_moreGames"].EnableRendering(false);
					if ((bool)anim["txt_moreGames"])
					{
						anim["txt_moreGames"].EnableRendering(false);
					}
				}
				HideQuitEtcButtons(anim);
				while (!anim.AtStart)
				{
					yield return null;
				}
				anim.PlayTrack(1, 1f, LoopType.Loop);
				yield return null;
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
			}
			if (btn_store.clicked)
			{
				btn_store.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Store_Pause_Select", FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.PurchasesPurchased());
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.EnableRendering(false, false);
				CoroutineHandle proc2 = StoreUI2.Inst.Show();
				while (!proc2.IsDone)
				{
					yield return null;
				}
				if (!StoreUI2.Inst.backedOut)
				{
					break;
				}
				anim.EnableRendering(true, false);
				anim.PlayTrack(5, -1f, LoopType.Clamp);
				anim.PlayTrack(1, 1f, LoopType.Loop);
				yield return null;
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_store);
			}
			if (btn_levelSelect.clicked)
			{
				btn_levelSelect.clicked = false;
				if ((bool)WorldMapSequence.Inst)
				{
					WorldMapSequence.Inst.Trigger(null);
					btn_levelSelect.clicked = true;
					if (FlurryHelper.Inst != null)
					{
						FlurryHelper.Inst.drivenFrom = "Pause";
						LevelData currentLevelData2 = MetagameHelper.Inst.GetCurrentLevelData();
						string levelName2 = ((currentLevelData2 == null) ? Application.loadedLevelName : currentLevelData2.levelName);
						FlurryHelper.Inst.flurryLogEvent("Pause_LevelSelect", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelName2), FlurryHelper.Inst.LevelStars(levelName2), FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
					}
					break;
				}
			}
			if (btn_replay.clicked)
			{
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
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
				}, title: Text.Inst["restartLevelTitle"], msg: Text.Inst["restartLevelDescription"], confirmLabel: Text.Inst["yes"], cancelLabel: Text.Inst["no"], showIcon: DialogIcon.Alert);
				while (!confirmed && !canceled)
				{
					yield return null;
				}
				if (canceled)
				{
					btn_replay.clicked = false;
					while (!confirm.IsDone)
					{
						yield return null;
					}
					anim.PlayTrack(5, -1f, LoopType.Clamp);
				}
				if (confirmed)
				{
					while (!confirm.IsDone)
					{
						yield return null;
					}
					anim.EnableRendering(false);
					MetagameHelper.Inst.ReloadCurrentLevel();
					if (FlurryHelper.Inst != null)
					{
						LevelData currentLevelData3 = MetagameHelper.Inst.GetCurrentLevelData();
						string levelName3 = ((currentLevelData3 == null) ? Application.loadedLevelName : currentLevelData3.levelName);
						FlurryHelper.Inst.flurryLogEvent("Pause_Restart", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelName3), FlurryHelper.Inst.LevelStars(levelName3), FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
					}
					break;
				}
				InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, string.Empty);
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_quit);
			}
			if (btn_moreGames != null && btn_moreGames.clicked)
			{
				btn_moreGames.clicked = false;
				Link.GoToGames();
			}
			if (btn_buyFullGame.clicked)
			{
				btn_buyFullGame.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("FullGame_Pause_Select", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				bool isDone = false;
				bool purchased3 = Purchase.Inst.IsPreviouslyPurchased();
				Delegates.Action<bool> OnResult = (bool aresult) =>
				{
					isDone = true;
				};
				Purchase.Inst.BuyFullGame(false, OnResult);
				while (!isDone)
				{
					yield return null;
				}
				FlurryHelper.Inst.flurryLogEvent((purchased3 == Purchase.Inst.IsPreviouslyPurchased()) ? "FullGame_Pause_Cancel" : "FullGame_Pause_Confirm", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
				anim.PlayTrack(5, -1f, LoopType.Clamp);
				purchased3 = Purchase.Inst.IsPreviouslyPurchased();
				btn_buyFullGame.layer.EnableRendering(!purchased3);
				anim["icon_shoppingCart"].EnableRendering(!purchased3);
				anim["txt_paused_afterBuying"].EnableRendering(purchased3);
				anim["txt_paused"].EnableRendering(!purchased3);
				anim["btn_gameCenter"].EnableRendering(false);
				anim["txt_gameCenter"].EnableRendering(false);
				if (btn_moreGames == null && anim["btn_moreGames"] != null)
				{
					anim["btn_moreGames"].EnableRendering(false);
					if ((bool)anim["txt_moreGames"])
					{
						anim["txt_moreGames"].EnableRendering(false);
					}
				}
				while (!anim.AtStart)
				{
					yield return null;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
				anim.PlayTrack(1, 1f, LoopType.Loop);
			}
			if (btn_continue.clicked)
			{
				btn_continue.clicked = false;
				if (FlurryHelper.Inst != null)
				{
					LevelData currentLevelData4 = MetagameHelper.Inst.GetCurrentLevelData();
					string levelName4 = ((currentLevelData4 == null) ? Application.loadedLevelName : currentLevelData4.levelName);
					FlurryHelper.Inst.flurryLogEvent("Pause_Continue", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelName4), FlurryHelper.Inst.LevelStars(levelName4), FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
				}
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
				bool confirmed2 = false;
				bool canceled2 = false;
				CoroutineHandle confirm2 = NewDialog.Confirm(callback: (bool result) =>
				{
					if (result)
					{
						confirmed2 = true;
					}
					else
					{
						canceled2 = true;
					}
				}, title: Text.Inst["exitGameTitle"], msg: Text.Inst["exitGameDescription"], confirmLabel: Text.Inst["yes"], cancelLabel: Text.Inst["no"], showIcon: DialogIcon.Alert);
				NewDialog.Inst.requestWaitAtEndHack = true;
				while (!confirmed2 && !canceled2)
				{
					yield return null;
				}
				if (canceled2)
				{
					NewDialog.Inst.requestWaitAtEndHack = false;
					btn_quit.clicked = false;
					while (!confirm2.IsDone)
					{
						yield return null;
					}
					anim.PlayTrack(5, -1f, LoopType.Clamp);
				}
				if (confirmed2)
				{
					FlurryHelper.Inst.flurryLogEvent("Gameplay_QuitFrom", FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LastLoadedLevelName());
					int i2 = 0;
					for (float t = 0f; t < 0.325f || i2 < 3; i2++)
					{
						yield return null;
						t += RealTime.DeltaTime;
					}
					IEnumerator proc3 = QuitGame.Quit();
					while (proc3.MoveNext())
					{
						yield return null;
					}
					yield break;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_quit);
			}
			bool purchased4 = Purchase.Inst.IsPreviouslyPurchased();
			if (wasPurchased != purchased4)
			{
				wasPurchased = purchased4;
				btn_buyFullGame.layer.EnableRendering(!purchased4);
				anim["icon_shoppingCart"].EnableRendering(!purchased4);
				anim["txt_paused_afterBuying"].EnableRendering(purchased4);
				anim["txt_paused"].EnableRendering(!purchased4);
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		if (!btn_levelSelect.clicked && anim.IsRenderingEnabled())
		{
			anim.PlayTrack(5, 1f, LoopType.Clamp);
			while (!anim.AtEnd)
			{
				yield return null;
			}
			anim.EnableRendering(false);
		}
		UnloadTexture();
		VignetteFX.Enable(false);
		if (!btn_levelSelect.clicked)
		{
			if (VignetteFX.RefCount == 0)
			{
				while (VignetteFX.IsShowingEffects)
				{
					yield return null;
				}
			}
			HUD.Inst.Show();
		}
		PauseManager.Inst.Unpause();
		mVisible = false;
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
		anim.Dispose();
		Memory.ReleaseUnused();
	}
}
