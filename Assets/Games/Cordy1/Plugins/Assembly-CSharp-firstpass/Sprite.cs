using UnityEngine;

public class Sprite : FlashElement
{
	public const float kMinimumScaleSq = 0.005625f;

	public int symbol;

	public int zOrder;

	public float alpha = 1f;

	public bool visible = true;

	public Color animColor = Color.white;

	public Color modColor = Color.white;

	[HideInInspector]
	public bool clickEnabled = true;

	public bool DBG_DrawRect;

	private SpriteBatch mBatch;

	internal Transform mRoot;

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
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(new Vector3(Symbol.Left, Symbol.Top));
		}
	}

	public Vector3 TopRight
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(new Vector3(Symbol.Right, Symbol.Top));
		}
	}

	public Vector3 BottomLeft
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(new Vector3(Symbol.Left, Symbol.Bottom));
		}
	}

	public Vector3 BottomRight
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(new Vector3(Symbol.Right, Symbol.Bottom));
		}
	}

	public Vector3 Center
	{
		get
		{
			return (!visible) ? Vector3.zero : mRoot.TransformPoint(new Vector3((Symbol.Left + Symbol.Right) * 0.5f, (Symbol.Top + Symbol.Bottom) * 0.5f));
		}
	}

	internal void Initialize(SpriteBatch batch)
	{
		mRoot = base.transform;
		mBatch = batch;
	}

	public bool Clicked(Vector2 normalizedScreenPoint)
	{
		return Clicked(normalizedScreenPoint, 0f, 0f);
	}

	public bool Clicked(Vector2 normalizedScreenPoint, float extraClickWidthPercent, float extraClickHeightPercent)
	{
		if (!visible || !clickEnabled)
		{
			return false;
		}
		Symbol symbol = Symbol;
		Vector3 vector = mRoot.TransformPoint(symbol.TopLeft);
		Vector3 vector2 = mRoot.TransformPoint(symbol.BottomRight);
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

	public float Clickedness(Vector2 normalizedScreenPoint, float extraClickWidthPercent = 1f, float extraClickHeightPercent = 1f)
	{
		if (!visible || !clickEnabled)
		{
			return 0f;
		}
		Symbol symbol = Symbol;
		Vector3 vector = mRoot.TransformPoint(symbol.TopLeft);
		Vector3 vector2 = mRoot.TransformPoint(symbol.BottomRight);
		vector.x /= mBatch.canvasWidth;
		vector.y = 1f - vector.y / (0f - mBatch.canvasHeight);
		vector2.x /= mBatch.canvasWidth;
		vector2.y = 1f - vector2.y / (0f - mBatch.canvasHeight);
		float num = vector2.x - vector.x;
		float num2 = vector.y - vector2.y;
		if (vector.x <= normalizedScreenPoint.x && normalizedScreenPoint.x <= vector2.x && vector2.y <= normalizedScreenPoint.y && normalizedScreenPoint.y <= vector.y)
		{
			return 1f;
		}
		float num3 = Mathf.Abs(vector.x + num * 0.5f - normalizedScreenPoint.x) - num * 0.5f;
		float num4 = Mathf.Abs(vector.y - num2 * 0.5f - normalizedScreenPoint.y) - num2 * 0.5f;
		float num5 = Mathf.Clamp01(1f - num3 / (num * extraClickWidthPercent));
		float num6 = Mathf.Clamp01(1f - num4 / (num2 * extraClickHeightPercent));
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

	public Vector2 GetNormalizedCenterPos()
	{
		Vector3 center = Center;
		center.x /= mBatch.canvasWidth;
		center.y = 1f - center.y / (0f - mBatch.canvasHeight);
		return new Vector2(center.x, center.y);
	}

	public override void EnableRendering(bool enable)
	{
		visible = enable;
	}
}
