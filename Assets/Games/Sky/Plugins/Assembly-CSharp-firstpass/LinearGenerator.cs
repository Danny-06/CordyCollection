using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

[AddComponentMenu("Signals/Linear Generator")]
public class LinearGenerator : Dispatcher, IDynamicActor
{
	public enum Status
	{
		Idle = 0,
		PlayAndStop = 1,
		PlayAndLoop = 2,
		RewindAndStop = 3,
		RewindAndLoop = 4,
		Seesaw = 5,
		SeesawLoop = 6
	}

	private sealed class ListDynamicActions_003Ec__IteratorA5 : IEnumerator, IDisposable, IEnumerable, IEnumerable<string>, IEnumerator<string>
	{
		internal int _003Ci_003E__0;

		internal int _0024PC;

		internal string _0024current;

		internal LinearGenerator _003C_003Ef__this;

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
			ListDynamicActions_003Ec__IteratorA5 obj = new ListDynamicActions_003Ec__IteratorA5();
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
					_003Ci_003E__0 = 0;
					goto IL_007e;
				}
				goto IL_0096;
			case 1u:
				{
					_003Ci_003E__0++;
					goto IL_007e;
				}
				IL_0096:
				_0024PC = -1;
				break;
				IL_007e:
				if (_003Ci_003E__0 < _003C_003Ef__this.durations.Length)
				{
					_0024current = "SetDurationTo" + _003C_003Ef__this.durations[_003Ci_003E__0];
					_0024PC = 1;
					return true;
				}
				goto IL_0096;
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

	private const string kPrefix = "SetDurationTo";

	private Status originalStatus;

	public Status status;

	public float duration = 0.5f;

	public float[] durations;

	public bool paused;

	public bool randomStartPosiitonSeesawLoop = true;

	private float mRatio;

	private IEnumerator activeEnumerator;

	public float Ratio
	{
		get
		{
			return mRatio;
		}
	}

	public event Callback onPlayStart;

	public event Callback onPlayEnd;

	public event Callback onRewindEnd;

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__IteratorA5 obj = new ListDynamicActions_003Ec__IteratorA5();
		obj._003C_003Ef__this = this;
		obj._0024PC = -2;
		return obj;
	}

	void IDynamicActor.DoAction(Dispatcher sender, string action)
	{
		if (action.StartsWith("SetDurationTo"))
		{
			duration = float.Parse(action.Substring("SetDurationTo".Length));
		}
	}

	public void SetToStart(Dispatcher sender)
	{
		if ((bool)this)
		{
			activeEnumerator = null;
			mRatio = 0f;
		}
	}

	public void SetToEnd(Dispatcher sender)
	{
		if ((bool)this)
		{
			activeEnumerator = null;
			mRatio = 0f;
		}
	}

	public void PlayAndStop(Dispatcher sender)
	{
		if ((bool)this)
		{
			activeEnumerator = null;
			if (mRatio < 1f)
			{
				activeEnumerator = DoPlayAndStop(true);
			}
		}
	}

	public void RewindAndStop(Dispatcher sender)
	{
		if ((bool)this)
		{
			activeEnumerator = null;
			if (mRatio > 0f)
			{
				activeEnumerator = DoRewindAndStop(true);
			}
		}
	}

	public void PlayAndLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			activeEnumerator = null;
			activeEnumerator = DoPlayAndLoop();
		}
	}

	public void RewindAndLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			activeEnumerator = null;
			activeEnumerator = DoRewindAndLoop();
		}
	}

	public void Seesaw(Dispatcher sender)
	{
		if ((bool)this)
		{
			activeEnumerator = null;
			activeEnumerator = DoSeesaw();
		}
	}

	public void SeesawLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			activeEnumerator = null;
			activeEnumerator = DoSeesawLoop();
		}
	}

	public void Pause(Dispatcher sender)
	{
		if ((bool)this)
		{
			paused = true;
		}
	}

	public void Unpause(Dispatcher sender)
	{
		if ((bool)this)
		{
			paused = false;
		}
	}

	private IEnumerator DoPlayAndStop(bool emitEvent)
	{
		if (emitEvent && onPlayStart != null && status == Status.Idle)
		{
			onPlayStart(this);
		}
		status = Status.PlayAndStop;
		float speed = 1f / duration;
		while (mRatio < 1f)
		{
			yield return null;
			while (paused)
			{
				yield return null;
			}
			mRatio += speed * Time.deltaTime;
		}
		mRatio = 1f;
		if (emitEvent && onPlayEnd != null)
		{
			onPlayEnd(this);
		}
		status = Status.Idle;
	}

	private IEnumerator DoPlayAndLoop()
	{
		status = Status.PlayAndLoop;
		float speed = 1f / duration;
		while (true)
		{
			yield return null;
			while (paused)
			{
				yield return null;
			}
			mRatio += speed * Time.deltaTime;
			while (mRatio > 1f)
			{
				mRatio--;
			}
		}
	}

	private IEnumerator DoRewindAndStop(bool emitEvent)
	{
		status = Status.RewindAndStop;
		float speed = 1f / duration;
		while (mRatio > 0f)
		{
			yield return null;
			while (paused)
			{
				yield return null;
			}
			mRatio -= speed * Time.deltaTime;
		}
		mRatio = 0f;
		if (emitEvent && onRewindEnd != null)
		{
			onRewindEnd(this);
		}
		status = Status.Idle;
	}

	private IEnumerator DoRewindAndLoop()
	{
		status = Status.RewindAndLoop;
		float speed = 1f / duration;
		while (true)
		{
			yield return null;
			while (paused)
			{
				yield return null;
			}
			mRatio -= speed * Time.deltaTime;
			while (mRatio < 0f)
			{
				mRatio++;
			}
		}
	}

	private IEnumerator DoSeesaw()
	{
		status = Status.Seesaw;
		IEnumerator subEnumerator = DoPlayAndStop(false);
		while (subEnumerator.MoveNext())
		{
			yield return null;
		}
		IEnumerator subEnumerator2 = DoRewindAndStop(false);
		while (subEnumerator2.MoveNext())
		{
			yield return null;
		}
	}

	private IEnumerator DoSeesawLoop()
	{
		status = Status.SeesawLoop;
		if (randomStartPosiitonSeesawLoop)
		{
			mRatio = UnityEngine.Random.Range(0f, 1f);
		}
		while (true)
		{
			IEnumerator subEnumerator = DoPlayAndStop(false);
			while (subEnumerator.MoveNext())
			{
				yield return null;
			}
			IEnumerator subEnumerator2 = DoRewindAndStop(false);
			while (subEnumerator2.MoveNext())
			{
				yield return null;
			}
		}
	}

	private void MyStart(bool firstTime)
	{
		if (firstTime)
		{
			originalStatus = status;
		}
		switch (status)
		{
		case Status.PlayAndLoop:
			activeEnumerator = DoPlayAndLoop();
			break;
		case Status.PlayAndStop:
			activeEnumerator = DoPlayAndStop(true);
			break;
		case Status.RewindAndLoop:
			activeEnumerator = DoRewindAndLoop();
			break;
		case Status.RewindAndStop:
			activeEnumerator = DoRewindAndStop(true);
			break;
		case Status.Seesaw:
			activeEnumerator = DoSeesaw();
			break;
		case Status.SeesawLoop:
			activeEnumerator = DoSeesawLoop();
			break;
		}
	}

	private void FixedUpdate()
	{
		if (activeEnumerator != null && !activeEnumerator.MoveNext())
		{
			activeEnumerator = null;
		}
	}

	private void OnDisable()
	{
		activeEnumerator = null;
	}

	private void ResetStatus()
	{
		if (status != originalStatus)
		{
			status = originalStatus;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Spawnable.RegisterCallbacks(this, null, MyStart, null, ResetStatus);
	}
}
