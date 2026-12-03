using System;
using UnityEngine;

public class Sprite : FlashElement
{
	public const float kMinimumScaleSq = 0.005625f;

	public int symbol;

	public int zOrder;

	[NonSerialized]
	public Color32 animColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	[NonSerialized]
	public Color32 modColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	[HideInInspector]
	public bool clickEnabled = true;

	private bool mStoredVisible = true;

	public bool mVisible = true;

	private bool mEnable = true;

	private int mHideCount;

	[NonSerialized]
	public bool dirty;

	private SpriteBatch mBatch;

	internal Transform mRoot;

	public bool visible
	{
		get
		{
			return mVisible;
		}
		set
		{
			EnableRendering(value);
		}
	}

	public int HideCount
	{
		get
		{
			return mHideCount;
		}
	}

	public Transform root
	{
		get
		{
			return mRoot;
		}
	}

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public bool IsTiny
	{
		get
		{
			Vector3 lossyScale = mRoot.lossyScale;
			return lossyScale.x * lossyScale.x < 0.005625f || lossyScale.y * lossyScale.y < 0.005625f;
		}
	}

	public Symbol Symbol
	{
		get
		{
			return mBatch.mAtlas.symbols[symbol];
		}
	}

	public SpriteBatch Batch
	{
		get
		{
			return mBatch;
		}
	}

	public Vector3 TopLeft
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(Symbol.TopLeft);
		}
	}

	public Vector3 TopRight
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(Symbol.TopRight);
		}
	}

	public Vector3 BottomLeft
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(Symbol.BottomLeft);
		}
	}

	public Vector3 BottomRight
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(Symbol.BottomRight);
		}
	}

	public Vector3 Center
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(new Vector3((Symbol.Left + Symbol.Right) * 0.5f, (Symbol.Top + Symbol.Bottom) * 0.5f));
		}
	}

	public Vector3 TopCenter
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(new Vector3((Symbol.Left + Symbol.Right) * 0.5f, Symbol.Top));
		}
	}

	internal void Initialize(SpriteBatch batch)
	{
		mRoot = base.transform;
		mBatch = batch;
		dirty = true;
	}

	public bool Clicked(Vector2 normalizedScreenPoint)
	{
		return Clicked(normalizedScreenPoint, 0f, 0f);
	}

	public bool Clicked(Vector2 normalizedScreenPoint, float extraClickWidthPercent, float extraClickHeightPercent)
	{
		if (!visible || !clickEnabled || !mRoot)
		{
			return false;
		}
		Symbol symbol = Symbol;
		Vector3 vector = mRoot.TransformPoint(symbol.TopLeft);
		Vector3 vector2 = mRoot.TransformPoint(symbol.BottomRight);
		if (vector.x > vector2.x)
		{
			float x = vector.x;
			vector.x = vector2.x;
			vector2.x = x;
		}
		if (vector2.y > vector.y)
		{
			float y = vector.y;
			vector.y = vector2.y;
			vector2.y = y;
		}
		vector.x /= mBatch.canvasWidth;
		vector.y = 1f - vector.y / (0f - mBatch.canvasHeight);
		vector2.x /= mBatch.canvasWidth;
		vector2.y = 1f - vector2.y / (0f - mBatch.canvasHeight);
		float num = vector2.x - vector.x;
		vector.x -= num * extraClickWidthPercent;
		vector2.x += num * extraClickWidthPercent;
		float num2 = vector.y - vector2.y;
		vector.y += num2 * extraClickHeightPercent;
		vector2.y -= num2 * extraClickHeightPercent;
		if (vector.x <= normalizedScreenPoint.x && normalizedScreenPoint.x <= vector2.x && vector2.y <= normalizedScreenPoint.y && normalizedScreenPoint.y <= vector.y)
		{
			return true;
		}
		return false;
	}

	public bool Clicked(Vector2 normalizedScreenPoint, bool hackForNexusOne, float extraClickWidthPercent = 0f, float extraClickHeightPercent = 0f)
	{
		if (hackForNexusOne)
		{
			if (!visible || !clickEnabled)
			{
				return false;
			}
			Symbol symbol = Symbol;
			Vector3 vector = mRoot.TransformPoint(symbol.TopLeft);
			Vector3 vector2 = mRoot.TransformPoint(symbol.BottomRight);
			if (vector.x > vector2.x)
			{
				float x = vector.x;
				vector.x = vector2.x;
				vector2.x = x;
			}
			vector.x /= mBatch.canvasWidth;
			vector2.x /= mBatch.canvasWidth;
			float num = vector2.x - vector.x;
			vector.x -= num * 0.15f;
			vector2.x += num * 0.15f;
			if (vector.x <= normalizedScreenPoint.x && normalizedScreenPoint.x <= vector2.x && normalizedScreenPoint.y < 0.5f)
			{
				return true;
			}
			return false;
		}
		return Clicked(normalizedScreenPoint, extraClickWidthPercent, extraClickHeightPercent);
	}

	public float Clickedness(Vector2 normalizedScreenPoint, float extraClickWidthPercent = 1f, float extraClickHeightPercent = 1f, bool rotatedHack = false)
	{
		if (!visible || !clickEnabled || !mRoot)
		{
			return 0f;
		}
		Symbol symbol = Symbol;
		Vector3 vector = mRoot.TransformPoint(symbol.TopLeft);
		Vector3 vector2 = mRoot.TransformPoint(symbol.BottomRight);
		if (vector.x > vector2.x)
		{
			float x = vector.x;
			vector.x = vector2.x;
			vector2.x = x;
		}
		if (vector2.y > vector.y)
		{
			float y = vector.y;
			vector.y = vector2.y;
			vector2.y = y;
		}
		vector.x /= mBatch.canvasWidth;
		vector.y = 1f + vector.y / mBatch.canvasHeight;
		vector2.x /= mBatch.canvasWidth;
		vector2.y = 1f + vector2.y / mBatch.canvasHeight;
		float num = vector2.x - vector.x;
		float num2 = vector.y - vector2.y;
		if (rotatedHack)
		{
			num = MathUtil.Max(num, num2);
			num2 = num;
		}
		float num3 = Mathf.Abs(vector.x + num * 0.5f - normalizedScreenPoint.x) - num * 0.5f;
		float num4 = Mathf.Abs(vector.y - num2 * 0.5f - normalizedScreenPoint.y) - num2 * 0.5f;
		float num5 = 1f - num3 / MathUtil.Max(0.0001f, num * extraClickWidthPercent);
		float num6 = 1f - num4 / MathUtil.Max(0.0001f, num2 * extraClickHeightPercent);
		if (num5 < 0f)
		{
			num5 = 0f;
		}
		if (num6 < 0f)
		{
			num6 = 0f;
		}
		if (num5 < 1f && num6 > 1f)
		{
			num6 = 1f;
		}
		if (num6 < 1f && num5 > 1f)
		{
			num5 = 1f;
		}
		return num5 * num6;
	}

	public float DistSqFromCenter(Vector2 normalizedScreenPoint)
	{
		if (!visible)
		{
			return float.PositiveInfinity;
		}
		return (normalizedScreenPoint - GetNormalizedCenterPos()).sqrMagnitude;
	}

	public float DistXFromCenter(Vector2 normalizedScreenPoint)
	{
		if (!visible)
		{
			return float.PositiveInfinity;
		}
		return MathUtil.Dist(normalizedScreenPoint.x, GetNormalizedCenterPos().x);
	}

	public bool IsRightOfCenter(Vector2 normalizedScreenPoint)
	{
		if (!visible)
		{
			return false;
		}
		return normalizedScreenPoint.x > GetNormalizedCenterPos().x;
	}

	public Vector2 GetNormalizedCenterPos()
	{
		Vector3 center = Center;
		center.x /= mBatch.canvasWidth;
		center.y = 1f - center.y / (0f - mBatch.canvasHeight);
		return new Vector2(center.x, center.y);
	}

	public override void EnableRendering(bool enable)
	{
		mEnable = enable;
		enable &= mHideCount <= 0;
		if (mVisible != enable)
		{
			mVisible = enable;
		}
	}

	public void SaveVisible()
	{
		mStoredVisible = mEnable;
	}

	public void LoadVisible()
	{
		EnableRendering(mStoredVisible);
	}

	public void TempEnableRendering(bool enable)
	{
		if (enable)
		{
			LoadVisible();
		}
		else
		{
			SaveVisible();
		}
	}

	public void Hide(bool hide)
	{
		mHideCount = ((!hide) ? (mHideCount - 1) : (mHideCount + 1));
		bool flag = mEnable && mHideCount <= 0;
		if (mVisible != flag)
		{
			mVisible = flag;
		}
	}
}
