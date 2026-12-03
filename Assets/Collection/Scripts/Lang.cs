using System;
using UnityEngine;

namespace CordyCollection
{
	// The language of the collection and its games: picked in the selection screen's language list (saved as
	// "Language" in collection.txt), or "" for the system's language. The three games read it through their
	// PortCompat.LanguageCode() (patched by collection_patches.py); a game picks it up when it starts.
	public static class Lang
	{
		// In the order of the language list.
		public static readonly string[] Codes = { "en", "es", "fr", "de", "it", "ru", "ja", "ko", "zh" };

		// Raised when the choice changes (the menu redraws its texts).
		public static event Action Changed;

		private static string sChoice;

		// "" = the system's language.
		public static string Choice
		{
			get
			{
				if (sChoice == null && SaveStore.Ready)
				{
					sChoice = SaveStore.Collection.GetString("Language", "");
					if (sChoice.Length > 0 && Array.IndexOf(Codes, sChoice) < 0)
					{
						sChoice = "";
					}
				}
				return sChoice ?? "";
			}
		}

		public static void Set(string code)
		{
			code = code ?? "";
			if (code == Choice)
			{
				return;
			}
			sChoice = code;
			if (SaveStore.Ready)
			{
				SaveStore.Collection.SetString("Language", code);
				SaveStore.Collection.Save();
			}
			if (Changed != null)
			{
				Changed();
			}
		}

		// The language in effect.
		public static string Code
		{
			get
			{
				string c = Choice;
				return c.Length > 0 ? c : SystemCode;
			}
		}

		// What the games' PortCompat.LanguageCode() returns: the picked language, or null for "the system's"
		// (each game then maps the system language itself, as it does outside the collection).
		public static string GameCode
		{
			get
			{
				string c = Choice;
				return c.Length > 0 ? c : null;
			}
		}

		public static string SystemCode
		{
			get
			{
				switch (Application.systemLanguage)
				{
				case SystemLanguage.Spanish: return "es";
				case SystemLanguage.French: return "fr";
				case SystemLanguage.German: return "de";
				case SystemLanguage.Italian: return "it";
				case SystemLanguage.Russian: return "ru";
				case SystemLanguage.Japanese: return "ja";
				case SystemLanguage.Korean: return "ko";
				case SystemLanguage.Chinese:
				case SystemLanguage.ChineseSimplified:
				case SystemLanguage.ChineseTraditional: return "zh";
				default: return "en";
				}
			}
		}

		// The menu font a language needs: "" = the games' lettering (Latin), else font_<set>.
		public static string FontSet(string code)
		{
			switch (code)
			{
			case "ru":
			case "ja":
			case "ko":
			case "zh":
				return code;
			default:
				return "";
			}
		}

		// Japanese, Korean and Chinese text may break between any two of their characters.
		public static bool IsCjk(char c)
		{
			return (c >= '⺀' && c <= '鿿') || (c >= '가' && c <= '힯') || (c >= '豈' && c <= '﫿') || (c >= '＀' && c <= '￯');
		}
	}
}
