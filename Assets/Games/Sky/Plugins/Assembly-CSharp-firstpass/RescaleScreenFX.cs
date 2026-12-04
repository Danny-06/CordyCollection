using System;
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
		HalfRight = 6,
		Stretch = 7
	}

	public enum YAnchor
	{
		Center = 0,
		Top = 1,
		Bottom = 2,
		FarTop = 3,
		FarBottom = 4,
		HalfTop = 5,
		HalfBottom = 6,
		Stretch = 7
	}

	public Vector2 minCanvas;

	public Vector2 maxCanvas;

	public float maxFactor = 1.25f;

	public bool scaleMaxByDPI;

	public XAnchor xAnchor;

	public YAnchor yAnchor;

	[NonSerialized]
	public Transform Root;

	[NonSerialized]
	public SpriteBatch batch;

	private int mAppliedWidth;

	private int mAppliedHeight;

	private Vector4 mAppliedInsets;

	private void Awake()
	{
		Root = base.transform;
	}

	private void Start()
	{
		batch = SceneHelper.SearchUpwardsFor<SpriteBatch>(Root);
		if (UpdateMgr.Inst != null)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, DoUpdateForAWhile(), SequenceType.RealTime, true);
		}
		else
		{
			StartCoroutine(DoUpdateForAWhile());
		}
	}

	public void Apply()
	{
		Vector2 vector = new Vector2(PortScreen.width, PortScreen.height);
		Vector2 vector2 = vector * Mathf.Max(minCanvas.x / vector.x, minCanvas.y / vector.y);
		Vector2 vector3 = new Vector2(maxCanvas.x / vector2.x, maxCanvas.y / vector2.y);
		float num = Mathf.Max(vector.x * vector3.x / maxCanvas.x, vector.y * vector3.y / maxCanvas.y);
		float num2 = (scaleMaxByDPI ? (maxFactor * (MathUtil.Max(72f, DeviceInfo.DPI) * (1f / 256f))) : maxFactor);
		// port: the cap keeps the UI from growing huge on tablets; the phones of the time never reached it. Today's
		// high-resolution phones do (a 1220-pixel-wide phone needs about 1.8), which shrank the UI to 70-90%.
		// On a phone-sized screen the UI fills the width as designed.
		if (PortScreenIsPhoneSized())
		{
			num2 = num;
		}
		if (num > num2)
		{
			vector3 *= num2 / num;
		}
		float num3 = 0.5f;
		if (xAnchor != XAnchor.Center)
		{
			if (xAnchor == XAnchor.Right || xAnchor == XAnchor.FarRight)
			{
				num3 = 1f;
			}
			else if (xAnchor == XAnchor.Left || xAnchor == XAnchor.FarLeft)
			{
				num3 = 0f;
			}
			else if (xAnchor == XAnchor.HalfRight)
			{
				num3 = 0.75f;
			}
			else if (xAnchor == XAnchor.HalfLeft)
			{
				num3 = 0.25f;
			}
			else if (xAnchor == XAnchor.Stretch)
			{
				vector3.x = 1f;
			}
		}
		float num4 = 0.5f;
		if (yAnchor != YAnchor.Center)
		{
			if (yAnchor == YAnchor.Bottom || yAnchor == YAnchor.FarBottom)
			{
				num4 = 1f;
			}
			else if (yAnchor == YAnchor.Top || yAnchor == YAnchor.FarTop)
			{
				num4 = 0f;
			}
			else if (yAnchor == YAnchor.HalfBottom)
			{
				num4 = 0.75f;
			}
			else if (yAnchor == YAnchor.HalfTop)
			{
				num4 = 0.25f;
			}
			else if (yAnchor == YAnchor.Stretch)
			{
				vector3.y = 1f;
			}
		}
		float num5 = ((xAnchor != XAnchor.FarRight && xAnchor != XAnchor.FarLeft) ? 0f : ((num3 - 0.5f) * (maxCanvas.x - minCanvas.x) * vector3.x));
		float num6 = ((yAnchor != YAnchor.FarTop && yAnchor != YAnchor.FarBottom) ? 0f : ((0.5f - num4) * (maxCanvas.y - minCanvas.y) * vector3.y));
		Root.localScale = new Vector3(vector3.x, vector3.y, 1f);
		Root.localPosition = new Vector3((1f - vector3.x) * num3 * maxCanvas.x + num5, (vector3.y - 1f) * num4 * maxCanvas.y + num6, 0f);
		// Port: keep edge-anchored UI out of a phone's camera notch; the game itself still draws there.
		Vector4 safe = PortScreen.SafeInsets;
		Vector3 pos = Root.localPosition;
		if (num3 == 0f)
		{
			pos.x += safe.x * maxCanvas.x / PortScreen.width;
		}
		else if (num3 == 1f)
		{
			pos.x -= safe.y * maxCanvas.x / PortScreen.width;
		}
		if (num4 == 0f)
		{
			pos.y -= safe.z * maxCanvas.y / PortScreen.height;
		}
		else if (num4 == 1f)
		{
			pos.y += safe.w * maxCanvas.y / PortScreen.height;
		}
		Root.localPosition = pos;
		mAppliedInsets = safe;
		mAppliedWidth = PortScreen.width;
		mAppliedHeight = PortScreen.height;
		if (batch != null)
		{
			batch.MarkDirty();
		}
	}

	private static bool PortScreenIsPhoneSized()
	{
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
		float dpi = Screen.dpi;
		return dpi > 0f && Mathf.Min(PortScreen.width, PortScreen.height) / dpi < 4f;   // narrower than 4 inches
#else
		return false;
#endif
	}

	private IEnumerator DoUpdateForAWhile()
	{
		while (true)
		{
			if (mAppliedHeight != PortScreen.height || mAppliedWidth != PortScreen.width || mAppliedInsets != PortScreen.SafeInsets)
			{
				Apply();
			}
			yield return null;
		}
	}
}
