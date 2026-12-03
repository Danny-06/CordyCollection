using UnityEngine;

public class CordySwing : MonoBehaviour, ICordyController, IBreaker
{
	private const float maxPullTime = 1f;

	public float plugHookeWhenVertical = 21f;

	public float plugHookeWhenHorizontal = 12f;

	public float mysteriousEnergyGain = 0.02f;

	public float impulselessPullFactor = 0.85f;

	public float airControlHorizontalAcceleration = 15f;

	public float breakVelocity = 11f;

	private Cordy mCordy;

	private CordyThrow mCordyThrow;

	private Outlet mTarget;

	private Collider mTargetCollider;

	private Plug mPlug;

	private bool mDetachRequested;

	private float mPrevVelSq;

	private float maxPullDist = 2f;

	private float pullSpeedFactor = 1f;

	private float pullTime;

	public Plug ActivePlug
	{
		get
		{
			return mPlug;
		}
	}

	public Outlet ActiveOutlet
	{
		get
		{
			return mTarget;
		}
	}

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	bool IBreaker.CanBreak(Vector3? breakPos)
	{
		if (mCordy.CurrentController == this && mPrevVelSq > breakVelocity * breakVelocity)
		{
			return true;
		}
		return false;
	}

	void IBreaker.OnBreak()
	{
	}

	public void SwingTo(Outlet outlet)
	{
		pullTime = 0f;
		if (outlet == null)
		{
			Unswing();
			return;
		}
		mTarget = outlet;
		mTargetCollider = SceneHelper.FastGetComponentInChildren<Collider>(outlet.Root);
		mCordy.RequestController(this, false);
		maxPullDist = mTarget.swingDistIfNoSwingTarget;
		pullSpeedFactor = mTarget.swingPullSpeedFactor;
	}

	public Vector3 GetOrigin()
	{
		return mCordy.Root.position + new Vector3(0f, 0.4f, 0f);
	}

	public void Unswing()
	{
		mDetachRequested = true;
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
		mCordyThrow = mCordy.Throw;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return mTarget != null;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	public void EnterController(ICordyController previousController)
	{
		mPlug = mCordyThrow.ActivePlug;
		mDetachRequested = false;
		pullTime = 0f;
	}

	public void FixedUpdateController()
	{
		if (mTarget == null || mTarget.moveType != Outlet.MoveType.PullCordyToThis || mPlug == null || mDetachRequested)
		{
			mCordy.RequestController<CordyFreefall>();
			return;
		}
		PullCordy();
		AirControl();
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Rig.ResetRotorTarget();
		mTarget = null;
		pullTime = 0f;
	}

	private void PullCordy()
	{
		Vector3 origin = GetOrigin();
		Vector3 position = mPlug.Root.position;
		Vector3 vector = position - origin;
		float magnitude = vector.magnitude;
		Vector3 zero = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		float num = Vector3.Dot(mCordy.Body.velocity, vector);
		if (magnitude >= maxPullDist - 0.1f)
		{
			Vector3 normalized = vector.normalized;
			float num2 = pullSpeedFactor * Mathf.Lerp(plugHookeWhenHorizontal, plugHookeWhenVertical, Mathf.Abs(vector.normalized.y));
			Vector3 vector3 = vector;
			if (magnitude > maxPullDist)
			{
				Vector3 position2 = mCordy.Body.position;
				position2.y = Ease.Towards(position2.y, position.y - normalized.y * maxPullDist, impulselessPullFactor, Time.deltaTime);
				vector2 = position2 - mCordy.Body.position;
				mCordy.Body.position = position2;
			}
			else
			{
				num2 *= Mathf.InverseLerp(maxPullDist - 0.1f, maxPullDist, magnitude);
			}
			vector3 *= num2 * Time.deltaTime;
			zero += vector3;
			if (magnitude >= maxPullDist)
			{
				if (num <= 0f)
				{
					float magnitude2 = mCordy.Body.velocity.magnitude;
					num = Vector3.Dot(mCordy.Body.velocity, normalized);
					Vector3 vector4 = (mCordy.Body.velocity - normalized * num).normalized * magnitude2;
					if (magnitude2 > 4f && magnitude > 2f)
					{
						vector4 *= 1f + mysteriousEnergyGain;
					}
					else
					{
						vector4 *= 1f - mysteriousEnergyGain;
					}
					zero += vector4 - mCordy.Body.velocity;
				}
				pullTime += Time.deltaTime;
				if (pullTime > 1f)
				{
					Unswing();
				}
			}
			else
			{
				pullTime = 0f;
			}
		}
		else
		{
			pullTime = 0f;
		}
		if ((zero + vector2).sqrMagnitude > 0.0001f)
		{
			mCordy.Body.AddForce(zero, ForceMode.VelocityChange);
			Rigidbody parentDynamicRigidbody = mTarget.ParentDynamicRigidbody;
			if (parentDynamicRigidbody != null)
			{
				Vector3 vector5 = -zero - vector2 * vector2.magnitude / Time.deltaTime;
				parentDynamicRigidbody.AddForceAtPosition(vector5 * (mCordy.Body.mass / parentDynamicRigidbody.mass), mTarget.Root.position, ForceMode.VelocityChange);
			}
		}
		if (mCordy.IsGrounded)
		{
			mCordy.Rig.ResetRotorTarget();
			if (magnitude < maxPullDist && num < 0.01f)
			{
				Unswing();
			}
		}
		else
		{
			mCordy.Rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(Vector3.forward, vector));
		}
		if (!mCordyThrow.IsShooting)
		{
			if (mTargetCollider != null && mTarget.plugSpinObject != null)
			{
				Vector3 direction = mTarget.Position - origin;
				RaycastHit hitInfo;
				if (mTargetCollider.Raycast(new Ray(origin, direction), out hitInfo, direction.magnitude))
				{
					mPlug.SetPosition(origin, origin + direction.normalized * hitInfo.distance);
				}
			}
			else
			{
				mPlug.SetPosition(origin, position);
			}
		}
		mPrevVelSq = mCordy.Body.velocity.sqrMagnitude;
	}

	private void AirControl()
	{
		if (mCordy.inputDirection != Cordy.InputDirection.None)
		{
			float num = 0f;
			if (mCordy.inputDirection == Cordy.InputDirection.Right)
			{
				num = 0f - airControlHorizontalAcceleration;
			}
			else if (mCordy.inputDirection == Cordy.InputDirection.Left)
			{
				num = airControlHorizontalAcceleration;
			}
			if (num != 0f)
			{
				mCordy.Body.AddForce(mCordy.Root.right * num, ForceMode.Acceleration);
			}
		}
	}
}
