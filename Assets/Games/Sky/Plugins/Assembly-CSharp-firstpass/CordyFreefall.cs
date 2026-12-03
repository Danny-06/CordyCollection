using UnityEngine;

public class CordyFreefall : MonoBehaviour, ICordyController, IBreaker
{
	public float airControl = 40f;

	public float airControlMaxSpeed = 6f;

	public float airControlDragFactor = 0.0625f;

	public Vector3 additionalGravityInAir = new Vector3(0f, -0.8f, 0f);

	public Vector3 additionalGravityInAirIfHoldingJump = new Vector3(0f, 0.8f, 0f);

	public float breakObjectPeakHeightDiff = 4.3f;

	public float breakObjectSpeed = 11.4f;

	public float maxFloatTime = 1f;

	public float verticalMovementSuppression = 0.5f;

	private Cordy mCordy;

	private float mFallTime;

	private float mMaxFallSpeed;

	private float mMaxJumpHeight;

	private float mTimeSinceBreak = float.PositiveInfinity;

	private bool mFluttering;

	private bool mbeingLaunched;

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
			return mbeingLaunched;
		}
		set
		{
			mbeingLaunched = value;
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
		if (mCordy.CurrentController == this && mMaxFallSpeed > breakObjectSpeed && mMaxJumpHeight - mCordy.transform.position.y > breakObjectPeakHeightDiff)
		{
			if (!breakPos.HasValue)
			{
				return true;
			}
			Vector3 value = breakPos.Value;
			if (mCordy.transform.position.y > value.y)
			{
				return true;
			}
		}
		return false;
	}

	void IBreaker.OnBreak()
	{
		mTimeSinceBreak = 0f;
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return true;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return !mbeingLaunched;
	}

	public void EnterController(ICordyController previousController)
	{
		mFallTime = 0f;
		mMaxFallSpeed = 0f;
		mFluttering = false;
		if (previousController is CordyJump)
		{
			mMaxJumpHeight = ((CordyJump)previousController).GetMaxJumpHeight();
		}
		else
		{
			mMaxJumpHeight = mCordy.Body.position.y;
		}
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
	}

	public void LeaveController(ICordyController nextController)
	{
	}

	private void AddAdditionalGravityInAir()
	{
	}

	public float GetTimeSinceBreak()
	{
		return mTimeSinceBreak;
	}
}
