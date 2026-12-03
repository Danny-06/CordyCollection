using System;
using UnityEngine;

public class CharacterBody : PlaneBody
{
	private struct Query
	{
		public float distance;

		public Vector3 normal;

		public Rigidbody body;

		public Transform transform;

		public bool hit;
	}

	public const float kCastSlop = 0.25f;

	public const float kGroundSlop = 0.1f;

	public const float kGroundCastDistance = 1.8000001f;

	public const float kWhiskerCastDistance = 0.79999995f;

	public const float kSnapDistance = 0.4f;

	public static float kGroundFovCos = Mathf.Cos((float)Math.PI / 3f);

	public static float kShallowGroundFovCos = Mathf.Cos(0.2443461f);

	protected bool mGrounded;

	protected Vector3 mGroundNormal = Vector3.up;

	protected Vector3 mOppositeGroundNormalOrDownIfNotGrounded = Vector3.down;

	protected Vector3 mGroundTangent = Vector3.right;

	protected Rigidbody mGroundBody;

	protected Transform mGroundTransform;

	protected float mGroundDistance = 1.8000001f;

	protected float mTimeSinceGrounded = float.MaxValue;

	protected bool mTryEdgeStick;

	protected bool mJustDidEdgeStick;

	protected bool mJustTriedEdgeStick;

	protected float mTimeSinceEdgeStick = float.PositiveInfinity;

	private Sensor mNeigh;

	private int mLayerMask;

	public bool IsGrounded
	{
		get
		{
			return mGrounded;
		}
	}

	public Vector3 GroundNormal
	{
		get
		{
			return mGroundNormal;
		}
	}

	public Vector3 GroundTangent
	{
		get
		{
			return mGroundTangent;
		}
	}

	public Rigidbody GroundBody
	{
		get
		{
			return mGroundBody;
		}
	}

	public Transform GroundTransform
	{
		get
		{
			return mGroundTransform;
		}
	}

	[NotSignal]
	public float GroundDistance
	{
		get
		{
			return mGroundDistance;
		}
	}

	[NotSignal]
	public float TimeSinceGrounded
	{
		get
		{
			return mTimeSinceGrounded;
		}
	}

	[NotSignal]
	public float TimeSinceEdgeStick
	{
		get
		{
			return mTimeSinceEdgeStick;
		}
	}

	public bool JustDidEdgeStick
	{
		get
		{
			return mJustDidEdgeStick;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mNeigh = GetComponentInChildren<Sensor>();
		mLayerMask = -261;
		if (this is Cordy)
		{
			mLayerMask &= -6145;
		}
		else
		{
			mLayerMask &= -513;
		}
	}

	public bool TryEdgeSticking()
	{
		if (!mJustTriedEdgeStick)
		{
			Vector3 velocity = mBody.velocity;
			if (velocity.x * velocity.x + velocity.z * velocity.z > 0.01f && DoesBodyAllowEdgeSticking(mGroundBody, mGroundTransform))
			{
				mTryEdgeStick = true;
				return true;
			}
		}
		return false;
	}

	public virtual void UpdateGrounded()
	{
		Vector3 vector = mOppositeGroundNormalOrDownIfNotGrounded;
		Query result;
		bool flag = QueryGround(vector, 1f, true, out result);
		mTimeSinceEdgeStick += Time.deltaTime;
		mJustDidEdgeStick = false;
		mJustTriedEdgeStick = false;
		bool flag2 = false;
		if (mTryEdgeStick)
		{
			mTryEdgeStick = false;
			if (mGroundNormal.y > kShallowGroundFovCos && !mBody.isKinematic)
			{
				float num = mGroundDistance;
				float distance = result.distance;
				if (distance > num + 0.4f)
				{
					mJustTriedEdgeStick = true;
					Vector3 vector2 = mBody.velocity * (0f - Time.deltaTime);
					if (vector2.y * 1.01f + distance > num + 0.4f && DoesBodyAllowEdgeSticking(result.body, result.transform))
					{
						vector2.y = 0f;
						mBody.position += vector2;
						Vector3 velocity = mBody.velocity;
						velocity.x = 0f;
						velocity.z = 0f;
						mBody.velocity = velocity;
						flag2 = true;
					}
				}
			}
		}
		if (flag2)
		{
			mJustDidEdgeStick = true;
			mTimeSinceEdgeStick = 0f;
		}
		else
		{
			mGrounded = flag;
			mGroundNormal = result.normal;
			mGroundDistance = result.distance;
			mGroundBody = result.body;
			mGroundTransform = result.transform;
			if (!mGrounded && mGroundDistance >= 0.4f && mNeigh.ColliderCount > 0 && result.hit)
			{
				Vector3 to = Vector3.Cross(GetPlane().normal, mGroundNormal);
				Vector3 vector3 = Vector3.Slerp(vector, to, 0.333f);
				float distanceScale = Vector3.Dot(vector3, vector);
				bool flag3 = QueryGround(vector3, distanceScale, false, out result, 0.79999995f);
				if (flag3)
				{
					vector3.x = 0f - vector3.x;
					vector3.z = 0f - vector3.z;
					Query result2;
					bool flag4 = QueryGround(vector3, distanceScale, false, out result2, 0.79999995f);
					if (flag3 && flag4)
					{
						if (result.normal.y <= kGroundFovCos)
						{
							flag3 = false;
						}
						if (result2.normal.y <= kGroundFovCos)
						{
							flag4 = false;
						}
						mGrounded = flag3 || flag4;
						if (flag3 && flag4)
						{
							mGroundNormal = Vector3.Slerp(result.normal, result2.normal, 0.5f);
							mGroundDistance = 0.5f * (result.distance + result2.distance);
							mGroundBody = ((!(result2.body == null)) ? result2.body : result.body);
							mGroundTransform = ((!(result2.body == null)) ? result2.transform : result.transform);
						}
						else if (flag3)
						{
							mGroundNormal = result.normal;
							mGroundDistance = result.distance;
							mGroundBody = result.body;
							mGroundTransform = result.transform;
						}
						else if (flag4)
						{
							mGroundNormal = result2.normal;
							mGroundDistance = result2.distance;
							mGroundBody = result2.body;
							mGroundTransform = result2.transform;
						}
					}
				}
			}
			Plane plane = GetPlane();
			mGroundNormal -= Vector3.Dot(mGroundNormal, plane.normal) * plane.normal;
			mGroundNormal.Normalize();
			mGroundTangent = Vector3.Cross(plane.normal, mGroundNormal);
		}
		if (mGrounded)
		{
			mOppositeGroundNormalOrDownIfNotGrounded = -mGroundNormal;
			mTimeSinceGrounded = 0f;
		}
		else
		{
			mOppositeGroundNormalOrDownIfNotGrounded = Vector3.down;
			mTimeSinceGrounded += Time.deltaTime;
		}
	}

	private bool QueryGround(Vector3 direction, float distanceScale, bool angleCheck, out Query result, float distance = 1.8000001f)
	{
		Vector3 position = mRoot.position;
		position.y += 0.25f;
		position.y -= 0.25f;
		result.body = null;
		result.transform = null;
		result.distance = 1.8000001f;
		result.normal = Vector3.up;
		result.hit = false;
		RaycastHit hitInfo;
		if (GroundRaycast(position, direction, out hitInfo, distance))
		{
			if (CanLandOn(hitInfo.collider, hitInfo.rigidbody) && (hitInfo.normal.y > kGroundFovCos || !angleCheck))
			{
				result.distance = hitInfo.distance - 0.25f;
				result.normal = hitInfo.normal;
				result.body = hitInfo.rigidbody;
				result.transform = hitInfo.transform;
			}
			result.hit = true;
		}
		result.distance = Mathf.Abs(result.normal.y) * result.distance;
		result.distance *= distanceScale;
		return result.distance < 0.1f;
	}

	public bool GroundRaycast(Vector3 p, Vector3 direction, out RaycastHit hitInfo, float distance = 1.8000001f)
	{
		p.y += 0.25f;
		Ray ray = new Ray(p, direction);
		return PhysicsHelper.Raycast(ref ray, out hitInfo, distance, mLayerMask);
	}

	protected virtual bool CanLandOn(Collider c, Rigidbody body)
	{
		return !c.isTrigger && body != mBody;
	}

	private bool DoesBodyAllowEdgeSticking(Rigidbody body, Transform t)
	{
		if (t != null && t.tag == "NoEdgeStick")
		{
			return false;
		}
		if (body == null)
		{
			return true;
		}
		if ((body.GetComponent<Ball>() == null || body.isKinematic) && body.GetComponent<Crabot>() == null && body.GetComponent<NoEdgeStick>() == null)
		{
			return true;
		}
		return false;
	}
}
