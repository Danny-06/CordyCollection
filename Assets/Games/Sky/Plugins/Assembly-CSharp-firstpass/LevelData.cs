using System;

[Serializable]
public class LevelData
{
	public string levelName;

	public string nextLevel;

	public bool includeInBuild = true;

	public bool isRegularLevel = true;

	public string levelFileName;

	[NonSerialized]
	public int globalLevelNumber;

	public string levelDisplayName
	{
		get
		{
			return levelName;
		}
	}
}
