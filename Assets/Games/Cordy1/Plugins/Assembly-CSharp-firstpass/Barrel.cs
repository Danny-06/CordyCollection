using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class Barrel : PlaneBody
{
	private const float maxPostponedFixedDeltaTime = 0.1f;

	public float speed = 1f;

	public bool doPlaneToggleInitial;

	private CapsuleCollider mCollider;

	private Transform mInner;

	private Vector3 mGroundNormal;

	private Vector3 mVelocity = Vector3.zero;

	private float mInnerAngle;

	private float mAngleStep;

	private float mAngleOffset;

	private float mAngleOffsetSign = 1f;

	private Renderer mRenderer;

	private float mPostponedFixedDeltaTime;

	public Vector3 Velocity
	{
		get
		{
			return mVelocity;
		}
	}

	private void Start()
	{
		mCollider = GetComponent<CapsuleCollider>();
		mInner = mRoot.GetChild(0);
		if (!doPlaneToggleInitial)
		{
			DisablePlaneToggle(null);
		}
		int layerMask = ~base.gameObject.layer;
		Ray ray = new Ray(mRoot.position, Vector3.down);
		RaycastHit hitInfo;
		PhysicsHelper.Raycast(ref ray, out hitInfo, 5f, layerMask);
		Vector3 position = mRoot.position;
		position.y = hitInfo.point.y + mCollider.radius;
		mRoot.position = position;
		mGroundNormal = hitInfo.normal;
		mAngleStep = speed * 360f / ((float)Math.PI * 2f * mCollider.radius);
		mRenderer = GetComponentInChildren<Renderer>();
		mPostponedFixedDeltaTime = UnityEngine.Random.Range(-0.1f, 0f);
	}

	public override void ResetPlane()
	{
		SetPlane(new Plane(mRoot.right, mRoot.position));
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		Plane plane = GetPlane();
		float num = Time.deltaTime;
		if (!mRenderer.isVisible)
		{
			mPostponedFixedDeltaTime += Time.deltaTime;
			if (mPostponedFixedDeltaTime < 0.1f)
			{
				return;
			}
			mPostponedFixedDeltaTime -= 0.1f;
			num = 0.1f;
		}
		Vector3 vector = Vector3.Cross(mGroundNormal, plane.normal);
		mAngleStep = Mathf.Abs(mAngleStep);
		if (vector.y > 0f)
		{
			vector *= -1f;
		}
		else
		{
			mAngleStep *= -1f;
		}
		int layerMask = ~base.gameObject.layer;
		Ray ray = new Ray(mRoot.position + speed * num * vector, Vector3.down);
		RaycastHit hitInfo;
		if (PhysicsHelper.Raycast(ref ray, out hitInfo, 2f * mCollider.radius, layerMask))
		{
			mBody.position = hitInfo.point + new Vector3(0f, mCollider.radius);
			mGroundNormal = hitInfo.normal;
			mVelocity = speed * vector;
		}
		else
		{
			mVelocity += Physics.gravity * num;
			mBody.position += mVelocity * num;
		}
	}

	private void Update()
	{
		if (mAngleOffset > 0f)
		{
			mAngleOffset = Mathf.Max(mAngleOffset - 720f * Time.deltaTime, 0f);
		}
		mInnerAngle += mAngleStep * Time.deltaTime;
		mInner.localRotation = Quaternion.Euler(mInnerAngle, mAngleOffsetSign * mAngleOffset, 0f);
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.CompareTag("BarrelPlaneToggle"))
		{
			if (base.WantsToggle)
			{
				DisablePlaneToggle(null);
			}
			else
			{
				EnablePlaneToggle(null);
			}
		}
		else if (c.CompareTag("Kill"))
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public override void SetPlane(Plane plane, bool force = false)
	{
		Plane plane2 = GetPlane();
		mAngleOffset = Vector3.Angle(plane2.normal, plane.normal);
		mAngleOffsetSign = ((!(Vector3.Cross(plane.normal, plane2.normal).y < 0f)) ? 1f : (-1f));
		base.SetPlane(plane, force);
	}
}
