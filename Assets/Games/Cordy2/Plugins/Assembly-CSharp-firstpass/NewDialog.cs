using System.Collections;
using UnityEngine;

public class NewDialog : ReloadableMonoBehaviour
{
	private const float MAX_TITLE_WIDTH = 500f;

	private const float MAX_TITLE_WIDTH_ICON = 350f;

	private const int kAlertTrackAppear = 0;

	private const int kAlertTrackLoop = 1;

	private const int kAlertTrackPress = 2;

	private const int kAlertTrackRelease = 3;

	private const int kAlertTrackVanish = 4;

	public Anim alertPrefab;

	public Anim spinnerPrefab;

	private static NewDialog sInst;

	public bool requestWaitAtEndHack;

	private bool mAlertShowing;

	private int mSpinnerCount;

	private bool mSpinnerShowing;

	private CoroutineHandle mSpinnerHandle;

	public static NewDialog Inst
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

	public static bool IsShowingSpin
	{
		get
		{
			return (bool)sInst && sInst.mSpinnerShowing;
		}
	}

	public static CoroutineHandle Alert(string title, string msg, string btnLabel, DialogIcon showIcon, Delegates.Action callback = null, BtnColor btnColor = BtnColor.Green)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return UpdateMgr.Inst.StartSequence(null, sInst.DoAlert(title, msg, btnLabel, showIcon, callback, btnColor), SequenceType.RealTime, true);
	}

	public static CoroutineHandle Confirm(string title, string msg, string confirmLabel, string cancelLabel, DialogIcon showIcon, Delegates.Action<bool> callback = null, BtnColor confirmColor = BtnColor.Green, BtnColor cancelColor = BtnColor.Red)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return UpdateMgr.Inst.StartSequence(null, sInst.DoConfirm(title, msg, confirmLabel, cancelLabel, showIcon, callback, confirmColor, cancelColor), SequenceType.RealTime, true);
	}

	public static CoroutineHandle Choice(string title, string msg, string rightLabel, string middleLabel, string leftLabel, DialogIcon showIcon, Delegates.Action<int> callback = null, BtnColor rightColor = BtnColor.Green, BtnColor middleColor = BtnColor.Blue, BtnColor leftColor = BtnColor.Red)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return UpdateMgr.Inst.StartSequence(null, sInst.DoChoice(title, msg, rightLabel, middleLabel, leftLabel, showIcon, callback, rightColor, middleColor, leftColor), SequenceType.RealTime, true);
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
		if (sInst.mSpinnerCount == 1 && sInst.mSpinnerHandle == null)
		{
			sInst.mSpinnerShowing = true;
			sInst.mSpinnerHandle = UpdateMgr.Inst.StartSequence(null, sInst.DoSpinner(), SequenceType.RealTime);
		}
		return true;
	}

	private void Awake()
	{
		if (sInst == null)
		{
			sInst = this;
		}
		UnloadTexture();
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
		PortCompat.UnloadAsset(alertPrefab.GetComponent<Atlas>().textureSheet);
	}

	private void SetButtonColor(AnimLayer layer, BtnColor color)
	{
		Sprite[] sprites = layer.Sprites;
		for (int i = 0; i < sprites.Length; i++)
		{
			if (color == BtnColor.Red && sprites[i].gameObject.name != "btn_red")
			{
				sprites[i].visible = false;
			}
			if (color == BtnColor.Green && sprites[i].gameObject.name != "btn_green")
			{
				sprites[i].visible = false;
			}
			if (color == BtnColor.Blue && sprites[i].gameObject.name != "btn_blue")
			{
				sprites[i].visible = false;
			}
		}
		if (color == BtnColor.Red)
		{
			layer.KeyTextField.outlineColor = new Color(0.5f, 11f / 64f, 25f / 256f);
		}
		if (color == BtnColor.Green)
		{
			layer.KeyTextField.outlineColor = new Color(7f / 64f, 65f / 256f, 13f / 256f);
		}
		if (color == BtnColor.Blue)
		{
			layer.KeyTextField.outlineColor = new Color(21f / 256f, 35f / 128f, 0.375f);
		}
	}

	private void ApplyIcon(DialogIcon icon, Anim anim)
	{
		AnimLayer animLayer = anim["icon_gear"];
		if (animLayer != null)
		{
			animLayer.EnableRendering(icon == DialogIcon.Gear);
		}
		AnimLayer animLayer2 = anim["icon_alert"];
		if (animLayer2 != null)
		{
			animLayer2.EnableRendering(icon == DialogIcon.Alert);
		}
	}

	private IEnumerator DoAlert(string title, string msg, string btnLabel, DialogIcon showIcon, Delegates.Action callback, BtnColor btnColor)
	{
		if ((bool)IndicatorUI.Inst && IndicatorUI.Inst.Exists(IndicatorUI.Index.Tap))
		{
			IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap).InstantForceHide();
		}
		mAlertShowing = true;
		VignetteFX.Enable(true);
		using (Anim ui = Object.Instantiate(alertPrefab) as Anim)
		{
			UIButtonInfo btn_continue = new UIButtonInfo(ui["btn_maybelater"], 2, 3, 0.2f, 0.4f, 0.2f, 0.1f);
			btn_continue.layer.FindTextField("txt_continue").DrawLocalizedText(btnLabel);
			SetButtonColor(btn_continue.layer, btnColor);
			ApplyIcon(showIcon, ui);
			ui["btn_confirm"].EnableRendering(false);
			ui["btn_cancel"].EnableRendering(false);
			ui["btn_ok"].EnableRendering(false);
			ui["btn_nothanks"].EnableRendering(false);
			ui.Batch.GetTextField("txt_title").SetMaxWidth((showIcon == DialogIcon.None) ? 500f : 350f);
			ui.Batch.GetTextField("txt_title").DrawLocalizedText(title);
			ui.Batch.GetTextField("txt_message").DrawLocalizedText(msg);
			ui.PlayTrack(0, 1f, LoopType.Clamp);
			while (!ui.AtEnd)
			{
				yield return null;
			}
			ui.PlayTrack(1, 1f, LoopType.Loop);
			UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_continue };
			UIButtonInfo[] array = buttons;
			foreach (UIButtonInfo button in array)
			{
				button.collisionSprite = null;
			}
			SelectableButtonInfo select_btn_continue = UIButtonInfo.CreateSelectableInfo(btn_continue);
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[1] { select_btn_continue };
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
			ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20082, string.Empty);
			while (true)
			{
				if ((ButtonMgr.Inst.confirmButton.IsJustPressed && SelectionUI.Inst[SelectionUI.Index.Menu].state == SelectionFX.State.Gone) || ButtonMgr.Inst.cancelButton.IsJustPressed)
				{
					btn_continue.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_continue.DoFakePress(), SequenceType.RealTime, true);
				}
				if (btn_continue.clicked)
				{
					break;
				}
				yield return null;
			}
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			if (callback != null)
			{
				callback();
			}
			if (requestWaitAtEndHack)
			{
				ui.speed = 0f;
				while (requestWaitAtEndHack)
				{
					yield return null;
				}
			}
			ui.PlayTrack(0, -1f, LoopType.Clamp);
			while (!ui.AtStart)
			{
				yield return null;
			}
			VignetteFX.Enable(false);
			if (VignetteFX.RefCount == 0)
			{
				while (VignetteFX.IsShowingEffects)
				{
					yield return null;
				}
			}
		}
		UnloadTexture();
		mAlertShowing = false;
	}

	private void OnLevelWasLoaded(int level)
	{
		UnloadTexture();
		mAlertShowing = false;
	}

	private IEnumerator DoConfirm(string title, string msg, string confirmLabel, string cancelLabel, DialogIcon showIcon, Delegates.Action<bool> callback, BtnColor confirmColor, BtnColor cancelColor)
	{
		if ((bool)IndicatorUI.Inst && IndicatorUI.Inst.Exists(IndicatorUI.Index.Tap))
		{
			IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap).InstantForceHide();
		}
		mAlertShowing = true;
		VignetteFX.Enable(true);
		bool result = true;
		Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		using (Anim ui = Object.Instantiate(alertPrefab) as Anim)
		{
			yield return null;
			UIButtonInfo btn_confirm = new UIButtonInfo(ui["btn_confirm"], 2, 3, 0.2f, 0.4f, 0.2f, 0.1f);
			UIButtonInfo btn_cancel = new UIButtonInfo(ui["btn_cancel"], 2, 3, 0.2f, 0.4f, 0.2f, 0.1f);
			btn_confirm.layer.FindTextField("txt_continue").DrawLocalizedText(confirmLabel);
			SetButtonColor(btn_confirm.layer, confirmColor);
			btn_cancel.layer.FindTextField("txt_continue").DrawLocalizedText(cancelLabel);
			SetButtonColor(btn_cancel.layer, cancelColor);
			ApplyIcon(showIcon, ui);
			ui["btn_ok"].EnableRendering(false);
			ui["btn_maybelater"].EnableRendering(false);
			ui["btn_nothanks"].EnableRendering(false);
			ui.Batch.GetTextField("txt_title").SetMaxWidth((showIcon == DialogIcon.None) ? 500f : 350f);
			ui.Batch.GetTextField("txt_title").DrawLocalizedText(title);
			ui.Batch.GetTextField("txt_message").DrawLocalizedText(msg);
			ui.PlayTrack(0, 1f, LoopType.Clamp);
			while (!ui.AtEnd)
			{
				yield return null;
			}
			ui.PlayTrack(1, 1f, LoopType.Loop);
			UIButtonInfo[] buttons = new UIButtonInfo[2] { btn_confirm, btn_cancel };
			UIButtonInfo[] array = buttons;
			foreach (UIButtonInfo button in array)
			{
				button.collisionSprite = null;
			}
			SelectableButtonInfo select_btn_confirm = UIButtonInfo.CreateSelectableInfo(btn_confirm);
			SelectableButtonInfo select_btn_cancel = (select_btn_confirm.left = UIButtonInfo.CreateSelectableInfo(btn_cancel));
			select_btn_cancel.right = select_btn_confirm;
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[2] { select_btn_confirm, select_btn_cancel };
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_confirm);
			ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20082, string.Empty);
			while (true)
			{
				if (ButtonMgr.Inst.cancelButton.IsJustPressed)
				{
					btn_cancel.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_cancel.DoFakePress(), SequenceType.RealTime, true);
				}
				else if (ButtonMgr.Inst.confirmButton.IsJustPressed && SelectionUI.Inst[SelectionUI.Index.Menu].state == SelectionFX.State.Gone)
				{
					btn_confirm.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_confirm.DoFakePress(), SequenceType.RealTime, true);
				}
				if (btn_confirm.clicked)
				{
					result = true;
					break;
				}
				if (btn_cancel.clicked)
				{
					result = false;
					break;
				}
				yield return null;
			}
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection((!result) ? select_btn_cancel : select_btn_confirm);
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			if (callback != null)
			{
				callback(result);
			}
			if (requestWaitAtEndHack)
			{
				ui.speed = 0f;
				while (requestWaitAtEndHack)
				{
					yield return null;
				}
			}
			ui.PlayTrack(0, -1f, LoopType.Clamp);
			while (!ui.AtStart)
			{
				yield return null;
			}
			VignetteFX.Enable(false);
			if (VignetteFX.RefCount == 0)
			{
				while (VignetteFX.IsShowingEffects)
				{
					yield return null;
				}
			}
		}
		UnloadTexture();
		mAlertShowing = false;
	}

	private IEnumerator DoChoice(string title, string msg, string rightLabel, string middleLabel, string leftLabel, DialogIcon showIcon, Delegates.Action<int> callback, BtnColor rightColor, BtnColor middleColor, BtnColor leftColor)
	{
		if ((bool)IndicatorUI.Inst && IndicatorUI.Inst.Exists(IndicatorUI.Index.Tap))
		{
			IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap).InstantForceHide();
		}
		mAlertShowing = true;
		VignetteFX.Enable(true);
		int result = 0;
		using (Anim ui = Object.Instantiate(alertPrefab) as Anim)
		{
			UIButtonInfo btn_left = new UIButtonInfo(ui["btn_ok"], 2, 3, 0.2f, 0.4f, 0.2f, 0.1f);
			UIButtonInfo btn_middle = new UIButtonInfo(ui["btn_maybelater"], 2, 3, 0.2f, 0.4f, 0.2f, 0.1f);
			UIButtonInfo btn_right = new UIButtonInfo(ui["btn_nothanks"], 2, 3, 0.2f, 0.4f, 0.2f, 0.1f);
			btn_left.layer.FindTextField("txt_continue").DrawLocalizedText(leftLabel);
			SetButtonColor(btn_left.layer, leftColor);
			btn_middle.layer.FindTextField("txt_continue").DrawLocalizedText(middleLabel);
			SetButtonColor(btn_middle.layer, middleColor);
			btn_right.layer.FindTextField("txt_continue").DrawLocalizedText(rightLabel);
			SetButtonColor(btn_right.layer, rightColor);
			ApplyIcon(showIcon, ui);
			ui["btn_confirm"].EnableRendering(false);
			ui["btn_cancel"].EnableRendering(false);
			ui.Batch.GetTextField("txt_title").SetMaxWidth((showIcon == DialogIcon.None) ? 500f : 350f);
			ui.Batch.GetTextField("txt_title").DrawLocalizedText(title);
			ui.Batch.GetTextField("txt_message").DrawLocalizedText(msg);
			ui.PlayTrack(0, 1f, LoopType.Clamp);
			while (!ui.AtEnd)
			{
				yield return null;
			}
			ui.PlayTrack(1, 1f, LoopType.Loop);
			UIButtonInfo[] buttons = new UIButtonInfo[3] { btn_left, btn_middle, btn_right };
			UIButtonInfo[] array = buttons;
			foreach (UIButtonInfo button in array)
			{
				button.collisionSprite = null;
			}
			SelectableButtonInfo select_btn_left = UIButtonInfo.CreateSelectableInfo(btn_left);
			SelectableButtonInfo select_btn_middle = UIButtonInfo.CreateSelectableInfo(btn_middle);
			SelectableButtonInfo select_btn_right = UIButtonInfo.CreateSelectableInfo(btn_right);
			select_btn_left.right = select_btn_middle;
			select_btn_middle.right = select_btn_right;
			select_btn_middle.left = select_btn_left;
			select_btn_right.left = select_btn_middle;
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[3] { select_btn_left, select_btn_middle, select_btn_right };
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_right);
			ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20082, string.Empty);
			while (true)
			{
				if (SelectionUI.Inst[SelectionUI.Index.Menu].state == SelectionFX.State.Gone && ButtonMgr.Inst.confirmButton.IsJustPressed)
				{
					btn_right.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_right.DoFakePress(), SequenceType.RealTime, true);
				}
				if (ButtonMgr.Inst.cancelButton.IsJustPressed)
				{
					btn_left.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_left.DoFakePress(), SequenceType.RealTime, true);
				}
				if (btn_right.clicked)
				{
					result = 0;
					break;
				}
				if (btn_middle.clicked)
				{
					result = 1;
					break;
				}
				if (btn_left.clicked)
				{
					result = 2;
					break;
				}
				yield return null;
			}
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionFX selectionFX = SelectionUI.Inst[SelectionUI.Index.Menu];
			SelectableButtonInfo clicked;
			switch (result)
			{
			case 0:
				clicked = select_btn_left;
				break;
			case 1:
				clicked = select_btn_middle;
				break;
			default:
				clicked = select_btn_right;
				break;
			}
			selectionFX.DeactivateMenuSelection(clicked);
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			if (callback != null)
			{
				callback(result);
			}
			if (requestWaitAtEndHack)
			{
				ui.speed = 0f;
				while (requestWaitAtEndHack)
				{
					yield return null;
				}
			}
			ui.PlayTrack(0, -1f, LoopType.Clamp);
			while (!ui.AtStart)
			{
				yield return null;
			}
			VignetteFX.Enable(false);
			if (VignetteFX.RefCount == 0)
			{
				while (VignetteFX.IsShowingEffects)
				{
					yield return null;
				}
			}
		}
		UnloadTexture();
		mAlertShowing = false;
	}

	private IEnumerator DoSpinner()
	{
		using (Anim ui = Object.Instantiate(spinnerPrefab) as Anim)
		{
			ui.PlayTrack(0, 1f, LoopType.Clamp);
			while (!ui.AtEnd)
			{
				yield return null;
			}
			while (mSpinnerCount > 0)
			{
				ui.PlayTrack(1, 2f, LoopType.Clamp);
				while (!ui.AtEnd)
				{
					yield return null;
				}
			}
			mSpinnerHandle = null;
			ui.PlayTrack(0, -1f, LoopType.Clamp);
			while (!ui.AtStart)
			{
				yield return null;
			}
		}
		mSpinnerShowing = false;
	}
}
