using System;
using UnityEngine;

public class CordyJump : MonoBehaviour, ICordyController, IBreaker
{
	public const float ultraJumpForce = 24f;

	public float jumpForce = 14f;

	public float superJumpForce = 18f;

	public float minimumJumpDuration = 0.25f;

	public float airControl = 40f;

	public float airControlMaxSpeed = 8f;

	public float airControlDragStartTime = 0.0625f;

	public float airControlDragFactor = 1f / 32f;

	public float airControlStopFactor = 0.0625f;

	private Cordy mCordy;

	private float mTick;

	private bool mWantsSuperJump;

	private bool mIsSuperJump;

	private bool mIsUltraJump;

	private bool mIsLongJump;

	private float mMaxJumpHeight;

	private bool mSkipJumpForce;

	private float mSuperFactor = 1f;

	public float breakObjectEnterSpeed = 11.9f;

	public float breakObjectExitSpeed = 9.5f;

	private bool canBreakObject;

	private bool canBreakObjectNow;

	public bool IsUltra
	{
		get
		{
			return mIsUltraJump;
		}
	}

	public bool IsSuper
	{
		get
		{
			return mIsSuperJump;
		}
	}

	public bool IsLong
	{
		get
		{
			return mIsLongJump;
		}
	}

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Action onJump;

	bool IBreaker.CanBreak(Vector3? breakPos)
	{
		if (mCordy.CurrentController == this)
		{
			if (!canBreakObject)
			{
				return false;
			}
			if (mIsSuperJump)
			{
				return true;
			}
			if (canBreakObjectNow)
			{
				if (!breakPos.HasValue)
				{
					return true;
				}
				Vector3 value = breakPos.Value;
				if (mCordy.transform.position.y <= value.y + 0.37f)
				{
					return true;
				}
			}
		}
		return false;
	}

	void IBreaker.OnBreak()
	{
	}

	public void Jump(bool doCheck, bool forceAlreadyApplied = false)
	{
		if (!doCheck || CanEnterController(mCordy.RequestedController))
		{
			mWantsSuperJump = false;
			mSkipJumpForce = forceAlreadyApplied;
			mCordy.RequestController<CordyJump>();
			if (onJump != null)
			{
				onJump();
			}
		}
	}

	public void SuperJump(bool doCheck, float superFactor = 1f, bool forceAlreadyApplied = false)
	{
		if (!doCheck || CanEnterController(mCordy.RequestedController))
		{
			mWantsSuperJump = true;
			mSuperFactor = superFactor;
			mSkipJumpForce = forceAlreadyApplied;
			mCordy.RequestController<CordyJump>(true);
		}
	}

	public float GetMaxJumpHeight()
	{
		return mMaxJumpHeight;
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return (mCordy.IsGrounded || mCordy.TimeSinceGrounded < 0.1f || mCordy.CurrentController is CordySwing) && !(mCordy.CurrentController is CordyStunned) && !(mCordy.CurrentController is CordyFreezed);
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	public void EnterController(ICordyController previousController)
	{
		bool flag = mWantsSuperJump;
		mIsSuperJump = mWantsSuperJump;
		mIsUltraJump = false;
		mWantsSuperJump = false;
		mIsLongJump = false;
		mMaxJumpHeight = mCordy.Body.position.y;
		float num = ((!mIsSuperJump) ? jumpForce : (superJumpForce * mSuperFactor));
		mSuperFactor = 1f;
		Vector3 groundNormal = mCordy.GroundNormal;
		Vector3 velocity = mCordy.Body.velocity;
		float sqrMagnitude = velocity.sqrMagnitude;
		if (previousController is CordyWalk)
		{
			canBreakObject = ((CordyWalk)previousController).IsAtBreakSpeed();
		}
		else
		{
			Vector3 vector = velocity;
			vector.y = 0f;
			float sqrMagnitude2 = vector.sqrMagnitude;
			canBreakObject = sqrMagnitude2 >= breakObjectEnterSpeed * breakObjectEnterSpeed;
		}
		bool flag2 = mCordy.GroundBody != null && !mCordy.GroundBody.isKinematic;
		bool flag3 = sqrMagnitude < 4f;
		bool flag4 = true;
		bool flag5 = false;
		if (flag3 || flag || flag2 || previousController is CordyFreefall || Mathf.Abs(velocity.y) < 2f)
		{
			groundNormal.y = num - velocity.y;
			flag4 = false;
		}
		else
		{
			if (velocity.x > 0f != groundNormal.x > 0f)
			{
				groundNormal.x *= 0.5f;
			}
			if (velocity.z > 0f != groundNormal.z > 0f)
			{
				groundNormal.z *= 0.5f;
			}
			if (groundNormal.y < 1f)
			{
				if (sqrMagnitude > 100f)
				{
					mIsLongJump = true;
					groundNormal.y = 1f;
					flag4 = false;
				}
				else
				{
					flag5 = true;
				}
			}
			groundNormal *= num;
		}
		if (velocity.y + groundNormal.y >= superJumpForce)
		{
			mIsSuperJump = true;
			if (velocity.y + groundNormal.y >= 24f && UnityEngine.Random.value < 0.5f)
			{
				mIsUltraJump = true;
			}
		}
		if (!mSkipJumpForce && (flag5 || (flag4 && (!(previousController is CordyWalk) || Time.time - ((CordyWalk)previousController).stateEnterTime < 0.1f))) && velocity.y < 0f)
		{
			groundNormal.y -= velocity.y;
		}
		if (!flag && velocity.y + groundNormal.y >= mCordy.maxVelocityY)
		{
			groundNormal.y = mCordy.maxVelocityY - velocity.y;
		}
		if (mSkipJumpForce)
		{
			mSkipJumpForce = false;
		}
		else
		{
			mCordy.Body.AddForce(groundNormal, ForceMode.VelocityChange);
		}
		mTick = 0f;
	}

	public void FixedUpdateController()
	{
		float fixedDeltaTime = Time.fixedDeltaTime;
		mTick += fixedDeltaTime;
		if (mCordy.inputDirection != Cordy.InputDirection.None)
		{
			Vector3 vector = airControl * mCordy.InputVector;
			vector *= fixedDeltaTime;
			Vector3 velocity = mCordy.Body.velocity;
			velocity.y = 0f;
			if (mTick > airControlDragStartTime)
			{
				vector -= velocity * Ease.AdjustRate(airControlDragFactor, fixedDeltaTime);
			}
			float sqrMagnitude = velocity.sqrMagnitude;
			float sqrMagnitude2 = (velocity + vector).sqrMagnitude;
			if (sqrMagnitude2 > sqrMagnitude && sqrMagnitude2 > airControlMaxSpeed * airControlMaxSpeed)
			{
				vector = ((!(sqrMagnitude <= airControlMaxSpeed * airControlMaxSpeed)) ? Vector3.zero : (velocity.normalized * airControlMaxSpeed - velocity));
			}
			mCordy.Body.AddForce(vector, ForceMode.VelocityChange);
		}
		else
		{
			Vector3 force = airControl * mCordy.InputVector;
			force *= fixedDeltaTime;
			Vector3 velocity2 = mCordy.Body.velocity;
			velocity2.y = 0f;
			force -= velocity2 * Ease.AdjustRate(airControlStopFactor, fixedDeltaTime);
			mCordy.Body.AddForce(force, ForceMode.VelocityChange);
			if (mCordy.TimeSinceGrounded > 0.25f)
			{
				mCordy.TryEdgeSticking();
			}
		}
		Vector3 velocity3 = mCordy.Body.velocity;
		velocity3.y = 0f;
		float sqrMagnitude3 = velocity3.sqrMagnitude;
		if (canBreakObjectNow)
		{
			if (sqrMagnitude3 < breakObjectExitSpeed * breakObjectExitSpeed)
			{
				canBreakObjectNow = false;
			}
		}
		else if (sqrMagnitude3 >= breakObjectEnterSpeed * breakObjectEnterSpeed)
		{
			canBreakObjectNow = true;
		}
		mMaxJumpHeight = Mathf.Max(mMaxJumpHeight, mCordy.Body.position.y);
		if (mTick > minimumJumpDuration)
		{
			if (mCordy.IsGrounded)
			{
				mCordy.RequestController<CordyWalk>();
			}
			else if (mCordy.Body.velocity.y <= 0f)
			{
				mCordy.RequestController<CordyFreefall>();
			}
		}
	}

	public void LeaveController(ICordyController nextController)
	{
	}
}
