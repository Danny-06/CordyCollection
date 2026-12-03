using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animation))]
public class AnimationPlayer : Dispatcher
{
	public enum Layer
	{
		Base = 0,
		Overlay = 1
	}

	public string defaultAnimation;

	public TimeCategory timeType = TimeCategory.Game;

	private static int kLayerCount = Enum.GetValues(typeof(Layer)).Length;

	private int mPauseCount;

	private IAnimationState[] mCurrentAnimation = new IAnimationState[kLayerCount];

	private Dictionary<string, IAnimationState> mAnimationDict = new Dictionary<string, IAnimationState>();

	public bool HasOverlay
	{
		get
		{
			return mCurrentAnimation[1] != null;
		}
	}

	public void Pause(Dispatcher sender)
	{
		Pause();
	}

	public void Unpause(Dispatcher sender)
	{
		Unpause();
	}

	public void Pause()
	{
		mPauseCount++;
	}

	public void Unpause()
	{
		if (mPauseCount > 0)
		{
			mPauseCount--;
		}
	}

	public IAnimationState GetCurrentAnimation(Layer layer)
	{
		return mCurrentAnimation[(int)layer];
	}

	public T GetAnimation<T>(string name)
	{
		return (T)GetAnimation(name);
	}

	public IAnimationState GetAnimation(string name)
	{
		return mAnimationDict[name];
	}

	public void BlendTo(string name)
	{
		BlendTo(GetAnimation<IAnimationState>(name));
	}

	public void BlendTo(IAnimationState nextAnimation)
	{
		BlendTo(nextAnimation, Layer.Base);
	}

	public void BlendTo(IAnimationState nextAnimation, Layer layer)
	{
		if (mCurrentAnimation[(int)layer] != nextAnimation && (mCurrentAnimation[(int)layer] == null || mCurrentAnimation[(int)layer].GetNextState() != nextAnimation))
		{
			nextAnimation.SetLayer((int)layer);
			if (mCurrentAnimation[(int)layer] != null)
			{
				TransitionState transitionState = new TransitionState(mCurrentAnimation[(int)layer], nextAnimation);
				mCurrentAnimation[(int)layer] = transitionState;
			}
			else
			{
				nextAnimation.SetNormalizedTime(0f);
				nextAnimation.SetEnable(true);
				mCurrentAnimation[(int)layer] = nextAnimation;
			}
		}
	}

	public void SetTo(string name)
	{
		IAnimationState animationState = GetAnimation<IAnimationState>(name);
		if (animationState != null)
		{
			mCurrentAnimation[0].SetEnable(false);
			animationState.SetLayer(0);
			animationState.SetNormalizedTime(0f);
			animationState.SetEnable(true);
			mCurrentAnimation[0] = animationState;
		}
	}

	public void Stop(Layer layer)
	{
		if (mCurrentAnimation[(int)layer] != null)
		{
			mCurrentAnimation[(int)layer].SetEnable(false);
			mCurrentAnimation[(int)layer] = null;
		}
	}

	public IAnimationState[] GetAllAnimationState()
	{
		IAnimationState[] array = new IAnimationState[mAnimationDict.Count];
		mAnimationDict.Values.CopyTo(array, 0);
		return array;
	}

	private IAnimationState[] GetAllAnimationStateFromGameObject()
	{
		MonoBehaviour[] components = GetComponents<MonoBehaviour>();
		List<IAnimationState> list = new List<IAnimationState>(components.Length);
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i] is IAnimationState)
			{
				list.Add((IAnimationState)components[i]);
			}
		}
		return list.ToArray();
	}

	private void InitializeState(Animation anim, IAnimationState state)
	{
		state.Initialize(anim);
		mAnimationDict.Add(state.GetName(), state);
		if (defaultAnimation == state.GetName())
		{
			mCurrentAnimation[0] = state;
			mCurrentAnimation[0].SetEnable(true);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Animation component = GetComponent<Animation>();
		IAnimationState[] allAnimationStateFromGameObject = GetAllAnimationStateFromGameObject();
		for (int i = 0; i < allAnimationStateFromGameObject.Length; i++)
		{
			if (allAnimationStateFromGameObject[i] is ClipState)
			{
				InitializeState(component, allAnimationStateFromGameObject[i]);
			}
		}
		for (int j = 0; j < allAnimationStateFromGameObject.Length; j++)
		{
			if (!(allAnimationStateFromGameObject[j] is ClipState))
			{
				InitializeState(component, allAnimationStateFromGameObject[j]);
			}
		}
	}

	private void Update()
	{
		if (mPauseCount > 0)
		{
			return;
		}
		for (int i = 0; i < kLayerCount; i++)
		{
			if (mCurrentAnimation[i] != null)
			{
				mCurrentAnimation[i].ClearWeight();
				mCurrentAnimation[i].SetWeight(1f);
				IAnimationState animationState = mCurrentAnimation[i];
				IAnimationState animationState2 = mCurrentAnimation[i].UpdateState(timeType);
				if (mCurrentAnimation[i] == animationState)
				{
					mCurrentAnimation[i] = animationState2;
				}
			}
		}
	}
}
