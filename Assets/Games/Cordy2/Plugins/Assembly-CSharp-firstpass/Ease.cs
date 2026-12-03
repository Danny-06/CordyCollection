using UnityEngine;

public class Ease
{
	public static float AdjustRate(float rate, float dt)
	{
		return 1f - Mathf.Pow(1f - rate, dt);
	}

	public static float AdjustRate2(float rate, float dt, float fps = 60f)
	{
		return Mathf.Pow(rate, 1f / (fps * dt));
	}

	public static float Towards(float curr, float target, float rate, float dt)
	{
		float num = 1f - Mathf.Pow(1f - rate, dt);
		return curr + num * (target - curr);
	}

	public static float DegreesTowards(float curr, float target, float rate, float dt)
	{
		float num = 1f - Mathf.Pow(1f - rate, dt);
		return curr + num * Mathf.DeltaAngle(curr, target);
	}

	public static Vector2 Towards(Vector2 curr, Vector2 target, float rate, float dt)
	{
		float num = 1f - Mathf.Pow(1f - rate, dt);
		curr.x += num * (target.x - curr.x);
		curr.y += num * (target.y - curr.y);
		return curr;
	}

	public static Vector3 Towards(Vector3 curr, Vector3 target, float rate, float dt)
	{
		float t = 1f - Mathf.Pow(1f - rate, dt);
		return Vector3.Lerp(curr, target, t);
	}

	public static Quaternion Towards(Quaternion curr, Quaternion target, float rate, float dt)
	{
		float t = 1f - Mathf.Pow(1f - rate, dt);
		return Quaternion.Lerp(curr, target, t);
	}

	public static Color Towards(Color curr, Color target, float rate, float dt)
	{
		float t = 1f - Mathf.Pow(1f - rate, dt);
		return Color.Lerp(curr, target, t);
	}

	public static Vector3 SlerpTowards(Vector3 curr, Vector3 target, float rate, float dt)
	{
		if ((curr - target).sqrMagnitude < 1E-05f)
		{
			return target;
		}
		float num = 1f - Mathf.Pow(1f - rate, dt);
		if (num < 1E-05f)
		{
			return curr;
		}
		if (num > 0.99999f)
		{
			return target;
		}
		return Vector3.Slerp(curr, target, num);
	}

	public static Quaternion SlerpTowards(Quaternion curr, Quaternion target, float rate, float dt)
	{
		float num = 1f - Mathf.Pow(1f - rate, dt);
		if (num < 1E-30f)
		{
			return curr;
		}
		if (num > 1f)
		{
			return target;
		}
		return Quaternion.Slerp(curr, target, num);
	}

	public static void Towards(ref Transform root, Transform target, float rate)
	{
		root.position = Towards(root.position, target.position, rate);
		root.rotation = Towards(root.rotation, target.rotation, rate);
	}

	public static float Towards(float curr, float target, float rate)
	{
		return Towards(curr, target, rate, Time.deltaTime);
	}

	public static float DegreesTowards(float curr, float target, float rate)
	{
		return DegreesTowards(curr, target, rate, Time.deltaTime);
	}

	public static Vector2 Towards(Vector2 curr, Vector2 target, float rate)
	{
		return Towards(curr, target, rate, Time.deltaTime);
	}

	public static Vector3 Towards(Vector3 curr, Vector3 target, float rate)
	{
		return Towards(curr, target, rate, Time.deltaTime);
	}

	public static Quaternion Towards(Quaternion curr, Quaternion target, float rate)
	{
		return Towards(curr, target, rate, Time.deltaTime);
	}

	public static Color Towards(Color curr, Color target, float rate)
	{
		return Towards(curr, target, rate, Time.deltaTime);
	}

	public static Vector3 SlerpTowards(Vector3 curr, Vector3 target, float rate)
	{
		return SlerpTowards(curr, target, rate, Time.deltaTime);
	}

	public static Quaternion SlerpTowards(Quaternion curr, Quaternion target, float rate)
	{
		return SlerpTowards(curr, target, rate, Time.deltaTime);
	}
}
