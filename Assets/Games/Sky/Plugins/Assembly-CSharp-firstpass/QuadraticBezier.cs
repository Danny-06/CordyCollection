using UnityEngine;

public struct QuadraticBezier
{
	public Vector3 p0;

	public Vector3 p1;

	public Vector3 p2;

	public Vector3 ValueAt(float u)
	{
		float num = 1f - u;
		return num * num * p0 + 2f * num * u * p1 + u * u * p2;
	}

	public Vector3 DerivAt(float u)
	{
		return 2f * (1f - u) * (p1 - p0) + 2f * u * (p2 - p1);
	}

	public void ValueAndDerivAt(float u, out Vector3 value, out Vector3 deriv)
	{
		float num = 1f - u;
		float num2 = 2f * u;
		value = num * num * p0 + num * num2 * p1 + u * u * p2;
		deriv = 2f * num * (p1 - p0) + num2 * (p2 - p1);
	}
}
