using System;
using UnityEngine;

public class CordyFreezed : MonoBehaviour, ICordyController, IFreezable
{
	public float groundCheck = 0.05f;

	public float groundStickSpeed = 1f;

	private Cordy mCordy;

	private int mFreezeCount;

	private FreezeTrigger mTrigger;

	private Vector3 mOffset = Vector3.zero;

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Action onFreezed;

	public void Freeze(Dispatcher dispatcher)
	{
		EnableFreeze(true, null);
	}

	public void Unfreeze(Dispatcher dispatcher)
	{
		EnableFreeze(false, null);
	}

	public void EnableFreeze(bool flag, FreezeTrigger trigger)
	{
		if (flag)
		{
			mFreezeCount++;
			if (mFreezeCount == 1)
			{
				mCordy.RequestController(this, true);
			}
			if (trigger != null)
			{
				mTrigger = trigger;
			}
		}
		else if (mFreezeCount > 0)
		{
			mFreezeCount--;
		}
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
		mFreezeCount = 0;
		base.gameObject.AddComponent<FreezeHook>();
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return true;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		if (mFreezeCount > 0)
		{
			return false;
		}
		return true;
	}

	public void EnterController(ICordyController previousController)
	{
		if (onFreezed != null)
		{
			onFreezed();
		}
		mCordy.Body.isKinematic = true;
		if (mTrigger != null)
		{
			mOffset = mCordy.Root.position - mTrigger.Root.position;
			mCordy.EnableSnapToPlane(false);
			mCordy.Body.interpolation = RigidbodyInterpolation.None;
			mCordy.Rig.Unparent(mTrigger.Root);
		}
	}

	public void FixedUpdateController()
	{
		if (mFreezeCount == 0)
		{
			mCordy.RequestController<CordyFreefall>(true);
		}
		if (mTrigger != null)
		{
			mCordy.Root.position = mTrigger.Root.position + mOffset;
		}
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Body.isKinematic = false;
		mCordy.Body.WakeUp();
		if (mTrigger != null)
		{
			mCordy.Rig.Reparent();
			mCordy.EnableSnapToPlane(true);
			mCordy.ResetPlane();
			mCordy.Body.interpolation = RigidbodyInterpolation.Interpolate;
			mTrigger = null;
		}
	}
}
