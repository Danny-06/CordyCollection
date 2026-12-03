using UnityEngine;

[AddComponentMenu("Parametric/Composite Spline")]
public class CompositeSpline : Parametric
{
	public Parametric[] segments;

	public override Vector3 GetPositionAt(float u)
	{
		int index;
		GlobalToLocal(ref u, out index);
		return segments[index].PositionAt(u);
	}

	public override Vector3 GetDirectionAt(float u)
	{
		int index;
		GlobalToLocal(ref u, out index);
		return segments[index].DirectionAt(u);
	}

	public bool Contains(Parametric p)
	{
		for (int i = 0; i < segments.Length; i++)
		{
			if (segments[i] == p)
			{
				return true;
			}
		}
		return false;
	}

	private void GlobalToLocal(ref float u, out int index)
	{
		u *= segments.Length;
		index = Mathf.FloorToInt(u);
		index = Mathf.Clamp(index, 0, segments.Length - 1);
		u = Mathf.Clamp01(u - (float)index);
	}
}
