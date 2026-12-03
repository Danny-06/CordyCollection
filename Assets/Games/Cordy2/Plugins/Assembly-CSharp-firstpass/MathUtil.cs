using System.Collections.Generic;
using UnityEngine;

public class MathUtil
{
	public const float Epsilon = 1E-30f;

	public static float Abs(float x)
	{
		if (x < 0f)
		{
			x = 0f - x;
		}
		return x;
	}

	public static float Dist(float x, float y)
	{
		return Abs(x - y);
	}

	public static bool NearEqual(float x, float y, float epsilon = 0.0001f)
	{
		return Dist(x, y) <= epsilon;
	}

	public static bool NearZero(float x, float epsilon = 0.0001f)
	{
		return Abs(x) <= epsilon;
	}

	public static float Lerp(float from, float to, float t)
	{
		return from + (to - from) * t;
	}

	public static float InverseLerp(float from, float to, float value)
	{
		return (value - from) / (to - from);
	}

	public static float Rescale(float value, float sourceFrom, float sourceTo, float destFrom, float destTo)
	{
		return Lerp(destFrom, destTo, InverseLerp(sourceFrom, sourceTo, value));
	}

	public static float Clamp(float value, float min, float max)
	{
		return (value < min) ? min : ((!(value > max)) ? value : max);
	}

	public static float Clamp01(float value)
	{
		return (value < 0f) ? 0f : ((!(value > 1f)) ? value : 1f);
	}

	public static float Wrap01(float value)
	{
		if (value < 0f || value >= 1f)
		{
			value -= Mathf.Floor(value);
		}
		return value;
	}

	public static float Wrap0N(float value, float n)
	{
		if (value < 0f || value >= n)
		{
			value -= Mathf.Floor(value / n) * n;
		}
		return value;
	}

	public static float DistWrapped01(float x, float y)
	{
		float num = Wrap01(x - y);
		if (num <= 0.5f)
		{
			return num;
		}
		return 1f - num;
	}

	public static float DistWrapped0N(float x, float y, float n)
	{
		float num = Wrap0N(x - y, n);
		if (num <= n * 0.5f)
		{
			return num;
		}
		return n - num;
	}

	public static float DiffWrappedPlusMinusHalf(float x, float y, float n)
	{
		float num = n * 0.5f;
		float num2;
		for (num2 = x - y; num2 < 0f - num; num2 += n)
		{
		}
		while (num2 > num)
		{
			num2 -= n;
		}
		return num2;
	}

	public static float DiffWrappedPlusMinusHalf(float x, float y)
	{
		float num = Wrap01(x - y);
		if (num <= 0.5f)
		{
			return num;
		}
		return num - 1f;
	}

	public static float LerpClamped(float from, float to, float t)
	{
		return from + (to - from) * Clamp01(t);
	}

	public static float InverseLerpClamped(float from, float to, float value)
	{
		return Clamp01((value - from) / (to - from));
	}

	public static float RescaleClamped(float value, float sourceFrom, float sourceTo, float destFrom, float destTo)
	{
		return LerpClamped(destFrom, destTo, InverseLerp(sourceFrom, sourceTo, value));
	}

	public static bool InRange(float value, float from, float to)
	{
		return value >= from && value < to;
	}

	public static bool InWrappedRange(float value, float from, float to)
	{
		if (from <= to)
		{
			return value >= from && value < to;
		}
		return value >= from || value < to;
	}

	public static bool RangesOverlap(float aFrom, float aTo, float bFrom, float bTo)
	{
		return aTo >= bFrom && aFrom <= bTo;
	}

	public static bool WrappedRangesOverlap(float aFrom, float aTo, float bFrom, float bTo)
	{
		if (aFrom <= aTo)
		{
			if (bFrom <= bTo)
			{
				return aTo >= bFrom && aFrom <= bTo;
			}
			return aTo >= bFrom || aFrom <= bTo;
		}
		if (bFrom <= bTo)
		{
			return bTo >= aFrom || bFrom <= aTo;
		}
		return true;
	}

	public static float Max(float a, float b)
	{
		return (!(a >= b)) ? b : a;
	}

	public static float Min(float a, float b)
	{
		return (!(a <= b)) ? b : a;
	}

	public static float Round(float x)
	{
		return Mathf.Floor(x + 0.5f);
	}

	public static float Cross(Vector2 a, Vector2 b)
	{
		return a.x * b.y - a.y * b.x;
	}

	public static Vector2 CrossWithZ(Vector2 a)
	{
		return new Vector2(0f - a.y, a.x);
	}

	public static float DivideToScalar(Vector2 num, Vector2 denom)
	{
		if (Abs(denom.x) >= Abs(denom.y))
		{
			return num.x / denom.x;
		}
		return num.y / denom.y;
	}

	public static Vector3 Lerp(Vector3 from, Vector3 to, float t)
	{
		return from + (to - from) * t;
	}

	public static Vector3 Clamp(Vector3 value, Vector3 min, Vector3 max)
	{
		value.x = Clamp(value.x, min.x, max.x);
		value.y = Clamp(value.y, min.y, max.y);
		value.z = Clamp(value.z, min.z, max.z);
		return value;
	}

	public static Vector3 Clamp01(Vector3 value)
	{
		value.x = Clamp01(value.x);
		value.y = Clamp01(value.y);
		value.z = Clamp01(value.z);
		return value;
	}

	public static Vector3 Max(Vector3 value1, Vector3 value2)
	{
		value1.x = Max(value1.x, value2.x);
		value1.y = Max(value1.y, value2.y);
		value1.z = Max(value1.z, value2.z);
		return value1;
	}

	public static Vector3 Min(Vector3 value1, Vector3 value2)
	{
		value1.x = Min(value1.x, value2.x);
		value1.y = Min(value1.y, value2.y);
		value1.z = Min(value1.z, value2.z);
		return value1;
	}

	public static Vector3 LerpClamped(Vector3 from, Vector3 to, float t)
	{
		return from + (to - from) * Clamp01(t);
	}

	public static Vector3 Rescale(Vector3 value, float dist)
	{
		return value.normalized * dist;
	}

	public static Vector2 Rescale(Vector2 value, float dist)
	{
		return value.normalized * dist;
	}

	public static Vector3 DivideXYZ(Vector3 numer, Vector3 denom)
	{
		numer.x /= denom.x;
		numer.y /= denom.y;
		numer.z /= denom.z;
		return numer;
	}

	public static bool Equals(Color a, Color b)
	{
		return a.r == b.r && ((a.g == b.g) & (a.b == b.b)) && a.a == b.a;
	}

	public static bool EqualsRGB(Color a, Color b)
	{
		return a.r == b.r && ((a.g == b.g) & (a.b == b.b));
	}

	public static Color Scale(Color a, Color b)
	{
		a.r *= b.r;
		a.g *= b.g;
		a.b *= b.b;
		a.a *= b.a;
		return a;
	}

	public static Color ScaleRGB(Color a, Color b)
	{
		a.r *= b.r;
		a.g *= b.g;
		a.b *= b.b;
		return a;
	}

	public static Color Scale(Color a, float b)
	{
		a.r *= b;
		a.g *= b;
		a.b *= b;
		a.a *= b;
		return a;
	}

	public static Color ScaleRGB(Color a, float b)
	{
		a.r *= b;
		a.g *= b;
		a.b *= b;
		return a;
	}

	public static Color Lerp(Color from, Color to, float t)
	{
		from.r = Lerp(from.r, to.r, t);
		from.g = Lerp(from.g, to.g, t);
		from.b = Lerp(from.b, to.b, t);
		from.a = Lerp(from.a, to.a, t);
		return from;
	}

	public static Color LerpRGB(Color from, Color to, float t)
	{
		from.r = Lerp(from.r, to.r, t);
		from.g = Lerp(from.g, to.g, t);
		from.b = Lerp(from.b, to.b, t);
		return from;
	}

	public static Color LerpClamped(Color from, Color to, float t)
	{
		from.r = LerpClamped(from.r, to.r, t);
		from.g = LerpClamped(from.g, to.g, t);
		from.b = LerpClamped(from.b, to.b, t);
		from.a = LerpClamped(from.a, to.a, t);
		return from;
	}

	public static Color LerpClampedRGB(Color from, Color to, float t)
	{
		from.r = LerpClamped(from.r, to.r, t);
		from.g = LerpClamped(from.g, to.g, t);
		from.b = LerpClamped(from.b, to.b, t);
		return from;
	}

	public static int Abs(int x)
	{
		if (x < 0)
		{
			x = -x;
		}
		return x;
	}

	public static int Dist(int x, int y)
	{
		return Abs(x - y);
	}

	public static int Clamp(int value, int min, int max)
	{
		return (value < min) ? min : ((value <= max) ? value : max);
	}

	public static int Max(int a, int b)
	{
		return (a < b) ? b : a;
	}

	public static int Min(int a, int b)
	{
		return (a > b) ? b : a;
	}

	public static int Wrap0N(int value, int n)
	{
		if (value < 0 || value >= n)
		{
			value %= n;
			if (value < 0)
			{
				value += n;
			}
		}
		return value;
	}

	public static void Shuffle<T>(T[] array, int length = -1)
	{
		if (length < 0)
		{
			length = array.Length;
		}
		for (int num = length; num > 1; num--)
		{
			int num2 = Random.Range(0, num);
			T val = array[num2];
			array[num2] = array[num - 1];
			array[num - 1] = val;
		}
	}

	public static void Shuffle<T>(List<T> list, int length = -1)
	{
		if (length < 0)
		{
			length = list.Count;
		}
		for (int num = length; num > 1; num--)
		{
			int index = Random.Range(0, num);
			T value = list[index];
			list[index] = list[num - 1];
			list[num - 1] = value;
		}
	}

	public static int LCM(int a, int b)
	{
		if (a == 1)
		{
			return b;
		}
		int num = a;
		int num2 = b;
		while (num != num2)
		{
			if (num < num2)
			{
				num += a;
			}
			else
			{
				num2 += b;
			}
		}
		return num;
	}
}
