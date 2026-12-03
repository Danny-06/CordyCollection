using UnityEngine;

public class TimeScale : ReloadableMonoBehaviour
{
	public float timeScale = 1f;

	private void Start()
	{
	}

	private void Update()
	{
		Time.timeScale = timeScale;
	}
}
