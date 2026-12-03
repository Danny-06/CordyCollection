using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CordyInput : MonoBehaviour
{
	public float accelerometerFactor = 20f;

	public float accelerometerCurve = 0.5f;

	public float accelerometerMax = 10f;

	public float accelerometerEase = 0.9995f;

	public float accelerometerEase2 = 0.95f;

	public float accelerometerDeadzone = 0.04f;

	[NonSerialized]
	public float inputLockTime;

	public static CordyInput Inst;

	private Cordy mCordy;

	private CordyHang mHang;

	private CordyJump mJump;

	private CordyPull mPull;

	private CordyCamera mCordyCam;

	private Camera mCam;

	private Transform mCamRoot;

	private MetagameHelper mMeta;

	private ITouchable mCachedBestTouchTarget;

	private float lastNonzeroSelectionTwist;

	private float prevVerticalAxis;

	private CoroutineHandle rawCalibrateCoro;

	public float lowpassEasing = 0.9995f;

	public float jerkFactor = 2f;

	private Vector3 lowPassValue = Vector3.zero;

	private Vector3 prevAcceleration = Vector3.zero;

	private Quaternion accelerationBias = Quaternion.identity;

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

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void Start()
	{
		CalibrateAccelerometer(false);
		mCam = Camera.main;
		mCamRoot = mCam.transform;
	}

	private void OnCordyStarted(Cordy c)
	{
		mMeta = SceneHelper.Find<MetagameHelper>();
		mCordy = c;
		mCordy.RegisterInputModule();
		mHang = mCordy.GetController<CordyHang>();
		mJump = mCordy.GetController<CordyJump>();
		mPull = mCordy.GetController<CordyPull>();
		mCordyCam = mCordy.GetComponent<CordyCamera>();
		base.enabled = mMeta == null;
	}

	private static Vector3 GetUnityAcceleration()
	{
		Vector3 acceleration = Input.acceleration;
		float x = acceleration.x;
		acceleration.x = acceleration.y;
		acceleration.y = 0f - x;
		return acceleration;
	}

	public void CalibrateAccelerometer(bool redefineDown)
	{
		if (redefineDown)
		{
			if (rawCalibrateCoro != null)
			{
				UpdateMgr.Inst.StopSequence(rawCalibrateCoro);
				rawCalibrateCoro = null;
			}
			Vector3 unityAcceleration = GetUnityAcceleration();
			Vector3 toDirection = new Vector3(0f, 0f, -1f);
			accelerationBias.SetFromToRotation(unityAcceleration.normalized, toDirection);
		}
		else if (rawCalibrateCoro == null)
		{
			rawCalibrateCoro = UpdateMgr.Inst.StartSequence(null, DoCalibrateAccelerometer(), SequenceType.RealTime, true);
		}
	}

	private IEnumerator DoCalibrateAccelerometer()
	{
		while (RawInputMgr.Inst == null)
		{
			yield return null;
		}
		Vector3 sumUnity = Vector3.zero;
		Vector3 sumReal = Vector3.zero;
		for (int i = 0; i < 30; i++)
		{
			RawInputMgr.AccelerometerResult accelerometerResult = new RawInputMgr.AccelerometerResult();
			yield return RawInputMgr.Inst.GetRawAccelerometerInput(accelerometerResult);
			Vector3 curAcceleration = GetUnityAcceleration();
			sumUnity += curAcceleration;
			sumReal += accelerometerResult.value;
		}
		if (sumReal.y != 0f && MathUtil.Abs(sumReal.normalized.y) < 0.06f)
		{
			sumReal.y = 0f;
		}
		accelerationBias.SetFromToRotation(sumUnity.normalized, sumReal.normalized);
		rawCalibrateCoro = null;
	}

	private Vector3 LowPassFilterAccelerometer()
	{
		Vector3 unityAcceleration = GetUnityAcceleration();
		Vector3 vector = accelerationBias * unityAcceleration;
		Vector3 vector2 = vector - prevAcceleration;
		lowPassValue = Ease.Towards(lowPassValue, vector + vector2 * jerkFactor, lowpassEasing);
		if ((lowPassValue - vector).sqrMagnitude >= 0.010000001f)
		{
			lowPassValue = Vector3.Lerp(lowPassValue, vector, 0.5f);
		}
		prevAcceleration = vector;
		return lowPassValue;
	}

	private void Update()
	{
		LowPassFilterAccelerometer();
		mCachedBestTouchTarget = null;
		Cordy.InputDirection inputDirection = Cordy.InputDirection.None;
		float num = 0f;
		bool jumpHeld = false;
		bool actionHeld = false;
		float num2 = ButtonMgr.Inst.xAxis;
		if (!mCordy.IsGrounded && mCordy.Body.position.y < 5f)
		{
			float x = mCordy.Body.position.x;
			if (x > 0.5f)
			{
				num2 = -1f;
			}
			if (x < -0.5f)
			{
				num2 = 1f;
			}
		}
		if (num2 < -0.01f)
		{
			inputDirection = Cordy.InputDirection.Left;
			num = num2;
		}
		else if (num2 > 0.01f)
		{
			inputDirection = Cordy.InputDirection.Right;
			num = num2;
		}
		else
		{
			inputDirection = Cordy.InputDirection.None;
		}
		if (inputDirection == Cordy.InputDirection.None)
		{
			Vector3 zero = Vector3.zero;
			if (Options.Inst.controlScheme == ControlScheme.Accelerometer || Options.Inst.controlScheme == ControlScheme.Undecided)
			{
				zero = lowPassValue;
			}
			bool flag = smoothWorldTouchPosValid;
			smoothWorldTouchPosValid = false;
			if (Options.Inst.controlScheme == ControlScheme.TouchSlide || Options.Inst.controlScheme == ControlScheme.Undecided)
			{
				List<TouchRef> sliderTouches = ControlUI.Inst.SliderTouches;
				int count = sliderTouches.Count;
				if (count > 0)
				{
					Vector3 position = mCamRoot.position;
					if (nPrevSliderTouches != count)
					{
						if (nPrevSliderTouches == 0 && count > 0)
						{
							camWorldPosOnSliderDown = position;
							mCordyCam.FreezeX(true);
						}
						nPrevSliderTouches = count;
					}
					Vector3 worldPos = sliderTouches[0].GetWorldPos(mCordy.Body.position);
					worldPos.x += camWorldPosOnSliderDown.x - position.x;
					float x2 = sliderTouches[0].NormalizedPosition.x;
					if (x2 < 0.07f)
					{
						worldPos.x = mCordy.Body.position.x - 1f;
						camWorldPosOnSliderDown = position;
					}
					else if (x2 > 0.93f)
					{
						worldPos.x = mCordy.Body.position.x + 1f;
						camWorldPosOnSliderDown = position;
					}
					for (int i = 0; i < count; i++)
					{
						if (((Vector3)(sliderTouches[i].NormalizedDelta / (Time.deltaTime * DeviceInfo.DPI))).y > 0.01f)
						{
							mJump.Jump(false);
						}
					}
					if (flag)
					{
						smoothWorldTouchPos = Ease.Towards(smoothWorldTouchPos, worldPos, 0.99f);
					}
					else
					{
						smoothWorldTouchPos = worldPos;
						prevTouchCenter = worldPos;
					}
					smoothWorldTouchPosValid = true;
					Vector3 vector = (worldPos - prevTouchCenter) * (0.05f / (Time.deltaTime + 1E-05f));
					prevTouchCenter = worldPos;
					worldPos += vector;
					Vector3 vector2 = mCordy.Body.position - worldPos;
					float x3 = (vector2 + mCordy.Body.velocity * 0.05f).x;
					x3 = MathUtil.Clamp(x3, -1f, 1f);
					zero.y = x3;
				}
				else
				{
					if (Options.Inst.controlScheme == ControlScheme.TouchSlide)
					{
						zero.y = 0f;
					}
					if (nPrevSliderTouches != 0)
					{
						nPrevSliderTouches = 0;
						mCordyCam.FreezeX(false);
					}
				}
			}
			else if (nPrevSliderTouches != 0)
			{
				nPrevSliderTouches = 0;
				mCordyCam.FreezeX(false);
			}
			float num3 = accelerometerDeadzone;
			if (mCordy.IsGrounded)
			{
				num3 *= 2.1f;
			}
			inputDirection = ((zero.y > num3) ? Cordy.InputDirection.Left : ((zero.y < 0f - num3) ? Cordy.InputDirection.Right : Cordy.InputDirection.None));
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
				float num4 = (0f - mCordy.Body.velocity.x) / accelerometerMax;
			}
		}
		if (mCordy.IsGrounded)
		{
			CheckBoundaries();
		}
		if (ButtonMgr.Inst.jumpButton.IsJustPressed)
		{
			mJump.Jump(false);
		}
		mCordy.inputDirection = inputDirection;
		mCordy.inputDirectionAnalog = num;
		mCordy.JumpHeld = jumpHeld;
		mCordy.ActionHeld = actionHeld;
		if (inputLockTime > 0f)
		{
			inputLockTime -= Time.deltaTime;
		}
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

	private void FixedUpdate()
	{
		if (!mCordy.IsGrounded)
		{
			CheckBoundaries();
		}
	}

	private void CheckBoundaries()
	{
		Vector3 vector = mCam.WorldToViewportPoint(mCordy.Rig.Root.position);
		float x = mCam.ViewportToWorldPoint(new Vector3(0f, vector.y, vector.z)).x;
		float x2 = mCam.ViewportToWorldPoint(new Vector3(1f, vector.y, vector.z)).x;
		x += 0.3f;
		x2 -= 0.3f;
		Vector3 velocity = mCordy.Body.velocity;
		Vector3 position = mCordy.Body.position;
		position.x += velocity.x * Time.deltaTime;
		if (position.x < x)
		{
			position.x = x;
			mCordy.Body.position = position;
			if (velocity.x < 0f)
			{
				velocity.x = ((!mCordy.Boosting) ? 0f : (0f - velocity.x));
				mCordy.Body.velocity = velocity;
			}
		}
		else if (position.x > x2)
		{
			position.x = x2;
			mCordy.Body.position = position;
			if (velocity.x > 0f)
			{
				velocity.x = ((!mCordy.Boosting) ? 0f : (0f - velocity.x));
				mCordy.Body.velocity = velocity;
			}
		}
		if (mCordy.Body.position.y < -0.5f)
		{
			Vector3 position2 = mCordy.Body.position;
			position2.y = 0f;
			mCordy.Body.position = position2;
		}
	}

	private bool OnTouchBegin(TouchRef touch)
	{
		if (!base.enabled)
		{
			return true;
		}
		return false;
	}

	private void OnTouchEnd(TouchRef touch)
	{
	}

	public ITouchable GetBestTouchTarget(bool forceCheckNow = false)
	{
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
				if (Vector3.Dot(lhs, rhs) < 0.01f)
				{
					if (mCordy.inputDirection != Cordy.InputDirection.None)
					{
						num3 -= 5000f;
					}
					num3 -= 5000f;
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
