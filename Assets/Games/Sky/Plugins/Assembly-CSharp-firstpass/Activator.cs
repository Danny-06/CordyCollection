using UnityEngine;

[AddComponentMenu("Gameplay/Activator")]
public class Activator : Dispatcher
{
	public GameObject target;

	public bool setRecursively = true;

	public event Callback onActivateTarget;

	public event Callback onDeactivateTarget;

	private void SetTargetActive(bool active)
	{
		if ((bool)this)
		{
			GameObject gameObject = ((!(target != null)) ? base.gameObject : target);
			if (setRecursively)
			{
				gameObject.SetActiveRecursively(active);
			}
			else
			{
				gameObject.active = active;
			}
		}
	}

	public void ActivateTarget(Dispatcher d)
	{
		SetTargetActive(true);
		if (onActivateTarget != null)
		{
			onActivateTarget(this);
		}
	}

	public void DeactivateTarget(Dispatcher d)
	{
		SetTargetActive(false);
		if (onDeactivateTarget != null)
		{
			onDeactivateTarget(this);
		}
	}
}
