using UnityEngine;

public class CollisionHelper
{
	public const int kLayerDefault = 0;

	public const int kLayerIgnoreRaycast = 2;

	public const int kLayerNoCollisions = 8;

	public const int kLayerJustPlayer = 9;

	public const int kLayerNotPlayer = 12;

	public const int kLayerDebris = 10;

	public const int kLayerPlayer = 11;

	public const int kLayerModal = 13;

	public const int kLayerNotInScreenshot = 14;

	public const int kLayerSmall = 15;

	public const int kLayerKindOfSmall = 16;

	public const int kLayerJustPlayerNoCord = 17;

	public const int kNotPlayerAffector = 18;

	public const int kLayerNotLite = 19;

	public static void SetLayerRecursively(GameObject obj, int layer)
	{
		obj.layer = layer;
		foreach (Transform item in obj.transform)
		{
			SetLayerRecursively(item.gameObject, layer);
		}
	}

	public static void SetLayerRecursively(Component obj, int layer)
	{
		SetLayerRecursively(obj.gameObject, layer);
	}
}
