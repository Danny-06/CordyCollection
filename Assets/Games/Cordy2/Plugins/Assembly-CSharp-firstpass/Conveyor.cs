using UnityEngine;

public class Conveyor : ReloadableMonoBehaviour
{
	public float motionSpeed = 1f;

	public Vector3 motionDirection = Vector3.right;

	public float autoScrollUVsFactor = -2f;

	private Material mMaterial;

	private Vector2 offsetScale = Vector2.one;

	private Renderer[] mRenderers;

	public void Reverse(Dispatcher sender)
	{
		motionSpeed = 0f - motionSpeed;
	}

	public void Pause(Dispatcher sender)
	{
		base.enabled = false;
	}

	public void Resume(Dispatcher sender)
	{
		base.enabled = true;
	}

	private void Start()
	{
		if (mRenderers == null)
		{
			Transform transform = base.transform;
			mRenderers = transform.GetComponentsInChildren<Renderer>(true);
			if (mRenderers.Length == 0 && (bool)transform.parent)
			{
				if ((bool)transform.parent.GetComponent<Renderer>())
				{
					ArrayHelper.Add(ref mRenderers, transform.parent.GetComponent<Renderer>());
				}
				else
				{
					mRenderers = transform.parent.GetComponentsInChildren<Renderer>(true);
				}
			}
		}
		if (mRenderers.Length != 0)
		{
			mMaterial = mRenderers[0].material;
			for (int i = 1; i < mRenderers.Length; i++)
			{
				mRenderers[i].sharedMaterial = mMaterial;
			}
		}
		Vector3 size = PhysicsHelper.GetColliderBounds(base.gameObject).size;
		if (size.sqrMagnitude > 0.0001f)
		{
			offsetScale.x = 1f / size.x;
			offsetScale.y = 1f / size.z;
		}
		if (mRenderers.Length == 0 || mMaterial == null)
		{
			base.enabled = false;
		}
	}

	private void Update()
	{
		if (Mathf.Abs(autoScrollUVsFactor) > 0.001f)
		{
			Vector2 vector = Vector2.Scale(new Vector2(motionDirection.x, motionDirection.z), offsetScale) * (motionSpeed * Time.deltaTime * autoScrollUVsFactor);
			Vector2 mainTextureOffset = mMaterial.mainTextureOffset + vector;
			mainTextureOffset.x -= Mathf.Floor(mainTextureOffset.x);
			mainTextureOffset.y -= Mathf.Floor(mainTextureOffset.y);
			mMaterial.mainTextureOffset = mainTextureOffset;
		}
	}
}
