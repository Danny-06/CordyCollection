using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

[RequireComponent(typeof(Animation))]
public class AnimationPlayer : Dispatcher, IDynamicActor
{
	public enum Layer
	{
		Base = 0,
		Overlay = 1
	}

	private sealed class ListDynamicActions_003Ec__Iterator1 : IEnumerable<string>, IEnumerator<string>, IDisposable, IEnumerator, IEnumerable
	{
		internal IAnimationState[] _003Canims_003E__0;

		internal int _003Ccount_003E__1;

		internal int _003Ci_003E__2;

		internal int _0024PC;

		internal string _0024current;

		internal AnimationPlayer _003C_003Ef__this;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cstring_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _0024current;
			}
		}

		[DebuggerHidden]
		private string System_002ECollections_002EGeneric_002EIEnumerator_003Cstring_003E_002Eget_Current()
		{
			return _0024current;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (Interlocked.CompareExchange(ref _0024PC, 0, -2) == -2)
			{
				return this;
			}
			ListDynamicActions_003Ec__Iterator1 obj = new ListDynamicActions_003Ec__Iterator1();
			obj._003C_003Ef__this = _003C_003Ef__this;
			return obj;
		}

		public bool MoveNext()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 0u:
				if ((bool)_003C_003Ef__this)
				{
					_003Canims_003E__0 = _003C_003Ef__this.GetAllAnimationStateFromGameObject();
					_003Ccount_003E__1 = _003Canims_003E__0.Length;
					_003Ci_003E__2 = 0;
					goto IL_008e;
				}
				goto IL_009f;
			case 1u:
				{
					_003Ci_003E__2++;
					goto IL_008e;
				}
				IL_009f:
				_0024PC = -1;
				break;
				IL_008e:
				if (_003Ci_003E__2 < _003Ccount_003E__1)
				{
					_0024current = _003Canims_003E__0[_003Ci_003E__2].GetName();
					_0024PC = 1;
					return true;
				}
				goto IL_009f;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_0024PC = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public string defaultAnimation;

	public TimeCategory timeType = TimeCategory.Game;

	private static int kLayerCount = Enum.GetValues(typeof(Layer)).Length;

	private int mPauseCount;

	private IAnimationState[] mCurrentAnimation = new IAnimationState[kLayerCount];

	private Dictionary<string, IAnimationState> mAnimationDict = new Dictionary<string, IAnimationState>();

	private List<IAnimationState> endingAnimsQueue;

	private IAnimationState mStoredStateAnim;

	private IAnimationState mCurStateAnim;

	public bool HasOverlay
	{
		get
		{
			return mCurrentAnimation[1] != null;
		}
	}

	public IAnimationState CurrentAnimState
	{
		get
		{
			return mCurStateAnim;
		}
	}

	public event Delegates.Action<IAnimationState> onExit;

	public event Delegates.Action<IAnimationState> onEnter;

	public event Delegates.Action<IAnimationState> onAnimEnd;

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__Iterator1 obj = new ListDynamicActions_003Ec__Iterator1();
		obj._003C_003Ef__this = this;
		obj._0024PC = -2;
		return obj;
	}

	void IDynamicActor.DoAction(Dispatcher sender, string action)
	{
		if (mAnimationDict.ContainsKey(action))
		{
			BlendTo(action);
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

	public T GetAnimationIfExists<T>(string name) where T : class
	{
		return GetAnimationIfExists(name) as T;
	}

	public IAnimationState GetAnimation(string name)
	{
		return mAnimationDict[name];
	}

	public IAnimationState GetAnimationIfExists(string name)
	{
		IAnimationState value;
		mAnimationDict.TryGetValue(name, out value);
		return value;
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
			if (layer == Layer.Base)
			{
				ChangeStateAnim(nextAnimation);
			}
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
			ChangeStateAnim(animationState);
			mCurrentAnimation[0].SetEnable(false);
			animationState.SetLayer(0);
			animationState.SetNormalizedTime(0f);
			animationState.SetEnable(true);
			mCurrentAnimation[0] = animationState;
		}
	}

	public void SetTo(IAnimationState anim)
	{
		ChangeStateAnim(anim);
		mCurrentAnimation[0].SetEnable(false);
		if (anim != null)
		{
			anim.SetLayer(0);
			anim.SetNormalizedTime(0f);
			anim.SetEnable(true);
		}
		mCurrentAnimation[0] = anim;
	}

	public void Stop(Layer layer)
	{
		if (mCurrentAnimation[(int)layer] != null)
		{
			ChangeStateAnim(null);
			mCurrentAnimation[(int)layer].SetEnable(false);
			mCurrentAnimation[(int)layer] = null;
		}
	}

	private void OnDisable()
	{
		mStoredStateAnim = mCurStateAnim;
		Stop(Layer.Base);
		Stop(Layer.Overlay);
	}

	private void OnEnable()
	{
		if (mStoredStateAnim != null)
		{
			BlendTo(mStoredStateAnim);
		}
		mStoredStateAnim = null;
	}

	public IAnimationState[] GetAllAnimationState()
	{
		IAnimationState[] array = new IAnimationState[mAnimationDict.Count];
		mAnimationDict.Values.CopyTo(array, 0);
		return array;
	}

	public IAnimationState[] GetAllAnimationStateFromGameObject()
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
		string text = state.GetName();
		if (mAnimationDict.ContainsKey(text))
		{
			UnityEngine.Debug.LogError(SceneHelper.FullPathName(base.transform) + " already contains state " + text);
			return;
		}
		mAnimationDict.Add(text, state);
		if (defaultAnimation == text)
		{
			mCurrentAnimation[0] = state;
			mCurrentAnimation[0].SetEnable(true);
			mCurStateAnim = mCurrentAnimation[0];
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mAnimationDict.Clear();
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
		endingAnimsQueue = new List<IAnimationState>();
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
		int count = endingAnimsQueue.Count;
		for (int j = 0; j < count; j++)
		{
			if (onAnimEnd != null)
			{
				onAnimEnd(endingAnimsQueue[j]);
			}
		}
		endingAnimsQueue.Clear();
	}

	private void ChangeStateAnim(IAnimationState newAnim)
	{
		if (mCurStateAnim != null && onExit != null)
		{
			onExit(mCurStateAnim);
		}
		if (newAnim != null && onEnter != null)
		{
			onEnter(newAnim);
		}
		mCurStateAnim = newAnim;
	}

	internal void NotifyAnimEnded(IAnimationState anim)
	{
		endingAnimsQueue.Add(anim);
	}
}
