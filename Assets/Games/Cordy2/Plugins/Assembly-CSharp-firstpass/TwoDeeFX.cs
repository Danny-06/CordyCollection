using System;
using UnityEngine;

public class TwoDeeFX : ReloadableMonoBehaviour
{
	public Vector3 offset = new Vector3(0f, 9.2f, 0f);

	public Vector3 minCanvas = new Vector3(36f, 18.4f, 0.5f);

	public Vector3 maxCanvas = new Vector3(36f, 24f, 0.5f);

	private Transform root;

	private float origZScale;

	private float prevFOV;

	private void Awake()
	{
		root = base.transform;
		origZScale = root.localScale.z;
	}

	private void LateUpdate()
	{
		Camera main = Camera.main;
		if (!(main == null))
		{
			Transform transform = main.transform;
			Vector3 forward = transform.forward;
			root.forward = forward;
			float num = 0.5f / Mathf.Tan(main.fieldOfView * 0.5f * ((float)Math.PI / 180f));
			float a = maxCanvas.x * ((float)PortScreen.height / (float)PortScreen.width) * num;
			float b = maxCanvas.y * num;
			root.position = transform.position - root.TransformDirection(offset) + forward * MathUtil.Max(a, b);
			if (!MathUtil.NearEqual(prevFOV, main.fieldOfView))
			{
				prevFOV = main.fieldOfView;
				root.localScale = new Vector3(root.localScale.x, root.localScale.y, origZScale * Mathf.Cos(main.fieldOfView * ((float)Math.PI / 180f)));
			}
		}
	}

	public Vector2 TransformPoint2D(Vector3 worldPos, float maxCanvasWidth, float maxCanvasHeight, float heightOffset)
	{
		Vector3 vector = root.InverseTransformPoint(worldPos);
		Vector3 vector2 = offset - minCanvas * 0.5f;
		Vector3 vector3 = offset + minCanvas * 0.5f;
		float x = MathUtil.Rescale(vector.x, vector2.x, vector3.x, 0f, maxCanvasWidth);
		float y = MathUtil.Rescale(vector.y, vector2.y, vector3.y, heightOffset - maxCanvasHeight, heightOffset);
		return new Vector2(x, y);
	}
}
