using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class PlacementStream
{
	private class MaxCounter
	{
		public int cur;

		public int max;

		public void Add(int i)
		{
			cur += i;
			max = MathUtil.Max(cur, max);
		}
	}

	public enum DespawnType
	{
		AutoDespawnAtDist = 0,
		NoDespawnAllowMultiple = 1,
		NoDespawnOneShot = 2,
		AutoDespawnAtDistUnlessPaused = 3
	}

	public enum DifficultyOptions
	{
		Any = 0,
		HardOnly = 1,
		EasyOnly = 2,
		NotInHard = 3,
		NotInEasy = 4,
		MediumOnly = 5
	}

	public struct SpawnEventArgs
	{
		public float x;

		public float y;

		public float z;

		public float xRot;

		public float yRot;

		public float zRot;

		public float spawnDist;

		public float despawnDist;

		public float yRange;

		public float xRange;

		public Spawnable prefab;

		public Vector3 localScale;

		public DifficultyOptions difficultyOptions;

		public Bar.RandomPrefab randomPrefab;

		public float SpawnDist
		{
			get
			{
				return spawnDist + yRange;
			}
		}

		public float DespawnDist
		{
			get
			{
				return despawnDist - yRange;
			}
		}

		public static SpawnEventArgs Defaults
		{
			get
			{
				return new SpawnEventArgs
				{
					spawnDist = 8f,
					despawnDist = -50f,
					localScale = Vector3.one
				};
			}
		}
	}

	private class StreamEvent
	{
		public float yTrigger;

		public bool Advance(float uFrom, float uTo, PlacementStream stream)
		{
			if (MathUtil.InRange(yTrigger, uFrom, uTo))
			{
				Trigger(stream);
				return true;
			}
			return false;
		}

		public bool CanAdvance(float uFrom, float uTo)
		{
			if (MathUtil.InRange(yTrigger, uFrom, uTo))
			{
				return true;
			}
			return false;
		}

		public virtual void Trigger(PlacementStream stream)
		{
		}
	}

	private class StreamSpawnEvent : StreamEvent
	{
		public SpawnEventArgs args;

		public StreamUnspawnEvent unspawn;

		public override void Trigger(PlacementStream stream)
		{
			base.Trigger(stream);
			if (args.prefab == null || (args.difficultyOptions == DifficultyOptions.HardOnly && Options.Inst.difficulty != Difficulty.Hard) || (args.difficultyOptions == DifficultyOptions.EasyOnly && Options.Inst.difficulty != Difficulty.Easy) || (args.difficultyOptions == DifficultyOptions.NotInHard && Options.Inst.difficulty == Difficulty.Hard) || (args.difficultyOptions == DifficultyOptions.NotInEasy && Options.Inst.difficulty == Difficulty.Easy) || (args.difficultyOptions == DifficultyOptions.MediumOnly && Options.Inst.difficulty != Difficulty.Medium))
			{
				return;
			}
			float x = args.x;
			float y = args.y + stream.yPlacementOffset;
			float z = args.z;
			Spawnable spawnable = SpawnMgr.Inst.SpawnObject(args.prefab, new Vector3(x, y, z), new Vector3(args.xRot, args.yRot, args.zRot));
			if (!(spawnable == null))
			{
				spawnable.stream = stream;
				if (unspawn != null)
				{
					unspawn.spawnedObject = spawnable;
					spawnable.streamToken = unspawn;
					stream.numPendingUnspawns++;
				}
			}
		}
	}

	private class StreamUnspawnEvent : StreamEvent
	{
		public Spawnable spawnedObject;

		public bool updateLowest;

		public override void Trigger(PlacementStream stream)
		{
			base.Trigger(stream);
			if (spawnedObject != null)
			{
				if (updateLowest)
				{
					SceneMgr.Inst.previousLowestY = spawnedObject.Root.localPosition.y;
				}
				spawnedObject.streamToken = null;
				SpawnMgr.Inst.Unspawn(spawnedObject);
				spawnedObject = null;
				stream.numPendingUnspawns--;
			}
		}
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	private struct StreamEventsByUAscending : IComparer
	{
		int IComparer.Compare(object a, object b)
		{
			return ((StreamEvent)a).yTrigger.CompareTo(((StreamEvent)b).yTrigger);
		}
	}

	private List<StreamEvent> streamEventsList;

	private StreamEvent[] streamEvents;

	public float lastY;

	public float yPlacementOffset;

	private int nextIndex;

	private float lastYSecondary;

	private int nextIndexSecondary;

	public bool canUpdateLowest;

	public int numPendingUnspawns;

	internal Delegates.Action onRemoved;

	public PlacementStream()
	{
		Reset();
		canUpdateLowest = true;
	}

	public void Reset()
	{
		streamEventsList = null;
		streamEvents = null;
		EnsureDynamic();
		lastY = float.NegativeInfinity;
		lastYSecondary = lastY;
		yPlacementOffset = 0f;
		nextIndex = 0;
		nextIndexSecondary = 0;
	}

	public void AddSpawnEvent(SpawnEventArgs args)
	{
		EnsureDynamic();
		StreamUnspawnEvent streamUnspawnEvent = new StreamUnspawnEvent();
		streamUnspawnEvent.yTrigger = args.y - args.DespawnDist;
		StreamSpawnEvent streamSpawnEvent = new StreamSpawnEvent();
		streamSpawnEvent.yTrigger = args.y - args.SpawnDist;
		streamSpawnEvent.args = args;
		streamSpawnEvent.unspawn = streamUnspawnEvent;
		streamEventsList.Add(streamSpawnEvent);
		if (streamUnspawnEvent != null)
		{
			streamEventsList.Add(streamUnspawnEvent);
		}
	}

	public void Advance(float u)
	{
		if (u <= lastY)
		{
			return;
		}
		EnsureStatic();
		int num = streamEvents.Length;
		if (num != 0)
		{
			int num2 = nextIndex;
			while (streamEvents[nextIndex].Advance(lastY, u, this))
			{
				nextIndex++;
				if (nextIndex == num)
				{
					nextIndex = 0;
				}
				if (nextIndex == num2)
				{
					break;
				}
			}
		}
		lastY = u;
		lastYSecondary = u;
		nextIndexSecondary = nextIndex;
	}

	public void SkipTo(float u)
	{
		if (u <= lastY)
		{
			return;
		}
		EnsureStatic();
		int num = streamEvents.Length;
		if (num != 0)
		{
			int num2 = nextIndex;
			while (streamEvents[nextIndex].CanAdvance(lastY, u))
			{
				nextIndex++;
				if (nextIndex == num)
				{
					nextIndex = 0;
				}
				if (nextIndex == num2)
				{
					break;
				}
			}
		}
		lastY = u;
		lastYSecondary = u;
		nextIndexSecondary = nextIndex;
	}

	public void AdvanceDespawnablesOnly(float u)
	{
		if (u <= lastY)
		{
			return;
		}
		EnsureStatic();
		int num = streamEvents.Length;
		if (num != 0)
		{
			int num2 = nextIndex;
			do
			{
				StreamEvent streamEvent = streamEvents[nextIndex];
				if (!streamEvent.CanAdvance(lastY, u))
				{
					break;
				}
				StreamSpawnEvent streamSpawnEvent = streamEvent as StreamSpawnEvent;
				if (streamSpawnEvent == null)
				{
					streamEvent.Trigger(this);
				}
				else if (streamSpawnEvent.unspawn != null && !MathUtil.InRange(streamSpawnEvent.unspawn.yTrigger, streamSpawnEvent.yTrigger, u))
				{
					streamEvent.Trigger(this);
				}
				nextIndex++;
				if (nextIndex == num)
				{
					nextIndex = 0;
				}
			}
			while (nextIndex != num2);
		}
		lastY = u;
		lastYSecondary = u;
		nextIndexSecondary = nextIndex;
	}

	public float AddPlacementOffset(float dy)
	{
		yPlacementOffset += dy;
		float uTo = lastYSecondary + dy;
		EnsureStatic();
		int num = streamEvents.Length;
		if (num != 0)
		{
			int num2 = nextIndexSecondary;
			do
			{
				StreamEvent streamEvent = streamEvents[nextIndexSecondary];
				if (!streamEvent.CanAdvance(lastYSecondary, uTo))
				{
					break;
				}
				StreamUnspawnEvent streamUnspawnEvent = streamEvent as StreamUnspawnEvent;
				if (streamUnspawnEvent != null)
				{
					streamUnspawnEvent.Trigger(this);
				}
				nextIndexSecondary++;
				if (nextIndexSecondary == num)
				{
					nextIndexSecondary = 0;
				}
			}
			while (nextIndexSecondary != num2);
		}
		lastYSecondary = uTo;
		return lastYSecondary;
	}

	public void RestoreCheckpoint(int id)
	{
		EnsureStatic();
		int num = 1;
		StreamEvent[] array = streamEvents;
		foreach (StreamEvent streamEvent in array)
		{
			StreamSpawnEvent streamSpawnEvent = streamEvent as StreamSpawnEvent;
			if (streamSpawnEvent == null)
			{
				continue;
			}
			CheckpointEvent component = streamSpawnEvent.args.prefab.GetComponent<CheckpointEvent>();
			if (component != null)
			{
				if (num == id)
				{
					float num2 = streamSpawnEvent.args.y - 5f;
					AdvanceDespawnablesOnly(num2);
					SceneMgr.Inst.SetInitialY(num2);
					break;
				}
				num++;
			}
		}
	}

	public float GetNextEventY()
	{
		EnsureStatic();
		if (streamEvents.Length != 0)
		{
			return streamEvents[nextIndex].yTrigger;
		}
		return 0f;
	}

	public void RemoveObjectsAbove(float y)
	{
		EnsureStatic();
		for (int i = 0; i < streamEvents.Length; i++)
		{
			StreamSpawnEvent streamSpawnEvent = streamEvents[i] as StreamSpawnEvent;
			if (streamSpawnEvent != null && streamSpawnEvent.args.y > y)
			{
				streamEvents[i] = new StreamEvent();
				streamEvents[i].yTrigger = streamSpawnEvent.yTrigger;
			}
		}
	}

	public void RemoveObjectsBelow(float y)
	{
		EnsureStatic();
		for (int i = 0; i < streamEvents.Length; i++)
		{
			StreamSpawnEvent streamSpawnEvent = streamEvents[i] as StreamSpawnEvent;
			if (streamSpawnEvent != null && streamSpawnEvent.args.y < y)
			{
				streamEvents[i] = new StreamEvent();
				streamEvents[i].yTrigger = streamSpawnEvent.yTrigger;
			}
		}
	}

	public void TriggerAllUnspawnEvents()
	{
		EnsureStatic();
		StreamEvent[] array = streamEvents;
		foreach (StreamEvent streamEvent in array)
		{
			StreamSpawnEvent streamSpawnEvent = streamEvent as StreamSpawnEvent;
			if (streamSpawnEvent != null && streamSpawnEvent.args.prefab != null)
			{
				StreamUnspawnEvent unspawn = streamSpawnEvent.unspawn;
				if (unspawn != null)
				{
					unspawn.Trigger(this);
				}
			}
		}
	}

	public void PreAllocateSpawnObjects()
	{
		EnsureStatic();
		Dictionary<Spawnable, MaxCounter> dictionary = new Dictionary<Spawnable, MaxCounter>();
		StreamEvent[] array = streamEvents;
		foreach (StreamEvent streamEvent in array)
		{
			StreamSpawnEvent streamSpawnEvent = streamEvent as StreamSpawnEvent;
			if (streamSpawnEvent != null && streamSpawnEvent.args.prefab != null)
			{
				StreamUnspawnEvent unspawn = streamSpawnEvent.unspawn;
				if (unspawn != null)
				{
					unspawn.spawnedObject = streamSpawnEvent.args.prefab;
					if (!dictionary.ContainsKey(streamSpawnEvent.args.prefab))
					{
						dictionary[streamSpawnEvent.args.prefab] = new MaxCounter();
					}
					dictionary[streamSpawnEvent.args.prefab].Add(1);
				}
			}
			StreamUnspawnEvent streamUnspawnEvent = streamEvent as StreamUnspawnEvent;
			if (streamUnspawnEvent != null && streamUnspawnEvent.spawnedObject != null)
			{
				if (!dictionary.ContainsKey(streamUnspawnEvent.spawnedObject))
				{
					dictionary[streamSpawnEvent.args.prefab] = new MaxCounter();
				}
				dictionary[streamUnspawnEvent.spawnedObject].Add(-1);
				streamUnspawnEvent.spawnedObject = null;
			}
		}
		foreach (KeyValuePair<Spawnable, MaxCounter> item in dictionary)
		{
			for (int j = 0; j < item.Value.max; j++)
			{
				SpawnMgr.Inst.PreAllocate(item.Key);
			}
		}
	}

	internal void OnManuallyUnspawned(object token)
	{
		StreamUnspawnEvent streamUnspawnEvent = (StreamUnspawnEvent)token;
		if (streamUnspawnEvent != null)
		{
			streamUnspawnEvent.spawnedObject = null;
			numPendingUnspawns--;
		}
	}

	private void EnsureDynamic()
	{
		if (streamEventsList == null)
		{
			if (streamEvents == null)
			{
				streamEventsList = new List<StreamEvent>();
			}
			else
			{
				streamEventsList = new List<StreamEvent>(streamEvents);
			}
		}
	}

	private void EnsureStatic()
	{
		if (streamEventsList == null)
		{
			return;
		}
		streamEvents = streamEventsList.ToArray();
		streamEventsList = null;
		Array.Sort(streamEvents, default(StreamEventsByUAscending));
		if (!canUpdateLowest)
		{
			return;
		}
		bool flag = false;
		float num = float.NegativeInfinity;
		float num2 = float.NegativeInfinity;
		StreamEvent[] array = streamEvents;
		foreach (StreamEvent streamEvent in array)
		{
			StreamSpawnEvent streamSpawnEvent = streamEvent as StreamSpawnEvent;
			if (streamSpawnEvent != null)
			{
				StreamUnspawnEvent unspawn = streamSpawnEvent.unspawn;
				if (unspawn != null && (unspawn.yTrigger >= num || streamSpawnEvent.args.y <= num2))
				{
					unspawn.updateLowest = true;
					num = MathUtil.Max(num, unspawn.yTrigger);
					num2 = MathUtil.Max(num2, streamSpawnEvent.args.y);
				}
				else if (unspawn != null && unspawn.yTrigger < num)
				{
					unspawn.yTrigger = num;
					flag = true;
				}
			}
		}
		if (flag)
		{
			Array.Sort(streamEvents, default(StreamEventsByUAscending));
		}
	}
}
