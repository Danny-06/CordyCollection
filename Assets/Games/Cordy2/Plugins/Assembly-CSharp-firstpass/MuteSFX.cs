using UnityEngine;

public class MuteSFX : ReloadableMonoBehaviour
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
