using UnityEngine;

public struct CubicBezier
{
	public Vector3 p0;

	public Vector3 p1;

	public Vector3 p2;

	public Vector3 p3;

	public Vector3 ValueAt(float u)
	{
		float num = 1f - u;
		float num2 = num * num;
		float num3 = num2 * num;
		float num4 = u * u;
		float num5 = num4 * u;
		return num3 * p0 + 3f * num2 * u * p1 + 3f * num * num4 * p2 + num5 * p3;
	}

	public Vector3 DerivAt(float u)
	{
		float num = u * u;
		return 3f * ((u - 1f) * (1f - u) * p0 + (1f - 4f * u + 3f * num) * p1 + (2f * u - 3f * num) * p2 + num * p3);
	}

	public void ValueAndDerivAt(float u, out Vector3 value, out Vector3 deriv)
	{
		float num = 1f - u;
		float num2 = num * num;
		float num3 = num2 * num;
		float num4 = u * u;
		float num5 = num4 * u;
		float num6 = 3f * num4;
		value = num3 * p0 + 3f * num2 * u * p1 + num * num6 * p2 + num5 * p3;
		deriv = 3f * ((0f - num2) * p0 + (1f - 4f * u + num6) * p1 + (2f * u - num6) * p2 + num4 * p3);
	}

	public static CubicBezier FromNodes(BezierNode inNode, BezierNode outNode)
	{
		return new CubicBezier
		{
			p0 = inNode.position,
			p1 = inNode.InControl,
			p2 = outNode.OutControl,
			p3 = outNode.position
		};
	}

	public float CalculateApproximateArcLength(int numIters, float inverseNumIters)
	{
		float num = 0f;
		float num2 = 0f;
		Vector3 vector = ValueAt(0f);
		for (int i = 0; i < numIters; i++)
		{
			num2 += inverseNumIters;
			Vector3 vector2 = ValueAt(num2);
			num += (vector2 - vector).magnitude;
			vector = vector2;
		}
		return num;
	}
}
