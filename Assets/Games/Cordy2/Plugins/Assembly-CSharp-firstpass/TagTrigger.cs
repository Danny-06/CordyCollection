using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TagTrigger : Dispatcher
{
	public bool oneShot;

	public bool doEnter = true;

	public bool doExit = true;

	public string tagFilter = string.Empty;

	public string ignoreTagFilter = "Debris";

	protected Dictionary<Collider, int> inTrigger;

	private bool runningInactiveCheckCoroutine;

	[HideInInspector]
	public Transform Root;

	public event Callback onTriggered;

	public event Callback onExited;

	public event Delegates.Action<Collider> onTriggered2;

	public event Delegates.Action<Collider> onExited2;

	protected override void Awake()
	{
		Root = base.transform;
		base.Awake();
		if (inTrigger == null)
		{
			inTrigger = new Dictionary<Collider, int>();
		}
	}

	protected void OnDisable()
	{
		if (doEnter && doExit && inTrigger != null && !UpdateMgr.isQuittingOrExitingLevel && inTrigger.Count != 0)
		{
			UpdateMgr.Inst.StartSequence(null, DoExitOnDisable(), SequenceType.RealTime);
		}
	}

	private IEnumerator DoExitOnDisable()
	{
		if ((bool)this)
		{
			ExitOnDisable();
		}
		yield break;
	}

	protected void OnDestroy()
	{
		if (inTrigger != null)
		{
			ExitOnDisable();
		}
	}

	private void ExitOnDisable()
	{
		foreach (Collider key in inTrigger.Keys)
		{
			if ((bool)key || CallOnTagExitOnNullC())
			{
				OnTagExit(key);
			}
			if (onExited != null)
			{
				onExited(this);
			}
			if (onExited2 != null && (bool)key)
			{
				onExited2(key);
			}
		}
		inTrigger.Clear();
	}

	protected void OnEnable()
	{
		if (runningInactiveCheckCoroutine && (bool)UpdateMgr.Inst)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, DoCheckForInactive());
		}
	}

	protected virtual void OnTagEnter(Collider c)
	{
	}

	protected virtual void OnTagExit(Collider c)
	{
	}

	protected virtual bool CallOnTagExitOnNullC()
	{
		return true;
	}

	public void OnTriggerEnter(Collider c)
	{
		if (c.isTrigger || !doEnter || (tagFilter.Length != 0 && !c.CompareTag(tagFilter)) || (ignoreTagFilter.Length != 0 && c.CompareTag(ignoreTagFilter)))
		{
			return;
		}
		if (doExit)
		{
			if (inTrigger == null)
			{
				inTrigger = new Dictionary<Collider, int>();
			}
			int value;
			if (inTrigger.TryGetValue(c, out value))
			{
				inTrigger[c] = value + 1;
				return;
			}
		}
		OnTagEnter(c);
		if (onTriggered != null)
		{
			onTriggered(this);
		}
		if (onTriggered2 != null)
		{
			onTriggered2(c);
		}
		if (oneShot)
		{
			Object.Destroy(base.gameObject);
		}
		else if (doExit && base.gameObject.activeInHierarchy)
		{
			inTrigger.Add(c, 1);
			if (!runningInactiveCheckCoroutine)
			{
				UpdateMgr.Inst.StartSequence(base.gameObject, DoCheckForInactive(), SequenceType.Normal, true);
			}
		}
	}

	public void OnTriggerExit(Collider c)
	{
		if (c.isTrigger || !doExit || (tagFilter.Length != 0 && !c.CompareTag(tagFilter)) || (ignoreTagFilter.Length != 0 && c.CompareTag(ignoreTagFilter)))
		{
			return;
		}
		if (doEnter)
		{
			int value;
			if (!inTrigger.TryGetValue(c, out value))
			{
				return;
			}
			if (value > 1)
			{
				inTrigger[c] = value - 1;
				return;
			}
			inTrigger.Remove(c);
		}
		OnTagExit(c);
		if (onExited != null)
		{
			onExited(this);
		}
		if (onExited2 != null)
		{
			onExited2(c);
		}
	}

	private IEnumerator DoCheckForInactive()
	{
		runningInactiveCheckCoroutine = true;
		float nextWaitTime = 1.1f;
		while (inTrigger.Count != 0)
		{
			yield return WaitTimer.Wait(nextWaitTime);
			nextWaitTime = 1.1f;
			foreach (Collider c in inTrigger.Keys)
			{
				if (!c)
				{
					inTrigger.Remove(c);
					if (CallOnTagExitOnNullC())
					{
						OnTagExit(c);
					}
					if (onExited != null)
					{
						onExited(this);
					}
					nextWaitTime = 0.25f;
					break;
				}
				if (!c.gameObject.activeInHierarchy)
				{
					inTrigger.Remove(c);
					OnTagExit(c);
					if (onExited != null)
					{
						onExited(this);
					}
					if (onExited2 != null)
					{
						onExited2(c);
					}
					nextWaitTime = 0.25f;
					break;
				}
			}
		}
		runningInactiveCheckCoroutine = false;
	}
}
