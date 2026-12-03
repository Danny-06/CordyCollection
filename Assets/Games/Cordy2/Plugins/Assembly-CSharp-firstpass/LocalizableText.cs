using System;

public abstract class LocalizableText : ReloadableMonoBehaviour
{
	public string bookName;

	public string sheetName;

	public abstract string[] GetTexts(Language lang);

	public abstract void SetDataFromGoogleDoc(object[] data);

	public abstract Type GetDataType();
}
