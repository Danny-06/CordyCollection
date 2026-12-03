using System;
using UnityEngine;

public class CharacterBody : PlaneBody
{
	private struct Query
	{
		public float distance;

		public float rotatedDistance;

		public Vector3 normal;

		public Rigidbody body;

		public Transform transform;

		public bool hit;
	}

	public const float kCastSlop = 0.25f;

	public const float kGroundSlop = 0.1f;

	public const float kGroundCastDistance = 5f;

	public const float kWhiskerCastDistance = 0.79999995f;

	public const float kSnapDistance = 0.4f;

	public static float kGroundFovCos = Mathf.Cos((float)Math.PI / 3f);

	public static float kShallowGroundFovCos = Mathf.Cos(0.2443461f);

	public static float kDefaultMinWallStickSpeed = 7f;

	internal float minWallStickSpeed = kDefaultMinWallStickSpeed;

	protected bool mGrounded;

	protected Vector3 mGroundNormal = Vector3.up;

	protected Vector3 mGroundPosition;

	protected Vector3 mOppositeGroundNormalOrDownIfNotGrounded = Vector3.down;

	protected Vector3 mGroundTangent = Vector3.right;

	protected Vector3 mGroundedGroundPosition;

	protected Transform mGroundTransform;

	protected float mGroundDistanceFromRoot = 5f;

	protected float mRotatedGroundDistance = 5f;

	protected float mTimeSinceGrounded = float.MaxValue;

	protected float mTimeSinceAirborne = float.MaxValue;

	protected float mPrevTimeSinceAirborne = float.MaxValue;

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
		set
		{
			mGrounded = value;
			mOppositeGroundNormalOrDownIfNotGrounded = ((!mGrounded) ? Vector3.zero : (-mGroundNormal));
		}
	}

	public Vector3 GroundNormal
	{
		get
		{
			return mGroundNormal;
		}
		set
		{
			mGroundNormal = value;
			mOppositeGroundNormalOrDownIfNotGrounded = ((!mGrounded) ? Vector3.zero : (-mGroundNormal));
		}
	}

	public Vector3 GroundTangent
	{
		get
		{
			return mGroundTangent;
		}
	}

	public Vector3 GroundPosition
	{
		get
		{
			return mGroundPosition;
		}
	}

	public Vector3 GroundedGroundPosition
	{
		get
		{
			return mGroundedGroundPosition;
		}
	}

	public Vector3 SmoothGroundPosition
	{
		get
		{
			return base.Root.localPosition - GroundDistanceFromRoot * GroundNormal;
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
			return mRotatedGroundDistance;
		}
	}

	[NotSignal]
	public float GroundDistanceFromRoot
	{
		get
		{
			return mGroundDistanceFromRoot;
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
	public float TimeSinceAirborne
	{
		get
		{
			return mTimeSinceAirborne;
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
		mNeigh = SceneHelper.FastGetComponentInChildren<Sensor>(mRoot);
		int layer = base.gameObject.layer;
		mLayerMask = ~((1 << layer) | 0x10);
		for (int i = 0; i < 32; i++)
		{
			if (Physics.GetIgnoreLayerCollision(layer, i))
			{
				mLayerMask &= ~(1 << i);
			}
		}
		if (base.gameObject.layer == 11 || this is Cordy)
		{
			mLayerMask &= -6145;
		}
		else
		{
			mLayerMask &= -513;
		}
		if (base.gameObject.layer != 26)
		{
			mLayerMask &= -268435457;
		}
		else
		{
			mLayerMask &= -201326593;
		}
	}

	public bool TryEdgeSticking()
	{
		if (!mJustTriedEdgeStick)
		{
			Vector3 velocity = mBody.velocity;
			if (velocity.x * velocity.x + velocity.z * velocity.z > 0.01f && DoesBodyAllowEdgeSticking(mGroundTransform) && mGroundNormal.y > kGroundFovCos)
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
		bool flag = QueryGround(vector, 1f, mBody.velocity.sqrMagnitude <= minWallStickSpeed * minWallStickSpeed, out result);
		mTimeSinceEdgeStick += Time.deltaTime;
		mJustDidEdgeStick = false;
		mJustTriedEdgeStick = false;
		bool flag2 = false;
		if (mTryEdgeStick)
		{
			mJustTriedEdgeStick = true;
			mTryEdgeStick = false;
			if (mGroundNormal.y > kShallowGroundFovCos && !mBody.isKinematic)
			{
				float num = mRotatedGroundDistance;
				float rotatedDistance = result.rotatedDistance;
				if (rotatedDistance > num + 0.4f)
				{
					Vector3 vector2 = mBody.velocity * (0f - Time.deltaTime);
					if (vector2.y * 1.01f + rotatedDistance > num + 0.4f && DoesBodyAllowEdgeSticking(result.transform) && result.normal.y > kGroundFovCos)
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
			mGroundDistanceFromRoot = result.distance;
			mRotatedGroundDistance = result.rotatedDistance;
			mGroundPosition = mBody.position + vector * result.distance;
			mGroundTransform = result.transform;
			if (!mGrounded && mRotatedGroundDistance >= 0.4f && mNeigh.ColliderCount > 0 && result.hit)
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
							mGroundDistanceFromRoot = 0.5f * (result.distance + result2.distance);
							mRotatedGroundDistance = 0.5f * (result.rotatedDistance + result2.rotatedDistance);
							mGroundPosition = mBody.position - mGroundNormal * mGroundDistanceFromRoot;
							mGroundTransform = ((!(result2.body == null)) ? result2.transform : result.transform);
						}
						else if (flag3)
						{
							mGroundNormal = result.normal;
							mGroundDistanceFromRoot = result.distance;
							mRotatedGroundDistance = result.rotatedDistance;
							mGroundPosition = mBody.position - vector3 * mGroundDistanceFromRoot;
							mGroundTransform = result.transform;
						}
						else if (flag4)
						{
							mGroundNormal = result2.normal;
							mGroundDistanceFromRoot = result2.distance;
							mRotatedGroundDistance = result2.rotatedDistance;
							mGroundPosition = mBody.position + vector3 * mGroundDistanceFromRoot;
							mGroundTransform = result2.transform;
						}
					}
				}
			}
			Plane plane = GetPlane();
			if (mIgnorePlaneCount == 0)
			{
				mGroundNormal -= Vector3.Dot(mGroundNormal, plane.normal) * plane.normal;
			}
			mGroundNormal.Normalize();
			mGroundTangent = Vector3.Cross(plane.normal, mGroundNormal);
		}
		mPrevTimeSinceAirborne = mTimeSinceAirborne;
		if (mGrounded)
		{
			mGroundedGroundPosition = mGroundPosition;
			mOppositeGroundNormalOrDownIfNotGrounded = -mGroundNormal;
			mTimeSinceGrounded = 0f;
			mTimeSinceAirborne += Time.deltaTime;
		}
		else
		{
			mOppositeGroundNormalOrDownIfNotGrounded = Vector3.down;
			mTimeSinceGrounded += Time.deltaTime;
			mTimeSinceAirborne = 0f;
		}
	}

	private bool QueryGround(Vector3 direction, float distanceScale, bool angleCheck, out Query result, float distance = 5f)
	{
		Vector3 position = mBody.position;
		position.y += 0.25f;
		position.y -= 0.25f;
		result.body = null;
		result.transform = null;
		result.distance = 5f;
		result.rotatedDistance = 5f;
		result.normal = Vector3.up;
		result.hit = false;
		RaycastHit hitInfo;
		if (GroundRaycast(position, direction, out hitInfo, distance))
		{
			Collider collider = hitInfo.collider;
			if (CanLandOn(collider) && (hitInfo.normal.y > kGroundFovCos || !angleCheck))
			{
				result.distance = hitInfo.distance - 0.25f;
				result.normal = hitInfo.normal;
				result.transform = collider.transform;
			}
			result.hit = true;
		}
		result.distance = Mathf.Abs(Vector3.Dot(result.normal, direction)) * result.distance;
		result.rotatedDistance = result.distance - MathUtil.Rescale(direction.y, -1f, 1f, 0f, 0.244f);
		result.distance *= distanceScale;
		result.rotatedDistance *= distanceScale;
		return result.rotatedDistance < 0.1f;
	}

	public bool GroundRaycast(Vector3 p, Vector3 direction, out RaycastHit hitInfo, float distance = 5f)
	{
		p.y += 0.25f;
		Ray ray = new Ray(p, direction);
		return PhysicsHelper.Raycast(ref ray, out hitInfo, distance, mLayerMask);
	}

	protected virtual bool CanLandOn(Collider c)
	{
		return !c.isTrigger;
	}

	private bool DoesBodyAllowEdgeSticking(Transform t)
	{
		if (t != null && t.tag == "NoEdgeStick")
		{
			return false;
		}
		return true;
	}
}
