using UnityEngine;

[AddComponentMenu("Parametric/Composite Spline")]
public class CompositeSpline : Parametric
{
	public Parametric[] segments;

	public float[] segmentWeights;

	public override Vector3 GetPositionAt(float u)
	{
		int index;
		GlobalToLocal(ref u, out index);
		return segments[index].PositionAt(u);
	}

	public override Vector3 GetDerivAt(float u)
	{
		int index;
		GlobalToLocal(ref u, out index);
		return segments[index].DerivAt(u);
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
		int num = segments.Length;
		if (segmentWeights.Length < num)
		{
			u *= num;
			index = Mathf.FloorToInt(u);
			index = Mathf.Clamp(index, 0, num - 1);
			u = Mathf.Clamp01(u - (float)index);
			return;
		}
		u = MathUtil.Clamp01(u);
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			float num3 = segmentWeights[i];
			float num4 = num2 + num3;
			if (num4 >= u)
			{
				u -= num2;
				u /= num3;
				index = i;
				return;
			}
			num2 = num4;
		}
		u = 1f;
		index = num - 1;
	}

	private void Awake()
	{
		int num = segments.Length;
		if (segmentWeights.Length >= num)
		{
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				num2 += segmentWeights[i];
			}
			for (int j = 0; j < num; j++)
			{
				segmentWeights[j] /= num2;
			}
		}
	}
}
