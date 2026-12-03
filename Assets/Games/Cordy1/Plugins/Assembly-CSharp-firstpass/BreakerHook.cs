using System.Collections.Generic;
using UnityEngine;

public class BreakerHook : MonoBehaviour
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
		mBreakers = list.ToArray();
	}
}
