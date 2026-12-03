using UnityEngine;

public class SelectableButtonInfo
{
	public AnimLayer layer;

	public Sprite collisionSprite;

	public Sprite excludeSprite;

	public SelectableButtonInfo up;

	public SelectableButtonInfo up2;

	public SelectableButtonInfo down;

	public SelectableButtonInfo down2;

	public SelectableButtonInfo left;

	public SelectableButtonInfo left2;

	public SelectableButtonInfo right;

	public SelectableButtonInfo right2;

	public int pressOverlayTrack;

	public int releaseOverlayTrack;

	public Delegates.Action onClicked;

	internal AnimLayer.OverlayInfo pressOverlay;

	internal AnimLayer.OverlayInfo releaseOverlay;

	public bool selected;

	public Vector3 sizeAdjust = Vector3.zero;

	public static void AutoConnectSelectables(SelectableButtonInfo[] infos)
	{
		bool[] array = new bool[infos.Length];
		Vector3[] array2 = new Vector3[infos.Length];
		foreach (SelectableButtonInfo selectableButtonInfo in infos)
		{
			if (selectableButtonInfo == null || selectableButtonInfo.layer == null)
			{
				continue;
			}
			Vector3 pos = selectableButtonInfo.GetPos();
			for (int j = 0; j < infos.Length; j++)
			{
				array[j] = false;
				SelectableButtonInfo selectableButtonInfo2 = infos[j];
				if (selectableButtonInfo2 != selectableButtonInfo && selectableButtonInfo2 != null && !(selectableButtonInfo2.layer == null))
				{
					array2[j] = selectableButtonInfo2.GetPos() - pos;
					if (array2[j].x == array2[j].x)
					{
						array[j] = true;
					}
				}
			}
			float num = float.MinValue;
			float num2 = float.MinValue;
			int num3 = -1;
			int num4 = -1;
			float num5 = float.MinValue;
			float num6 = float.MinValue;
			int num7 = -1;
			int num8 = -1;
			float num9 = float.MinValue;
			float num10 = float.MinValue;
			int num11 = -1;
			int num12 = -1;
			float num13 = float.MinValue;
			float num14 = float.MinValue;
			int num15 = -1;
			int num16 = -1;
			for (int k = 0; k < infos.Length; k++)
			{
				if (array[k])
				{
					float num17 = Evaluate(array2[k], new Vector3(0f, 1f, 0f));
					if (num17 > num)
					{
						num2 = num17;
						num4 = num3;
						num = num17;
						num3 = k;
					}
					else if (num17 > num2)
					{
						num2 = num17;
						num4 = k;
					}
					float num18 = Evaluate(array2[k], new Vector3(0f, -1f, 0f));
					if (num18 > num5)
					{
						num6 = num18;
						num8 = num7;
						num5 = num18;
						num7 = k;
					}
					else if (num18 > num6)
					{
						num6 = num18;
						num8 = k;
					}
					float num19 = Evaluate(array2[k], new Vector3(-1f, 0f, 0f));
					if (num19 > num9)
					{
						num10 = num19;
						num12 = num11;
						num9 = num19;
						num11 = k;
					}
					else if (num19 > num10)
					{
						num10 = num19;
						num12 = k;
					}
					float num20 = Evaluate(array2[k], new Vector3(1f, 0f, 0f));
					if (num20 > num13)
					{
						num14 = num20;
						num16 = num15;
						num13 = num20;
						num15 = k;
					}
					else if (num20 > num14)
					{
						num14 = num20;
						num16 = k;
					}
				}
			}
			if (num3 != -1)
			{
				selectableButtonInfo.up = infos[num3];
			}
			if (num4 != -1)
			{
				selectableButtonInfo.up2 = infos[num4];
			}
			if (num7 != -1)
			{
				selectableButtonInfo.down = infos[num7];
			}
			if (num8 != -1)
			{
				selectableButtonInfo.down2 = infos[num8];
			}
			if (num11 != -1)
			{
				selectableButtonInfo.left = infos[num11];
			}
			if (num12 != -1)
			{
				selectableButtonInfo.left2 = infos[num12];
			}
			if (num15 != -1)
			{
				selectableButtonInfo.right = infos[num15];
			}
			if (num16 != -1)
			{
				selectableButtonInfo.right2 = infos[num16];
			}
		}
	}

	private Vector3 GetPos()
	{
		if ((bool)collisionSprite)
		{
			return collisionSprite.Center;
		}
		if ((bool)layer)
		{
			Sprite[] sprites = layer.Sprites;
			int num = 0;
			if (num < sprites.Length)
			{
				Sprite sprite = sprites[num];
				return sprite.Center;
			}
		}
		return new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
	}

	private static float Evaluate(Vector3 diff, Vector3 desiredDirection, float distanceWeight = 0.001f)
	{
		float num = Vector3.Dot(diff.normalized, desiredDirection);
		if (num < 0.1f)
		{
			return float.NegativeInfinity;
		}
		float magnitude = diff.magnitude;
		return num - magnitude * distanceWeight;
	}
}
