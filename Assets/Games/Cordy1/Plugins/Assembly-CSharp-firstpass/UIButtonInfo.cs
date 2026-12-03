using UnityEngine;

internal class UIButtonInfo
{
	public AnimLayer layer;

	public Sprite nonLayer;

	public bool clicked;

	public float xExtra;

	public float yExtra;

	public UIButtonInfo(AnimLayer btn, float xExtra, float yExtra)
	{
		layer = btn;
		this.xExtra = xExtra;
		this.yExtra = yExtra;
	}

	public UIButtonInfo(Sprite btn, float xExtra, float yExtra)
	{
		nonLayer = btn;
		this.xExtra = xExtra;
		this.yExtra = yExtra;
	}

	public static UIButtonInfo OnTouched(UIButtonInfo[] buttons, TouchRef touchRef)
	{
		Vector2 normalizedPosition = touchRef.NormalizedPosition;
		UIButtonInfo uIButtonInfo = null;
		float num = 0f;
		foreach (UIButtonInfo uIButtonInfo2 in buttons)
		{
			if (uIButtonInfo2.nonLayer != null)
			{
				float num2 = uIButtonInfo2.nonLayer.Clickedness(normalizedPosition, uIButtonInfo2.xExtra, uIButtonInfo2.yExtra);
				if (num2 > num)
				{
					uIButtonInfo = uIButtonInfo2;
					num = num2;
				}
			}
			else
			{
				if (!(uIButtonInfo2.layer != null))
				{
					continue;
				}
				Sprite[] sprites = uIButtonInfo2.layer.Sprites;
				foreach (Sprite sprite in sprites)
				{
					float num3 = sprite.Clickedness(normalizedPosition, uIButtonInfo2.xExtra, uIButtonInfo2.yExtra);
					if (num3 > num)
					{
						uIButtonInfo = uIButtonInfo2;
						num = num3;
					}
				}
			}
		}
		if (uIButtonInfo != null)
		{
			uIButtonInfo.clicked = true;
		}
		return uIButtonInfo;
	}

	public SelectableButtonInfo CreateSelectableInfoFromUIInfo()
	{
		SelectableButtonInfo selectableButtonInfo = new SelectableButtonInfo();
		selectableButtonInfo.layer = layer;
		selectableButtonInfo.collisionSprite = nonLayer;
		selectableButtonInfo.onClicked = () =>
		{
			clicked = true;
		};
		return selectableButtonInfo;
	}
}
