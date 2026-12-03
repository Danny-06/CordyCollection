public class LevelStatusData : IStorable
{
	public string sceneName;

	public bool completed;

	public bool collected;

	public bool speeded;

	public float bestTime;

	public bool removedBanner;

	public bool[] zapsCollected = new bool[0];

	public string[] levelTags = new string[0];

	public string[] tagStars = new string[0];

	public int timesPlayed;

	public int starCount
	{
		get
		{
			return (completed ? 1 : 0) + (collected ? 1 : 0) + (speeded ? 1 : 0) + tagStars.Length;
		}
	}

	public int starCountExcludingExtras
	{
		get
		{
			return (completed ? 1 : 0) + (collected ? 1 : 0) + (speeded ? 1 : 0);
		}
	}

	public object Clone()
	{
		LevelStatusData levelStatusData = new LevelStatusData();
		levelStatusData.sceneName = sceneName;
		levelStatusData.completed = completed;
		levelStatusData.collected = collected;
		levelStatusData.speeded = speeded;
		levelStatusData.bestTime = bestTime;
		levelStatusData.removedBanner = removedBanner || completed;
		levelStatusData.zapsCollected = (bool[])zapsCollected.Clone();
		levelStatusData.levelTags = (string[])levelTags.Clone();
		levelStatusData.tagStars = (string[])tagStars.Clone();
		for (int i = 0; i < levelStatusData.levelTags.Length; i++)
		{
			levelStatusData.levelTags[i] = string.Intern(levelStatusData.levelTags[i]);
		}
		for (int j = 0; j < levelStatusData.tagStars.Length; j++)
		{
			levelStatusData.tagStars[j] = string.Intern(levelStatusData.tagStars[j]);
		}
		levelStatusData.timesPlayed = timesPlayed;
		return levelStatusData;
	}

	public static LevelStatusData[] CloneArray(LevelStatusData[] a)
	{
		if (a == null)
		{
			return null;
		}
		LevelStatusData[] array = new LevelStatusData[a.Length];
		for (int i = 0; i < a.Length; i++)
		{
			array[i] = (LevelStatusData)a[i].Clone();
		}
		return array;
	}
}
