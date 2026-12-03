using System;
using UnityEngine;

public class FreezeHook : MonoBehaviour
{
	public FreezeDelegate enableFreeze;

	private void Awake()
	{
		foreach (IFreezable item in InterfaceHelper.ScanFor<IFreezable>(base.gameObject))
		{
			enableFreeze = (FreezeDelegate)Delegate.Combine(enableFreeze, new FreezeDelegate(item.EnableFreeze));
		}
	}
}
