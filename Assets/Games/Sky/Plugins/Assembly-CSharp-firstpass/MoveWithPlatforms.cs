using System;
using UnityEngine;

public class MoveWithPlatforms : MonoBehaviour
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

	private Rigidbody mBody;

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
		mBody = SceneHelper.FastGetComponentInChildren<Rigidbody>(this);
		if (mBody == null && base.transform.parent != null)
		{
			mBody = SceneHelper.FastGetComponentInChildren<Rigidbody>(base.transform.parent);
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
				if (activeConveyor != null)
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
					base.transform.rotation = quaternion2 * base.transform.rotation;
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
				activeLocalPlatformPoint = activePlatform.InverseTransformPoint(base.transform.position);
			}
			if (rotateWithPlatforms)
			{
				activeGlobalPlatformRotation = base.transform.rotation;
				activeLocalPlatformRotation = Quaternion.Inverse(activePlatform.rotation) * base.transform.rotation;
			}
		}
	}

	private void OnCollisionEnter(Collision collision0)
	{
		if (!(collision0.relativeVelocity.y >= 0f))
		{
			return;
		}
		bool flag = false;
		if (collision0.contacts.Length == 0)
		{
			flag = collision0.transform.position.y < mBody.position.y;
		}
		else
		{
			ContactPoint[] contacts = collision0.contacts;
			foreach (ContactPoint contactPoint in contacts)
			{
				if (contactPoint.normal.y > CharacterBody.kGroundFovCos)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			nextActivePlatform = null;
			activeConveyor = null;
			Transform transform = collision0.transform;
			if ((bool)transform)
			{
				SetFloor(transform);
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
		Spawnable spawnable = SceneHelper.SearchUpwardsFor<Spawnable>(base.transform);
		if (spawnable != null)
		{
			spawnable.onAfterWake = (Delegates.Action<bool>)Delegate.Combine(spawnable.onAfterWake, new Delegates.Action<bool>(OnRestart));
		}
	}

	private void OnRestart(bool firstTime = true)
	{
		activePlatform = null;
	}
}
