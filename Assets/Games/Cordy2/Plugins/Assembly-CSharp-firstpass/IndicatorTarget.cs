using System;
using UnityEngine;

[Serializable]
public class IndicatorTarget
{
	public Sprite targetSprite;

	public AnimLayer targetLayer;

	public bool targetAbsolute;

	public Vector3 offset;

	private Vector3 hardcodedOffset = new Vector3(-599f, 460.3f);

	public string textId;

	public Vector3 GetPos()
	{
		if (!targetAbsolute)
		{
			if ((bool)targetSprite)
			{
				return targetSprite.Center + offset + hardcodedOffset;
			}
			if ((bool)targetLayer)
			{
				Sprite[] sprites = targetLayer.Sprites;
				int num = 0;
				if (num < sprites.Length)
				{
					Sprite sprite = sprites[num];
					return sprite.Center + offset + hardcodedOffset;
				}
			}
		}
		return offset + hardcodedOffset;
	}

	public bool HasTarget()
	{
		if (targetAbsolute)
		{
			return true;
		}
		if ((bool)targetSprite)
		{
			return targetSprite.visible && !targetSprite.IsTiny;
		}
		if ((bool)targetLayer)
		{
			Sprite[] sprites = targetLayer.Sprites;
			foreach (Sprite sprite in sprites)
			{
				if (sprite.visible && !sprite.IsTiny)
				{
					return true;
				}
			}
		}
		return false;
	}
}
