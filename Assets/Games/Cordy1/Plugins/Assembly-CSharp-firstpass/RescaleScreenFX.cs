using System.Collections;
using UnityEngine;

public class RescaleScreenFX : MonoBehaviour
{
	public enum XAnchor
	{
		Center = 0,
		Left = 1,
		Right = 2,
		FarLeft = 3,
		FarRight = 4,
		HalfLeft = 5,
		HalfRight = 6
	}

	public enum YAnchor
	{
		Center = 0,
		Top = 1,
		Bottom = 2,
		FarTop = 3,
		FarBottom = 4,
		HalfTop = 5,
		HalfBottom = 6
	}

	public Vector2 minCanvas;

	public Vector2 maxCanvas;

	public float maxFactor = 1.25f;

	public XAnchor xAnchor;

	public YAnchor yAnchor;

	private Transform mRoot;

	private Vector4 mAppliedInsets;

	private void Awake()
	{
		mRoot = base.transform;
		StartCoroutine(DoUpdateForAWhile());
	}

	private void Apply()
	{
		Vector2 vector = PortScreen.LayoutSize;
		Vector2 vector2 = vector * Mathf.Max(minCanvas.x / vector.x, minCanvas.y / vector.y);
		Vector2 vector3 = new Vector2(maxCanvas.x / vector2.x, maxCanvas.y / vector2.y);
		float num = Mathf.Max(vector.x * vector3.x / maxCanvas.x, vector.y * vector3.y / maxCanvas.y);
		if (num > maxFactor)
		{
			vector3 *= maxFactor / num;
		}
		float num2 = 0.5f;
		if (xAnchor != XAnchor.Center)
		{
			if (xAnchor == XAnchor.Right || xAnchor == XAnchor.FarRight)
			{
				num2 = 1f;
			}
			else if (xAnchor == XAnchor.Left || xAnchor == XAnchor.FarLeft)
			{
				num2 = 0f;
			}
			else if (xAnchor == XAnchor.HalfRight)
			{
				num2 = 0.75f;
			}
			else if (xAnchor == XAnchor.HalfLeft)
			{
				num2 = 0.25f;
			}
		}
		float num3 = 0.5f;
		if (yAnchor != YAnchor.Center)
		{
			if (yAnchor == YAnchor.Bottom || yAnchor == YAnchor.FarBottom)
			{
				num3 = 1f;
			}
			else if (yAnchor == YAnchor.Top || yAnchor == YAnchor.FarTop)
			{
				num3 = 0f;
			}
			else if (yAnchor == YAnchor.HalfBottom)
			{
				num3 = 0.75f;
			}
			else if (yAnchor == YAnchor.HalfTop)
			{
				num3 = 0.25f;
			}
		}
		float num4 = ((xAnchor != XAnchor.FarRight && xAnchor != XAnchor.FarLeft) ? 0f : ((num2 - 0.5f) * (maxCanvas.x - minCanvas.x) * vector3.x));
		float num5 = ((yAnchor != YAnchor.FarTop && yAnchor != YAnchor.FarBottom) ? 0f : ((0.5f - num3) * (maxCanvas.y - minCanvas.y) * vector3.y));
		mRoot.localScale = new Vector3(vector3.x, vector3.y, 1f);
		mRoot.localPosition = new Vector3((1f - vector3.x) * num2 * maxCanvas.x + num4, (vector3.y - 1f) * num3 * maxCanvas.y + num5, 0f);
		// Port: keep edge-anchored UI out of a phone's camera notch; the game itself still draws there.
		Vector4 safe = PortScreen.SafeInsets;
		Vector3 pos = mRoot.localPosition;
		if (num2 == 0f)
		{
			pos.x += safe.x * maxCanvas.x / PortScreen.width;
		}
		else if (num2 == 1f)
		{
			pos.x -= safe.y * maxCanvas.x / PortScreen.width;
		}
		if (num3 == 0f)
		{
			pos.y -= safe.z * maxCanvas.y / PortScreen.height;
		}
		else if (num3 == 1f)
		{
			pos.y += safe.w * maxCanvas.y / PortScreen.height;
		}
		mRoot.localPosition = pos;
		mAppliedInsets = safe;
	}

	private IEnumerator DoUpdateForAWhile()
	{
		for (int i = 0; i < 15 || PortScreen.height > PortScreen.width; i++)
		{
			Apply();
			yield return null;
		}
		// Port: the original laid the UI out once, for a screen that never changes shape. A desktop window
		// can be resized at any time, so keep the layout in step with the game area.
		int width = PortScreen.width;
		int height = PortScreen.height;
		while (true)
		{
			if (width != PortScreen.width || height != PortScreen.height || mAppliedInsets != PortScreen.SafeInsets)
			{
				width = PortScreen.width;
				height = PortScreen.height;
				Apply();
				for (Transform t = mRoot; t != null; t = t.parent)
				{
					SpriteBatch batch = t.GetComponent<SpriteBatch>();
					if (batch != null)
					{
						if (batch.isActive)
						{
							batch.UpdateMesh();
						}
						break;
					}
				}
			}
			yield return null;
		}
	}
}
