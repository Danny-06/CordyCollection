using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Port: Cordy 1 shipped in English only. This adds the languages its sequels have (Spanish, French, German,
// Italian, Russian, Japanese, Korean, Chinese), chosen like theirs from PortCompat.LanguageCode() (the system
// language; the Cordy Collection passes the language picked in its menu instead).
//
// - Resources/Lang/<code>.txt: one line per text. "id<TAB>text" replaces an entry of the game's string table
//   (Text, the "English" object in Bootstrap); "=English text<TAB>text" replaces a text typed into a scene or
//   prefab (or drawn by code), matched exactly. \n in a line is a line break. Made by PortNotes/tools/lang_build.py.
// - Resources/Lang/font_<set>.png + .txt: the font atlas for the language (same layout as the game's own
//   "Berlin Sans FB Demi-44": full-height cells, width = advance). "latin" adds the accented capitals and ¿¡
//   (taken from Cordy 2's font, the same typeface); ru/ja/ko/zh add their scripts (baked from Noto Sans).
// - Japanese and Chinese have no spaces between words, and the game wraps lines only at spaces. For them the
//   wrap breaks at WordBreak (U+200B, an invisible zero-width character in their fonts) instead, and their
//   texts get one between characters (not before closing punctuation), so lines can wrap anywhere, and one
//   after each space of any drawn text (spaces stay: English names like costume names keep theirs).
// - A glyph cell may reach above or below the line (accents on capitals, deep descenders): TextField draws the
//   glyph's quad taller (CellHeight, CellDrop).
public static class PortLang
{
	private static string sCode;
	private static bool sLoaded;
	private static readonly Dictionary<string, string> sIds = new Dictionary<string, string>();
	private static readonly Dictionary<string, string> sLiterals = new Dictionary<string, string>();
	private static FontAtlas sFont;

	public static string Code
	{
		get
		{
			if (sCode == null)
			{
				string c = PortCompat.LanguageCode();
				switch (c)
				{
				case "es":
				case "fr":
				case "de":
				case "it":
				case "ru":
				case "ja":
				case "ko":
				case "zh":
					sCode = c;
					break;
				default:
					sCode = "en";
					break;
				}
			}
			return sCode;
		}
	}

	public static bool IsEnglish
	{
		get { return Code == "en"; }
	}

	private static bool SpreadCharacters
	{
		get { return Code == "ja" || Code == "zh"; }
	}

	public const char ZeroWidthBreak = '​';

	// Where TextField's line wrap may break a line.
	public static char WordBreak
	{
		get { return SpreadCharacters ? ZeroWidthBreak : ' '; }
	}

	public static string WordBreakText
	{
		get { return SpreadCharacters ? "​" : " "; }
	}

	private static void Load()
	{
		if (sLoaded)
		{
			return;
		}
		sLoaded = true;
		sIds.Clear();
		sLiterals.Clear();
		if (IsEnglish)
		{
			return;
		}
		TextAsset table = GameResources.Load<TextAsset>("Lang/" + Code);
		if (table == null)
		{
			Debug.LogWarning("[PortLang] no texts for " + Code);
			return;
		}
		foreach (string raw in table.text.Split('\n'))
		{
			string line = raw.TrimEnd('\r');
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}
			int tab = line.IndexOf('\t');
			if (tab <= 0)
			{
				continue;
			}
			string key = line.Substring(0, tab).Replace("\\n", "\n");
			string value = line.Substring(tab + 1).Replace("\\n", "\n");
			if (SpreadCharacters)
			{
				value = Spread(value);
			}
			if (key[0] == '=')
			{
				sLiterals[key.Substring(1)] = value;
			}
			else
			{
				sIds[key.ToLower()] = value;
			}
		}
	}

	// The game's string table (Text.Awake): replaces the English entries that have a translation.
	public static void Apply(Dictionary<string, ReadableText> dict)
	{
		if (IsEnglish)
		{
			return;
		}
		Load();
		List<string> keys = new List<string>(dict.Keys);
		foreach (string key in keys)
		{
			string value;
			if (sIds.TryGetValue(key, out value))
			{
				ReadableText old = dict[key];
				dict[key] = new ReadableText { id = old.id, text = value, textIOS = value };
				sEnglishOf[value] = old.text;
			}
		}
	}

	// A text about to be drawn (TextField.DrawText): its translation if there is one.
	public static string Translate(string text)
	{
		if (text == null || IsEnglish)
		{
			return text;
		}
		Load();
		string value;
		if (!sLiterals.TryGetValue(text, out value))
		{
			value = text;
		}
		if (SpreadCharacters && value.IndexOf(' ') >= 0)
		{
			// The wrap breaks only at WordBreak here: a space is a break too (English left untranslated, Latin
			// words inside the texts). The space stays; the zero-width break after it is invisible.
			value = value.Replace(" " + ZeroWidthBreak, " ").Replace(" ", " " + ZeroWidthBreak);
		}
		return value;
	}

	// Scale for a one-line text (TextField.DrawText): the game's labels and buttons were laid out for English,
	// with some room to spare. A translation more than 30% (and two letters) wider than its English is drawn
	// smaller to fit that.
	// "text" is what DrawText was given (English, or a string-table entry already translated by Apply).
	public static float FitScale(string text, string shown, TextField field)
	{
		if (IsEnglish || string.IsNullOrEmpty(text) || field == null || field.font == null)
		{
			return 1f;
		}
		string english;
		if (!sEnglishOf.TryGetValue(text, out english))
		{
			english = text;
		}
		if (english == shown)
		{
			return 1f;
		}
		float wEnglish = WidestLine(english, field);
		float wShown = WidestLine(shown, field);
		// room: 30% more, and at least about two letters more for short words (font units, 44 = a line)
		float room = Mathf.Max(wEnglish * 1.3f, wEnglish + 44f);
		if (wEnglish <= 0f || wShown <= room)
		{
			return 1f;
		}
		return Mathf.Max(0.6f, room / wShown);
	}

	private static float WidestLine(string s, TextField field)
	{
		float w = 0f;
		foreach (string line in s.Split('\n'))
		{
			w = Mathf.Max(w, field.ComputeWidthOf(line));
		}
		return w;
	}

	private static readonly Dictionary<string, string> sEnglishOf = new Dictionary<string, string>();

	// The font a text field should use (TextField.Initialize).
	public static FontAtlas FontFor(FontAtlas original)
	{
		if (original == null || IsEnglish)
		{
			return original;
		}
		if (sFont == null)
		{
			string set = Code == "ru" || Code == "ja" || Code == "ko" || Code == "zh" ? Code : "latin";
			Texture2D image = GameResources.Load<Texture2D>("Lang/font_" + set);
			TextAsset table = GameResources.Load<TextAsset>("Lang/font_" + set);
			if (image == null || table == null)
			{
				Debug.LogWarning("[PortLang] no font for " + set);
				return original;
			}
			GameObject go = new GameObject("PortLangFont_" + set);
			Object.DontDestroyOnLoad(go);
			FontAtlas font = go.AddComponent<FontAtlas>();
			font.fontSize = original.fontSize;
			font.ascent = original.ascent;
			font.image = image;
			List<Glyph> glyphs = new List<Glyph>();
			foreach (string raw in table.text.Split('\n'))
			{
				// letter code (decimal), u0, u1, v0, v1, advance [, texels the cell reaches below the line]
				string[] p = raw.Trim().Split(' ');
				if (p.Length < 6 || p.Length > 7 || p[0].StartsWith("#"))
				{
					continue;
				}
				Glyph g = new Glyph();
				g.letter = ((char)int.Parse(p[0])).ToString();
				g.u0 = Num(p[1]);
				g.u1 = Num(p[2]);
				g.v0 = Num(p[3]);
				g.v1 = Num(p[4]);
				g.actualWidth = Num(p[5]);
				if (p.Length == 7)
				{
					sDrops[g] = Num(p[6]) / font.ascent;
				}
				glyphs.Add(g);
			}
			font.glyphs = glyphs.ToArray();
			sFont = font;
		}
		return sFont;
	}

	// Top of a glyph's quad above the line's bottom, in lines (TextField.DrawText). A line's cell is "ascent"
	// texels tall; a glyph of a language font may have a taller cell reaching above the line (accents on
	// capitals) and/or below it (CellDrop), drawn taller to match.
	public static float CellHeight(Glyph glyph, FontAtlas font)
	{
		if (font == null || font.image == null || font.ascent <= 0f)
		{
			return 1f;
		}
		float h = (glyph.v1 - glyph.v0) * font.image.height / font.ascent - CellDrop(glyph);
		return h > 1.02f ? h : 1f;
	}

	// How far a glyph's quad reaches below the line's bottom, in lines.
	public static float CellDrop(Glyph glyph)
	{
		float drop;
		return glyph != null && sDrops.TryGetValue(glyph, out drop) ? drop : 0f;
	}

	private static readonly Dictionary<Glyph, float> sDrops = new Dictionary<Glyph, float>();

	private static float Num(string s)
	{
		return float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
	}

	// Japanese/Chinese: a zero-width break between characters, except before closing punctuation, after opening
	// brackets and inside runs of Latin letters and digits, so the word wrap can break between any two characters.
	private static string Spread(string s)
	{
		const string noBreakBefore = "、。，．！？：；）」』】〉》ー…・%％!?.,:;)";
		StringBuilder b = new StringBuilder(s.Length * 2);
		for (int i = 0; i < s.Length; i++)
		{
			char c = s[i];
			if (i > 0)
			{
				char prev = s[i - 1];
				bool latinRun = IsLatin(prev) && IsLatin(c);
				if (!latinRun && c != ' ' && prev != ' ' && c != '\n' && prev != '\n' && noBreakBefore.IndexOf(c) < 0
					&& "（「『【〈《(".IndexOf(prev) < 0)
				{
					b.Append(ZeroWidthBreak);
				}
			}
			b.Append(c);
		}
		return b.ToString();
	}

	private static bool IsLatin(char c)
	{
		return c < 0x2E80;
	}
}
