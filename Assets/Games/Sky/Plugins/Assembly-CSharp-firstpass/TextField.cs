using System;
using System.Collections;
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

	public string currentText;

	public float width;

	public int multilineLimit;

	public int renderQueue = 1;

	public bool dontLocalize;

	public Color color = Color.white;

	public Color animColor = Color.white;

	public Color modColor = Color.white;

	public Color tint = Color.white;

	public Color outlineColor = Color.black;

	public int fontSize;

	public Shader shader;

	public bool shaderIsWorldSpace;

	public float canvasWidth = 1280f;

	public float canvasHeight = 752f;

	public bool fixedWidth;

	public float yVisibilityOffset;

	public int maxLines;

	public float maxWidth;

	public bool forceSingleLine;

	[NonSerialized]
	public Transform Root;

	private RescaleScreenFX mScalerParent;

	private float mFontScale = 1f;

	private Material mMaterial;

	private MeshRenderer mRenderer;

	private MeshFilter mFilter;

	private Mesh mMesh;

	private Color mLastColor;

	private Color mLastOutlineColor;

	private int mTextLength;

	private string[] mLines;

	private FontAtlas mFont;

	private int mSizeAdjust;

	private bool mEnable = true;

	private int mHideCount;

	private int mShouldHideCouter;

	private Vector3[] mVerts;

	private Vector2[] mUvs;

	private int[] mTris;

	public bool visible
	{
		get
		{
			return mRenderer == null || mRenderer.enabled;
		}
	}

	public bool IsRendering
	{
		get
		{
			return mEnable;
		}
	}

	public bool IsHidden
	{
		get
		{
			return mHideCount > 0;
		}
	}

	public bool IsMultiline
	{
		get
		{
			return !IsZero(width);
		}
	}

	public void SetMaxLines(int lines)
	{
		maxLines = lines;
		DrawLocalizedText(currentText, true);
	}

	public void SetMultiLineWidth(float newWidth)
	{
		width = newWidth;
		DrawLocalizedText(currentText, true);
	}

	public void SetMaxWidth(float max)
	{
		maxWidth = max;
		DrawLocalizedText(currentText, true);
	}

	private bool DecrementFontSize(int decl)
	{
		mFontScale = (float)(fontSize + mSizeAdjust - decl) / (float)mFont.fontSize;
		if (fontSize + mSizeAdjust < 11)
		{
			return true;
		}
		return false;
	}

	public FontAtlas GetFont()
	{
		return mFont;
	}

	public override void EnableRendering(bool enable)
	{
		mEnable = enable;
		enable &= mHideCount <= 0;
		if (mRenderer.enabled != enable)
		{
			mRenderer.enabled = enable;
		}
	}

	public void TempEnableRendering(bool enable)
	{
		Hide(!enable);
	}

	public void Hide(bool hide)
	{
		mHideCount = ((!hide) ? (mHideCount - 1) : (mHideCount + 1));
		bool flag = mEnable && mHideCount <= 0;
		if (mRenderer.enabled != flag)
		{
			mRenderer.enabled = flag;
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
		if (mRenderer == null)
		{
			mRenderer = GetComponent<MeshRenderer>();
			if (mRenderer == null)
			{
				mRenderer = base.gameObject.AddComponent<MeshRenderer>();
			}
		}
	}

	private IEnumerator Start()
	{
		while (!Text.Inst.isReady || !FontChooser.isReady)
		{
			yield return null;
		}
		if (mFilter == null)
		{
			SpriteBatch batch = GetSpriteBatchFromAncestor();
			if (batch == null)
			{
				Initialize(null);
			}
		}
	}

	private void OnDestroy()
	{
		MeshHelper.DelayDestroy(mMesh);
		MeshHelper.DelayDestroy(mMaterial);
	}

	public void ResetShouldHideCounter()
	{
		mShouldHideCouter = 0;
	}

	public void ForceTextOutlineColor()
	{
		float a = modColor.a * color.a * animColor.a * tint.a;
		float r = modColor.r * color.r * animColor.r * tint.r;
		float g = modColor.g * color.g * animColor.g * tint.g;
		float b = modColor.b * color.b * animColor.b * tint.b;
		mLastColor.r = r;
		mLastColor.g = g;
		mLastColor.b = b;
		mLastColor.a = a;
		if (mMaterial != null)
		{
			mMaterial.SetColor("_Color", mLastColor);
		}
		float r2 = outlineColor.r;
		float g2 = outlineColor.g;
		float b2 = outlineColor.b;
		mLastOutlineColor.r = r2;
		mLastOutlineColor.g = g2;
		mLastOutlineColor.b = b2;
		mLastOutlineColor.a = a;
		if (mMaterial != null)
		{
			mMaterial.SetColor("_OutlineColor", mLastOutlineColor);
		}
	}

	private void Update()
	{
		if (!mEnable)
		{
			return;
		}
		float num = modColor.a * color.a * animColor.a * tint.a;
		if (Root != null)
		{
			Vector3 position = Root.position;
			float y = position.y;
			bool flag = num > 0.02f;
			if (flag && mScalerParent != null && mScalerParent.Root != null)
			{
				position = mScalerParent.Root.InverseTransformPoint(position);
				y = mScalerParent.Root.parent.TransformPoint(position).y * MathUtil.Min(1f, mScalerParent.Root.localScale.y);
				flag = y > 0f - canvasHeight - yVisibilityOffset && y < (float)fontSize + yVisibilityOffset;
			}
			if (flag)
			{
				for (int i = 0; i < mShouldHideCouter; i++)
				{
					Hide(false);
				}
				mShouldHideCouter = 0;
			}
			else if (!IsHidden)
			{
				Hide(true);
				mShouldHideCouter++;
			}
			if (!flag)
			{
				return;
			}
		}
		float num2 = modColor.r * color.r * animColor.r * tint.r;
		float num3 = modColor.g * color.g * animColor.g * tint.g;
		float num4 = modColor.b * color.b * animColor.b * tint.b;
		if (mLastColor.r != num2 || mLastColor.g != num3 || mLastColor.b != num4 || mLastColor.a != num)
		{
			mLastColor.r = num2;
			mLastColor.g = num3;
			mLastColor.b = num4;
			mLastColor.a = num;
			if (mMaterial != null)
			{
				mMaterial.SetColor("_Color", mLastColor);
			}
		}
		float r = outlineColor.r;
		float g = outlineColor.g;
		float b = outlineColor.b;
		if (mLastOutlineColor.r != r || mLastOutlineColor.g != g || mLastOutlineColor.b != b)
		{
			mLastOutlineColor.r = r;
			mLastOutlineColor.g = g;
			mLastOutlineColor.b = b;
			mLastOutlineColor.a = num;
			if (mMaterial != null)
			{
				mMaterial.SetColor("_OutlineColor", mLastOutlineColor);
			}
		}
	}

	internal void Initialize(SpriteBatch spriteBatch)
	{
		currentText = string.Empty;
		FontChooser.FontSet currentFont = FontChooser.Inst.GetCurrentFont();
		mFont = currentFont.font;
		mSizeAdjust = currentFont.sizeAdjust;
		mTextLength = 0;
		Root = base.transform;
		mFontScale = (float)(fontSize + mSizeAdjust) / (float)mFont.fontSize;
		mScalerParent = SceneHelper.SearchUpwardsFor<RescaleScreenFX>(Root);
		mFilter = GetComponent<MeshFilter>();
		if (mFilter == null)
		{
			mFilter = base.gameObject.AddComponent<MeshFilter>();
		}
		if (mRenderer == null)
		{
			mRenderer = GetComponent<MeshRenderer>();
			if (mRenderer == null)
			{
				mRenderer = base.gameObject.AddComponent<MeshRenderer>();
			}
		}
		if (shader != null)
		{
			shader = GameScope.FindShader(shader.name);
		}
		mMaterial = new Material(shader);
		mMaterial.mainTexture = mFont.image;
		mMaterial.SetColor("_Color", color * animColor * tint);
		if (spriteBatch != null)
		{
			mMaterial.renderQueue += spriteBatch.renderQueue + renderQueue + 1;
		}
		else
		{
			mMaterial.renderQueue += renderQueue + 1;
		}
		if (spriteBatch != null)
		{
			base.gameObject.layer = spriteBatch.gameObject.layer;
			SetCanvasSize((int)spriteBatch.canvasWidth, (int)spriteBatch.canvasHeight);
		}
		else
		{
			SetCanvasSize((int)canvasWidth, (int)canvasHeight);
		}
		mRenderer.sharedMaterial = mMaterial;
		mMesh = new Mesh();
		mMesh.name = "TextMesh";
		mFilter.sharedMesh = mMesh;
		if (dontLocalize)
		{
			DrawLocalizedText(text);
		}
		else
		{
			DrawNonLocalizedText(text);
		}
	}

	public void SetCanvasSize(int w, int h)
	{
		canvasWidth = w;
		canvasHeight = h;
		mMaterial.SetVector("_CanvasSize", new Vector4(w, h, 1f, 0f));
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
			return mFont.ComputeWidthOf(text);
		}
		return mFont.ComputeFixedWidthOf(text, '0');
	}

	public void DrawNonLocalizedText(string atext)
	{
		string atext2;
		if (atext.StartsWith("NOLOC:"))
		{
			atext2 = atext.Substring("NOLOC:".Length);
		}
		else if (atext == string.Empty)
		{
			atext2 = string.Empty;
		}
		else
		{
			string key = atext.Replace(" ", "_").Replace("\n", "_");
			atext2 = Text.Inst[key];
		}
		DrawLocalizedText(atext2);
	}

	public void DrawLocalizedText(string atext, bool force = false)
	{
		char[] array = new char[7] { '!', '、', '。', 'を', '，', '！', '？' };
		if (atext == null)
		{
			atext = string.Empty;
		}
		if (currentText == atext && !force)
		{
			return;
		}
		currentText = atext;
		string text = atext.TrimEnd(' ', '\n', '\t');
		if (text.IndexOf('\r') != -1)
		{
			text = text.Replace("\r", string.Empty);
		}
		if (text.IndexOf('\u3000') != -1)
		{
			text = text.Replace('\u3000', ' ');
		}
		if (text.IndexOf('￥') != -1)
		{
			text = text.Replace('￥', '¥');
		}
		if (text.Length == 0)
		{
			text = " ";
		}
		for (int i = 0; i < array.Length; i++)
		{
			char c = array[i];
			if (text.IndexOf(c) != -1)
			{
				text = text.Replace(c.ToString(), c + " ");
			}
		}
		DecrementFontSize(0);
		int num = 1;
		if (IsMultiline && !forceSingleLine)
		{
			mLines = ComputeLines(text);
			if (maxLines > 0)
			{
				bool flag = false;
				while (mLines.Length > maxLines && !flag)
				{
					flag = DecrementFontSize(num);
					mLines = ComputeLines(text);
					num++;
				}
			}
		}
		else
		{
			// Port: a single line with no explicit limit is never drawn wider than the canvas it is on
			// (long translated titles used to run off both sides).
			float fitWidth = maxWidth;
			if (fitWidth <= 0f && !shaderIsWorldSpace)
			{
				float scaleX = Mathf.Abs(base.transform.lossyScale.x);
				if (scaleX > 0.0001f)
				{
					fitWidth = canvasWidth * 0.96f / scaleX;
				}
			}
			if (fitWidth > 0f)
			{
				bool flag2 = false;
				while (mFontScale * ComputeWidthOf(text) > fitWidth && !flag2)
				{
					flag2 = DecrementFontSize(num);
					num++;
					if (num > 50)
					{
						break;
					}
				}
			}
			mLines = new string[1] { text };
		}
		num--;
		for (int j = 0; j < mLines.Length; j++)
		{
			for (int k = 0; k < array.Length; k++)
			{
				mLines[j] = mLines[j].Replace(array[k] + " ", array[k].ToString());
			}
		}
		int num2 = 0;
		for (int l = 0; l < mLines.Length; l++)
		{
			num2 += mLines[l].Length;
		}
		bool flag3 = mVerts == null || mTextLength != num2;
		if (flag3)
		{
			mMesh.Clear();
			mVerts = new Vector3[4 * num2];
			mUvs = new Vector2[4 * num2];
			mTris = new int[6 * num2];
			mTextLength = num2;
		}
		int num3 = 0;
		int num4 = 0;
		float actualWidth = mFont.GlyphFor('0').actualWidth;
		float num5 = 0f;
		float num6 = 99999f;
		for (int m = 0; m < mLines.Length; m++)
		{
			string text2 = mLines[m];
			float lineWidth = 0f;
			float num7 = ComputeStartingPositionX(text2, out lineWidth) / mFontScale;
			num6 = MathUtil.Min(num6, num7);
			int num8 = mFont.fontSize;
			float num9 = -m * num8 - num;
			num9 -= mFont.Descent;
			for (int n = 0; n < text2.Length; n++)
			{
				mTris[num4++] = num3 + 2;
				mTris[num4++] = num3 + 1;
				mTris[num4++] = num3;
				mTris[num4++] = num3 + 3;
				mTris[num4++] = num3 + 1;
				mTris[num4++] = num3 + 2;
				char c2 = text2[n];
				Glyph glyph = mFont.GlyphFor(c2);
				bool flag4 = fixedWidth && c2 != ',' && c2 != ':' && c2 != '.';
				float pixelWidth = glyph.pixelWidth;
				float num10;
				float num11;
				if (flag4)
				{
					num10 = actualWidth;
					num11 = num7 + (actualWidth - glyph.actualWidth) * 0.5f;
				}
				else
				{
					num10 = glyph.actualWidth;
					num11 = num7;
				}
				num11 += glyph.pixelOffsetX;
				float num12 = num9 - glyph.pixelOffsetY;
				float num13 = num9 - (glyph.pixelOffsetY + glyph.pixelHeight);
				mVerts[num3] = new Vector3(mFontScale * num11, mFontScale * num13);
				mUvs[num3] = new Vector2(glyph.u0 + 0.0001f, 1f - glyph.v1);
				num3++;
				mVerts[num3] = new Vector3(mFontScale * num11, mFontScale * num12);
				mUvs[num3] = new Vector2(glyph.u0 + 0.0001f, 1f - glyph.v0);
				num3++;
				mVerts[num3] = new Vector3(mFontScale * (num11 + pixelWidth), mFontScale * num13);
				mUvs[num3] = new Vector2(glyph.u1 - 0.0001f, 1f - glyph.v1);
				num3++;
				mVerts[num3] = new Vector3(mFontScale * (num11 + pixelWidth), mFontScale * num12);
				mUvs[num3] = new Vector2(glyph.u1 - 0.0001f, 1f - glyph.v0);
				num3++;
				num7 += num10;
			}
			num5 = MathUtil.Max(num5, num7);
		}
		if (flag3)
		{
			mMesh.triangles = null;
		}
		mMesh.vertices = mVerts;
		mMesh.uv = mUvs;
		if (flag3)
		{
			mMesh.triangles = mTris;
		}
		if (shaderIsWorldSpace)
		{
			Vector3 vector = new Vector3(mFontScale * num6, (0f - mFontScale) * (float)mFont.fontSize * (float)mLines.Length, -0.05f);
			Vector3 vector2 = new Vector3(mFontScale * num5, 0f, 0.05f);
			mMesh.bounds = new Bounds((vector + vector2) * 0.5f, vector2 - vector);
		}
		else
		{
			mMesh.bounds = new Bounds(Vector3.zero, new Vector3(4.2535293E+37f, 4.2535293E+37f, 4.2535293E+37f));
		}
	}

	public string[] ComputeLines(string btext)
	{
		if (btext.Length == 0)
		{
			return new string[0];
		}
		string[] array = btext.Split(' ');
		float num = mFontScale * ComputeWidthOf(" ");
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
			int num4 = j;
			for (; j < array.Length; j++)
			{
				if ((num3 = array[j].IndexOf('\n')) != -1)
				{
					break;
				}
				if (num4 != j && !(width <= 0f) && !((!(num2 > 0f)) ? (num2 + array2[j] < width) : (num2 + num + array2[j] < width)))
				{
					break;
				}
				if (num2 > 0f)
				{
					stringBuilder.Append(' ');
					num2 += num;
				}
				stringBuilder.Append(array[j]);
				num2 += array2[j];
			}
			if (num3 == -1)
			{
				goto IL_02ff;
			}
			string text = array[j].Substring(0, num3);
			string text2 = array[j].Substring(num3 + 1);
			float num5 = mFontScale * ComputeWidthOf(text);
			int num6;
			if ((!(num2 > 0f)) ? (num2 + num5 < width) : (num2 + num + num5 < width))
			{
				if (num2 > 0f)
				{
					stringBuilder.Append(' ');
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
				if (!(num5 <= width))
				{
					num5 = 0f;
					num6 = 0;
					while (num6 < text.Length)
					{
						float actualWidth = mFont.GlyphFor(array[j][num6]).actualWidth;
						if (num5 + actualWidth < width)
						{
							num5 += actualWidth;
							num6++;
							continue;
						}
						goto IL_02a7;
					}
					goto IL_02ff;
				}
				list.Add(text);
				array[j] = array[j].Substring(num3 + 1);
				array2[j] = mFontScale * ComputeWidthOf(array[j]);
			}
			goto IL_030d;
			IL_030d:
			if (multilineLimit > 0 && list.Count == multilineLimit)
			{
				break;
			}
			continue;
			IL_02a7:
			list.Add(text.Substring(0, num6));
			array[j] = text.Substring(num6) + "\n" + text2;
			array2[j] = mFontScale * ComputeWidthOf(array[j]);
			goto IL_030d;
			IL_02ff:
			list.Add(stringBuilder.ToString());
			goto IL_030d;
		}
		return list.ToArray();
	}

	private bool IsZero(float u)
	{
		return u < 1E-30f;
	}
}
