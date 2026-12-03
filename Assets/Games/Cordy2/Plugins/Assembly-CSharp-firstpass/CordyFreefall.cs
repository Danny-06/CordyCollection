using UnityEngine;

public class CordyFreefall : ReloadableMonoBehaviour, ICordyController
{
	public float airControl = 40f;

	public float airControlMaxSpeed = 6f;

	public float airControlDragFactor = 0.0625f;

	private Cordy mCordy;

	private CordyJump mJump;

	private float mFallTime;

	private float mMaxFallSpeed;

	private float mTimeSinceBreak = float.PositiveInfinity;

	private bool mFluttering;

	private bool mBeingLaunched;

	private float prevYVel;

	public bool IsFluttering
	{
		get
		{
			return mFluttering;
		}
	}

	public bool IsLaunched
	{
		get
		{
			return mBeingLaunched;
		}
		set
		{
			mBeingLaunched = value;
		}
	}

	public float FallTime
	{
		get
		{
			return mFallTime;
		}
	}

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
		mJump = cordy.GetController<CordyJump>();
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return true;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return !mBeingLaunched;
	}

	public void EnterController(ICordyController previousController)
	{
		mFallTime = 0f;
		mMaxFallSpeed = 0f;
		mFluttering = false;
		mCordy.Rig.SetRotorBlend(0.9f);
		prevYVel = mCordy.Body.velocity.y;
	}

	public void FixedUpdateController()
	{
		mFallTime += Time.deltaTime;
		mMaxFallSpeed = Mathf.Max(mMaxFallSpeed, 0f - mCordy.Body.velocity.y);
		mTimeSinceBreak += Time.deltaTime;
		if (mCordy.inputDirection != Cordy.InputDirection.None && !mFluttering)
		{
			Vector3 vector = airControl * mCordy.InputVector;
			vector *= Time.deltaTime;
			Vector3 velocity = mCordy.Body.velocity;
			velocity.y = 0f;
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
			force *= Time.deltaTime;
			Vector3 velocity2 = mCordy.Body.velocity;
			velocity2.y = 0f;
			force -= velocity2 * airControlDragFactor;
			mCordy.Body.AddForce(force, ForceMode.VelocityChange);
			mCordy.TryEdgeSticking();
		}
		if (mCordy.IsGrounded || (mCordy.Body.velocity.y <= -4f && mCordy.GroundDistance < 0.4f) || (mCordy.Body.velocity.y >= -0.5f && mCordy.Body.velocity.y <= 0.5f && mCordy.GroundDistance < 0.2f))
		{
			mCordy.RequestController<CordyWalk>();
		}
		AddAdditionalGravityInAir();
		if (mCordy.Root.localPosition.y < -100f)
		{
			mCordy.Respawn();
		}
		float y = mCordy.Body.velocity.y;
		if (y > 0f && prevYVel <= 0f)
		{
			int layerMask = -268441861;
			Ray ray = new Ray(mCordy.Body.position + new Vector3(0f, 1.2f, 0f), new Vector3(0f, -1f, 0f));
			RaycastHit hitInfo;
			if (PhysicsHelper.Raycast(ref ray, out hitInfo, 0.9f, layerMask))
			{
				Ray ray2 = new Ray(mCordy.Body.position + new Vector3(0f, 0.3f, 0f), new Vector3(0f, 1f, 0f));
				RaycastHit hitInfo2;
				if (!PhysicsHelper.Raycast(ref ray2, out hitInfo2, 0.9f, layerMask))
				{
					Vector3 position = mCordy.Body.position;
					mCordy.Body.position = new Vector3(position.x, hitInfo.point.y, position.z);
					mCordy.Body.velocity -= new Vector3(0f, y + 5f, 0f);
				}
				else
				{
					Vector3 position2 = mCordy.Body.position;
					mCordy.Body.position = new Vector3(position2.x, hitInfo2.point.y - 1f, position2.z);
				}
			}
		}
		prevYVel = y;
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Rig.ResetRotorBlend();
		if (!mJump.LandBoost || !(nextController is CordyWalk) || mCordy.Body.isKinematic)
		{
			return;
		}
		Vector3 velocity = mCordy.Body.velocity;
		Vector3 inputVector = mCordy.InputVector;
		float num = Vector3.Dot(velocity, inputVector);
		if (num < 22f)
		{
			float num2 = num;
			if (num2 < 10f)
			{
				num2 = 10f;
			}
			if (num2 + num > 22f)
			{
				num2 = 22f - num;
			}
			velocity += num2 * inputVector;
			mCordy.Body.velocity = velocity;
		}
		mJump.LandBoost = false;
	}

	private void AddAdditionalGravityInAir()
	{
	}

	public float GetTimeSinceBreak()
	{
		return mTimeSinceBreak;
	}
}
