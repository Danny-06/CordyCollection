using System;
using System.Collections.Generic;
using UnityEngine;

public class CordyWalk : ReloadableMonoBehaviour, ICordyController
{
	[Serializable]
	public class SlopeBoostParams
	{
		public float maxSpeed = 3f;

		public float multifier = 3f;

		public float liftingMultifier = 6f;
	}

	[Serializable]
	public class ObjstacleCollisionParams
	{
		public float forcePower = 11f;
	}

	private struct SmackParams
	{
		public Vector3 force;

		public ForceMode mode;
	}

	private struct SpeedCap
	{
		public int mCurrentCap;

		public float mTick;
	}

	public float naturalMaxSpeed = 12f;

	public float slopeMaxSpeed = 14f;

	public float breakObjectEnterSpeed = 11.9f;

	public float breakObjectExitSpeed = 9.5f;

	public float liftingDrag = 1f;

	public float unhinderedDrag;

	public float inputDisabledIdleDrag = 6f;

	public float forceXAccelerate = 5f;

	public float forceXDecelerateSlow = 5f;

	public float forceXDecelerateFast = 30f;

	public float forceXDecelerateTurning = 30f;

	public float liftingExtraGravity = 5f;

	public float maxPushBoostSpeed = 9f;

	public float pushBoostFactor = 7f;

	public SlopeBoostParams slopeBoostUp;

	public SlopeBoostParams slopeBoostDown;

	public float boostBlendTime = 2f / 3f;

	public ObjstacleCollisionParams obstacleCollision;

	private Cordy mCordy;

	private CordyFX fx;

	private float mOrigDrag;

	private bool canBreakObjectNow;

	private int breakerDelay;

	private float mBoostTimer;

	private bool mDecelerating;

	private bool mJumpQueued;

	private bool mInstantBoostQueued;

	private int mNotGroundedCount;

	private List<PlaneBody> mNearbyBlocks = new List<PlaneBody>();

	private CordyThrow mThrowState;

	private SmackParams mSmack;

	private SpeedCap mSpeedCap;

	private CordyInput mCordyInput;

	private MoveWithPlatforms mMoveWithPlatforms;

	private bool mInController;

	[NonSerialized]
	public bool controlsStartedUpsideDown;

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Delegates.Action onWalk;

	public bool IsAtBreakSpeed()
	{
		return canBreakObjectNow;
	}

	public bool ComputeIsPushing(float maxMass = float.PositiveInfinity)
	{
		if (mNearbyBlocks.Count == 0 || mCordy.inputDirection == Cordy.InputDirection.None)
		{
			return false;
		}
		Vector3 inputVector = mCordy.InputVector;
		foreach (PlaneBody mNearbyBlock in mNearbyBlocks)
		{
			if (mNearbyBlock != null && mNearbyBlock.Body != null)
			{
				Vector3 rhs = mNearbyBlock.Body.position - mCordy.Body.position;
				if (Vector3.Dot(inputVector, rhs) > 0.01f && mNearbyBlock.Body.mass <= maxMass)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void Smack(Vector3 force, ForceMode mode)
	{
		mSmack.force = force;
		mSmack.mode = mode;
	}

	public bool IsDecelerating()
	{
		return mDecelerating;
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
		mCordyInput = cordy.GetComponent<CordyInput>();
		mMoveWithPlatforms = cordy.GetComponent<MoveWithPlatforms>();
		mThrowState = mCordy.Throw;
		mOrigDrag = mCordy.Body.drag;
		mCordy.Sensor.onEnter += OnSensorEnter;
		mCordy.Sensor.onExit += OnSensorExit;
		mSpeedCap.mCurrentCap = 0;
		mSpeedCap.mTick = 0f;
		fx = mCordy.GetComponent<CordyFX>();
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return mCordy.IsGrounded && !mCordy.Boosting;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	public void EnterController(ICordyController previousController)
	{
		if (onWalk != null)
		{
			onWalk();
		}
		mCordy.Body.useGravity = false;
		breakerDelay = 2;
		canBreakObjectNow = false;
		CordyJump controller = Cordy.Inst.GetController<CordyJump>();
		controller.DoubleJumps = 1;
		controller.JumpAssists = 1;
		mSmack.force = Vector3.zero;
		foreach (PlaneBody mNearbyBlock in mNearbyBlocks)
		{
			Block block = mNearbyBlock as Block;
			if (block != null)
			{
				block.AddPusher();
			}
		}
		mJumpQueued = false;
		if (!(previousController is CordyJump) && !(previousController is CordyFreefall))
		{
			ResetSpeedCap();
		}
		else
		{
			if (mCordy.Body.velocity.y < 3f)
			{
				CordyJump controller2 = mCordy.GetController<CordyJump>();
				if (controller2.HasPendingAssist)
				{
					controller2.HasPendingAssist = false;
					mJumpQueued = true;
				}
			}
			if (fx.bigLandQueued)
			{
				mInstantBoostQueued = true;
			}
		}
		if ((bool)mMoveWithPlatforms)
		{
			mMoveWithPlatforms.Enable();
		}
	}

	public void FixedUpdateController()
	{
		bool flag = false;
		if (mJumpQueued && mCordy.IsGrounded)
		{
			mJumpQueued = false;
			CordyJump controller = mCordy.GetController<CordyJump>();
			controller.Jump(false);
			return;
		}
		bool flag2 = false;
		if (!mCordy.IsGrounded)
		{
			flag2 = true;
		}
		bool flag3 = mCordy.magnetOn;
		if ((bool)mMoveWithPlatforms && mMoveWithPlatforms.IsFrictionless)
		{
			flag3 = false;
		}
		mBoostTimer = Math.Min(mBoostTimer + Time.deltaTime, boostBlendTime);
		Vector3 forward;
		if (mCordy.mIgnorePlaneCount != 0)
		{
			Vector3 rhs = Vector3.Cross(mCordy.GroundNormal, mCordy.Root.forward);
			forward = Vector3.Cross(mCordy.GroundNormal, rhs);
			if (MathUtil.NearZero(forward.sqrMagnitude))
			{
				forward = Vector3.up;
			}
		}
		else
		{
			forward = -mCordy.Root.forward;
		}
		Quaternion quaternion = Quaternion.LookRotation(forward, mCordy.GroundNormal);
		bool flag4 = Vector3.Dot(Vector3.right, quaternion * Vector3.right) < -0.5f;
		if (controlsStartedUpsideDown != flag4 && (mCordy.inputDirection == Cordy.InputDirection.None || mCordy.mIgnorePlaneCount != 0))
		{
			controlsStartedUpsideDown = flag4;
		}
		bool flag5 = false;
		float num = 0f;
		if (!mCordyInput.enabled && mCordy.inputDirection == Cordy.InputDirection.None)
		{
			mCordy.Body.drag = inputDisabledIdleDrag;
		}
		else
		{
			Vector3 velocity = mCordy.Body.velocity;
			bool flag6 = false;
			if (mCordy.inputDirection != Cordy.InputDirection.None)
			{
				flag6 = Vector3.Dot((!controlsStartedUpsideDown) ? velocity : (-velocity), quaternion * mCordy.InputVector) < 0f && velocity.sqrMagnitude > 0.5f;
			}
			bool flag7 = (bool)mThrowState && mThrowState.IsLifting;
			if (flag7)
			{
				mCordy.Body.drag = liftingDrag;
			}
			else
			{
				mCordy.Body.drag = unhinderedDrag;
			}
			if (mCordy.inputDirection == (Cordy.InputDirection)(controlsStartedUpsideDown ? 1 : 2))
			{
				num = ((!flag6) ? (0f - forceXAccelerate) : (0f - forceXDecelerateTurning));
				flag5 = flag6;
			}
			else if (mCordy.inputDirection == (Cordy.InputDirection)((!controlsStartedUpsideDown) ? 1 : 2))
			{
				num = ((!flag6) ? forceXAccelerate : forceXDecelerateTurning);
				flag5 = flag6;
			}
			else
			{
				bool flag8 = Vector3.Dot(velocity, quaternion * mCordy.Root.right) < 0f;
				float num2 = Mathf.Lerp(forceXDecelerateSlow, forceXDecelerateFast, Mathf.InverseLerp(0f, naturalMaxSpeed, velocity.magnitude));
				num = ((!flag8) ? (0f - num2) : num2);
				flag5 = true;
			}
			mDecelerating = flag5;
			if (flag5)
			{
				if (!flag6 || velocity.sqrMagnitude > 25f)
				{
					mBoostTimer = 0f;
				}
				if (velocity.sqrMagnitude < naturalMaxSpeed * naturalMaxSpeed && mCordy.TryEdgeSticking())
				{
					flag2 = false;
				}
			}
			Vector3 vector = Vector3.Cross(mCordy.GroundNormal, mCordy.Root.forward);
			Vector3 vector2 = num * vector;
			vector *= Mathf.Sign(num);
			if (flag7)
			{
				vector2.y -= liftingExtraGravity;
			}
			if (ComputeIsPushing() && velocity.sqrMagnitude < maxPushBoostSpeed)
			{
				vector2 *= Mathf.Lerp(1f, pushBoostFactor, mBoostTimer / boostBlendTime);
			}
			vector2.x *= 2f;
			vector2 *= Time.deltaTime;
			if (flag5 && mCordy.mIgnorePlaneCount != 0)
			{
				vector2.z -= velocity.z;
			}
			Vector3 vector3 = velocity;
			vector3.y = 0f;
			float sqrMagnitude = vector3.sqrMagnitude;
			Vector3 vector4 = vector3 + vector2;
			vector4.y = 0f;
			float sqrMagnitude2 = vector4.sqrMagnitude;
			if (sqrMagnitude2 > sqrMagnitude && sqrMagnitude2 > naturalMaxSpeed * naturalMaxSpeed)
			{
				if (sqrMagnitude <= naturalMaxSpeed * naturalMaxSpeed)
				{
					Vector3 vector5 = vector3.normalized * naturalMaxSpeed - vector3;
					vector2.x = vector5.x;
					vector2.z = vector5.z;
				}
				else
				{
					vector2.x = 0f;
					vector2.z = 0f;
				}
			}
			if (!flag3)
			{
				float num3 = Mathf.Clamp01(Mathf.InverseLerp(-0.5f, 0.5f, vector.y));
				float num4 = Mathf.Lerp(slopeBoostDown.maxSpeed, slopeBoostUp.maxSpeed, num3);
				float sqrMagnitude3 = velocity.sqrMagnitude;
				num4 = slopeBoostUp.maxSpeed;
				if (sqrMagnitude3 < num4 * num4)
				{
					float num5 = Vector3.Dot(mCordy.GroundNormal, Vector3.up);
					float to = ((!(num3 < 0.5f)) ? Mathf.Lerp(1f, (!flag7) ? slopeBoostUp.multifier : slopeBoostUp.liftingMultifier, (num3 - 0.5f) * 2f) : Mathf.Lerp((!flag7) ? slopeBoostDown.multifier : slopeBoostDown.liftingMultifier, 1f, num3 * 2f));
					float t = mBoostTimer / boostBlendTime;
					vector2 = vector2 * (num5 * num5) * Mathf.Lerp(1f, to, t);
				}
			}
			Vector3 vector6 = vector3 + vector2;
			vector6.y = 0f;
			float sqrMagnitude4 = vector6.sqrMagnitude;
			if (sqrMagnitude4 > sqrMagnitude && sqrMagnitude4 > slopeMaxSpeed * slopeMaxSpeed)
			{
				if (sqrMagnitude <= slopeMaxSpeed * slopeMaxSpeed)
				{
					Vector3 vector7 = vector3.normalized * slopeMaxSpeed - vector3;
					vector2.x = vector7.x;
					vector2.z = vector7.z;
				}
				else
				{
					vector2.x = 0f;
					vector2.z = 0f;
				}
			}
			if (flag5)
			{
				Vector3 vector8 = vector2 * Vector3.Dot(velocity, vector2);
				if (Vector3.Dot(vector8, vector8 + vector2) <= 0.01f)
				{
					vector2 = -velocity;
					flag = true;
				}
			}
			if (mInstantBoostQueued)
			{
				if (!flag5)
				{
					vector2 *= 8f;
				}
				if (breakerDelay == 0)
				{
					mInstantBoostQueued = false;
				}
			}
			if (mCordy.IsGrounded)
			{
				if (flag3)
				{
					Vector3 force = -mCordy.GroundNormal * Physics.gravity.magnitude;
					mCordy.Body.AddForce(force, ForceMode.Force);
				}
				else
				{
					float t2 = (flag3 ? 1f : ((!flag5) ? 0.1f : 0f));
					Vector3 gravity = Physics.gravity;
					Vector3 to2 = Quaternion.FromToRotation(Vector3.up, mCordy.GroundNormal) * Physics.gravity;
					Vector3 force2 = MathUtil.Lerp(gravity, to2, t2);
					mCordy.Body.AddForce(force2, ForceMode.Force);
					Vector3 normalized = force2.normalized;
					vector2 -= normalized * Vector3.Dot(vector2, normalized);
				}
				vector2 -= mCordy.GroundNormal * Vector3.Dot(velocity, mCordy.GroundNormal);
			}
			mCordy.Body.AddForce(vector2, ForceMode.VelocityChange);
			if (!flag && !flag5 && Vector3.Dot(mCordy.GetStoredVelocity(), vector2) > -0.01f)
			{
				mCordy.AutoStoreRestoreVelocity(0.5f, mCordy.GroundNormal);
			}
			else
			{
				mCordy.StoreVelocity(Vector3.zero);
			}
		}
		if (breakerDelay == 0)
		{
			float sqrMagnitude5 = mCordy.Body.velocity.sqrMagnitude;
			if (canBreakObjectNow)
			{
				if (sqrMagnitude5 < breakObjectExitSpeed * breakObjectExitSpeed)
				{
					canBreakObjectNow = false;
				}
			}
			else if (sqrMagnitude5 >= breakObjectEnterSpeed * breakObjectEnterSpeed && mCordy.TimeSinceAirborne > 0.3f)
			{
				canBreakObjectNow = true;
			}
			mCordy.minWallStickSpeed = (flag3 ? 0f : (flag5 ? CharacterBody.kDefaultMinWallStickSpeed : ((!(mCordy.GroundNormal.y > -0.25f)) ? 4f : 2f)));
		}
		else
		{
			breakerDelay--;
		}
		if (!flag3 && mCordy.GroundNormal.y <= 0.35f && (mCordy.GroundNormal.y <= -0.0001f || mCordy.Body.velocity.y < 0f))
		{
			flag2 = true;
			mCordy.GroundNormal = Vector3.up;
			if (MathUtil.Abs(num) > 0.01f)
			{
				Vector3 vector9 = Vector3.Cross(Vector3.up, mCordy.Root.forward);
				Vector3 to3 = vector9 * (mCordy.Body.velocity.magnitude * Mathf.Sign(num));
				mCordy.Body.velocity = Vector3.Slerp(mCordy.Body.velocity, to3, 0.6f);
			}
		}
		if (mSmack.force.sqrMagnitude > 1E-05f)
		{
			mCordy.Body.isKinematic = false;
			mCordy.Body.WakeUp();
			mCordy.Body.AddForce(mSmack.force, mSmack.mode);
			mSmack.force = Vector3.zero;
			flag = false;
		}
		if ((!flag || mCordy.Body.isKinematic) && !flag && mCordy.Body.isKinematic)
		{
			mCordy.Body.isKinematic = false;
			mCordy.Body.WakeUp();
		}
		if (fx.moveSpeed >= 0.5f || mCordy.GroundNormal.y < 0.93f)
		{
			mCordy.Rig.SetRotorTarget(Vector3.zero, Quaternion.Inverse(quaternion));
		}
		else
		{
			mCordy.Rig.ResetRotorTarget();
		}
		if (flag2)
		{
			mCordy.RequestController<CordyFreefall>();
		}
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Rig.ResetRotorTarget();
		mCordy.Body.drag = mOrigDrag;
		mCordy.Body.useGravity = true;
		if (mCordy.Body.isKinematic)
		{
			mCordy.Body.isKinematic = false;
		}
		mCordy.StoreVelocity(Vector3.zero);
		mCordy.minWallStickSpeed = CharacterBody.kDefaultMinWallStickSpeed;
		foreach (PlaneBody mNearbyBlock in mNearbyBlocks)
		{
			Block block = mNearbyBlock as Block;
			if (block != null)
			{
				block.RemovePusher();
			}
		}
		if ((bool)mMoveWithPlatforms)
		{
			mMoveWithPlatforms.Disable();
		}
		controlsStartedUpsideDown = false;
	}

	private void OnSensorEnter(Collider c)
	{
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (!(attachedRigidbody != null) || attachedRigidbody.isKinematic)
		{
			return;
		}
		Block component = c.GetComponent<Block>();
		if ((bool)component)
		{
			mNearbyBlocks.Add(component);
			if (this == mCordy.CurrentController)
			{
				component.AddPusher();
			}
		}
		else
		{
			Ball component2 = attachedRigidbody.GetComponent<Ball>();
			if ((bool)component2)
			{
				mNearbyBlocks.Add(component2);
			}
		}
	}

	private void OnSensorExit(Collider c)
	{
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (!(attachedRigidbody != null))
		{
			return;
		}
		Block component = c.GetComponent<Block>();
		if ((bool)component)
		{
			mNearbyBlocks.Remove(component);
			if (this == mCordy.CurrentController)
			{
				component.RemovePusher();
			}
		}
		else
		{
			Ball component2 = attachedRigidbody.GetComponent<Ball>();
			if ((bool)component2)
			{
				mNearbyBlocks.Remove(component2);
			}
		}
	}

	private void ResetSpeedCap()
	{
		mSpeedCap.mCurrentCap = 0;
		mSpeedCap.mTick = 0f;
	}

	public void StickToWalls(Dispatcher sender)
	{
		mCordy.magnetOn = true;
	}

	public void UnstickFromWalls(Dispatcher sender)
	{
		mCordy.magnetOn = false;
	}
}
