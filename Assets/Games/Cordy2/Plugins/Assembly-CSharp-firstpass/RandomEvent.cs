using System;
using System.Collections.Generic;
using UnityEngine;

public class RandomEvent : DynamicDispatcher
{
	[Serializable]
	public class Entry
	{
		public string name = "target";

		public float weight = 1f;
	}

	public Entry[] entries;

	private float mTotalWeight;

	public void ChooseRandomly(Dispatcher sender)
	{
		float num = UnityEngine.Random.Range(0f, 1f);
		float num2 = 0f;
		for (int i = 0; i < entries.Length; i++)
		{
			num2 += entries[i].weight;
			if (num2 > num)
			{
				Raise(entries[i].name);
				break;
			}
		}
	}

	public override IEnumerable<string> ListDynamicEvents()
	{
		if (entries != null)
		{
			for (int i = 0; i < entries.Length; i++)
			{
				yield return entries[i].name;
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mTotalWeight = 0f;
		if (entries == null)
		{
			return;
		}
		for (int i = 0; i < entries.Length; i++)
		{
			mTotalWeight += entries[i].weight;
		}
		if (mTotalWeight >= 0f)
		{
			for (int j = 0; j < entries.Length; j++)
			{
				entries[j].weight = entries[j].weight / mTotalWeight;
			}
		}
	}
}
