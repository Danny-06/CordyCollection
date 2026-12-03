using UnityEngine;

public class JukeboxSoundFX : ReloadableMonoBehaviour
{
	public string soundName;

	public float pitch = 1f;

	public float loopingVolume = 1f;

	public float musicFadeTime = 1.2f;

	public bool playSfxOnEnable;

	public bool playSfxOnCreate;

	public bool playSfxOnDestroy;

	private int disabledFrame = int.MaxValue;

	public void PlaySFX(Dispatcher sender)
	{
		Jukebox.Inst.PlaySFX(soundName, pitch);
	}

	public void StopSFX(Dispatcher sender)
	{
		Jukebox.Inst.FadeOutSFX(soundName, 0.25f);
	}

	public void PlayMusic(Dispatcher sender)
	{
		if (soundName.Length != 0)
		{
			Jukebox.Inst.PlayMusic(soundName, musicFadeTime);
		}
		else
		{
			Jukebox.Inst.PlayNoMusic(musicFadeTime);
		}
	}

	public void PlaySFXLoop(Dispatcher sender)
	{
		Jukebox.Inst.PlaySFXLoop(soundName, loopingVolume, pitch);
	}

	private void Start()
	{
		if (playSfxOnCreate)
		{
			PlaySFX(null);
		}
	}

	private void OnApplicationQuit()
	{
		playSfxOnDestroy = false;
		playSfxOnCreate = false;
	}

	private void OnDestroy()
	{
		if (playSfxOnDestroy && Time.frameCount <= disabledFrame)
		{
			PlaySFX(null);
		}
	}

	private void OnEnable()
	{
		if (playSfxOnEnable)
		{
			PlaySFX(null);
		}
		disabledFrame = int.MaxValue;
	}

	private void OnDisable()
	{
		disabledFrame = Time.frameCount;
	}
}
