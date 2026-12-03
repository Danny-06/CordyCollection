using UnityEngine;

[ExecuteInEditMode]
public class CordyScreenShaderFX : ReloadableMonoBehaviour
{
	private Vector3 easedPredictedMovement;

	private Transform root;

	private Transform parent;

	private void Awake()
	{
		root = base.transform;
		parent = root.parent;
	}

	private void OnWillRenderObject()
	{
		Cordy cordy = Cordy.Inst;
		if (cordy == null)
		{
			cordy = SceneHelper.SearchUpwardsFor<Cordy>(base.transform);
		}
		Rigidbody body = cordy.Body;
		if (body == null)
		{
			body = cordy.GetComponent<Rigidbody>();
		}
		easedPredictedMovement = body.velocity * 0f;
		Vector3 vector = root.forward * 1.5f;
		vector.y = 0f;
		vector.z = 0f;
		Vector3 vector2 = PortScreen.WorldToScreenPoint(Camera.current, parent.position + easedPredictedMovement + vector);
		vector2.x = MathUtil.Rescale(vector2.x, 0f, Camera.current.pixelWidth, -1f, 1f);
		vector2.y = MathUtil.Rescale(vector2.y, 0f, Camera.current.pixelHeight, -1f, 1f);
		vector2.z = MathUtil.Rescale(vector2.z, Camera.current.nearClipPlane, Camera.current.farClipPlane, 0f, 24f);
		Shader.SetGlobalVector("_CordyParams", new Vector4(vector2.x, vector2.y, vector2.z, 0f));
	}
}
