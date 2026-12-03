using System;

[Serializable]
public class LevelData
{
	public string levelName;

	public string nextLevel;

	public string prerequisite;

	public int goalSeconds;

	public int starsRequired;

	public int gearCost;

	public bool includeInBuild = true;

	public bool isRegularLevel = true;

	public bool isFree;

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

	public string levelPath
	{
		get
		{
			if (levelFileName == null || levelFileName.Length == 0)
			{
				return "Assets/Build/" + levelName + ".unity";
			}
			return "Assets/" + levelFileName.Replace("*", levelName) + ".unity";
		}
	}

	public string sceneName
	{
		get
		{
			if (levelFileName == null || levelFileName.Length == 0)
			{
				return levelName;
			}
			string text = levelFileName.Replace("*", levelName);
			int num = text.LastIndexOf('/');
			if (num == -1)
			{
				return text;
			}
			return text.Substring(num + 1);
		}
	}

	public LevelData Clone()
	{
		return (LevelData)MemberwiseClone();
	}
}
