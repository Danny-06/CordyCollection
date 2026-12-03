using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventSequence : DynamicDispatcher
{
	[Serializable]
	public class EventData
	{
		public string eventName;

		public float duration;
	}

	public TimeCategory timeType;

	public EventData[] sequence;

	public bool pauseGame = true;

	public bool unpauseBeforeLastStep;

	public bool restoreCamera = true;

	[HideInInspector]
	public bool isRunning;

	public event Callback willBegin;

	public event Callback didComplete;

	public override IEnumerable<string> ListDynamicEvents()
	{
		if (sequence == null)
		{
			yield break;
		}
		for (int i = 0; i < sequence.Length; i++)
		{
			if (sequence[i].eventName.Length > 0)
			{
				yield return sequence[i].eventName;
			}
		}
	}

	public void StartSequence(Dispatcher sender)
	{
		if (!isRunning)
		{
			isRunning = true;
			StartCoroutine(DoSequence());
		}
	}

	public IEnumerator StepSequence()
	{
		if (!isRunning)
		{
			isRunning = true;
			IEnumerator step = DoSequence();
			while (step.MoveNext())
			{
				yield return null;
			}
		}
	}

	private IEnumerator DoSequence()
	{
		if (willBegin != null)
		{
			willBegin(this);
		}
		if (restoreCamera)
		{
			Cordy.Inst.GetComponent<CordyCamera>().PushAttribs(this);
		}
		if (pauseGame)
		{
			PauseManager.Inst.Pause();
		}
		for (int i = 0; i < sequence.Length; i++)
		{
			if (pauseGame && unpauseBeforeLastStep && i == sequence.Length - 1)
			{
				PauseManager.Inst.Unpause();
			}
			Raise(sequence[i].eventName);
			for (float t = 0f; t < sequence[i].duration; t += RealTime.DeltaFor(timeType))
			{
				yield return null;
			}
		}
		if (pauseGame && !unpauseBeforeLastStep)
		{
			PauseManager.Inst.Unpause();
		}
		if (restoreCamera)
		{
			Cordy.Inst.GetComponent<CordyCamera>().PopAttribs(this);
		}
		if (didComplete != null)
		{
			didComplete(this);
		}
		isRunning = false;
	}
}
