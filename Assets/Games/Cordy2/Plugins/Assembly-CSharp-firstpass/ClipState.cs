using System;
using System.Collections.Generic;
using UnityEngine;

public class ClipState : DynamicDispatcher, IAnimationState
{
	[Serializable]
	public class EventData
	{
		public string eventName;

		public float time;

		public bool ShouldFire(float prevTime, float nextTime)
		{
			return prevTime <= time && nextTime > time;
		}
	}

	public string overwriteName = string.Empty;

	public AnimationClip clip;

	public WrapMode wrapMode = WrapMode.ClampForever;

	public float speed = 1f;

	public Transform mixingTransform;

	public AnimationBlendMode blendMode;

	public float defaultBlendTime = 0.1f;

	public string nextAnimation = string.Empty;

	public BlendData[] blendData;

	public float time;

	public float startTime;

	public EventData[] eventData;

	private AnimationState mAnimationState;

	private int mEnableCount;

	private Dictionary<string, BlendData> mBlendDict = new Dictionary<string, BlendData>();

	private float mTime;

	private bool mUpdated;

	private bool mSkipNotify;

	public event Delegates.Action<ClipState> onStart;

	public event Delegates.Action<ClipState> onEnd;

	MonoBehaviour IAnimationState.GetMonoBehaviour()
	{
		return this;
	}

	public void Initialize(Animation animation)
	{
		if (overwriteName == string.Empty)
		{
			overwriteName = clip.name;
		}
		mAnimationState = animation[overwriteName];
		if (mAnimationState == null)
		{
			animation.AddClip(clip, overwriteName);
			mAnimationState = animation[overwriteName];
		}
		if (speed >= 0f)
		{
			mTime = startTime;
		}
		else
		{
			mTime = clip.length;
		}
		mAnimationState.enabled = false;
		mAnimationState.weight = 0f;
		mAnimationState.wrapMode = wrapMode;
		mAnimationState.time = mTime;
		mAnimationState.speed = 0f;
		mAnimationState.layer = 0;
		mAnimationState.blendMode = blendMode;
		if (mixingTransform != null)
		{
			mAnimationState.AddMixingTransform(mixingTransform);
		}
		mEnableCount = 0;
		for (int i = 0; i < blendData.Length; i++)
		{
			if (blendData[i].from != null)
			{
				mBlendDict.Add(blendData[i].from, blendData[i]);
			}
		}
	}

	public string GetName()
	{
		if (overwriteName != string.Empty)
		{
			return overwriteName;
		}
		if (clip == null)
		{
			return string.Empty;
		}
		return clip.name;
	}

	public void ClearWeight()
	{
		mAnimationState.weight = 0f;
		mUpdated = false;
	}

	[NotSignal]
	public void SetWeight(float weight)
	{
		mAnimationState.weight += weight;
	}

	public IAnimationState UpdateState(TimeCategory timeType)
	{
		if (clip == null)
		{
			return null;
		}
		if (mUpdated)
		{
			return this;
		}
		mUpdated = true;
		mAnimationState.time = mTime;
		float num = speed * RealTime.DeltaFor(timeType);
		if (num >= 0f)
		{
			float nextTime = mTime + num;
			for (int i = 0; i < eventData.Length; i++)
			{
				if (eventData[i].ShouldFire(mTime, nextTime))
				{
					Raise(eventData[i].eventName);
				}
			}
			mTime = nextTime;
			if (mTime >= clip.length)
			{
				AnimationPlayer component = GetComponent<AnimationPlayer>();
				if (!mSkipNotify && (wrapMode == WrapMode.Once || wrapMode == WrapMode.ClampForever))
				{
					component.NotifyAnimEnded(this);
				}
				if (wrapMode == WrapMode.Once)
				{
					SetEnable(false);
					if (nextAnimation != string.Empty)
					{
						IAnimationState animationState = component.GetAnimation(nextAnimation);
						animationState.SetEnable(true);
						return animationState;
					}
					return null;
				}
				if (wrapMode == WrapMode.ClampForever)
				{
					if (nextAnimation.Length > 0)
					{
						component.BlendTo(nextAnimation);
					}
					mSkipNotify = true;
				}
				else if (wrapMode == WrapMode.Loop)
				{
					mTime -= clip.length;
					for (int j = 0; j < eventData.Length; j++)
					{
						if (eventData[j].ShouldFire(0f, mTime))
						{
							Raise(eventData[j].eventName);
						}
					}
				}
				else if (wrapMode == WrapMode.PingPong)
				{
					speed = 0f - speed;
					mTime = clip.length - (mTime - clip.length);
					for (int k = 0; k < eventData.Length; k++)
					{
						if (eventData[k].ShouldFire(mTime, clip.length))
						{
							Raise(eventData[k].eventName);
						}
					}
				}
			}
		}
		else
		{
			float prevTime = mTime + num;
			for (int l = 0; l < eventData.Length; l++)
			{
				if (eventData[l].ShouldFire(prevTime, mTime))
				{
					Raise(eventData[l].eventName);
				}
			}
			mTime = prevTime;
			if (mTime < 0f)
			{
				AnimationPlayer component2 = GetComponent<AnimationPlayer>();
				if (!mSkipNotify && (wrapMode == WrapMode.Once || wrapMode == WrapMode.ClampForever))
				{
					component2.NotifyAnimEnded(this);
				}
				if (wrapMode == WrapMode.Once)
				{
					SetEnable(false);
					if (nextAnimation != string.Empty)
					{
						IAnimationState animationState2 = component2.GetAnimation(nextAnimation);
						animationState2.SetEnable(true);
						return animationState2;
					}
					return null;
				}
				if (wrapMode == WrapMode.ClampForever)
				{
					mSkipNotify = true;
				}
				else if (wrapMode == WrapMode.Loop)
				{
					mTime += clip.length;
					for (int m = 0; m < eventData.Length; m++)
					{
						if (eventData[m].ShouldFire(mTime, clip.length))
						{
							Raise(eventData[m].eventName);
						}
					}
				}
				else if (wrapMode == WrapMode.PingPong)
				{
					speed = 0f - speed;
					mTime = 0f - mTime;
					for (int n = 0; n < eventData.Length; n++)
					{
						if (eventData[n].ShouldFire(1E-30f, mTime))
						{
							Raise(eventData[n].eventName);
						}
					}
				}
			}
		}
		return this;
	}

	[NotSignal]
	public float GetBlendTime(IAnimationState previousState)
	{
		string key = ((previousState == null) ? string.Empty : previousState.GetName());
		if (mBlendDict.ContainsKey(key))
		{
			return mBlendDict[key].duration;
		}
		return defaultBlendTime;
	}

	public void SetEnable(bool enable)
	{
		if (enable)
		{
			if (mEnableCount == 0)
			{
				mAnimationState.enabled = true;
				if (onStart != null)
				{
					onStart(this);
				}
			}
			mSkipNotify = false;
			mEnableCount++;
			return;
		}
		mEnableCount--;
		if (mEnableCount == 0)
		{
			mAnimationState.enabled = false;
			if (onEnd != null)
			{
				onEnd(this);
			}
			if (speed >= 0f)
			{
				mTime = 0f;
			}
			else
			{
				mTime = clip.length;
			}
		}
	}

	public bool IsPlaying()
	{
		return mAnimationState.enabled;
	}

	[NotSignal]
	public void SetNormalizedTime(float time)
	{
		mTime = time * clip.length;
		mAnimationState.normalizedTime = time;
	}

	[NotSignal]
	public float GetNormalizedTime()
	{
		return mAnimationState.normalizedTime;
	}

	[NotSignal]
	public float GetTime()
	{
		return mAnimationState.time;
	}

	[NotSignal]
	public float GetLength()
	{
		return mAnimationState.length;
	}

	[NotSignal]
	public float GetCurrentTime()
	{
		if (mAnimationState != null)
		{
			return mTime;
		}
		return 0f;
	}

	[NotSignal]
	public float GetCurrentSpeed()
	{
		if (mAnimationState != null)
		{
			return mAnimationState.speed;
		}
		return 0f;
	}

	public IAnimationState GetNextState()
	{
		return this;
	}

	public void SetLayer(int layer)
	{
		mAnimationState.layer = layer;
	}

	[NotSignal]
	public float GetCurrentWeight()
	{
		return mAnimationState.weight;
	}

	public override IEnumerable<string> ListDynamicEvents()
	{
		if (eventData == null)
		{
			yield break;
		}
		for (int i = 0; i < eventData.Length; i++)
		{
			if (eventData[i].eventName.Length > 0)
			{
				yield return eventData[i].eventName;
			}
		}
	}
}
