using System;
using System.Collections;
using UnityEngine;

public class OptionsUI : MonoBehaviour
{
	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackLoop = 2;

	private const int kTrackTap = 3;

	private const int kTrackRelease = 4;

	private const int kTrackVanish = 5;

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

	private IEnumerator DoShow()
	{
		anim = UnityEngine.Object.Instantiate(optionsPrefab) as Anim;
		anim.speed = 0f;
		anim.EnableRendering(false);
		anim["btn_more"].KeyTextField.SetMaxWidth(130f);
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
		UIButtonInfo btn_back;
		UIButtonInfo btn_continue;
		UIButtonInfo btn_quit;
		UIButtonInfo btn_more;
		SelectableButtonInfo select_btn_1;
		SelectableButtonInfo select_btn_2;
		SelectableButtonInfo select_btn_3;
		SelectableButtonInfo select_btn_4;
		SelectableButtonInfo select_btn_5;
		SelectableButtonInfo select_btn_6;
		SelectableButtonInfo select_btn_back;
		SelectableButtonInfo select_btn_continue;
		SelectableButtonInfo select_btn_quit;
		SelectableButtonInfo select_btn_more;
		SetUpOptionsButtons(anim, out buttons, out selectInfos, out btn_1, out btn_2, out btn_3, out btn_4, out btn_5, out btn_6, out btn_back, out btn_continue, out btn_quit, out btn_more, out select_btn_1, out select_btn_2, out select_btn_3, out select_btn_4, out select_btn_5, out select_btn_6, out select_btn_back, out select_btn_continue, out select_btn_quit, out select_btn_more);
		UIButtonInfo[] optionButtons = new UIButtonInfo[6] { btn_1, btn_2, btn_3, btn_4, btn_5, btn_6 };
		SelectableButtonInfo[] select_optionButtons = new SelectableButtonInfo[6] { select_btn_1, select_btn_2, select_btn_3, select_btn_4, select_btn_5, select_btn_6 };
		int optionButtonsIndex = 0;
		UIButtonInfo btn_sounds = optionButtons[optionButtonsIndex++];
		UIButtonInfo btn_music = optionButtons[optionButtonsIndex++];
		UIButtonInfo btn_graphics = optionButtons[optionButtonsIndex++];
		UIButtonInfo btn_controls = optionButtons[optionButtonsIndex++];
		SelectableButtonInfo select_btn_controls = select_optionButtons[optionButtonsIndex - 1];
		btn_controls.layer.KeyTextField.DrawLocalizedText(Text.Inst["CONTROLS"]);
		if (optionButtonsIndex < optionButtons.Length)
		{
			if (optionButtonsIndex > 0)
			{
				select_optionButtons[optionButtonsIndex - 1].down = select_optionButtons[optionButtons.Length - 1].down;
				select_optionButtons[optionButtonsIndex - 1].down2 = select_optionButtons[optionButtons.Length - 1].down2;
				select_optionButtons[optionButtonsIndex - 1].right = select_optionButtons[optionButtons.Length - 1].right;
				select_optionButtons[optionButtonsIndex - 1].right2 = select_optionButtons[optionButtons.Length - 1].right2;
				select_optionButtons[optionButtonsIndex - 1].left = select_optionButtons[optionButtons.Length - 1].left;
				select_optionButtons[optionButtonsIndex - 1].left2 = select_optionButtons[optionButtons.Length - 1].left2;
				select_btn_back.up = select_optionButtons[optionButtonsIndex - 1];
				select_btn_back.right = select_optionButtons[optionButtonsIndex - 1];
				select_btn_continue.up = select_optionButtons[optionButtonsIndex - 1];
				select_btn_continue.left = select_optionButtons[optionButtonsIndex - 1];
			}
			GameObject mover = new GameObject("mover");
			mover.transform.parent = anim.transform;
			mover.transform.localPosition = Vector3.zero;
			btn_1.layer.transform.parent.parent = mover.transform;
			mover.transform.localPosition = new Vector3(0f, (float)(optionButtons.Length - optionButtonsIndex) * (btn_2.layer.transform.localPosition.y - btn_1.layer.transform.localPosition.y) * 0.5f, 0f);
		}
		ToggleSoundButton(btn_sounds, true);
		ToggleMusicButton(btn_music, true);
		ToggleGraphicButton(btn_graphics, true);
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		anim.EnableRendering(true);
		for (; optionButtonsIndex < optionButtons.Length; optionButtonsIndex++)
		{
			optionButtons[optionButtonsIndex].layer.EnableRendering(false);
		}
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim.PlayTrack(2, 1f, LoopType.Loop);
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19985, string.Empty);
		while (!mHideRequested)
		{
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				FlurryHelper.Inst.flurryLogEvent("Options_Back", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow(), FlurryHelper.Inst.GraphicsNow(), FlurryHelper.Inst.SoundNow(), FlurryHelper.Inst.MusicNow()));
				btn_back.clicked = true;
			}
			if (btn_sounds.clicked)
			{
				btn_sounds.clicked = false;
				ToggleSoundButton(btn_sounds);
			}
			if (btn_music.clicked)
			{
				btn_music.clicked = false;
				ToggleMusicButton(btn_music);
			}
			if (btn_graphics.clicked)
			{
				btn_graphics.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_graphicsWait"]);
				yield return null;
				btn_graphics.clicked = false;
				ToggleGraphicButton(btn_graphics);
			}
			if (btn_controls.clicked)
			{
				btn_controls.clicked = false;
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				IEnumerator proc = TitleSequence.Inst.DoControlScreenUI(true);
				while (proc.MoveNext())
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
			if (btn_more.clicked)
			{
				btn_more.clicked = false;
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				FlurryHelper.Inst.flurryLogEvent("Options_More", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsBefore(), FlurryHelper.Inst.GraphicsBefore(), FlurryHelper.Inst.SoundBefore(), FlurryHelper.Inst.MusicBefore()));
				anim["txt_options"].EnableRendering(false);
				yield return StartCoroutine(DoShowScreen2());
				anim["txt_options"].EnableRendering(true);
				if (!mHideRequested)
				{
					anim.PlayTrack(5, -1f, LoopType.Clamp);
					while (!anim.AtStart)
					{
						yield return null;
					}
					anim.PlayTrack(2, 1f, LoopType.Loop);
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_more);
				}
				else
				{
					anim.EnableRendering(false);
				}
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
				FlurryHelper.Inst.flurryLogEvent("Options_Continue", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsNow(), FlurryHelper.Inst.GraphicsNow(), FlurryHelper.Inst.SoundNow(), FlurryHelper.Inst.MusicNow()));
				PauseUI.Inst.Hide();
				mHideRequested = true;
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
					anim.PlayTrack(5, -1f, LoopType.Clamp);
				}
				if (confirmed)
				{
					IEnumerator proc2 = QuitGame.Quit();
					while (proc2.MoveNext())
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

	private IEnumerator DoShowScreen2()
	{
		Anim anim = UnityEngine.Object.Instantiate(optionsPrefab) as Anim;
		anim.speed = 0f;
		anim.EnableRendering(false);
		anim.gameObject.layer = 13;
		TextField[] fields = anim.GetComponentsInChildren<TextField>();
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].gameObject.layer = 13;
		}
		VignetteFX.Enable(true);
		UIButtonInfo[] buttons;
		SelectableButtonInfo[] selectInfos;
		UIButtonInfo btn_1;
		UIButtonInfo btn_2;
		UIButtonInfo btn_3;
		UIButtonInfo btn_4;
		UIButtonInfo btn_5;
		UIButtonInfo btn_6;
		UIButtonInfo btn_back;
		UIButtonInfo btn_continue;
		UIButtonInfo btn_quit;
		UIButtonInfo btn_more;
		SelectableButtonInfo select_btn_1;
		SelectableButtonInfo select_btn_2;
		SelectableButtonInfo select_btn_3;
		SelectableButtonInfo select_btn_4;
		SelectableButtonInfo select_btn_5;
		SelectableButtonInfo select_btn_6;
		SelectableButtonInfo select_btn_back;
		SelectableButtonInfo select_btn_continue;
		SelectableButtonInfo select_btn_quit;
		SelectableButtonInfo select_btn_more;
		SetUpOptionsButtons(anim, out buttons, out selectInfos, out btn_1, out btn_2, out btn_3, out btn_4, out btn_5, out btn_6, out btn_back, out btn_continue, out btn_quit, out btn_more, out select_btn_1, out select_btn_2, out select_btn_3, out select_btn_4, out select_btn_5, out select_btn_6, out select_btn_back, out select_btn_continue, out select_btn_quit, out select_btn_more);
		UIButtonInfo[] optionButtons = new UIButtonInfo[6] { btn_1, btn_2, btn_3, btn_4, btn_5, btn_6 };
		SelectableButtonInfo[] select_optionButtons = new SelectableButtonInfo[6] { select_btn_1, select_btn_2, select_btn_3, select_btn_4, select_btn_5, select_btn_6 };
		int optionButtonsIndex = 0;
		// Port: no in-app purchases switch (see PortCompat.NoInAppPurchases).
		bool purchased = PortCompat.NoInAppPurchases;
		UIButtonInfo btn_calibrate = ((Options.Inst.controlScheme != ControlScheme.Accelerometer) ? null : optionButtons[optionButtonsIndex++]);
		SelectableButtonInfo select_btn_calibrate = ((Options.Inst.controlScheme != ControlScheme.Accelerometer) ? null : select_optionButtons[optionButtonsIndex - 1]);
		UIButtonInfo btn_sensitivity = ((Options.Inst.controlScheme != ControlScheme.Accelerometer) ? null : optionButtons[optionButtonsIndex++]);
		UIButtonInfo btn_resetStory = optionButtons[optionButtonsIndex++];
		SelectableButtonInfo select_btn_resetStory = select_optionButtons[optionButtonsIndex - 1];
		UIButtonInfo btn_allowPurchasing = (purchased ? null : optionButtons[optionButtonsIndex++]);
		if (optionButtonsIndex < optionButtons.Length)
		{
			if (optionButtonsIndex > 0)
			{
				select_optionButtons[optionButtonsIndex - 1].down = select_optionButtons[optionButtons.Length - 1].down;
				select_optionButtons[optionButtonsIndex - 1].down2 = select_optionButtons[optionButtons.Length - 1].down2;
				select_optionButtons[optionButtonsIndex - 1].right = select_optionButtons[optionButtons.Length - 1].right;
				select_optionButtons[optionButtonsIndex - 1].right2 = select_optionButtons[optionButtons.Length - 1].right2;
				select_optionButtons[optionButtonsIndex - 1].left = select_optionButtons[optionButtons.Length - 1].left;
				select_optionButtons[optionButtonsIndex - 1].left2 = select_optionButtons[optionButtons.Length - 1].left2;
				select_btn_back.up = select_optionButtons[optionButtonsIndex - 1];
				select_btn_back.right = select_optionButtons[optionButtonsIndex - 1];
				select_btn_continue.up = select_optionButtons[optionButtonsIndex - 1];
				select_btn_continue.left = select_optionButtons[optionButtonsIndex - 1];
			}
			GameObject mover = new GameObject("mover");
			mover.transform.parent = anim.transform;
			mover.transform.localPosition = Vector3.zero;
			btn_1.layer.transform.parent.parent = mover.transform;
			mover.transform.localPosition = new Vector3(0f, (float)(optionButtons.Length - optionButtonsIndex) * (btn_2.layer.transform.localPosition.y - btn_1.layer.transform.localPosition.y) * 0.5f, 0f);
		}
		if (btn_calibrate != null)
		{
			btn_calibrate.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_calibrate"]);
		}
		btn_resetStory.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_resetStory"]);
		if (btn_allowPurchasing != null)
		{
			btn_allowPurchasing.layer.KeyTextField.DrawLocalizedText(Text.Inst[(!Options.Inst.purchaseEnabled) ? "options_purchasingOff" : "options_purchasingOn"]);
		}
		if (btn_sensitivity != null)
		{
			ToggleSensitivityButton(btn_sensitivity, true);
		}
		anim.PlayTrack(5, -1f, LoopType.Clamp);
		yield return null;
		anim.EnableRendering(true);
		for (; optionButtonsIndex < optionButtons.Length; optionButtonsIndex++)
		{
			optionButtons[optionButtonsIndex].layer.EnableRendering(false);
		}
		btn_more.layer.EnableRendering(false);
		while (!anim.AtStart)
		{
			yield return null;
		}
		anim.PlayTrack(2, 1f, LoopType.Loop);
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19985, string.Empty);
		while (!mHideRequested)
		{
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				btn_back.clicked = true;
			}
			if (btn_calibrate != null && btn_calibrate.clicked)
			{
				btn_calibrate.clicked = false;
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(5, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				CoroutineHandle alert = NewDialog.Alert(Text.Inst["calibration_title"], Text.Inst["calibration_message"], Text.Inst["ok"], DialogIcon.None);
				while (!alert.IsDone)
				{
					yield return null;
				}
				CordyInput.Inst.CalibrateAccelerometer(true);
				FlurryHelper.Inst.tiltCalibrated = true;
				anim.PlayTrack(5, -1f, LoopType.Clamp);
				while (!anim.AtStart)
				{
					yield return null;
				}
				anim.PlayTrack(2, 1f, LoopType.Loop);
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_calibrate);
			}
			if (btn_sensitivity != null && btn_sensitivity.clicked)
			{
				btn_sensitivity.clicked = false;
				FlurryHelper.Inst.prevSensitivity = Options.Inst.sensitivity;
				ToggleSensitivityButton(btn_sensitivity);
			}
			if (btn_allowPurchasing != null && btn_allowPurchasing.clicked)
			{
				btn_allowPurchasing.clicked = false;
				Options.Inst.purchaseEnabled = !Options.Inst.purchaseEnabled;
				btn_allowPurchasing.layer.KeyTextField.DrawLocalizedText(Text.Inst[(!Options.Inst.purchaseEnabled) ? "options_purchasingOff" : "options_purchasingOn"]);
			}
			if (btn_resetStory.clicked)
			{
				btn_resetStory.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("ResetGame", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.ControlsNow()));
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
				}, title: Text.Inst["options_resetStory"], msg: Text.Inst["resetStoryPrompt1"], confirmLabel: Text.Inst["yes"], cancelLabel: Text.Inst["no"], showIcon: DialogIcon.Alert);
				while (!confirmed && !canceled)
				{
					yield return null;
				}
				while (!confirm.IsDone)
				{
					yield return null;
				}
				if (canceled)
				{
					FlurryHelper.Inst.flurryLogEvent("ResetGame_No", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.ControlsNow()));
					while (!confirm.IsDone)
					{
						yield return null;
					}
					anim.PlayTrack(5, -1f, LoopType.Clamp);
					while (!anim.AtStart)
					{
						yield return null;
					}
					anim.PlayTrack(2, 1f, LoopType.Loop);
				}
				if (confirmed)
				{
					FlurryHelper.Inst.flurryLogEvent("ResetGame_Yes", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.ControlsNow()));
					Options.Inst.ClearStory();
					ResumeData.Inst.ClearStory();
					Options.Inst.Save();
					ResumeData.Inst.Save();
					MetagameHelper.LoadLevel("csky_title");
					PauseUI.Inst.Hide();
					mHideRequested = true;
					break;
				}
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_resetStory);
			}
			if (btn_back.clicked)
			{
				btn_back.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("More_Back", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.ControlsNow(), FlurryHelper.Inst.TiltCalibrated(), FlurryHelper.Inst.SensitivityBefore(), FlurryHelper.Inst.SensitivityNow()));
				break;
			}
			if (btn_continue.clicked)
			{
				MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
				btn_continue.clicked = false;
				PauseUI.Inst.Hide();
				mHideRequested = true;
				FlurryHelper.Inst.flurryLogEvent("More_Continue", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.ControlsNow(), FlurryHelper.Inst.TiltCalibrated(), FlurryHelper.Inst.SensitivityBefore(), FlurryHelper.Inst.SensitivityNow()));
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
				Options.Inst.Save();
				while (!confirmed2 && !canceled2)
				{
					yield return null;
				}
				if (canceled2)
				{
					btn_quit.clicked = false;
					while (!confirm2.IsDone)
					{
						yield return null;
					}
					anim.PlayTrack(5, -1f, LoopType.Clamp);
				}
				if (confirmed2)
				{
					IEnumerator proc = QuitGame.Quit();
					while (proc.MoveNext())
					{
						yield return null;
					}
					break;
				}
				anim.PlayTrack(5, -1f, LoopType.Clamp);
				while (!anim.AtStart)
				{
					yield return null;
				}
				anim.PlayTrack(2, 1f, LoopType.Loop);
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_quit);
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		if (anim.IsRenderingEnabled())
		{
			anim.PlayTrack(5, 1f, LoopType.Clamp);
			while (!anim.AtEnd)
			{
				yield return null;
			}
			anim.EnableRendering(false);
		}
		Options.Inst.Save();
		VignetteFX.Enable(false);
		if (VignetteFX.RefCount == 0)
		{
			while (VignetteFX.IsShowingEffects)
			{
				yield return null;
			}
		}
		anim.Dispose();
	}

	private void SetUpOptionsButtons(Anim anim, out UIButtonInfo[] buttons, out SelectableButtonInfo[] selectInfos, out UIButtonInfo btn_1, out UIButtonInfo btn_2, out UIButtonInfo btn_3, out UIButtonInfo btn_4, out UIButtonInfo btn_5, out UIButtonInfo btn_6, out UIButtonInfo btn_back, out UIButtonInfo btn_continue, out UIButtonInfo btn_quit, out UIButtonInfo btn_more, out SelectableButtonInfo select_btn_1, out SelectableButtonInfo select_btn_2, out SelectableButtonInfo select_btn_3, out SelectableButtonInfo select_btn_4, out SelectableButtonInfo select_btn_5, out SelectableButtonInfo select_btn_6, out SelectableButtonInfo select_btn_back, out SelectableButtonInfo select_btn_continue, out SelectableButtonInfo select_btn_quit, out SelectableButtonInfo select_btn_more)
	{
		btn_1 = new UIButtonInfo(anim["btn_difficulty"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_2 = new UIButtonInfo(anim["btn_sounds"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_3 = new UIButtonInfo(anim["btn_music"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_4 = new UIButtonInfo(anim["btn_graphics"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_5 = new UIButtonInfo(anim["btn_reset"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_6 = new UIButtonInfo(anim["btn_controls"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_back = new UIButtonInfo(anim["btn_back"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_continue = new UIButtonInfo(anim["btn_continue"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_quit = new UIButtonInfo(anim["btn_quit"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		btn_more = new UIButtonInfo(anim["btn_more"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
		buttons = new UIButtonInfo[10] { btn_1, btn_2, btn_3, btn_4, btn_5, btn_6, btn_back, btn_continue, btn_quit, btn_more };
		select_btn_1 = btn_1.CreateSelectableInfo();
		select_btn_2 = btn_2.CreateSelectableInfo();
		select_btn_3 = btn_3.CreateSelectableInfo();
		select_btn_4 = btn_4.CreateSelectableInfo();
		select_btn_5 = btn_5.CreateSelectableInfo();
		select_btn_6 = btn_6.CreateSelectableInfo();
		select_btn_back = btn_back.CreateSelectableInfo();
		select_btn_continue = btn_continue.CreateSelectableInfo();
		select_btn_quit = btn_quit.CreateSelectableInfo();
		select_btn_more = btn_more.CreateSelectableInfo();
		select_btn_quit.down = select_btn_1;
		select_btn_quit.right = select_btn_1;
		select_btn_more.down = select_btn_1;
		select_btn_more.left = select_btn_1;
		select_btn_1.up = select_btn_more;
		select_btn_1.up2 = select_btn_quit;
		select_btn_1.down = select_btn_2;
		select_btn_1.left = select_btn_quit;
		select_btn_1.left2 = select_btn_back;
		select_btn_1.right = select_btn_more;
		select_btn_1.right2 = select_btn_continue;
		select_btn_2.up = select_btn_1;
		select_btn_2.down = select_btn_3;
		select_btn_2.left = select_btn_quit;
		select_btn_2.left2 = select_btn_back;
		select_btn_2.right = select_btn_more;
		select_btn_2.right2 = select_btn_continue;
		select_btn_3.up = select_btn_2;
		select_btn_3.down = select_btn_4;
		select_btn_3.left = select_btn_back;
		select_btn_3.right = select_btn_continue;
		select_btn_4.up = select_btn_3;
		select_btn_4.down = select_btn_5;
		select_btn_4.left = select_btn_back;
		select_btn_4.right = select_btn_continue;
		select_btn_5.up = select_btn_4;
		select_btn_5.down = select_btn_6;
		select_btn_5.down2 = select_btn_continue;
		select_btn_5.left = select_btn_back;
		select_btn_5.right = select_btn_continue;
		select_btn_6.up = select_btn_5;
		select_btn_6.down = select_btn_continue;
		select_btn_6.left = select_btn_back;
		select_btn_6.right = select_btn_continue;
		select_btn_back.up = select_btn_5;
		select_btn_back.right = select_btn_6;
		select_btn_continue.up = select_btn_5;
		select_btn_continue.left = select_btn_6;
		selectInfos = new SelectableButtonInfo[10] { select_btn_1, select_btn_2, select_btn_3, select_btn_4, select_btn_5, select_btn_6, select_btn_back, select_btn_continue, select_btn_quit, select_btn_more };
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
		UIButtonInfo obj28 = btn_more;
		obj28.onPressStarted = (Delegates.Action)Delegate.Combine(obj28.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		UIButtonInfo obj29 = btn_more;
		obj29.onPressPaused = (Delegates.Action)Delegate.Combine(obj29.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		UIButtonInfo obj30 = btn_more;
		obj30.onPressConfirmed = (Delegates.Action)Delegate.Combine(obj30.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
	}

	private void ToggleSoundButton(UIButtonInfo btn, bool updateTextOnly = false)
	{
		if (!updateTextOnly)
		{
			Options.Inst.soundOn = !Options.Inst.soundOn;
			Cordy.Inst.RegisterCordySFX(Options.Inst.soundOn ? true : false);
		}
		btn.layer.KeyTextField.DrawLocalizedText(Text.Inst[(!Options.Inst.soundOn) ? "options_soundIsOff" : "options_soundIsOn"]);
	}

	private void ToggleMusicButton(UIButtonInfo btn, bool updateTextOnly = false)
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
		btn.layer.KeyTextField.DrawLocalizedText(Text.Inst[(!Options.Inst.musicOn) ? "options_musicIsOff" : "options_musicIsOn"]);
	}

	private void ToggleGraphicButton(UIButtonInfo btn, bool updateTextOnly = false)
	{
		if (!updateTextOnly)
		{
			Options.Inst.graphicSetting = ((Options.Inst.graphicSetting != GraphicSetting.Low) ? GraphicSetting.Low : GraphicSetting.High);
		}
		switch (Options.Inst.graphicSetting)
		{
		case GraphicSetting.Low:
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_graphicsLow"]);
			break;
		case GraphicSetting.High:
		case GraphicSetting.NotSet:
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_graphicsHigh"]);
			break;
		default:
			btn.layer.KeyTextField.DrawNonLocalizedText(Options.Inst.graphicSetting.ToString());
			break;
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
			switch (Options.Inst.controlScheme)
			{
			case ControlScheme.Accelerometer:
				Options.Inst.controlScheme = ControlScheme.TouchSlide;
				break;
			case ControlScheme.TouchSlide:
				Options.Inst.controlScheme = ControlScheme.VirtualGamePad;
				break;
			default:
				Options.Inst.controlScheme = ControlScheme.Accelerometer;
				break;
			}
		}
		switch (Options.Inst.controlScheme)
		{
		case ControlScheme.Accelerometer:
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_accelerometer"]);
			break;
		case ControlScheme.TouchSlide:
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_touchSlide"]);
			break;
		default:
			btn.layer.KeyTextField.DrawLocalizedText(Text.Inst["options_virtualGamePad"]);
			break;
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
}
