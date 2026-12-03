using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CordyCollection
{
	// The games' own lettering: the "Default" font of Cordy 2 (its texture decoded from the game's packed
	// colour format, PortNotes/tools/rgbb_decode.ps1; glyph table exported by font_export.py). Russian,
	// Japanese, Korean and Chinese have their own fonts (font_<set>, PortNotes/tools/menu_fonts.py): the same
	// letters where the games' font has them, the rest drawn from Noto Sans in the same style.
	public class CordyFont
	{
		[Serializable]
		private class GlyphData
		{
			public string letter;
			public float u0, u1, v0, v1, pixelOffsetX, pixelOffsetY, pixelWidth, pixelHeight, actualWidth;
		}

		[Serializable]
		private class FontData
		{
			public int fontSize;
			public float ascent;
			public GlyphData[] glyphs;
		}

		public struct Glyph
		{
			public Rect Uv;
			public float OffsetX, OffsetY, Width, Height, Advance;
		}

		private static readonly Dictionary<string, CordyFont> sFonts = new Dictionary<string, CordyFont>();

		private readonly Dictionary<char, Glyph> mGlyphs = new Dictionary<char, Glyph>();
		public readonly Texture2D Texture;
		public readonly float Size, Descent;

		// set: "" for the games' font, or a language from Lang.FontSet.
		public static CordyFont Get(string set)
		{
			set = set ?? "";
			CordyFont f;
			if (!sFonts.TryGetValue(set, out f))
			{
				f = new CordyFont(set.Length == 0 ? "Collection/font" : "Collection/font_" + set);
				sFonts[set] = f;
			}
			return f;
		}

		// The font of the language in effect.
		public static CordyFont Current
		{
			get { return Get(Lang.FontSet(Lang.Code)); }
		}

		private CordyFont(string path)
		{
			FontData data = JsonUtility.FromJson<FontData>(Resources.Load<TextAsset>(path).text);
			Texture = Resources.Load<Texture2D>(path);
			Size = data.fontSize;
			Descent = data.fontSize - data.ascent;
			foreach (GlyphData g in data.glyphs)
			{
				if (string.IsNullOrEmpty(g.letter) || mGlyphs.ContainsKey(g.letter[0]))
				{
					continue;
				}
				mGlyphs[g.letter[0]] = new Glyph
				{
					Uv = Rect.MinMaxRect(g.u0, 1f - g.v1, g.u1, 1f - g.v0),
					OffsetX = g.pixelOffsetX,
					OffsetY = g.pixelOffsetY,
					Width = g.pixelWidth,
					Height = g.pixelHeight,
					Advance = g.actualWidth,
				};
			}
		}

		public Glyph For(char c)
		{
			Glyph g;
			if (mGlyphs.TryGetValue(c, out g))
			{
				return g;
			}
			char upper = char.ToUpperInvariant(c);
			if (mGlyphs.TryGetValue(upper, out g))
			{
				return g;
			}
			return mGlyphs[' '];
		}

		public float Width(string line)
		{
			float w = 0f;
			foreach (char c in line)
			{
				w += For(c).Advance;
			}
			return w;
		}
	}

	// A uGUI graphic that draws text with the Cordy font, laid out the way the games' TextField does it.
	public class CordyText : MaskableGraphic
	{
		[SerializeField] private string mText = "";
		[SerializeField] private float mSize = 44f;
		[SerializeField] private TextAnchor mAlignment = TextAnchor.MiddleCenter;
		[SerializeField] private float mLineSpacing = 1.05f;
		[SerializeField] private bool mWrap;
		[SerializeField] private float mMaxWidth;
		private string mFontSet;   // null: the font of the language in effect

		public string text
		{
			get { return mText; }
			set { if (mText != value) { mText = value ?? ""; SetVerticesDirty(); } }
		}

		public float size
		{
			get { return mSize; }
			set { mSize = value; SetVerticesDirty(); }
		}

		public TextAnchor alignment
		{
			get { return mAlignment; }
			set { mAlignment = value; SetVerticesDirty(); }
		}

		public bool wrap
		{
			get { return mWrap; }
			set { mWrap = value; SetVerticesDirty(); }
		}

		// One-line text wider than this (canvas units) is drawn smaller to fit; 0 = no limit.
		public float maxWidth
		{
			get { return mMaxWidth; }
			set { mMaxWidth = value; SetVerticesDirty(); }
		}

		// The font of a language set (Lang.FontSet), whatever the language in effect (the language list draws
		// each language's name in its own letters). null = follow the language in effect.
		public string fontSet
		{
			get { return mFontSet; }
			set { mFontSet = value; SetAllDirty(); }
		}

		public CordyFont font
		{
			get { return mFontSet != null ? CordyFont.Get(mFontSet) : CordyFont.Current; }
		}

		public override Texture mainTexture
		{
			get { return font.Texture; }
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			Lang.Changed += SetAllDirty;
		}

		protected override void OnDisable()
		{
			Lang.Changed -= SetAllDirty;
			base.OnDisable();
		}

		// Width the text needs at its size (longest line).
		public float PreferredWidth
		{
			get
			{
				CordyFont f = font;
				float w = 0f;
				foreach (string line in mText.Split('\n'))
				{
					w = Mathf.Max(w, f.Width(line));
				}
				return w * mSize / f.Size;
			}
		}

		// Breaks a paragraph into pieces that may end a line: words, and each Japanese/Korean/Chinese character
		// (with any closing punctuation after it). "space" = a space came before the piece.
		private struct Piece
		{
			public string Text;
			public bool Space;
		}

		private const string NoBreakBefore = "、。，．！？：；）」』】〉》ー…・%％!?.,:;)";
		private const string NoBreakAfter = "（「『【〈《(";

		private static List<Piece> Pieces(string para)
		{
			List<Piece> pieces = new List<Piece>();
			int i = 0;
			bool space = false;
			while (i < para.Length)
			{
				if (para[i] == ' ')
				{
					space = true;
					i++;
					continue;
				}
				int j = i + 1;
				if (!Lang.IsCjk(para[i]))
				{
					while (j < para.Length && para[j] != ' ' && !Lang.IsCjk(para[j]))
					{
						j++;
					}
				}
				while (j < para.Length && (NoBreakBefore.IndexOf(para[j]) >= 0 || NoBreakAfter.IndexOf(para[j - 1]) >= 0))
				{
					j++;
				}
				pieces.Add(new Piece { Text = para.Substring(i, j - i), Space = space });
				space = false;
				i = j;
			}
			return pieces;
		}

		private List<string> Lines(CordyFont f, float maxWidth)
		{
			List<string> lines = new List<string>();
			foreach (string para in mText.Split('\n'))
			{
				if (!mWrap || maxWidth <= 0f || f.Width(para) <= maxWidth)
				{
					lines.Add(para);
					continue;
				}
				string current = "";
				foreach (Piece p in Pieces(para))
				{
					string attempt = current.Length == 0 ? p.Text : current + (p.Space ? " " : "") + p.Text;
					if (current.Length > 0 && f.Width(attempt) > maxWidth)
					{
						lines.Add(current);
						current = p.Text;
					}
					else
					{
						current = attempt;
					}
				}
				lines.Add(current);
			}
			return lines;
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
			if (string.IsNullOrEmpty(mText))
			{
				return;
			}
			CordyFont f = font;
			Rect rect = GetPixelAdjustedRect();
			float scale = mSize / f.Size;
			List<string> lines = Lines(f, rect.width / scale);
			if (!mWrap && mMaxWidth > 0f && lines.Count == 1)
			{
				float w1 = f.Width(lines[0]) * scale;
				if (w1 > mMaxWidth)
				{
					scale *= mMaxWidth / w1;
				}
			}
			float lineH = f.Size * mLineSpacing * scale;
			float blockH = lineH * (lines.Count - 1) + f.Size * scale;
			int row = (int)mAlignment / 3;
			int col = (int)mAlignment % 3;
			float top = row == 0 ? rect.yMax : (row == 1 ? rect.center.y + blockH * 0.5f : rect.yMin + blockH);
			Color32 c = color;
			for (int i = 0; i < lines.Count; i++)
			{
				string line = lines[i];
				float w = f.Width(line) * scale;
				float pen = col == 0 ? rect.xMin : (col == 1 ? rect.center.x - w * 0.5f : rect.xMax - w);
				float baseY = top - i * lineH - f.Descent * scale;
				foreach (char ch in line)
				{
					CordyFont.Glyph g = f.For(ch);
					if (ch != ' ')
					{
						float x0 = pen + g.OffsetX * scale;
						float y1 = baseY - g.OffsetY * scale;
						float x1 = x0 + g.Width * scale;
						float y0 = y1 - g.Height * scale;
						int v = vh.currentVertCount;
						vh.AddVert(new Vector3(x0, y0), c, new Vector2(g.Uv.xMin, g.Uv.yMin));
						vh.AddVert(new Vector3(x0, y1), c, new Vector2(g.Uv.xMin, g.Uv.yMax));
						vh.AddVert(new Vector3(x1, y1), c, new Vector2(g.Uv.xMax, g.Uv.yMax));
						vh.AddVert(new Vector3(x1, y0), c, new Vector2(g.Uv.xMax, g.Uv.yMin));
						vh.AddTriangle(v, v + 1, v + 2);
						vh.AddTriangle(v, v + 2, v + 3);
					}
					pen += g.Advance * scale;
				}
			}
		}
	}
}
