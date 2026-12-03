using UnityEngine;

public class Block : PlaneBody
{
	protected const float AUDIO_PLAY_MIN_INTERVAL = 2f;

	public float restorationPower = 1f;

	public float fallingRestorationPower = 8f;

	public float fallingThreshold = 4f;

	public float restorationElevationRate;

	protected int mPusherCount;

	protected Transform mRotor;

	protected bool mGrounded;

	protected float mWarmUp;

	protected float mTimeSinceLastAudioPlay;

	protected float mFallPowerExtra;

	public bool IsGrounded
	{
		get
		{
			return mGrounded;
		}
	}

	public Plane Plane
	{
		get
		{
			return GetPlane();
		}
	}

	public Vector3 GetGroundPosition()
	{
		Vector3 position = base.Body.position;
		BoxCollider component = GetComponent<BoxCollider>();
		if (component != null)
		{
			position.y -= component.center.y + component.size.y * 0.5f;
		}
		return position;
	}

	public void AddPusher()
	{
		mPusherCount++;
	}

	public void RemovePusher()
	{
		if (mPusherCount > 0)
		{
			mPusherCount--;
		}
	}

	public override void SetPlane(Plane p, bool force = false)
	{
		bool isOnArc = base.IsOnArc;
		base.SetPlane(p, force);
		ApplyConstraint();
		if (!isOnArc)
		{
			Vector3 velocity = mBody.velocity;
			velocity.y = 0f;
			velocity.Normalize();
			mBody.velocity += mBody.drag * velocity;
		}
	}

	protected virtual void Start()
	{
		mRotor = SceneHelper.FastGetComponentInChildren<Renderer>(mRoot).transform;
		mAllowLocalRotationZ = true;
		mBody.useGravity = false;
		ApplyConstraint();
		mTimeSinceLastAudioPlay = 0f;
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		ComputeGrounded();
		ApplyConstraint();
		if (mWarmUp <= 5f)
		{
			mWarmUp += Time.deltaTime;
		}
		mTimeSinceLastAudioPlay += Time.deltaTime;
		float num = ((!mGrounded) ? fallingRestorationPower : restorationPower);
		mBody.AddForceAtPosition(Physics.gravity * (1f - mFallPowerExtra), mBody.worldCenterOfMass + mRotor.up * (mFallPowerExtra - num), ForceMode.Acceleration);
		if (restorationElevationRate > 0f)
		{
			float num2 = Vector3.Dot(mRotor.up, Vector3.up);
			mFallPowerExtra += (-0.5f + num2) * Time.deltaTime * restorationElevationRate;
			if (mFallPowerExtra > 0f)
			{
				mFallPowerExtra = 0f;
			}
			if (mFallPowerExtra <= -8f)
			{
				mFallPowerExtra = 0f;
				mRotor.rotation = Quaternion.identity;
			}
		}
		if (base.IsOnArc)
		{
			Snap();
		}
	}

	private void OnTriggerEnter(Collider c0)
	{
		if (c0.CompareTag("Kill"))
		{
			Object.Destroy(base.gameObject);
		}
	}

	protected virtual void ComputeGrounded()
	{
		mGrounded = mBody.velocity.y >= 0f - fallingThreshold;
	}

	private void OnCollisionEnter(Collision collision0)
	{
		if (collision0.relativeVelocity.y >= 8f && (collision0.contacts.Length == 0 || collision0.contacts[0].normal.y > 0.25f) && mTimeSinceLastAudioPlay > 2f)
		{
			base.GetComponent<AudioSource>().Play();
			mTimeSinceLastAudioPlay = 0f;
		}
	}
}
