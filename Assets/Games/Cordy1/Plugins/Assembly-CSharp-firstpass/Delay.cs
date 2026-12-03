using System.Collections;
using UnityEngine;

[AddComponentMenu("Gameplay/Event Delay")]
public class Delay : Dispatcher
{
	public TimeCategory timeType;

	public float delaySeconds = 1f;

	public event Callback onDelayed;

	public void Wait(Dispatcher other)
	{
		StartCoroutine(WaitAndDispatch(other));
	}

	public void CancelPendingEvents(Dispatcher other)
	{
		StopAllCoroutines();
	}

	private IEnumerator WaitAndDispatch(Dispatcher other)
	{
		float time = 0f;
		while (time < delaySeconds)
		{
			time += RealTime.DeltaFor(timeType);
			yield return null;
		}
		if (onDelayed != null)
		{
			onDelayed(other);
		}
	}
}
