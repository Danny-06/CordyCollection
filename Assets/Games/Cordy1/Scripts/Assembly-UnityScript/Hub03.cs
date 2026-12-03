using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class Hub03 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024DoAction_002411 : GenericGenerator<object>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					PauseManager.Inst.Pause();
					MonoBehaviour.print("1");
					result = (YieldDefault(2) ? 1 : 0);
					break;
				case 2:
					MonoBehaviour.print("2");
					result = (YieldDefault(3) ? 1 : 0);
					break;
				case 3:
					MonoBehaviour.print("3");
					PauseManager.Inst.Unpause();
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024();
		}
	}

	public virtual void SomeAction(Dispatcher sender)
	{
		StartCoroutine(DoAction());
	}

	public virtual IEnumerator DoAction()
	{
		return new _0024DoAction_002411().GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
