using System.Collections.Generic;
using UnityEngine;

namespace CordyCollection
{
	// The collection's own words, in the language in effect (Lang.Code). They are kept in
	// Resources/Collection/texts.txt: a block per text, its key and then "<language>: text" lines.
	public static class Texts
	{
		private static Dictionary<string, Dictionary<string, string>> sTable;

		private static void Load()
		{
			if (sTable != null)
			{
				return;
			}
			sTable = new Dictionary<string, Dictionary<string, string>>();
			TextAsset asset = Resources.Load<TextAsset>("Collection/texts");
			Dictionary<string, string> current = null;
			foreach (string raw in asset.text.Split('\n'))
			{
				string line = raw.TrimEnd('\r');
				if (line.Trim().Length == 0 || line.StartsWith("#"))
				{
					current = null;
					continue;
				}
				if (current == null)
				{
					current = new Dictionary<string, string>();
					sTable[line.Trim()] = current;
					continue;
				}
				int colon = line.IndexOf(": ");
				if (colon > 0)
				{
					current[line.Substring(0, colon)] = line.Substring(colon + 2);
				}
			}
		}

		// A text in a given language (English when it has none).
		public static string In(string code, string key)
		{
			Load();
			Dictionary<string, string> entry;
			if (!sTable.TryGetValue(key, out entry))
			{
				return key;
			}
			string text;
			if (entry.TryGetValue(code, out text) || entry.TryGetValue("en", out text))
			{
				return text;
			}
			return key;
		}

		public static string Get(string key)
		{
			return In(Lang.Code, key);
		}

		public static string Choose { get { return Get("Choose"); } }
		public static string Play { get { return Get("Play"); } }
		public static string Yes { get { return Get("Yes"); } }
		public static string No { get { return Get("No"); } }
		public static string LeaveTitle { get { return Get("LeaveTitle"); } }
		public static string QuitTitle { get { return Get("QuitTitle"); } }
		public static string QuitMessage { get { return Get("QuitMessage"); } }
		public static string SavesTitle { get { return Get("SavesTitle"); } }

		// Android 11 and later: shown once per install, before asking for "All files access".
		public static string SavesMessage { get { return Get("SavesMessage"); } }

		public static string Language { get { return Get("Language"); } }
		public static string Automatic { get { return Get("Automatic"); } }

		// A language's name in its own words (the language list).
		public static string NameOf(string code)
		{
			return In(code, "Name");
		}

		public static string LeaveMessage(string game)
		{
			return Get("LeaveMessage").Replace("{0}", game);
		}
	}
}
