using UnityEngine;

public struct CubicBezier
{
	public Vector3 p0;

	public Vector3 p1;

	public Vector3 p2;

	public Vector3 p3;

	public Vector3 ValueAt(float u)
	{
		return (1f - u) * (1f - u) * (1f - u) * p0 + 3f * (1f - u) * (1f - u) * u * p1 + 3f * (1f - u) * u * u * p2 + u * u * u * p3;
	}

	public Vector3 DerivAt(float u)
	{
		return 3f * ((u - 1f) * (1f - u) * p0 + (1f - 4f * u + 3f * u * u) * p1 + (2f * u - 3f * u * u) * p2 + u * u * p3);
	}

	public static CubicBezier FromNodes(BezierNode inNode, BezierNode outNode)
	{
		CubicBezier result = default(CubicBezier);
		result.p0 = inNode.position;
		result.p1 = inNode.InControl;
		result.p2 = outNode.OutControl;
		result.p3 = outNode.position;
		return result;
	}
}
