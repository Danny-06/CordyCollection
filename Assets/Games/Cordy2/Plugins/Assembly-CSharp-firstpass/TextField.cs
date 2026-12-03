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

	private class IconRenderInfo
	{
		public Material material;

		public Mesh mesh;

		public Vector3 offset;

		public Vector3 scale;

		public Quaternion rotation;

		public bool lockColor;

		public ControlUI.ButtonName controlUIButton;
	}

	private class IconCalcInfo
	{
		public IconChart.IconInfo iconInfo;

		public int charIndex;

		public IconCalcInfo next;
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

	public bool forceAsciiFont;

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

	public bool specialIconAccomodations = true;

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

	private List<IconRenderInfo> iconRenderInfos;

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
		if ((bool)mRenderer && mRenderer.enabled != flag)
		{
			mRenderer.enabled = flag;
		}
	}

	public void ShowTapIndicatorIfAny()
	{
		if (iconRenderInfos == null)
		{
			return;
		}
		int count = iconRenderInfos.Count;
		for (int i = 0; i < count; i++)
		{
			IconRenderInfo iconRenderInfo = iconRenderInfos[i];
			if (iconRenderInfo.controlUIButton != ControlUI.ButtonName.NullButton)
			{
				IndicatorUI.Inst.ShowButtonTap(iconRenderInfo.controlUIButton, 2f);
			}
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

	private void Start()
	{
		StartCoroutine(DoStart());
	}

	private IEnumerator DoStart()
	{
		while (!Text.Inst.isReady)
		{
			yield return null;
		}
		if (!mFont)
		{
			Initialize(null);
		}
		else if (mFilter == null)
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
		ClearIconRenderInfos();
	}

	public void ResetShouldHideCounter()
	{
		mShouldHideCouter = 0;
	}

	public void ForceTextOutlineColor()
	{
		float a = modColor.a * color.a * animColor.a * tint.a;
		SetTextOutlineColor(a, true);
	}

	public void SetTextOutlineColor(float a, bool force)
	{
		float num = modColor.r * color.r * animColor.r * tint.r;
		float num2 = modColor.g * color.g * animColor.g * tint.g;
		float num3 = modColor.b * color.b * animColor.b * tint.b;
		if (force || mLastColor.r != num || mLastColor.g != num2 || mLastColor.b != num3 || mLastColor.a != a)
		{
			mLastColor.r = num;
			mLastColor.g = num2;
			mLastColor.b = num3;
			mLastColor.a = a;
			if (mMaterial != null)
			{
				mMaterial.SetColor("_Color", mLastColor);
			}
		}
		float r = outlineColor.r;
		float g = outlineColor.g;
		float b = outlineColor.b;
		if (force || mLastOutlineColor.r != r || mLastOutlineColor.g != g || mLastOutlineColor.b != b)
		{
			mLastOutlineColor.r = r;
			mLastOutlineColor.g = g;
			mLastOutlineColor.b = b;
			mLastOutlineColor.a = a;
			if (mMaterial != null)
			{
				mMaterial.SetColor("_OutlineColor", mLastOutlineColor);
			}
		}
	}

	private void LateUpdate()
	{
		if (!mEnable)
		{
			return;
		}
		float num = modColor.a * this.color.a * animColor.a * tint.a;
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
		SetTextOutlineColor(num, false);
		if (iconRenderInfos == null)
		{
			return;
		}
		Color color = new Color(1f, 1f, 1f, this.color.a * animColor.a * tint.a);
		int count = iconRenderInfos.Count;
		for (int j = 0; j < count; j++)
		{
			IconRenderInfo iconRenderInfo = iconRenderInfos[j];
			if (iconRenderInfo.mesh == null)
			{
				iconRenderInfo.mesh = Globals.Inst.xyHalfPlaneMesh;
			}
			if (!iconRenderInfo.lockColor)
			{
				iconRenderInfo.material.color = color;
			}
			Vector3 pos = Root.TransformPoint(iconRenderInfo.offset);
			Quaternion q = Root.rotation * iconRenderInfo.rotation;
			Vector3 s = Vector3.Scale(Root.lossyScale, iconRenderInfo.scale);
			Matrix4x4 matrix = Matrix4x4.TRS(pos, q, s);
			Graphics.DrawMesh(iconRenderInfo.mesh, matrix, iconRenderInfo.material, base.gameObject.layer);
		}
	}

	internal void Initialize(SpriteBatch spriteBatch)
	{
		currentText = string.Empty;
		Root = base.transform;
		mTextLength = 0;
		mScalerParent = SceneHelper.SearchUpwardsFor<RescaleScreenFX>(Root);
		mFilter = SceneHelper.GetOrAddComponent<MeshFilter>(base.gameObject);
		mRenderer = SceneHelper.GetOrAddComponent<MeshRenderer>(base.gameObject);
		if (FontChooser.InstExists)
		{
			FontChooser.FontSet fontSet = ((!forceAsciiFont) ? FontChooser.Inst.GetCurrentFont() : FontChooser.Inst.GetAsciiFont());
			mFont = fontSet.font;
			mSizeAdjust = fontSet.sizeAdjust;
			mFontScale = (float)(fontSize + mSizeAdjust) / (float)mFont.fontSize;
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
		else if (atext.Length == 0)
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
		if (text.IndexOf("__") != -1)
		{
			text = text.Replace("__", "\u00a0\u00a0");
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
		if (mFont == null)
		{
			Initialize(null);
		}
		ClearIconRenderInfos();
		IconCalcInfo iconCalcInfo = null;
		IconCalcInfo iconCalcInfo2 = null;
		while (text.IndexOf("[[") != -1)
		{
			int num = text.IndexOf("[[");
			int num2 = text.IndexOf("]]", num + 2);
			if (num2 != -1)
			{
				string text2 = text.Substring(num + 2, num2 - (num + 2));
				IconChart.IconInfo iconInfo = IconChart.Inst.Lookup(text2);
				text = text.Substring(0, num) + new string(' ', MathUtil.Max(1, (iconInfo != null) ? iconInfo.spaceWidth : 0)) + text.Substring(num2 + 2);
				if (iconInfo != null)
				{
					IconCalcInfo iconCalcInfo3 = new IconCalcInfo();
					iconCalcInfo3.iconInfo = iconInfo;
					iconCalcInfo3.charIndex = num;
					IconCalcInfo iconCalcInfo4 = iconCalcInfo3;
					if (iconCalcInfo2 != null)
					{
						iconCalcInfo2.next = iconCalcInfo4;
					}
					iconCalcInfo2 = iconCalcInfo4;
					if (iconCalcInfo == null)
					{
						iconCalcInfo = iconCalcInfo4;
					}
				}
			}
			else
			{
				text = text.Substring(0, num) + "  ";
			}
		}
		DecrementFontSize(0);
		int num3 = 1;
		if (IsMultiline && !forceSingleLine)
		{
			mLines = ComputeLines(text);
			if (maxLines > 0)
			{
				bool flag = false;
				while (mLines.Length > maxLines && !flag)
				{
					flag = DecrementFontSize(num3);
					mLines = ComputeLines(text);
					num3++;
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
					flag2 = DecrementFontSize(num3);
					num3++;
					if (num3 > 50)
					{
						break;
					}
				}
			}
			mLines = new string[1] { text };
		}
		num3--;
		for (int j = 0; j < mLines.Length; j++)
		{
			for (int k = 0; k < array.Length; k++)
			{
				mLines[j] = mLines[j].Replace(array[k] + " ", array[k].ToString());
			}
		}
		int num4 = 0;
		for (int l = 0; l < mLines.Length; l++)
		{
			num4 += mLines[l].Replace(" ", string.Empty).Length;
		}
		bool flag3 = mVerts == null || mTextLength != num4;
		if (flag3)
		{
			mMesh.Clear();
			mVerts = new Vector3[4 * num4];
			mUvs = new Vector2[4 * num4];
			mTris = new int[6 * num4];
			mTextLength = num4;
		}
		int num5 = 0;
		int num6 = 0;
		float actualWidth = mFont.GlyphFor('0').actualWidth;
		float num7 = 0f;
		float num8 = 99999f;
		int num9 = 0;
		float num10 = 0f;
		float num11 = 0f;
		float num12 = 0f;
		float num13 = 0f;
		int num14 = 0;
		for (int m = 0; m < mLines.Length; m++)
		{
			string text3 = mLines[m];
			float lineWidth = 0f;
			float num15 = ComputeStartingPositionX(text3, out lineWidth) / mFontScale;
			num8 = MathUtil.Min(num8, num15);
			int num16 = mFont.fontSize;
			float num17 = -m * num16 - num3;
			num17 -= mFont.Descent + num10;
			num11 = num10;
			num13 = num12;
			num14 = num5;
			for (int n = 0; n < text3.Length; n++)
			{
				char c2 = text3[n];
				Glyph glyph = mFont.GlyphFor(c2);
				bool flag4 = fixedWidth && c2 != ',' && c2 != ':' && c2 != '.';
				float pixelWidth = glyph.pixelWidth;
				float num18;
				float num19;
				if (flag4)
				{
					num18 = actualWidth;
					num19 = num15 + (actualWidth - glyph.actualWidth) * 0.5f;
				}
				else
				{
					num18 = glyph.actualWidth;
					num19 = num15;
				}
				num19 += glyph.pixelOffsetX;
				num15 += num18;
				float num20 = num17 - glyph.pixelOffsetY;
				float num21 = num17 - (glyph.pixelOffsetY + glyph.pixelHeight);
				if (c2 != ' ')
				{
					mTris[num6++] = num5 + 2;
					mTris[num6++] = num5 + 1;
					mTris[num6++] = num5;
					mTris[num6++] = num5 + 3;
					mTris[num6++] = num5 + 1;
					mTris[num6++] = num5 + 2;
					mVerts[num5] = new Vector3(mFontScale * num19, mFontScale * num21);
					mUvs[num5] = new Vector2(glyph.u0 + 0.0001f, 1f - glyph.v1);
					num5++;
					mVerts[num5] = new Vector3(mFontScale * num19, mFontScale * num20);
					mUvs[num5] = new Vector2(glyph.u0 + 0.0001f, 1f - glyph.v0);
					num5++;
					mVerts[num5] = new Vector3(mFontScale * (num19 + pixelWidth), mFontScale * num21);
					mUvs[num5] = new Vector2(glyph.u1 - 0.0001f, 1f - glyph.v1);
					num5++;
					mVerts[num5] = new Vector3(mFontScale * (num19 + pixelWidth), mFontScale * num20);
					mUvs[num5] = new Vector2(glyph.u1 - 0.0001f, 1f - glyph.v0);
					num5++;
				}
				else
				{
					if (iconCalcInfo == null || n + num9 != iconCalcInfo.charIndex)
					{
						continue;
					}
					if (m > 0)
					{
						num10 = MathUtil.Max(num10, num11 + 6f);
						float num22 = MathUtil.Max(num12, num12 + 6f) - num12;
						num12 += num22;
						num17 -= num22;
						for (int num23 = num14; num23 < num5; num23++)
						{
							mVerts[num23].y -= num22 * mFontScale;
						}
					}
					else
					{
						num10 = MathUtil.Max(num10, num11 + 6f);
					}
					if (!Globals.Inst)
					{
						continue;
					}
					Shader shader = ((!shaderIsWorldSpace) ? Globals.Inst.screenSpaceIconShader : Globals.Inst.worldSpaceIconShader);
					if (!shader)
					{
						continue;
					}
					IconChart.IconInfo iconInfo2 = iconCalcInfo.iconInfo;
					float num24 = num17 - (float)num16 * 0.5f;
					if (m > 0)
					{
						float num25 = iconInfo2.offset.y + (iconInfo2.scale.y - 1f) * 0.5f;
						if (num25 > 0f)
						{
							num24 -= (float)num16 * num25 * 0.5f;
						}
					}
					AddRenderEntryForIconInfo(iconInfo2, shader, new Vector3(num19 + (float)num16 * ((float)(iconInfo2.spaceWidth + 1) * 0.15f), num24), Vector3.one, num16);
					iconCalcInfo = iconCalcInfo.next;
				}
			}
			num9 += text3.Length + 1;
			num7 = MathUtil.Max(num7, num15);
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
			Vector3 vector = new Vector3(mFontScale * num8, (0f - mFontScale) * (float)mFont.fontSize * (float)mLines.Length, -0.05f);
			Vector3 vector2 = new Vector3(mFontScale * num7, 0f, 0.05f);
			mMesh.bounds = new Bounds((vector + vector2) * 0.5f, vector2 - vector);
		}
		else
		{
			mMesh.bounds = new Bounds(Vector3.zero, new Vector3(4.2535293E+37f, 4.2535293E+37f, 4.2535293E+37f));
		}
	}

	private void AddRenderEntryForIconInfo(IconChart.IconInfoPartial iconInfo, Shader shader, Vector3 baseOffset, Vector3 parentScale, float h)
	{
		Material material;
		if (iconInfo.material == null || !shaderIsWorldSpace)
		{
			material = new Material(shader);
			material.renderQueue++;
			if (!shaderIsWorldSpace)
			{
				material.SetVector("_CanvasSize", mMaterial.GetVector("_CanvasSize"));
				material.SetVector("_RotationVector1", mMaterial.GetVector("_RotationVector1"));
				material.SetVector("_RotationVector2", mMaterial.GetVector("_RotationVector2"));
			}
		}
		else
		{
			material = new Material(iconInfo.material);
		}
		if ((bool)iconInfo.texture)
		{
			material.mainTexture = iconInfo.Texture;
		}
		Vector3 vector = baseOffset + iconInfo.offset * h;
		Vector3 vector2 = Vector3.Scale(iconInfo.scale, parentScale);
		if (vector2.sqrMagnitude < 0.0001f)
		{
			vector2 = parentScale;
		}
		bool lockColor = false;
		if (material.HasProperty("_Color"))
		{
			Color color = material.color;
			lockColor = color.r < 0.98f || color.g < 0.98f || color.b < 0.98f || color.a < 0.98f;
		}
		IconRenderInfo iconRenderInfo = new IconRenderInfo();
		iconRenderInfo.material = material;
		iconRenderInfo.mesh = iconInfo.mesh;
		iconRenderInfo.scale = vector2 * (mFontScale * (float)mFont.fontSize);
		iconRenderInfo.offset = vector * mFontScale;
		iconRenderInfo.rotation = Quaternion.Euler(iconInfo.rotation);
		iconRenderInfo.lockColor = lockColor;
		iconRenderInfo.controlUIButton = iconInfo.controlUIButton;
		IconRenderInfo item = iconRenderInfo;
		if (iconRenderInfos == null)
		{
			iconRenderInfos = new List<IconRenderInfo>();
		}
		iconRenderInfos.Add(item);
		IconChart.IconInfoPartial[] childIcons = iconInfo.childIcons;
		foreach (IconChart.IconInfoPartial iconInfo2 in childIcons)
		{
			AddRenderEntryForIconInfo(iconInfo2, shader, vector, vector2, h);
		}
	}

	private void ClearIconRenderInfos()
	{
		if (iconRenderInfos != null)
		{
			int count = iconRenderInfos.Count;
			for (int i = 0; i < count; i++)
			{
				IconRenderInfo iconRenderInfo = iconRenderInfos[i];
				MeshHelper.DelayDestroy(iconRenderInfo.material);
			}
			iconRenderInfos.Clear();
		}
	}

	private static bool IsAsciiLetter(char c)
	{
		return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
	}

	public string[] ComputeLines(string btext)
	{
		if (btext == null || btext.Length == 0)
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
		StringBuilder stringBuilder = new StringBuilder();
		while (j < array.Length)
		{
			float num2 = 0f;
			int num3 = -1;
			string text;
			bool flag;
			int k;
			for (int num4 = j; j < array.Length && (num3 = array[j].IndexOf('\n')) == -1 && (num4 == j || width <= 0f || ((!(num2 > 0f)) ? (num2 + array2[j] < width) : (num2 + num + array2[j] < width))); stringBuilder.Append(text), j++)
			{
				text = array[j];
				if (num2 > width * 0.65f && specialIconAccomodations && j + 1 < array.Length && text == string.Empty && array[j + 1] == string.Empty)
				{
					break;
				}
				if (num2 > 0f)
				{
					stringBuilder.Append(' ');
					num2 += num;
				}
				num2 += ((!(text == string.Empty) || !specialIconAccomodations) ? array2[j] : num);
				if (!(width > 0f) || !(num2 > width))
				{
					continue;
				}
				flag = true;
				float num5 = 0f;
				for (k = 0; k < text.Length; k++)
				{
					char c = text[k];
					bool flag2 = IsAsciiLetter(c);
					if (!flag2)
					{
						flag = false;
					}
					float num6 = mFontScale * mFont.GlyphFor(c).actualWidth;
					if (num5 + num6 > width)
					{
						if (!flag2 || flag)
						{
							break;
						}
						int num7 = k;
						while (k > 0)
						{
							c = text[k - 1];
							if (!IsAsciiLetter(c) && c != '\u00a0')
							{
								break;
							}
							k--;
						}
						if (k == 0)
						{
							k = num7;
						}
						break;
					}
					num5 += num6;
				}
				if (k <= 0)
				{
					continue;
				}
				goto IL_0235;
			}
			if (num3 == -1)
			{
				goto IL_04d4;
			}
			string text2 = array[j].Substring(0, num3);
			string text3 = array[j].Substring(num3 + 1);
			float num8 = mFontScale * ComputeWidthOf(text2);
			int num9;
			if ((!(num2 > 0f)) ? (num2 + num8 < width) : (num2 + num + num8 < width))
			{
				if (num2 > 0f)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(text2);
				list.Add(stringBuilder.ToString());
				array[j] = text3;
				array2[j] = mFontScale * ComputeWidthOf(array[j]);
			}
			else
			{
				list.Add(stringBuilder.ToString());
				if (multilineLimit > 0 && list.Count == multilineLimit)
				{
					break;
				}
				if (!(num8 <= width))
				{
					num8 = 0f;
					num9 = 0;
					while (num9 < text2.Length)
					{
						float num10 = mFontScale * mFont.GlyphFor(array[j][num9]).actualWidth;
						if (num8 + num10 < width)
						{
							num8 += num10;
							num9++;
							continue;
						}
						goto IL_047c;
					}
					goto IL_04d4;
				}
				list.Add(text2);
				array[j] = array[j].Substring(num3 + 1);
				array2[j] = mFontScale * ComputeWidthOf(array[j]);
			}
			goto IL_04e2;
			IL_04d4:
			list.Add(stringBuilder.ToString());
			goto IL_04e2;
			IL_047c:
			list.Add(text2.Substring(0, num9));
			array[j] = text2.Substring(num9) + "\n" + text3;
			array2[j] = mFontScale * ComputeWidthOf(array[j]);
			goto IL_04e2;
			IL_0235:
			string text4 = text.Substring(0, k);
			if (flag)
			{
				text4 += "-";
			}
			list.Add(text4);
			text4 = (array[j] = text.Substring(k));
			array2[j] = mFontScale * ComputeWidthOf(text4);
			goto IL_04e2;
			IL_04e2:
			if (multilineLimit > 0 && list.Count == multilineLimit)
			{
				break;
			}
			stringBuilder.Length = 0;
		}
		return list.ToArray();
	}

	private bool IsZero(float u)
	{
		return u < 1E-30f;
	}
}
