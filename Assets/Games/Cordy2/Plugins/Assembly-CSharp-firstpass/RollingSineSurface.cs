using System;
using UnityEngine;

public class RollingSineSurface : DynamicSurface
{
	public float frequency = 1f;

	public float speed = 0.5f;

	public float magnitude = 1f;

	public float limit = -4f;

	public float flatDist = 0.8f;

	public float CalculateSag(float relativeX, float magnitude)
	{
		return magnitude * (Mathf.Cos(relativeX * (float)Math.PI) * 0.5f + 0.5f);
	}

	public override float GetLocalYAt(float localX)
	{
		float num = 0f;
		if (localX > -1f && localX < 1f)
		{
			num += CalculateSag(localX * frequency + Time.time * speed, magnitude);
			if (num < limit)
			{
				num = limit;
			}
			if (num > 0f - limit)
			{
				num = 0f - limit;
			}
			float num2 = localX * (1f + flatDist * inverseHalfWidth);
			num *= MathUtil.Max(0f, 1f - num2 * num2);
		}
		return num;
	}
}
