using UnityEngine;

public class LayerHelper
{
	public const int kDefault = 0;

	public const int kObstacle = 8;

	public const int kPlayer = 10;

	public const int kScreenshotOnly = 11;

	public const int kNonScreenshot = 12;

	public const int kModal = 13;

	public const int kDefaultMask = 1;

	public const int kObstacleMask = 256;

	public const int kModalMask = 8192;

	public const int kPlayerMask = 1024;

	public const int kScreenshotOnlyMask = 2048;

	public const int kNonScreenshotMask = 4096;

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
