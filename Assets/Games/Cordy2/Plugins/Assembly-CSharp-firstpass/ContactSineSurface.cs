using UnityEngine;

public class ContactSineSurface : DynamicSurface
{
	public float displacementFactor = 1f;

	public float gravitySagDist = 0.5f;

	public float sagLimit = -4f;

	public float massCap = 1f;

	public float flatDist = 0.8f;

	public float FactorWithOvershoot(float factor)
	{
		return Mathf.Sin(factor * 2f) * 1.0997502f;
	}

	public float CalculateSag(float relativeX, float magnitude)
	{
		if (relativeX <= -1f || relativeX >= 1f)
		{
			return 0f;
		}
		float num = relativeX * relativeX - 1f;
		return (0f - magnitude) * num * num;
	}

	public float CalculateDistributedSag(float relativeX, float magnitude)
	{
		if (relativeX <= -1f || relativeX >= 1f)
		{
			return 0f;
		}
		return magnitude * (Mathf.Cos(relativeX) - 0.5403023f) * -2.1753426f;
	}

	public override float GetLocalYAt(float localX)
	{
		float num = 0f;
		if (localX > -1f && localX < 1f)
		{
			int count = contactBodies.Count;
			for (int i = 0; i < count; i++)
			{
				ContactBody contactBody = contactBodies[i];
				if (!(contactBody.groundedFactor < 0.001f))
				{
					float num2 = WorldToLocalX(contactBody.worldX);
					float relativeX = num2 - localX;
					float magnitude = FactorWithOvershoot(contactBody.groundedFactor) * MathUtil.Min(massCap, contactBody.mass) * displacementFactor;
					float num3 = CalculateSag(relativeX, magnitude);
					float num4 = num2 * (1f + flatDist * inverseHalfWidth);
					num3 *= MathUtil.Max(0f, 1f - num4 * num4);
					num += num3;
				}
			}
			num += CalculateDistributedSag(localX, gravitySagDist);
			if (num < sagLimit)
			{
				num = sagLimit;
			}
			if (num > 0f - sagLimit)
			{
				num = 0f - sagLimit;
			}
			float num5 = localX * (1f + flatDist * inverseHalfWidth);
			num *= MathUtil.Max(0f, 1f - num5 * num5);
		}
		return num;
	}
}
