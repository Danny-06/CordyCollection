using System;
using UnityEngine;

public class TouchRef
{
	public Vector3 position;

	public Vector3 delta;

	public object userData;

	public bool active;

	public Vector2 NormalizedPosition
	{
		get
		{
			Vector2 result = position;
			result.x /= PortScreen.width;
			result.y /= PortScreen.height;
			return result;
		}
	}

	public bool Moved
	{
		get
		{
			return delta.sqrMagnitude > 1E-30f;
		}
	}

	public event Action<TouchRef> onMove;

	public event Action<TouchRef> onRelease;

	public TouchRef(Vector3 position)
	{
		active = true;
		this.position = position;
		delta = Vector3.zero;
	}

	public void MoveTo(Vector3 p)
	{
		if (active)
		{
			Vector3 vector = position;
			position = p;
			delta = position - vector;
			if (onMove != null && Moved)
			{
				onMove(this);
			}
		}
	}

	public void Release()
	{
		if (active)
		{
			active = false;
			if (onRelease != null)
			{
				onRelease(this);
			}
		}
	}
}
