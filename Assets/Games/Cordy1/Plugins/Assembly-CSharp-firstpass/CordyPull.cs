using System;
using UnityEngine;

public class CordyPull : MonoBehaviour, ICordyController, IPuller
{
	public enum State
	{
		Idle = 0,
		Pushing = 1,
		Pulling = 2
	}

	[Serializable]
	public class SlopeBoostParams
	{
		public float maxSpeed = 3f;

		public float multifier = 3f;
	}

	private const float GROUND_TIMER_MAX = 0.5f;

	public float idleDrag = 1f;

	public float forceX = 16f;

	public SlopeBoostParams slopeBoost;

	private Cordy mCordy;

	private float mOrigDrag;

	private PullHook mPullHook;

	private IPullable mPullTarget;

	private bool mIsLeftFromCordy;

	private State mState;

	private float mIsGroundedTimer;

	private bool mIdleDragged;

	public State CurrentState
	{
		get
		{
			return mState;
		}
	}

	public bool IsNearToPullable
	{
		get
		{
			return mPullTarget != null;
		}
	}

	public bool IsCordyFacingToLeft
	{
		get
		{
			return mIsLeftFromCordy;
		}
	}

	public bool IsDragged
	{
		get
		{
			return mIdleDragged;
		}
	}

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public bool SetPullTarget(IPullable pullTarget)
	{
		if (pullTarget == null)
		{
			return false;
		}
		if (mCordy.IsGrounded)
		{
			mPullTarget = pullTarget;
			mCordy.RequestController<CordyPull>();
			return true;
		}
		return false;
	}

	public void ClearPullTarget()
	{
		mPullTarget = null;
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
		mOrigDrag = mCordy.Body.drag;
		mCordy.Sensor.onEnter += OnSensorEnterOrStay;
		mCordy.Sensor.onExit += OnSensorExit;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return mCordy.IsGrounded && mPullTarget != null;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	private void CheckPullDirection()
	{
		if (mPullTarget != null)
		{
			Vector3 lhs = mPullTarget.Body.position - mCordy.Body.position;
			lhs.Normalize();
			float num = Vector3.Dot(lhs, mCordy.transform.right);
			if (num > 0f)
			{
				mIsLeftFromCordy = true;
			}
			else
			{
				mIsLeftFromCordy = false;
			}
		}
	}

	public void EnterController(ICordyController previousController)
	{
		mIsGroundedTimer = 0.5f;
		CheckPullDirection();
	}

	private static bool IsOnSamePlane(Plane plane, Cordy cordy)
	{
		float num = Vector3.Dot(plane.normal, cordy.GetPlane().normal);
		if (num >= 0.99f)
		{
			return true;
		}
		return false;
	}

	private static float GetDistanceFromCordy(bool isOnSamePlane, Plane plane, Vector3 position, Cordy cordy)
	{
		if (isOnSamePlane)
		{
			return (position - cordy.Body.position).magnitude;
		}
		float distanceToPoint = plane.GetDistanceToPoint(cordy.Body.position);
		float distanceToPoint2 = cordy.GetPlane().GetDistanceToPoint(position);
		float num = Mathf.Abs(position.y - cordy.Body.position.y);
		float f = (distanceToPoint + distanceToPoint2) * (distanceToPoint + distanceToPoint2) + num * num;
		return Mathf.Sqrt(f);
	}

	private static float GetXZDistanceFromCordy(bool isOnSamePlane, Plane plane, Vector3 position, Cordy cordy)
	{
		if (isOnSamePlane)
		{
			Vector3 vector = position - cordy.Body.position;
			vector.y = 0f;
			return vector.magnitude;
		}
		float distanceToPoint = plane.GetDistanceToPoint(cordy.Body.position);
		float distanceToPoint2 = cordy.GetPlane().GetDistanceToPoint(position);
		return distanceToPoint + distanceToPoint2;
	}

	public void FixedUpdateController()
	{
		bool flag = false;
		mCordy.Body.drag = mOrigDrag;
		if (mPullTarget == null || mIsGroundedTimer < 0f || mCordy.GroundDistance * mCordy.GroundNormal.y > 0.25f)
		{
			mCordy.RequestController<CordyFreefall>();
			return;
		}
		if (mPullTarget.IsGrounded)
		{
			mIsGroundedTimer = 0.5f;
		}
		else
		{
			mIsGroundedTimer -= Time.fixedDeltaTime;
		}
		bool flag2 = IsOnSamePlane(mPullTarget.Plane, mCordy);
		float distanceFromCordy = GetDistanceFromCordy(flag2, mPullTarget.Plane, mPullTarget.Body.position, mCordy);
		float xZDistanceFromCordy = GetXZDistanceFromCordy(flag2, mPullTarget.Plane, mPullTarget.Body.position, mCordy);
		Quaternion quaternion = Quaternion.FromToRotation(mPullTarget.Plane.normal, mCordy.GetPlane().normal);
		if ((mCordy.inputDirection == Cordy.InputDirection.Left && mIsLeftFromCordy) || (mCordy.inputDirection == Cordy.InputDirection.Right && !mIsLeftFromCordy) || (mCordy.inputDirection == Cordy.InputDirection.None && !flag2))
		{
			mState = State.Pushing;
			mCordy.Body.isKinematic = false;
			bool flag3 = false;
			flag3 = ((mCordy.inputDirection != Cordy.InputDirection.None) ? (mCordy.inputDirection == Cordy.InputDirection.Right) : (!mIsLeftFromCordy));
			Vector3 vector = Vector3.Cross(mPullTarget.Root.up, mPullTarget.Root.forward);
			if (vector.y < 0f)
			{
				vector.y = 0f;
			}
			vector = vector.normalized * forceX;
			vector = quaternion * vector;
			float sqrMagnitude = mCordy.Body.velocity.sqrMagnitude;
			if (sqrMagnitude < slopeBoost.maxSpeed * slopeBoost.maxSpeed)
			{
				float num = Vector3.Dot(mCordy.GroundNormal, Vector3.up);
				vector *= num * num * slopeBoost.multifier + 1f;
			}
			if (flag3)
			{
				vector = -vector;
			}
			mCordy.Body.AddForce(vector, ForceMode.Acceleration);
			float magnitude = mPullTarget.Body.velocity.magnitude;
			if (magnitude < 0.1f && !flag2)
			{
				Vector3 vector2 = Vector3.Cross(mPullTarget.Root.forward, mPullTarget.Root.up).normalized * forceX * -6f;
				if (flag3)
				{
					vector2 = -vector2;
				}
				mPullTarget.Body.AddForce(vector2, ForceMode.Acceleration);
			}
			else if (xZDistanceFromCordy >= mPullTarget.GetPullDistance())
			{
				Vector3 vector3 = Vector3.Cross(mPullTarget.Root.forward, mPullTarget.Root.up).normalized * forceX * 0.2f;
				if (flag3)
				{
					vector3 = -vector3;
				}
				mPullTarget.Body.AddForce(vector3, ForceMode.Acceleration);
			}
		}
		else if ((mCordy.inputDirection == Cordy.InputDirection.Right && mIsLeftFromCordy) || (mCordy.inputDirection == Cordy.InputDirection.Left && !mIsLeftFromCordy))
		{
			mState = State.Pulling;
			mCordy.Body.isKinematic = false;
			bool flag4 = mCordy.inputDirection == Cordy.InputDirection.Left;
			Vector3 vector4 = Vector3.Cross(mPullTarget.Root.forward, mPullTarget.Root.up);
			if (vector4.y < 0f)
			{
				vector4.y = 0f;
			}
			vector4 = vector4.normalized * forceX * 0.5f;
			float sqrMagnitude2 = mCordy.Body.velocity.sqrMagnitude;
			if (sqrMagnitude2 < slopeBoost.maxSpeed * slopeBoost.maxSpeed)
			{
				float num2 = Vector3.Dot(mCordy.GroundNormal, Vector3.up);
				vector4 *= num2 * num2 * slopeBoost.multifier + 1f;
			}
			if (flag4)
			{
				vector4 = -vector4;
			}
			mPullTarget.Body.AddForce(vector4, ForceMode.Acceleration);
			float magnitude2 = mCordy.Body.velocity.magnitude;
			if (magnitude2 < 0.1f && !flag2)
			{
				Vector3 vector5 = Vector3.Cross(mCordy.GroundNormal, mCordy.Root.forward) * -1f;
				if (flag4)
				{
					vector5 = -vector5;
				}
				mCordy.Body.AddForce(vector5 * forceX, ForceMode.Acceleration);
			}
			else
			{
				float num3 = 0.85f;
				if (xZDistanceFromCordy >= mPullTarget.GetPullDistance())
				{
					num3 = 0.4f;
				}
				float magnitude3 = mPullTarget.Body.velocity.magnitude;
				Vector3 velocity = mCordy.Body.velocity.normalized * magnitude3 * num3;
				mCordy.Body.velocity = velocity;
			}
		}
		else
		{
			mState = State.Idle;
			mCordy.Body.drag = mPullTarget.Body.drag;
			float num4 = distanceFromCordy - mPullTarget.GetPullDistance();
			float num5 = mPullTarget.GetGroundPosition().y - mCordy.Body.position.y;
			if (num5 < 0f)
			{
				num4 += 0.2f;
				num4 *= 1000f;
				mIdleDragged = true;
			}
			else
			{
				num4 *= 500f;
				mIdleDragged = false;
			}
			if (num4 <= 0f)
			{
				if (mCordy.Body.velocity.sqrMagnitude < 0.010000001f)
				{
					flag = true;
				}
			}
			else
			{
				Vector3 vector6 = Vector3.Cross(mCordy.GroundNormal, mCordy.Root.forward);
				vector6 *= num4;
				if (!mIsLeftFromCordy)
				{
					vector6 = -vector6;
				}
				mCordy.Body.AddForce(vector6, ForceMode.Acceleration);
				Debug.DrawLine(mCordy.Body.position, mCordy.Body.position + vector6 * 0.1f, Color.red);
			}
		}
		if (flag && !mCordy.Body.isKinematic)
		{
			mCordy.Body.isKinematic = true;
		}
		else if (!flag && mCordy.Body.isKinematic)
		{
			mCordy.Body.isKinematic = false;
			mCordy.Body.WakeUp();
		}
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Body.drag = mOrigDrag;
		if (mPullHook != null)
		{
			mPullHook.StopPulling(this);
		}
		if (mCordy.Body.isKinematic)
		{
			mCordy.Body.isKinematic = false;
		}
	}

	private void OnSensorEnterOrStay(Collider c)
	{
		PullHook component = c.GetComponent<PullHook>();
		if ((bool)component && component.enabled && mPullHook != component)
		{
			mPullHook = component;
			mPullTarget = mPullHook.GetPullTarget();
			CheckPullDirection();
		}
	}

	private void OnSensorExit(Collider c)
	{
		PullHook component = c.GetComponent<PullHook>();
		if (component != null && component == mPullHook && mCordy.CurrentController != this)
		{
			mPullHook = null;
			mPullTarget = null;
		}
	}
}
