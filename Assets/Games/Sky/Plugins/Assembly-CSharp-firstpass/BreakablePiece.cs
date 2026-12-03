using UnityEngine;

public class BreakablePiece : MonoBehaviour
{
	private enum State
	{
		Idle = 0,
		Broken = 1,
		FadeOut = 2,
		Hidden = 3,
		Rewinded = 4
	}

	public Rigidbody connectedBody;

	private Vector3 mOriginalPosition;

	private Quaternion mOriginalRotation;

	private Rigidbody mBody;

	private MeshRenderer mRenderer;

	private Transform mTransform;

	private State mState;

	private float mFreezeTimer;

	private float mTimer;

	private Material mMaterial;

	private int mOldLayer;

	public void Rewind()
	{
		IgnoreCollisions();
		mBody.isKinematic = false;
		mState = State.Rewinded;
		base.transform.localPosition = mOriginalPosition;
		base.transform.localRotation = mOriginalRotation;
		mBody.velocity = Vector3.zero;
		mBody.angularVelocity = Vector3.zero;
		mBody.isKinematic = true;
		mRenderer.enabled = false;
		mMaterial.color = new Color(1f, 1f, 1f, 1f);
		base.gameObject.SetActiveRecursively(true);
		SetLayer(10, 8);
	}

	public void Break(Vector3 position, Quaternion rotation, float explosionPower, Vector3 explosionPosition, float explosionRadius)
	{
		if (mState == State.Idle)
		{
			mBody.position = position;
			mBody.rotation = rotation;
			mBody.isKinematic = false;
			mBody.WakeUp();
			mBody.AddExplosionForce(explosionPower, explosionPosition, explosionRadius, 0f, ForceMode.VelocityChange);
			mRenderer.enabled = true;
			mState = State.Broken;
			mFreezeTimer = 0f;
			mTimer = 0f;
			SetLayer(10);
		}
	}

	private void IgnoreCollisions()
	{
		Collider component = connectedBody.GetComponent<Collider>();
		Collider[] componentsInChildren = GetComponentsInChildren<Collider>();
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			Physics.IgnoreCollision(component, collider);
		}
	}

	public void Initialize()
	{
		mTransform = base.transform;
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			transform.tag = "Debris";
		}
		IgnoreCollisions();
		mState = State.Idle;
		mOriginalPosition = mTransform.localPosition;
		mOriginalRotation = mTransform.localRotation;
		mBody = base.GetComponent<Rigidbody>();
		mBody.isKinematic = true;
		mBody.solverIterations = 1;
		mRenderer = GetComponentInChildren<MeshRenderer>();
		mRenderer.enabled = false;
		MeshRenderer componentInChildren = GetComponentInChildren<MeshRenderer>();
		mMaterial = componentInChildren.material;
		SetLayer(8);
	}

	private void Update()
	{
		if (mState == State.Rewinded)
		{
			IgnoreCollisions();
			mState = State.Idle;
			mBody.position = connectedBody.position;
			mBody.rotation = connectedBody.rotation;
		}
		else
		{
			if (mState == State.Idle)
			{
				return;
			}
			if (mState == State.Broken)
			{
				float sqrMagnitude = mBody.velocity.sqrMagnitude;
				if (!mBody.IsSleeping() && sqrMagnitude < 0.010000001f)
				{
					mFreezeTimer += Time.deltaTime;
					if (mFreezeTimer > 1f)
					{
						mBody.Sleep();
					}
				}
				mTimer += Time.deltaTime;
				if (mTimer > 3f)
				{
					mBody.isKinematic = true;
					SetLayer(8);
					mState = State.FadeOut;
					mTimer = 0f;
				}
			}
			else if (mState == State.FadeOut)
			{
				mTimer += Time.deltaTime;
				if (mTimer < 2f)
				{
					float a = Mathf.Clamp01(1f - mTimer / 2f);
					mMaterial.color = new Color(1f, 1f, 1f, a);
				}
				else
				{
					mState = State.Hidden;
					base.gameObject.SetActiveRecursively(false);
				}
			}
		}
	}

	private void SetLayer(int layer, int childrenLayer)
	{
		mTransform.gameObject.layer = layer;
		foreach (Transform item in mTransform)
		{
			item.gameObject.layer = childrenLayer;
		}
	}

	private void SetLayer(int layer)
	{
		SetLayer(layer, layer);
	}
}
