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

	public Vector2 NormalizedDelta
	{
		get
		{
			Vector2 result = delta;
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

	public event Delegates.Action<TouchRef> onMove;

	public event Delegates.Action<TouchRef> onRelease;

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

	public Vector3 GetWorldDelta(Vector3 worldReferencePoint)
	{
		Camera main = Camera.main;
		Vector3 vector = position - delta;
		Vector3 vector2 = position;
		Vector3 vector3 = PortScreen.WorldToScreenPoint(main, worldReferencePoint);
		vector.z = vector3.z;
		vector2.z = vector3.z;
		return PortScreen.ScreenToWorldPoint(main, vector2) - PortScreen.ScreenToWorldPoint(main, vector);
	}

	public Vector3 GetViewportDelta(Vector3 worldReferencePoint)
	{
		Camera main = Camera.main;
		Vector3 vector = position - delta;
		Vector3 vector2 = position;
		Vector3 vector3 = PortScreen.WorldToScreenPoint(main, worldReferencePoint);
		vector.z = vector3.z;
		vector2.z = vector3.z;
		return PortScreen.ScreenToViewportPoint(main, vector2) - PortScreen.ScreenToViewportPoint(main, vector);
	}

	public Vector3 GetWorldPos(Vector3 worldReferencePoint)
	{
		Camera main = Camera.main;
		Vector3 vector = PortScreen.WorldToScreenPoint(main, worldReferencePoint);
		Vector3 vector2 = new Vector3(position.x, position.y, vector.z);
		return PortScreen.ScreenToWorldPoint(main, vector2);
	}
}
