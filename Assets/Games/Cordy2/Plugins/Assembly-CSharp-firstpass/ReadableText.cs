using System;

[Serializable]
public class ReadableText : IComparable<ReadableText>
{
	public string ID;

	public string English;

	public string Japanese;

	public string Korean;

	public string Chinese;

	public string French;

	public string German;

	public string Italian;

	public string Spanish;

	public string Russian;   // port

	private string[] mText;

	public int CompareTo(ReadableText text)
	{
		return ID.CompareTo(text.ID);
	}

	public void Initialize()
	{
		int length = Enum.GetValues(typeof(Language)).Length;
		if (DeviceInfo.IsTV)
		{
			PerformReplacementsForTV();
		}
		mText = new string[length];
		mText[0] = English;
		mText[1] = Japanese;
		mText[2] = Korean;
		mText[3] = Chinese;
		mText[4] = French;
		mText[5] = German;
		mText[6] = Italian;
		mText[7] = Spanish;
		mText[8] = Russian;
	}

	private void PerformReplacementsForTV()
	{
		English = English.Replace("TAP ", "HIT ").Replace("TOUCH AND HOLD ANYWHERE ONSCREEN", "HOLD THE [[jump]] JUMP BUTTON").Replace("HIT TO PLAY!", string.Empty);
	}

	public string GetText(Language lang)
	{
		string text = mText[(int)lang];
		if (text != null && text != string.Empty)
		{
			return text;
		}
		if (lang == Language.English)
		{
			return string.Empty;
		}
		return GetText(Language.English);
	}
}
