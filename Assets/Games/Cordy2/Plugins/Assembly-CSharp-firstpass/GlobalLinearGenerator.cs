using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

[AddComponentMenu("Signals/Global Linear Generator")]
public class GlobalLinearGenerator : Dispatcher, IDynamicActor
{
	public enum Status
	{
		Idle = 0,
		PlayAndLoop = 1,
		RewindAndLoop = 2,
		SeesawLoop = 3
	}

	private sealed class ListDynamicActions_003Ec__Iterator145 : IEnumerable<string>, IEnumerator<string>, IDisposable, IEnumerator, IEnumerable
	{
		internal int _003Ci_003E__0;

		internal int _0024PC;

		internal string _0024current;

		internal GlobalLinearGenerator _003C_003Ef__this;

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
			return ((System.Collections.Generic.IEnumerable<string>)this).GetEnumerator();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (Interlocked.CompareExchange(ref _0024PC, 0, -2) == -2)
			{
				return this;
			}
			ListDynamicActions_003Ec__Iterator145 obj = new ListDynamicActions_003Ec__Iterator145();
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

	public float ratio;

	public float Ratio
	{
		get
		{
			return ratio;
		}
	}

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__Iterator145 obj = new ListDynamicActions_003Ec__Iterator145();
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

	public void PlayAndLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			status = Status.PlayAndLoop;
		}
	}

	public void RewindAndLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			status = Status.RewindAndLoop;
		}
	}

	public void SeesawLoop(Dispatcher sender)
	{
		if ((bool)this)
		{
			status = Status.SeesawLoop;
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

	private float GetFactor()
	{
		float num = Time.time / duration;
		switch (status)
		{
		case Status.PlayAndLoop:
			return num - Mathf.Floor(num);
		case Status.RewindAndLoop:
			return 0f - num - Mathf.Floor(0f - num);
		case Status.SeesawLoop:
			return MathUtil.Abs(2f * (num - Mathf.Floor(num + 0.5f)));
		default:
			return ratio;
		}
	}

	private void LateUpdate()
	{
		if (!paused)
		{
			ratio = GetFactor();
		}
	}
}
