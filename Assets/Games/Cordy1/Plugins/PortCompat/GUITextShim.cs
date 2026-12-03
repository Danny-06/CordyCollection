using UnityEngine;

// Added during the port. Unity removed its old GUIText component. A few leftover debug scripts
// (LogToScreen, TouchCount, FPS, GenCubes) still mention it; none of them is used by any scene or prefab.
// This stand-in keeps them compiling. It holds the text but draws nothing.
public class GUIText : MonoBehaviour
{
	public string text = string.Empty;

	private Material mMaterial;

	public Material material
	{
		get
		{
			if (mMaterial == null)
			{
				mMaterial = new Material(GameScope.FindShader("Hidden/Internal-Colored"));
			}
			return mMaterial;
		}
	}
}
