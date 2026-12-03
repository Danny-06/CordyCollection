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

	protected List<Collider> inTrigger;

	private bool runningInactiveCheckCoroutine;

	[HideInInspector]
	public Transform Root;

	public event Callback onTriggered;

	public event Callback onExited;

	protected override void Awake()
	{
		base.Awake();
		Root = base.transform;
		if (doEnter && doExit && inTrigger == null)
		{
			inTrigger = new List<Collider>();
		}
	}

	protected void OnDisable()
	{
		if (!doEnter || !doExit || inTrigger == null)
		{
			return;
		}
		foreach (Collider item in inTrigger)
		{
			OnTagExit(item);
			if (onExited != null)
			{
				onExited(this);
			}
		}
		inTrigger.Clear();
	}

	protected void OnEnable()
	{
		if (runningInactiveCheckCoroutine)
		{
			StartCoroutine(DoCheckForInactive());
		}
	}

	protected virtual void OnTagEnter(Collider c)
	{
	}

	protected virtual void OnTagExit(Collider c)
	{
	}

	private void OnTriggerEnter(Collider c0)
	{
		if (c0.isTrigger || !doEnter || (tagFilter.Length != 0 && !c0.CompareTag(tagFilter)) || (ignoreTagFilter.Length != 0 && c0.CompareTag(ignoreTagFilter)))
		{
			return;
		}
		OnTagEnter(c0);
		if (onTriggered != null)
		{
			onTriggered(this);
		}
		if (oneShot)
		{
			Object.Destroy(base.gameObject);
		}
		else if (doExit)
		{
			if (inTrigger == null)
			{
				inTrigger = new List<Collider>();
			}
			inTrigger.Add(c0);
			if (!runningInactiveCheckCoroutine)
			{
				StartCoroutine(DoCheckForInactive());
			}
		}
	}

	private void OnTriggerExit(Collider c0)
	{
		if (!c0.isTrigger && doExit && (tagFilter.Length == 0 || c0.CompareTag(tagFilter)) && (ignoreTagFilter.Length == 0 || !c0.CompareTag(ignoreTagFilter)))
		{
			if (doEnter)
			{
				inTrigger.Remove(c0);
			}
			OnTagExit(c0);
			if (onExited != null)
			{
				onExited(this);
			}
		}
	}

	private IEnumerator DoCheckForInactive()
	{
		runningInactiveCheckCoroutine = true;
		while (inTrigger.Count != 0)
		{
			yield return new WaitForSeconds(1.1f);
			for (int i = 0; i < inTrigger.Count; i++)
			{
				Collider c = inTrigger[i];
				if (!c)
				{
					if (onExited != null)
					{
						onExited(this);
					}
					inTrigger.RemoveAt(i--);
				}
				else if (!c.gameObject.active)
				{
					OnTriggerExit(c);
					i--;
				}
				yield return null;
			}
		}
		runningInactiveCheckCoroutine = false;
	}
}
