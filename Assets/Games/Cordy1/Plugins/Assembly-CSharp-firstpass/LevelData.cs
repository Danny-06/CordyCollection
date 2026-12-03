using System;

[Serializable]
public class LevelData
{
	public string levelName;

	public string levelDisplayName;

	public bool defaultUnlocked;

	public bool showHUDGear;

	public bool showHUDBattery;

	public bool showHUDTime;

	public bool showResultScreen;

	public bool showMapButton;

	public int goalCollection;

	public int goalTime;

	public int collectionStars;

	public int timeTrialStars;

	public string[] levelsToUnlock;

	[NonSerialized]
	public string[] unlockedByLevels;

	public string invUnlock;

	public bool isPremium;

	public int hubMusicIndex = -1;

	public bool includeInRegular = true;

	public bool includeInLite;

	public string levelFileName;

	public bool includeInBuild
	{
		get
		{
			return includeInRegular;
		}
	}

	public string sceneName
	{
		get
		{
			string result = levelName;
			if (levelFileName != null && levelFileName.Length != 0)
			{
				result = levelFileName;
			}
			return result;
		}
	}
}
