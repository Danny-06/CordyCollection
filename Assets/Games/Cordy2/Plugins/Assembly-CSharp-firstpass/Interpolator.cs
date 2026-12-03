using System;
using UnityEngine;

[Serializable]
public class Interpolator
{
	public enum SlopeType
	{
		Slow = 0,
		Linear = 1,
		Fast = 2
	}

	public float duration;

	public SlopeType startSlope;

	public SlopeType endSlope;

	public float reverseDuration;

	public SlopeType reverseEndSlope;

	public SlopeType reverseStartSlope;

	[NonSerialized]
	public float t;

	[NonSerialized]
	public bool reversed;

	private float invDuration;

	private Delegates.ActionWithReturn<float, float> evalFunc;

	private Delegates.ActionWithReturn<float, float> inverseEvalFunc;

	public bool AtStart
	{
		get
		{
			return t <= 0f;
		}
	}

	public bool AtEnd
	{
		get
		{
			return t >= 1f;
		}
	}

	public Interpolator()
	{
	}

	public Interpolator(float duration, SlopeType startSlope, SlopeType endSlope, float tInitial = 0f)
	{
		this.startSlope = startSlope;
		this.endSlope = endSlope;
		this.duration = duration;
		reverseStartSlope = endSlope;
		reverseEndSlope = startSlope;
		reverseDuration = duration;
		t = tInitial;
	}

	public Interpolator(float duration, SlopeType startSlope, SlopeType endSlope, float reverseDuration, SlopeType reverseEndSlope, SlopeType reverseStartSlope, float tInitial = 0f)
	{
		this.startSlope = startSlope;
		this.endSlope = endSlope;
		this.duration = duration;
		this.reverseStartSlope = reverseStartSlope;
		this.reverseEndSlope = reverseEndSlope;
		this.reverseDuration = reverseDuration;
		t = tInitial;
	}

	public void Init()
	{
		float num = ((!reversed) ? (MathUtil.Abs(duration) + 1E-06f) : (0f - (MathUtil.Abs(reverseDuration) + 1E-06f)));
		invDuration = 1f / num;
		switch ((!reversed) ? startSlope : reverseStartSlope)
		{
		case SlopeType.Slow:
			switch ((!reversed) ? endSlope : reverseEndSlope)
			{
			case SlopeType.Slow:
				evalFunc = SlowToSlow;
				inverseEvalFunc = FastToFast;
				break;
			case SlopeType.Linear:
				evalFunc = SlowToLinear;
				inverseEvalFunc = FastToLinear;
				break;
			case SlopeType.Fast:
				evalFunc = SlowToFast;
				inverseEvalFunc = FastToSlow;
				break;
			}
			break;
		case SlopeType.Linear:
			switch ((!reversed) ? endSlope : reverseEndSlope)
			{
			case SlopeType.Slow:
				evalFunc = LinearToSlow;
				inverseEvalFunc = LinearToFast;
				break;
			case SlopeType.Linear:
				evalFunc = LinearToLinear;
				inverseEvalFunc = LinearToLinear;
				break;
			case SlopeType.Fast:
				evalFunc = LinearToFast;
				inverseEvalFunc = LinearToSlow;
				break;
			}
			break;
		case SlopeType.Fast:
			switch ((!reversed) ? endSlope : reverseEndSlope)
			{
			case SlopeType.Slow:
				evalFunc = FastToSlow;
				inverseEvalFunc = SlowToFast;
				break;
			case SlopeType.Linear:
				evalFunc = FastToLinear;
				inverseEvalFunc = SlowToLinear;
				break;
			case SlopeType.Fast:
				evalFunc = FastToFast;
				inverseEvalFunc = SlowToSlow;
				break;
			}
			break;
		}
	}

	public float Advance(float dt, float startValue, float endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return startValue + (endValue - startValue) * evalFunc(t);
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public Vector3 Advance(float dt, Vector3 startValue, Vector3 endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return startValue + (endValue - startValue) * evalFunc(t);
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public Quaternion Advance(float dt, Quaternion startValue, Quaternion endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return Quaternion.Lerp(startValue, endValue, evalFunc(t));
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public Quaternion AdvanceSlerp(float dt, Quaternion startValue, Quaternion endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return Quaternion.Slerp(startValue, endValue, evalFunc(t));
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public Color Advance(float dt, Color startValue, Color endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return startValue + (endValue - startValue) * evalFunc(t);
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public Vector2 Advance(float dt, Vector2 startValue, Vector2 endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return startValue + (endValue - startValue) * evalFunc(t);
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public Vector4 Advance(float dt, Vector4 startValue, Vector4 endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return startValue + (endValue - startValue) * evalFunc(t);
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public Vector3 AdvanceSlerp(float dt, Vector3 startValue, Vector3 endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return Vector3.Slerp(startValue, endValue, evalFunc(t));
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public Vector3 AdvanceLerpNormalized(float dt, Vector3 startNormal, Vector3 endNormal)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return (startNormal + (endNormal - startNormal) * evalFunc(t)).normalized;
			}
			t = 0f;
			return startNormal;
		}
		t = 1f;
		return endNormal;
	}

	public int Advance(float dt, int startValue, int endValue)
	{
		t += dt * invDuration;
		if (t < 1f)
		{
			if (t > 0f)
			{
				return (int)((float)startValue + (float)(endValue - startValue) * evalFunc(t) + 0.5f);
			}
			t = 0f;
			return startValue;
		}
		t = 1f;
		return endValue;
	}

	public void SetReverse(bool reverse)
	{
		if (reversed != reverse)
		{
			reversed = reverse;
			float obj = evalFunc(t);
			Init();
			t = inverseEvalFunc(obj);
		}
	}

	public static float SlowToSlow(float t)
	{
		return 0.5f - 0.5f * Mathf.Cos(t * (float)Math.PI);
	}

	public static float SlowToLinear(float t)
	{
		return t * t;
	}

	public static float SlowToFast(float t)
	{
		return 1f - Mathf.Sqrt(1f - t * t);
	}

	public static float LinearToSlow(float t)
	{
		float num = 1f - t;
		return 1f - num * num;
	}

	public static float LinearToLinear(float t)
	{
		return t;
	}

	public static float LinearToFast(float t)
	{
		return 1f - Mathf.Sqrt(1f - t);
	}

	public static float FastToSlow(float t)
	{
		float num = 1f - t;
		return Mathf.Sqrt(1f - num * num);
	}

	public static float FastToLinear(float t)
	{
		return Mathf.Sqrt(t);
	}

	public static float FastToFast(float t)
	{
		return Mathf.Acos(1f - t - t) * (1f / (float)Math.PI);
	}
}
