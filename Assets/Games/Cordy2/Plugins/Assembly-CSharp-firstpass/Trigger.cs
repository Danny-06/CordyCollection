using UnityEngine;

public abstract class Trigger<HookType> : TagTrigger where HookType : Component
{
	protected virtual void OnEnter(HookType t)
	{
	}

	protected virtual void OnExit(HookType t)
	{
	}

	protected override void OnTagEnter(Collider c)
	{
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		HookType val = (HookType)null;
		val = ((!attachedRigidbody) ? c.GetComponent<HookType>() : attachedRigidbody.GetComponent<HookType>());
		if ((bool)val)
		{
			OnEnter(val);
		}
	}

	protected override void OnTagExit(Collider c)
	{
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		HookType val = (HookType)null;
		val = ((!attachedRigidbody) ? c.GetComponent<HookType>() : attachedRigidbody.GetComponent<HookType>());
		if ((bool)val)
		{
			OnExit(val);
		}
	}

	protected override bool CallOnTagExitOnNullC()
	{
		return false;
	}
}
