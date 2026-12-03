using UnityEngine;

[AddComponentMenu("Parametric/Point")]
public class Point : Parametric
{
	public Transform point;

	public override Vector3 GetPositionAt(float u)
	{
		return point.position;
	}

	public override Vector3 GetDerivAt(float u)
	{
		return Vector3.zero;
	}

	public override Vector3 GetDirectionAt(float u)
	{
		return Vector3.zero;
	}

	public override float ComputeArcLength()
	{
		return 0f;
	}

	private void Awake()
	{
		if (!point)
		{
			point = base.transform;
		}
	}
}
