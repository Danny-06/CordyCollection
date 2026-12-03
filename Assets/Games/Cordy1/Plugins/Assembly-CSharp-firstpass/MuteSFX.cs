using UnityEngine;

public class MuteSFX : MonoBehaviour
{
	private void Start()
	{
		AudioListener.volume = 0f;
	}

	private void OnDisable()
	{
		AudioListener.volume = PortCompat.MasterVolume;
	}
}
