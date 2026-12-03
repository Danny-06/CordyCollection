using UnityEngine;

[AddComponentMenu("Parametric/Line")]
public class Line : Parametric
{
	public Transform start;

	public Transform end;

	public override Vector3 GetPositionAt(float u)
	{
		return Vector3.Lerp(start.position, end.position, u);
	}

	public override Vector3 GetDerivAt(float u)
	{
		return end.position - start.position;
	}

	public override Vector3 GetDirectionAt(float u)
	{
		return (end.position - start.position).normalized;
	}

	public override float ComputeArcLength()
	{
		return (GetPositionAt(1f) - GetPositionAt(0f)).magnitude;
	}
}
