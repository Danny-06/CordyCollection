using System.Collections.Generic;
using UnityEngine;

public class Text : MonoBehaviour
{
	public ReadableText[] defaultText;

	public readonly Dictionary<string, ReadableText> Dict = new Dictionary<string, ReadableText>();

	private static Text sInst;

	public static Text Inst
	{
		get
		{
			if (sInst == null)
			{
				new GameObject("NoText").AddComponent<Text>();
			}
			return sInst;
		}
	}

	public string this[string key]
	{
		get
		{
			ReadableText value = null;
			if (!Dict.TryGetValue(key.ToLower(), out value))
			{
				return (!Application.isEditor) ? string.Empty : string.Format("#({0})", key);
			}
			return value.text;
		}
	}

	public bool Contains(string key)
	{
		return Dict[key.ToLower()] != null;
	}

	private void Awake()
	{
		sInst = this;
		Object.DontDestroyOnLoad(base.gameObject);
		if (defaultText != null)
		{
			for (int i = 0; i < defaultText.Length; i++)
			{
				Dict.Add(defaultText[i].id.ToLower(), defaultText[i]);
			}
		}
		PortLang.Apply(Dict);   // port: translations
	}
}
