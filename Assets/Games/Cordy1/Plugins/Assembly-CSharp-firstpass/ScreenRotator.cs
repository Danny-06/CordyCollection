using UnityEngine;

public class ScreenRotator : MonoBehaviour
{
	public static void SetMaterialRotationVectors(Material m, ScreenOrientation orientation)
	{
		m.SetVector("_RotationVector1", new Vector4(1f, 0f, 0f, 0f));
		m.SetVector("_RotationVector2", new Vector4(0f, 1f, 0f, 0f));
	}
}
