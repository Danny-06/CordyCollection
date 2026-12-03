using System.Collections;
using UnityEngine;

[AddComponentMenu("Gameplay/Lever")]
[RequireComponent(typeof(TouchableFX))]
public class Lever : Dispatcher
{
	public const float kEpsilon = 0.001f;

	public float initialPosition = -1f;

	public bool autoEnableInput = true;

	public float fovDegrees = 45f;

	public bool doEasing;

	public float easing = 0.99f;

	private float mTarget;

	private float mAmount;

	private bool mIsFlipped;

	private bool mEnabled;

	private Transform mRotor;

	private Transform mHandle;

	private SphereCollider mSphere;

	private TouchRef mCurrentTouch;

	private TouchableFX mEffects;

	public float Amount
	{
		get
		{
			return mAmount;
		}
	}

	public bool IsFlipped
	{
		get
		{
			return mIsFlipped;
		}
	}

	public event Callback onDragStarted;

	public event Callback onDragEnded;

	public event Callback onFlipRight;

	public event Callback onFlipLeft;

	public void ReturnToInitialPosition(Dispatcher dispatcher)
	{
		if ((bool)this)
		{
			mAmount = (mTarget = initialPosition);
			Vector3 localEulerAngles = mRotor.localEulerAngles;
			localEulerAngles.z = Mathf.Clamp(mAmount * fovDegrees, 0f - fovDegrees, fovDegrees);
			mRotor.localEulerAngles = localEulerAngles;
			mCurrentTouch = null;
		}
	}

	public void EnableInput(Dispatcher dispatcher)
	{
		if ((bool)this && !mEnabled)
		{
			if ((bool)InputMgr.Inst)
			{
				InputMgr.Inst.onTouchBegin.Subscribe(OnTouchBegin, 0, string.Empty);
			}
			mEffects.StartFlashing(null);
			mEnabled = true;
		}
	}

	public void DisableInput(Dispatcher dispatcher)
	{
		if ((bool)this && mEnabled)
		{
			if (InputMgr.InstEnabled)
			{
				InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin);
			}
			mEffects.StopFlashing(null);
			mEnabled = false;
		}
	}

	private IEnumerator Start()
	{
		Transform t = base.transform;
		mRotor = t.Find("Rotor");
		mSphere = GetComponentInChildren<SphereCollider>();
		mHandle = mSphere.transform;
		mAmount = (mTarget = initialPosition);
		mIsFlipped = initialPosition >= 0f;
		mEffects = GetComponent<TouchableFX>();
		Vector3 angles = mRotor.localEulerAngles;
		angles.z = Mathf.Clamp(mAmount * fovDegrees, 0f - fovDegrees, fovDegrees);
		mRotor.localEulerAngles = angles;
		if (autoEnableInput)
		{
			EnableInput(null);
		}
		while (true)
		{
			if (mCurrentTouch != null)
			{
				while (mCurrentTouch != null)
				{
					Vector3 delta = ScreenToWorld(mCurrentTouch.position) - mRotor.position;
					float angle = 0f - Mathf.Atan2(delta.x, delta.y);
					angles.z = Mathf.Clamp(angle * 57.29578f, 0f - fovDegrees, fovDegrees);
					mRotor.localEulerAngles = angles;
					mTarget = 1f - 2f * Mathf.InverseLerp(fovDegrees, 0f - fovDegrees, angles.z);
					if (!doEasing)
					{
						mAmount = mTarget;
					}
					CheckFlipped();
					yield return null;
				}
			}
			else
			{
				yield return null;
			}
		}
	}

	private void Update()
	{
		if (doEasing)
		{
			mAmount = Ease.Towards(mAmount, mTarget, easing);
		}
	}

	private void OnDestroy()
	{
		DisableInput(null);
	}

	private bool OnTouchBegin(TouchRef touch)
	{
		if (mCurrentTouch != null || !mEnabled)
		{
			return true;
		}
		Vector3 vector = ScreenToWorld(touch.position) - mHandle.position;
		mSphere = GetComponentInChildren<SphereCollider>();
		if (vector.sqrMagnitude < mSphere.radius * mSphere.radius)
		{
			mCurrentTouch = touch;
			mEffects.Lock(null);
			if (onDragStarted != null)
			{
				onDragStarted(this);
			}
			mCurrentTouch.onRelease += OnTouchEnd;
			return false;
		}
		return true;
	}

	private void OnTouchEnd(TouchRef touch)
	{
		mEffects.StartFlashing(null);
		mCurrentTouch = null;
		if (onDragEnded != null)
		{
			onDragEnded(this);
		}
	}

	private Vector3 ScreenToWorld(Vector3 screenPosition)
	{
		Ray ray = PortScreen.ScreenPointToRay(Camera.main, screenPosition);
		float enter;
		new Plane(mRotor.forward, mRotor.position).Raycast(ray, out enter);
		return ray.GetPoint(enter);
	}

	private void CheckFlipped()
	{
		if (mIsFlipped)
		{
			if (mTarget < -0.001f)
			{
				mIsFlipped = false;
				if (onFlipLeft != null)
				{
					onFlipLeft(this);
				}
			}
		}
		else if (mTarget > 0.001f)
		{
			mIsFlipped = true;
			if (onFlipRight != null)
			{
				onFlipRight(this);
			}
		}
	}
}
