using UnityEngine;

internal class TransitionState : IAnimationState
{
	private IAnimationState mFrom;

	private IAnimationState mTo;

	private float mCurrent;

	private float mDuration;

	private float mWeight;

	public TransitionState(IAnimationState from, IAnimationState to)
	{
		mFrom = from;
		mTo = to;
		mCurrent = 0f;
		mWeight = 0f;
		mDuration = to.GetBlendTime(mFrom.GetNextState());
		mTo.SetEnable(true);
	}

	MonoBehaviour IAnimationState.GetMonoBehaviour()
	{
		return null;
	}

	public void Initialize(Animation animation)
	{
	}

	public string GetName()
	{
		if (mFrom != null)
		{
			if (mTo != null)
			{
				return "(" + mFrom.GetName() + " -> " + mTo.GetName() + ")";
			}
			return "(" + mFrom.GetName() + " -> None)";
		}
		if (mTo != null)
		{
			return "(None -> " + mTo.GetName() + ")";
		}
		return "(None)";
	}

	public void ClearWeight()
	{
		if (mFrom != null)
		{
			mFrom.ClearWeight();
		}
		if (mTo != null)
		{
			mTo.ClearWeight();
		}
	}

	public void SetWeight(float weight)
	{
		mWeight = weight;
		if (mTo == null && mFrom != null)
		{
			mFrom.SetWeight(weight);
		}
		else if (mTo != null && mFrom == null)
		{
			mTo.SetWeight(weight);
		}
		else if (!IsPlaying())
		{
			if (mTo != null)
			{
				mTo.SetWeight(weight);
			}
		}
		else if (mTo != null && mFrom != null)
		{
			float num = Mathf.Clamp(mCurrent / mDuration, 0f, 1f);
			mFrom.SetWeight((1f - num) * weight);
			mTo.SetWeight(num * weight);
		}
	}

	public IAnimationState UpdateState(TimeCategory timeType)
	{
		if (!IsPlaying())
		{
			if (mFrom != null)
			{
				mFrom.SetEnable(false);
			}
			if (mTo != null)
			{
				mTo = mTo.UpdateState(timeType);
			}
			return mTo;
		}
		if (mFrom != null)
		{
			mFrom = mFrom.UpdateState(timeType);
		}
		if (mTo != null)
		{
			mTo = mTo.UpdateState(timeType);
		}
		mCurrent += RealTime.DeltaFor(timeType);
		return this;
	}

	public void SetEnable(bool enable)
	{
		if (mFrom != null)
		{
			mFrom.SetEnable(enable);
		}
		if (mTo != null)
		{
			mTo.SetEnable(enable);
		}
	}

	public float GetBlendTime(IAnimationState previousState)
	{
		return mDuration;
	}

	public bool IsPlaying()
	{
		return mDuration != 0f && mCurrent <= mDuration;
	}

	public void SetNormalizedTime(float time)
	{
		if (mFrom != null)
		{
			mFrom.SetNormalizedTime(time);
		}
		if (mTo != null)
		{
			mTo.SetNormalizedTime(time);
		}
	}

	public float GetNormalizedTime()
	{
		if (mTo != null)
		{
			return mTo.GetNormalizedTime();
		}
		return 0f;
	}

	public float GetTime()
	{
		if (mTo != null)
		{
			return mTo.GetTime();
		}
		return 0f;
	}

	public float GetLength()
	{
		if (mTo != null)
		{
			return mTo.GetLength();
		}
		return 0f;
	}

	public IAnimationState GetNextState()
	{
		return mTo;
	}

	public void SetLayer(int layer)
	{
		if (mFrom != null)
		{
			mFrom.SetLayer(layer);
		}
		if (mTo != null)
		{
			mTo.SetLayer(layer);
		}
	}

	public float GetCurrentWeight()
	{
		return mWeight;
	}
}
