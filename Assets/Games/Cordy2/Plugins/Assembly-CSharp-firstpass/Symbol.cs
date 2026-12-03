using System;
using UnityEngine;

[Serializable]
public class Symbol
{
	public string name;

	public Rect textureBounds;

	public Rect uvAdjust = new Rect(0f, 0f, 0f, 0f);

	public Vector2 size;

	public Vector2 pivot;

	public Rect UVs
	{
		get
		{
			return new Rect(textureBounds.x + uvAdjust.x, textureBounds.y + uvAdjust.y, textureBounds.width + uvAdjust.width, textureBounds.height + uvAdjust.height);
		}
	}

	public float Left
	{
		get
		{
			return 0f - pivot.x;
		}
	}

	public float Right
	{
		get
		{
			return size.x - pivot.x;
		}
	}

	public float Bottom
	{
		get
		{
			return 0f - pivot.y;
		}
	}

	public float Top
	{
		get
		{
			return size.y - pivot.y;
		}
	}

	public Vector3 BottomLeft
	{
		get
		{
			return new Vector3(0f - pivot.x, 0f - pivot.y);
		}
	}

	public Vector3 BottomRight
	{
		get
		{
			return new Vector3(size.x - pivot.x, 0f - pivot.y);
		}
	}

	public Vector3 TopLeft
	{
		get
		{
			return new Vector3(0f - pivot.x, size.y - pivot.y);
		}
	}

	public Vector3 TopRight
	{
		get
		{
			return new Vector3(size.x - pivot.x, size.y - pivot.y);
		}
	}

	public Vector3 Center
	{
		get
		{
			return new Vector3(0.5f * size.x - pivot.x, 0.5f * size.y - pivot.y);
		}
	}

	public void Initialize(SpriteBatch sb)
	{
	}
}
