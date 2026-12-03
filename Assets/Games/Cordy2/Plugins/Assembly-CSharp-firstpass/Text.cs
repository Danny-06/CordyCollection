using System;
using System.Collections.Generic;
using UnityEngine;

public class Text : LocalizableText
{
	public Language currentLanguage;

	public ReadableText[] defaultText;

	public readonly Dictionary<string, ReadableText> Dict = new Dictionary<string, ReadableText>();

	public bool isMainInstance;

	[NonSerialized]
	public bool isReady;

	private static Text sInst;

	public static Text Inst
	{
		get
		{
			if (sInst == null)
			{
				sInst = new GameObject("NoText").AddComponent<Text>();
			}
			return sInst;
		}
	}

	public static bool InstExists
	{
		get
		{
			return sInst != null;
		}
	}

	public string this[string key]
	{
		get
		{
			ReadableText value;
			if (Dict.TryGetValue(key.ToLower(), out value))
			{
				return value.GetText(currentLanguage);
			}
			return string.Empty;
		}
	}

	public bool Contains(string key)
	{
		return Dict.ContainsKey(key.ToLower());
	}

	public bool SetIfContains(string key, ref string foundKey)
	{
		if (Contains(key))
		{
			foundKey = key;
			return true;
		}
		return false;
	}

	public Text GetChildText(string name)
	{
		Transform transform = base.transform.Find(name);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<Text>();
	}

	private void Awake()
	{
		if (sInst == null && isMainInstance)
		{
			sInst = this;
		}
		if (defaultText != null)
		{
			for (int i = 0; i < defaultText.Length; i++)
			{
				defaultText[i].Initialize();
				string key = defaultText[i].ID.ToLower();
				Dict.Add(key, defaultText[i]);
			}
		}
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private void Start()
	{
		string language = DeviceInfo.Language;
		switch (language)
		{
		case "en":
			currentLanguage = Language.English;
			break;
		case "ja":
			currentLanguage = Language.Japanese;
			break;
		case "ko":
			currentLanguage = Language.Korean;
			break;
		case "zh":
			currentLanguage = Language.Chinese;
			break;
		case "fr":
			currentLanguage = Language.French;
			break;
		case "de":
			currentLanguage = Language.German;
			break;
		case "it":
			currentLanguage = Language.Italian;
			break;
		case "es":
			currentLanguage = Language.Spanish;
			break;
		case "ru":   // port
			currentLanguage = Language.Russian;
			break;
		}
		if (language.StartsWith("zh"))
		{
			currentLanguage = Language.Chinese;
		}
		isReady = true;
	}

	public override string[] GetTexts(Language lang)
	{
		string[] array = new string[defaultText.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = defaultText[i].GetText(lang);
		}
		return array;
	}

	public override void SetDataFromGoogleDoc(object[] data)
	{
		defaultText = new ReadableText[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			defaultText[i] = data[i] as ReadableText;
		}
	}

	public override Type GetDataType()
	{
		return typeof(ReadableText);
	}
}
