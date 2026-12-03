using UnityEngine;

public struct Complex
{
	public float x;

	public float y;

	public Complex Conjugate
	{
		get
		{
			Complex result = default(Complex);
			result.x = x;
			result.y = 0f - y;
			return result;
		}
	}

	public Quaternion QuaternionY
	{
		get
		{
			return Quaternion.AngleAxis(Radians * 57.29578f, Vector3.down);
		}
	}

	public float Radians
	{
		get
		{
			return Mathf.Atan2(y, x);
		}
	}

	public float Length
	{
		get
		{
			return Mathf.Sqrt(x * x + y * y);
		}
	}

	public static Complex Zero
	{
		get
		{
			Complex result = default(Complex);
			result.x = 0f;
			result.y = 0f;
			return result;
		}
	}

	public static Complex One
	{
		get
		{
			Complex result = default(Complex);
			result.x = 1f;
			result.y = 0f;
			return result;
		}
	}

	public Complex(float x, float y)
	{
		this.x = x;
		this.y = y;
	}

	public static Complex Rotation(float radians)
	{
		Complex result = default(Complex);
		result.x = Mathf.Cos(radians);
		result.y = Mathf.Sin(radians);
		return result;
	}

	public static Complex RotationY(Vector3 normal)
	{
		Complex result = default(Complex);
		result.x = normal.x;
		result.y = normal.z;
		return result;
	}

	public void Normalize()
	{
		float num = 1f / Length;
		x *= num;
		y *= num;
	}

	public static Complex operator *(Complex l, Complex r)
	{
		Complex result = default(Complex);
		result.x = l.x * r.x - l.y * r.y;
		result.y = l.x * r.y + l.y * r.x;
		return result;
	}
}
