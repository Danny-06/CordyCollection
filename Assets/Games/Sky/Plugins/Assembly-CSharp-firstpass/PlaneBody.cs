using System;
using UnityEngine;

public class PlaneBody : Dispatcher
{
	public const float kPositionSlop = 0.04f;

	public const float kVelocitySlop = 0.1f;

	public float maxSpeedXZ = 20f;

	public float maxVelocityY = 20f;

	public float minVelocityY = -15f;

	protected Transform mRoot;

	protected Rigidbody mBody;

	private Plane mPlane;

	private bool mArc;

	private Vector3 mArcCenter;

	private float mArcRadius;

	private float mArcSign;

	private Vector3 mLostVelocity = Vector3.zero;

	internal IPlaneToggle mToggle;

	internal Plane mToggleCurrent;

	internal Plane mToggleOther;

	protected int mWantsToggle;

	protected bool mWantsRotate = true;

	protected RigidbodyConstraints mRotationConstraints = RigidbodyConstraints.FreezeRotation;

	protected bool mAllowLocalRotationZ;

	protected float mWantsPush;

	protected PlaneToggle mInPlaneToggle;

	private int mIgnorePlaneCount;

	[NonSerialized]
	public float capSpeedOverride = -1f;

	public Vector3 HiddenVelocity
	{
		get
		{
			return mLostVelocity;
		}
		set
		{
			mLostVelocity = value;
		}
	}

	public Vector3 FullVelocity
	{
		get
		{
			return mBody.velocity + mLostVelocity;
		}
	}

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public Rigidbody Body
	{
		get
		{
			return mBody;
		}
	}

	public bool WantsToggle
	{
		get
		{
			return mWantsToggle == 0;
		}
	}

	public bool WantsRotate
	{
		get
		{
			return mWantsRotate;
		}
	}

	public bool IsOnArc
	{
		get
		{
			return mArc;
		}
	}

	[NotSignal]
	public float WantsPush
	{
		get
		{
			return mWantsPush;
		}
	}

	public float MaxVelocityY
	{
		get
		{
			return (!(capSpeedOverride > 0f)) ? maxVelocityY : capSpeedOverride;
		}
	}

	public event Delegates.Action<PlaneBody> onTurn;

	public void EnablePlaneToggle(Dispatcher sender)
	{
		if (mWantsToggle > 0)
		{
			mWantsToggle--;
		}
	}

	public void DisablePlaneToggle(Dispatcher sender)
	{
		mWantsToggle++;
	}

	public void IgnorePlane(Dispatcher sender)
	{
		mIgnorePlaneCount++;
		if (mIgnorePlaneCount == 1)
		{
			ApplyConstraint();
		}
	}

	public void RestorePlane(Dispatcher sender)
	{
		mIgnorePlaneCount--;
		if (mIgnorePlaneCount == 0)
		{
			ResetPlane();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mRoot = base.transform;
		mBody = base.GetComponent<Rigidbody>();
		ResetPlane();
	}

	protected virtual void FixedUpdate()
	{
		if (WantsToggle && mToggle != null)
		{
			mToggle.UpdateContainedBody(this);
		}
	}

	public Plane GetPlane()
	{
		if (mArc)
		{
			Vector3 vector = mRoot.position - mArcCenter;
			vector.y = 0f;
			vector.Normalize();
			return new Plane(mArcSign * vector, mArcCenter + mArcRadius * vector);
		}
		return mPlane;
	}

	public virtual void SetPlane(Plane plane, bool force = false)
	{
		if (mArc || force || Vector3.Dot(mPlane.normal, plane.normal) < 0.99f)
		{
			mArc = false;
			mPlane = plane;
			ApplyConstraint();
			if (onTurn != null)
			{
				onTurn(this);
			}
		}
	}

	public virtual void SetArc(Vector3 center, float radius, float directionSign)
	{
		mArc = true;
		mArcCenter = center;
		mArcRadius = radius;
		mArcSign = directionSign;
	}

	public virtual void ResetPlane()
	{
		mPlane = new Plane(mRoot.forward, mRoot.position);
		mArc = false;
		ApplyConstraint();
	}

	public virtual void ApplyConstraint()
	{
		if (mIgnorePlaneCount > 0)
		{
			mBody.constraints = mRotationConstraints;
		}
		else if (mArc)
		{
			if (mAllowLocalRotationZ)
			{
				mRotationConstraints = RigidbodyConstraints.FreezeRotationY;
			}
			mBody.constraints = mRotationConstraints;
		}
		else if (Mathf.Abs(Vector3.Dot(mPlane.normal, Vector3.forward)) > 0.99f)
		{
			if (mAllowLocalRotationZ)
			{
				mRotationConstraints = (RigidbodyConstraints)48;
			}
			mBody.constraints = RigidbodyConstraints.FreezePositionZ | mRotationConstraints;
		}
		else if (Mathf.Abs(Vector3.Dot(mPlane.normal, Vector3.right)) > 0.99f)
		{
			if (mAllowLocalRotationZ)
			{
				mRotationConstraints = (RigidbodyConstraints)96;
			}
			mBody.constraints = RigidbodyConstraints.FreezePositionX | mRotationConstraints;
		}
		else
		{
			if (mAllowLocalRotationZ)
			{
				mRotationConstraints = RigidbodyConstraints.FreezeRotationY;
			}
			mBody.constraints = mRotationConstraints;
		}
	}

	public void Snap()
	{
		if (mIgnorePlaneCount <= 0)
		{
			Plane plane = GetPlane();
			Vector3 position = mBody.position;
			float distanceToPoint = plane.GetDistanceToPoint(position);
			if (Mathf.Abs(distanceToPoint) > 0.04f)
			{
				mBody.position -= 0.5f * distanceToPoint * plane.normal;
			}
			Vector3 velocity = mBody.velocity;
			float num = Vector3.Dot(velocity, plane.normal);
			if (num > 0.1f)
			{
				velocity -= num * plane.normal;
				mBody.velocity = velocity;
			}
		}
	}

	public void CapSpeed()
	{
		if (mBody.isKinematic)
		{
			return;
		}
		Vector3 vector = mBody.velocity + mLostVelocity;
		float y = vector.y;
		vector.y = 0f;
		bool flag = y > maxVelocityY || y < minVelocityY;
		bool flag2 = vector.sqrMagnitude > maxSpeedXZ * maxSpeedXZ;
		if (!flag)
		{
			if (!flag2)
			{
				mLostVelocity = Vector3.zero;
				return;
			}
		}
		else
		{
			if (capSpeedOverride > 0f)
			{
				if (y > capSpeedOverride)
				{
					y = capSpeedOverride;
				}
			}
			else if (y > maxVelocityY)
			{
				y = maxVelocityY;
			}
			if (y < minVelocityY)
			{
				y = minVelocityY;
			}
		}
		if (flag2)
		{
			vector.Normalize();
			vector *= maxSpeedXZ;
		}
		Vector3 vector2 = new Vector3(vector.x, y, vector.z);
		mLostVelocity += mBody.velocity - vector2;
		if (mLostVelocity.y < 0f)
		{
			mLostVelocity.y = 0f;
		}
		mBody.velocity = vector2;
	}

	public void ClearVelocity()
	{
		bool isKinematic = mBody.isKinematic;
		if (isKinematic)
		{
			mBody.isKinematic = false;
		}
		mBody.velocity = Vector3.zero;
		mBody.angularVelocity = Vector3.zero;
		mLostVelocity = Vector3.zero;
		if (isKinematic)
		{
			mBody.isKinematic = true;
		}
	}

	public void ResetBody()
	{
		ClearVelocity();
		Snap();
	}
}
