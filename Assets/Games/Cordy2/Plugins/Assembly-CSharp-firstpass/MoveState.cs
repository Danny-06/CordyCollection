using System;
using System.Collections.Generic;
using UnityEngine;

public class MoveState : ReloadableMonoBehaviour, IAnimationState
{
	[Serializable]
	public class AnimationData
	{
		public string nameOverride;

		public AnimationClip clip;

		public float speed;

		[HideInInspector]
		public float normalizedSpeed;
	}

	public string stateName = "MoveState";

	public float speed;

	public float defaultBlendtime = 1f;

	public BlendData[] blendData;

	public AnimationData[] animations;

	private AnimationState[] mAnimationStates;

	private int mAnimationCount;

	private float mWeight;

	private bool mEnabled;

	private int mEnableCount;

	private int mLow;

	private int mHigh;

	private float mNormalizedTime;

	private Dictionary<string, BlendData> mBlendDict = new Dictionary<string, BlendData>();

	MonoBehaviour IAnimationState.GetMonoBehaviour()
	{
		return this;
	}

	public void Initialize(Animation animation)
	{
		speed = 0f;
		mEnabled = false;
		mEnableCount = 0;
		if (animations.Length > 0)
		{
			mAnimationCount = animations.Length;
			mAnimationStates = new AnimationState[mAnimationCount];
			for (int i = 0; i < mAnimationCount; i++)
			{
				string nameOverride = animations[i].nameOverride;
				if (nameOverride == null || nameOverride == string.Empty)
				{
					nameOverride = animations[i].clip.name;
				}
				mAnimationStates[i] = animation[nameOverride];
				if (mAnimationStates[i] == null)
				{
					animation.AddClip(animations[i].clip, nameOverride);
					mAnimationStates[i] = animation[nameOverride];
				}
				mAnimationStates[i].enabled = false;
				mAnimationStates[i].weight = 0f;
				mAnimationStates[i].wrapMode = WrapMode.Loop;
				mAnimationStates[i].time = 0f;
				mAnimationStates[i].speed = 1f;
				mAnimationStates[i].layer = 0;
				mAnimationStates[i].blendMode = AnimationBlendMode.Blend;
				animations[i].normalizedSpeed = mAnimationStates[i].normalizedSpeed;
				mAnimationStates[i].speed = 0f;
			}
			mAnimationStates[0].enabled = true;
		}
		for (int j = 0; j < blendData.Length; j++)
		{
			if (blendData[j].from != null)
			{
				mBlendDict[blendData[j].from] = blendData[j];
			}
		}
	}

	public string GetName()
	{
		return stateName;
	}

	public void ClearWeight()
	{
		mWeight = 0f;
	}

	public int GetLowId()
	{
		return mLow;
	}

	public int GetHighId()
	{
		return mHigh;
	}

	[NotSignal]
	public void SetWeight(float weight)
	{
		mWeight = weight;
	}

	private void GetNextLowAndHigh(out int low, out int high)
	{
		low = 0;
		high = mAnimationCount - 1;
		for (int i = 0; i < mAnimationCount; i++)
		{
			if (speed >= animations[i].speed)
			{
				low = i;
			}
			if (speed <= animations[i].speed)
			{
				high = i;
				break;
			}
		}
	}

	private float CalculateRatio()
	{
		if (mLow == mHigh)
		{
			return 1f;
		}
		float num = speed - animations[mLow].speed;
		float num2 = animations[mHigh].speed - animations[mLow].speed;
		return Mathf.Clamp(num / num2, 0f, 1f);
	}

	public IAnimationState UpdateState(TimeCategory timeType)
	{
		if (!mEnabled)
		{
			return null;
		}
		if (speed < 0f)
		{
			speed = 0f;
		}
		int low;
		int high;
		GetNextLowAndHigh(out low, out high);
		if (mHigh != high || mLow != low)
		{
			mAnimationStates[mLow].enabled = false;
			mAnimationStates[mHigh].enabled = false;
			mAnimationStates[mLow].weight = 0f;
			mAnimationStates[mHigh].weight = 0f;
			mAnimationStates[low].enabled = true;
			mAnimationStates[high].enabled = true;
			mLow = low;
			mHigh = high;
		}
		float num = CalculateRatio();
		float num2 = Mathf.Lerp(animations[mLow].normalizedSpeed, animations[mHigh].normalizedSpeed, num);
		if (PauseManager.Inst.IsPaused() && mLow == 0 && num < 0.1f)
		{
			mNormalizedTime += num2 * RealTime.DeltaTime;
		}
		else
		{
			mNormalizedTime += num2 * RealTime.DeltaFor(timeType);
		}
		if (mLow == mHigh)
		{
			mAnimationStates[mLow].normalizedTime = mNormalizedTime;
			mAnimationStates[mLow].weight = mWeight;
		}
		else
		{
			mAnimationStates[mLow].normalizedTime = mNormalizedTime;
			mAnimationStates[mLow].weight = (1f - num) * mWeight;
			mAnimationStates[mHigh].normalizedTime = mNormalizedTime;
			mAnimationStates[mHigh].weight = num * mWeight;
		}
		return this;
	}

	public void SetEnable(bool enable)
	{
		if (enable)
		{
			if (mEnableCount == 0)
			{
				mEnabled = true;
				mAnimationStates[mLow].enabled = true;
				mAnimationStates[mHigh].enabled = true;
			}
			mEnableCount++;
		}
		else
		{
			mEnableCount--;
			if (mEnableCount == 0)
			{
				mEnabled = false;
				mAnimationStates[mLow].enabled = false;
				mAnimationStates[mHigh].enabled = false;
			}
		}
	}

	public float GetBlendTime(IAnimationState previousState)
	{
		string key = ((previousState == null) ? string.Empty : previousState.GetName());
		if (mBlendDict.ContainsKey(key))
		{
			return mBlendDict[key].duration;
		}
		return defaultBlendtime;
	}

	public bool IsPlaying()
	{
		return true;
	}

	[NotSignal]
	public void SetNormalizedTime(float time)
	{
		mNormalizedTime = time;
	}

	[NotSignal]
	public float GetNormalizedTime()
	{
		return mNormalizedTime;
	}

	[NotSignal]
	public float GetTime()
	{
		return 0f;
	}

	[NotSignal]
	public float GetLength()
	{
		return 0f;
	}

	public IAnimationState GetNextState()
	{
		return this;
	}

	public void SetLayer(int layer)
	{
	}

	[NotSignal]
	public float GetCurrentWeight()
	{
		return mWeight;
	}
}
