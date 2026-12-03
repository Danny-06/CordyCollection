using System;
using System.Collections;
using UnityEngine;

public class Dialog : MonoBehaviour
{
	public static Color kTintPress = new Color(0.611f, 0.686f, 0.843f);

	public AudioSource transitionIn;

	public AudioSource transitionOut;

	public AudioSource buttonTap;

	private float transitionInVolume;

	private float transitionOutVolume;

	public Anim alertPrefab;

	public Anim spinnerPrefab;

	public Anim tutorial2Prefab;

	private static Dialog sInst;

	private bool mAlertShowing;

	private bool mRequestTutorialFinish;

	private string mActiveTutorialMsg;

	private int mTutorialRequestCount;

	private bool mTutorialShowing;

	private int mSpinnerCount;

	private bool mSpinnerShowing;

	public static Dialog Inst
	{
		get
		{
			return sInst;
		}
	}

	public static bool IsShowing
	{
		get
		{
			return (bool)sInst && sInst.mAlertShowing;
		}
	}

	public static Coroutine Alert(string title, string msg, string btnLabel, Action callback = null, bool keepVignette = false)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return sInst.StartCoroutine(sInst.DoAlert(title, msg, btnLabel, callback, keepVignette));
	}

	public static Coroutine Confirm(string title, string msg, string confirmLabel, string cancelLabel, Action<bool> callback = null, bool keepVignette = false)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return sInst.StartCoroutine(sInst.DoConfirm(title, msg, confirmLabel, cancelLabel, callback, keepVignette));
	}

	public static Coroutine Tutorial(string msg, bool reshow, Action callback = null, string showIconName = null)
	{
		if (!sInst)
		{
			return null;
		}
		return sInst.StartCoroutine(sInst.DoTutorial(msg, reshow, callback, showIconName));
	}

	public static Coroutine KillTutorials(string msg = null)
	{
		if (!sInst)
		{
			return null;
		}
		return sInst.StartCoroutine(sInst.DoKillTutorials(msg));
	}

	public static bool EnableSpinner(bool flag)
	{
		if (!sInst)
		{
			return false;
		}
		if (flag)
		{
			sInst.mSpinnerCount++;
		}
		else if (sInst.mSpinnerCount > 0)
		{
			sInst.mSpinnerCount--;
		}
		if (sInst.mSpinnerCount == 1 && !sInst.mSpinnerShowing)
		{
			sInst.mSpinnerShowing = true;
			sInst.StartCoroutine(sInst.DoSpinner());
		}
		return true;
	}

	private void Awake()
	{
		sInst = this;
		transitionInVolume = transitionIn.volume;
		transitionOutVolume = transitionOut.volume;
	}

	private void OnDestroy()
	{
		sInst = null;
	}

	private IEnumerator DoAlert(string title, string msg, string btnLabel, Action callback, bool keepVignette)
	{
		mAlertShowing = true;
		VignetteFX.Enable(true);
		using (Anim ui = UnityEngine.Object.Instantiate(alertPrefab) as Anim)
		{
			transitionIn.volume = transitionInVolume;
			transitionIn.Play();
			ui["btn_cancel"].EnableRendering(false);
			ui["btn_confirm"].EnableRendering(false);
			ui.Batch.GetTextField("txt_title").DrawText(title);
			ui.Batch.GetTextField("txt_message").DrawText(msg);
			ui.Batch.GetTextField("txt_continue").DrawText(btnLabel);
			UIButtonInfo btn_continue = new UIButtonInfo(ui["btn_continue"], 0.25f, 0.4f);
			UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_continue };
			SelectableButtonInfo select_btn_continue = btn_continue.CreateSelectableInfoFromUIInfo();
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[1] { select_btn_continue };
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
			ChainOfCommand.Callback touchCb = (TouchRef touchRef) =>
			{
				UIButtonInfo.OnTouched(buttons, touchRef);
				return false;
			};
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20042);
			do
			{
				yield return null;
				if ((GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown((KeyCode)10) || GameInput.GetKeyDown(KeyCode.JoystickButton0)) && !UpdateMgr.Inst.ConfirmedHasNavigationKeyboard)
				{
					btn_continue.clicked = true;
				}
				if (GameInput.GetKeyDown(GameScope.BackKey) || GameInput.GetKeyDown(KeyCode.JoystickButton3) || GameInput.GetKeyDown(KeyCode.Alpha2))
				{
					btn_continue.clicked = true;
				}
			}
			while (!btn_continue.clicked);
			btn_continue.clicked = false;
			btn_continue.layer.KeySprite.modColor = kTintPress;
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
			transitionOut.volume = transitionOutVolume;
			transitionOut.Play();
			yield return StartCoroutine(ui.TransitionOut());
			if (!keepVignette)
			{
				VignetteFX.Enable(false);
				if (VignetteFX.RefCount == 0)
				{
					while (VignetteFX.IsShowingEffects)
					{
						yield return null;
					}
				}
			}
		}
		if (callback != null)
		{
			callback();
		}
		mAlertShowing = false;
	}

	private IEnumerator DoConfirm(string title, string msg, string confirmLabel, string cancelLabel, Action<bool> callback, bool keepVignette)
	{
		mAlertShowing = true;
		VignetteFX.Enable(true);
		bool result = true;
		transitionIn.volume = transitionInVolume;
		transitionIn.Play();
		using (Anim ui = UnityEngine.Object.Instantiate(alertPrefab) as Anim)
		{
			ui["btn_continue"].EnableRendering(false);
			ui.Batch.GetTextField("txt_title").DrawText(title);
			ui.Batch.GetTextField("txt_message").DrawText(msg);
			ui.Batch.GetTextField("txt_confirm").DrawText(confirmLabel);
			ui.Batch.GetTextField("txt_cancel").DrawText(cancelLabel);
			UIButtonInfo btn_confirm = new UIButtonInfo(ui["btn_confirm"], 0.05f, 0.5f);
			UIButtonInfo btn_cancel = new UIButtonInfo(ui["btn_cancel"], 0.05f, 0.5f);
			UIButtonInfo[] buttons = new UIButtonInfo[2] { btn_confirm, btn_cancel };
			SelectableButtonInfo select_btn_confirm = btn_confirm.CreateSelectableInfoFromUIInfo();
			SelectableButtonInfo select_btn_cancel = (select_btn_confirm.left = btn_cancel.CreateSelectableInfoFromUIInfo());
			select_btn_cancel.right = select_btn_confirm;
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[2] { select_btn_confirm, select_btn_cancel };
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_confirm);
			ChainOfCommand.Callback touchCb = (TouchRef touchRef) =>
			{
				UIButtonInfo.OnTouched(buttons, touchRef);
				return false;
			};
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20042);
			while (true)
			{
				if ((GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown((KeyCode)10) || GameInput.GetKeyDown(KeyCode.JoystickButton0)) && !UpdateMgr.Inst.ConfirmedHasNavigationKeyboard)
				{
					btn_confirm.clicked = true;
				}
				if (GameInput.GetKeyDown(GameScope.BackKey) || GameInput.GetKeyDown(KeyCode.JoystickButton3) || GameInput.GetKeyDown(KeyCode.Alpha2))
				{
					btn_cancel.clicked = true;
				}
				if (btn_confirm.clicked)
				{
					btn_confirm.clicked = false;
					btn_confirm.layer.KeySprite.modColor = kTintPress;
					result = true;
					break;
				}
				if (btn_cancel.clicked)
				{
					btn_cancel.clicked = false;
					btn_cancel.layer.KeySprite.modColor = kTintPress;
					result = false;
					break;
				}
				yield return null;
			}
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
			transitionOut.volume = transitionOutVolume;
			transitionOut.Play();
			yield return StartCoroutine(ui.TransitionOut());
			if (!keepVignette)
			{
				VignetteFX.Enable(false);
				if (VignetteFX.RefCount == 0)
				{
					while (VignetteFX.IsShowingEffects)
					{
						yield return null;
					}
				}
			}
		}
		if (callback != null)
		{
			callback(result);
		}
		mAlertShowing = false;
	}

	private IEnumerator DoTutorial(string msg, bool reshow, Action callback, string showIconName)
	{
		mTutorialRequestCount++;
		while (mAlertShowing || mTutorialShowing)
		{
			if (!reshow && msg == mActiveTutorialMsg)
			{
				mTutorialRequestCount--;
				yield break;
			}
			mRequestTutorialFinish = true;
			yield return null;
		}
		mRequestTutorialFinish = false;
		mTutorialShowing = true;
		mActiveTutorialMsg = msg;
		using (Anim ui = UnityEngine.Object.Instantiate(tutorial2Prefab) as Anim)
		{
			transitionIn.volume = transitionInVolume * 0.4f;
			transitionIn.Play();
			ui.Batch.GetTextField("txt_instructions").DrawText(msg);
			if (showIconName != null)
			{
				Sprite icon = ui["icon_instruction"].FindSprite(showIconName);
				if (icon != null)
				{
					icon.visible = true;
					ui["icon_instruction"].FindSprite("background").visible = true;
				}
			}
			while (!mRequestTutorialFinish && !VignetteFX.IsShowingEffects && MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay)
			{
				yield return null;
			}
			transitionOut.volume = transitionOutVolume * 0.4f;
			transitionOut.Play();
			ui.time = 0.18f;
			yield return StartCoroutine(ui.TransitionOut());
		}
		mActiveTutorialMsg = null;
		if (callback != null)
		{
			callback();
		}
		mTutorialShowing = false;
		mTutorialRequestCount--;
	}

	private IEnumerator DoKillTutorials(string msg)
	{
		int prevNumActiveTutorials = mTutorialRequestCount;
		int killedTutorials = 0;
		string curActiveMsg = mActiveTutorialMsg;
		while ((mAlertShowing || mTutorialShowing) && killedTutorials < prevNumActiveTutorials && (msg == null || !(msg != mActiveTutorialMsg)))
		{
			mRequestTutorialFinish = true;
			yield return null;
			if (curActiveMsg != mActiveTutorialMsg)
			{
				curActiveMsg = mActiveTutorialMsg;
				killedTutorials++;
			}
		}
		mRequestTutorialFinish = false;
	}

	private IEnumerator DoSpinner()
	{
		ChainOfCommand.Callback openWideAndSwallow = (TouchRef touch) => false;
		InputMgr.Inst.onTouchBegin.Subscribe(openWideAndSwallow, 20041);
		for (float t = 0f; t < 0.333f; t += RealTime.DeltaTime)
		{
			yield return null;
		}
		using (Anim ui = UnityEngine.Object.Instantiate(spinnerPrefab) as Anim)
		{
			while (!ui.AtStart)
			{
				ui.speed = ((mSpinnerCount != 0) ? 1f : (-1f));
				ui["loadingSpinner"].KeySprite.Root.RotateAround(Vector3.forward, (float)Math.PI * -2f * RealTime.DeltaTime);
				yield return null;
			}
		}
		mSpinnerShowing = false;
		InputMgr.Inst.onTouchBegin.Unsubscribe(openWideAndSwallow);
	}
}
