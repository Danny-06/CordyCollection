using UnityEngine;

public class Conveyor : MonoBehaviour
{
	public float motionSpeed = 1f;

	public Vector3 motionDirection = Vector3.right;

	public float autoScrollUVsFactor = -2f;

	private Material mMaterial;

	private Vector2 offsetScale = Vector2.one;

	private Renderer mRenderer;

	private void Start()
	{
		if (mRenderer == null)
		{
			Transform transform = base.transform;
			mRenderer = SceneHelper.FastGetComponentInChildren<Renderer>(transform);
			if (mRenderer == null && (bool)transform.parent)
			{
				mRenderer = transform.parent.GetComponent<Renderer>();
				if (mRenderer == null)
				{
					mRenderer = SceneHelper.FastGetComponentInChildren<Renderer>(transform.parent);
				}
			}
		}
		if (mRenderer != null)
		{
			mMaterial = mRenderer.material;
		}
		Vector3 size = PhysicsHelper.GetColliderBounds(base.gameObject).size;
		if (size.sqrMagnitude > 0.0001f)
		{
			offsetScale.x = 1f / size.x;
			offsetScale.y = 1f / size.z;
		}
		if (mRenderer == null || mMaterial == null)
		{
			base.enabled = false;
		}
	}

	private void Update()
	{
		if (mRenderer != null && mRenderer.isVisible && Mathf.Abs(autoScrollUVsFactor) > 0.001f)
		{
			Vector2 vector = Vector2.Scale(new Vector2(motionDirection.x, motionDirection.z), offsetScale) * (motionSpeed * Time.deltaTime * autoScrollUVsFactor);
			Vector2 mainTextureOffset = mMaterial.mainTextureOffset + vector;
			mainTextureOffset.x -= Mathf.Floor(mainTextureOffset.x);
			mainTextureOffset.y -= Mathf.Floor(mainTextureOffset.y);
			mMaterial.mainTextureOffset = mainTextureOffset;
		}
	}
}
