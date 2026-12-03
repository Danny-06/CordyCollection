using UnityEngine;

public class PullableBlock : Block, IPullable
{
	private class WheelStatus
	{
		public const float kGroundSlop = 0.2f;

		public WheelCollider wheel;

		public Transform root;

		public WheelHit hit;

		public bool isGrounded;

		public bool isReallyGrounded;

		public WheelStatus(WheelCollider wheel)
		{
			this.wheel = wheel;
			root = wheel.transform;
			isGrounded = false;
			isReallyGrounded = false;
			hit = default(WheelHit);
		}

		public void FixedUpdate(PullableBlock b)
		{
			isGrounded = wheel.GetGroundHit(out hit);
			if (isGrounded)
			{
				Vector3 position = root.position;
				Vector3 vector = hit.point - position;
				float magnitude = vector.magnitude;
				isReallyGrounded = magnitude < wheel.radius + 0.2f;
				float num = ((!isGrounded) ? (magnitude / (wheel.suspensionDistance + wheel.radius)) : 1f);
				b.Body.AddForceAtPosition(num * b.restorationPower / magnitude * vector, position, ForceMode.Acceleration);
			}
			else
			{
				isReallyGrounded = false;
			}
		}

		public void OnDrawGizmos()
		{
			if (isGrounded)
			{
				GizmoHelper.DrawText(root.position, "Grounded");
			}
			else
			{
				GizmoHelper.DrawText(root.position, "Not");
			}
		}
	}

	public float pullDistance = 1f;

	private WheelStatus[] mWheels;

	private float mRotY;

	private bool mRotatingY;

	private float mOrigDrag;

	private int mPrevGroundCount;

	private IPuller mPuller;

	Rigidbody IPullable.Body
	{
		get
		{
			return base.Body;
		}
	}

	Plane IPullable.Plane
	{
		get
		{
			return base.Plane;
		}
	}

	Transform IPullable.Root
	{
		get
		{
			return base.Root;
		}
	}

	bool IPullable.IsGrounded
	{
		get
		{
			return base.IsGrounded;
		}
	}

	public void EnablePull(bool flag, IPuller puller)
	{
		if (flag && mPuller == null)
		{
			mPuller = puller;
		}
		else if (!flag && mPuller == puller && puller != null)
		{
			mPuller = null;
		}
	}

	public float GetPullDistance()
	{
		return pullDistance;
	}

	public override void SetPlane(Plane p, bool force = false)
	{
		bool isOnArc = base.IsOnArc;
		base.SetPlane(p, force);
		if (!isOnArc)
		{
			mRotatingY = true;
		}
	}

	public override void ApplyConstraint()
	{
		if (Mathf.Abs(Vector3.Dot(base.Plane.normal, Vector3.forward)) > 0.99f)
		{
			mRotationConstraints = (RigidbodyConstraints)48;
		}
		else if (Mathf.Abs(Vector3.Dot(base.Plane.normal, Vector3.right)) > 0.99f)
		{
			mRotationConstraints = (RigidbodyConstraints)96;
		}
		else
		{
			mRotationConstraints = RigidbodyConstraints.FreezeRotationY;
		}
		base.ApplyConstraint();
	}

	protected override void Start()
	{
		base.Start();
		mWantsRotate = false;
		WheelCollider[] componentsInChildren = GetComponentsInChildren<WheelCollider>();
		mWheels = new WheelStatus[componentsInChildren.Length];
		mWheels[0] = new WheelStatus(componentsInChildren[0]);
		mWheels[1] = new WheelStatus(componentsInChildren[1]);
		// Port: the wheel settings of the original engine do not hold a block up in this Unity version.
		foreach (WheelCollider wheel in componentsInChildren)
		{
			PortCompat.TuneBlockWheel(wheel, mBody, restorationPower);
		}
		mOrigDrag = mBody.drag;
		mRotY = mRotor.rotation.eulerAngles.y;
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		mWheels[0].FixedUpdate(this);
		mWheels[1].FixedUpdate(this);
		// Port: a block standing on its wheels takes a downward throw the way the original's hard contact did.
		PortCompat.StopBlockAtWheelStop(mBody, mWheels[0].wheel, mWheels[0].isGrounded, mWheels[0].hit, mWheels[1].wheel, mWheels[1].isGrounded, mWheels[1].hit);
		if (mGrounded)
		{
			mBody.drag = mOrigDrag;
		}
		else
		{
			mBody.drag = 0.5f;
		}
		if (!mGrounded)
		{
			Vector3 up = mRoot.up;
			float num = 10f;
			mBody.AddForceAtPosition(new Vector3(0f, 0f - num, 0f), mBody.position - 5f * up, ForceMode.VelocityChange);
			mBody.AddForceAtPosition(new Vector3(0f, num, 0f), mBody.position + 5f * up, ForceMode.VelocityChange);
		}
	}

	private void Update()
	{
		Vector3 eulerAngles = mRoot.rotation.eulerAngles;
		Vector3 euler = eulerAngles;
		if (mRotatingY)
		{
			euler.y = Ease.DegreesTowards(mRotY, eulerAngles.y, 0.995f);
			if (Mathf.Abs(Mathf.DeltaAngle(euler.y, eulerAngles.y)) < 3f)
			{
				euler.y = eulerAngles.y;
				mRotatingY = false;
			}
			mRotor.rotation = Quaternion.Euler(euler);
		}
		mRotY = euler.y;
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.CompareTag("Kill"))
		{
			Object.Destroy(base.gameObject);
		}
	}

	protected override void ComputeGrounded()
	{
		int num = 0;
		if (mWheels[0].isGrounded)
		{
			num++;
		}
		if (mWheels[1].isGrounded)
		{
			num++;
		}
		if (mGrounded)
		{
			mGrounded = num >= mPrevGroundCount;
		}
		else
		{
			mGrounded = num > mPrevGroundCount;
		}
		mPrevGroundCount = num;
	}

	private void ComputeWheelStiffness(float stiffness)
	{
	}

	Vector3 IPullable.GetGroundPosition()
	{
		return GetGroundPosition();
	}
}
