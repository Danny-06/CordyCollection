using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class PlaneBody : Dispatcher
{
	public const float kPositionSlop = 0.04f;

	public const float kVelocitySlop = 0.1f;

	public float maxSpeedXZ = 20f;

	public float maxVelocityY = 20f;

	public float minVelocityY = -15f;

	public int underwaterness;

	protected Transform mRoot;

	protected Rigidbody mBody;

	private Plane mPlane;

	private bool mArc;

	private Vector3 mArcCenter;

	private float mArcRadius;

	private float mArcSign;

	private Vector3 mLostVelocity = Vector3.zero;

	public Vector3 additionalGravityWhileFalling = new Vector3(0f, -10f, 0f);

	internal IPlaneToggle mToggle;

	internal Plane mToggleCurrent;

	internal Plane mToggleOther;

	protected int mWantsToggle;

	protected bool mWantsRotate = true;

	protected RigidbodyConstraints mRotationConstraints = (RigidbodyConstraints)120;

	protected bool mAllowLocalRotationZ;

	protected float mWantsPush;

	protected PlaneToggle mInPlaneToggle;

	public int mIgnorePlaneCount;

	private Vector3 mStoredVelocity;

	private Vector3 mStoredAngularVelocity;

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

	public void SnapToPlaneNow(Dispatcher sender)
	{
		int num = mIgnorePlaneCount;
		mIgnorePlaneCount = 0;
		Snap();
		mIgnorePlaneCount = num;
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
		if ((bool)mBody && mBody.velocity.y < 0f)
		{
			mBody.AddForce(additionalGravityWhileFalling, ForceMode.Acceleration);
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
		if ((bool)mRoot)
		{
			mPlane = new Plane(mRoot.forward, mRoot.position);
		}
		mArc = false;
		if ((bool)mBody)
		{
			ApplyConstraint();
		}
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
		if (mIgnorePlaneCount <= 0 && (bool)mBody)
		{
			Plane plane = GetPlane();
			Vector3 position = mBody.position;
			float distanceToPoint = plane.GetDistanceToPoint(position);
			if (Mathf.Abs(distanceToPoint) > 0.04f)
			{
				mRoot.position -= distanceToPoint * plane.normal;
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

	public void StoreVelocity()
	{
		mStoredVelocity = mBody.velocity;
		mStoredAngularVelocity = mBody.angularVelocity;
	}

	public void StoreVelocity(Vector3 v, [Optional] Vector3 av)
	{
		mStoredVelocity = v;
		mStoredAngularVelocity = av;
	}

	public Vector3 GetStoredVelocity()
	{
		return mStoredVelocity;
	}

	public void RestoreVelocity()
	{
		if (mBody.velocity.sqrMagnitude < mStoredVelocity.sqrMagnitude)
		{
			mBody.velocity = mStoredVelocity;
			mBody.angularVelocity = mStoredAngularVelocity;
		}
	}

	public void AutoStoreRestoreVelocity(float storedVelocityRestoreThreshold, Vector3 ignoreDirection)
	{
		Vector3 velocity = mBody.velocity;
		Vector3 vector = velocity;
		float sqrMagnitude = (vector - ignoreDirection * Vector3.Dot(vector, ignoreDirection)).sqrMagnitude;
		Vector3 vector2 = mStoredVelocity;
		float sqrMagnitude2 = (vector2 - ignoreDirection * Vector3.Dot(vector2, ignoreDirection)).sqrMagnitude;
		if (sqrMagnitude > sqrMagnitude2)
		{
			mStoredVelocity = velocity;
		}
		else if (sqrMagnitude < sqrMagnitude2 * storedVelocityRestoreThreshold * storedVelocityRestoreThreshold)
		{
			if (!mBody.isKinematic)
			{
				mBody.velocity = mStoredVelocity;
				mBody.angularVelocity = mStoredAngularVelocity;
				mStoredVelocity *= 0.75f;
			}
		}
		else
		{
			mStoredVelocity = velocity;
		}
	}
}
