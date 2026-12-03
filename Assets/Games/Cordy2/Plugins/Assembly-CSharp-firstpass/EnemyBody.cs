using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class EnemyBody : PlaneBody
{
	public enum KillboxReaction
	{
		Vanish = 0,
		Die = 1,
		Ignore = 2
	}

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

	public bool destroyByWeakpoint = true;

	public bool snapToPlane = true;

	public int gearRewardCount = 5;

	public Vector3 gearSpewSpeed = new Vector3(3f, 6f, 3f);

	public float gearDragExtra;

	public Vector3 gearSpewExtraVelocity;

	public float gearSpewExtraTimeBeforeCollectible;

	public KillboxReaction killBoxReaction;

	private Sensor mNeigh;

	private int mLayerMask;

	private List<CoroutineHandle> coros;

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

	public event Callback onDestroyed;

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
		if (base.gameObject.layer == 11)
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
			mLayerMask &= -134217729;
		}
		coros = new List<CoroutineHandle>();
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
			mGroundNormal -= Vector3.Dot(mGroundNormal, plane.normal) * plane.normal;
			mGroundNormal.Normalize();
			mGroundTangent = Vector3.Cross(plane.normal, mGroundNormal);
		}
		mPrevTimeSinceAirborne = mTimeSinceAirborne;
		if (mGrounded)
		{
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

	[Conditional("UNITY_EDITOR")]
	protected void EnemyDebugLog(string msg)
	{
	}

	protected void OnDestroy()
	{
		if (!UpdateMgr.isQuittingOrExitingLevel)
		{
			if (onDestroyed != null)
			{
				onDestroyed(this);
			}
			SpewGears();
		}
	}

	protected CoroutineHandle StartSequenceResumable(IEnumerator ienum)
	{
		CoroutineHandle coroutineHandle = UpdateMgr.Inst.StartSequence(base.gameObject, ienum);
		coros.Add(coroutineHandle);
		int num = coros.Count;
		for (int i = 0; i < num; i++)
		{
			if (coros[i].IsDoneAndFinished)
			{
				coros.RemoveAt(i);
				i--;
				num--;
			}
		}
		return coroutineHandle;
	}

	private void OnEnable()
	{
		if (coros != null)
		{
			int count = coros.Count;
			for (int i = 0; i < count; i++)
			{
				UpdateMgr.Inst.ResumeSequence(coros[i]);
			}
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.CompareTag("Kill") && (bool)this)
		{
			switch (killBoxReaction)
			{
			case KillboxReaction.Vanish:
				UnityEngine.Object.Destroy(base.gameObject);
				break;
			case KillboxReaction.Die:
				UpdateMgr.Inst.StartSequence(null, DoKillSequence(true), SequenceType.Normal, true);
				break;
			}
		}
		if (c.CompareTag("Teleport") && (bool)this)
		{
			AutoTeleporter.Teleport(mRoot, c);
		}
	}

	protected virtual IEnumerator DoKillSequence(bool destroyByWeakpoint)
	{
		if (destroyByWeakpoint)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		yield return null;
	}

	protected void SpewGears()
	{
		if ((bool)Globals.Inst)
		{
			Quaternion rotation = Quaternion.AngleAxis(180f, Vector3.up);
			Vector3 position = base.Body.position;
			List<CollectibleGear> list = new List<CollectibleGear>();
			int i = 0;
			PrepareSpewGears(Globals.Inst.collectibleGearRewardGigantic, ref i, gearRewardCount, list);
			PrepareSpewGears(Globals.Inst.collectibleGearRewardHuge, ref i, gearRewardCount, list);
			PrepareSpewGears(Globals.Inst.collectibleGearRewardBig, ref i, gearRewardCount, list);
			PrepareSpewGears(Globals.Inst.collectibleGearReward, ref i, gearRewardCount, list);
			int count = list.Count;
			MathUtil.Shuffle(list, count);
			for (i = 0; i < count; i++)
			{
				CollectibleGear prefab = list[i];
				float f = ((count != 1) ? MathUtil.Rescale(i, 0f, count - 1, 0f, (float)Math.PI) : ((float)Math.PI / 2f));
				Vector3 a = new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f);
				CollectibleGear collectibleGear = SceneHelper.Duplicate(prefab, position + new Vector3(0f, 0.5f, 0f), rotation);
				collectibleGear.spawnedTime -= gearSpewExtraTimeBeforeCollectible;
				Rigidbody component = collectibleGear.GetComponent<Rigidbody>();
				component.velocity = Vector3.Scale(a, gearSpewSpeed) + gearSpewExtraVelocity;
				component.drag += gearDragExtra;
			}
			gearRewardCount = 0;
		}
	}

	protected void PrepareSpewGears(CollectibleGear gearPrefab, ref int i, int gearRewardCount, List<CollectibleGear> gearPrefabs)
	{
		if ((bool)gearPrefab)
		{
			int gearEarnAmount = gearPrefab.gearEarnAmount;
			int num = gearRewardCount - gearEarnAmount;
			if (gearEarnAmount > 1)
			{
				num -= 4;
			}
			while (i <= num)
			{
				gearPrefabs.Add(gearPrefab);
				i += gearEarnAmount;
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!destroyByWeakpoint)
		{
			return;
		}
		GameObject gameObject = collision.gameObject;
		if (!gameObject || gameObject.layer != 18)
		{
			return;
		}
		Vector3 vector = mRoot.position - gameObject.transform.position;
		if (collision.relativeVelocity.x * vector.x < -0.001f)
		{
			return;
		}
		CollectibleGear component = gameObject.GetComponent<CollectibleGear>();
		if (!component)
		{
			return;
		}
		if (component.spawnedTime < 0.25f)
		{
			Rigidbody rigidbody = collision.rigidbody;
			if ((bool)rigidbody)
			{
				Vector3 velocity = rigidbody.velocity;
				rigidbody.angularVelocity = new Vector3(0f, 0f, (!(vector.x > 0f)) ? 16f : (-16f));
				velocity.y += 5f;
				velocity.x = 0f;
				rigidbody.velocity = velocity;
				return;
			}
		}
		StealGear(gameObject, component);
	}

	public void StealGear(GameObject go, CollectibleGear gear = null)
	{
		if (!gear)
		{
			gear = go.GetComponent<CollectibleGear>();
		}
		if ((bool)gear)
		{
			gearRewardCount += gear.gearEarnAmount;
		}
		UnityEngine.Object.Destroy(go);
	}
}
