using System;
using System.Collections;
using UnityEngine;

public class HUD : Dispatcher
{
	private const int MAX_CHARGE = 16;

	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackGearIncrease = 2;

	private const int kTrackVoltActive = 3;

	private const int kTrackLoop = 4;

	private const int kTrackTap = 5;

	private const int kTrackRelease = 6;

	private const int kTrackVanish = 7;

	private const int kTrackArrow = 8;

	private const int kHeightThemeIcon1 = 1;

	private const int kHeightThemeIcon2 = 2;

	private const int kHeightThemeIcon3 = 3;

	private const int kHeightThemeIcon4 = 4;

	private const int kHeightThemeIcon5 = 5;

	private const int kVoltLevel1 = 17;

	private const int kVoltLevel2 = 18;

	private const int kVoltLevel3 = 19;

	private const int kVoltLevel4 = 20;

	public Anim hudPrefab;

	public bool showGear = true;

	public bool showHeight = true;

	public bool showingEmergencyBubbleIndicator;

	private static HUD mInst;

	private Anim anim;

	private CordyStatus mStatus;

	private bool mVisible;

	private bool mVoltChargeAvailable = true;

	private IEnumerator mGearAnim;

	private IEnumerator mHeightAnim;

	private int mLastHeightSet = -1;

	private int mLastMaxHeightSet = -1;

	private bool mWaitingForVoltPress;

	private AnimLayer.OverlayInfo voltBrightOverlay;

	private Sprite[] mCharges = new Sprite[16];

	private float mChargeGearEased;

	private Color chargeRed = new Color(1f, 0f, 0f, 1f);

	private Color chargeBlue = new Color(1f, 1f, 1f, 1f);

	private Color chargeNone = new Color(1f, 1f, 1f, 0f);

	private bool stopCheckingForTouches;

	private bool mShowing;

	private bool mHiding;

	public static HUD Inst
	{
		get
		{
			return mInst;
		}
	}

	public bool IsVisible
	{
		get
		{
			return mVisible;
		}
	}

	public event Delegates.Action onVoltPressed;

	public event Delegates.Action onVoltReleased;

	public event Delegates.Action onVoltPaused;

	public event Delegates.Action onVoltResumed;

	public event Delegates.Action onVoltCanceled;

	public event Delegates.Action onMenuClicked;

	private IEnumerator CheckForTouches()
	{
		stopCheckingForTouches = false;
		UIButtonInfo btn_volt = new UIButtonInfo(anim["btn_voltBright"], 5, 6, 0.5f, 0.5f, 0.5f, 0.5f)
		{
			collisionSprite = anim["hud_voltPanel"].FindSprite("panel_bkg")
		};
		UIButtonInfo btn_pause = new UIButtonInfo(anim["btn_pause"], 5, 6, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo[] buttons = new UIButtonInfo[2] { btn_volt, btn_pause };
		btn_volt.onPressStarted = (Delegates.Action)Delegate.Combine(btn_volt.onPressStarted, (Delegates.Action)(() =>
		{
			if (onVoltPressed != null)
			{
				onVoltPressed();
			}
		}));
		btn_volt.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_volt.onPressConfirmed, (Delegates.Action)(() =>
		{
			if (onVoltReleased != null)
			{
				onVoltReleased();
			}
		}));
		btn_volt.onPressCanceled = (Delegates.Action)Delegate.Combine(btn_volt.onPressCanceled, (Delegates.Action)(() =>
		{
			if (onVoltCanceled != null)
			{
				onVoltCanceled();
			}
		}));
		btn_volt.onPressPaused = (Delegates.Action)Delegate.Combine(btn_volt.onPressPaused, (Delegates.Action)(() =>
		{
			if (onVoltPaused != null)
			{
				onVoltPaused();
			}
		}));
		btn_volt.onPressResumed = (Delegates.Action)Delegate.Combine(btn_volt.onPressResumed, (Delegates.Action)(() =>
		{
			if (onVoltResumed != null)
			{
				onVoltResumed();
			}
		}));
		btn_pause.onPressStarted = (Delegates.Action)Delegate.Combine(btn_pause.onPressStarted, (Delegates.Action)(() =>
		{
			StallGame(true);
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_pause.onPressCanceled = (Delegates.Action)Delegate.Combine(btn_pause.onPressCanceled, (Delegates.Action)(() =>
		{
			StallGame(false);
		}));
		btn_pause.onPressPaused = (Delegates.Action)Delegate.Combine(btn_pause.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_pause.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_pause.onPressConfirmed, (Delegates.Action)(() =>
		{
			StallGame(false);
			if (onMenuClicked != null)
			{
				onMenuClicked();
			}
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, string.Empty);
		int touchCountPrevFrame = 0;
		while (!stopCheckingForTouches)
		{
			if (ButtonMgr.Inst.pauseButton.IsJustPressed)
			{
				btn_pause.clicked = true;
			}
			if (ButtonMgr.Inst.voltButton.IsJustPressed)
			{
				btn_volt.clicked = true;
			}
			if (btn_volt.clicked)
			{
				mWaitingForVoltPress = false;
				btn_volt.clicked = false;
			}
			if (btn_pause.clicked)
			{
				btn_pause.clicked = false;
				OnClickedPause();
			}
			int touchCountThisFrame = PortTouch.touchCount;
			btn_pause.allowed = Options.Inst.controlScheme != ControlScheme.VirtualGamePad || touchCountPrevFrame == 0 || touchCountThisFrame == 0;
			touchCountPrevFrame = touchCountThisFrame;
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
	}

	private void StallGame(bool yes)
	{
		if (!PauseManager.Inst.IsPaused())
		{
			Time.timeScale = ((!yes) ? PauseManager.Inst.UnpausedTimeScale : 0.001f);
		}
	}

	private void OnClickedPause()
	{
		PauseUI pauseUI = SceneHelper.Find<PauseUI>();
		if ((bool)pauseUI)
		{
			pauseUI.Show();
		}
	}

	public IEnumerator DoShowHUD()
	{
		while (mHiding)
		{
			yield return null;
		}
		if (!mVisible && !(anim == null))
		{
			mVisible = true;
			mShowing = true;
			anim.PlayTrack(0, 1f, LoopType.Clamp);
			yield return null;
			anim.EnableRendering(true);
			_ShowGear(showGear);
			_ShowHeight(showHeight, true);
			_ShowEmergencyBooster(false);
			if (!mWaitingForVoltPress)
			{
				anim["icon_arrowVolt"].EnableRendering(false);
			}
			StartCoroutine(CheckForTouches());
			while (!anim.AtEnd)
			{
				yield return null;
			}
			anim.speed = 0f;
			mShowing = false;
		}
	}

	public CoroutineHandle Show()
	{
		return UpdateMgr.Inst.StartSequence(null, DoShowHUD(), SequenceType.RealTime, true);
	}

	public CoroutineHandle Hide()
	{
		return UpdateMgr.Inst.StartSequence(null, DoHideHUD(), SequenceType.RealTime, true);
	}

	public void ImmediateHideHUD()
	{
		mVisible = false;
		anim.PlayTrack(0, -1f, LoopType.Clamp);
		anim.EnableRendering(false);
		stopCheckingForTouches = true;
	}

	public IEnumerator DoHideHUD()
	{
		while (mShowing)
		{
			yield return null;
		}
		if (mVisible)
		{
			mHiding = true;
			stopCheckingForTouches = true;
			while (mGearAnim != null)
			{
				yield return null;
			}
			while (mHeightAnim != null)
			{
				yield return null;
			}
			mVisible = false;
			anim.PlayTrack(0, -1f, LoopType.Clamp);
			yield return null;
			while (!anim.AtStart)
			{
				yield return null;
			}
			anim.EnableRendering(false);
			mHiding = false;
		}
	}

	private void Update()
	{
		if (!mVisible)
		{
			return;
		}
		if (mGearAnim != null && !mGearAnim.MoveNext())
		{
			mGearAnim = null;
		}
		if (mHeightAnim != null && !mHeightAnim.MoveNext())
		{
			mHeightAnim = null;
		}
		if (Cordy.Inst != null)
		{
		}
		if (Volt.Inst != null)
		{
			bool canChargeNow = Volt.Inst.CanChargeNow;
			if (mVoltChargeAvailable != canChargeNow)
			{
				mVoltChargeAvailable = Volt.Inst.CanChargeNow;
				anim["btn_voltBright"].EnableRendering(mVoltChargeAvailable);
				anim["btn_voltBright"].RemoveOverlay(voltBrightOverlay);
				if (mVoltChargeAvailable)
				{
					voltBrightOverlay = anim["btn_voltBright"].OverlayPlay(3, true);
				}
				if (canChargeNow)
				{
					Jukebox.Inst.PlaySFX("SFX_CS_VoltBell");
				}
			}
			SetVoltLevel();
		}
		if ((bool)Volt.Inst && !Volt.Inst.Emergency)
		{
			bool coolingDown = Volt.Inst.CoolingDown;
			float num = 0f;
			num = ((!coolingDown) ? Volt.Inst.CurrentChargedGearRatio() : Volt.Inst.CurrentCoolDownRatio());
			if (num == 0f && mChargeGearEased > 0f)
			{
				mChargeGearEased = 0f;
			}
			else
			{
				mChargeGearEased = Ease.Towards(mChargeGearEased, num, 0.98f);
			}
			int num2 = 4;
			switch (Purchase.Inst.VoltPowerUp)
			{
			case Purchase.Level.lvl1:
				num2 = 8;
				break;
			case Purchase.Level.lvl2:
				num2 = 12;
				break;
			case Purchase.Level.lvl3:
				num2 = 16;
				break;
			}
			float num3 = 1f / (float)num2;
			float num4 = 1E-05f;
			float num5 = Mathf.Floor(mChargeGearEased / num3) * num3;
			for (int i = 0; i < num2; i++)
			{
				if (num4 <= num5)
				{
					if (coolingDown)
					{
						if (!MathUtil.Equals(mCharges[i].modColor, chargeRed))
						{
							mCharges[i].modColor = chargeRed;
							mCharges[i].dirty = true;
						}
					}
					else if (!MathUtil.Equals(mCharges[i].modColor, chargeBlue))
					{
						mCharges[i].modColor = chargeBlue;
						mCharges[i].dirty = true;
					}
				}
				else if (num4 > num5 + num3)
				{
					if (!MathUtil.Equals(mCharges[i].modColor, chargeNone))
					{
						mCharges[i].modColor = chargeNone;
						mCharges[i].dirty = true;
					}
				}
				else
				{
					float a = (mChargeGearEased - num5) / num3;
					Color color = ((!coolingDown) ? new Color(1f, 1f, 1f, a) : new Color(1f, 0f, 0f, a));
					if (!MathUtil.Equals(mCharges[i].modColor, color))
					{
						mCharges[i].modColor = color;
						mCharges[i].dirty = true;
					}
				}
				num4 += num3;
			}
			return;
		}
		for (int j = 0; j < 16; j++)
		{
			if (!MathUtil.Equals(mCharges[j].modColor, chargeNone))
			{
				mCharges[j].modColor = chargeNone;
				mCharges[j].dirty = true;
			}
		}
	}

	private static bool PlayLayer(AnimLayer layer, int track, bool forward)
	{
		if (forward)
		{
			float num = layer.timeOverride.Value + RealTime.DeltaTime;
			layer.timeOverride = num;
			if (num >= layer.tracks[track].length)
			{
				layer.timeOverride = layer.tracks[track].length;
				return false;
			}
		}
		else
		{
			float num2 = layer.timeOverride.Value - RealTime.DeltaTime;
			layer.timeOverride = num2;
			if (num2 <= 0f)
			{
				layer.timeOverride = 0f;
				return false;
			}
		}
		return true;
	}

	private static IEnumerator PlayLayerOnce(AnimLayer layer, int track, bool forward)
	{
		if (forward)
		{
			layer.timeOverride = 0f;
		}
		else
		{
			layer.timeOverride = layer.tracks[track].length;
		}
		layer.trackOverride = track;
		yield return null;
		while (PlayLayer(layer, track, true))
		{
			yield return null;
		}
		layer.timeOverride.HasValue = false;
		layer.trackOverride.HasValue = false;
	}

	private static bool SetLayerAtTime(AnimLayer layer, int track, float time)
	{
		if (time < 0f || time > 1f)
		{
			return false;
		}
		layer.timeOverride = time * layer.tracks[track].length;
		layer.trackOverride = track;
		return true;
	}

	public void SetVoltText()
	{
		anim["hud_voltNumber"].KeyTextField.DrawLocalizedText(mStatus.voltTokenCount.ToString());
	}

	private void SetEmergencyBoosterText(int numUses)
	{
		anim["hud_boosterNumber"].KeyTextField.DrawLocalizedText(numUses.ToString());
	}

	private void SetGearText(int count)
	{
		anim["txt_gearNum"].KeyTextField.DrawLocalizedText(count.ToString());
	}

	private void OnEarnedGears(int count, bool doNotCountForAchievement)
	{
		SetGearText(mStatus.displaySessionGearCount);
		if (mVisible && mGearAnim == null)
		{
			mGearAnim = PlayLayerOnce(anim["icon_gear"], 2, true);
		}
	}

	private void SetHeightText(int height)
	{
		if (mLastHeightSet != height)
		{
			mLastHeightSet = height;
			anim["txt_heightNum"].KeyTextField.DrawLocalizedText(height.ToString());
			if (height <= 0)
			{
				mLastMaxHeightSet = 0;
			}
		}
	}

	private void SetHeightThemeIcon(int maxHeight, bool forceSetThemeIcons = false)
	{
		if (mLastMaxHeightSet == maxHeight && !forceSetThemeIcons)
		{
			return;
		}
		int num = (int)((float)maxHeight * 0.001f);
		if ((num > (int)((float)mLastMaxHeightSet * 0.001f) || forceSetThemeIcons) && num < 5)
		{
			anim["hud_height"].mSprites[2].EnableRendering(false);
			anim["hud_height"].mSprites[3].EnableRendering(false);
			anim["hud_height"].mSprites[4].EnableRendering(false);
			anim["hud_height"].mSprites[5].EnableRendering(false);
			switch (num)
			{
			case 4:
				anim["hud_height"].mSprites[5].EnableRendering(true);
				goto case 3;
			case 3:
				anim["hud_height"].mSprites[4].EnableRendering(true);
				goto case 2;
			case 2:
				anim["hud_height"].mSprites[3].EnableRendering(true);
				goto case 1;
			case 1:
				anim["hud_height"].mSprites[2].EnableRendering(true);
				break;
			}
		}
		if (maxHeight > mLastMaxHeightSet)
		{
			mLastMaxHeightSet = maxHeight;
		}
	}

	private void OnHeightChange(float height)
	{
		int heightText = (int)height;
		SetHeightText(heightText);
	}

	private void SetVoltLevel()
	{
		anim["hud_voltPanel"].mSprites[20].EnableRendering(Purchase.Inst.VoltPowerUp >= Purchase.Level.lvl3);
		anim["hud_voltPanel"].mSprites[19].EnableRendering(Purchase.Inst.VoltPowerUp >= Purchase.Level.lvl2);
		anim["hud_voltPanel"].mSprites[18].EnableRendering(Purchase.Inst.VoltPowerUp >= Purchase.Level.lvl1);
		anim["hud_voltPanel"].mSprites[17].EnableRendering(Purchase.Inst.VoltPowerUp >= Purchase.Level.None);
	}

	private void OnEarnTapChanceGameToken(int amount)
	{
	}

	private void OnEarnVoltToken(int amount)
	{
		SetVoltText();
	}

	private void _ShowGear(bool show)
	{
		anim["icon_gear"].EnableRendering(show);
		anim["txt_gearNum"].EnableRendering(show);
		anim["btn_voltBright"].EnableRendering(mVoltChargeAvailable);
		SetGearText(mStatus.displaySessionGearCount);
	}

	private void _ShowHeight(bool show, bool infinityMode)
	{
		anim["icon_ruler"].EnableRendering(show);
		anim["hud_panelCircleRuler"].EnableRendering(show);
		anim["txt_heightNum"].EnableRendering(show);
		anim["hud_panelLeft"].EnableRendering(show);
		anim["btn_pause"].EnableRendering(show);
	}

	private void _ShowEmergencyBooster(bool show)
	{
		anim["btn_booster"].EnableRendering(show);
		anim["hud_boosterNumber"].EnableRendering(show);
	}

	private IEnumerator Start()
	{
		mInst = this;
		anim = UnityEngine.Object.Instantiate(hudPrefab) as Anim;
		anim.speed = 0f;
		anim.EnableRendering(false);
		AnimLayer layer = anim["hud_voltPanel"];
		for (int i = 0; i < 16; i++)
		{
			mCharges[i] = layer.FindSprite("charge" + (i + 1));
			if (mCharges[i] == null)
			{
				Debug.LogError("Rename charge " + i + "sprite!!! it must be typo....");
			}
			else
			{
				mCharges[i].modColor = new Color(1f, 1f, 1f, 0f);
			}
		}
		anim.gameObject.layer = 14;
		TextField[] fields = anim.GetComponentsInChildren<TextField>();
		for (int j = 0; j < fields.Length; j++)
		{
			fields[j].gameObject.layer = 14;
		}
		Cordy cordy = Cordy.Inst;
		while (!cordy)
		{
			yield return null;
			cordy = Cordy.Inst;
		}
		while (!Purchase.Inst.IsReady())
		{
			yield return null;
		}
		SetGearText(CordyStatus.Inst.displaySessionGearCount);
		mStatus = cordy.GetComponent<CordyStatus>();
		while (!mStatus)
		{
			yield return null;
			mStatus = cordy.GetComponent<CordyStatus>();
		}
		Purchase.Inst.onEarnedGears += OnEarnedGears;
		Purchase.Inst.onEarnSessionGear += OnEarnedGears;
		mStatus.onHeightChange += OnHeightChange;
		mStatus.onEarnTapChanceToken += OnEarnTapChanceGameToken;
		mStatus.onEarnVoltToken += OnEarnVoltToken;
		yield return null;
		SetGearText(CordyStatus.Inst.displaySessionGearCount);
		SetHeightText((int)mStatus.cordyHeight);
		SetVoltText();
		SetVoltLevel();
	}

	public Vector2 GetVoltButtonViewportPos()
	{
		return anim["hud_voltPanel"].FindSprite("panel_bkg").GetNormalizedCenterPos();
	}

	public Vector2 GetGearIconViewportPos()
	{
		return anim["icon_gear"].KeySprite.GetNormalizedCenterPos();
	}

	public IEnumerator ShowEmergencyBubble()
	{
		showingEmergencyBubbleIndicator = true;
		SetEmergencyBoosterText(Purchase.Inst.EmergencyBoosters + 1);
		_ShowEmergencyBooster(showingEmergencyBubbleIndicator);
		AnimLayer layer = anim["btn_booster"];
		AnimLayer layer2 = anim["hud_boosterNumber"];
		AnimLayer.OverlayInfo overlay = layer.OverlayPlay(4);
		AnimLayer.OverlayInfo overlay2 = layer2.OverlayPlay(4);
		while (showingEmergencyBubbleIndicator && CordyInput.Inst.enabled && Volt.Inst.bubble)
		{
			yield return null;
		}
		SetEmergencyBoosterText(Purchase.Inst.EmergencyBoosters);
		yield return WaitTimer.Wait(1f);
		AnimLayer.OverlayInfo layerInfo = layer.OverlayPlayReverse(0);
		layer2.OverlayPlayReverse(0);
		while (!layerInfo.done)
		{
			yield return null;
		}
		layer2.RemoveOverlay(overlay2);
		layer.RemoveOverlay(overlay);
		showingEmergencyBubbleIndicator = false;
		_ShowEmergencyBooster(showingEmergencyBubbleIndicator);
	}

	private IEnumerator DoVoltFlash()
	{
		yield break;
	}

	public IEnumerator DoArrowFlash(float initialWaitTime, bool tutorial = false)
	{
		AnimLayer layer = anim["icon_arrowVolt"];
		mWaitingForVoltPress = true;
		float start = Time.realtimeSinceStartup;
		float time = 0f;
		while (time < initialWaitTime)
		{
			yield return null;
			time = Time.realtimeSinceStartup - start;
			if (Volt.Inst.boosting)
			{
				yield break;
			}
		}
		while (!Volt.Inst.CanChargeNow && CordyInput.Inst.enabled && !(Cordy.Inst.CurrentController is CordyDie))
		{
			yield return null;
		}
		UpdateMgr.Inst.StartSequence(base.gameObject, DoVoltFlash(), SequenceType.RealTime);
		if (tutorial)
		{
			while (mWaitingForVoltPress && CordyInput.Inst.enabled && !(Cordy.Inst.CurrentController is CordyDie) && !Volt.Inst.boosting)
			{
				layer.Unhide();
				layer.trackOverride = 8;
				layer.OverridePlay();
				while (!layer.AtEnd)
				{
					yield return null;
				}
			}
		}
		else
		{
			while (mWaitingForVoltPress && CordyInput.Inst.enabled && !(Cordy.Inst.CurrentController is CordyDie) && !Volt.Inst.bubble && Cordy.Inst.IsDying)
			{
				layer.Unhide();
				layer.trackOverride = 8;
				layer.OverridePlay();
				while (!layer.AtEnd)
				{
					yield return null;
				}
			}
		}
		layer.DeactivateOverrides();
		layer.EnableRendering(false);
		yield return null;
	}

	public void ArrowFlash(float initialWaitTime = 4f, bool tutorial = false)
	{
		UpdateMgr.Inst.StartSequence(base.gameObject, DoArrowFlash(initialWaitTime, tutorial), SequenceType.RealTime);
	}
}
