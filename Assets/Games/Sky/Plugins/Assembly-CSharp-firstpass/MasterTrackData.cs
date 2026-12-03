using System;
using System.Collections.Generic;
using UnityEngine;

public class MasterTrackData : MonoBehaviour
{
	public enum Mode
	{
		Any = 0,
		Tutorial = 1,
		Alternative = 4,
		Story = 5
	}

	[Serializable]
	public class TrackSection
	{
		public string name;

		public Mode mode;

		public int timesToRandomize;

		public int infinityChanceBonus;

		public TrackerData[] trackerData;

		public bool IsEnabled(bool previousSpawned)
		{
			if (mode == Mode.Tutorial && (!Options.Inst.tutorialOn || Options.Inst.infiniteMode))
			{
				return false;
			}
			if (mode == Mode.Story && Options.Inst.infiniteMode)
			{
				return false;
			}
			if (mode == Mode.Alternative && previousSpawned)
			{
				return false;
			}
			return timesToRandomize != 0 && trackerData.Length != 0;
		}
	}

	[Serializable]
	public class TrackReplacement
	{
		public string name;

		public float minHeight;

		public float maxHeight;

		public TrackerData from;

		public TrackerData[] to;
	}

	public TrackerData decorationTrackerData;

	public TrackerData decorationInfinityTrackerData;

	public TrackSection[] trackSections;

	public TrackerData[] introTracks;

	public TrackerData patchTrack;

	public TrackerData[] infinityCommonIntros;

	public TrackReplacement[] replacements;

	private Dictionary<TrackerData, List<TrackReplacement>> replacementLookupAccelerator;

	public static MasterTrackData Inst;

	private int[] randomShuffleIndex;

	public void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		replacementLookupAccelerator = new Dictionary<TrackerData, List<TrackReplacement>>();
		TrackReplacement[] array = replacements;
		foreach (TrackReplacement trackReplacement in array)
		{
			if (trackReplacement.from != null && trackReplacement.to != null && trackReplacement.to.Length != 0)
			{
				List<TrackReplacement> value;
				if (!replacementLookupAccelerator.TryGetValue(trackReplacement.from, out value))
				{
					value = new List<TrackReplacement>();
					replacementLookupAccelerator.Add(trackReplacement.from, value);
				}
				value.Add(trackReplacement);
			}
		}
	}

	public void RandomShuffleTrackSection(int trackerSectionDataLength)
	{
		if (randomShuffleIndex == null || randomShuffleIndex.Length < trackerSectionDataLength)
		{
			randomShuffleIndex = new int[trackerSectionDataLength];
		}
		for (int i = 0; i < trackerSectionDataLength; i++)
		{
			randomShuffleIndex[i] = i;
		}
		MathUtil.Shuffle(randomShuffleIndex, trackerSectionDataLength);
	}

	public int GetShuffledIndex(int index)
	{
		if (randomShuffleIndex == null)
		{
			return 0;
		}
		return randomShuffleIndex[index];
	}

	public TrackerData GetReplacedTrack(TrackerData trackerData, float currentMasterTrackerHeight)
	{
		List<TrackReplacement> value;
		if (replacementLookupAccelerator.TryGetValue(trackerData, out value))
		{
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				TrackReplacement trackReplacement = value[i];
				if (currentMasterTrackerHeight >= trackReplacement.minHeight && currentMasterTrackerHeight < trackReplacement.maxHeight)
				{
					return trackReplacement.to[UnityEngine.Random.Range(0, trackReplacement.to.Length)];
				}
			}
		}
		return trackerData;
	}
}
