using System;
using System.Collections;
using UnityEngine;

public class CordyJump : MonoBehaviour, ICordyController, IBreaker
{
	[Serializable]
	public class Transforms
	{
		public Transform[] transforms;
	}

	public const float ultraJumpForce = 23f;

	public float jumpForce = 14f;

	public float superJumpForce = 18f;

	public float minimumJumpDuration = 0.25f;

	public float airControl = 40f;

	public float airControlMaxSpeed = 8f;

	public float airControlDragStartTime = 0.0625f;

	public float airControlDragFactor = 1f / 32f;

	public float airControlStopFactor = 0.0625f;

	public float verticalMovementSuppression = 0.5f;

	public Transforms[] doubleJumpParticles;

	public Transform[] jumpAssistParticles;

	public Transform[] jumpParticles;

	private Cordy mCordy;

	private float mTick;

	private bool mWantsSuperJump;

	private bool mIsSuperJump;

	private bool mLastJumpWasSuperJump;

	private bool mIsUltraJump;

	private bool mIsLongJump;

	private float mMaxJumpHeight;

	private bool mSkipJumpForce;

	private float mSuperFactor = 1f;

	private int mDoubleJumps;

	private int mJumpAssists;

	private float mPendingExtraVelocity;

	public float breakObjectEnterSpeed = 11.9f;

	public float breakObjectExitSpeed = 9.5f;

	private bool canBreakObject;

	private bool canBreakObjectNow;

	public int DoubleJumps
	{
		get
		{
			return mDoubleJumps;
		}
		set
		{
			mDoubleJumps = value;
		}
	}

	public int JumpAssists
	{
		get
		{
			return mJumpAssists;
		}
		set
		{
			mJumpAssists = value;
		}
	}

	public bool RecentlyDoubleJumped
	{
		get
		{
			return mTick < 0f;
		}
	}

	public bool HasPendingAssist
	{
		get
		{
			return mPendingExtraVelocity > 0f;
		}
		set
		{
			if (!value)
			{
				mPendingExtraVelocity = 0f;
			}
		}
	}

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

	public event Delegates.Action onJump;

	public event Delegates.Action onDoubleJump;

	public event Delegates.Action onJumpAssist;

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
		if (doCheck && !CanEnterController(mCordy.RequestedController))
		{
			return;
		}
		mWantsSuperJump = false;
		if (!mCordy.IsGrounded)
		{
			Vector3 velocity = mCordy.Body.velocity;
			bool flag = velocity.y < 0f && mCordy.GroundDistance < 0.6f;
			bool boosting = mCordy.Boosting;
			bool flag2 = ((mLastJumpWasSuperJump && velocity.y > 3f) || flag) && !boosting;
			if ((flag || ((!flag2) ? mDoubleJumps : mJumpAssists) > 0) && (boosting || mTick > ((!flag2) ? (minimumJumpDuration * 0.5f) : 0f)))
			{
				if (!flag || !mLastJumpWasSuperJump)
				{
					if (flag2)
					{
						mJumpAssists--;
					}
					else
					{
						mDoubleJumps--;
						mJumpAssists = 1;
						mTick = -0.35f;
					}
				}
				if (((!flag2) ? mDoubleJumps : mJumpAssists) >= 0 && !flag)
				{
					mPendingExtraVelocity += 2f * MathUtil.Clamp(3f - velocity.y, -1.5f, 4f);
					velocity.y += 12f + mPendingExtraVelocity;
					if (velocity.y < 10f)
					{
						velocity.y = 10f;
					}
					mPendingExtraVelocity = 0f;
					mCordy.Body.velocity = velocity;
					SuperJump(doCheck, 1f, true);
				}
				else
				{
					mPendingExtraVelocity = 11f;
				}
				PlaySuperJumpAnim(flag2 || boosting);
				if (flag2)
				{
					Transform[] array = jumpAssistParticles;
					foreach (Transform prefab in array)
					{
						SceneHelper.Duplicate(prefab, mCordy.Body.position).parent = mCordy.Root;
					}
				}
				else
				{
					int magneticTouch = (int)Purchase.Inst.MagneticTouch;
					Transform[] transforms = doubleJumpParticles[magneticTouch].transforms;
					foreach (Transform prefab2 in transforms)
					{
						SceneHelper.Duplicate(prefab2, mCordy.Body.position).parent = mCordy.Root;
					}
				}
				if (flag2)
				{
					if (onJumpAssist != null)
					{
						onJumpAssist();
					}
				}
				else if (onDoubleJump != null)
				{
					onDoubleJump();
				}
			}
			else
			{
				mLastJumpWasSuperJump = false;
			}
			return;
		}
		mLastJumpWasSuperJump = false;
		mSkipJumpForce = forceAlreadyApplied;
		if (mCordy.CurrentController is CordyJump && !mSkipJumpForce)
		{
			EnterController(this);
			Transform[] array2 = jumpAssistParticles;
			foreach (Transform prefab3 in array2)
			{
				SceneHelper.Duplicate(prefab3, mCordy.Body.position + new Vector3(0f, 0.25f, 0f)).parent = mCordy.Root;
			}
		}
		else
		{
			mCordy.RequestController<CordyJump>();
		}
		Transform[] array3 = jumpParticles;
		foreach (Transform prefab4 in array3)
		{
			SceneHelper.Duplicate(prefab4, mCordy.Body.position).parent = mCordy.Root;
		}
		if (onJump != null)
		{
			onJump();
		}
	}

	private void PlaySuperJumpAnim(bool extraFlourishes)
	{
		bool flag = MathUtil.Abs(mCordy.inputDirectionAnalog) > 0.2f;
		int num = UnityEngine.Random.Range(mCordy.Boosting ? 2 : 0, extraFlourishes ? 11 : ((!flag) ? 2 : 3));
		if (num == 0)
		{
			mCordy.Rig.Player.BlendTo("superJump");
		}
		if (num == 1)
		{
			mCordy.Rig.Player.BlendTo("jumpSpin4");
		}
		if (num == 2)
		{
			mCordy.Rig.Player.BlendTo((!flag) ? "spin" : ((!(mCordy.inputDirectionAnalog < 0f)) ? "jumpSpin7L" : "jumpSpin7R"));
		}
		if (num == 3)
		{
			mCordy.Rig.Player.BlendTo("jumpSpin5");
		}
		if (num == 4)
		{
			mCordy.Rig.Player.BlendTo("jumpSpin6");
		}
		if (num == 5)
		{
			mCordy.Rig.Player.BlendTo("ultraJump");
		}
		if (num == 6 || num == 7 || num == 8 || num == 9)
		{
			mCordy.Rig.Player.BlendTo("spin");
		}
	}

	public void SuperJump(bool doCheck, float superFactor = 1f, bool forceAlreadyApplied = false, int animRequest = 0)
	{
		if (!doCheck || CanEnterController(mCordy.RequestedController))
		{
			mWantsSuperJump = true;
			mLastJumpWasSuperJump = true;
			mSuperFactor = superFactor;
			mSkipJumpForce = forceAlreadyApplied;
			mCordy.RequestController<CordyJump>(true);
		}
		if (animRequest != 0)
		{
			PlaySuperJumpAnim(animRequest == 2);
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
		if (!mWantsSuperJump)
		{
			mDoubleJumps = 1;
			mJumpAssists = 1;
			mPendingExtraVelocity = 0f;
		}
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
		if (sqrMagnitude < 4f || flag || flag2 || previousController is CordyFreefall || Mathf.Abs(velocity.y) < 2f)
		{
			groundNormal.y = num - velocity.y;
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
			if (sqrMagnitude > 100f && groundNormal.y < 1f)
			{
				groundNormal.y = 1f;
				mIsLongJump = true;
			}
			groundNormal *= num;
		}
		groundNormal.y += mPendingExtraVelocity;
		if (velocity.y + groundNormal.y >= superJumpForce)
		{
			mIsSuperJump = true;
			if (velocity.y + groundNormal.y >= 23f)
			{
				mIsUltraJump = true;
			}
		}
		if (!flag && velocity.y + groundNormal.y >= mCordy.maxVelocityY)
		{
			groundNormal.y = mCordy.maxVelocityY - velocity.y;
		}
		if (mPendingExtraVelocity != 0f)
		{
			if (mSkipJumpForce)
			{
				mCordy.Body.AddForce(new Vector3(0f, mPendingExtraVelocity, 0f), ForceMode.VelocityChange);
			}
			mJumpAssists--;
			mPendingExtraVelocity = 0f;
		}
		if (mSkipJumpForce)
		{
			mSkipJumpForce = false;
		}
		else
		{
			mCordy.Body.AddForce(groundNormal, ForceMode.VelocityChange);
		}
		if (mTick > 0f)
		{
			mTick = 0f;
		}
	}

	public void FixedUpdateController()
	{
		float deltaTime = Time.deltaTime;
		mTick += deltaTime;
		if (mCordy.inputDirection != Cordy.InputDirection.None)
		{
			Vector3 vector = airControl * mCordy.InputVector;
			vector *= deltaTime;
			Vector3 velocity = mCordy.Body.velocity;
			velocity.y = 0f;
			if (mTick > airControlDragStartTime)
			{
				vector -= velocity * Ease.AdjustRate(airControlDragFactor, deltaTime);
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
			force *= deltaTime;
			Vector3 velocity2 = mCordy.Body.velocity;
			velocity2.y = 0f;
			force -= velocity2 * Ease.AdjustRate(airControlStopFactor, deltaTime);
			mCordy.Body.AddForce(force, ForceMode.VelocityChange);
			if (mCordy.TimeSinceGrounded > 0.25f)
			{
				mCordy.TryEdgeSticking();
			}
		}
		if (verticalMovementSuppression > 0f && CordyInput.Inst.inputLockTime <= 0.25f)
		{
			float num = mCordy.Body.velocity.y - mCordy.HiddenVelocity.y;
			if (mCordy.Body.velocity.y > 0f == num > 0f)
			{
				Vector3 position = mCordy.Body.position;
				position.y -= num * verticalMovementSuppression * Time.deltaTime;
				mCordy.Body.position = position;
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
		if (mTick < 0f)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, ManageTickUntilZero());
		}
	}

	private IEnumerator ManageTickUntilZero()
	{
		while (mTick < 0f)
		{
			yield return null;
			if (mCordy.CurrentController is CordyJump)
			{
				yield break;
			}
			mTick += Time.deltaTime;
		}
		mTick = 0f;
	}
}
