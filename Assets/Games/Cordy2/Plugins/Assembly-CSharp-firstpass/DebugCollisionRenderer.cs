using UnityEngine;

[ExecuteInEditMode]
public class DebugCollisionRenderer : ReloadableMonoBehaviour
{
	public bool renderOnlyWhenSelected;

	public float enlargeFactor = 1.01f;

	public float solidOpacity = 0.45f;

	public float triggerOpacity = 0.25f;
}
