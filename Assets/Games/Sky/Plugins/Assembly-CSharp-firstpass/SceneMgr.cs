using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class SceneMgr : MonoBehaviour
{
	private struct ComboIndexPair
	{
		public ComboCounter comboCounter;

		public int comboIndex;
	}

	private struct ComboCounterAndBars
	{
		public ComboCounter comboCounter;

		public List<Bar> bars;
	}

	private class TrackerDataAndChance
	{
		public int sectionIndex;

		public int trackerIndex;

		public float chance;
	}

	public static SceneMgr Inst;

	[NonSerialized]
	public Transform Root;

	[HideInInspector]
	public TrackerData decoTrackerData;

	[HideInInspector]
	public TrackerData trackerData;

	[HideInInspector]
	public MasterTrackData masterTrackData;

	private PlacementStream mPrimaryStream;

	private List<PlacementStream> subStreams = new List<PlacementStream>();

	private List<PlacementStream> dyingSubStreams = new List<PlacementStream>();

	[NonSerialized]
	public float logicalStreamY;

	[NonSerialized]
	public float logicalStreamYSecondary;

	[NonSerialized]
	public float currentMasterTrackHeight;

	[NonSerialized]
	public float previousLowestY = float.NegativeInfinity;

	private float mPrevCordyY;

	private float mMaxCordyY;

	private float mDespawnDistByDifficulty = -50f;

	private int mPauseCount;

	private bool mPendingReinit;

	public float easyDespawnDist = -50f;

	public float mediumDespawnDist = -30f;

	public float hardDespawnDist = -15f;

	private int initializingStreamCount;

	private IEnumerator advanceMasterTracker;

	public bool doGizmos = true;

	public bool StreamsPaused
	{
		get
		{
			return mPauseCount > 0;
		}
	}

	public void PauseStreams(bool isLoop = false)
	{
		mPauseCount++;
		if (isLoop)
		{
			GameEventMgr.Inst.TriggerEvent(GameEventType.EnteredLoop);
		}
	}

	public void UnpauseStreams(bool isLoop = false)
	{
		if (mPauseCount > 0)
		{
			mPauseCount--;
			if (mPauseCount == 0 && isLoop)
			{
				GameEventMgr.Inst.TriggerEvent(GameEventType.ExitedLoop);
			}
		}
	}

	public void RestoreCheckpoint(int id)
	{
		mPrimaryStream.RestoreCheckpoint(id);
	}

	public void SetInitialY(float y)
	{
		logicalStreamY = y;
		logicalStreamYSecondary = y;
		Cordy.Inst.Root.localPosition = new Vector3(0f, y, 0f);
		mPrevCordyY = y;
	}

	public PlacementStream CreateAndActivateNonLoopingSubstream(TrackerData trackerData, float yInitial, int curLoop)
	{
		PlacementStream placementStream = new PlacementStream();
		InitStreamFromTrackerData(trackerData, placementStream, curLoop);
		placementStream.AddPlacementOffset(yInitial);
		subStreams.Add(placementStream);
		return placementStream;
	}

	public PlacementStream CreateAndActivateSubstream(TrackerData trackerData, float startDistance, float autoLoopOffset, int autoLoopCount, int simultaneousLoopCount)
	{
		float yInitial = mPrimaryStream.yPlacementOffset + logicalStreamY + startDistance;
		PlacementStream placementStream = CreateAndActivateNonLoopingSubstream(trackerData, yInitial, 1);
		if (--autoLoopCount > 0)
		{
			UpdateMgr.Inst.StartSequence(null, DoMaintainSubstreamLoops(trackerData, yInitial, autoLoopOffset + trackerData.yScale, autoLoopCount, simultaneousLoopCount, placementStream));
		}
		return placementStream;
	}

	private IEnumerator DoMaintainSubstreamLoops(TrackerData trackerData, float yInitial, float loopOffset, int maxLoopCount, int simultaneousLoops, PlacementStream prevStream)
	{
		int totalCreatedLoops = 1;
		int numActiveLoops = 1;
		Delegates.Action onRemoved = (prevStream.onRemoved = () =>
		{
			numActiveLoops--;
		});
		while (totalCreatedLoops < maxLoopCount)
		{
			yield return null;
			while (numActiveLoops >= simultaneousLoops)
			{
				yield return null;
			}
			if (!StreamsPaused)
			{
				break;
			}
			yInitial += loopOffset;
			numActiveLoops++;
			SceneMgr sceneMgr = this;
			float yInitial2 = yInitial;
			int curLoop;
			totalCreatedLoops = (curLoop = totalCreatedLoops + 1);
			prevStream = sceneMgr.CreateAndActivateNonLoopingSubstream(trackerData, yInitial2, curLoop);
			prevStream.onRemoved = onRemoved;
		}
	}

	public float GetDespawnDistByDifficulty()
	{
		return mDespawnDistByDifficulty;
	}

	public void SetDespawnDistByDifficulty()
	{
		if (Options.Inst != null)
		{
			switch (Options.Inst.difficulty)
			{
			case Difficulty.Easy:
				mDespawnDistByDifficulty = easyDespawnDist;
				break;
			case Difficulty.Medium:
				mDespawnDistByDifficulty = mediumDespawnDist;
				break;
			case Difficulty.Hard:
				mDespawnDistByDifficulty = hardDespawnDist;
				break;
			default:
				mDespawnDistByDifficulty = -50f;
				break;
			}
		}
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		Root = base.transform;
	}

	private void Start()
	{
		SetDespawnDistByDifficulty();
		if (Options.Inst != null)
		{
			Options.Inst.onDifficultyChanged += SetDespawnDistByDifficulty;
		}
	}

	private static object CustomFieldValueConverter(SerializablePrimitive value)
	{
		return value.Get();
	}

	private void InitStreamFromTrackerDataAndAddPlacementOffset(TrackerData trackerData, PlacementStream stream, float placementOffset, float maxHeight = -1f, float negativeMinHeight = 1f)
	{
		InitStreamFromTrackerData(trackerData, stream, 1);
		stream.AddPlacementOffset(placementOffset);
		if (maxHeight >= 0f)
		{
			stream.RemoveObjectsAbove(maxHeight);
		}
		if (negativeMinHeight <= 0f)
		{
			stream.RemoveObjectsBelow(0f - negativeMinHeight);
		}
	}

	private void InitStreamFromTrackerData(TrackerData trackerData, PlacementStream stream, int curLoop, [Optional][DefaultParameterValue(0f)] float yOffset, [Optional][DefaultParameterValue(0f)] float xOffset, [Optional][DefaultParameterValue(0f)] float zOffset, [Optional][DefaultParameterValue(false)] bool doRotation, [Optional] Quaternion rotation, PlacementStream.DifficultyOptions difficultyOptionsOverride = PlacementStream.DifficultyOptions.Any, int depth = 0)
	{
		if (depth > 50)
		{
			return;
		}
		initializingStreamCount++;
		Track[] tracks = trackerData.Tracks;
		float xScale = trackerData.xScale;
		float num = trackerData.yScale;
		if (num == 0f)
		{
			num = 5000f;
		}
		int num2 = tracks.Length;
		for (int i = 0; i < num2; i++)
		{
			Track track = tracks[i];
			if (track.disabled)
			{
				continue;
			}
			track.EnsureConsistency();
			Bar.SortBarArray(track.Bars);
			Bar[] bars = track.Bars;
			foreach (Bar bar in bars)
			{
				PlacementStream.SpawnEventArgs defaults = PlacementStream.SpawnEventArgs.Defaults;
				bar.EnsureConsistency();
				defaults.prefab = ((!(bar.prefab == null)) ? bar.prefab : track.spawnablePrefab);
				defaults.despawnDist = ((!(defaults.prefab != null) || !(defaults.prefab.extraDespawnDistance < 0f)) ? Inst.GetDespawnDistByDifficulty() : (Inst.GetDespawnDistByDifficulty() + defaults.prefab.extraDespawnDistance));
				float spawnDist = defaults.spawnDist;
				if (defaults.prefab != null && defaults.prefab.extraSpawnDistance > 0f)
				{
					defaults.spawnDist = spawnDist + defaults.prefab.extraSpawnDistance;
				}
				defaults.randomPrefab = bar.randomPrefab;
				TrackerData trackerData2 = bar.subTrackerData;
				if (defaults.randomPrefab != null)
				{
					float num3 = UnityEngine.Random.Range(0f, 100f);
					float num4 = 0f;
					float num5 = 0f;
					for (int k = 0; k < MathUtil.Min(defaults.randomPrefab.m_lsfChanceToSpawnAsRandom.Length, defaults.randomPrefab.m_lsxRandomPrefab.Length); k++)
					{
						num5 += defaults.randomPrefab.m_lsfChanceToSpawnAsRandom[k];
						if (num3 >= num4 && num3 <= num5)
						{
							defaults.prefab = defaults.randomPrefab.m_lsxRandomPrefab[k];
							if (k < defaults.randomPrefab.m_lsxRandomSubTrackerData.Length)
							{
								trackerData2 = defaults.randomPrefab.m_lsxRandomSubTrackerData[k];
							}
							break;
						}
						num4 += defaults.randomPrefab.m_lsfChanceToSpawnAsRandom[k];
					}
				}
				if (!(defaults.prefab != null) && !(trackerData2 != null))
				{
					continue;
				}
				defaults.difficultyOptions = bar.difficultyOptions;
				if (defaults.difficultyOptions == PlacementStream.DifficultyOptions.Any && difficultyOptionsOverride != PlacementStream.DifficultyOptions.Any)
				{
					defaults.difficultyOptions = difficultyOptionsOverride;
				}
				if (bar.yCount <= 1 && bar.xCount <= 1)
				{
					defaults.x = bar.x * xScale;
					defaults.y = bar.y * num;
					defaults.z = bar.z;
					if (doRotation)
					{
						Vector3 vector = new Vector3(defaults.x, defaults.y, defaults.z);
						vector = rotation * vector;
						defaults.x = vector.x;
						defaults.y = vector.y;
						defaults.z = vector.z;
					}
					defaults.x += xOffset;
					defaults.y += yOffset;
					defaults.z += zOffset;
					defaults.xRot = bar.xRot;
					defaults.yRot = bar.yRot;
					defaults.zRot = bar.zRot;
					defaults.xRange = bar.xRange * xScale;
					defaults.yRange = bar.yRange * num;
					defaults.x += UnityEngine.Random.Range(defaults.xRange * -0.5f, defaults.xRange * 0.5f);
					defaults.y += UnityEngine.Random.Range(defaults.yRange * -0.5f, defaults.yRange * 0.5f);
					defaults.despawnDist = ((!(defaults.prefab != null) || !(defaults.prefab.extraDespawnDistance < 0f)) ? Inst.GetDespawnDistByDifficulty() : (Inst.GetDespawnDistByDifficulty() + defaults.prefab.extraDespawnDistance));
					if (defaults.prefab != null && defaults.prefab.extraSpawnDistance > 0f)
					{
						defaults.spawnDist = spawnDist + defaults.prefab.extraSpawnDistance;
					}
					if ((bool)trackerData2)
					{
						bool flag = defaults.zRot != 0f || defaults.yRot != 0f || defaults.xRot != 0f;
						Quaternion rotation2 = ((!flag) ? Quaternion.identity : Quaternion.Euler(defaults.xRot, defaults.yRot, defaults.zRot));
						InitStreamFromTrackerData(trackerData2, stream, curLoop, defaults.y, defaults.x, defaults.z, flag, rotation2, defaults.difficultyOptions, depth + 1);
					}
					else if (defaults.prefab != null)
					{
						stream.AddSpawnEvent(defaults);
					}
					continue;
				}
				float num6 = bar.xCount;
				if (bar.xRange < 0.5f)
				{
					num6--;
				}
				for (int l = 0; l < bar.yCount; l++)
				{
					float num7 = MathUtil.Wrap01(bar.y + ((bar.yCount <= 1) ? 0f : (2f * bar.yRange * (float)l / ((float)bar.yCount - 1f) - bar.yRange)));
					for (int m = 0; m < bar.xCount; m++)
					{
						if (defaults.randomPrefab != null)
						{
							float num8 = UnityEngine.Random.Range(0f, 100f);
							float num9 = 0f;
							float num10 = 0f;
							for (int n = 0; n < defaults.randomPrefab.m_lsfChanceToSpawnAsRandom.Length; n++)
							{
								num10 += defaults.randomPrefab.m_lsfChanceToSpawnAsRandom[n];
								if (num8 >= num9 && num8 <= num10)
								{
									defaults.prefab = defaults.randomPrefab.m_lsxRandomPrefab[n];
									if (n < defaults.randomPrefab.m_lsxRandomSubTrackerData.Length)
									{
										trackerData2 = defaults.randomPrefab.m_lsxRandomSubTrackerData[n];
									}
									break;
								}
								num9 += defaults.randomPrefab.m_lsfChanceToSpawnAsRandom[n];
							}
						}
						defaults.x = ((bar.xCount > 1) ? ((bar.x - bar.xRange + (float)m * 2f * bar.xRange / num6) * xScale) : (bar.x * xScale));
						defaults.y = num7 * num;
						defaults.z = bar.z;
						if (doRotation)
						{
							Vector3 vector2 = new Vector3(defaults.x, defaults.y, defaults.z);
							vector2 = rotation * vector2;
							defaults.x = vector2.x;
							defaults.y = vector2.y;
							defaults.z = vector2.z;
						}
						defaults.x += xOffset;
						defaults.y += yOffset;
						defaults.z += zOffset;
						defaults.xRot = bar.xRot;
						defaults.yRot = bar.yRot;
						defaults.zRot = bar.zRot;
						defaults.xRange = ((bar.xCount > 1) ? 0f : (bar.xRange * xScale));
						defaults.yRange = ((bar.yCount > 1) ? 0f : (bar.yRange * num));
						defaults.x += UnityEngine.Random.Range(defaults.xRange * -0.5f, defaults.xRange * 0.5f);
						defaults.y += UnityEngine.Random.Range(defaults.yRange * -0.5f, defaults.yRange * 0.5f);
						defaults.despawnDist = ((!(defaults.prefab != null) || !(defaults.prefab.extraDespawnDistance < 0f)) ? Inst.GetDespawnDistByDifficulty() : (Inst.GetDespawnDistByDifficulty() + defaults.prefab.extraDespawnDistance));
						if (defaults.prefab != null && defaults.prefab.extraSpawnDistance > 0f)
						{
							defaults.spawnDist = spawnDist + defaults.prefab.extraSpawnDistance;
						}
						if ((bool)trackerData2)
						{
							bool flag2 = defaults.zRot != 0f || defaults.yRot != 0f || defaults.xRot != 0f;
							Quaternion rotation3 = ((!flag2) ? Quaternion.identity : Quaternion.Euler(defaults.xRot, defaults.yRot, defaults.zRot));
							InitStreamFromTrackerData(trackerData2, stream, curLoop, defaults.y, defaults.x, defaults.z, flag2, rotation3, defaults.difficultyOptions, depth + 1);
						}
						else if (defaults.prefab != null)
						{
							stream.AddSpawnEvent(defaults);
						}
					}
				}
			}
		}
		initializingStreamCount--;
	}

	private IEnumerator DoAdvanceMasterTracker()
	{
		if (masterTrackData == null)
		{
			yield break;
		}
		if (masterTrackData.introTracks.Length != 0)
		{
			TrackerData introTracker = masterTrackData.introTracks[UnityEngine.Random.Range(0, masterTrackData.introTracks.Length)];
			if (HelperSpawnNextTrackInMasterTracker2(introTracker))
			{
				yield return null;
			}
		}
		float introHeight = currentMasterTrackHeight;
		int numSections = masterTrackData.trackSections.Length;
		float negativeMinHeight = 1f;
		float maxHeight = CordyStatus.Inst.maxMaxHeightProgression;
		maxHeight = Mathf.Floor(maxHeight - maxHeight % 100f);
		if (maxHeight >= 4999f)
		{
			maxHeight = float.PositiveInfinity;
		}
		bool anyYields;
		do
		{
			anyYields = false;
			if (currentMasterTrackHeight < maxHeight)
			{
				Options.Inst.infiniteMode = true;
				bool tutorialOn = Options.Inst.tutorialOn;
				bool sectionEnabled = true;
				float currentRandomizedHeight = currentMasterTrackHeight;
				List<TrackerDataAndChance> dataAndChancesList = new List<TrackerDataAndChance>();
				for (int sectionIndex = 0; sectionIndex < numSections; sectionIndex++)
				{
					if (!(currentRandomizedHeight < maxHeight))
					{
						break;
					}
					MasterTrackData.TrackSection section = masterTrackData.trackSections[sectionIndex];
					bool enabledInInfinity = section.IsEnabled(sectionEnabled);
					Options.Inst.infiniteMode = false;
					Options.Inst.tutorialOn = false;
					sectionEnabled = section.IsEnabled(sectionEnabled);
					Options.Inst.tutorialOn = tutorialOn;
					Options.Inst.infiniteMode = true;
					if (!sectionEnabled)
					{
						continue;
					}
					int numTrackers = section.trackerData.Length;
					Options.Inst.infiniteMode = false;
					int numTimesToRandomize = section.timesToRandomize;
					Options.Inst.infiniteMode = true;
					int numTimes = ((numTimesToRandomize >= 0) ? numTimesToRandomize : numTrackers);
					int numIters = 1;
					float chance = MathUtil.Max((float)(numTimes + section.infinityChanceBonus) / (float)numTrackers, 0.02f);
					while (chance > 1f)
					{
						chance *= 0.5f;
						numIters *= 2;
					}
					int timesAddedToHeight = 0;
					for (int iter = 0; iter < numIters; iter++)
					{
						for (int trackerIndex = 0; trackerIndex < numTrackers; trackerIndex++)
						{
							if (!(currentRandomizedHeight < maxHeight))
							{
								break;
							}
							TrackerDataAndChance tdac = new TrackerDataAndChance
							{
								sectionIndex = sectionIndex,
								trackerIndex = trackerIndex,
								chance = chance
							};
							if (enabledInInfinity)
							{
								dataAndChancesList.Add(tdac);
							}
							TrackerData trackerData = masterTrackData.trackSections[sectionIndex].trackerData[trackerIndex];
							if (trackerData != null && timesAddedToHeight < numTimes)
							{
								currentRandomizedHeight += trackerData.yScale;
								timesAddedToHeight++;
							}
						}
					}
				}
				TrackerDataAndChance[] dataAndChances = dataAndChancesList.ToArray();
				if (dataAndChances.Length != 0)
				{
					if (dataAndChances.Length != 1 && (masterTrackData.introTracks.Length == 0 || currentMasterTrackHeight > 5f) && masterTrackData.patchTrack != null && HelperSpawnNextTrackInMasterTracker2(masterTrackData.patchTrack))
					{
						negativeMinHeight = 0f - masterTrackData.patchTrack.yScale;
						currentMasterTrackHeight -= masterTrackData.patchTrack.yScale;
						anyYields = true;
						yield return null;
					}
					List<TrackerDataAndChance> dataAndChancesList2 = new List<TrackerDataAndChance>();
					while (currentMasterTrackHeight < maxHeight)
					{
						dataAndChancesList2.AddRange(dataAndChances);
						if (dataAndChances.Length != 1)
						{
							dataAndChancesList2.RemoveAt(0);
						}
						while (dataAndChancesList2.Count != 0 && currentMasterTrackHeight < maxHeight)
						{
							if (masterTrackData.infinityCommonIntros.Length != 0 && (currentMasterTrackHeight + 20f) % 1000f < 40f)
							{
								int index = UnityEngine.Random.Range(0, masterTrackData.infinityCommonIntros.Length);
								if (HelperSpawnNextTrackInMasterTracker2(masterTrackData.infinityCommonIntros[index], -1f, negativeMinHeight))
								{
									negativeMinHeight = 1f;
									anyYields = true;
									yield return null;
									continue;
								}
							}
							int index2 = UnityEngine.Random.Range(0, dataAndChancesList2.Count);
							TrackerDataAndChance tdac2 = dataAndChancesList2[index2];
							if (UnityEngine.Random.value < tdac2.chance && HelperSpawnNextTrackInMasterTracker(tdac2.sectionIndex, tdac2.trackerIndex, -1f, negativeMinHeight))
							{
								negativeMinHeight = 1f;
								anyYields = true;
								yield return null;
							}
							dataAndChancesList2.RemoveAt(index2);
						}
					}
					if (currentMasterTrackHeight > 5f && masterTrackData.patchTrack != null && HelperSpawnNextTrackInMasterTracker2(masterTrackData.patchTrack))
					{
						negativeMinHeight = 0f - masterTrackData.patchTrack.yScale;
						currentMasterTrackHeight -= masterTrackData.patchTrack.yScale;
						anyYields = true;
						yield return null;
					}
				}
			}
			Options.Inst.infiniteMode = false;
			bool sectionEnabled2 = true;
			float skippedHeight = introHeight;
			introHeight = 0f;
			int firstSectionIndex;
			for (firstSectionIndex = 0; firstSectionIndex < numSections; firstSectionIndex++)
			{
				if (!(skippedHeight < maxHeight))
				{
					break;
				}
				int sectionIndex2 = firstSectionIndex;
				MasterTrackData.TrackSection section2 = masterTrackData.trackSections[sectionIndex2];
				sectionEnabled2 = section2.IsEnabled(sectionEnabled2);
				if (!sectionEnabled2)
				{
					continue;
				}
				int numTrackers2 = section2.trackerData.Length;
				int numTimesToRandomize2 = section2.timesToRandomize;
				if (numTimesToRandomize2 < 0)
				{
					for (int i = 0; i < numTrackers2; i++)
					{
						TrackerData trackerData2 = masterTrackData.trackSections[sectionIndex2].trackerData[i];
						if (trackerData2 != null)
						{
							skippedHeight += trackerData2.yScale;
						}
					}
					continue;
				}
				for (int shuffleIndex = 0; shuffleIndex < numTimesToRandomize2; shuffleIndex++)
				{
					int shuffleMod = shuffleIndex % numTrackers2;
					int trackerIndex2 = shuffleMod;
					TrackerData trackerData3 = masterTrackData.trackSections[sectionIndex2].trackerData[trackerIndex2];
					if (trackerData3 != null)
					{
						skippedHeight += trackerData3.yScale;
					}
				}
			}
			bool sectionEnabled3 = true;
			for (int j = firstSectionIndex; j < numSections; j++)
			{
				if (!(currentMasterTrackHeight < 5001f))
				{
					break;
				}
				MasterTrackData.TrackSection section3 = masterTrackData.trackSections[j];
				sectionEnabled3 = section3.IsEnabled(sectionEnabled3);
				if (!sectionEnabled3)
				{
					continue;
				}
				int numTrackers3 = section3.trackerData.Length;
				int numTimesToRandomize3 = section3.timesToRandomize;
				if (numTimesToRandomize3 < 0)
				{
					for (int k = 0; k < numTrackers3; k++)
					{
						if (HelperSpawnNextTrackInMasterTracker(j, k, -1f, negativeMinHeight))
						{
							negativeMinHeight = 1f;
							anyYields = true;
							yield return null;
						}
					}
					continue;
				}
				for (int l = 0; l < numTimesToRandomize3; l++)
				{
					int shuffleMod2 = l % numTrackers3;
					if (shuffleMod2 == 0)
					{
						masterTrackData.RandomShuffleTrackSection(numTrackers3);
					}
					int trackerIndex3 = masterTrackData.GetShuffledIndex(shuffleMod2);
					if (HelperSpawnNextTrackInMasterTracker(j, trackerIndex3, -1f, negativeMinHeight))
					{
						negativeMinHeight = 1f;
						anyYields = true;
						yield return null;
					}
				}
			}
			maxHeight = float.PositiveInfinity;
		}
		while (anyYields);
	}

	public void Initialize()
	{
		masterTrackData = MasterTrackData.Inst;
		mPendingReinit = true;
	}

	public void ReInitialize()
	{
		PlacementStream placementStream = new PlacementStream();
		placementStream.canUpdateLowest = false;
		mPrimaryStream = placementStream;
		if (masterTrackData != null)
		{
			decoTrackerData = masterTrackData.decorationTrackerData;
			if (decoTrackerData != null)
			{
				InitStreamFromTrackerData(decoTrackerData, placementStream, 1);
			}
		}
		logicalStreamY = 0f;
		currentMasterTrackHeight = 0f;
		previousLowestY = float.NegativeInfinity;
		advanceMasterTracker = DoAdvanceMasterTracker();
		mPendingReinit = false;
	}

	public void PreAllocate()
	{
	}

	public void UpdateStreams()
	{
		if (mPendingReinit)
		{
			if (StreamsPaused)
			{
				return;
			}
			ReInitialize();
		}
		if (initializingStreamCount > 0)
		{
			return;
		}
		float y = Cordy.Inst.Root.localPosition.y;
		float dy = y - mPrevCordyY;
		if (!StreamsPaused)
		{
			logicalStreamY = y;
			mPrimaryStream.Advance(logicalStreamY);
		}
		else if (mPrimaryStream != null)
		{
			logicalStreamYSecondary = mPrimaryStream.AddPlacementOffset(dy);
		}
		for (int num = subStreams.Count - 1; num >= 0; num--)
		{
			PlacementStream placementStream = subStreams[num];
			float num2 = mPrimaryStream.yPlacementOffset + logicalStreamY - placementStream.yPlacementOffset;
			placementStream.Advance(num2);
			if (placementStream.numPendingUnspawns <= 0 && num2 > placementStream.GetNextEventY())
			{
				subStreams.RemoveAt(num);
				if (placementStream.onRemoved != null)
				{
					placementStream.onRemoved();
				}
				if (!StreamsPaused)
				{
					dyingSubStreams.Add(placementStream);
				}
			}
		}
		for (int num3 = dyingSubStreams.Count - 1; num3 >= 0; num3--)
		{
			PlacementStream placementStream2 = dyingSubStreams[num3];
			placementStream2.AddPlacementOffset(dy);
			if (placementStream2.numPendingUnspawns <= 0)
			{
				dyingSubStreams.RemoveAt(num3);
			}
		}
		if (y > mMaxCordyY)
		{
			mMaxCordyY = y;
		}
		Cordy.Inst.Status.HeightChange(y);
		mPrevCordyY = y;
		if (!StreamsPaused && mPrevCordyY >= currentMasterTrackHeight - 10f)
		{
			advanceMasterTracker.MoveNext();
		}
	}

	private bool HelperSpawnNextTrackInMasterTracker(int trackerSectionIndex, int trackerIndex, float maxHeight = -1f, float negativeMinHeight = 1f)
	{
		if (trackerSectionIndex >= masterTrackData.trackSections.Length || masterTrackData.trackSections[trackerSectionIndex].trackerData == null || trackerIndex >= masterTrackData.trackSections[trackerSectionIndex].trackerData.Length)
		{
			return true;
		}
		return HelperSpawnNextTrackInMasterTracker2(masterTrackData.trackSections[trackerSectionIndex].trackerData[trackerIndex], maxHeight, negativeMinHeight);
	}

	private bool HelperSpawnNextTrackInMasterTracker2(TrackerData tdata, float maxHeight = -1f, float negativeMinHeight = 1f)
	{
		tdata = masterTrackData.GetReplacedTrack(tdata, currentMasterTrackHeight);
		if (tdata == null)
		{
			return true;
		}
		bool result = true;
		trackerData = tdata;
		if (currentMasterTrackHeight + trackerData.yScale >= mPrevCordyY - 50f)
		{
			PlacementStream placementStream = new PlacementStream();
			InitStreamFromTrackerDataAndAddPlacementOffset(trackerData, placementStream, currentMasterTrackHeight, maxHeight, negativeMinHeight);
			subStreams.Add(placementStream);
			if ((bool)FlurryHelper.Inst)
			{
				FlurryHelper.Inst.lastLoadedTrackerName = trackerData.name;
			}
		}
		if (maxHeight < 0f)
		{
			currentMasterTrackHeight += trackerData.yScale;
		}
		else
		{
			currentMasterTrackHeight = maxHeight;
		}
		if (currentMasterTrackHeight > 700f)
		{
			Options.Inst.difficulty = Difficulty.Hard;
		}
		else if (currentMasterTrackHeight > 400f)
		{
			Options.Inst.difficulty = Difficulty.Medium;
		}
		else
		{
			Options.Inst.difficulty = Difficulty.Easy;
		}
		return result;
	}

	public void ResetPlacementStreams()
	{
		for (int num = subStreams.Count - 1; num >= 0; num--)
		{
			PlacementStream placementStream = subStreams[num];
			placementStream.TriggerAllUnspawnEvents();
			subStreams.RemoveAt(num);
		}
		if (mPrimaryStream != null)
		{
			mPrimaryStream.TriggerAllUnspawnEvents();
			mPrimaryStream.Reset();
		}
	}

	public void ResetStreams()
	{
		mPendingReinit = true;
	}

	private void OnDestroy()
	{
		Inst = null;
		if (Options.Inst != null)
		{
			Options.Inst.onDifficultyChanged -= SetDespawnDistByDifficulty;
		}
	}
}
