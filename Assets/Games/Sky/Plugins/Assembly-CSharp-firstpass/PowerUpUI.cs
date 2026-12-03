using System;
using System.Collections;
using UnityEngine;

public class PowerUpUI : MonoBehaviour
{
	private enum PowerUpUIState
	{
		None = 0,
		BlasterOnly = 1,
		BoosterOnly = 2,
		All = 3
	}

	private const int kTrackAppear = 0;

	private const int kTrackButtonPress = 1;

	private const int kTrackButtonRelease = 2;

	private const int kTrackButtonPulse = 3;

	public Anim powerUpPrefab;

	[NonSerialized]
	public Dispatcher lastSender;

	private Anim anim;

	private bool mVisible;

	private bool mHideRequested;

	private PowerUpUIState mState;

	private static PowerUpUI sInst;

	public static PowerUpUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public CoroutineHandle Show(Dispatcher sender)
	{
		if (sender != null)
		{
			lastSender = sender;
		}
		if (!mVisible && CheckButtonState() != PowerUpUIState.None)
		{
			return UpdateMgr.Inst.StartSequence(base.gameObject, DoShow(lastSender), SequenceType.RealTime, true);
		}
		return null;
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

	public void Hide()
	{
		if (mVisible)
		{
			mHideRequested = true;
		}
	}

	private PowerUpUIState CheckButtonState()
	{
		mState = PowerUpUIState.None;
		if (Purchase.Inst.BumperBlaster > 0)
		{
			if (Purchase.Inst.BumperBooster > 0)
			{
				mState = PowerUpUIState.All;
			}
			else
			{
				mState = PowerUpUIState.BlasterOnly;
			}
		}
		else if (Purchase.Inst.BumperBooster > 0)
		{
			mState = PowerUpUIState.BoosterOnly;
		}
		return mState;
	}

	private IEnumerator WaitForPurchaseInst()
	{
		while (Purchase.Inst != null)
		{
			yield return null;
		}
	}

	private IEnumerator DoShow(Dispatcher sender)
	{
		mVisible = true;
		while (MetagameHelper.Inst == null && MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay && PauseManager.Inst.IsPaused())
		{
			yield return null;
		}
		mHideRequested = false;
		anim = UnityEngine.Object.Instantiate(powerUpPrefab) as Anim;
		anim.speed = 0f;
		anim.EnableRendering(false);
		float buttonPosAnchorX = anim.Batch.canvasWidth * 0.5f;
		float buttonPosAnchorY = 0f - anim.Batch.canvasHeight + 400f;
		AnimLayer PowerUpBtnLayer = anim["icon_powerUpInLevel"];
		Transform template = PowerUpBtnLayer.Root;
		RescaleScreenFX scaler = anim.GetComponentInChildren<RescaleScreenFX>();
		scaler.xAnchor = RescaleScreenFX.XAnchor.Center;
		scaler.yAnchor = RescaleScreenFX.YAnchor.Center;
		PowerUpButton powerUpBtn_bumperBlaster = null;
		GameObject go = new GameObject("PowerUpBtn_BumperBlaster");
		Transform trans = go.transform;
		trans.parent = template.parent;
		trans.localPosition = new Vector3(buttonPosAnchorX, buttonPosAnchorY, 0f);
		trans.localRotation = Quaternion.identity;
		trans.localScale = Vector3.one;
		template.parent = trans;
		powerUpBtn_bumperBlaster = go.AddComponent<PowerUpButton>();
		powerUpBtn_bumperBlaster.numUses = PowerUpBtnLayer.FindTextField("tex_number");
		powerUpBtn_bumperBlaster.sprites = template.GetComponentsInChildren<Sprite>();
		powerUpBtn_bumperBlaster.animLayers = template.GetComponentsInChildren<AnimLayer>();
		PowerUpButton powerUpBtn_bumperBooster = null;
		Transform trans2 = SceneHelper.Duplicate(powerUpBtn_bumperBlaster.transform);
		trans2.gameObject.name = "PowerUpBtn_BumperBooster";
		trans2.parent = template.parent;
		if (Purchase.Inst.BumperBlaster > 0)
		{
			trans2.localPosition = Vector3.zero;
		}
		trans2.localRotation = Quaternion.identity;
		trans2.localScale = Vector3.one;
		powerUpBtn_bumperBooster = trans2.GetComponent<PowerUpButton>();
		anim.Batch.Reinitialize();
		yield return null;
		anim.EnableRendering(false);
		GameObject goBumper = null;
		Transform senderRoot = null;
		if ((bool)sender)
		{
			goBumper = sender.gameObject;
			senderRoot = goBumper.transform;
		}
		bool wasVisible = true;
		int prevBumperBoosterUses = Purchase.Inst.BumperBooster;
		int prevBumperBlasterUses = Purchase.Inst.BumperBlaster;
		if ((bool)sender)
		{
			while (PauseManager.Inst.IsPaused() || goBumper == null || (!goBumper.active && Cordy.Inst == null) || !CordyInput.Inst.enabled || !(MathUtil.Abs(Cordy.Inst.Root.localPosition.y - senderRoot.position.y) < 4f) || !Cordy.Inst.IsGrounded || MetagameHelper.Inst == null || MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay)
			{
				if (prevBumperBoosterUses != Purchase.Inst.BumperBooster || prevBumperBlasterUses != Purchase.Inst.BumperBlaster)
				{
					CheckButtonState();
					break;
				}
				if (goBumper == null)
				{
					mVisible = false;
					anim.Dispose();
					yield break;
				}
				yield return null;
			}
		}
		else if (sender == null)
		{
			if (PauseUI.Inst != null)
			{
				PauseUI.Inst.ShouldShowPowerUpUI = false;
			}
			mVisible = false;
			anim.Dispose();
			yield break;
		}
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		anim.EnableRendering(true);
		int spriteOffIndexBlaster = 0;
		int spriteOffIndexBooster = 0;
		for (int i = 0; i < anim["icon_powerUpInLevel"].mSprites.Length; i++)
		{
			if (mState == PowerUpUIState.None || mState == PowerUpUIState.BoosterOnly || powerUpBtn_bumperBlaster.sprites[i].gameObject.name == "icon_bumperBooster")
			{
				powerUpBtn_bumperBlaster.sprites[i].visible = false;
				spriteOffIndexBlaster = i;
			}
			if (mState == PowerUpUIState.None || mState == PowerUpUIState.BlasterOnly || powerUpBtn_bumperBooster.sprites[i].gameObject.name == "icon_bumperBlaster")
			{
				powerUpBtn_bumperBooster.sprites[i].visible = false;
				spriteOffIndexBooster = i;
			}
		}
		powerUpBtn_bumperBlaster.numUses.DrawLocalizedText(Purchase.Inst.BumperBlaster.ToString());
		powerUpBtn_bumperBooster.numUses.DrawLocalizedText(Purchase.Inst.BumperBooster.ToString());
		yield return null;
		UIButtonInfo btn_bumperBlaster = new UIButtonInfo(powerUpBtn_bumperBlaster.animLayers[0], 1, 2, 0.2f, 0.2f, 0.2f, 0.2f);
		UIButtonInfo btn_bumperBooster = new UIButtonInfo(powerUpBtn_bumperBooster.animLayers[0], 1, 2, 0.2f, 0.2f, 0.2f, 0.2f);
		for (int j = 0; j < anim["icon_powerUpInLevel"].Sprites.Length; j++)
		{
			if (powerUpBtn_bumperBlaster.sprites[j].name == "icon_bkgBlaster")
			{
				btn_bumperBlaster.collisionSprite = powerUpBtn_bumperBlaster.sprites[j];
			}
			if (powerUpBtn_bumperBlaster.sprites[j].name == "icon_bkgBooster")
			{
				btn_bumperBooster.collisionSprite = powerUpBtn_bumperBooster.sprites[j];
			}
		}
		UIButtonInfo[] buttons = new UIButtonInfo[2] { btn_bumperBlaster, btn_bumperBooster };
		SelectableButtonInfo select_btn_bumperBlaster = btn_bumperBlaster.CreateSelectableInfo();
		SelectableButtonInfo select_btn_bumperBooster = (select_btn_bumperBlaster.right = btn_bumperBooster.CreateSelectableInfo());
		select_btn_bumperBooster.left = select_btn_bumperBlaster;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[2] { select_btn_bumperBlaster, select_btn_bumperBooster };
		btn_bumperBlaster.onPressStarted = (Delegates.Action)Delegate.Combine(btn_bumperBlaster.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_bumperBlaster.onPressPaused = (Delegates.Action)Delegate.Combine(btn_bumperBlaster.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_bumperBlaster.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_bumperBlaster.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_bumperBooster.onPressStarted = (Delegates.Action)Delegate.Combine(btn_bumperBooster.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_bumperBooster.onPressPaused = (Delegates.Action)Delegate.Combine(btn_bumperBooster.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_bumperBooster.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_bumperBooster.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		if (mState == PowerUpUIState.All)
		{
			trans.localPosition = new Vector3(trans.localPosition.x - 100f, trans.localPosition.y, trans.localPosition.z);
			trans2.localPosition = new Vector3(trans2.localPosition.x + 200f, trans2.localPosition.y, trans2.localPosition.z);
		}
		else if (mState == PowerUpUIState.BlasterOnly)
		{
			powerUpBtn_bumperBooster.numUses.EnableRendering(false);
		}
		else if (mState == PowerUpUIState.BoosterOnly)
		{
			powerUpBtn_bumperBlaster.numUses.EnableRendering(false);
		}
		yield return null;
		anim.Batch.MarkDirty();
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, (mState != PowerUpUIState.BlasterOnly && mState != PowerUpUIState.All) ? select_btn_bumperBooster : select_btn_bumperBlaster);
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, string.Empty);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim.PlayTrack(3, 1f, LoopType.Loop);
		while (!mHideRequested)
		{
			if (PauseManager.Inst.IsPaused() && mVisible)
			{
				anim.EnableRendering(false);
				break;
			}
			if ((bool)sender)
			{
				bool visible = !PauseManager.Inst.IsPaused() && (bool)goBumper && goBumper.active && Cordy.Inst != null && CordyInput.Inst.enabled && MathUtil.Abs(Cordy.Inst.Root.localPosition.y - senderRoot.position.y) < 4f && Cordy.Inst.IsGrounded && !Cordy.Inst.Boosting;
				if (wasVisible != visible)
				{
					wasVisible = visible;
					anim.EnableRendering(visible, false);
					if (mState == PowerUpUIState.All || mState == PowerUpUIState.BlasterOnly)
					{
						powerUpBtn_bumperBlaster.sprites[0].EnableRendering(visible);
					}
					if (mState == PowerUpUIState.All || mState == PowerUpUIState.BoosterOnly)
					{
						powerUpBtn_bumperBooster.sprites[0].EnableRendering(visible);
					}
				}
			}
			if (btn_bumperBlaster.clicked)
			{
				btn_bumperBlaster.clicked = false;
				if (mState == PowerUpUIState.BlasterOnly || mState == PowerUpUIState.All)
				{
					CordyStatus.Inst.shouldDoBumperBlaster = true;
					Purchase.Inst.BumperBlaster--;
					FlurryHelper.Inst.savedData.blasterUsedThisGame++;
					FlurryHelper.Inst.savedData.blasterUsedLifetime++;
					FlurryHelper.Inst.blasterUsedThisSession++;
					powerUpBtn_bumperBlaster.numUses.DrawLocalizedText(Purchase.Inst.BumperBlaster.ToString());
					FlurryHelper.Inst.flurryLogEvent("Gameplay_BlasterUsed", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.BlasterUsedThisGame(), FlurryHelper.Inst.BlasterUsedLifetime(), FlurryHelper.Inst.LastLoadedTrackerName()));
					yield return WaitTimer.Wait(0.5f);
					SceneHelper.FastGetComponentInChildren<CordyJump>(Cordy.Inst).Jump(false);
					break;
				}
			}
			if (btn_bumperBooster.clicked)
			{
				btn_bumperBooster.clicked = false;
				if (mState == PowerUpUIState.BoosterOnly || mState == PowerUpUIState.All)
				{
					CordyStatus.Inst.shouldDoBumperBooster = true;
					Purchase.Inst.BumperBooster--;
					FlurryHelper.Inst.savedData.boosterUsedThisGame++;
					FlurryHelper.Inst.savedData.boosterUsedLifetime++;
					FlurryHelper.Inst.boosterUsedThisSession++;
					powerUpBtn_bumperBooster.numUses.DrawLocalizedText(Purchase.Inst.BumperBooster.ToString());
					FlurryHelper.Inst.flurryLogEvent("Gameplay_BoosterUsed", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.BoosterUsedThisGame(), FlurryHelper.Inst.BoosterUsedLifetime(), FlurryHelper.Inst.LastLoadedTrackerName()));
					yield return WaitTimer.Wait(0.5f);
					SceneHelper.FastGetComponentInChildren<CordyJump>(Cordy.Inst).Jump(false);
					break;
				}
			}
			if (wasVisible)
			{
				if (mState == PowerUpUIState.BoosterOnly || mState == PowerUpUIState.All)
				{
					if (!powerUpBtn_bumperBooster.numUses.IsRendering)
					{
						powerUpBtn_bumperBooster.numUses.EnableRendering(true);
						powerUpBtn_bumperBooster.numUses.DrawLocalizedText(string.Empty);
					}
					powerUpBtn_bumperBooster.numUses.DrawLocalizedText(Purchase.Inst.BumperBooster.ToString());
				}
				if (mState == PowerUpUIState.BlasterOnly || mState == PowerUpUIState.All)
				{
					if (!powerUpBtn_bumperBlaster.numUses.IsRendering)
					{
						powerUpBtn_bumperBlaster.numUses.EnableRendering(true);
						powerUpBtn_bumperBlaster.numUses.DrawLocalizedText(string.Empty);
					}
					powerUpBtn_bumperBlaster.numUses.DrawLocalizedText(Purchase.Inst.BumperBlaster.ToString());
				}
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
		mVisible = false;
		anim.Dispose();
		yield return null;
	}
}
