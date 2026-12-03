using System.Collections.Generic;
using UnityEngine;

public class OnGUICaller : MonoBehaviour
{
	private class CallEntry
	{
		public Delegates.Action onGUI;

		public Behaviour caller;
	}

	private List<CallEntry> calls;

	public static void Register(Behaviour caller, Delegates.Action onGUIAction)
	{
		if (!(caller == null) && onGUIAction != null)
		{
			OnGUICaller onGUICaller = caller.GetComponent<OnGUICaller>();
			if (onGUICaller == null)
			{
				onGUICaller = caller.gameObject.AddComponent<OnGUICaller>();
			}
			if (onGUICaller != null)
			{
				CallEntry callEntry = new CallEntry();
				callEntry.caller = caller;
				callEntry.onGUI = onGUIAction;
				onGUICaller.calls.Add(callEntry);
			}
		}
	}

	private void Awake()
	{
		calls = new List<CallEntry>();
	}

	private void OnGUI()
	{
		foreach (CallEntry call in calls)
		{
			Behaviour caller = call.caller;
			if (caller != null && caller.enabled && caller.gameObject.activeInHierarchy)
			{
				call.onGUI();
			}
		}
	}
}
