using System;
using UnityEngine;

public class WorldMapLevelNode : ReloadableMonoBehaviour
{
	public string levelName = "level1-1";

	public string themeOverride;

	public float tubeRatio = 1f;

	[NonSerialized]
	public bool worldSet_locked;

	[NonSerialized]
	public LevelData worldSet_levelData;

	[NonSerialized]
	public LevelStatusData worldSet_lsd;

	public Transform root;

	public Texture[] texturesSharedWithWorldMap;

	public string displayText
	{
		get
		{
			return (!Text.InstExists) ? levelName : Text.Inst[levelName];
		}
	}

	public int isBonus
	{
		get
		{
			return IsBonusFromLevelName(levelName);
		}
	}

	public static int IsBonusFromLevelName(string levelName)
	{
		if (levelName.StartsWith("bonus"))
		{
			return 1;
		}
		if (levelName.StartsWith("challenge"))
		{
			return 2;
		}
		return 0;
	}

	private void Awake()
	{
		if (!root)
		{
			root = base.transform;
		}
	}
}
