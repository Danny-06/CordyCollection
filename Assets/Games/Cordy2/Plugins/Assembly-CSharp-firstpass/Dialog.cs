using System;
using System.Collections;
using UnityEngine;

public class Dialog : ReloadableMonoBehaviour
{
	public static Color kTintPress = new Color(0.611f, 0.686f, 0.843f);

	public Anim alertPrefab;

	public Anim spinnerPrefab;

	private static Dialog sInst;

	private bool mAlertShowing;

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

	public static Coroutine Alert(string title, string msg, string btnLabel, Delegates.Action callback = null, bool keepVignette = false)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return sInst.StartCoroutine(sInst.DoAlert(title, msg, btnLabel, callback, keepVignette));
	}

	public static Coroutine Confirm(string title, string msg, string confirmLabel, string cancelLabel, Delegates.Action<bool> callback = null, bool keepVignette = false)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return sInst.StartCoroutine(sInst.DoConfirm(title, msg, confirmLabel, cancelLabel, callback, keepVignette));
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
		if (sInst == null)
		{
			sInst = this;
		}
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private IEnumerator DoAlert(string title, string msg, string btnLabel, Delegates.Action callback, bool keepVignette)
	{
		mAlertShowing = true;
		VignetteFX.Enable(true);
		using (Anim ui = UnityEngine.Object.Instantiate(alertPrefab) as Anim)
		{
			ui["btn_cancel"].EnableRendering(false);
			ui["btn_confirm"].EnableRendering(false);
			ui.Batch.GetTextField("txt_title").DrawLocalizedText(title);
			ui.Batch.GetTextField("txt_message").DrawLocalizedText(msg);
			ui.Batch.GetTextField("txt_continue").DrawLocalizedText(btnLabel);
			UIButtonInfo btn_continue = new UIButtonInfo(ui["btn_continue"], -1, -1, 0.25f, 0.4f, 0.25f, 0.4f);
			UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_continue };
			SelectableButtonInfo select_btn_continue = btn_continue.CreateSelectableInfo();
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[1] { select_btn_continue };
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
			ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20042, string.Empty);
			do
			{
				yield return null;
				if (SelectionUI.Inst[SelectionUI.Index.Menu].state == SelectionFX.State.Gone && ButtonMgr.Inst.confirmButton.IsJustPressed)
				{
					btn_continue.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_continue.DoFakePress(), SequenceType.RealTime, true);
				}
			}
			while (!btn_continue.clicked);
			btn_continue.clicked = false;
			btn_continue.layer.KeySprite.modColor = kTintPress;
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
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

	private IEnumerator DoConfirm(string title, string msg, string confirmLabel, string cancelLabel, Delegates.Action<bool> callback, bool keepVignette)
	{
		mAlertShowing = true;
		VignetteFX.Enable(true);
		bool result = true;
		using (Anim ui = UnityEngine.Object.Instantiate(alertPrefab) as Anim)
		{
			ui["btn_continue"].EnableRendering(false);
			ui.Batch.GetTextField("txt_title").DrawLocalizedText(title);
			ui.Batch.GetTextField("txt_message").DrawLocalizedText(msg);
			ui.Batch.GetTextField("txt_confirm").DrawLocalizedText(confirmLabel);
			ui.Batch.GetTextField("txt_cancel").DrawLocalizedText(cancelLabel);
			UIButtonInfo btn_confirm = new UIButtonInfo(ui["btn_confirm"], -1, -1, 0.05f, 0.5f, 0.05f, 0.5f);
			UIButtonInfo btn_cancel = new UIButtonInfo(ui["btn_cancel"], -1, -1, 0.05f, 0.5f, 0.05f, 0.5f);
			UIButtonInfo[] buttons = new UIButtonInfo[2] { btn_confirm, btn_cancel };
			SelectableButtonInfo select_btn_confirm = btn_confirm.CreateSelectableInfo();
			SelectableButtonInfo select_btn_cancel = (select_btn_confirm.left = btn_cancel.CreateSelectableInfo());
			select_btn_cancel.right = select_btn_confirm;
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[2] { select_btn_confirm, select_btn_cancel };
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_confirm);
			ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20042, string.Empty);
			while (true)
			{
				if (ButtonMgr.Inst.cancelButton.IsJustPressed)
				{
					btn_cancel.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_cancel.DoFakePress(), SequenceType.RealTime, true);
				}
				else if (SelectionUI.Inst[SelectionUI.Index.Menu].state == SelectionFX.State.Gone && ButtonMgr.Inst.confirmButton.IsJustPressed)
				{
					btn_confirm.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_confirm.DoFakePress(), SequenceType.RealTime, true);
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

	private IEnumerator DoSpinner()
	{
		ChainOfCommand.Callback openWideAndSwallow = (TouchRef touch) => false;
		InputMgr.Inst.onTouchBegin.Subscribe(openWideAndSwallow, 20041, string.Empty);
		for (float t = 0f; t < 0.333f; t += RealTime.DeltaTime)
		{
			yield return null;
		}
		using (Anim ui = UnityEngine.Object.Instantiate(spinnerPrefab) as Anim)
		{
			while (!ui.AtStart)
			{
				ui.speed = ((mSpinnerCount != 0) ? 1f : (-1f));
				ui["loadingSpinner"].KeySprite.Root.Rotate(Vector3.forward, (float)Math.PI * -2f * RealTime.DeltaTime);
				yield return null;
			}
		}
		mSpinnerShowing = false;
		InputMgr.Inst.onTouchBegin.Unsubscribe(openWideAndSwallow);
	}
}
