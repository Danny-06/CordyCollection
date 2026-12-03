using System;
using System.Collections;
using UnityEngine;

public class OptionsUI : ReloadableMonoBehaviour
{
	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackTap = 2;

	private const int kTrackRelease = 3;

	private const int kTrackVanish = 4;

	public Anim optionsPrefab;

	private Anim anim;

	private bool mVisible;

	private bool mHideRequested;

	private static OptionsUI sInst;

	public static OptionsUI Inst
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

	private void UnloadTexture()
	{
		PortCompat.UnloadAsset(optionsPrefab.GetComponent<Atlas>().textureSheet);
	}

	private IEnumerator DoShow()
	{
		anim = UnityEngine.Object.Instantiate(optionsPrefab) as Anim;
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
		VignetteFX.Enable(true);
		UIButtonInfo[] buttons;
		SelectableButtonInfo[] selectInfos;
		UIButtonInfo btn_1;
		UIButtonInfo btn_2;
		UIButtonInfo btn_3;
		UIButtonInfo btn_4;
		UIButtonInfo btn_5;
		UIButtonInfo btn_6;
		UIButtonInfo btn_7;
		UIButtonInfo btn_8;
		UIButtonInfo btn_back;
		UIButtonInfo btn_continue;
		UIButtonInfo btn_quit;
		SelectableButtonInfo select_btn_1;
		SelectableButtonInfo select_btn_2;
		SelectableButtonInfo select_btn_3;
		SelectableButtonInfo select_btn_4;
		SelectableButtonInfo select_btn_5;
		SelectableButtonInfo select_btn_6;
		SelectableButtonInfo select_btn_7;
		SelectableButtonInfo select_btn_8;
		SelectableButtonInfo select_btn_back;
		SelectableButtonInfo select_btn_continue;
		SelectableButtonInfo select_btn_quit;
		SetUpOptionsButtons(anim, out buttons, out selectInfos, out btn_1, out btn_2, out btn_3, out btn_4, out btn_5, out btn_6, out btn_7, out btn_8, out btn_back, out btn_continue, out btn_quit, out select_btn_1, out select_btn_2, out select_btn_3, out select_btn_4, out select_btn_5, out select_btn_6, out select_btn_7, out select_btn_8, out select_btn_back, out select_btn_continue, out select_btn_quit);
		UIButtonInfo[] optionButtons = new UIButtonInfo[8] { btn_1, btn_2, btn_3, btn_4, btn_5, btn_6, btn_7, btn_8 };
		SelectableButtonInfo[] select_optionButtons = new SelectableButtonInfo[8] { select_btn_1, select_btn_2, select_btn_3, select_btn_4, select_btn_5, select_btn_6, select_btn_7, select_btn_8 };
		int optionButtonsIndex = 0;
		UIButtonInfo[] array = optionButtons;
		foreach (UIButtonInfo btn in array)
		{
			if (btn != null && (bool)btn.layer)
			{
				btn.layer.KeyTextField.SetMaxWidth(264f);
			}
		}
		UIButtonInfo btn_music = optionButtons[optionButtonsIndex++];
		UIButtonInfo btn_sound = optionButtons[optionButtonsIndex++];
		UIButtonInfo btn_restore = optionButtons[optionButtonsIndex++];
		SelectableButtonInfo select_btn_restore = select_optionButtons[optionButtonsIndex - 1];
		UIButtonInfo btn_graphics = optionButtons[optionButtonsIndex++];
		UIButtonInfo btn_controls = null;
		if (!DeviceInfo.IsTV)
		{
			btn_controls = optionButtons[optionButtonsIndex++];
		}
		UIButtonInfo btn_feedback = optionButtons[optionButtonsIndex++];
		// Port: no Restore Purchase (nothing is sold) and no Send Feedback (it went to SilverTree's server). Their
		// slots stay in place but are hidden, the way the game hides its unused slots, so the grid keeps its shape.
		UIButtonInfo hidden_restore = btn_restore;
		UIButtonInfo hidden_feedback = btn_feedback;
		btn_restore = null;
		btn_feedback = null;
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		anim.EnableRendering(true);
		AnimLayer icon_sound = anim["icon_sound"];
		AnimLayer icon_music = anim["icon_music"];
		ToggleSoundButton(btn_sound, icon_sound, true);
		ToggleMusicButton(btn_music, icon_music, true);
		if (btn_restore != null)
		{
			btn_restore.layer.KeyTextField.DrawNonLocalizedText("options_restorePurchase");
		}
		SetFeedbackText(btn_feedback);
		ToggleGraphicButton(btn_graphics, true);
		ToggleControlButton(btn_controls, true);
		for (; optionButtonsIndex < optionButtons.Length; optionButtonsIndex++)
		{
			if ((bool)optionButtons[optionButtonsIndex].layer)
			{
				optionButtons[optionButtonsIndex].layer.EnableRendering(false);
			}
		}
		foreach (UIButtonInfo hidden in new UIButtonInfo[2] { hidden_restore, hidden_feedback })
		{
			if (hidden != null && (bool)hidden.layer)
			{
				hidden.layer.EnableRendering(false);
			}
		}
		if (!PauseUI.Inst.IsActive)
		{
			btn_continue.layer.EnableRendering(false);
			anim["txt_continue"].EnableRendering(false);
		}
		SelectableButtonInfo.AutoConnectSelectables(selectInfos);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19985, string.Empty);
		while (!mHideRequested)
		{
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				FlurryHelper.Inst.flurryLogEvent("Options_Back", FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow(), FlurryHelper.Inst.GraphicsNow(), FlurryHelper.Inst.SoundNow(), FlurryHelper.Inst.MusicNow());
				btn_back.clicked = true;
			}
			if (btn_sound.clicked)
			{
				btn_sound.clicked = false;
				ToggleSoundButton(btn_sound, icon_sound);
			}
			if (btn_music.clicked)
			{
				btn_music.clicked = false;
				ToggleMusicButton(btn_music, icon_music);
			}
			if (btn_restore != null && btn_restore.clicked)
			{
				btn_restore.clicked = false;
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(4, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				bool isDone = false;
				Delegates.Action<bool> onResult = (bool aresult) =>
				{
					isDone = true;
				};
				int restoredCount = BillingMgr.Inst.RestoreCount;
				Purchase.Inst.RestoreTransaction(onResult);
				int lastRestoredCount = restoredCount;
				float t = 0f;
				while (!isDone && t < 20f)
				{
					yield return null;
					if (lastRestoredCount != BillingMgr.Inst.RestoreCount)
					{
						lastRestoredCount = BillingMgr.Inst.RestoreCount;
						t = 0f;
						NewDialog.EnableSpinner(false);
						yield return null;
						NewDialog.EnableSpinner(true);
					}
					t += RealTime.DeltaTime;
				}
				if (!isDone)
				{
					CoroutineHandle alert = NewDialog.Alert(Text.Inst["inappTFullGameFailed"], Text.Inst["inappMFullGameFailed"], Text.Inst["ok"], DialogIcon.None);
					while (!alert.IsDone)
					{
						yield return null;
					}
					yield return null;
				}
				bool restoredSomething = BillingMgr.Inst.RestoreCount > restoredCount;
				if (restoredSomething)
				{
					CoroutineHandle alert2 = NewDialog.Alert(Text.Inst["inappTFound"], Text.Inst["inappMFound"], Text.Inst["ok"], DialogIcon.None);
					while (!alert2.IsDone)
					{
						yield return null;
					}
				}
				if (restoredSomething)
				{
					anim.EnableRendering(false);
					break;
				}
				anim.PlayTrack(4, -1f, LoopType.Clamp);
				while (!anim.AtStart)
				{
					yield return null;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_restore);
			}
			if (btn_feedback != null && btn_feedback.clicked)
			{
				btn_feedback.clicked = false;
				IEnumerator iter = HandleFeedbackButton(btn_feedback, null);
				while (iter.MoveNext())
				{
					yield return null;
				}
			}
			if (btn_graphics.clicked)
			{
				btn_graphics.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_graphicsWait"]);
				yield return null;
				btn_graphics.clicked = false;
				ToggleGraphicButton(btn_graphics);
			}
			if (btn_controls != null && btn_controls.clicked)
			{
				btn_controls.clicked = false;
				ToggleControlButton(btn_controls);
			}
			if (btn_back.clicked)
			{
				btn_back.clicked = false;
				break;
			}
			if (btn_continue.clicked)
			{
				MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
				btn_continue.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Options_Continue", FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow(), FlurryHelper.Inst.GraphicsNow(), FlurryHelper.Inst.SoundNow(), FlurryHelper.Inst.MusicNow());
				PauseUI.Inst.Hide();
				mHideRequested = true;
				break;
			}
			if (btn_quit.clicked)
			{
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(4, 1f, LoopType.Clamp);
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
				Options.Inst.Save();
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
					anim.PlayTrack(4, -1f, LoopType.Clamp);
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
		Options.Inst.Save();
		UnloadTexture();
		VignetteFX.Enable(false);
		if (VignetteFX.RefCount == 0)
		{
			while (VignetteFX.IsShowingEffects)
			{
				yield return null;
			}
		}
		mVisible = false;
		anim.Dispose();
	}

	private void SetUpOptionsButtons(Anim anim, out UIButtonInfo[] buttons, out SelectableButtonInfo[] selectInfos, out UIButtonInfo btn_1, out UIButtonInfo btn_2, out UIButtonInfo btn_3, out UIButtonInfo btn_4, out UIButtonInfo btn_5, out UIButtonInfo btn_6, out UIButtonInfo btn_7, out UIButtonInfo btn_8, out UIButtonInfo btn_back, out UIButtonInfo btn_continue, out UIButtonInfo btn_quit, out SelectableButtonInfo select_btn_1, out SelectableButtonInfo select_btn_2, out SelectableButtonInfo select_btn_3, out SelectableButtonInfo select_btn_4, out SelectableButtonInfo select_btn_5, out SelectableButtonInfo select_btn_6, out SelectableButtonInfo select_btn_7, out SelectableButtonInfo select_btn_8, out SelectableButtonInfo select_btn_back, out SelectableButtonInfo select_btn_continue, out SelectableButtonInfo select_btn_quit)
	{
		btn_1 = new UIButtonInfo(anim["btn_music"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_2 = new UIButtonInfo(anim["btn_sound"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_3 = new UIButtonInfo(anim["btn_3"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_4 = new UIButtonInfo(anim["btn_4"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_5 = new UIButtonInfo(anim["btn_5"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_6 = new UIButtonInfo(anim["btn_6"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_7 = new UIButtonInfo(anim["btn_7"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_8 = new UIButtonInfo(anim["btn_8"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_back = new UIButtonInfo(anim["btn_back"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_continue = new UIButtonInfo(anim["btn_continue"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_quit = new UIButtonInfo(anim["btn_quit"], 2, 3, 0.5f, 0.5f, 0.1f, 0.1f);
		buttons = new UIButtonInfo[11]
		{
			btn_1, btn_2, btn_3, btn_4, btn_5, btn_6, btn_7, btn_8, btn_back, btn_continue,
			btn_quit
		};
		select_btn_1 = btn_1.CreateSelectableInfo();
		select_btn_2 = btn_2.CreateSelectableInfo();
		select_btn_3 = btn_3.CreateSelectableInfo();
		select_btn_4 = btn_4.CreateSelectableInfo();
		select_btn_5 = btn_5.CreateSelectableInfo();
		select_btn_6 = btn_6.CreateSelectableInfo();
		select_btn_7 = btn_7.CreateSelectableInfo();
		select_btn_8 = btn_8.CreateSelectableInfo();
		select_btn_back = btn_back.CreateSelectableInfo();
		select_btn_continue = btn_continue.CreateSelectableInfo();
		select_btn_quit = btn_quit.CreateSelectableInfo();
		selectInfos = new SelectableButtonInfo[11]
		{
			select_btn_1, select_btn_2, select_btn_3, select_btn_4, select_btn_5, select_btn_6, select_btn_7, select_btn_8, select_btn_back, select_btn_continue,
			select_btn_quit
		};
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_back);
		UIButtonInfo obj = btn_1;
		obj.onPressStarted = (Delegates.Action)Delegate.Combine(obj.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj2 = btn_1;
		obj2.onPressPaused = (Delegates.Action)Delegate.Combine(obj2.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj3 = btn_1;
		obj3.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj3.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		UIButtonInfo obj4 = btn_2;
		obj4.onPressStarted = (Delegates.Action)Delegate.Combine(obj4.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj5 = btn_2;
		obj5.onPressPaused = (Delegates.Action)Delegate.Combine(obj5.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj6 = btn_2;
		obj6.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj6.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		UIButtonInfo obj7 = btn_3;
		obj7.onPressStarted = (Delegates.Action)Delegate.Combine(obj7.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj8 = btn_3;
		obj8.onPressPaused = (Delegates.Action)Delegate.Combine(obj8.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj9 = btn_3;
		obj9.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj9.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		UIButtonInfo obj10 = btn_4;
		obj10.onPressStarted = (Delegates.Action)Delegate.Combine(obj10.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj11 = btn_4;
		obj11.onPressPaused = (Delegates.Action)Delegate.Combine(obj11.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj12 = btn_4;
		obj12.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj12.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		UIButtonInfo obj13 = btn_5;
		obj13.onPressStarted = (Delegates.Action)Delegate.Combine(obj13.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj14 = btn_5;
		obj14.onPressPaused = (Delegates.Action)Delegate.Combine(obj14.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj15 = btn_5;
		obj15.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj15.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		UIButtonInfo obj16 = btn_6;
		obj16.onPressStarted = (Delegates.Action)Delegate.Combine(obj16.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj17 = btn_6;
		obj17.onPressPaused = (Delegates.Action)Delegate.Combine(obj17.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj18 = btn_6;
		obj18.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj18.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		UIButtonInfo obj19 = btn_back;
		obj19.onPressStarted = (Delegates.Action)Delegate.Combine(obj19.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj20 = btn_back;
		obj20.onPressPaused = (Delegates.Action)Delegate.Combine(obj20.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj21 = btn_back;
		obj21.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj21.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
		}));
		UIButtonInfo obj22 = btn_continue;
		obj22.onPressStarted = (Delegates.Action)Delegate.Combine(obj22.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj23 = btn_continue;
		obj23.onPressPaused = (Delegates.Action)Delegate.Combine(obj23.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj24 = btn_continue;
		obj24.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj24.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
		}));
		UIButtonInfo obj25 = btn_quit;
		obj25.onPressStarted = (Delegates.Action)Delegate.Combine(obj25.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj26 = btn_quit;
		obj26.onPressPaused = (Delegates.Action)Delegate.Combine(obj26.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj27 = btn_quit;
		obj27.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj27.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
		}));
	}

	private void ShowSprite(Sprite sprite, bool show)
	{
		if ((bool)sprite && sprite.visible != show)
		{
			sprite.EnableRendering(show);
			sprite.dirty = true;
		}
	}

	private void ToggleSoundButton(UIButtonInfo btn, AnimLayer icons, bool updateTextOnly = false)
	{
		if (!updateTextOnly)
		{
			Options.Inst.soundOn = !Options.Inst.soundOn;
			if ((bool)Cordy.Inst)
			{
				Cordy.Inst.RegisterCordySFX(Options.Inst.soundOn ? true : false);
			}
			if (Options.Inst.soundOn)
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}
			else
			{
				Jukebox.Inst.FadeOutSFX("SFX_CS_ButtonDown", 0f);
				Jukebox.Inst.FadeOutSFX("SFX_CS_ButtonLetgo", 0f);
				Jukebox.Inst.FadeOutSFX("SFX_CS_ButtonConfirm", 0f);
				Jukebox.Inst.FadeOutSFX("SFX_CS_ButtonBack", 0f);
			}
		}
		btn.layer.KeyTextField.DrawLocalizedText(Text.Inst[(!Options.Inst.soundOn) ? "options_isOff" : "options_isOn"]);
		if ((bool)icons)
		{
			ShowSprite(icons.FindSprite("icon_on"), Options.Inst.soundOn);
		}
		if ((bool)icons)
		{
			ShowSprite(icons.FindSprite("icon_off"), !Options.Inst.soundOn);
		}
	}

	private void ToggleMusicButton(UIButtonInfo btn, AnimLayer icons, bool updateTextOnly = false)
	{
		if (!updateTextOnly)
		{
			Options.Inst.musicOn = !Options.Inst.musicOn;
			Jukebox.Inst.PauseMusic(!Options.Inst.musicOn);
			if (Options.Inst.musicOn)
			{
				Jukebox.Inst.PlayLastAttemptedMusic();
			}
		}
		btn.layer.KeyTextField.DrawLocalizedText(Text.Inst[(!Options.Inst.musicOn) ? "options_isOff" : "options_isOn"]);
		if ((bool)icons)
		{
			ShowSprite(icons.FindSprite("icon_on"), Options.Inst.musicOn);
		}
		if ((bool)icons)
		{
			ShowSprite(icons.FindSprite("icon_off"), !Options.Inst.musicOn);
		}
	}

	private void ToggleGraphicButton(UIButtonInfo btn, bool updateTextOnly = false)
	{
		if (!updateTextOnly)
		{
			Options.Inst.graphicSettingOverride = Options.Inst.graphicSettingOverride + 1;
			if (Options.Inst.graphicSettingOverride >= GraphicSettingOverride.NotSet)
			{
				Options.Inst.graphicSettingOverride = GraphicSettingOverride.Auto;
			}
		}
		if (btn.layer != null)
		{
			switch (Options.Inst.graphicSettingOverride)
			{
			case GraphicSettingOverride.Low:
				btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_graphicsLow"]);
				break;
			case GraphicSettingOverride.High:
				btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_graphicsHigh"]);
				break;
			default:
				btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_graphicsAuto"]);
				break;
			}
		}
	}

	private void ToggleTutorialButton(UIButtonInfo btn, bool updateTextOnly = false)
	{
		if (!updateTextOnly)
		{
			Options.Inst.tutorialOn = !Options.Inst.tutorialOn;
		}
		btn.layer.KeyTextField.DrawLocalizedText(Text.Inst[(!Options.Inst.tutorialOn) ? "options_tutorialOff" : "options_tutorialOn"]);
	}

	private void ToggleControlButton(UIButtonInfo btn, bool updateTextOnly = false)
	{
		if (!updateTextOnly)
		{
			Options.Inst.controlsVisible = !Options.Inst.controlsVisible;
		}
		if (btn != null)
		{
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst[(!Options.Inst.controlsVisible) ? "options_controlsHide" : "options_controlsShow"]);
		}
	}

	private void ToggleSensitivityButton(UIButtonInfo btn, bool updateTextOnly = false)
	{
		if (!updateTextOnly)
		{
			switch (Options.Inst.sensitivity)
			{
			case Sensitivity.Low:
				Options.Inst.sensitivity = Sensitivity.Medium;
				break;
			default:
				Options.Inst.sensitivity = Sensitivity.High;
				break;
			case Sensitivity.High:
				Options.Inst.sensitivity = Sensitivity.Low;
				break;
			}
		}
		switch (Options.Inst.sensitivity)
		{
		case Sensitivity.Low:
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_sensitivityLow"]);
			break;
		default:
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_sensitivityMedium"]);
			break;
		case Sensitivity.High:
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_sensitivityHigh"]);
			break;
		}
	}

	private void SetFeedbackText(UIButtonInfo btn)
	{
		if (btn != null && btn.layer != null)
		{
			btn.layer.KeyTextField.DrawLocalizedText("Send Feedback");
		}
	}

	private IEnumerator HandleFeedbackButton(UIButtonInfo btn, AnimLayer icons)
	{
		Feedback feedback = GetComponent<Feedback>();
		IEnumerator iter = feedback.Show();
		while (iter.MoveNext())
		{
			yield return null;
		}
	}
}
