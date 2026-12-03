using System;

public class FreezeTrigger : Trigger<FreezeHook>
{
	public bool isFrozen;

	public event Callback onFreezed;

	public event Callback onUnfreezed;

	private event FreezeDelegate enableFreeze;

	public void Freeze(Dispatcher sender)
	{
		if (!isFrozen)
		{
			isFrozen = true;
			if (enableFreeze != null)
			{
				enableFreeze(true, this);
			}
			if (onFreezed != null)
			{
				onFreezed(this);
			}
		}
	}

	public void Unfreeze(Dispatcher sender)
	{
		if (isFrozen)
		{
			isFrozen = false;
			if (enableFreeze != null)
			{
				enableFreeze(false, this);
			}
			if (onUnfreezed != null)
			{
				onUnfreezed(this);
			}
		}
	}

	protected override void OnEnter(FreezeHook hook)
	{
		if (hook.enableFreeze != null)
		{
			if (isFrozen)
			{
				hook.enableFreeze(true, this);
			}
			enableFreeze = (FreezeDelegate)Delegate.Combine(enableFreeze, hook.enableFreeze);
		}
	}

	protected override void OnExit(FreezeHook hook)
	{
		if (hook.enableFreeze != null)
		{
			if (isFrozen)
			{
				hook.enableFreeze(false, this);
			}
			enableFreeze = (FreezeDelegate)Delegate.Remove(enableFreeze, hook.enableFreeze);
		}
	}
}
