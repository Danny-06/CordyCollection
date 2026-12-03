using UnityEngine;

public abstract class Parametric : MonoBehaviour
{
	public enum OverflowMode
	{
		Clamp = 0,
		Loop = 1,
		Extrapolate = 2
	}

	public OverflowMode overflowMode;

	public bool invertDirection;

	public Vector3 PositionAt(float u)
	{
		u = ((!invertDirection) ? u : (1f - u));
		if (u < 0f)
		{
			switch (overflowMode)
			{
			case OverflowMode.Clamp:
				return GetPositionAt(0f);
			case OverflowMode.Loop:
				return GetPositionAt(u % 1f + 1f);
			case OverflowMode.Extrapolate:
				return GetPositionAt(u);
			}
		}
		else if (u > 1f)
		{
			switch (overflowMode)
			{
			case OverflowMode.Clamp:
				return GetPositionAt(1f);
			case OverflowMode.Loop:
				return GetPositionAt(u % 1f);
			case OverflowMode.Extrapolate:
				return GetPositionAt(u);
			}
		}
		return GetPositionAt(u);
	}

	public Vector3 DirectionAt(float u)
	{
		u = ((!invertDirection) ? u : (1f - u));
		if (u < 0f)
		{
			switch (overflowMode)
			{
			case OverflowMode.Clamp:
				return GetDirectionAt(0f);
			case OverflowMode.Loop:
				return GetDirectionAt(u % 1f + 1f);
			case OverflowMode.Extrapolate:
				return GetDirectionAt(u);
			}
		}
		else if (u > 1f)
		{
			switch (overflowMode)
			{
			case OverflowMode.Clamp:
				return GetDirectionAt(1f);
			case OverflowMode.Loop:
				return GetDirectionAt(u % 1f);
			case OverflowMode.Extrapolate:
				return GetDirectionAt(u);
			}
		}
		return GetDirectionAt(u);
	}

	public abstract Vector3 GetPositionAt(float u);

	public abstract Vector3 GetDirectionAt(float u);
}
