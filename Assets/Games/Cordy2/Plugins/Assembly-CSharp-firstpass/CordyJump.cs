using System;
using System.Collections;
using UnityEngine;

public class CordyJump : ReloadableMonoBehaviour, ICordyController
{
	public const float ultraJumpForce = 23f;

	private const float walkOffLeewayTime = 0.175f;

	public float jumpForce = 14f;

	public float superJumpForce = 18f;

	public float doubleJumpPeak = 10f;

	public float minimumJumpDuration = 0.25f;

	public float airControl = 40f;

	public float airControlMaxSpeed = 8f;

	public float airControlDragStartTime = 0.0625f;

	public float airControlDragFactor = 1f / 32f;

	public float airControlStopFactor = 0.0625f;

	public Transform[] doubleJumpParticles;

	public Transform[] jumpAssistParticles;

	private Cordy mCordy;

	private float mTick;

	private bool mWantsSuperJump;

	private bool mIsSuperJump;

	private bool mLastJumpWasSuperJump;

	private bool mIsUltraJump;

	private bool mIsLongJump;

	private bool mLandBoost;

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

	private bool justBrokeObject;

	private float prevYVel;

	[NonSerialized]
	public bool landAnimHack;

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

	public bool LandBoost
	{
		get
		{
			return mLandBoost;
		}
		set
		{
			mLandBoost = value;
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

	public void Jump(bool doCheck, bool forceAlreadyApplied = false)
	{
		if (mCordy.copterOn || (doCheck && !CanEnterController(mCordy.RequestedController)))
		{
			return;
		}
		mWantsSuperJump = false;
		if (!mCordy.IsGrounded && (mCordy.TimeSinceGrounded >= 17f / 120f || mCordy.CurrentController is CordyJump) && !mCordy.Throw.IsSwinging)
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
						mTick = -0.425f;
						if (mIsLongJump)
						{
							mLandBoost = false;
						}
					}
				}
				if (((!flag2) ? mDoubleJumps : mJumpAssists) >= 0 && !flag)
				{
					float num = (velocity.y - jumpForce) / Physics.gravity.y;
					float num2 = (jumpForce + 0.5f * Physics.gravity.y * num) * num;
					float num3 = Mathf.Sqrt((num2 - doubleJumpPeak) * 2f * Physics.gravity.y) - velocity.y;
					velocity.y += num3 + mPendingExtraVelocity;
					mPendingExtraVelocity = 0f;
					if (!mCordy.Body.isKinematic)
					{
						mCordy.Body.velocity = velocity;
					}
					SuperJump(doCheck, 1f, true);
				}
				else
				{
					mPendingExtraVelocity = 8.642857f;
				}
				PlaySuperJumpAnim(flag2 || boosting, mCordy.Boosting);
				Transform[] array = ((!flag2) ? doubleJumpParticles : jumpAssistParticles);
				foreach (Transform prefab in array)
				{
					SceneHelper.Duplicate(prefab, mCordy.Body.position).parent = mCordy.Root;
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
			foreach (Transform prefab2 in array2)
			{
				SceneHelper.Duplicate(prefab2, mCordy.Body.position + new Vector3(0f, 0.25f, 0f)).parent = mCordy.Root;
			}
		}
		else
		{
			mCordy.RequestController<CordyJump>();
		}
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.jump, mCordy.GroundedGroundPosition);
		}
		if (onJump != null)
		{
			onJump();
		}
	}

	public void PlaySuperJumpAnim(bool extraFlourishes, bool robotAttached)
	{
		bool flag = MathUtil.Abs(mCordy.inputDirectionAnalog) > 0.2f;
		int num = UnityEngine.Random.Range(robotAttached ? 2 : 0, extraFlourishes ? 11 : ((!flag) ? 2 : 3));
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
			PlaySuperJumpAnim(animRequest == 2, mCordy.Boosting);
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
		return (mCordy.IsGrounded || mCordy.TimeSinceGrounded < 0.175f || mCordy.CurrentController is CordySwing) && !(mCordy.CurrentController is CordyStunned) && !(mCordy.CurrentController is CordyFreezed);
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
		justBrokeObject = false;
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
		canBreakObjectNow = canBreakObject;
		if (sqrMagnitude < 4f || flag || previousController is CordyFreefall || Mathf.Abs(velocity.y) < 2f)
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
				mLandBoost = true;
			}
			groundNormal *= num;
		}
		groundNormal.y += mPendingExtraVelocity;
		if (velocity.y + groundNormal.y >= superJumpForce)
		{
			mIsLongJump = false;
			mIsSuperJump = true;
			if (velocity.y + groundNormal.y >= 23f)
			{
				mIsUltraJump = true;
			}
			if (!flag && previousController is CordyWalk)
			{
				mLandBoost = true;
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
			if (mCordy.Body.velocity.y < 0f)
			{
				groundNormal.y -= mCordy.Body.velocity.y;
			}
			mCordy.Body.AddForce(groundNormal, ForceMode.VelocityChange);
		}
		if (mTick > 0f)
		{
			mTick = 0f;
		}
		mCordy.Rig.SetRotorBlend(0.9f);
		prevYVel = mCordy.Body.velocity.y;
		landAnimHack = false;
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
			float y = velocity.y;
			velocity.y = 0f;
			if (mTick > airControlDragStartTime)
			{
				Vector3 vector2 = velocity * Ease.AdjustRate(airControlDragFactor, deltaTime);
				vector -= vector2;
			}
			float num = airControlMaxSpeed;
			if (mIsLongJump)
			{
				num *= MathUtil.RescaleClamped(y, -8f, 8f, 2.8f, 1.5f);
			}
			float sqrMagnitude = velocity.sqrMagnitude;
			float sqrMagnitude2 = (velocity + vector).sqrMagnitude;
			if (sqrMagnitude2 > sqrMagnitude && sqrMagnitude2 > num * num)
			{
				vector = ((!(sqrMagnitude <= num * num)) ? Vector3.zero : (velocity.normalized * num - velocity));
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
		float sqrMagnitude3 = mCordy.Body.velocity.sqrMagnitude;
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
		if (justBrokeObject)
		{
			mCordy.RestoreVelocity();
			justBrokeObject = false;
		}
		else
		{
			mCordy.StoreVelocity();
		}
		mMaxJumpHeight = Mathf.Max(mMaxJumpHeight, mCordy.Body.position.y);
		if (mTick > minimumJumpDuration)
		{
			if (mCordy.IsGrounded)
			{
				mCordy.RequestController<CordyFreefall>();
			}
			else if (mCordy.Body.velocity.y <= 0f)
			{
				mCordy.RequestController<CordyFreefall>();
			}
		}
		float y2 = mCordy.Body.velocity.y;
		if ((y2 <= 3f && prevYVel > 3f) || (y2 > 0f && prevYVel <= 0f))
		{
			int layerMask = -285219077;
			Ray ray = new Ray(mCordy.Body.position + new Vector3(0f, 1.2f, 0f), new Vector3(0f, -1f, 0f));
			RaycastHit hitInfo;
			if (PhysicsHelper.Raycast(ref ray, out hitInfo, 0.7f, layerMask))
			{
				Ray ray2 = new Ray(mCordy.Body.position + new Vector3(0f, 0.5f, 0f), new Vector3(0f, 1f, 0f));
				RaycastHit hitInfo2;
				if (!PhysicsHelper.Raycast(ref ray2, out hitInfo2, 0.7f, layerMask))
				{
					mCordy.Body.velocity += new Vector3(0f, 4f, 0f);
					y2 = mCordy.Body.velocity.y;
					landAnimHack = true;
				}
				else
				{
					mCordy.RequestController<CordyFreefall>();
				}
			}
		}
		prevYVel = y2;
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Rig.ResetRotorBlend();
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

	public void RenewDoubleJump()
	{
		mDoubleJumps = 1;
		mTick = MathUtil.Max(mTick, minimumJumpDuration + 0.0001f);
	}
}
