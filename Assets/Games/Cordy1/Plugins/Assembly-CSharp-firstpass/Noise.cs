using System;
using UnityEngine;

[Serializable]
public class Noise
{
	public int octaveCount = 1;

	public float persistence = 1f;

	public float baseAmplitude = 1f;

	public float baseFrequency = 1f;

	public int seed;

	private float CubicInterpolation(float v0, float v1, float v2, float v3, float x)
	{
		return (v3 - v2 - (v0 - v1)) * x * x * x + (v0 - v1 - (v3 - v2 - (v0 - v1))) * x * x + (v2 - v0) * x + v1;
	}

	private float CosInterpolation(float a, float b, float x)
	{
		return a + (b - a) * ((1f - Mathf.Cos(x * (float)Math.PI)) * 0.5f);
	}

	private float Generate(int x)
	{
		if (seed == 0)
		{
			seed = UnityEngine.Random.Range(1, 1073741823);
		}
		x = (x + seed << 13) ^ (x + seed);
		return (float)(1.0 - (double)((x * (x * x * 15731 + 789221) + 1376312589) & 0x7FFFFFFF) / 1073741824.0);
	}

	private float GenerateSmooth(int x)
	{
		return 0.5f * Generate(x) + 0.25f * Generate(x - 1) + 0.25f * Generate(x + 1);
	}

	private float GenerateCubicInterpolated(float x)
	{
		int num = (int)x;
		return CubicInterpolation(GenerateSmooth(num - 1), GenerateSmooth(num), GenerateSmooth(num + 1), GenerateSmooth(num + 2), x - (float)num);
	}

	private float GenerateCosInterpolated(float x)
	{
		int num = (int)x;
		return CosInterpolation(GenerateSmooth(num), GenerateSmooth(num + 1), x - (float)num);
	}

	public float Perlin(float x)
	{
		float num = 0f;
		float num2 = baseFrequency;
		float num3 = baseAmplitude;
		for (int i = 0; i < octaveCount; i++)
		{
			num += GenerateCubicInterpolated(x * num2) * num3;
			num3 *= persistence;
			num2 += num2;
		}
		return num;
	}
}
