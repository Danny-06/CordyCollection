using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlUI : ReloadableMonoBehaviour
{
	public enum ButtonName
	{
		NullButton = 0,
		WalkL = 1,
		WalkR = 2,
		JumpJ = 3,
		ActionA = 4,
		HighlightL = 5,
		HighlightR = 6,
		HighlightA = 7,
		HighlightJ = 8,
		Screen = 9
	}

	public enum State
	{
		Disabled = 0,
		Standard = 1,
		StandardNoAction = 2,
		StandardNoMovement = 3,
		StandardJumpOnly = 4,
		RaceStart = 5
	}

	public enum PressAnimationState
	{
		Released = 0,
		Pressing = 1,
		Pressed = 2,
		Releasing = 3
	}

	private class PlayParam
	{
		public ButtonName mName;

		public bool mShow;

		public bool mBlend;

		public int mOrder;

		public float mDelay;

		public PlayParam(ButtonName name, bool show, bool blend, int order)
		{
			mName = name;
			mShow = show;
			mBlend = blend;
			mOrder = order;
			mDelay = 0f;
		}

		public PlayParam(ButtonName name, bool show, bool blend, int order, float delay)
			: this(name, show, blend, order)
		{
			mDelay = delay;
		}
	}

	private struct Button
	{
		public ButtonName mName;

		public AnimLayer mLayer;

		public Sprite mSprite;

		public GameButton mGameButton;

		public PressAnimationState mPressAnimationState;

		public bool mInputPressable;

		public bool mPressed;

		public TouchRef mTouch;

		public bool mHackForNexusOne;

		public bool mWasVisible;

		public bool mDisallowPressOnAppearance;
	}

	private enum JumpSprite
	{
		Unknown = 0,
		Jump = 1,
		Volt = 2
	}

	private enum ActionSprite
	{
		Unknown = 0,
		Cord = 1,
		Throw = 2,
		Smash = 3,
		Boost = 4,
		Spend = 5,
		GetHint = 6
	}

	private class HighlightStatus
	{
		private bool active;

		private bool doneAnimating = true;

		public ButtonName button;

		public ButtonName gameButton;

		public bool Active
		{
			get
			{
				return active;
			}
			set
			{
				doneAnimating &= active == value;
				active = value;
			}
		}

		public bool DoneAnimating
		{
			get
			{
				return doneAnimating;
			}
			set
			{
				doneAnimating = value;
			}
		}

		public HighlightStatus(ButtonName buttonName, ButtonName gameButtonName)
		{
			button = buttonName;
			gameButton = gameButtonName;
		}
	}

	public const float extraTouchRangeFactor = 0.5f;

	private const bool SHOW = true;

	private const bool HIDE = false;

	public Anim prefab;

	public Color32 baseModColor;

	public Color32 touchModColor;

	public bool canBuyLevel;

	public bool forceHideControlUI;

	public bool semiHideControlUI;

	public bool DBG_IsSlideOpen;

	private static bool DBG_savedIsSlideOpen;

	private static ControlUI sInst = null;

	private Anim mArrows;

	private Cordy mCordy;

	private CordyInput mCordyInput;

	private CordyJump mJump;

	private bool controlsVisible = true;

	private static int cTypeCount = Enum.GetValues(typeof(ButtonName)).Length;

	private Button[] mButtons = new Button[cTypeCount];

	private List<TouchRef> mCanceledTouch = new List<TouchRef>();

	public State mState;

	private bool mBadMultiTouch;

	private static bool UpdatePhysicalPhoneStatus_isFirstTime = true;

	private static bool wasSlideOpen;

	private JumpSprite jumpSprite;

	private ActionSprite actionSprite;

	public static ControlUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public AnimLayer GetButtonLayer(ButtonName buttonName)
	{
		return mButtons[(int)buttonName].mLayer;
	}

	private bool IsSlideOpen()
	{
		return DeviceInfo.IsSlideOpen;
	}

	private void UpdatePhysicalPhoneStatus_InitIfFirstTime()
	{
		if (UpdatePhysicalPhoneStatus_isFirstTime)
		{
			UpdatePhysicalPhoneStatus_isFirstTime = false;
			wasSlideOpen = IsSlideOpen();
		}
	}

	private IEnumerator UpdatePhysicalPhoneStatus()
	{
		UpdatePhysicalPhoneStatus_InitIfFirstTime();
		while (true)
		{
			bool isSlideOpen = IsSlideOpen();
			if (wasSlideOpen != isSlideOpen)
			{
				Options.Inst.controlsVisible = !isSlideOpen;
			}
			wasSlideOpen = isSlideOpen;
			yield return WaitTimer.Wait(0.6f);
		}
	}

	private void ReleaseButton(ref Button btn)
	{
		if (btn.mPressed)
		{
			GameButton mGameButton = btn.mGameButton;
			if (mGameButton != null)
			{
				mGameButton.SimulateRelease();
			}
			if ((bool)btn.mSprite && controlsVisible)
			{
				btn.mSprite.modColor = baseModColor;
				btn.mSprite.dirty = true;
			}
			btn.mTouch.onRelease -= OnTouchEnd;
			btn.mTouch.userData = ButtonName.NullButton;
			btn.mTouch = null;
			btn.mPressed = false;
		}
	}

	private bool ForcePressButton(ref Button btn, TouchRef touch, bool hackForNexusOne)
	{
		if (touch.userData != null && (int)touch.userData != 0)
		{
			ReleaseButton(ref mButtons[(int)touch.userData]);
		}
		GameButton mGameButton = btn.mGameButton;
		if (mGameButton != null)
		{
			mGameButton.SimulatePress();
		}
		if ((bool)btn.mSprite && controlsVisible)
		{
			btn.mSprite.modColor = touchModColor;
			btn.mSprite.dirty = true;
		}
		btn.mPressed = true;
		btn.mHackForNexusOne = hackForNexusOne;
		btn.mTouch = touch;
		touch.userData = btn.mName;
		touch.onRelease -= OnTouchEnd;
		touch.onRelease += OnTouchEnd;
		touch.onMove -= OnTouchMove;
		touch.onMove += OnTouchMove;
		return true;
	}

	private bool PressButton(ref Button btn, Vector2 screenPos, TouchRef touch, bool hackForNexusOne)
	{
		if (btn.mPressed)
		{
			return false;
		}
		if (!btn.mInputPressable)
		{
			return false;
		}
		if (!btn.mSprite.Clicked(screenPos, hackForNexusOne))
		{
			return false;
		}
		return ForcePressButton(ref btn, touch, hackForNexusOne);
	}

	private bool PreservePress(TouchRef touch)
	{
		Vector2 normalizedScreenPoint = new Vector2(touch.position.x / (float)PortScreen.width, touch.position.y / (float)PortScreen.height);
		for (int i = 1; i < cTypeCount; i++)
		{
			if (mButtons[i].mInputPressable && !mButtons[i].mPressed && mButtons[i].mSprite.Clicked(normalizedScreenPoint, mButtons[i].mHackForNexusOne))
			{
				if (!mButtons[i].mWasVisible && mButtons[i].mDisallowPressOnAppearance)
				{
					return false;
				}
				if (ForcePressButton(ref mButtons[i], touch, mButtons[i].mHackForNexusOne))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool OnTouchBegin1(TouchRef touch)
	{
		Vector2 screenPos = new Vector2(touch.position.x / (float)PortScreen.width, touch.position.y / (float)PortScreen.height);
		for (int i = 1; i < cTypeCount; i++)
		{
			if (PressButton(ref mButtons[i], screenPos, touch, false))
			{
				return false;
			}
		}
		if (mBadMultiTouch)
		{
			for (int j = 1; j < cTypeCount; j++)
			{
				if (PressButton(ref mButtons[j], screenPos, touch, true))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool OnTouchBegin2(TouchRef touch)
	{
		Vector2 clickInNormalizedScreenSpace = new Vector2(touch.position.x / (float)PortScreen.width, touch.position.y / (float)PortScreen.height);
		int nearbyButtonIndex = GetNearbyButtonIndex(clickInNormalizedScreenSpace, touch, 0.5f);
		if (nearbyButtonIndex != 0 && !mButtons[nearbyButtonIndex].mPressed)
		{
			ForcePressButton(ref mButtons[nearbyButtonIndex], touch, false);
			return false;
		}
		mCanceledTouch.Add(touch);
		if (!mButtons[9].mPressed)
		{
			ForcePressButton(ref mButtons[9], touch, false);
		}
		touch.onMove += OnTouchMove;
		return false;
	}

	private bool OnDisabledTouchBegin(TouchRef touch)
	{
		mCanceledTouch.Add(touch);
		if (!mButtons[9].mPressed)
		{
			ForcePressButton(ref mButtons[9], touch, false);
		}
		return false;
	}

	private int GetNearbyButtonIndex(Vector2 clickInNormalizedScreenSpace, TouchRef touch, float rangeFactor)
	{
		int result = 0;
		float num = 0f;
		for (int i = 1; i < cTypeCount; i++)
		{
			if (mButtons[i].mInputPressable)
			{
				float num2 = mButtons[i].mSprite.Clickedness(clickInNormalizedScreenSpace, rangeFactor, rangeFactor);
				if (num2 > num)
				{
					num = num2;
					result = i;
				}
			}
		}
		return result;
	}

	private void OnTouchEnd(TouchRef touch)
	{
		for (int i = 1; i < cTypeCount; i++)
		{
			if ((int)touch.userData == (int)mButtons[i].mName)
			{
				ReleaseButton(ref mButtons[i]);
			}
		}
		touch.userData = ButtonName.NullButton;
	}

	private void OnTouchMove(TouchRef touch)
	{
		Vector2 clickInNormalizedScreenSpace = new Vector2(touch.position.x / (float)PortScreen.width, touch.position.y / (float)PortScreen.height);
		for (int num = mButtons.Length - 1; num > 0; num--)
		{
			if (mButtons[num].mPressed && mButtons[num].mTouch == touch)
			{
				int nearbyButtonIndex = GetNearbyButtonIndex(clickInNormalizedScreenSpace, touch, 0.5f);
				if (nearbyButtonIndex != 0 && !mButtons[nearbyButtonIndex].mPressed && mButtons[nearbyButtonIndex].mInputPressable)
				{
					ReleaseButton(ref mButtons[num]);
					ForcePressButton(ref mButtons[nearbyButtonIndex], touch, false);
				}
				break;
			}
		}
	}

	private void HandleCanceledInput()
	{
		int num = 0;
		TouchRef touchRef = null;
		while (num < mCanceledTouch.Count)
		{
			touchRef = mCanceledTouch[num];
			if (touchRef.active)
			{
				if (PreservePress(touchRef))
				{
					mCanceledTouch.Remove(touchRef);
				}
				else
				{
					num++;
				}
			}
			else
			{
				mCanceledTouch.Remove(touchRef);
			}
		}
	}

	private void Update()
	{
		if (mCordy == null || mButtons[cTypeCount - 1].mName == ButtonName.NullButton)
		{
			return;
		}
		bool flag = Options.Inst.controlsVisible;
		if (controlsVisible != flag)
		{
			controlsVisible = flag;
			for (int i = 1; i < cTypeCount; i++)
			{
				Color32 modColor = ((!controlsVisible) ? new Color32(0, 0, 0, 0) : ((!mButtons[i].mPressed) ? baseModColor : touchModColor));
				if ((bool)mButtons[i].mLayer)
				{
					Sprite[] mSprites = mButtons[i].mLayer.mSprites;
					foreach (Sprite sprite in mSprites)
					{
						sprite.modColor = modColor;
						sprite.dirty = true;
					}
				}
			}
		}
		if (PortTouch.touchCount != 0)
		{
			return;
		}
		for (int k = 1; k < cTypeCount; k++)
		{
			if (mButtons[k].mPressed)
			{
				ReleaseButton(ref mButtons[k]);
			}
		}
	}

	private void OnDisable()
	{
		if (mButtons == null)
		{
			return;
		}
		for (int i = 1; i < cTypeCount; i++)
		{
			if (i < mButtons.Length && mButtons[i].mPressed)
			{
				ReleaseButton(ref mButtons[i]);
			}
		}
	}

	private void SwapButtonSpritesIfNecessary(Outlet outlet)
	{
		JumpSprite jumpSprite = JumpSprite.Unknown;
		jumpSprite = ((!Volt.Inst || mJump.DoubleJumps != 0 || (!(mCordy.CurrentController is CordyFreefall) && !(mCordy.CurrentController is CordyJump))) ? JumpSprite.Jump : JumpSprite.Volt);
		if (this.jumpSprite != jumpSprite && jumpSprite != JumpSprite.Unknown)
		{
			this.jumpSprite = jumpSprite;
			mButtons[3].mSprite.visible = false;
			mButtons[3].mSprite.dirty = true;
			Color color = mButtons[3].mSprite.modColor;
			if (this.jumpSprite == JumpSprite.Jump)
			{
				mButtons[3].mSprite = mButtons[3].mLayer.FindSprite("jump");
			}
			if (this.jumpSprite == JumpSprite.Volt)
			{
				mButtons[3].mSprite = mButtons[3].mLayer.FindSprite("volt");
			}
			mButtons[3].mSprite.visible = true;
			mButtons[3].mSprite.dirty = true;
			mButtons[3].mSprite.modColor = color;
		}
		ActionSprite actionSprite = ActionSprite.Unknown;
		if (mCordy.Throw.IsLifting)
		{
			actionSprite = ActionSprite.Throw;
		}
		else if (mCordy.Throw.IsSwinging)
		{
			actionSprite = ActionSprite.Cord;
		}
		else if (mCordyInput.GetSpendTarget() != null)
		{
			actionSprite = ((mCordyInput.GetSpendTargetType() != SpendTargetType.SpendGears) ? ActionSprite.GetHint : ActionSprite.Spend);
		}
		else if ((bool)outlet)
		{
			actionSprite = ActionSprite.Cord;
		}
		else if (mCordy.smashOn)
		{
			actionSprite = ActionSprite.Smash;
		}
		else if (mCordy.magnetOn && mCordy.IsGrounded)
		{
			actionSprite = ActionSprite.Boost;
		}
		if (this.actionSprite != actionSprite && actionSprite != ActionSprite.Unknown)
		{
			this.actionSprite = actionSprite;
			mButtons[4].mSprite.visible = false;
			mButtons[4].mSprite.dirty = true;
			Color color2 = mButtons[4].mSprite.modColor;
			if (this.actionSprite == ActionSprite.Cord)
			{
				mButtons[4].mSprite = mButtons[4].mLayer.FindSprite("cord");
			}
			if (this.actionSprite == ActionSprite.Throw)
			{
				mButtons[4].mSprite = mButtons[4].mLayer.FindSprite("throw");
			}
			if (this.actionSprite == ActionSprite.Smash)
			{
				mButtons[4].mSprite = mButtons[4].mLayer.FindSprite("smash");
			}
			if (this.actionSprite == ActionSprite.Boost)
			{
				mButtons[4].mSprite = mButtons[4].mLayer.FindSprite("boost");
			}
			if (this.actionSprite == ActionSprite.Spend)
			{
				mButtons[4].mSprite = mButtons[4].mLayer.FindSprite("gear");
			}
			if (this.actionSprite == ActionSprite.GetHint)
			{
				mButtons[4].mSprite = mButtons[4].mLayer.FindSprite("hint");
			}
			mButtons[4].mSprite.visible = true;
			mButtons[4].mSprite.dirty = true;
			mButtons[4].mSprite.modColor = color2;
		}
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		sInst = this;
		while (Cordy.Inst == null)
		{
			yield return null;
		}
		mCordy = Cordy.Inst;
		mCordyInput = mCordy.GetComponent<CordyInput>();
		mJump = mCordy.GetController<CordyJump>();
		if (DeviceInfo.IsBadMultitouch || DeviceInfo.PhoneModel.ToLower().Contains("nexus one") || DeviceInfo.PhoneModel.Contains("X10"))
		{
			mBadMultiTouch = true;
		}
		else
		{
			mBadMultiTouch = false;
		}
		mArrows = SceneHelper.DuplicateOrReuseOnReload(prefab, false);
		mArrows.gameObject.layer = 14;
		if (mArrows != null)
		{
			mArrows.speed = 0f;
			mArrows.time = 0f;
			mButtons[1].mLayer = mArrows["btn_walkArrowLeft"];
			mButtons[2].mLayer = mArrows["btn_walkArrowRight"];
			mButtons[4].mLayer = mArrows["btn_action"];
			mButtons[3].mLayer = mArrows["btn_jumpArrow"];
			mButtons[5].mLayer = mArrows["btn_orangeRingLeft"];
			mButtons[6].mLayer = mArrows["btn_orangeRingRight"];
			mButtons[7].mLayer = mArrows["btn_greenRingAction"];
			mButtons[8].mLayer = mArrows["btn_blueRingJump"];
			mButtons[1].mInputPressable = true;
			mButtons[2].mInputPressable = true;
			mButtons[4].mInputPressable = true;
			mButtons[3].mInputPressable = true;
			mButtons[5].mInputPressable = false;
			mButtons[6].mInputPressable = false;
			mButtons[7].mInputPressable = false;
			mButtons[8].mInputPressable = false;
			mButtons[4].mDisallowPressOnAppearance = true;
			mButtons[1].mGameButton = ButtonMgr.Inst.leftButton;
			mButtons[2].mGameButton = ButtonMgr.Inst.rightButton;
			mButtons[3].mGameButton = ButtonMgr.Inst.jumpButton;
			mButtons[9].mGameButton = ButtonMgr.Inst.screenButton;
			mButtons[4].mGameButton = ButtonMgr.Inst.actionButton;
			for (int i = 1; i < cTypeCount; i++)
			{
				mButtons[i].mName = (ButtonName)i;
				if ((bool)mButtons[i].mLayer)
				{
					mButtons[i].mLayer.timeOverride = 0f;
					mButtons[i].mSprite = mButtons[i].mLayer.mSprites[0];
					mButtons[i].mSprite.modColor = baseModColor;
					mButtons[i].mSprite.dirty = true;
					mButtons[i].mLayer.trackOverride = 0;
				}
				mButtons[i].mPressAnimationState = PressAnimationState.Released;
				mButtons[i].mPressed = false;
				mButtons[i].mHackForNexusOne = false;
			}
		}
		mArrows.EnableRendering(false);
		StateDisabled(State.Disabled);
		UpdateMgr.Inst.StartSequence(null, ManageHighlightButtons(), SequenceType.Normal, true);
		UpdateMgr.Inst.StartSequence(null, UpdatePhysicalPhoneStatus(), SequenceType.RealTime, true);
		if (SystemPause.InstExists)
		{
			SystemPause inst = SystemPause.Inst;
			inst.onPause = (Delegates.Action<bool>)Delegate.Combine(inst.onPause, new Delegates.Action<bool>(OnSystemPaused));
		}
	}

	private void OnDestroy()
	{
		if (SystemPause.InstExists)
		{
			SystemPause inst = SystemPause.Inst;
			inst.onPause = (Delegates.Action<bool>)Delegate.Remove(inst.onPause, new Delegates.Action<bool>(OnSystemPaused));
		}
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private void OnSystemPaused(bool paused)
	{
		mCanceledTouch.Clear();
	}

	private static bool PlayLayer(ref Button btn, bool forward, bool blend)
	{
		AnimLayer mLayer = btn.mLayer;
		if (blend)
		{
			if (forward)
			{
				btn.mSprite.visible = true;
				if (!mLayer.timeOverride.HasValue)
				{
					mLayer.timeOverride = 0f;
				}
				float num = mLayer.timeOverride.Value + RealTime.DeltaTime;
				mLayer.timeOverride = num;
				if (num >= mLayer.tracks[0].length)
				{
					mLayer.timeOverride = mLayer.tracks[0].length;
					return true;
				}
			}
			else
			{
				if (!mLayer.timeOverride.HasValue)
				{
					mLayer.timeOverride = mLayer.tracks[0].length;
				}
				float num2 = mLayer.timeOverride.Value - RealTime.DeltaTime;
				mLayer.timeOverride = num2;
				if (num2 <= 0f)
				{
					mLayer.timeOverride = 0f;
					btn.mSprite.visible = false;
					return true;
				}
			}
			return false;
		}
		if (forward)
		{
			mLayer.timeOverride = mLayer.tracks[0].length;
			return true;
		}
		mLayer.timeOverride = 0f;
		return true;
	}

	private IEnumerator PlayAll(PlayParam[] types)
	{
		for (int i = 1; i < cTypeCount; i++)
		{
			if ((bool)mButtons[i].mSprite)
			{
				mButtons[i].mWasVisible = mButtons[i].mSprite.visible;
			}
		}
		int order = 0;
		bool checkNextOrder = false;
		bool checkCurrentOrder = true;
		float startTime = Time.time;
		while (checkNextOrder || checkCurrentOrder)
		{
			checkNextOrder = false;
			checkCurrentOrder = false;
			for (int j = 0; j < types.Length; j++)
			{
				if (types[j].mOrder == order && types[j].mShow)
				{
					mButtons[(int)types[j].mName].mSprite.visible = true;
				}
			}
			while (true)
			{
				bool allDone = true;
				for (int k = 0; k < types.Length; k++)
				{
					if (types[k].mOrder > order)
					{
						checkNextOrder = true;
					}
					if (types[k].mOrder != order)
					{
						continue;
					}
					if (types[k].mDelay <= 0f || Time.time - startTime >= types[k].mDelay)
					{
						bool done = PlayLayer(ref mButtons[(int)types[k].mName], types[k].mShow, types[k].mBlend);
						allDone &= done;
						if (done && !types[k].mShow)
						{
							mButtons[(int)types[k].mName].mSprite.visible = false;
						}
					}
					else
					{
						checkCurrentOrder = true;
					}
				}
				if (allDone)
				{
					break;
				}
				yield return null;
			}
			if (!checkCurrentOrder)
			{
				order++;
			}
			else
			{
				yield return null;
			}
		}
	}

	private bool CheckStateChange(State current)
	{
		bool result = false;
		if (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay || mCordyInput == null || !mCordyInput.enabled || mCordy == null || mCordy.CurrentController == null || mCordy.CurrentController.GetType() == typeof(CordyFreezed) || mCordy.CurrentController.GetType() == typeof(CordyStunned) || forceHideControlUI || Options.Inst.controlScheme == ControlScheme.TouchSlide || Options.Inst.controlScheme == ControlScheme.Accelerometer)
		{
			if ((bool)mCordyInput && mCordyInput.raceStartHack)
			{
				StateRaceStart(current);
				result = true;
			}
			else if (current != State.Disabled)
			{
				StateDisabled(current);
				result = true;
			}
		}
		else
		{
			Outlet outlet = null;
			ITouchable bestTouchTarget = mCordyInput.GetBestTouchTarget();
			if (bestTouchTarget != null)
			{
				outlet = bestTouchTarget as Outlet;
			}
			if (outlet == null && !mCordy.Throw.IsLifting && !mCordy.Throw.IsSwinging && !mCordy.smashOn && (!mCordy.magnetOn || !mCordy.IsGrounded || !MagnetBot.Inst || MagnetBot.Inst.tieBreakerInputDirection == Cordy.InputDirection.None) && mCordyInput.GetSpendTarget() == null)
			{
				if (!(mCordy.CurrentController is CordyPuppet))
				{
					if (current != State.StandardNoAction)
					{
						StateStandardNoAction(current);
						result = true;
					}
				}
				else if (current != State.StandardJumpOnly)
				{
					StateStandardJumpOnly(current);
					result = true;
				}
			}
			else if (!(mCordy.CurrentController is CordyPuppet))
			{
				if (current != State.Standard)
				{
					StateStandard(current);
					result = true;
				}
			}
			else if (current != State.StandardNoMovement)
			{
				StateStandardNoMovement(current);
				result = true;
			}
			SwapButtonSpritesIfNecessary(outlet);
		}
		return result;
	}

	private IEnumerator DoState(PlayParam[] parameters, State state)
	{
		int numParameters = parameters.Length;
		for (int i = 0; i < numParameters; i++)
		{
			PlayParam next = parameters[i];
			if (!next.mShow && mButtons[(int)next.mName].mPressed)
			{
				mCanceledTouch.Add(mButtons[(int)next.mName].mTouch);
				ReleaseButton(ref mButtons[(int)next.mName]);
			}
		}
		IEnumerator action = PlayAll(parameters);
		while (action.MoveNext())
		{
			if (CheckStateChange(state))
			{
				yield break;
			}
			yield return null;
		}
		yield return null;
		while (true)
		{
			HandleCanceledInput();
			if (CheckStateChange(state))
			{
				break;
			}
			yield return null;
		}
	}

	private IEnumerator ManageHighlightButtons()
	{
		yield return null;
		HighlightStatus l = new HighlightStatus(ButtonName.HighlightL, ButtonName.WalkL);
		HighlightStatus r = new HighlightStatus(ButtonName.HighlightR, ButtonName.WalkR);
		HighlightStatus a = new HighlightStatus(ButtonName.HighlightA, ButtonName.ActionA);
		HighlightStatus j = new HighlightStatus(ButtonName.HighlightJ, ButtonName.JumpJ);
		HighlightStatus[] highlights = new HighlightStatus[4] { l, r, a, j };
		while (true)
		{
			l.Active = mCordy.inputDirection == Cordy.InputDirection.Left;
			r.Active = mCordy.inputDirection == Cordy.InputDirection.Right;
			a.Active = mCordy.ActionHeld && mCordy.Body.velocity.sqrMagnitude > 144f;
			j.Active = mCordy.JumpHeld && mCordy.CurrentController.GetType() != typeof(CordyWalk);
			if (mState == State.Disabled)
			{
				l.Active = false;
				r.Active = false;
				a.Active = false;
				j.Active = false;
			}
			for (int i = 0; i < highlights.Length; i++)
			{
				if (highlights[i].DoneAnimating)
				{
					continue;
				}
				if (highlights[i].Active)
				{
					mButtons[(int)highlights[i].button].mSprite.visible = true;
				}
				if (PlayLayer(ref mButtons[(int)highlights[i].button], highlights[i].Active, true))
				{
					highlights[i].DoneAnimating = true;
					if (!highlights[i].Active)
					{
						mButtons[(int)highlights[i].button].mSprite.visible = false;
					}
				}
			}
			yield return null;
		}
	}

	private bool GetBlend(State current)
	{
		return current == State.Disabled;
	}

	private bool IsActionState(State current)
	{
		return false;
	}

	private void StateStandard(State current)
	{
		mState = State.Standard;
		PlayParam[] parameters = new PlayParam[4]
		{
			new PlayParam(ButtonName.WalkL, true, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, true, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, true, true, 1),
			new PlayParam(ButtonName.ActionA, true, true, 1)
		};
		UpdateMgr.Inst.StartSequence(null, DoState(parameters, mState), SequenceType.Normal, true);
	}

	private void StateStandardNoAction(State current)
	{
		if (mState == State.RaceStart)
		{
			InputMgr.Inst.KickInSubscriber(OnTouchBegin2);
		}
		mState = State.StandardNoAction;
		PlayParam[] parameters = new PlayParam[4]
		{
			new PlayParam(ButtonName.WalkL, true, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, true, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, true, true, 1),
			new PlayParam(ButtonName.ActionA, false, false, 0)
		};
		UpdateMgr.Inst.StartSequence(null, DoState(parameters, mState), SequenceType.Normal, true);
	}

	private void StateStandardNoMovement(State current)
	{
		mState = State.StandardNoMovement;
		PlayParam[] parameters = new PlayParam[4]
		{
			new PlayParam(ButtonName.WalkL, false, false, 1),
			new PlayParam(ButtonName.WalkR, false, false, 1),
			new PlayParam(ButtonName.JumpJ, true, true, 1),
			new PlayParam(ButtonName.ActionA, true, true, 1)
		};
		UpdateMgr.Inst.StartSequence(null, DoState(parameters, mState), SequenceType.Normal, true);
	}

	private void StateStandardJumpOnly(State current)
	{
		mState = State.StandardJumpOnly;
		PlayParam[] parameters = new PlayParam[4]
		{
			new PlayParam(ButtonName.WalkL, false, false, 1),
			new PlayParam(ButtonName.WalkR, false, false, 1),
			new PlayParam(ButtonName.JumpJ, false, true, 1),
			new PlayParam(ButtonName.ActionA, false, false, 1)
		};
		UpdateMgr.Inst.StartSequence(null, DoState(parameters, mState), SequenceType.Normal, true);
	}

	private void StateRaceStart(State current)
	{
		mState = State.RaceStart;
		PlayParam[] parameters = new PlayParam[4]
		{
			new PlayParam(ButtonName.WalkL, true, false, 1),
			new PlayParam(ButtonName.WalkR, true, false, 1),
			new PlayParam(ButtonName.JumpJ, true, true, 1),
			new PlayParam(ButtonName.ActionA, false, true, 1)
		};
		UpdateMgr.Inst.StartSequence(null, DoState(parameters, mState), SequenceType.Normal, true);
	}

	private void StateDisabled(State current)
	{
		mState = State.Disabled;
		UpdateMgr.Inst.StartSequence(null, _StateDisabled(current), SequenceType.Normal, true);
	}

	private IEnumerator HackDelay()
	{
		yield return null;
		yield return null;
		yield return null;
		mArrows.EnableRendering(true);
		for (int i = 1; i < cTypeCount; i++)
		{
			if (!mButtons[i].mLayer)
			{
				continue;
			}
			for (int j = 0; j < mButtons[i].mLayer.mSprites.Length; j++)
			{
				if (mButtons[i].mLayer.mSprites[j] != mButtons[i].mSprite)
				{
					mButtons[i].mLayer.mSprites[j].visible = false;
					mButtons[i].mLayer.mSprites[j].dirty = true;
				}
			}
		}
	}

	private IEnumerator _StateDisabled(State current)
	{
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin1);
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin2);
		InputMgr.Inst.onTouchBegin.Subscribe(OnDisabledTouchBegin, -70000, string.Empty);
		PlayParam[] parameters = new PlayParam[4]
		{
			new PlayParam(ButtonName.WalkL, false, true, 0),
			new PlayParam(ButtonName.WalkR, false, true, 0),
			new PlayParam(ButtonName.JumpJ, false, true, 0),
			new PlayParam(ButtonName.ActionA, false, true, 0)
		};
		IEnumerator process = DoState(parameters, State.Disabled);
		while (process.MoveNext())
		{
			yield return null;
		}
		UpdateMgr.Inst.StartSequence(base.gameObject, HackDelay(), SequenceType.RealTime);
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnDisabledTouchBegin);
		InputMgr.Inst.onTouchBegin.Subscribe(OnTouchBegin1, 20000, string.Empty);
		InputMgr.Inst.onTouchBegin.Subscribe(OnTouchBegin2, -70000, string.Empty);
		InputMgr.Inst.KickInSubscriber(OnTouchBegin2);
	}
}
