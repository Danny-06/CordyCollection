using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class Choice : ReloadableMonoBehaviour, IDynamicActor
{
	private sealed class ListDynamicActions_003Ec__Iterator110 : IEnumerable<string>, IEnumerator<string>, IDisposable, IEnumerator, IEnumerable
	{
		internal IEnumerator _003C_0024s_464_003E__0;

		internal Transform _003Ct_003E__1;

		internal int _0024PC;

		internal string _0024current;

		internal Choice _003C_003Ef__this;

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
			ListDynamicActions_003Ec__Iterator110 obj = new ListDynamicActions_003Ec__Iterator110();
			obj._003C_003Ef__this = _003C_003Ef__this;
			return obj;
		}

		public bool MoveNext()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			bool flag = false;
			switch (num)
			{
			case 0u:
				if ((bool)_003C_003Ef__this)
				{
					_003C_0024s_464_003E__0 = _003C_003Ef__this.transform.GetEnumerator();
					num = 4294967293u;
					goto case 1u;
				}
				goto IL_00c7;
			case 1u:
				try
				{
					switch (num)
					{
					default:
						if (_003C_0024s_464_003E__0.MoveNext())
						{
							_003Ct_003E__1 = (Transform)_003C_0024s_464_003E__0.Current;
							_0024current = _003Ct_003E__1.gameObject.name;
							_0024PC = 1;
							flag = true;
							goto IL_00d0;
						}
						break;
					}
				}
				finally
				{
					if (!flag)
					{
						IDisposable disposable = _003C_0024s_464_003E__0 as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				goto IL_00c7;
			default:
				{
					return false;
				}
				IL_00d0:
				return true;
				IL_00c7:
				_0024PC = -1;
				goto default;
			}
		}

		[DebuggerHidden]
		public void Dispose()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 1u:
				try
				{
					break;
				}
				finally
				{
					IDisposable disposable = _003C_0024s_464_003E__0 as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			case 0u:
				break;
			}
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public Transform childToEnable;

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__Iterator110 obj = new ListDynamicActions_003Ec__Iterator110();
		obj._003C_003Ef__this = this;
		obj._0024PC = -2;
		return obj;
	}

	void IDynamicActor.DoAction(Dispatcher sender, string action)
	{
		foreach (Transform item in base.transform)
		{
			if (item.name == action && item != childToEnable)
			{
				Transform[] componentsInChildren = childToEnable.GetComponentsInChildren<Transform>();
				foreach (Transform transform2 in componentsInChildren)
				{
					transform2.gameObject.SetActive(false);
				}
				Transform[] componentsInChildren2 = item.GetComponentsInChildren<Transform>(true);
				foreach (Transform transform3 in componentsInChildren2)
				{
					transform3.gameObject.SetActive(true);
				}
				childToEnable = item;
			}
		}
	}

	private void Start()
	{
		if (childToEnable == null)
		{
			return;
		}
		foreach (Transform item in base.transform)
		{
			if (item != childToEnable)
			{
				Transform[] componentsInChildren = item.GetComponentsInChildren<Transform>();
				foreach (Transform transform2 in componentsInChildren)
				{
					transform2.gameObject.SetActive(false);
				}
			}
		}
	}
}
