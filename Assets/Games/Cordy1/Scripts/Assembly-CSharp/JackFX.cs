using UnityEngine;

public class JackFX : MonoBehaviour
{
	public int resolutionAlong = 16;

	public int resolutionAround = 8;

	public float radius = 1f;

	public Material mat;

	public float period = 15f;

	public int segmentCount = 10;

	private Parametric spline;

	private Transform root;

	private Transform cam;

	private float u;

	private Quaternion targetRotation;

	private void Start()
	{
		spline = GetComponent<Parametric>();
		root = base.transform;
		cam = Camera.main.transform;
		float num = 1f / (float)segmentCount;
		float num2 = 0f;
		for (int i = 0; i < segmentCount; i++)
		{
			GameObject gameObject = new GameObject("Segment" + i);
			Transform transform = gameObject.transform;
			transform.parent = root;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			MeshHelper.ExtrudeSpline(spline, transform, resolutionAlong, resolutionAround, radius, num2, num2 += num, true);
			gameObject.GetComponent<Renderer>().sharedMaterial = mat;
		}
		cam.position = spline.GetPositionAt(0f);
		Quaternion rotation = Quaternion.LookRotation(spline.GetDirectionAt(0f));
		cam.rotation = rotation;
		targetRotation = rotation;
	}

	private void Update()
	{
		Vector3 directionAt = spline.GetDirectionAt(u);
		u = (u + Time.deltaTime / period) % 1f;
		Vector3 directionAt2 = spline.GetDirectionAt(u);
		cam.position = spline.GetPositionAt(u);
		targetRotation = Quaternion.FromToRotation(directionAt, directionAt2) * targetRotation;
		cam.rotation = Ease.Towards(cam.rotation, targetRotation, 0.9925f);
	}
}
