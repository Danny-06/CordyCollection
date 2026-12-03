using UnityEngine;

public class Ball : PlaneBody, IThrowable, IBreaker, IGravitySocketPullee
{
	public float throwFactor = 1f;

	public float breakSpeed = 10f;

	private Collider mCollider;

	private ThrowHelper mThrower;

	private Plug mPlug;

	private Vector3 mPlugOffset;

	private bool mIsThrown;

	private bool mIsHeld;

	private bool mIsPullable = true;

	private Vector3 mThrowDirection;

	private Vector3 mPrevVel = Vector3.zero;

	private Vector3 mPrevPrevVel = Vector3.zero;

	void IGravitySocketPullee.AddForce(Vector3 force)
	{
		mBody.AddForce(force, ForceMode.Acceleration);
	}

	void IGravitySocketPullee.Freeze(Vector3 position, bool disablePlaneConstraints)
	{
		if (!mBody.isKinematic)
		{
			mBody.isKinematic = true;
		}
		if (disablePlaneConstraints)
		{
			mBody.constraints = RigidbodyConstraints.None;
			mRotationConstraints = RigidbodyConstraints.None;
			IgnorePlane(this);
		}
		mBody.position = position;
	}

	Vector3 IGravitySocketPullee.GetPosition()
	{
		return mBody.position;
	}

	bool IGravitySocketPullee.IsPullable()
	{
		if (!mBody || !mIsPullable)
		{
			return false;
		}
		return true;
	}

	PlaneBody IThrowable.AsPlaneBody()
	{
		return this;
	}

	GameObject IThrowable.GetColliderGroup()
	{
		return mCollider.gameObject;
	}

	bool IThrowable.CanPull()
	{
		return true;
	}

	void IThrowable.BeginPull(Plug plug)
	{
		mThrower = new ThrowHelper(this);
		mPlug = plug;
		mPlugOffset = mRoot.position - mPlug.Root.position;
		if (!mBody.isKinematic)
		{
			ClearVelocity();
			mBody.isKinematic = true;
		}
		mIsPullable = false;
	}

	void IThrowable.BeganPull()
	{
		mThrower.OnBeganPull();
	}

	bool IThrowable.BeginLift()
	{
		if (mThrower.OnLift(0.3f))
		{
			mPlug = null;
			mIsHeld = true;
			PhysicsHelper.DisableCollisionsBetweenObjects(base.gameObject, Cordy.Inst.gameObject, true);
			mIsPullable = false;
			return true;
		}
		return false;
	}

	void IThrowable.Throw(Vector3 direction)
	{
		mIsPullable = true;
		mIsThrown = true;
		mIsHeld = false;
		mThrowDirection = direction;
		PhysicsHelper.DisableCollisionsBetweenObjects(base.gameObject, Cordy.Inst.gameObject, false);
	}

	bool IBreaker.CanBreak(Vector3? breakPos)
	{
		if (mIsHeld)
		{
			return false;
		}
		Vector3 vector = mPrevPrevVel;
		if (vector.y > 0f)
		{
			vector.y = 0f;
		}
		return vector.sqrMagnitude > breakSpeed * breakSpeed;
	}

	void IBreaker.OnBreak()
	{
	}

	private void Start()
	{
		mWantsPush = 2f;
		mCollider = GetComponentInChildren<Collider>();
		mAllowLocalRotationZ = true;
		ApplyConstraint();
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!mBody.isKinematic)
		{
			Snap();
			CapSpeed();
		}
		if (mIsThrown)
		{
			if (mThrower != null)
			{
				mThrower.OnThrow();
				mThrower.Dispose();
				mThrower = null;
			}
			mBody.velocity = throwFactor * Vector3.Slerp(mThrowDirection, Vector3.up, 0.5f) + Cordy.Inst.Body.velocity;
			CapSpeed();
		}
		mIsThrown = false;
	}

	private void OnTriggerEnter(Collider c0)
	{
		if (c0.CompareTag("Kill"))
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Update()
	{
		if ((bool)mPlug)
		{
			mRoot.position = mPlug.Root.position + mPlugOffset;
		}
		mPrevPrevVel = mPrevVel;
		mPrevVel = mBody.velocity;
	}

	private void OnDestroy()
	{
		if (mThrower != null)
		{
			mThrower.Dispose();
			mThrower = null;
		}
	}
}
