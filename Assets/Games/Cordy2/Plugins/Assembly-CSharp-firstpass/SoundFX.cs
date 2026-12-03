using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundFX : ReloadableMonoBehaviour
{
	private AudioSource mSource;

	public void Play(Dispatcher sender)
	{
		mSource.Play();
	}

	private void Awake()
	{
		mSource = GetComponent<AudioSource>();
	}
}
