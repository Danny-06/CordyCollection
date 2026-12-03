using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlUI : MonoBehaviour
{
	public enum ButtonName
	{
		NullButton = 0,
		WalkL = 1,
		WalkR = 2,
		JumpJ = 3,
		HighlightL = 4,
		HighlightR = 5,
		HighlightJ = 6
	}

	public enum State
	{
		Disabled = 0,
		Standard = 1,
		Flash = 2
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

		public PressAnimationState mPressAnimationState;

		public bool mInputPressable;

		public bool mPressed;

		public TouchRef mTouch;

		public bool mHackForNexusOne;

		public bool mWasVisible;

		public bool mDisallowPressOnAppearance;
	}

	public enum PulseType
	{
		Action = 0,
		Movement = 1,
		Jump = 2
	}

	private class HighlightStatus
	{
		private bool active;

		private bool doneAnimating = true;

		public ButtonName button;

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

		public HighlightStatus(ButtonName buttonName)
		{
			button = buttonName;
		}
	}

	public const float extraTouchRangeFactor = 0.5f;

	private const bool SHOW = true;

	private const bool HIDE = false;

	public Anim prefab;

	public Color baseModColor;

	public Color touchModColor;

	public bool canBuyLevel;

	public bool DBG_IsSlideOpen;

	private static bool DBG_savedIsSlideOpen = false;

	private static ControlUI sInst = null;

	private Anim mArrows;

	private Cordy mCordy;

	private CordyInput mCordyInput;

	private CordyJump mJump;

	private static int cTypeCount = Enum.GetValues(typeof(ButtonName)).Length;

	private Button[] mButtons = new Button[cTypeCount];

	private List<TouchRef> mCanceledTouch = new List<TouchRef>();

	private List<TouchRef> mSliderTouches = new List<TouchRef>();

	public State mState;

	private Cordy.InputDirection mDirection;

	private int mJumpHeldCount;

	private int mActionHeldCount;

	private bool mDoFlash;

	private float animTimer;

	private PulseType mPulseType;

	private int mExternalPulseCount;

	private bool mBadMultiTouch;

	private bool mNoAutoHideMode = true;

	private static bool mOpenPhoneHiddenButtons = false;

	private static bool SHOW_UNLESS_OPEN = true;

	private static bool UpdatePhysicalPhoneStatus_isFirstTime = true;

	private static bool wasSlideOpen;

	public static ControlUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool AreControlsHidden
	{
		get
		{
			return mOpenPhoneHiddenButtons;
		}
	}

	public List<TouchRef> SliderTouches
	{
		get
		{
			return mSliderTouches;
		}
	}

	public void SetControlsHiddenState(bool hideControls)
	{
		mOpenPhoneHiddenButtons = hideControls;
		SHOW_UNLESS_OPEN = !mOpenPhoneHiddenButtons;
		CheckStateChange(State.Disabled);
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
			bool flag = DeviceInfo.PhoneModel.ToLower().Contains("r800") || DeviceInfo.PhoneModel.ToLower().Contains("z1i");
			wasSlideOpen = IsSlideOpen();
			if (flag || Application.isEditor)
			{
				SetControlsHiddenState(wasSlideOpen);
				mNoAutoHideMode = false;
			}
		}
	}

	private IEnumerator UpdatePhysicalPhoneStatus()
	{
		UpdatePhysicalPhoneStatus_InitIfFirstTime();
		while (true)
		{
			bool isSlideOpen = IsSlideOpen();
			if (wasSlideOpen != isSlideOpen && (!mNoAutoHideMode || mOpenPhoneHiddenButtons))
			{
				SetControlsHiddenState(isSlideOpen);
				mNoAutoHideMode = false;
			}
			wasSlideOpen = isSlideOpen;
			yield return new WaitForSeconds(0.6f);
		}
	}

	public void DoFlash(Dispatcher sender)
	{
		mDoFlash = true;
	}

	private void ReleaseButton(ref Button btn)
	{
		if (!btn.mPressed)
		{
			return;
		}
		if (btn.mName == ButtonName.WalkL)
		{
			if (!mButtons[2].mPressed)
			{
				mDirection = Cordy.InputDirection.None;
			}
		}
		else if (btn.mName == ButtonName.WalkR)
		{
			if (!mButtons[1].mPressed)
			{
				mDirection = Cordy.InputDirection.None;
			}
		}
		else if (btn.mName == ButtonName.JumpJ)
		{
			mJumpHeldCount--;
		}
		btn.mSprite.modColor = baseModColor;
		btn.mSprite.dirty = true;
		btn.mTouch.onRelease -= OnTouchEnd;
		btn.mTouch.userData = null;
		btn.mTouch = null;
		btn.mPressed = false;
	}

	private bool ForcePressButton(ref Button btn, TouchRef touch, bool hackForNexusOne)
	{
		if (btn.mName == ButtonName.JumpJ)
		{
			mJump.Jump(false);
			mJumpHeldCount++;
		}
		else if (btn.mName == ButtonName.WalkL)
		{
			if (mButtons[2].mPressed)
			{
				return false;
			}
			mDirection = Cordy.InputDirection.Left;
		}
		else if (btn.mName == ButtonName.WalkR)
		{
			if (mButtons[1].mPressed)
			{
				return false;
			}
			mDirection = Cordy.InputDirection.Right;
		}
		btn.mSprite.modColor = touchModColor;
		btn.mSprite.dirty = true;
		btn.mPressed = true;
		btn.mHackForNexusOne = hackForNexusOne;
		btn.mTouch = touch;
		touch.userData = btn.mSprite;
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
		if (mSliderTouches.Count != 0)
		{
			return false;
		}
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
		if (Options.Inst.controlScheme == ControlScheme.TouchSlide || Options.Inst.controlScheme == ControlScheme.Undecided || Options.Inst.controlScheme == ControlScheme.Accelerometer)
		{
			mSliderTouches.Add(touch);
		}
		mCanceledTouch.Add(touch);
		if (Options.Inst.controlScheme != ControlScheme.VirtualGamePad)
		{
			mJump.Jump(false);
		}
		touch.onMove += OnTouchMove;
		return false;
	}

	private bool OnDisabledTouchBegin(TouchRef touch)
	{
		if (Options.Inst.controlScheme == ControlScheme.TouchSlide || Options.Inst.controlScheme == ControlScheme.Undecided || Options.Inst.controlScheme == ControlScheme.Accelerometer)
		{
			mSliderTouches.Add(touch);
		}
		mCanceledTouch.Add(touch);
		if (Options.Inst.controlScheme != ControlScheme.VirtualGamePad && MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay && !(mCordyInput == null) && mCordyInput.enabled && !(mCordy == null) && mCordy.CurrentController != null && mCordy.CurrentController.GetType() != typeof(CordyFreezed))
		{
			mJump.Jump(false);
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
			if (touch.userData == mButtons[i].mSprite)
			{
				ReleaseButton(ref mButtons[i]);
			}
		}
		touch.userData = null;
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

	private void CleanupSliderInput()
	{
		int num = 0;
		while (num < mSliderTouches.Count)
		{
			TouchRef touchRef = mSliderTouches[num];
			if (touchRef.active)
			{
				num++;
			}
			else
			{
				mSliderTouches.Remove(touchRef);
			}
		}
	}

	private void Update()
	{
		if (mCordy == null || mButtons[cTypeCount - 1].mName == ButtonName.NullButton)
		{
			return;
		}
		if (CordyInput.Inst.enabled)
		{
			mCordy.inputDirection = mDirection;
			mCordy.JumpHeld = mJumpHeldCount > 0 || mCanceledTouch.Count > 0;
			mCordy.ActionHeld = mActionHeldCount > 0;
		}
		else
		{
			mCordy.inputDirection = Cordy.InputDirection.None;
			mCordy.JumpHeld = false;
			mCordy.ActionHeld = false;
		}
		DoProgrammaticAnimations();
		CleanupSliderInput();
		if (Application.isEditor || GameInput.touchCount != 0)
		{
			return;
		}
		for (int i = 1; i < cTypeCount; i++)
		{
			if (mButtons[i].mPressed)
			{
				ReleaseButton(ref mButtons[i]);
			}
		}
	}

	public void EnablePulse(PulseType type)
	{
		mPulseType = type;
		mExternalPulseCount++;
	}

	public void DisablePulse()
	{
		mExternalPulseCount--;
		for (int i = 1; i < cTypeCount; i++)
		{
			mButtons[i].mSprite.modColor = baseModColor;
			mButtons[i].mSprite.dirty = true;
		}
	}

	private bool AnimPulseInternal(ButtonName buttonName)
	{
		if (mButtons[(int)buttonName].mSprite.visible && !mButtons[(int)buttonName].mPressed)
		{
			mButtons[(int)buttonName].mSprite.modColor = Color.Lerp(baseModColor, Color.white, Mathf.Sin(animTimer * 12f) * 0.3f + 0.7f);
			mButtons[(int)buttonName].mSprite.dirty = true;
			return true;
		}
		return false;
	}

	private void DoProgrammaticAnimations()
	{
		animTimer += RealTime.DeltaTime;
		if (mExternalPulseCount > 0)
		{
			switch (mPulseType)
			{
			case PulseType.Jump:
				AnimPulseInternal(ButtonName.JumpJ);
				break;
			case PulseType.Movement:
				AnimPulseInternal(ButtonName.WalkL);
				AnimPulseInternal(ButtonName.WalkR);
				break;
			case PulseType.Action:
				break;
			}
		}
	}

	private IEnumerator Start()
	{
		sInst = this;
		while (Cordy.Inst == null)
		{
			yield return null;
		}
		mCordy = Cordy.Inst;
		mCordy.RegisterInputModule();
		mCordyInput = mCordy.GetComponent<CordyInput>();
		mJump = mCordy.GetController<CordyJump>();
		SystemPause inst = SystemPause.Inst;
		inst.onPause = (Delegates.Action<bool>)Delegate.Combine(inst.onPause, new Delegates.Action<bool>(OnSystemPaused));
		if (DeviceInfo.IsBadMultitouch || DeviceInfo.PhoneModel.ToLower().Contains("nexus one") || DeviceInfo.PhoneModel.Contains("X10"))
		{
			mBadMultiTouch = true;
		}
		else
		{
			mBadMultiTouch = false;
		}
		mArrows = UnityEngine.Object.Instantiate(prefab) as Anim;
		mArrows.gameObject.layer = 14;
		if (mArrows != null)
		{
			mArrows.speed = 0f;
			mArrows.time = 0f;
			mButtons[1].mLayer = mArrows["btn_walkArrowLeft"];
			mButtons[2].mLayer = mArrows["btn_walkArrowRight"];
			mButtons[3].mLayer = mArrows["btn_jumpArrow"];
			mButtons[4].mLayer = mArrows["btn_orangeRingLeft"];
			mButtons[5].mLayer = mArrows["btn_orangeRingRight"];
			mButtons[6].mLayer = mArrows["btn_blueRingJump"];
			mButtons[1].mInputPressable = true;
			mButtons[2].mInputPressable = true;
			mButtons[3].mInputPressable = true;
			mButtons[4].mInputPressable = false;
			mButtons[5].mInputPressable = false;
			mButtons[6].mInputPressable = false;
			for (int i = 1; i < cTypeCount; i++)
			{
				mButtons[i].mName = (ButtonName)i;
				mButtons[i].mLayer.timeOverride = 0f;
				mButtons[i].mSprite = mButtons[i].mLayer.mSprites[0];
				mButtons[i].mSprite.modColor = baseModColor;
				mButtons[i].mSprite.dirty = true;
				mButtons[i].mPressAnimationState = PressAnimationState.Released;
				mButtons[i].mPressed = false;
				mButtons[i].mLayer.trackOverride = 0;
				mButtons[i].mHackForNexusOne = false;
			}
		}
		mArrows.EnableRendering(false);
		StateDisabled(State.Disabled);
		StartCoroutine(ManageHighlightButtons());
		StartCoroutine(UpdatePhysicalPhoneStatus());
	}

	private void OnDestroy()
	{
		if (SystemPause.InstExists)
		{
			SystemPause inst = SystemPause.Inst;
			inst.onPause = (Delegates.Action<bool>)Delegate.Remove(inst.onPause, new Delegates.Action<bool>(OnSystemPaused));
		}
	}

	private void OnSystemPaused(bool paused)
	{
		mSliderTouches.Clear();
		mCanceledTouch.Clear();
	}

	private void StateFlash(State current)
	{
		mState = State.Flash;
		StartCoroutine(_StateFlash(current));
	}

	private IEnumerator _StateFlash(State current)
	{
		for (int i = 1; i < cTypeCount; i++)
		{
			mButtons[i].mLayer.timeOverride.HasValue = false;
		}
		mButtons[3].mSprite.visible = false;
		mArrows.PlayTrack(1, 0.3f, LoopType.Loop);
		while (mCordy.inputDirection == Cordy.InputDirection.None && mCordy.CurrentController.GetType() != typeof(CordyJump))
		{
			yield return null;
		}
		mArrows.PlayTrack(0, -1f, LoopType.Clamp);
		while (!mArrows.AtStart)
		{
			yield return null;
		}
		mButtons[3].mSprite.visible = true;
		for (int j = 1; j < cTypeCount; j++)
		{
			mButtons[j].mLayer.timeOverride = 0f;
		}
		mArrows.SetTrackIndex(0);
		StateDisabled(State.Flash);
	}

	private static bool PlayLayer(AnimLayer layer, bool forward, bool blend)
	{
		if (blend)
		{
			if (forward)
			{
				layer.mSprites[0].visible = true;
				if (!layer.timeOverride.HasValue)
				{
					layer.timeOverride = 0f;
				}
				float num = layer.timeOverride.Value + RealTime.DeltaTime;
				layer.timeOverride = num;
				if (num >= layer.tracks[0].length)
				{
					layer.timeOverride = layer.tracks[0].length;
					return true;
				}
			}
			else
			{
				if (!layer.timeOverride.HasValue)
				{
					layer.timeOverride = layer.tracks[0].length;
				}
				float num2 = layer.timeOverride.Value - RealTime.DeltaTime;
				layer.timeOverride = num2;
				if (num2 <= 0f)
				{
					layer.timeOverride = 0f;
					layer.mSprites[0].visible = false;
					return true;
				}
			}
			return false;
		}
		if (forward)
		{
			layer.timeOverride = layer.tracks[0].length;
			return true;
		}
		layer.timeOverride = 0f;
		return true;
	}

	private IEnumerator PlayAll(PlayParam[] types)
	{
		for (int i = 1; i < cTypeCount; i++)
		{
			mButtons[i].mWasVisible = mButtons[i].mSprite.visible;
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
						bool done = PlayLayer(mButtons[(int)types[k].mName].mLayer, types[k].mShow, types[k].mBlend);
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
		if (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay || mCordyInput == null || !mCordyInput.enabled || mCordy == null || mCordy.CurrentController == null || mCordy.CurrentController.GetType() == typeof(CordyFreezed) || Options.Inst.controlScheme == ControlScheme.TouchSlide || Options.Inst.controlScheme == ControlScheme.Accelerometer)
		{
			if (current != State.Disabled)
			{
				StateDisabled(current);
				result = true;
			}
		}
		else if (mDoFlash)
		{
			mDoFlash = false;
			if (current != State.Flash)
			{
				StateFlash(current);
				result = true;
			}
		}
		else if (current != State.Standard)
		{
			StateStandard(current);
			result = true;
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
		HighlightStatus l = new HighlightStatus(ButtonName.HighlightL);
		HighlightStatus r = new HighlightStatus(ButtonName.HighlightR);
		HighlightStatus j = new HighlightStatus(ButtonName.HighlightJ);
		HighlightStatus[] highlights = new HighlightStatus[3] { l, r, j };
		while (true)
		{
			l.Active = mCordy.inputDirection == Cordy.InputDirection.Left;
			r.Active = mCordy.inputDirection == Cordy.InputDirection.Right;
			j.Active = mCordy.JumpHeld && mCordy.CurrentController.GetType() != typeof(CordyWalk);
			if (mState == State.Disabled || mOpenPhoneHiddenButtons)
			{
				l.Active = false;
				r.Active = false;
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
				if (PlayLayer(mButtons[(int)highlights[i].button].mLayer, highlights[i].Active, true))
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
		return current == State.Disabled || current == State.Flash;
	}

	private bool IsActionState(State current)
	{
		return false;
	}

	private void StateStandard(State current)
	{
		mState = State.Standard;
		PlayParam[] parameters = new PlayParam[3]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateDisabled(State current)
	{
		mState = State.Disabled;
		StartCoroutine(_StateDisabled(current));
	}

	private IEnumerator HackDelay()
	{
		yield return null;
		yield return null;
		yield return null;
		mArrows.EnableRendering(true);
	}

	private IEnumerator _StateDisabled(State current)
	{
		mDirection = Cordy.InputDirection.None;
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin1);
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin2);
		InputMgr.Inst.onTouchBegin.Subscribe(OnDisabledTouchBegin, -70000, string.Empty);
		PlayParam[] parameters = new PlayParam[3]
		{
			new PlayParam(ButtonName.WalkL, false, true, 0),
			new PlayParam(ButtonName.WalkR, false, true, 0),
			new PlayParam(ButtonName.JumpJ, false, true, 0)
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
	}
}
