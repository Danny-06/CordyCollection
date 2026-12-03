using UnityEngine;

[AddComponentMenu("Parametric/Parametric Transform")]
public class ParametricTransform : MonoBehaviour
{
	public Parametric curve;

	public Vector3 up = Vector3.up;

	private Transform mRoot;

	private void Awake()
	{
		mRoot = base.transform;
	}

	public void SetPosition(float u)
	{
		if (mRoot == null)
		{
			mRoot = base.transform;
		}
		if (curve != null)
		{
			mRoot.position = curve.PositionAt(u);
		}
	}

	public void SetPositionAndOrientation(float u)
	{
		if (curve != null)
		{
			mRoot.position = curve.PositionAt(u);
			mRoot.rotation = Quaternion.LookRotation(curve.DirectionAt(u), up);
		}
	}
}
