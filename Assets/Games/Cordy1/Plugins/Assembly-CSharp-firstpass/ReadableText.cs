using System;

[Serializable]
public class ReadableText : IComparable<ReadableText>
{
	public string id;

	public string text;

	public string textIOS = string.Empty;

	public int CompareTo(ReadableText text)
	{
		return id.CompareTo(text.id);
	}
}
