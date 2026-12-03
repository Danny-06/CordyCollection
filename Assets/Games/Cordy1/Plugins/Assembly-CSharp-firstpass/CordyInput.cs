using System.Collections.Generic;
using UnityEngine;

public class CordyInput : MonoBehaviour
{
	public float moveTouchAreaPercent = 15f;

	private Cordy mCordy;

	private CordyHang mHang;

	private CordyJump mJump;

	private CordyPull mPull;

	private TouchRef mCurrentTouch;

	private MetagameHelper mMeta;

	private ITouchable mCachedBestTouchTarget;

	private float lastNonzeroSelectionTwist;

	private float prevVerticalAxis;

	public void EnableInput(Dispatcher sender)
	{
		base.enabled = true;
	}

	public void DisableInput(Dispatcher sender)
	{
		base.enabled = false;
		mCurrentTouch = null;
		mCordy.inputDirection = Cordy.InputDirection.None;
	}

	private void OnCordyStarted(Cordy c)
	{
		mMeta = SceneHelper.Find<MetagameHelper>();
		mCordy = c;
		mCordy.RegisterInputModule();
		mHang = mCordy.GetController<CordyHang>();
		mJump = mCordy.GetController<CordyJump>();
		mPull = mCordy.GetController<CordyPull>();
		base.enabled = mMeta == null;
	}

	private void Update()
	{
		mCachedBestTouchTarget = null;
		Cordy.InputDirection inputDirection = Cordy.InputDirection.None;
		bool jumpHeld = false;
		bool actionHeld = false;
		float axisRaw = GameInput.GetAxisRaw("Horizontal");
		inputDirection = ((axisRaw < -0.01f) ? Cordy.InputDirection.Left : ((axisRaw > 0.01f) ? Cordy.InputDirection.Right : Cordy.InputDirection.None));
		if (GameInput.GetButtonDown("Action"))
		{
			if (mCordy.Throw.IsLifting)
			{
				mCordy.Throw.ThrowHeldObject();
				actionHeld = true;
			}
			else if (mPull.IsNearToPullable)
			{
				mCordy.RequestController<CordyPull>();
				actionHeld = true;
			}
			else if (mCordy.GetController<CordyEnterDoor>().HasFocus)
			{
				mCordy.GetController<CordyEnterDoor>().TryEnterDoor(null);
				actionHeld = true;
			}
			else if (!mCordy.Throw.IsShooting)
			{
				ITouchable bestTouchTarget = GetBestTouchTarget(true);
				if (bestTouchTarget != null)
				{
					Outlet outlet = bestTouchTarget as Outlet;
					if (outlet != null)
					{
						mCordy.Throw.ThrowTo(outlet);
					}
					else
					{
						Debug.Log("NYI type of touchable: " + bestTouchTarget);
					}
					actionHeld = true;
				}
				else if (mCordy.Throw.IsSwinging)
				{
					mJump.Jump(true);
					actionHeld = true;
				}
			}
		}
		if (mCordy.CurrentController == mPull && GameInput.GetButtonUp("Action"))
		{
			mCordy.RequestController<CordyWalk>();
		}
		float axisRaw2 = GameInput.GetAxisRaw("Vertical");
		if (mCordy.CurrentController == mHang)
		{
			if (axisRaw2 < -0.01f)
			{
				mHang.MakeChoice(CordyHang.Choice.FallDown);
				actionHeld = true;
			}
			else if (axisRaw2 > 0.01f || GameInput.GetButtonDown("Jump"))
			{
				mHang.MakeChoice(CordyHang.Choice.ClimbUp);
				jumpHeld = true;
			}
		}
		else if (GameInput.GetButtonDown("Jump"))
		{
			mJump.Jump(true);
			jumpHeld = true;
		}
		else if (GameInput.GetButton("Jump"))
		{
			jumpHeld = true;
		}
		else if (axisRaw2 < -0.01f && axisRaw2 < prevVerticalAxis && mCordy.CurrentController is CordySwing)
		{
			((CordySwing)mCordy.CurrentController).Unswing();
		}
		else if (axisRaw2 > 0.01f && mCordy.GetController<CordyEnterDoor>().HasFocus)
		{
			mCordy.GetController<CordyEnterDoor>().TryEnterDoor(null);
			actionHeld = true;
		}
		prevVerticalAxis = axisRaw2;
		mCordy.inputDirection = inputDirection;
		mCordy.JumpHeld = jumpHeld;
		mCordy.ActionHeld = actionHeld;
	}

	private bool OnTouchBegin(TouchRef touch)
	{
		if (!base.enabled)
		{
			return true;
		}
		if (!TryHang(touch))
		{
			if (mCurrentTouch == null)
			{
				float num = touch.position.x / (float)PortScreen.width * 100f;
				if (num <= moveTouchAreaPercent || num >= 100f - moveTouchAreaPercent)
				{
					mCurrentTouch = touch;
					mCurrentTouch.onRelease += OnTouchEnd;
				}
				else
				{
					mJump.Jump(true);
				}
			}
			else
			{
				mJump.Jump(true);
			}
		}
		return false;
	}

	private void OnTouchEnd(TouchRef touch)
	{
		mCordy.inputDirection = Cordy.InputDirection.None;
		mCurrentTouch = null;
	}

	private bool TryHang(TouchRef touch)
	{
		if (mCordy.CurrentController == mHang)
		{
			bool flag = touch.position.x > PortScreen.WorldToScreenPoint(Camera.main, mCordy.Root.position).x;
			if (flag == mHang.IsTriggerFacingRight)
			{
				mHang.MakeChoice(CordyHang.Choice.ClimbUp);
			}
			else
			{
				mHang.MakeChoice(CordyHang.Choice.FallDown);
			}
			return true;
		}
		return false;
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
