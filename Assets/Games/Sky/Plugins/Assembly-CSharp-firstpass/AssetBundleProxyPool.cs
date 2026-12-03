using System;
using System.Collections.Generic;
using UnityEngine;

public class AssetBundleProxyPool : MonoBehaviour
{
	[Serializable]
	public class Node
	{
		public string name;

		public Spawnable prefab;

		public Node(string n, Spawnable s)
		{
			name = n;
			prefab = s;
		}
	}

	private class ToDelte
	{
		public Spawnable inst;

		public bool usePooling;

		public ToDelte(Spawnable s, bool pool)
		{
			inst = s;
			usePooling = pool;
		}
	}

	public static AssetBundleProxyPool Inst;

	public MasterTrackData master;

	public Node[] list;

	public Spawnable[] manualList;

	private List<ToDelte> spawned;

	private Dictionary<string, Node> mDict = new Dictionary<string, Node>();

	public Spawnable GetPrefabByAssetBundleName(string name, Vector3 pos, Vector3 rot)
	{
		Node value = null;
		if (mDict.TryGetValue(name, out value) && value != null && value.prefab != null)
		{
			return SpawnMgr.Inst.SpawnObject(value.prefab, pos, rot);
		}
		return null;
	}

	private void Add(List<string> l, Spawnable target)
	{
		if (!(target == null))
		{
			AssetBundleProxy component = target.GetComponent<AssetBundleProxy>();
			if (component != null && component.assetBundleName != null && component.assetBundleName != string.Empty)
			{
				l.Add(component.assetBundleName);
			}
		}
	}

	private void PreloadProxy(List<string> l, TrackerData[] trackData)
	{
		if (trackData != null)
		{
			for (int i = 0; i < trackData.Length; i++)
			{
				PreloadProxy(l, trackData[i]);
			}
		}
	}

	private void PreloadProxy(List<string> l, TrackerData trackData)
	{
		if (trackData == null)
		{
			return;
		}
		Track[] tracks = trackData.Tracks;
		if (tracks != null)
		{
			for (int i = 0; i < tracks.Length; i++)
			{
				PreloadProxy(l, tracks[i]);
			}
		}
	}

	private void PreloadProxy(List<string> l, Track track)
	{
		if (track == null)
		{
			return;
		}
		Add(l, track.spawnablePrefab);
		Bar[] bars = track.Bars;
		if (bars != null)
		{
			for (int i = 0; i < bars.Length; i++)
			{
				PreloadProxy(l, bars[i]);
			}
		}
	}

	private void PreloadProxy(List<string> l, Bar bar)
	{
		if (bar != null)
		{
			Add(l, bar.prefab);
			PreloadProxy(l, bar.subTrackerData);
			PreloadProxy(l, bar.randomPrefab);
		}
	}

	private void PreloadProxy(List<string> l, Bar.RandomPrefab rand)
	{
		if (rand == null)
		{
			return;
		}
		if (rand.m_lsxRandomPrefab != null)
		{
			for (int i = 0; i < rand.m_lsxRandomPrefab.Length; i++)
			{
				Add(l, rand.m_lsxRandomPrefab[i]);
			}
		}
		PreloadProxy(l, rand.m_lsxRandomSubTrackerData);
	}

	private void PreloadProxy(List<string> l, MasterTrackData.TrackSection section)
	{
		if (section != null)
		{
			PreloadProxy(l, section.trackerData);
		}
	}

	public string[] CreateList()
	{
		List<string> list = new List<string>();
		PreloadProxy(list, master.decorationTrackerData);
		PreloadProxy(list, master.decorationInfinityTrackerData);
		if (master.trackSections != null)
		{
			for (int i = 0; i < master.trackSections.Length; i++)
			{
				PreloadProxy(list, master.trackSections[i]);
			}
		}
		if (master.replacements != null)
		{
			MasterTrackData.TrackReplacement[] replacements = master.replacements;
			foreach (MasterTrackData.TrackReplacement trackReplacement in replacements)
			{
				PreloadProxy(list, trackReplacement.to);
			}
		}
		PreloadProxy(list, master.introTracks);
		PreloadProxy(list, master.patchTrack);
		return list.ToArray();
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Start()
	{
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Length; i++)
		{
			Spawnable prefab = list[i].prefab;
			if (prefab != null && !mDict.ContainsKey(list[i].name))
			{
				mDict[list[i].name] = list[i];
			}
		}
	}
}
