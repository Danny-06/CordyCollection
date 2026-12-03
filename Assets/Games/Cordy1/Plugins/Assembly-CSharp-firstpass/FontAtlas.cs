using System.Collections.Generic;
using UnityEngine;

public class FontAtlas : MonoBehaviour
{
	private const int kAsciiStart = 32;

	private const int kAsciiEnd = 127;

	public int fontSize;

	public float ascent;

	public Glyph[] glyphs;

	public Texture2D image;

	private Dictionary<char, Glyph> mDict;

	public float Descent
	{
		get
		{
			return (float)fontSize - ascent;
		}
	}

	public void SortGlyphs()
	{
		Glyph[] array = new Glyph[95];
		for (int i = 0; i < glyphs.Length; i++)
		{
			array[glyphs[i].letter[0] - 32] = glyphs[i];
		}
		glyphs = array;
	}

	public Glyph GlyphFor(char c)
	{
		if (mDict == null)
		{
			mDict = new Dictionary<char, Glyph>();
			for (int i = 0; i < glyphs.Length; i++)
			{
				mDict.Add(glyphs[i].letter[0], glyphs[i]);
			}
		}
		Glyph value;
		if (!mDict.TryGetValue(c, out value))
		{
			return mDict[' '];
		}
		return value;
	}

	public float ComputeWidthOf(string msg)
	{
		float num = 0f;
		for (int i = 0; i < msg.Length; i++)
		{
			char c = msg[i];
			if (c != '\n')
			{
				num += GlyphFor(msg[i]).actualWidth;
			}
		}
		return num;
	}

	public float ComputeFixedWidthOf(string msg, char baseChar)
	{
		float num = 0f;
		float actualWidth = GlyphFor(baseChar).actualWidth;
		for (int i = 0; i < msg.Length; i++)
		{
			switch (msg[i])
			{
			case ',':
			case '.':
			case ':':
				num += GlyphFor(msg[i]).actualWidth;
				break;
			default:
				num += actualWidth;
				break;
			case '\n':
				break;
			}
		}
		return num;
	}
}
