using System.Collections.Generic;
using UnityEngine;

public class BreakerHook : ReloadableMonoBehaviour
{
	private IBreaker[] mBreakers;

	public bool Break(Vector3? breakPos)
	{
		for (int i = 0; i < mBreakers.Length; i++)
		{
			if (mBreakers[i].CanBreak(breakPos))
			{
				return true;
			}
		}
		return false;
	}

	public void OnBreak()
	{
		for (int i = 0; i < mBreakers.Length; i++)
		{
			mBreakers[i].OnBreak();
		}
	}

	private void Awake()
	{
		List<IBreaker> list = new List<IBreaker>();
		foreach (IBreaker item in InterfaceHelper.ScanFor<IBreaker>(base.gameObject))
		{
			list.Add(item);
		}
		if (list.Count == 0)
		{
			Transform parent = base.transform.parent;
			while (parent != null && list.Count == 0)
			{
				foreach (IBreaker item2 in InterfaceHelper.ScanFor<IBreaker>(parent.gameObject))
				{
					list.Add(item2);
				}
				parent = parent.parent;
			}
		}
		mBreakers = list.ToArray();
	}
}
