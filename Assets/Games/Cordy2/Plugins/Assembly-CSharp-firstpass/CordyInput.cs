using System;
using System.Collections.Generic;
using UnityEngine;

public class CordyInput : ReloadableMonoBehaviour
{
	public float accelerometerFactor = 20f;

	public float accelerometerCurve = 0.5f;

	public float accelerometerMax = 10f;

	public float accelerometerEase = 0.9995f;

	public float accelerometerEase2 = 0.95f;

	public float accelerometerDeadzone = 0.04f;

	[NonSerialized]
	public float inputLockTime;

	[NonSerialized]
	public bool raceStartHack;

	public static CordyInput Inst;

	private Cordy mCordy;

	private CordyJump mJump;

	private CordyCamera mCordyCam;

	private Camera mCam;

	private Transform mCamRoot;

	private ITouchable mCachedBestTouchTarget;

	private float lastNonzeroSelectionTwist;

	private float prevVerticalAxis;

	private CoroutineHandle rawCalibrateCoro;

	private List<SpendTarget> spendTargets;

	private bool smoothWorldTouchPosValid;

	private Vector3 smoothWorldTouchPos;

	private Vector3 prevTouchCenter;

	private int nPrevSliderTouches;

	private Vector3 camWorldPosOnSliderDown;

	public void EnableInput(Dispatcher sender)
	{
		base.enabled = true;
	}

	public void DisableInput(Dispatcher sender)
	{
		base.enabled = false;
		mCordy.inputDirection = Cordy.InputDirection.None;
		mCordy.inputDirectionAnalog = 0f;
	}

	public void ShowRaceStartInput(Dispatcher sender)
	{
		raceStartHack = true;
	}

	public void HideRaceStartInput(Dispatcher sender)
	{
		raceStartHack = false;
	}

	public void PushSpendTarget(SpendTarget target)
	{
		spendTargets.Insert(0, target);
	}

	public void PopSpendTarget(SpendTarget target)
	{
		spendTargets.Remove(target);
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		spendTargets = new List<SpendTarget>();
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	private void Start()
	{
		mCam = Camera.main;
		mCamRoot = mCam.transform;
	}

	private void OnCordyStarted(Cordy c)
	{
		mCordy = c;
		mCordy.RegisterInputModule();
		mJump = mCordy.GetController<CordyJump>();
		mCordyCam = mCordy.GetComponent<CordyCamera>();
		if ((bool)MetagameHelper.Inst && !MetagameHelper.Inst.skipIrisIn)
		{
			base.enabled = false;
		}
	}

	private void Update()
	{
		mCachedBestTouchTarget = null;
		Cordy.InputDirection inputDirection = Cordy.InputDirection.None;
		float num = 0f;
		float xAxis = ButtonMgr.Inst.xAxis;
		if (xAxis < -0.01f)
		{
			inputDirection = Cordy.InputDirection.Left;
			num = xAxis;
		}
		else if (xAxis > 0.01f)
		{
			inputDirection = Cordy.InputDirection.Right;
			num = xAxis;
		}
		else
		{
			inputDirection = Cordy.InputDirection.None;
		}
		if (inputDirection == Cordy.InputDirection.None)
		{
			Vector3 zero = Vector3.zero;
			ControlScheme controlScheme = ((Options.Inst == null) ? ControlScheme.Undecided : Options.Inst.controlScheme);
			bool flag = smoothWorldTouchPosValid;
			smoothWorldTouchPosValid = false;
			float num2 = accelerometerDeadzone;
			if (mCordy.IsGrounded)
			{
				num2 *= 2.1f;
			}
			inputDirection = ((zero.y > num2) ? Cordy.InputDirection.Left : ((zero.y < 0f - num2) ? Cordy.InputDirection.Right : Cordy.InputDirection.None));
			num += zero.y;
			if (inputLockTime <= 0f && inputDirection != Cordy.InputDirection.None)
			{
				float inputDirectionAnalog = mCordy.inputDirectionAnalog;
				inputDirectionAnalog = Mathf.Pow(Mathf.Abs(inputDirectionAnalog), 1f / accelerometerCurve);
				switch (Options.Inst.sensitivity)
				{
				case Sensitivity.Low:
					if (inputDirectionAnalog > 0.08f)
					{
						inputDirectionAnalog += Mathf.Pow(Mathf.Abs(inputDirectionAnalog - 0.08f), 0.35f);
					}
					break;
				default:
					if (inputDirectionAnalog > 0.056789f)
					{
						inputDirectionAnalog += Mathf.Pow(Mathf.Abs(inputDirectionAnalog - 0.056789f), 0.25f);
					}
					break;
				case Sensitivity.High:
					if (inputDirectionAnalog > 0.03f)
					{
						inputDirectionAnalog += Mathf.Pow(Mathf.Abs(inputDirectionAnalog - 0.03f), 0.177f);
					}
					break;
				}
				if (mCordy.inputDirectionAnalog < 0f)
				{
					inputDirectionAnalog = 0f - inputDirectionAnalog;
				}
				inputDirectionAnalog *= accelerometerFactor;
				if (inputDirectionAnalog > accelerometerMax)
				{
					inputDirectionAnalog = accelerometerMax;
				}
				else if (inputDirectionAnalog < 0f - accelerometerMax)
				{
					inputDirectionAnalog = 0f - accelerometerMax;
				}
				Vector3 velocity = mCordy.Body.velocity;
				Vector3 right = mCordy.Root.right;
				velocity.x = right.x * inputDirectionAnalog;
				velocity.z = right.z * inputDirectionAnalog;
				mCordy.Body.velocity = Ease.Towards(mCordy.Body.velocity, velocity, accelerometerEase);
			}
		}
		if (ButtonMgr.Inst.actionButton.IsPressed && ButtonMgr.Inst.actionButton.IsJustPressed && !mCordy.respawning)
		{
			if (mCordy.Throw.IsLifting)
			{
				mCordy.Throw.ThrowHeldObject();
			}
			else if (!mCordy.Throw.IsShooting)
			{
				bool flag2 = GetSpendTarget() != null;
				ITouchable touchable2;
				if (flag2)
				{
					ITouchable touchable = null;
					touchable2 = touchable;
				}
				else
				{
					touchable2 = GetBestTouchTarget(true);
				}
				ITouchable touchable3 = touchable2;
				if (touchable3 != null)
				{
					Outlet outlet = touchable3 as Outlet;
					if (outlet != null)
					{
						mCordy.Throw.ThrowTo(outlet);
					}
					else
					{
						Debug.Log("NYI type of touchable: " + touchable3);
					}
				}
				else if (mCordy.Throw.IsSwinging)
				{
					mJump.Jump(true);
				}
				else if (flag2)
				{
					GetSpendTarget().OnSpendButton();
				}
				else if (mCordy.smashOn)
				{
					if ((bool)SmashBot.Inst)
					{
						SmashBot.Inst.OnActionButtonPressed();
					}
				}
				else if (mCordy.magnetOn && mCordy.IsGrounded && MagnetBot.Inst.tieBreakerInputDirection != Cordy.InputDirection.None && (bool)MagnetBot.Inst)
				{
					MagnetBot.Inst.OnActionButtonPressed();
				}
			}
		}
		float yAxis = ButtonMgr.Inst.yAxis;
		if (ButtonMgr.Inst.jumpButton.IsJustPressed)
		{
			mJump.Jump(false);
		}
		else if (yAxis > 0.95f && prevVerticalAxis <= 0.95f && GetSpendTarget() != null)
		{
			GetSpendTarget().OnSpendButton();
		}
		prevVerticalAxis = yAxis;
		mCordy.inputDirection = inputDirection;
		mCordy.inputDirectionAnalog = num;
		if (inputLockTime > 0f)
		{
			inputLockTime -= Time.deltaTime;
		}
		Cleanup();
	}

	public SpendTarget GetSpendTarget()
	{
		int count = spendTargets.Count;
		for (int i = 0; i < count; i++)
		{
			SpendTarget spendTarget = spendTargets[i];
			if (spendTarget.CanPay())
			{
				return spendTarget;
			}
		}
		return null;
	}

	public SpendTargetType GetSpendTargetType()
	{
		SpendTarget spendTarget = GetSpendTarget();
		if (spendTarget == null)
		{
			return SpendTargetType.None;
		}
		return spendTarget.GetSpendType();
	}

	private void OnEnable()
	{
		if (Options.Inst != null)
		{
			Options.Inst.ApplySettingsToScreen();
		}
	}

	private void OnDisable()
	{
		if (mCordy != null)
		{
			mCordy.inputDirection = Cordy.InputDirection.None;
			mCordy.inputDirectionAnalog = 0f;
		}
		if (Options.Inst != null)
		{
			Options.Inst.ApplySettingsToScreen();
		}
	}

	public void Cleanup()
	{
	}

	public ITouchable GetBestTouchTarget(bool forceCheckNow = false)
	{
		if (!base.enabled)
		{
			return null;
		}
		if (mCachedBestTouchTarget != null)
		{
			return mCachedBestTouchTarget;
		}
		TouchableManager inst = TouchableManager.Inst;
		if (inst == null)
		{
			return null;
		}
		float num;
		if (mCordy.inputDirection == Cordy.InputDirection.Left)
		{
			num = 1f;
		}
		else if (mCordy.inputDirection == Cordy.InputDirection.Right)
		{
			num = -1f;
		}
		else
		{
			num = mCordy.Rig.twist;
			if (Mathf.Abs(num) < 0.1f)
			{
				num = lastNonzeroSelectionTwist;
			}
		}
		lastNonzeroSelectionTwist = num;
		Vector3 lhs = ((Mathf.Abs(num) < 0.1f) ? Vector3.zero : ((!(num > 0f)) ? (-mCordy.Root.right) : mCordy.Root.right));
		ITouchable touchable = null;
		bool flag = false;
		float num2 = -10036f;
		if (Cordy.Inst.smashOn || (Cordy.Inst.magnetOn && mCordy.IsGrounded))
		{
			num2 += 2500f;
		}
		List<TouchableManager.TouchableInfo> touchables = TouchableManager.Inst.Touchables;
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < touchables.Count; j++)
			{
				TouchableManager.TouchableInfo touchableInfo = touchables[j];
				if (!touchableInfo.shouldBeTouched)
				{
					continue;
				}
				Vector3 rhs = touchableInfo.mTouchable.GetWorldPosition() - mCordy.Throw.GetOrigin();
				float sqrMagnitude = rhs.sqrMagnitude;
				float num3 = 0f - sqrMagnitude;
				float num4 = Vector3.Dot(lhs, rhs);
				if (num4 < 0.01f)
				{
					if (mCordy.inputDirection != Cordy.InputDirection.None)
					{
						num3 -= 5000f;
					}
					num3 += 5000f * (num4 / Mathf.Sqrt(sqrMagnitude));
				}
				num3 += touchableInfo.priorityBoost;
				num3 += 100f * prevVerticalAxis * rhs.y;
				if (num3 > num2 && (!flag || touchableInfo.highPriority))
				{
					num2 = num3;
					touchable = touchableInfo.mTouchable;
					flag = touchableInfo.highPriority;
				}
			}
			if (forceCheckNow && touchable == null && i == 0)
			{
				inst.NotifyDirty(null, true);
				continue;
			}
			break;
		}
		mCachedBestTouchTarget = touchable;
		return touchable;
	}
}
