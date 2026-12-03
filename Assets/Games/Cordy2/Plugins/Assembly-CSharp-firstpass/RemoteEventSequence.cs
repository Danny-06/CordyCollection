using System.Collections.Generic;
using UnityEngine;

public class RemoteEventSequence : DynamicDispatcher
{
	public string[] sequence;

	public int currentSequenceIndex;

	[HideInInspector]
	public bool isRunning;

	public event Callback onSequenceEnd;

	public event Callback onSequenceAlreadyEnded;

	public override IEnumerable<string> ListDynamicEvents()
	{
		if (sequence == null)
		{
			yield break;
		}
		for (int i = 0; i < sequence.Length; i++)
		{
			string eventName = sequence[i];
			if (eventName.Length > 0)
			{
				yield return eventName;
			}
		}
	}

	public void SendAndAdvance(Dispatcher sender)
	{
		SendWithoutAdvancing(sender);
		AdvanceWithoutSending(sender);
	}

	public void SendWithoutAdvancing(Dispatcher sender)
	{
		if (currentSequenceIndex < sequence.Length)
		{
			Raise(sequence[currentSequenceIndex]);
		}
	}

	public void AdvanceWithoutSending(Dispatcher sender)
	{
		if (currentSequenceIndex < sequence.Length)
		{
			currentSequenceIndex++;
			if (currentSequenceIndex == sequence.Length && onSequenceEnd != null)
			{
				onSequenceEnd(this);
			}
		}
		else if (onSequenceAlreadyEnded != null)
		{
			onSequenceAlreadyEnded(this);
		}
	}

	public void ResetSequence(Dispatcher sender)
	{
		currentSequenceIndex = 0;
	}

	public void SendAndRemove(Dispatcher sender)
	{
		SendWithoutAdvancing(sender);
		RemoveWithoutSending(sender);
	}

	public void RemoveWithoutSending(Dispatcher sender)
	{
		if (currentSequenceIndex < sequence.Length)
		{
			ArrayHelper.RemoveAt(ref sequence, currentSequenceIndex);
			if (sequence.Length == 0 && onSequenceEnd != null)
			{
				onSequenceEnd(this);
			}
		}
		else if (onSequenceAlreadyEnded != null)
		{
			onSequenceAlreadyEnded(this);
		}
	}
}
