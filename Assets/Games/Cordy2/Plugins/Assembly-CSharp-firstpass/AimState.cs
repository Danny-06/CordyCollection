using System;
using UnityEngine;

public class AimState : ReloadableMonoBehaviour, IAnimationState
{
	[Serializable]
	public class AnimationData
	{
		public string nameOverride;

		public AnimationClip clip;

		public float degrees;

		internal AnimationState state;
	}

	public string overrideName = "aim";

	public float blendTime;

	public float degrees;

	public float speed = 1f;

	public float startTime = 0.5f;

	public WrapMode wrapMode = WrapMode.Once;

	public AnimationData[] clips;

	private AnimationData mBase;

	private AnimationData mNext;

	private float mWeight;

	private int mEnabledCount;

	private float mTime;

	MonoBehaviour IAnimationState.GetMonoBehaviour()
	{
		return this;
	}

	void IAnimationState.Initialize(Animation animation)
	{
		AnimationData[] array = clips;
		foreach (AnimationData animationData in array)
		{
			string newName = ((animationData.nameOverride.Length <= 0) ? animationData.clip.name : animationData.nameOverride);
			animation.AddClip(animationData.clip, newName);
			animationData.state = animation[newName];
			animationData.state.wrapMode = wrapMode;
			animationData.state.speed = 0f;
		}
		mTime = startTime;
	}

	string IAnimationState.GetName()
	{
		return overrideName;
	}

	void IAnimationState.ClearWeight()
	{
		mWeight = 0f;
	}

	void IAnimationState.SetWeight(float weight)
	{
		mWeight = weight;
	}

	IAnimationState IAnimationState.UpdateState(TimeCategory timeType)
	{
		if (mEnabledCount == 0)
		{
			return null;
		}
		SetDegrees();
		if (mBase == null)
		{
			return null;
		}
		float num = ComputeRatio();
		mTime += speed * RealTime.DeltaFor(timeType);
		mBase.state.time = mTime;
		if (mNext == null)
		{
			mBase.state.weight = mWeight;
		}
		else
		{
			mNext.state.time = mTime;
			mBase.state.weight = (1f - num) * mWeight;
			mNext.state.weight = num * mWeight;
		}
		return this;
	}

	float IAnimationState.GetBlendTime(IAnimationState previousState)
	{
		return blendTime;
	}

	void IAnimationState.SetEnable(bool enable)
	{
		if (enable)
		{
			mEnabledCount++;
			if (mEnabledCount == 1)
			{
				if (mBase != null && mBase.state != null)
				{
					mBase.state.enabled = true;
				}
				if (mNext != null && mNext.state != null)
				{
					mNext.state.enabled = true;
				}
			}
		}
		else
		{
			if (mEnabledCount <= 0)
			{
				return;
			}
			mEnabledCount--;
			if (mEnabledCount == 0)
			{
				mTime = startTime;
				if (mBase != null && mBase.state != null)
				{
					mBase.state.enabled = false;
				}
				if (mNext != null && mNext.state != null)
				{
					mNext.state.enabled = false;
				}
			}
		}
	}

	bool IAnimationState.IsPlaying()
	{
		return true;
	}

	void IAnimationState.SetNormalizedTime(float time)
	{
	}

	float IAnimationState.GetNormalizedTime()
	{
		return 0f;
	}

	float IAnimationState.GetTime()
	{
		return 0f;
	}

	float IAnimationState.GetLength()
	{
		return 0f;
	}

	IAnimationState IAnimationState.GetNextState()
	{
		return this;
	}

	void IAnimationState.SetLayer(int layer)
	{
	}

	float IAnimationState.GetCurrentWeight()
	{
		return mWeight;
	}

	private void SetDegrees()
	{
		if (degrees <= clips[0].degrees)
		{
			SetBaseNext(clips[0], null);
		}
		else if (degrees >= clips[clips.Length - 1].degrees)
		{
			SetBaseNext(clips[clips.Length - 1], null);
		}
		else
		{
			if (mBase != null && mNext != null && mBase.degrees < degrees && mNext.degrees > degrees)
			{
				return;
			}
			for (int i = 1; i < clips.Length; i++)
			{
				if (clips[i].degrees > degrees)
				{
					SetBaseNext(clips[i - 1], clips[i]);
					break;
				}
			}
		}
	}

	private void SetBaseNext(AnimationData b, AnimationData n)
	{
		if (mEnabledCount > 0)
		{
			if (mBase != null && mBase != b && mBase != n && mBase.state != null)
			{
				mBase.state.enabled = false;
			}
			if (mNext != null && mNext != b && mNext != n && mNext.state != null)
			{
				mNext.state.enabled = false;
			}
			if (b != null && b != mBase && b != mNext && b.state != null)
			{
				b.state.enabled = true;
			}
			if (n != null && n != mBase && n != mNext && n.state != null)
			{
				n.state.enabled = true;
			}
		}
		mBase = b;
		mNext = n;
	}

	private float ComputeRatio()
	{
		if (mNext == null)
		{
			return 0f;
		}
		return Mathf.Clamp01(Mathf.InverseLerp(mBase.degrees, mNext.degrees, degrees));
	}
}
