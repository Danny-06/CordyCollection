using UnityEngine;

public struct QuadraticBezier
{
	public Vector3 p0;

	public Vector3 p1;

	public Vector3 p2;

	public Vector3 ValueAt(float u)
	{
		return (1f - u) * (1f - u) * p0 + 2f * (1f - u) * u * p1 + u * u * p2;
	}

	public Vector3 DerivAt(float u)
	{
		return 2f * (1f - u) * (p1 - p0) + 2f * u * (p2 - p1);
	}
}
