using System;

[Serializable]
public class ReadableText : IComparable<ReadableText>
{
	public string ID;

	public string English;

	public string EnglishIOS;

	public string Japanese;

	public string JapaneseIOS;

	public string Korean;

	public string KoreanIOS;

	public string Chinese;

	public string ChineseIOS;

	public string French;

	public string FrenchIOS;

	public string German;

	public string GermanIOS;

	public string Italian;

	public string ItalianIOS;

	public string Spanish;

	public string SpanishIOS;

	public string Russian;

	public string RussianIOS;

	private string[] mText;

	private string[] mTextIOS;

	public int CompareTo(ReadableText text)
	{
		return ID.CompareTo(text.ID);
	}

	public void Initialize()
	{
		int length = Enum.GetValues(typeof(Language)).Length;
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
		mTextIOS = new string[length];
		mTextIOS[0] = EnglishIOS;
		mTextIOS[1] = JapaneseIOS;
		mTextIOS[2] = KoreanIOS;
		mTextIOS[3] = ChineseIOS;
		mTextIOS[4] = FrenchIOS;
		mTextIOS[5] = GermanIOS;
		mTextIOS[6] = ItalianIOS;
		mTextIOS[7] = SpanishIOS;
		mTextIOS[8] = RussianIOS;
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
