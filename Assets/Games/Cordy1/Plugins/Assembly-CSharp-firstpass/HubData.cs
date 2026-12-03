using System;

[Serializable]
public class HubData
{
	public string name;

	public string hubLevel;

	public string[] innerLevels;

	public bool isPremium;

	public bool IsFuture
	{
		get
		{
			return innerLevels.Length == 0;
		}
	}
}
