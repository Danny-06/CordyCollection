using System;
using System.Collections.Generic;
using UnityEngine;

public class CordyWalk : MonoBehaviour, ICordyController, IBreaker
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

	public float storedVelocityRestoreThreshold = 0.5f;

	public SlopeBoostParams slopeBoostUp;

	public SlopeBoostParams slopeBoostDown;

	public float boostBlendTime = 2f / 3f;

	public ObjstacleCollisionParams obstacleCollision;

	private Cordy mCordy;

	private float mOrigDrag;

	private bool canBreakObjectNow;

	private float mBoostTimer;

	private Vector3 mStoredVelocity = Vector3.zero;

	private bool mDecelerating;

	private bool mJumpQueued;

	private List<PlaneBody> mNearbyBlocks = new List<PlaneBody>();

	private CordyThrow mThrowState;

	private SmackParams mSmack;

	private SpeedCap mSpeedCap;

	private CordyInput mCordyInput;

	private MoveWithPlatforms mMoveWithPlatforms;

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Delegates.Action onWalk;

	bool IBreaker.CanBreak(Vector3? breakPos)
	{
		if (mCordy.CurrentController == this && canBreakObjectNow)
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
		return false;
	}

	void IBreaker.OnBreak()
	{
	}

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
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return ((mCordy.IsGrounded && mCordy.Body.velocity.y < 1f) || (mCordy.GroundDistance < 0.4f && mCordy.Body.velocity.y < 0f)) && !mCordy.Boosting;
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
		CordyJump component = Cordy.Inst.GetComponent<CordyJump>();
		component.DoubleJumps = 1;
		component.JumpAssists = 1;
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
		else if (mCordy.Body.velocity.y < 3f)
		{
			CordyJump controller = mCordy.GetController<CordyJump>();
			if (controller.HasPendingAssist)
			{
				controller.HasPendingAssist = false;
				mJumpQueued = true;
			}
		}
		if (mMoveWithPlatforms != null)
		{
			mMoveWithPlatforms.Enable();
		}
	}

	public void FixedUpdateController()
	{
		bool flag = false;
		bool flag2 = false;
		if (mJumpQueued && mCordy.IsGrounded)
		{
			mJumpQueued = false;
			CordyJump controller = mCordy.GetController<CordyJump>();
			controller.Jump(false);
			return;
		}
		bool flag3 = false;
		if (mCordy.GroundDistance * mCordy.GroundNormal.y > 0.25f)
		{
			flag3 = true;
		}
		mBoostTimer = Math.Min(mBoostTimer + Time.deltaTime, boostBlendTime);
		bool flag4 = false;
		if (!flag2)
		{
			if (!mCordyInput.enabled && mCordy.inputDirection == Cordy.InputDirection.None)
			{
				mCordy.Body.drag = inputDisabledIdleDrag;
			}
			else
			{
				Vector3 velocity = mCordy.Body.velocity;
				bool flag5 = false;
				if (mCordy.inputDirection != Cordy.InputDirection.None)
				{
					flag5 = Vector3.Dot(velocity, mCordy.InputVector) < 0f && velocity.sqrMagnitude > 0.5f;
				}
				bool flag6 = (bool)mThrowState && mThrowState.IsLifting;
				if (flag6)
				{
					mCordy.Body.drag = liftingDrag;
				}
				else
				{
					mCordy.Body.drag = unhinderedDrag;
				}
				float num;
				if (mCordy.inputDirection == Cordy.InputDirection.Right)
				{
					num = ((!flag5) ? (0f - forceXAccelerate) : (0f - forceXDecelerateTurning));
					flag4 = flag5;
				}
				else if (mCordy.inputDirection == Cordy.InputDirection.Left)
				{
					num = ((!flag5) ? forceXAccelerate : forceXDecelerateTurning);
					flag4 = flag5;
				}
				else
				{
					bool flag7 = Vector3.Dot(velocity, mCordy.Root.right) < 0f;
					float num2 = Mathf.Lerp(forceXDecelerateSlow, forceXDecelerateFast, Mathf.InverseLerp(0f, naturalMaxSpeed, velocity.magnitude));
					num = ((!flag7) ? (0f - num2) : num2);
					flag4 = true;
				}
				mDecelerating = flag4;
				if (flag4)
				{
					if (!flag5 || velocity.sqrMagnitude > 25f)
					{
						mBoostTimer = 0f;
					}
					if (velocity.sqrMagnitude < naturalMaxSpeed * naturalMaxSpeed && mCordy.TryEdgeSticking())
					{
						flag3 = false;
					}
				}
				Vector3 vector = Vector3.Cross(mCordy.GroundNormal, mCordy.Root.forward);
				Vector3 vector2 = num * vector;
				vector *= Mathf.Sign(num);
				if (flag6)
				{
					vector2.y -= liftingExtraGravity;
				}
				if (ComputeIsPushing() && velocity.sqrMagnitude < maxPushBoostSpeed)
				{
					vector2 *= Mathf.Lerp(1f, pushBoostFactor, mBoostTimer / boostBlendTime);
				}
				vector2 *= Time.deltaTime;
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
				float num3 = Mathf.Clamp01(Mathf.InverseLerp(-0.5f, 0.5f, vector.y));
				float num4 = Mathf.Lerp(slopeBoostDown.maxSpeed, slopeBoostUp.maxSpeed, num3);
				float sqrMagnitude3 = velocity.sqrMagnitude;
				num4 = slopeBoostUp.maxSpeed;
				if (sqrMagnitude3 < num4 * num4)
				{
					float num5 = Vector3.Dot(mCordy.GroundNormal, Vector3.up);
					float to = ((!(num3 < 0.5f)) ? Mathf.Lerp(1f, (!flag6) ? slopeBoostUp.multifier : slopeBoostUp.liftingMultifier, (num3 - 0.5f) * 2f) : Mathf.Lerp((!flag6) ? slopeBoostDown.multifier : slopeBoostDown.liftingMultifier, 1f, num3 * 2f));
					float t = mBoostTimer / boostBlendTime;
					vector2 = vector2 * (num5 * num5 + 1f) * Mathf.Lerp(1f, to, t);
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
				if (flag4 && Vector3.Dot(velocity, velocity + vector2) <= 0.01f)
				{
					vector2 = -velocity - Physics.gravity * Time.deltaTime;
					flag = true;
				}
				mCordy.Body.AddForce(vector2, ForceMode.VelocityChange);
			}
		}
		if (!flag && !flag4)
		{
			Vector3 velocity2 = mCordy.Body.velocity;
			Vector3 vector8 = velocity2;
			vector8.y = 0f;
			float sqrMagnitude5 = vector8.sqrMagnitude;
			Vector3 vector9 = mStoredVelocity;
			vector9.y = 0f;
			float sqrMagnitude6 = vector9.sqrMagnitude;
			if (sqrMagnitude5 > sqrMagnitude6)
			{
				mStoredVelocity = velocity2;
			}
			else if (sqrMagnitude5 < sqrMagnitude6 * storedVelocityRestoreThreshold * storedVelocityRestoreThreshold)
			{
				mCordy.Body.AddForce(mStoredVelocity - velocity2, ForceMode.VelocityChange);
				mStoredVelocity = Vector3.zero;
			}
			else
			{
				mStoredVelocity = velocity2;
			}
		}
		else
		{
			mStoredVelocity = Vector3.zero;
		}
		Vector3 velocity3 = mCordy.Body.velocity;
		velocity3.y = 0f;
		float sqrMagnitude7 = velocity3.sqrMagnitude;
		if (canBreakObjectNow)
		{
			if (sqrMagnitude7 < breakObjectExitSpeed * breakObjectExitSpeed)
			{
				canBreakObjectNow = false;
			}
		}
		else if (sqrMagnitude7 >= breakObjectEnterSpeed * breakObjectEnterSpeed)
		{
			canBreakObjectNow = true;
		}
		if (flag2)
		{
			flag = false;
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
		if (flag3)
		{
			mCordy.RequestController<CordyFreefall>();
		}
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Body.drag = mOrigDrag;
		if (mCordy.Body.isKinematic)
		{
			mCordy.Body.isKinematic = false;
		}
		mStoredVelocity = Vector3.zero;
		foreach (PlaneBody mNearbyBlock in mNearbyBlocks)
		{
			Block block = mNearbyBlock as Block;
			if (block != null)
			{
				block.RemovePusher();
			}
		}
		if (mMoveWithPlatforms != null)
		{
			mMoveWithPlatforms.Disable();
		}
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
}
