using System;
using System.Collections;
using UnityEngine;

public class HUD : Dispatcher
{
	private const int MAX_CHARGE = 16;

	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackTap = 2;

	private const int kTrackRelease = 3;

	private const int kTrackVanish = 4;

	public Anim hudPrefab;

	public bool showGear = true;

	public int maxZaps = 6;

	public int goalSeconds = 300;

	private static HUD mInst;

	private Anim anim;

	[NonSerialized]
	private bool mVisible;

	private IEnumerator mGearAnim;

	private IEnumerator mZapAnim;

	private int mCurrentTime;

	private int mPrevGearCount;

	private int mDisplayedGearCount = -1;

	private int mTargetGearCount;

	private int mDisplayedMaxZaps;

	private bool alternator;

	private bool controlsVisible;

	private bool stopCheckingForTouches;

	[NonSerialized]
	private bool mShowing;

	private bool mHiding;

	private bool mHidingOrAboutToHide;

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

	private bool infiniteMode
	{
		get
		{
			return true;
		}
	}

	public event Delegates.Action onMenuClicked;

	public event Delegates.Action onStoreClicked;

	private IEnumerator CheckForTouches()
	{
		stopCheckingForTouches = false;
		UIButtonInfo btn_pause = new UIButtonInfo(anim["btn_pause"], 2, 3, 0.5f, 0.5f, 0.2f, 0.2f);
		UIButtonInfo btn_store = new UIButtonInfo(anim["btn_store"], 2, 3, 0.25f, 0.25f, 0.2f, 0.2f);
		UIButtonInfo[] buttons = new UIButtonInfo[2] { btn_pause, btn_store };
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
			if (!mHidingOrAboutToHide)
			{
				if (onMenuClicked != null)
				{
					onMenuClicked();
				}
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
			}
		}));
		btn_store.onPressStarted = (Delegates.Action)Delegate.Combine(btn_store.onPressStarted, (Delegates.Action)(() =>
		{
			StallGame(true);
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_store.onPressCanceled = (Delegates.Action)Delegate.Combine(btn_store.onPressCanceled, (Delegates.Action)(() =>
		{
			StallGame(false);
		}));
		btn_store.onPressPaused = (Delegates.Action)Delegate.Combine(btn_store.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_store.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_store.onPressConfirmed, (Delegates.Action)(() =>
		{
			StallGame(false);
			if (!mHidingOrAboutToHide)
			{
				if (onStoreClicked != null)
				{
					onStoreClicked();
				}
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
			}
		}));
		if (DeviceInfo.IsTV)
		{
			btn_pause.layer.EnableRendering(false);
			btn_store.layer.EnableRendering(false);
		}
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, string.Empty);
		int touchCountPrevFrame = 0;
		while (!stopCheckingForTouches)
		{
			yield return null;
			if (ButtonMgr.Inst.pauseButton.IsJustPressed)
			{
				btn_pause.clicked = true;
			}
			if (btn_pause.clicked)
			{
				btn_pause.clicked = false;
				if (mHidingOrAboutToHide)
				{
					continue;
				}
				OnClickedPause();
			}
			if (btn_store.clicked)
			{
				btn_store.clicked = false;
				if (mHidingOrAboutToHide)
				{
					continue;
				}
				FlurryHelper.Inst.flurryLogEvent("Store_InGame_Select", FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.PurchasesPurchased());
				anim.EnableRendering(false, false);
				InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
				yield return StoreUI2.Inst.Show();
				InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, string.Empty);
				anim.EnableRendering(true, false);
			}
			int touchCountThisFrame = PortTouch.touchCount;
			btn_pause.allowed = touchCountPrevFrame == 0 || touchCountThisFrame == 0;
			touchCountPrevFrame = touchCountThisFrame;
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
		ButtonMgr inst = ButtonMgr.Inst;
		if (inst.leftButton.IsPressed || inst.rightButton.IsPressed || inst.jumpButton.IsPressed || inst.actionButton.IsPressed)
		{
			return;
		}
		if ((bool)MetagameHelper.Inst)
		{
			LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
			if ((currentLevelData != null && !currentLevelData.isRegularLevel) || !CordyInput.Inst || !CordyInput.Inst.enabled)
			{
				return;
			}
		}
		PauseUI inst2 = PauseUI.Inst;
		if ((bool)inst2)
		{
			inst2.Show();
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
			_ShowTime(goalSeconds > 0);
			_ShowZaps(maxZaps > 0);
			UpdateMgr.Inst.StartSequence(null, CheckForTouches());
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
		mHidingOrAboutToHide = true;
		while (mShowing)
		{
			yield return null;
		}
		if (!mVisible)
		{
			mHidingOrAboutToHide = false;
			yield break;
		}
		mHiding = true;
		stopCheckingForTouches = true;
		while (mGearAnim != null)
		{
			yield return null;
		}
		while (mZapAnim != null)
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
		mHidingOrAboutToHide = false;
	}

	private void Update()
	{
		if (!mVisible)
		{
			return;
		}
		int num = (int)GameStatus.Inst.levelTime;
		if (mCurrentTime != num)
		{
			mCurrentTime = num;
			SetTimeText(goalSeconds - num);
		}
		if (mDisplayedMaxZaps != maxZaps)
		{
			SetZapText(GameStatus.Inst.zapCount, maxZaps);
		}
		if (mGearAnim != null && !mGearAnim.MoveNext())
		{
			mGearAnim = null;
		}
		if (mZapAnim != null && !mZapAnim.MoveNext())
		{
			mZapAnim = null;
		}
		if (alternator)
		{
			int num2 = mTargetGearCount - mDisplayedGearCount;
			if (num2 != 0)
			{
				int num3 = ((num2 > 0) ? 1 : (-1));
				if (num2 > 200 || num2 < -200)
				{
					num3 *= 2;
				}
				if (num2 > 500 || num2 < -500)
				{
					num3 *= 5;
				}
				SetGearTextDirect((mDisplayedGearCount <= 0) ? mTargetGearCount : (mDisplayedGearCount + num3));
				alternator = false;
			}
		}
		else
		{
			alternator = true;
		}
		bool flag = Options.Inst.controlsVisible;
		if (controlsVisible != flag)
		{
			controlsVisible = flag;
			Sprite[] sprites = anim["btn_store"].Sprites;
			foreach (Sprite sprite in sprites)
			{
				sprite.modColor = ((!controlsVisible) ? new Color32(0, 0, 0, 0) : new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				sprite.dirty = true;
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
		while (PlayLayer(layer, track, forward))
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

	private void SetGearText(int count)
	{
		mTargetGearCount = count;
	}

	private void SetGearTextDirect(int count)
	{
		mDisplayedGearCount = count;
		if (anim["txt_gearNum"] != null)
		{
			anim["txt_gearNum"].KeyTextField.DrawLocalizedText(count.ToString());
		}
	}

	private void SetTimeText(int time)
	{
		anim["txt_timeNum"].EnableRendering(time >= 0);
		AnimLayer animLayer = anim["hud_panelTime"];
		if (animLayer.IsRenderingenabled() != time >= 0)
		{
			animLayer.EnableRendering(time >= 0);
			anim["icon_time"].EnableRendering(time >= 0);
			if (time < 0)
			{
				animLayer.KeySprite.dirty = true;
				Sprite[] sprites = anim["icon_time"].Sprites;
				foreach (Sprite sprite in sprites)
				{
					sprite.dirty = true;
				}
			}
		}
		if (time >= 0)
		{
			anim["txt_timeNum"].KeyTextField.DrawLocalizedText(UIHelper.FormatTime(time));
		}
	}

	private void SetZapText(int cur, int max)
	{
		anim["txt_zapNum"].KeyTextField.DrawLocalizedText(string.Format("{0}/{1}", cur, max));
		mDisplayedMaxZaps = max;
	}

	private void OnEarnedGears(int count, bool doNotCountForAchievement)
	{
		if ((bool)GameStatus.Inst)
		{
			count = GameStatus.Inst.gearCount;
		}
		SetGearText(count);
		if (mVisible && mGearAnim == null && count != mPrevGearCount)
		{
			mGearAnim = PlayLayerOnce(anim["icon_gear"], 1, count > mPrevGearCount);
		}
		mPrevGearCount = count;
	}

	private void OnCharge(int count)
	{
		SetZapText(GameStatus.Inst.zapCount, maxZaps);
		if (mVisible && mZapAnim == null)
		{
			mZapAnim = PlayLayerOnce(anim["icon_zap"], 1, true);
		}
	}

	private void _ShowGear(bool show)
	{
		anim["txt_gearNum"].EnableRendering(show);
		anim["hud_panelGear"].EnableRendering(show);
		anim["icon_gear"].EnableRendering(show);
		if (show && (bool)GameStatus.Inst)
		{
			SetGearText(GameStatus.Inst.gearCount);
		}
	}

	private void _ShowTime(bool show)
	{
		anim["txt_timeNum"].EnableRendering(show);
		anim["hud_panelTime"].EnableRendering(show);
		anim["icon_time"].EnableRendering(show);
		if (show && (bool)GameStatus.Inst)
		{
			SetTimeText(goalSeconds - (int)GameStatus.Inst.levelTime);
		}
	}

	private void _ShowZaps(bool show)
	{
		anim["txt_zapNum"].EnableRendering(show);
		anim["hud_panelZap"].EnableRendering(show);
		anim["icon_zap"].EnableRendering(show);
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		mInst = this;
		anim = SceneHelper.DuplicateOrReuseOnReload(hudPrefab, false);
		anim.speed = 0f;
		anim.EnableRendering(false);
		anim.gameObject.layer = 14;
		TextField[] fields = anim.GetComponentsInChildren<TextField>();
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].gameObject.layer = 14;
		}
		Cordy cordy = Cordy.Inst;
		while (!cordy)
		{
			yield return null;
			cordy = Cordy.Inst;
		}
		SetGearText(GameStatus.Inst.gearCount);
		SetTimeText(goalSeconds - (int)GameStatus.Inst.levelTime);
		SetZapText(GameStatus.Inst.zapCount, maxZaps);
		GameStatus.Inst.onGotZap += OnCharge;
		Purchase.Inst.onEarnedGears += OnEarnedGears;
		Purchase.Inst.onEarnSessionGear += OnEarnedGears;
		yield return null;
		SetGearText(GameStatus.Inst.gearCount);
		SetTimeText(goalSeconds - (int)GameStatus.Inst.levelTime);
	}

	private void OnDestroy()
	{
		if (mInst == this)
		{
			mInst = null;
		}
	}

	public Vector2 GetGearIconViewportPos()
	{
		return anim["icon_gear"].KeySprite.GetNormalizedCenterPos();
	}
}
