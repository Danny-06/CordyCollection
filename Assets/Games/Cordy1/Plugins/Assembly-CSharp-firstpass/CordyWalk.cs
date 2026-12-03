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

	[NonSerialized]
	public float stateEnterTime;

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

	private HashSet<Barrel> mNearbyBarrels = new HashSet<Barrel>();

	private HashSet<PlaneBody> mNearbyBlocks = new HashSet<PlaneBody>();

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

	public event Action onWalk;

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
		return mCordy.IsGrounded || mCordy.GroundDistance < 0.4f;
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
		mSmack.force = Vector3.zero;
		stateEnterTime = Time.time;
		foreach (PlaneBody mNearbyBlock in mNearbyBlocks)
		{
			Block block = mNearbyBlock as Block;
			if (block != null)
			{
				block.AddPusher();
			}
		}
		if (!(previousController is CordyJump) && !(previousController is CordyFreefall))
		{
			ResetSpeedCap();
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
		if (mNearbyBarrels.Count != 0)
		{
			foreach (Barrel mNearbyBarrel in mNearbyBarrels)
			{
				Vector3 velocity = mNearbyBarrel.Velocity;
				Vector3 normal = mNearbyBarrel.GetPlane().normal;
				Vector3 normal2 = mCordy.GetPlane().normal;
				Quaternion quaternion = Quaternion.FromToRotation(normal, normal2);
				velocity = quaternion * velocity;
				mCordy.Body.AddForce(velocity * obstacleCollision.forcePower, ForceMode.Force);
				flag2 = true;
			}
		}
		bool flag3 = false;
		if (mCordy.GroundDistance * mCordy.GroundNormal.y > 0.25f)
		{
			flag3 = true;
		}
		mBoostTimer = Math.Min(mBoostTimer + Time.fixedDeltaTime, boostBlendTime);
		bool flag4 = false;
		if (!flag2)
		{
			if (!mCordyInput.enabled && mCordy.inputDirection == Cordy.InputDirection.None)
			{
				mCordy.Body.drag = inputDisabledIdleDrag;
			}
			else
			{
				Vector3 velocity2 = mCordy.Body.velocity;
				bool flag5 = false;
				if (mCordy.inputDirection != Cordy.InputDirection.None)
				{
					flag5 = Vector3.Dot(velocity2, mCordy.InputVector) < 0f && velocity2.sqrMagnitude > 0.5f;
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
					bool flag7 = Vector3.Dot(velocity2, mCordy.Root.right) < 0f;
					float num2 = Mathf.Lerp(forceXDecelerateSlow, forceXDecelerateFast, Mathf.InverseLerp(0f, naturalMaxSpeed, velocity2.magnitude));
					num = ((!flag7) ? (0f - num2) : num2);
					flag4 = true;
				}
				mDecelerating = flag4;
				if (flag4)
				{
					if (!flag5 || velocity2.sqrMagnitude > 25f)
					{
						mBoostTimer = 0f;
					}
					if (velocity2.sqrMagnitude < naturalMaxSpeed * naturalMaxSpeed && mCordy.TryEdgeSticking())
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
				if (ComputeIsPushing() && velocity2.sqrMagnitude < maxPushBoostSpeed)
				{
					vector2 *= Mathf.Lerp(1f, pushBoostFactor, mBoostTimer / boostBlendTime);
				}
				vector2 *= Time.fixedDeltaTime;
				Vector3 vector3 = velocity2;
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
				float sqrMagnitude3 = velocity2.sqrMagnitude;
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
				if (flag4 && Vector3.Dot(velocity2, velocity2 + vector2) <= 0.01f)
				{
					vector2 = -velocity2 - Physics.gravity * Time.fixedDeltaTime;
					flag = true;
				}
				mCordy.Body.AddForce(vector2, ForceMode.VelocityChange);
			}
		}
		if (!flag && !flag4)
		{
			Vector3 velocity3 = mCordy.Body.velocity;
			Vector3 vector8 = velocity3;
			vector8.y = 0f;
			float sqrMagnitude5 = vector8.sqrMagnitude;
			Vector3 vector9 = mStoredVelocity;
			vector9.y = 0f;
			float sqrMagnitude6 = vector9.sqrMagnitude;
			if (sqrMagnitude5 > sqrMagnitude6)
			{
				mStoredVelocity = velocity3;
			}
			else if (sqrMagnitude5 < sqrMagnitude6 * storedVelocityRestoreThreshold * storedVelocityRestoreThreshold)
			{
				mCordy.Body.AddForce(mStoredVelocity - velocity3, ForceMode.VelocityChange);
				mStoredVelocity = Vector3.zero;
			}
			else
			{
				mStoredVelocity = velocity3;
			}
		}
		else
		{
			mStoredVelocity = Vector3.zero;
		}
		Vector3 velocity4 = mCordy.Body.velocity;
		velocity4.y = 0f;
		float sqrMagnitude7 = velocity4.sqrMagnitude;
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
			return;
		}
		Barrel component2 = c.GetComponent<Barrel>();
		if ((bool)component2)
		{
			mNearbyBarrels.Add(component2);
			return;
		}
		Ball component3 = attachedRigidbody.GetComponent<Ball>();
		if ((bool)component3)
		{
			mNearbyBlocks.Add(component3);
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
			return;
		}
		Barrel component2 = c.GetComponent<Barrel>();
		if ((bool)component2)
		{
			mNearbyBarrels.Remove(component2);
			return;
		}
		Ball component3 = attachedRigidbody.GetComponent<Ball>();
		if ((bool)component3)
		{
			mNearbyBlocks.Remove(component3);
		}
	}

	private void ResetSpeedCap()
	{
		mSpeedCap.mCurrentCap = 0;
		mSpeedCap.mTick = 0f;
	}
}
