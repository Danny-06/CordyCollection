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

	private sealed class ListDynamicActions_003Ec__Iterator146 : IEnumerable<string>, IEnumerator<string>, IDisposable, IEnumerator, IEnumerable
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
			ListDynamicActions_003Ec__Iterator146 obj = new ListDynamicActions_003Ec__Iterator146();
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
				if ((bool)_003C_003Ef__this && _003C_003Ef__this.durations != null)
				{
					_003Ci_003E__0 = 0;
					goto IL_008e;
				}
				goto IL_00a6;
			case 1u:
				{
					_003Ci_003E__0++;
					goto IL_008e;
				}
				IL_008e:
				if (_003Ci_003E__0 < _003C_003Ef__this.durations.Length)
				{
					_0024current = "SetDurationTo" + _003C_003Ef__this.durations[_003Ci_003E__0];
					_0024PC = 1;
					return true;
				}
				goto IL_00a6;
				IL_00a6:
				_0024PC = -1;
				break;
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

	public Status status;

	public float duration = 0.5f;

	public float[] durations;

	public bool paused;

	public bool randomStartPosiitonSeesawLoop = true;

	private CoroutineHandle coroutine;

	private bool mResuming;

	public float ratio;

	private bool started;

	public float Ratio
	{
		get
		{
			return ratio;
		}
	}

	public event Callback onPlayStart;

	public event Callback onPlayEnd;

	public event Callback onRewindEnd;

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__Iterator146 obj = new ListDynamicActions_003Ec__Iterator146();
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
			StopAllSequences();
			ratio = 0f;
		}
	}

	public void SetToEnd(Dispatcher sender)
	{
		if ((bool)this)
		{
			StopAllSequences();
			ratio = 0f;
		}
	}

	public void PlayAndStop(Dispatcher sender)
	{
		if ((bool)this)
		{
			StopAllSequences();
			if (ratio < 1f)
			{
				StartResumableCoroutine(DoPlayAndStop(true));
			}
		}
	}

	public void RewindAndStop(Dispatcher sender)
	{
		if ((bool)this)
		{
			StopAllSequences();
			if (ratio > 0f)
			{
				StartResumableCoroutine(DoRewindAndStop(true));
			}
		}
	}

	public void PlayAndLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			StopAllSequences();
			StartResumableCoroutine(DoPlayAndLoop());
		}
	}

	public void RewindAndLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			StopAllSequences();
			StartResumableCoroutine(DoRewindAndLoop());
		}
	}

	public void Seesaw(Dispatcher sender)
	{
		if ((bool)this)
		{
			StopAllSequences();
			StartResumableCoroutine(DoSeesaw());
		}
	}

	public void SeesawLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			StopAllSequences();
			StartResumableCoroutine(DoSeesawLoop());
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
		while (ratio < 1f)
		{
			yield return null;
			while (paused)
			{
				yield return null;
			}
			ratio += speed * Time.deltaTime;
		}
		ratio = 1f;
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
			ratio += speed * Time.deltaTime;
			while (ratio > 1f)
			{
				ratio--;
			}
		}
	}

	private IEnumerator DoRewindAndStop(bool emitEvent)
	{
		status = Status.RewindAndStop;
		float speed = 1f / duration;
		while (ratio > 0f)
		{
			yield return null;
			while (paused)
			{
				yield return null;
			}
			ratio -= speed * Time.deltaTime;
		}
		ratio = 0f;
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
			ratio -= speed * Time.deltaTime;
			while (ratio < 0f)
			{
				ratio++;
			}
		}
	}

	private IEnumerator DoSeesaw()
	{
		status = Status.Seesaw;
		yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoPlayAndStop(false), SequenceType.Normal, true);
		yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoRewindAndStop(false), SequenceType.Normal, true);
	}

	private IEnumerator DoSeesawLoop()
	{
		status = Status.SeesawLoop;
		if (randomStartPosiitonSeesawLoop)
		{
			ratio = UnityEngine.Random.Range(0f, 1f);
		}
		while (true)
		{
			yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoPlayAndStop(false), SequenceType.Normal, true);
			yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoRewindAndStop(false), SequenceType.Normal, true);
		}
	}

	private void Start()
	{
		if (!started)
		{
			switch (status)
			{
			case Status.PlayAndLoop:
				StartResumableCoroutine(DoPlayAndLoop());
				break;
			case Status.PlayAndStop:
				StartResumableCoroutine(DoPlayAndStop(true));
				break;
			case Status.RewindAndLoop:
				StartResumableCoroutine(DoRewindAndLoop());
				break;
			case Status.RewindAndStop:
				StartResumableCoroutine(DoRewindAndStop(true));
				break;
			case Status.Seesaw:
				StartResumableCoroutine(DoSeesaw());
				break;
			case Status.SeesawLoop:
				StartResumableCoroutine(DoSeesawLoop());
				break;
			}
		}
	}

	private CoroutineHandle StartResumableCoroutine(IEnumerator ienumerator)
	{
		UpdateMgr.Inst.StartSequence(ref coroutine, base.gameObject, ienumerator, SequenceType.Normal, true);
		return coroutine;
	}

	private void StopAllSequences()
	{
		if (coroutine != null)
		{
			UpdateMgr.Inst.StopSequence(coroutine);
			coroutine = null;
		}
		started = true;
	}

	private void OnEnable()
	{
		if (UpdateMgr.Inst != null)
		{
			UpdateMgr.Inst.ResumeSequence(coroutine);
		}
	}
}
