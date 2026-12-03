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
		GrabA = 4,
		PushL = 5,
		PushR = 6,
		PullL = 7,
		PullR = 8,
		PullUpLJ = 9,
		PullUpRJ = 10,
		DropA = 11,
		HighlightL = 12,
		HighlightR = 13,
		HighlightA = 14,
		HighlightJ = 15,
		HintL = 16,
		HintR = 17,
		HintA = 18,
		HintJ = 19,
		EnterDoorA = 20,
		ShootCordA = 21,
		ThrowA = 22
	}

	public enum State
	{
		Disabled = 0,
		Standard = 1,
		CanGrabR = 2,
		CanGrabL = 3,
		GrabR = 4,
		GrabL = 5,
		HangL = 6,
		HangR = 7,
		Flash = 8,
		CanBuyLevel = 9,
		CanEnterDoor = 10,
		CanThrow = 11,
		CanShoot = 12,
		CanDetach = 13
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

	private CordyHang mHang;

	private CordyPull mPull;

	private static int cTypeCount = Enum.GetValues(typeof(ButtonName)).Length;

	private Button[] mButtons = new Button[cTypeCount];

	private List<TouchRef> mCanceledTouch = new List<TouchRef>();

	public State mState;

	private Cordy.InputDirection mDirection;

	private int mJumpHeldCount;

	private int mActionHeldCount;

	private bool mDoFlash;

	private float animTimer;

	private bool mDoingPulse;

	private PulseType mPulseType;

	private int mExternalPulseCount;

	private bool mBadMultiTouch;

	private bool mNoAutoHideMode = true;

	private static bool mOpenPhoneHiddenButtons = false;

	private static bool SHOW_UNLESS_OPEN = true;

	private static bool UpdatePhysicalPhoneStatus_isFirstTime = true;

	private static bool wasSlideOpen;

	private bool controlsVisible = true;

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

	public void SetControlsHiddenState(bool hideControls)
	{
		mOpenPhoneHiddenButtons = hideControls;
		SHOW_UNLESS_OPEN = !mOpenPhoneHiddenButtons;
		CheckStateChange(State.Disabled);
	}

	private bool IsSlideOpen()
	{
		return JavaHelper.IsSlideOpen;
	}

	private void UpdatePhysicalPhoneStatus_InitIfFirstTime()
	{
		if (UpdatePhysicalPhoneStatus_isFirstTime)
		{
			UpdatePhysicalPhoneStatus_isFirstTime = false;
			bool flag = JavaHelper.PhoneModel.ToLower().Contains("r800") || JavaHelper.PhoneModel.ToLower().Contains("z1i");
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
		if (btn.mName == ButtonName.WalkL || btn.mName == ButtonName.PushL || btn.mName == ButtonName.PullL)
		{
			if (!mButtons[2].mPressed && !mButtons[6].mPressed && !mButtons[8].mPressed)
			{
				mDirection = Cordy.InputDirection.None;
			}
		}
		else if (btn.mName == ButtonName.WalkR || btn.mName == ButtonName.PushR || btn.mName == ButtonName.PullR)
		{
			if (!mButtons[1].mPressed && !mButtons[5].mPressed && !mButtons[7].mPressed)
			{
				mDirection = Cordy.InputDirection.None;
			}
		}
		else if (btn.mName == ButtonName.JumpJ)
		{
			mJumpHeldCount--;
		}
		else if (btn.mName == ButtonName.GrabA)
		{
			mCordy.RequestController<CordyWalk>();
			mActionHeldCount--;
		}
		else if (btn.mName == ButtonName.DropA)
		{
			mActionHeldCount--;
		}
		else if (btn.mName == ButtonName.EnterDoorA)
		{
			mActionHeldCount--;
		}
		else if (btn.mName == ButtonName.ShootCordA)
		{
			mActionHeldCount--;
		}
		else if (btn.mName == ButtonName.ThrowA)
		{
			mActionHeldCount--;
		}
		if ((bool)btn.mSprite && controlsVisible)
		{
			btn.mSprite.modColor = baseModColor;
		}
		btn.mTouch.onRelease -= OnTouchEnd;
		btn.mTouch.userData = null;
		btn.mTouch = null;
		btn.mPressed = false;
	}

	private bool ForcePressButton(ref Button btn, TouchRef touch, bool hackForNexusOne)
	{
		if (btn.mName == ButtonName.PullUpLJ || btn.mName == ButtonName.PullUpRJ)
		{
			mHang.MakeChoice(CordyHang.Choice.ClimbUp);
		}
		else if (btn.mName == ButtonName.DropA)
		{
			mHang.MakeChoice(CordyHang.Choice.FallDown);
			if (mCordy.Throw.IsSwinging)
			{
				mJump.Jump(true);
			}
			mActionHeldCount++;
		}
		else if (btn.mName == ButtonName.JumpJ)
		{
			mJump.Jump(true);
			mJumpHeldCount++;
		}
		else if (btn.mName == ButtonName.WalkL || btn.mName == ButtonName.PushL || btn.mName == ButtonName.PullL)
		{
			if (mButtons[2].mPressed || mButtons[6].mPressed || mButtons[8].mPressed)
			{
				return false;
			}
			mDirection = Cordy.InputDirection.Left;
		}
		else if (btn.mName == ButtonName.WalkR || btn.mName == ButtonName.PushR || btn.mName == ButtonName.PullR)
		{
			if (mButtons[1].mPressed || mButtons[5].mPressed || mButtons[7].mPressed)
			{
				return false;
			}
			mDirection = Cordy.InputDirection.Right;
		}
		else if (btn.mName == ButtonName.ThrowA)
		{
			mCordy.Throw.ThrowHeldObject();
			mActionHeldCount++;
		}
		else if (btn.mName == ButtonName.GrabA)
		{
			mCordy.RequestController<CordyPull>();
			mActionHeldCount++;
		}
		else if (btn.mName == ButtonName.EnterDoorA)
		{
			mCordy.GetController<CordyEnterDoor>().TryEnterDoor(null);
			mActionHeldCount++;
		}
		else if (btn.mName == ButtonName.ShootCordA)
		{
			ITouchable bestTouchTarget = mCordyInput.GetBestTouchTarget();
			if (bestTouchTarget != null)
			{
				Outlet outlet = bestTouchTarget as Outlet;
				if (outlet != null)
				{
					mCordy.Throw.ThrowTo(outlet);
				}
			}
			mActionHeldCount++;
		}
		if ((bool)btn.mSprite && controlsVisible)
		{
			btn.mSprite.modColor = touchModColor;
		}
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
		Vector2 normalizedScreenPoint = new Vector2(touch.position.x / (float)PortScreen.width, touch.position.y / (float)PortScreen.height);
		for (int i = 1; i < cTypeCount; i++)
		{
			if (!mButtons[i].mInputPressable || mButtons[i].mPressed || !mButtons[i].mSprite.Clicked(normalizedScreenPoint, mButtons[i].mHackForNexusOne))
			{
				continue;
			}
			if (!mButtons[i].mWasVisible)
			{
				if (i == 21)
				{
					mButtons[i].mDisallowPressOnAppearance = mCordy.Throw.IsSwinging || mCordy.Throw.IsShooting;
				}
				if (mButtons[i].mDisallowPressOnAppearance)
				{
					return false;
				}
			}
			if (ForcePressButton(ref mButtons[i], touch, mButtons[i].mHackForNexusOne))
			{
				return true;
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
		touch.onMove += OnTouchMove;
		return false;
	}

	private int GetNearbyButtonIndex(Vector2 clickInNormalizedScreenSpace, TouchRef touch, float rangeFactor)
	{
		int num = 0;
		float num2 = 0f;
		for (int i = 1; i < cTypeCount; i++)
		{
			if (mButtons[i].mInputPressable)
			{
				float num3 = mButtons[i].mSprite.Clickedness(clickInNormalizedScreenSpace, rangeFactor, rangeFactor);
				if (num3 > num2)
				{
					num2 = num3;
					num = i;
				}
			}
		}
		if (num == 3 && mButtons[18].mSprite.Clicked(clickInNormalizedScreenSpace, false))
		{
			num = 0;
		}
		return num;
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

	private void Update()
	{
		if (mCordy == null)
		{
			return;
		}
		ControlsMode controlMode = SettingsMgr.Inst.ControlMode;
		if (controlMode != ControlsMode.Uninitialized)
		{
			bool flag = controlMode == ControlsMode.Show;
			if (controlsVisible != flag)
			{
				controlsVisible = flag;
				for (int i = 1; i < cTypeCount; i++)
				{
					Color modColor = ((!controlsVisible) ? new Color(0f, 0f, 0f, 0f) : ((!mButtons[i].mPressed) ? baseModColor : touchModColor));
					if ((bool)mButtons[i].mLayer)
					{
						Sprite[] mSprites = mButtons[i].mLayer.mSprites;
						foreach (Sprite sprite in mSprites)
						{
							sprite.modColor = modColor;
						}
					}
				}
				mButtons[1].mSprite.Batch.UpdateMesh();
			}
		}
		mCordy.inputDirection = mDirection;
		mCordy.JumpHeld = mJumpHeldCount > 0;
		mCordy.ActionHeld = mActionHeldCount > 0;
		DoProgrammaticAnimations();
		if (Application.isEditor || PortTouch.touchCount != 0)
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
			if ((bool)mButtons[i].mSprite && controlsVisible)
			{
				mButtons[i].mSprite.modColor = baseModColor;
			}
		}
	}

	private bool AnimPulseInternal(ButtonName buttonName)
	{
		if (mButtons[(int)buttonName].mSprite.visible && !mButtons[(int)buttonName].mPressed && controlsVisible)
		{
			mButtons[(int)buttonName].mSprite.modColor = Color.Lerp(baseModColor, Color.white, Mathf.Sin(animTimer * 12f) * 0.3f + 0.7f);
			mDoingPulse = true;
			return true;
		}
		return false;
	}

	private void DoProgrammaticAnimations()
	{
		animTimer += RealTime.DeltaTime;
		mDoingPulse = false;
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
				AnimPulseInternal(ButtonName.PushL);
				AnimPulseInternal(ButtonName.PushR);
				AnimPulseInternal(ButtonName.PullL);
				AnimPulseInternal(ButtonName.PullR);
				break;
			case PulseType.Action:
				AnimPulseInternal(ButtonName.ShootCordA);
				AnimPulseInternal(ButtonName.ThrowA);
				AnimPulseInternal(ButtonName.GrabA);
				AnimPulseInternal(ButtonName.DropA);
				AnimPulseInternal(ButtonName.EnterDoorA);
				break;
			}
			return;
		}
		if (AnimPulseInternal(ButtonName.EnterDoorA) || AnimPulseInternal(ButtonName.GrabA))
		{
			mPulseType = PulseType.Action;
		}
		int num = 21;
		if (!mButtons[num].mSprite.visible || mButtons[num].mPressed)
		{
			return;
		}
		ITouchable bestTouchTarget = mCordyInput.GetBestTouchTarget();
		if (bestTouchTarget != null)
		{
			bool canBeTouched;
			bool couldBeTouched;
			bool shouldBeTouched;
			bool highPriority;
			float priorityBoost;
			bestTouchTarget.GetTouchableInfo(out canBeTouched, out couldBeTouched, out shouldBeTouched, out highPriority, out priorityBoost);
			if (highPriority || Time.timeScale < 0.75f)
			{
				if ((bool)mButtons[num].mSprite && controlsVisible)
				{
					mButtons[num].mSprite.modColor = Color.Lerp(baseModColor, Color.white, Mathf.Sin(animTimer * 12f) * 0.3f + 0.7f);
				}
				mDoingPulse = true;
				mPulseType = PulseType.Action;
			}
			else if ((bool)mButtons[num].mSprite && controlsVisible)
			{
				mButtons[num].mSprite.modColor = baseModColor;
			}
		}
		else if ((bool)mButtons[num].mSprite && controlsVisible)
		{
			mButtons[num].mSprite.modColor = baseModColor;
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
		mHang = mCordy.GetController<CordyHang>();
		mJump = mCordy.GetController<CordyJump>();
		mPull = mCordy.GetController<CordyPull>();
		if (JavaHelper.IsBadMultitouch || JavaHelper.PhoneModel.ToLower().Contains("nexus one") || JavaHelper.PhoneModel.Contains("X10"))
		{
			mBadMultiTouch = true;
		}
		else
		{
			mBadMultiTouch = false;
		}
		string flashName = "ControlArrowsAnimation";
		Transform transArrow = base.transform.Find(flashName);
		if (transArrow != null)
		{
			mArrows = transArrow.GetComponent<Anim>();
			mArrows.EnableRendering(false);
		}
		mArrows.gameObject.layer = 14;
		if (mArrows != null)
		{
			mArrows.speed = 0f;
			mArrows.time = 0f;
			mButtons[1].mLayer = mArrows["btn_walkArrowLeft"];
			mButtons[2].mLayer = mArrows["btn_walkArrowRight"];
			mButtons[3].mLayer = mArrows["btn_jumpArrow"];
			mButtons[4].mLayer = mArrows["btn_boxAttachAction"];
			mButtons[5].mLayer = mArrows["btn_pushLeft"];
			mButtons[6].mLayer = mArrows["btn_pushRight"];
			mButtons[7].mLayer = mArrows["btn_pullLeft"];
			mButtons[8].mLayer = mArrows["btn_pullRight"];
			mButtons[9].mLayer = mArrows["btn_pullUpArrowLeft"];
			mButtons[10].mLayer = mArrows["btn_pullUpArrowRight"];
			mButtons[11].mLayer = mArrows["btn_dropDownArrowAction"];
			mButtons[12].mLayer = mArrows["btn_orangeRingLeft"];
			mButtons[13].mLayer = mArrows["btn_orangeRingRight"];
			mButtons[14].mLayer = mArrows["btn_greenRingAction"];
			mButtons[15].mLayer = mArrows["btn_blueRingJump"];
			mButtons[16].mLayer = mArrows["btn_moveLeftHint"];
			mButtons[17].mLayer = mArrows["btn_moveRightHint"];
			mButtons[18].mLayer = mArrows["btn_actionRingHint"];
			mButtons[19].mLayer = mArrows["btn_jumpRingHint"];
			mButtons[20].mLayer = mArrows["btn_enterDoor"];
			mButtons[21].mLayer = mArrows["btn_shootingCord"];
			mButtons[22].mLayer = mArrows["btn_throw"];
			mButtons[1].mInputPressable = true;
			mButtons[2].mInputPressable = true;
			mButtons[3].mInputPressable = true;
			mButtons[4].mInputPressable = true;
			mButtons[5].mInputPressable = true;
			mButtons[6].mInputPressable = true;
			mButtons[7].mInputPressable = true;
			mButtons[8].mInputPressable = true;
			mButtons[9].mInputPressable = true;
			mButtons[10].mInputPressable = true;
			mButtons[11].mInputPressable = true;
			mButtons[12].mInputPressable = false;
			mButtons[13].mInputPressable = false;
			mButtons[14].mInputPressable = false;
			mButtons[15].mInputPressable = false;
			mButtons[16].mInputPressable = false;
			mButtons[17].mInputPressable = false;
			mButtons[18].mInputPressable = false;
			mButtons[19].mInputPressable = false;
			mButtons[20].mInputPressable = true;
			mButtons[21].mInputPressable = true;
			mButtons[22].mInputPressable = true;
			mButtons[11].mDisallowPressOnAppearance = true;
			mButtons[22].mDisallowPressOnAppearance = true;
			for (int i = 1; i < cTypeCount; i++)
			{
				mButtons[i].mName = (ButtonName)i;
				mButtons[i].mLayer.timeOverride = 0f;
				mButtons[i].mSprite = mButtons[i].mLayer.mSprites[0];
				mButtons[i].mSprite.modColor = baseModColor;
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
		mButtons[9].mSprite.visible = false;
		mButtons[10].mSprite.visible = false;
		mButtons[11].mSprite.visible = false;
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
		mButtons[9].mSprite.visible = true;
		mButtons[10].mSprite.visible = true;
		mButtons[11].mSprite.visible = true;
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
		if (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay || mCordyInput == null || !mCordyInput.enabled || mCordy == null || mCordy.CurrentController == null || mCordy.CurrentController.GetType() == typeof(CordyFreezed))
		{
			if (current != State.Disabled)
			{
				StateDisabled(current);
				result = true;
			}
		}
		else
		{
			ICordyController currentController = mCordy.CurrentController;
			if (mDoFlash)
			{
				mDoFlash = false;
				if (current != State.Flash)
				{
					StateFlash(current);
					result = true;
				}
			}
			else if (currentController.GetType() == typeof(CordyHang))
			{
				CordyHang cordyHang = currentController as CordyHang;
				if ((bool)cordyHang && cordyHang.IsTriggerFacingRight)
				{
					if (current != State.HangR)
					{
						StateHangR(current);
						result = true;
					}
				}
				else if (current != State.HangL)
				{
					StateHangL(current);
					result = true;
				}
			}
			else if (currentController.GetType() == typeof(CordyPull))
			{
				if (mPull.IsCordyFacingToLeft)
				{
					if (current != State.GrabR)
					{
						StateGrabR(current);
						result = true;
					}
				}
				else if (current != State.GrabL)
				{
					StateGrabL(current);
					result = true;
				}
			}
			else if (mPull.IsNearToPullable && mCordy.IsGrounded)
			{
				if (mPull.IsCordyFacingToLeft)
				{
					if (current != State.CanGrabR)
					{
						StateCanGrabR(current);
						result = true;
					}
				}
				else if (current != State.CanGrabL)
				{
					StateCanGrabL(current);
					result = true;
				}
			}
			else if (mCordy.Throw.IsLifting)
			{
				if (current != State.CanThrow)
				{
					StateCanThrow(current);
					result = true;
				}
			}
			else if (canBuyLevel)
			{
				if (current != State.CanBuyLevel)
				{
					StateCanBuyLevel(current);
					result = true;
				}
			}
			else if (mCordy.GetController<CordyEnterDoor>().HasFocus)
			{
				if (current != State.CanEnterDoor)
				{
					StateCanEnterDoor(current);
					result = true;
				}
			}
			else if (!mCordy.Throw.IsShooting && mCordyInput.GetBestTouchTarget() != null)
			{
				if (current != State.CanShoot)
				{
					StateCanShoot(current);
					result = true;
				}
			}
			else if (mCordy.Throw.IsSwinging && !mCordy.Throw.IsShooting)
			{
				if (current != State.CanDetach)
				{
					StateCanDetach(current);
					result = true;
				}
			}
			else if (current != State.Standard)
			{
				StateStandard(current);
				result = true;
			}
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
		HighlightStatus a = new HighlightStatus(ButtonName.HighlightA);
		HighlightStatus j = new HighlightStatus(ButtonName.HighlightJ);
		HighlightStatus[] highlights = new HighlightStatus[4] { l, r, a, j };
		while (true)
		{
			l.Active = mCordy.inputDirection == Cordy.InputDirection.Left;
			r.Active = mCordy.inputDirection == Cordy.InputDirection.Right;
			a.Active = mCordy.ActionHeld || ((bool)mCordy.Throw && mCordy.Throw.IsShooting) || mCordy.CurrentController is CordyPull;
			j.Active = mCordy.JumpHeld && mCordy.CurrentController.GetType() != typeof(CordyWalk);
			if (mDoingPulse && Mathf.Sin(animTimer * 12f) > 0f)
			{
				if (mPulseType == PulseType.Action)
				{
					a.Active = true;
				}
				if (mPulseType == PulseType.Movement)
				{
					l.Active = true;
					r.Active = true;
				}
				if (mPulseType == PulseType.Jump)
				{
					j.Active = true;
				}
			}
			if (mState == State.Disabled || mOpenPhoneHiddenButtons)
			{
				l.Active = false;
				r.Active = false;
				if (mState == State.Disabled)
				{
					a.Active = false;
				}
				j.Active = false;
			}
			if (controlsVisible)
			{
				if (mDoingPulse)
				{
					mButtons[(int)highlights[2].button].mSprite.modColor.a = Mathf.Sin(animTimer * 12f) + 1f;
				}
				else
				{
					mButtons[(int)highlights[2].button].mSprite.modColor.a = 1f;
				}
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
		return current == State.HangR || current == State.HangL || current == State.Disabled || current == State.Flash;
	}

	private bool IsActionState(State current)
	{
		return current == State.CanBuyLevel || current == State.CanEnterDoor || current == State.CanShoot || current == State.CanThrow || current == State.CanGrabL || current == State.CanGrabR || current == State.CanDetach;
	}

	private void StateHangR(State current)
	{
		mState = State.HangR;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, false, true, 0),
			new PlayParam(ButtonName.WalkR, false, true, 0),
			new PlayParam(ButtonName.JumpJ, false, true, 0),
			new PlayParam(ButtonName.GrabA, false, true, 0),
			new PlayParam(ButtonName.PushL, false, true, 0),
			new PlayParam(ButtonName.PushR, false, true, 0),
			new PlayParam(ButtonName.PullL, false, true, 0),
			new PlayParam(ButtonName.PullR, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.PullUpRJ, SHOW_UNLESS_OPEN, true, 0, 0.1f),
			new PlayParam(ButtonName.DropA, SHOW_UNLESS_OPEN, true, 0, 0.1f),
			new PlayParam(ButtonName.HintL, SHOW_UNLESS_OPEN, true, 0),
			new PlayParam(ButtonName.HintR, SHOW_UNLESS_OPEN, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, true, 0),
			new PlayParam(ButtonName.ShootCordA, false, true, 0),
			new PlayParam(ButtonName.ThrowA, false, true, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateHangL(State current)
	{
		mState = State.HangL;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, false, true, 0),
			new PlayParam(ButtonName.WalkR, false, true, 0),
			new PlayParam(ButtonName.JumpJ, false, true, 0),
			new PlayParam(ButtonName.GrabA, false, true, 0),
			new PlayParam(ButtonName.PushL, false, true, 0),
			new PlayParam(ButtonName.PushR, false, true, 0),
			new PlayParam(ButtonName.PullL, false, true, 0),
			new PlayParam(ButtonName.PullR, false, true, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, SHOW_UNLESS_OPEN, true, 0, 0.1f),
			new PlayParam(ButtonName.DropA, SHOW_UNLESS_OPEN, true, 0, 0.1f),
			new PlayParam(ButtonName.HintL, SHOW_UNLESS_OPEN, true, 0),
			new PlayParam(ButtonName.HintR, SHOW_UNLESS_OPEN, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, true, 0),
			new PlayParam(ButtonName.ShootCordA, false, true, 0),
			new PlayParam(ButtonName.ThrowA, false, true, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateGrabR(State current)
	{
		mState = State.GrabR;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, false, true, 1),
			new PlayParam(ButtonName.WalkR, false, true, 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, true, true, 0),
			new PlayParam(ButtonName.PullL, false, true, 0),
			new PlayParam(ButtonName.PushR, false, true, 0),
			new PlayParam(ButtonName.PullR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.PushL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.DropA, false, true, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, true, 0),
			new PlayParam(ButtonName.ShootCordA, false, true, 0),
			new PlayParam(ButtonName.ThrowA, false, true, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateGrabL(State current)
	{
		mState = State.GrabL;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, false, true, 1),
			new PlayParam(ButtonName.WalkR, false, true, 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, true, true, 0),
			new PlayParam(ButtonName.PullL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.PushR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.PullR, false, true, 0),
			new PlayParam(ButtonName.PushL, false, true, 0),
			new PlayParam(ButtonName.DropA, false, true, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, true, 0),
			new PlayParam(ButtonName.ShootCordA, false, true, 0),
			new PlayParam(ButtonName.ThrowA, false, true, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateCanGrabR(State current)
	{
		mState = State.CanGrabR;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, true, !IsActionState(current), 0),
			new PlayParam(ButtonName.PullL, false, true, 1),
			new PlayParam(ButtonName.PushR, false, true, 1),
			new PlayParam(ButtonName.PullR, false, true, 1),
			new PlayParam(ButtonName.PushL, false, true, 1),
			new PlayParam(ButtonName.DropA, false, false, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, false, 0),
			new PlayParam(ButtonName.ShootCordA, false, false, 0),
			new PlayParam(ButtonName.ThrowA, false, false, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateCanGrabL(State current)
	{
		mState = State.CanGrabL;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, true, !IsActionState(current), 0),
			new PlayParam(ButtonName.PullL, false, true, 1),
			new PlayParam(ButtonName.PushR, false, true, 1),
			new PlayParam(ButtonName.PullR, false, true, 1),
			new PlayParam(ButtonName.PushL, false, true, 1),
			new PlayParam(ButtonName.DropA, false, false, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, false, 0),
			new PlayParam(ButtonName.ShootCordA, false, false, 0),
			new PlayParam(ButtonName.ThrowA, false, false, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateCanBuyLevel(State current)
	{
		mState = State.CanBuyLevel;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, false, false, 0),
			new PlayParam(ButtonName.PullL, false, true, 1),
			new PlayParam(ButtonName.PushR, false, true, 1),
			new PlayParam(ButtonName.PullR, false, true, 1),
			new PlayParam(ButtonName.PushL, false, true, 1),
			new PlayParam(ButtonName.DropA, false, false, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, true, !IsActionState(current), 0),
			new PlayParam(ButtonName.ShootCordA, false, false, 0),
			new PlayParam(ButtonName.ThrowA, false, false, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateCanEnterDoor(State current)
	{
		mState = State.CanEnterDoor;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, false, false, 0),
			new PlayParam(ButtonName.PullL, false, true, 1),
			new PlayParam(ButtonName.PushR, false, true, 1),
			new PlayParam(ButtonName.PullR, false, true, 1),
			new PlayParam(ButtonName.PushL, false, true, 1),
			new PlayParam(ButtonName.DropA, false, false, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, true, !IsActionState(current), 0),
			new PlayParam(ButtonName.ShootCordA, false, false, 0),
			new PlayParam(ButtonName.ThrowA, false, false, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateCanThrow(State current)
	{
		mState = State.CanThrow;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, false, false, 0),
			new PlayParam(ButtonName.PullL, false, true, 1),
			new PlayParam(ButtonName.PushR, false, true, 1),
			new PlayParam(ButtonName.PullR, false, true, 1),
			new PlayParam(ButtonName.PushL, false, true, 1),
			new PlayParam(ButtonName.DropA, false, false, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, false, 0),
			new PlayParam(ButtonName.ShootCordA, false, false, 0),
			new PlayParam(ButtonName.ThrowA, true, !IsActionState(current), 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateCanShoot(State current)
	{
		mState = State.CanShoot;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, false, false, 0),
			new PlayParam(ButtonName.PullL, false, true, 1),
			new PlayParam(ButtonName.PushR, false, true, 1),
			new PlayParam(ButtonName.PullR, false, true, 1),
			new PlayParam(ButtonName.PushL, false, true, 1),
			new PlayParam(ButtonName.DropA, false, false, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, false, 0),
			new PlayParam(ButtonName.ShootCordA, true, !IsActionState(current), 0),
			new PlayParam(ButtonName.ThrowA, false, false, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateCanDetach(State current)
	{
		mState = State.CanDetach;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, false, false, 0),
			new PlayParam(ButtonName.PullL, false, true, 1),
			new PlayParam(ButtonName.PullR, false, true, 1),
			new PlayParam(ButtonName.PushL, false, true, 1),
			new PlayParam(ButtonName.PushR, false, true, 1),
			new PlayParam(ButtonName.DropA, true, !IsActionState(current), 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, false, 0),
			new PlayParam(ButtonName.ShootCordA, false, false, 0),
			new PlayParam(ButtonName.ThrowA, false, false, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateStandard(State current)
	{
		mState = State.Standard;
		PlayParam[] parameters = new PlayParam[18]
		{
			new PlayParam(ButtonName.WalkL, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.WalkR, SHOW_UNLESS_OPEN, GetBlend(current), 1),
			new PlayParam(ButtonName.JumpJ, SHOW_UNLESS_OPEN, true, 1),
			new PlayParam(ButtonName.GrabA, false, true, 0),
			new PlayParam(ButtonName.PullL, false, true, 1),
			new PlayParam(ButtonName.PullR, false, true, 1),
			new PlayParam(ButtonName.PushL, false, true, 1),
			new PlayParam(ButtonName.PushR, false, true, 1),
			new PlayParam(ButtonName.DropA, false, true, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, SHOW_UNLESS_OPEN, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, true, 0),
			new PlayParam(ButtonName.ShootCordA, false, true, 0),
			new PlayParam(ButtonName.ThrowA, false, true, 0)
		};
		StartCoroutine(DoState(parameters, mState));
	}

	private void StateDisabled(State current)
	{
		mState = State.Disabled;
		StartCoroutine(_StateDisabled(current));
	}

	private IEnumerator _StateDisabled(State current)
	{
		mDirection = Cordy.InputDirection.None;
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin1);
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin2);
		PlayParam[] parameters = new PlayParam[22]
		{
			new PlayParam(ButtonName.WalkL, false, true, 0),
			new PlayParam(ButtonName.WalkR, false, true, 0),
			new PlayParam(ButtonName.JumpJ, false, true, 0),
			new PlayParam(ButtonName.GrabA, false, true, 0),
			new PlayParam(ButtonName.PullL, false, true, 0),
			new PlayParam(ButtonName.PullR, false, true, 0),
			new PlayParam(ButtonName.PushL, false, true, 0),
			new PlayParam(ButtonName.PushR, false, true, 0),
			new PlayParam(ButtonName.DropA, false, true, 0),
			new PlayParam(ButtonName.PullUpRJ, false, true, 0),
			new PlayParam(ButtonName.PullUpLJ, false, true, 0),
			new PlayParam(ButtonName.HighlightL, false, true, 0),
			new PlayParam(ButtonName.HighlightR, false, true, 0),
			new PlayParam(ButtonName.HighlightA, false, true, 0),
			new PlayParam(ButtonName.HighlightJ, false, true, 0),
			new PlayParam(ButtonName.HintL, false, true, 0),
			new PlayParam(ButtonName.HintR, false, true, 0),
			new PlayParam(ButtonName.HintA, false, true, 0),
			new PlayParam(ButtonName.HintJ, false, true, 0),
			new PlayParam(ButtonName.EnterDoorA, false, true, 0),
			new PlayParam(ButtonName.ShootCordA, false, true, 0),
			new PlayParam(ButtonName.ThrowA, false, true, 0)
		};
		IEnumerator process = DoState(parameters, State.Disabled);
		while (process.MoveNext())
		{
			yield return null;
		}
		mArrows.EnableRendering(true);
		mButtons[20].mLayer.mSprites[0].visible = false;
		mButtons[4].mLayer.mSprites[0].visible = false;
		mButtons[11].mLayer.mSprites[0].visible = false;
		mButtons[21].mLayer.mSprites[0].visible = false;
		InputMgr.Inst.onTouchBegin.Subscribe(OnTouchBegin1, 20000);
		InputMgr.Inst.onTouchBegin.Subscribe(OnTouchBegin2, -70000);
	}
}
