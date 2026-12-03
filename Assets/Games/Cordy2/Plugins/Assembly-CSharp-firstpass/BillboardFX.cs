using UnityEngine;

public class BillboardFX : ReloadableMonoBehaviour
{
	public enum Axis
	{
		X = 0,
		Y = 1,
		Z = 2,
		negativeX = 3,
		negativeY = 4,
		negativeZ = 5
	}

	public enum LockAxis
	{
		None = 0,
		X = 1,
		Y = 2,
		Z = 3
	}

	private Transform root;

	private Vector3 origScale;

	private Vector3 origForward;

	public Axis cameraFacingAxis = Axis.Z;

	public LockAxis lockAxis;

	public bool autoScaledown = true;

	private void Awake()
	{
		root = base.transform;
		origScale = root.localScale;
		origForward = root.forward;
		if (base.GetComponent<Renderer>() == null)
		{
			Renderer renderer = SceneHelper.FastGetComponentInChildren<Renderer>(root);
			if ((bool)renderer)
			{
				renderer.gameObject.AddComponent<BillboardFXHelper>().parent = this;
			}
		}
	}

	public void OnWillRenderObject()
	{
		Vector3 vector = -Camera.current.transform.forward;
		switch (lockAxis)
		{
		case LockAxis.X:
			vector.x = 0f;
			break;
		case LockAxis.Y:
			vector.y = 0f;
			break;
		case LockAxis.Z:
			vector.z = 0f;
			break;
		}
		switch (cameraFacingAxis)
		{
		case Axis.Z:
			root.forward = vector;
			break;
		case Axis.negativeZ:
			root.forward = -vector;
			break;
		case Axis.X:
			root.right = vector;
			break;
		case Axis.negativeX:
			root.right = -vector;
			break;
		case Axis.Y:
			root.up = vector;
			break;
		case Axis.negativeY:
			root.up = -vector;
			break;
		}
		if (autoScaledown)
		{
			Transform parent = root.parent;
			Vector3 lhs = ((!(parent == null)) ? parent.TransformDirection(Vector3.forward) : origForward);
			float f = MathUtil.Max(0f, Vector3.Dot(lhs, vector));
			root.localScale = origScale * Mathf.Sqrt(f);
		}
	}
}
