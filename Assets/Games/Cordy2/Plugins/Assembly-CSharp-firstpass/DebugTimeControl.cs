using UnityEngine;

public class DebugTimeControl : ReloadableMonoBehaviour
{
	public float timeScale = 1f;

	private void Awake()
	{
		Object.Destroy(this);
	}
}
