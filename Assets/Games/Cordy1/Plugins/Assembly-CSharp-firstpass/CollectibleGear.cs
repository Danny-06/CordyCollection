using System.Collections;
using UnityEngine;

[AddComponentMenu("Gameplay/Collectible Gear")]
public class CollectibleGear : MonoBehaviour
{
	private const float particleSpawnTime = 0.15f;

	public float magnetRadius = 0.58f;

	public float radius = 0.3f;

	public SharedParticleFX collectionPFX;

	public float rotationSpeed = 0.6782122f;

	public float rotationSpeedRandomness = 0.1f;

	public bool forceRotate;

	private SphereCollider mTrigger;

	private bool mCollected;

	private float mAngle;

	private Transform mTransform;

	private Rigidbody mCollector;

	private Transform mCollectorTransform;

	private float mAttraction;

	private bool mMagnetActive;

	private MeshRenderer mRenderer;

	private SharedSoundFX sfx;

	private bool mIsLiteMode;

	private void Awake()
	{
		mRenderer = GetComponentInChildren<MeshRenderer>();
		mTrigger = base.gameObject.AddComponent<SphereCollider>();
		mTrigger.isTrigger = true;
		mTrigger.radius = magnetRadius;
		if (mRenderer != null)
		{
			mTransform = mRenderer.transform;
		}
		else
		{
			mTransform = base.transform;
		}
		rotationSpeed += Random.Range(0f - rotationSpeedRandomness, rotationSpeedRandomness);
		sfx = base.gameObject.GetComponent<SharedSoundFX>();
		collectionPFX = base.gameObject.GetComponent<SharedParticleFX>();
		mIsLiteMode = SettingsMgr.Inst.Mode == RenderMode.Lite;
		if (forceRotate)
		{
			mIsLiteMode = false;
		}
	}

	private void GetCollected()
	{
		if (!mCollected)
		{
			mCollected = true;
			rotationSpeed *= -8f;
			mAttraction *= 0.5f;
			StartCoroutine(OnGotCollected());
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!(mCollector == null) || !c.CompareTag("Player"))
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (attachedRigidbody != null)
		{
			AutoActivatorOnVisibility component = GetComponent<AutoActivatorOnVisibility>();
			if (component != null)
			{
				Object.Destroy(component);
			}
			mCollector = attachedRigidbody;
			mCollectorTransform = attachedRigidbody.transform;
			Update();
		}
	}

	private void Update()
	{
		if ((bool)mRenderer && mRenderer.isVisible && !mIsLiteMode)
		{
			mAngle += Time.deltaTime * rotationSpeed;
			Quaternion localRotation = mTransform.localRotation;
			localRotation.z = Mathf.Sin(mAngle);
			localRotation.w = Mathf.Cos(mAngle);
			mTransform.localRotation = localRotation;
		}
		if (mCollectorTransform == null)
		{
			return;
		}
		Vector3 vector = mCollectorTransform.position - mTransform.position;
		if (!mCollected)
		{
			vector += mCollector.velocity * Time.deltaTime;
		}
		vector.y += 0.37f;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude < (radius + 0.25f) * (radius + 0.25f))
		{
			if (!mCollected)
			{
				GetCollected();
			}
			return;
		}
		if (!mMagnetActive)
		{
			if (Vector3.Dot(vector, mCollector.velocity) > 0.01f)
			{
				mMagnetActive = true;
				base.transform.parent = null;
			}
			return;
		}
		vector.Normalize();
		if (!mCollected)
		{
			mAttraction += Time.deltaTime;
		}
		mTransform.position += vector * Mathf.Min(1f, Mathf.InverseLerp(0f, 1f, mAttraction));
	}

	private IEnumerator OnGotCollected()
	{
		yield return null;
		if ((bool)sfx)
		{
			sfx.Play(1f);
		}
		yield return null;
		Cordy.Inst.Status.EarnGears(1);
		yield return null;
		if ((bool)collectionPFX)
		{
			collectionPFX.Play(mTransform.position, 0.15f);
			yield return null;
			collectionPFX.Play(mTransform.position, 0.15f);
			yield return null;
		}
		for (float t = 0f; t < 0.5f; t += Time.deltaTime)
		{
			float u = (0.5f - t) / 0.5f;
			mTransform.localScale = new Vector3(u, u, u);
			yield return null;
		}
		Object.Destroy(mRenderer);
		yield return new WaitForSeconds(1.5f);
		Object.Destroy(base.gameObject);
	}
}
