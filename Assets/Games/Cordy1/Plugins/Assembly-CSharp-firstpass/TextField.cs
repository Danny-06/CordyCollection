using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class TextField : FlashElement
{
	public enum Alignment
	{
		Left = 0,
		Right = 1,
		Center = 2
	}

	private const string kFixedWidthString = "0";

	private const char kFixedWidthChar = '0';

	public Alignment alignment = Alignment.Center;

	public string text;

	public float width;

	public int multilineLimit;

	public Color color = Color.white;

	public Color animColor = Color.white;

	public Color tint = Color.white;

	public FontAtlas font;

	public int fontSize;

	public Shader shader;

	public float canvasWidth = 1280f;

	public float canvasHeight = 752f;

	public bool fixedWidth;

	[NonSerialized]
	public Transform Root;

	private float mFontScale = 1f;

	private Material mMaterial;

	private MeshRenderer mRenderer;

	private MeshFilter mFilter;

	private Mesh mMesh;

	private Color mLastColor;

	private int mTextLength;

	private string[] mLines;

	private Vector3[] mVerts;

	private Vector2[] mUvs;

	private int[] mTris;

	public bool IsRendering
	{
		get
		{
			return mRenderer.enabled;
		}
	}

	public bool IsMultiline
	{
		get
		{
			return !IsZero(width);
		}
	}

	public Material Mat
	{
		get
		{
			return mMaterial;
		}
	}

	public override void EnableRendering(bool enable)
	{
		if (mRenderer.enabled != enable)
		{
			mRenderer.enabled = enable;
		}
	}

	private SpriteBatch GetSpriteBatchFromAncestor()
	{
		Transform parent = base.transform;
		while (parent != null)
		{
			SpriteBatch component = parent.GetComponent<SpriteBatch>();
			if (component != null)
			{
				return component;
			}
			parent = parent.parent;
		}
		return null;
	}

	private void Awake()
	{
		if (mFilter == null)
		{
			SpriteBatch spriteBatchFromAncestor = GetSpriteBatchFromAncestor();
			if (spriteBatchFromAncestor == null)
			{
				Initialize(null);
			}
		}
	}

	internal void Update()
	{
		float num = color.r * animColor.r * tint.r;
		float num2 = color.g * animColor.g * tint.g;
		float num3 = color.b * animColor.b * tint.b;
		float num4 = color.a * animColor.a * tint.a;
		if (mLastColor.r != num || mLastColor.g != num2 || mLastColor.b != num3 || mLastColor.a != num4)
		{
			mLastColor.r = num;
			mLastColor.g = num2;
			mLastColor.b = num3;
			mLastColor.a = num4;
			mMaterial.SetColor("_Color", mLastColor);
		}
	}

	internal void Initialize(SpriteBatch spriteBatch)
	{
		mTextLength = 0;
		Root = base.transform;
		font = PortLang.FontFor(font);   // port: the language's font
		mFontScale = (float)fontSize / (float)font.fontSize;
		mFilter = GetComponent<MeshFilter>();
		if (mFilter == null)
		{
			mFilter = base.gameObject.AddComponent<MeshFilter>();
		}
		mRenderer = GetComponent<MeshRenderer>();
		if (mRenderer == null)
		{
			mRenderer = base.gameObject.AddComponent<MeshRenderer>();
		}
		mMaterial = new Material(shader);
		mMaterial.mainTexture = font.image;
		mMaterial.SetColor("_Color", color * animColor * tint);
		mMaterial.SetFloat("_CanvasWidth", canvasWidth);
		mMaterial.SetFloat("_CanvasHeight", canvasHeight);
		if (spriteBatch != null)
		{
			base.gameObject.layer = spriteBatch.gameObject.layer;
		}
		mRenderer.sharedMaterial = mMaterial;
		mMesh = new Mesh();
		mMesh.name = "TextMesh";
		mFilter.sharedMesh = mMesh;
		string atext = text;
		text = null;
		DrawText(atext);
	}

	public void SetCanvasSize(int w, int h)
	{
		canvasWidth = w;
		canvasHeight = h;
		mRenderer.sharedMaterial.SetFloat("_CanvasWidth", w);
		mRenderer.sharedMaterial.SetFloat("_CanvasHeight", h);
	}

	public float ComputeStartingPositionX(string line, out float lineWidth)
	{
		float result = 0f;
		lineWidth = 0f;
		if (alignment != Alignment.Left)
		{
			float num = mFontScale * ComputeWidthOf(line);
			result = ((alignment != Alignment.Center) ? (width - num) : (0.5f * (width - num)));
			lineWidth = num;
		}
		return result;
	}

	public float ComputeWidthOf(string text)
	{
		if (!fixedWidth)
		{
			return font.ComputeWidthOf(text);
		}
		return font.ComputeFixedWidthOf(text, '0');
	}

	public void DrawText(string atext)
	{
		if (atext == null)
		{
			atext = string.Empty;
		}
		string english = atext;   // port: translations
		atext = PortLang.Translate(atext);
		atext.TrimEnd(' ', '\n', '\t');
		atext.Replace("\r", string.Empty);
		if (atext.Length == 0)
		{
			atext = " ";
		}
		if (this.text == atext)
		{
			return;
		}
		this.text = atext;
		// port: a one-line translation much wider than its English is drawn smaller (PortLang.FitScale)
		mFontScale = (float)fontSize / (float)font.fontSize * (IsMultiline ? 1f : PortLang.FitScale(english, atext, this));
		if (IsMultiline)
		{
			mLines = ComputeLines();
		}
		else
		{
			mLines = new string[1] { atext };
		}
		int num = 0;
		for (int i = 0; i < mLines.Length; i++)
		{
			num += mLines[i].Length;
		}
		bool flag = mVerts == null || mTextLength != num;
		if (flag)
		{
			mMesh.Clear();
			mVerts = new Vector3[4 * num];
			mUvs = new Vector2[4 * num];
			mTris = new int[6 * num];
			mTextLength = num;
		}
		int num2 = 0;
		int num3 = 0;
		float actualWidth = font.GlyphFor('0').actualWidth;
		for (int j = 0; j < mLines.Length; j++)
		{
			string text = mLines[j];
			float lineWidth = 0f;
			float num4 = ComputeStartingPositionX(text, out lineWidth) / mFontScale;
			int num5 = font.fontSize;
			float num6 = font.Descent - (float)(j * num5);
			for (int k = 0; k < text.Length; k++)
			{
				mTris[num3++] = num2 + 2;
				mTris[num3++] = num2 + 1;
				mTris[num3++] = num2;
				mTris[num3++] = num2 + 3;
				mTris[num3++] = num2 + 1;
				mTris[num3++] = num2 + 2;
				char c = text[k];
				Glyph glyph = font.GlyphFor(c);
				bool flag2 = fixedWidth && c != ',' && c != ':' && c != '.';
				float actualWidth2 = glyph.actualWidth;
				float num7 = ((!flag2) ? 0f : ((actualWidth - glyph.actualWidth) * 0.5f));
				float num8 = num4 + num7;
				mVerts[num2] = new Vector3(mFontScale * num8, mFontScale * (num6 - (float)num5 * PortLang.CellDrop(glyph)));   // port: deep cells
				mUvs[num2] = new Vector2(glyph.u0 + 0.0001f, 1f - glyph.v1);
				num2++;
				mVerts[num2] = new Vector3(mFontScale * num8, mFontScale * (num6 + (float)num5 * PortLang.CellHeight(glyph, font)));   // port: tall cells
				mUvs[num2] = new Vector2(glyph.u0 + 0.0001f, 1f - glyph.v0);
				num2++;
				mVerts[num2] = new Vector3(mFontScale * (num8 + actualWidth2), mFontScale * (num6 - (float)num5 * PortLang.CellDrop(glyph)));   // port: deep cells
				mUvs[num2] = new Vector2(glyph.u1 - 0.0001f, 1f - glyph.v1);
				num2++;
				mVerts[num2] = new Vector3(mFontScale * (num8 + actualWidth2), mFontScale * (num6 + (float)num5 * PortLang.CellHeight(glyph, font)));   // port: tall cells
				mUvs[num2] = new Vector2(glyph.u1 - 0.0001f, 1f - glyph.v0);
				num2++;
				num4 += ((!flag2) ? glyph.actualWidth : actualWidth);
			}
		}
		if (flag)
		{
			mMesh.triangles = null;
		}
		mMesh.vertices = mVerts;
		mMesh.uv = mUvs;
		if (flag)
		{
			mMesh.triangles = mTris;
		}
		mMesh.bounds = new Bounds(Vector3.zero, new Vector3(4.2535293E+37f, 4.2535293E+37f, 4.2535293E+37f));
	}

	public string[] ComputeLines()
	{
		if (this.text.Length == 0)
		{
			return new string[0];
		}
		string[] array = this.text.Split(PortLang.WordBreak);   // port: language-dependent break
		float num = mFontScale * ComputeWidthOf(PortLang.WordBreakText);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = mFontScale * ComputeWidthOf(array[i]);
		}
		List<string> list = new List<string>(array.Length);
		int j = 0;
		while (j < array.Length)
		{
			float num2 = 0f;
			StringBuilder stringBuilder = new StringBuilder();
			int num3 = -1;
			for (; j < array.Length; j++)
			{
				if ((num3 = array[j].IndexOf('\n')) != -1)
				{
					break;
				}
				if (!((!(num2 > 0f)) ? (num2 + array2[j] < width) : (num2 + num + array2[j] < width)))
				{
					break;
				}
				if (num2 > 0f)
				{
					stringBuilder.Append(PortLang.WordBreak);
					num2 += num;
				}
				stringBuilder.Append(array[j]);
				num2 += array2[j];
			}
			if (num3 == -1)
			{
				goto IL_02ec;
			}
			string text = array[j].Substring(0, num3);
			string text2 = array[j].Substring(num3 + 1);
			float num4 = mFontScale * ComputeWidthOf(text);
			int num5;
			if ((!(num2 > 0f)) ? (num2 + num4 < width) : (num2 + num + num4 < width))
			{
				if (num2 > 0f)
				{
					stringBuilder.Append(PortLang.WordBreak);
				}
				stringBuilder.Append(text);
				list.Add(stringBuilder.ToString());
				array[j] = text2;
				array2[j] = mFontScale * ComputeWidthOf(array[j]);
			}
			else
			{
				list.Add(stringBuilder.ToString());
				if (multilineLimit > 0 && list.Count == multilineLimit)
				{
					break;
				}
				if (!(num4 <= width))
				{
					num4 = 0f;
					num5 = 0;
					while (num5 < text.Length)
					{
						float actualWidth = font.GlyphFor(array[j][num5]).actualWidth;
						if (num4 + actualWidth < width)
						{
							num4 += actualWidth;
							num5++;
							continue;
						}
						goto IL_0294;
					}
					goto IL_02ec;
				}
				list.Add(text);
				array[j] = array[j].Substring(num3 + 1);
				array2[j] = mFontScale * ComputeWidthOf(array[j]);
			}
			goto IL_03b0;
			IL_03b0:
			if (multilineLimit > 0 && list.Count == multilineLimit)
			{
				break;
			}
			continue;
			IL_0294:
			list.Add(text.Substring(0, num5));
			array[j] = text.Substring(num5) + "\n" + text2;
			array2[j] = mFontScale * ComputeWidthOf(array[j]);
			goto IL_03b0;
			IL_02ec:
			if (IsZero(num2))
			{
				if (j >= array.Length)
				{
					break;
				}
				float num6 = 0f;
				for (int k = 0; k < array[j].Length; k++)
				{
					float actualWidth2 = font.GlyphFor(array[j][k]).actualWidth;
					if (num6 + actualWidth2 < width)
					{
						num6 += actualWidth2;
						continue;
					}
					list.Add(array[j].Substring(0, k));
					array[j] = array[j].Substring(k);
					array2[j] = mFontScale * ComputeWidthOf(array[j]);
				}
			}
			else
			{
				list.Add(stringBuilder.ToString());
			}
			goto IL_03b0;
		}
		return list.ToArray();
	}

	private bool IsZero(float u)
	{
		return u < 1E-30f;
	}
}
