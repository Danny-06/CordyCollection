using UnityEngine;

public class TagTrigger : Dispatcher
{
	public bool oneShot;

	public bool doEnter = true;

	public bool doExit = true;

	public string tagFilter = string.Empty;

	public string ignoreTagFilter = "Debris";

	private Transform mRoot;

	public Transform Root
	{
		get
		{
			return (!(mRoot == null)) ? mRoot : (mRoot = base.transform);
		}
	}

	public event Callback onTriggered;

	public event Callback onExited;

	protected virtual void OnTagEnter(Collider c)
	{
	}

	protected virtual void OnTagExit(Collider c)
	{
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!c.isTrigger && doEnter && (tagFilter.Length == 0 || c.CompareTag(tagFilter)) && (ignoreTagFilter.Length == 0 || !c.CompareTag(ignoreTagFilter)))
		{
			OnTagEnter(c);
			if (onTriggered != null)
			{
				onTriggered(this);
			}
			if (oneShot)
			{
				Object.Destroy(this);
			}
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (!c.isTrigger && doExit && (tagFilter.Length == 0 || c.CompareTag(tagFilter)) && (ignoreTagFilter.Length == 0 || !c.CompareTag(ignoreTagFilter)))
		{
			OnTagExit(c);
			if (onExited != null)
			{
				onExited(this);
			}
		}
	}
}
