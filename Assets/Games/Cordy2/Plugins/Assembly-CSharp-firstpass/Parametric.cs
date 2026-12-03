using UnityEngine;

public abstract class Parametric : ReloadableMonoBehaviour
{
	public enum OverflowMode
	{
		Clamp = 0,
		Loop = 1,
		Extrapolate = 2
	}

	public OverflowMode overflowMode;

	public bool invertDirection;

	private bool mArcLengthDirty = true;

	private float mArcLength = 1f;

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

	public Vector3 DerivAt(float u)
	{
		u = ((!invertDirection) ? u : (1f - u));
		if (u < 0f)
		{
			switch (overflowMode)
			{
			case OverflowMode.Clamp:
				return GetDerivAt(0f);
			case OverflowMode.Loop:
				return GetDerivAt(u % 1f + 1f);
			case OverflowMode.Extrapolate:
				return GetDerivAt(u);
			}
		}
		else if (u > 1f)
		{
			switch (overflowMode)
			{
			case OverflowMode.Clamp:
				return GetDerivAt(1f);
			case OverflowMode.Loop:
				return GetDerivAt(u % 1f);
			case OverflowMode.Extrapolate:
				return GetDerivAt(u);
			}
		}
		return GetDerivAt(u);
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

	public abstract Vector3 GetDerivAt(float u);

	public abstract Vector3 GetDirectionAt(float u);

	public float GetArcLength()
	{
		if (mArcLengthDirty)
		{
			mArcLength = ComputeArcLength();
			mArcLengthDirty = false;
		}
		return mArcLength;
	}

	public void SetArcLengthDirty()
	{
		mArcLengthDirty = true;
	}

	public virtual float ComputeArcLength()
	{
		float num = 0f;
		float num2 = 0f;
		Vector3 vector = GetPositionAt(0f);
		for (int i = 0; i < 256; i++)
		{
			num += 1f / 256f;
			Vector3 positionAt = GetPositionAt(num);
			num2 += (positionAt - vector).magnitude;
			vector = positionAt;
		}
		return num2;
	}
}
