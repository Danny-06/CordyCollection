using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Bar
{
	[Serializable]
	public class RandomPrefab
	{
		public IndirectReference[] m_lsxRandomPrefabRef;

		[NonSerialized]
		private Spawnable[] m_lsxRandomPrefabCache;

		public IndirectReference[] m_lsxRandomSubTrackerDataRef;

		[NonSerialized]
		private TrackerData[] m_lsxRandomSubTrackerDataCache;

		public float[] m_lsfChanceToSpawnAsRandom;

		private float m_fTotalChance;

		public Spawnable[] m_lsxRandomPrefab
		{
			get
			{
				if (m_lsxRandomPrefabCache == null && m_lsxRandomPrefabRef != null)
				{
					int num = m_lsxRandomPrefabRef.Length;
					m_lsxRandomPrefabCache = new Spawnable[num];
					for (int i = 0; i < num; i++)
					{
						m_lsxRandomPrefabCache[i] = m_lsxRandomPrefabRef[i].Get<Spawnable>();
					}
				}
				return m_lsxRandomPrefabCache;
			}
			set
			{
				m_lsxRandomPrefabCache = value;
			}
		}

		public TrackerData[] m_lsxRandomSubTrackerData
		{
			get
			{
				if (m_lsxRandomSubTrackerDataCache == null && m_lsxRandomSubTrackerDataRef != null)
				{
					int num = m_lsxRandomSubTrackerDataRef.Length;
					m_lsxRandomSubTrackerDataCache = new TrackerData[num];
					for (int i = 0; i < num; i++)
					{
						m_lsxRandomSubTrackerDataCache[i] = m_lsxRandomSubTrackerDataRef[i].Get<TrackerData>();
					}
				}
				return m_lsxRandomSubTrackerDataCache;
			}
			set
			{
				m_lsxRandomSubTrackerDataCache = value;
			}
		}

		public RandomPrefab()
		{
		}

		public RandomPrefab(RandomPrefab randomPrefab)
		{
			m_lsxRandomPrefab = (Spawnable[])randomPrefab.m_lsxRandomPrefab.Clone();
			m_lsxRandomSubTrackerData = (TrackerData[])randomPrefab.m_lsxRandomSubTrackerData.Clone();
			m_lsfChanceToSpawnAsRandom = (float[])randomPrefab.m_lsfChanceToSpawnAsRandom.Clone();
			m_fTotalChance = randomPrefab.m_fTotalChance;
		}

		public float GetTotalChance(bool bCalculate = true)
		{
			if (bCalculate)
			{
				CalcTotalChance();
			}
			return m_fTotalChance;
		}

		public float CalcTotalChance(int nIndexToExclude = -1)
		{
			m_fTotalChance = 0f;
			for (int i = 0; i < m_lsfChanceToSpawnAsRandom.Length; i++)
			{
				if (nIndexToExclude < 0 || nIndexToExclude != i)
				{
					m_fTotalChance += m_lsfChanceToSpawnAsRandom[i];
				}
			}
			return m_fTotalChance;
		}
	}

	public IndirectReference prefabRef;

	public IndirectReference subTrackerDataRef;

	public float x;

	public float y;

	public float z;

	public float xRot;

	public float yRot;

	public float zRot;

	public float xRange;

	public float yRange;

	public int xCount = 1;

	public int yCount = 1;

	public PlacementStream.DifficultyOptions difficultyOptions;

	public RandomPrefab randomPrefab;

	public Spawnable prefab
	{
		get
		{
			return prefabRef.Get<Spawnable>();
		}
		set
		{
			prefabRef.Set(value);
		}
	}

	public TrackerData subTrackerData
	{
		get
		{
			return subTrackerDataRef.Get<TrackerData>();
		}
		set
		{
			subTrackerDataRef.Set(value);
		}
	}

	public void EnsureConsistency()
	{
		y = Mathf.Clamp01(y);
		if (xCount < 1)
		{
			xCount = 1;
		}
		if (yCount < 1)
		{
			yCount = 1;
		}
		if (randomPrefab != null)
		{
			if (randomPrefab.m_lsxRandomPrefab == null)
			{
				randomPrefab.m_lsxRandomPrefab = new Spawnable[0];
			}
			if (randomPrefab.m_lsxRandomSubTrackerData == null)
			{
				randomPrefab.m_lsxRandomSubTrackerData = new TrackerData[0];
			}
			if (randomPrefab.m_lsfChanceToSpawnAsRandom == null)
			{
				randomPrefab.m_lsfChanceToSpawnAsRandom = new float[0];
			}
			while (randomPrefab.m_lsxRandomSubTrackerData.Length < randomPrefab.m_lsxRandomPrefab.Length)
			{
				randomPrefab.m_lsxRandomSubTrackerData = ArrayHelper.Add2(randomPrefab.m_lsxRandomSubTrackerData, null);
			}
			while (randomPrefab.m_lsxRandomPrefab.Length < randomPrefab.m_lsxRandomSubTrackerData.Length)
			{
				randomPrefab.m_lsxRandomPrefab = ArrayHelper.Add2(randomPrefab.m_lsxRandomPrefab, null);
			}
		}
	}

	private static int CompareBars(Bar a, Bar b)
	{
		if (a.y != b.y)
		{
			return a.y.CompareTo(b.y);
		}
		if (a.yRange != b.yRange)
		{
			return a.yRange.CompareTo(b.yRange);
		}
		if (a.x != b.x)
		{
			return a.x.CompareTo(b.x);
		}
		if (a.xRange != b.xRange)
		{
			return a.xRange.CompareTo(b.xRange);
		}
		if (a.xCount != b.xCount)
		{
			return a.xCount.CompareTo(b.xCount);
		}
		if (a.yCount != b.yCount)
		{
			return a.yCount.CompareTo(b.yCount);
		}
		if (a.z != b.z)
		{
			return a.z.CompareTo(b.z);
		}
		if (a.xRot != b.xRot)
		{
			return a.xRot.CompareTo(b.xRot);
		}
		if (a.yRot != b.yRot)
		{
			return a.yRot.CompareTo(b.yRot);
		}
		if (a.zRot != b.zRot)
		{
			return a.zRot.CompareTo(b.zRot);
		}
		if (a.difficultyOptions != b.difficultyOptions)
		{
			return a.difficultyOptions.CompareTo(b.difficultyOptions);
		}
		return ((a.prefab != null) ? a.prefab.GetHashCode() : 0).CompareTo((b.prefab != null) ? b.prefab.GetHashCode() : 0);
	}

	public static void SortBarList(List<Bar> bars)
	{
		bars.Sort(CompareBars);
	}

	public static void SortBarArray(Bar[] bars)
	{
		Array.Sort(bars, CompareBars);
	}
}
