using System;

public class FreezeHook : ReloadableMonoBehaviour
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
