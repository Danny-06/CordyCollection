using UnityEngine;

public class DebugTimeControl : MonoBehaviour
{
	public float timeScale = 1f;

	private void Awake()
	{
		Object.Destroy(this);
	}
}
