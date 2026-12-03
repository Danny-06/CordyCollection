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

	public override Vector3 GetDirectionAt(float u)
	{
		return (end.position - start.position).normalized;
	}

	private void OnDrawGizmos()
	{
		if (!(start == null) && !(end == null))
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(start.position, end.position);
		}
	}
}
