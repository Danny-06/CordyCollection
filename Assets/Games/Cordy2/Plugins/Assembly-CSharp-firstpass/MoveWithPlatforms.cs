using UnityEngine;

public class MoveWithPlatforms : ReloadableMonoBehaviour
{
	public const float fallingSpeedCheckGracePeriodSinceLandingOnPlatform = 0.5f;

	public const float fallingSpeedCheckTime = 0.125f;

	public bool moveWithPlatforms = true;

	public bool rotateWithPlatforms;

	public bool generateImpulses;

	public float assumeFallingIfSpeedExceeds = 8f;

	private Transform activePlatform;

	private Transform nextActivePlatform;

	private Vector3 activeLocalPlatformPoint;

	private Vector3 activeGlobalPlatformPoint;

	private Vector3 lastPlatformVelocity;

	private Conveyor activeConveyor;

	private Quaternion activeLocalPlatformRotation;

	private Quaternion activeGlobalPlatformRotation;

	private float timeLastLanded;

	private bool mFalling;

	private float timeLastStartedFalling;

	private bool isFrictionlessFloor;

	private Transform root;

	private Rigidbody mBody;

	private Transform mBodyTransform;

	public bool IsFrictionless
	{
		get
		{
			return isFrictionlessFloor;
		}
	}

	public void Disable(bool transferVelocity = false)
	{
		if (transferVelocity && lastPlatformVelocity.sqrMagnitude > 0.0001f)
		{
			mBody.AddForce(lastPlatformVelocity, ForceMode.VelocityChange);
		}
		nextActivePlatform = null;
		activePlatform = null;
		lastPlatformVelocity = Vector3.zero;
		base.enabled = false;
	}

	public void Enable()
	{
		base.enabled = true;
	}

	public void OnColliderBecameInvalid(Transform colliderTransform)
	{
		if (activePlatform == colliderTransform)
		{
			Disable();
		}
		else if (nextActivePlatform == colliderTransform)
		{
			nextActivePlatform = null;
		}
	}

	private void Start()
	{
		if (!mBody)
		{
			PostAwake();
		}
	}

	private void PostAwake()
	{
		mBody = SceneHelper.FastGetComponentInChildren<Rigidbody>(this);
		if (mBody == null && base.transform.parent != null)
		{
			mBody = SceneHelper.FastGetComponentInChildren<Rigidbody>(base.transform.parent);
		}
		if ((bool)mBody)
		{
			mBodyTransform = mBody.transform;
		}
	}

	private void Update()
	{
		if (activePlatform != null)
		{
			if (moveWithPlatforms)
			{
				Vector3 vector = activePlatform.TransformPoint(activeLocalPlatformPoint);
				Vector3 vector2 = vector - activeGlobalPlatformPoint;
				if (activeConveyor != null && activeConveyor.enabled)
				{
					vector2 += activePlatform.rotation * (activeConveyor.motionDirection * activeConveyor.motionSpeed * Time.deltaTime);
				}
				if (vector2 != Vector3.zero)
				{
					if (generateImpulses)
					{
						mBody.MovePosition(mBody.position + vector2);
					}
					else
					{
						mBody.position += vector2;
					}
				}
				lastPlatformVelocity = (vector - activeGlobalPlatformPoint) / Time.deltaTime;
			}
			if (rotateWithPlatforms)
			{
				Quaternion quaternion = activePlatform.rotation * activeLocalPlatformRotation;
				Quaternion quaternion2 = quaternion * Quaternion.Inverse(activeGlobalPlatformRotation);
				quaternion2 = Quaternion.FromToRotation(quaternion2 * base.transform.up, base.transform.up) * quaternion2;
				if (generateImpulses)
				{
					mBody.MoveRotation(quaternion2 * base.transform.rotation);
				}
				else
				{
					root.rotation = quaternion2 * base.transform.rotation;
				}
			}
			if (mBody.velocity.y < 0f - assumeFallingIfSpeedExceeds)
			{
				float time = Time.time;
				if (!mFalling)
				{
					mFalling = true;
					timeLastStartedFalling = time;
				}
				if (time > timeLastStartedFalling + 0.125f && time > timeLastLanded + 0.5f)
				{
					nextActivePlatform = null;
				}
			}
			else
			{
				mFalling = false;
			}
		}
		else
		{
			lastPlatformVelocity = Vector3.zero;
		}
		activePlatform = nextActivePlatform;
		if (activePlatform != null)
		{
			if (moveWithPlatforms)
			{
				activeGlobalPlatformPoint = base.transform.position;
				activeLocalPlatformPoint = activePlatform.InverseTransformPoint(activeGlobalPlatformPoint);
			}
			if (rotateWithPlatforms)
			{
				activeGlobalPlatformRotation = base.transform.rotation;
				activeLocalPlatformRotation = Quaternion.Inverse(activePlatform.rotation) * activeGlobalPlatformRotation;
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!(Vector3.Dot(collision.relativeVelocity.normalized, mBodyTransform.up) >= -0.75f))
		{
			return;
		}
		bool flag = false;
		if (collision.contacts.Length == 0)
		{
			flag = collision.transform.position.y < mBody.position.y;
		}
		else
		{
			ContactPoint[] contacts = collision.contacts;
			foreach (ContactPoint contactPoint in contacts)
			{
				if (contactPoint.normal.y > CharacterBody.kGroundFovCos)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		nextActivePlatform = null;
		activeConveyor = null;
		isFrictionlessFloor = false;
		Transform transform = collision.transform;
		if ((bool)transform)
		{
			if (transform.gameObject.layer != 25 && transform.gameObject.layer != 18)
			{
				SetFloor(transform);
			}
			else
			{
				isFrictionlessFloor = true;
			}
		}
	}

	public void SetFloor(Transform t)
	{
		nextActivePlatform = t;
		if (nextActivePlatform != null)
		{
			activeConveyor = null;
			if (activeConveyor == null && nextActivePlatform.parent != null)
			{
				activeConveyor = nextActivePlatform.parent.GetComponent<Conveyor>();
			}
		}
		else
		{
			activeConveyor = null;
		}
		timeLastLanded = Time.time;
	}

	public Transform GetFloor()
	{
		return nextActivePlatform;
	}

	private void Awake()
	{
		root = base.transform;
		OnRestart();
		PostAwake();
	}

	private void OnRestart(bool firstTime = true)
	{
		activePlatform = null;
	}
}
