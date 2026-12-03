using System.Collections.Generic;
using UnityEngine;

public class FontAtlas : ReloadableMonoBehaviour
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

	public void ReleaseTexture()
	{
		Object.DestroyImmediate(image);
		image = null;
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
		int length = msg.Length;
		if (length == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < length - 1; i++)
		{
			char c = msg[i];
			if (c != '\n')
			{
				num += GlyphFor(msg[i]).actualWidth;
			}
		}
		for (int j = length - 1; j < length; j++)
		{
			char c2 = msg[j];
			if (c2 != '\n')
			{
				Glyph glyph = GlyphFor(msg[j]);
				num += glyph.pixelOffsetX + glyph.pixelWidth;
			}
		}
		return num;
	}

	public float ComputeFixedWidthOf(string msg, char baseChar)
	{
		float num = 0f;
		float actualWidth = GlyphFor(baseChar).actualWidth;
		int length = msg.Length;
		for (int i = 0; i < length; i++)
		{
			switch (msg[i])
			{
			case ',':
			case '.':
			case ':':
			{
				Glyph glyph = GlyphFor(msg[i]);
				num += ((i != length - 1) ? glyph.actualWidth : (glyph.pixelOffsetX + glyph.pixelWidth));
				break;
			}
			default:
				num += actualWidth;
				break;
			case '\n':
				break;
			}
		}
		return num + actualWidth * 0.375f;
	}
}
