using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Jukebox : ReloadableMonoBehaviour
{
	[Serializable]
	public class SoundEffect
	{
		public string id;

		public AudioClip clip;

		public float volumeAdjust;

		public int repeatCount;

		public int priority;
	}

	[Serializable]
	public class Music
	{
		public string id;

		public AudioClip clip;

		public float volumeAdjust;
	}

	private class AudioData
	{
		private SoundEffect sfx;

		private AudioSource[] sources;

		private int nextToPlay;

		public AudioData(SoundEffect sfx)
		{
			this.sfx = sfx;
			sources = new AudioSource[MathUtil.Max(sfx.repeatCount, 0) + 1];
			for (int i = 0; i < sources.Length; i++)
			{
				GameObject gameObject = new GameObject(sfx.clip.name + "_" + i, typeof(AudioSource));
				gameObject.transform.parent = Inst.transform;
				sources[i] = gameObject.GetComponent<AudioSource>();
				sources[i].clip = sfx.clip;
				sources[i].volume = 1f + sfx.volumeAdjust;
				sources[i].priority = MathUtil.Clamp(128 - sfx.priority, 0, 255);
				sources[i].playOnAwake = false;
			}
			nextToPlay = 0;
		}

		public SoundEffect GetSFX()
		{
			return sfx;
		}

		public void Preload()
		{
			AudioSource audioSource = sources[0];
			if (!audioSource.isPlaying)
			{
				audioSource.PlayOneShot(audioSource.clip, 0f);
				audioSource.Stop();
			}
		}

		public AudioSource Play(float pitch)
		{
			AudioSource audioSource = sources[nextToPlay];
			if (audioSource.isPlaying)
			{
				audioSource.timeSamples = ((!(pitch > 0f)) ? audioSource.clip.samples : 0);
			}
			else
			{
				audioSource.Play();
				if (pitch < 0f)
				{
					UpdateMgr.Inst.StartSequence(null, DoReverseSFX(audioSource), SequenceType.RealTime, true);
				}
			}
			audioSource.pitch = pitch;
			nextToPlay++;
			if (nextToPlay == sources.Length)
			{
				nextToPlay = 0;
			}
			return audioSource;
		}

		private IEnumerator DoReverseSFX(AudioSource source)
		{
			if (!source.loop)
			{
				source.loop = true;
				do
				{
					yield return null;
				}
				while (source.timeSamples == 0);
				source.loop = false;
			}
		}

		public AudioSource PlayLoop(float fVolume, float fPitch)
		{
			AudioSource audioSource = sources[nextToPlay];
			if (!audioSource.isPlaying)
			{
				float volume = audioSource.volume;
				audioSource.volume = fVolume;
				audioSource.pitch = fPitch;
				audioSource.Play();
				nextToPlay++;
				if (nextToPlay == sources.Length)
				{
					nextToPlay = 0;
				}
				audioSource.volume = volume;
				return audioSource;
			}
			return null;
		}

		public void FadeOutSFX(float fadeSeconds)
		{
			AudioSource[] array = sources;
			foreach (AudioSource audioSource in array)
			{
				if (audioSource.isPlaying)
				{
					UpdateMgr.Inst.StartSequence(null, DoFadeOutSFX(audioSource, fadeSeconds), SequenceType.RealTime, true);
				}
			}
		}

		private IEnumerator DoFadeOutSFX(AudioSource source, float fadeSeconds)
		{
			float origVolume = source.volume;
			float invFadeSeconds = 1f / fadeSeconds;
			for (float t = 0f; t < fadeSeconds; t += RealTime.DeltaTime)
			{
				if (!source.isPlaying)
				{
					break;
				}
				source.volume = origVolume * (fadeSeconds - t) * invFadeSeconds;
				yield return null;
			}
			source.Stop();
			source.volume = origVolume;
		}
	}

	public const float kDefaultMusicBlendTime = 1.2f;

	public bool isMaster;

	public bool mute;

	public SoundEffect[] sfx;

	public Music[] music;

	public string initialMusic = "default";

	public string introSFX = string.Empty;

	private static Jukebox sInst;

	private Dictionary<string, AudioData> mIdToData;

	private Dictionary<string, Music> mIdToMusic;

	private int mMuteCount;

	private int mMuteSfxCount;

	private AudioSource mMusicSource;

	private Music mOnDeck;

	private float mOnDeckSeconds;

	private string mLastPlayedMusic;

	private int mPauseSFX;

	private bool mIsIPodMusicPlaying;

	public bool testIPodMusicOn;

	private bool mBlendingMusic;

	public static Jukebox Inst
	{
		get
		{
			if (sInst == null)
			{
				GameObject gameObject = new GameObject("Empty_Jukebox");
				sInst = gameObject.AddComponent<Jukebox>();
			}
			return sInst;
		}
	}

	public string LastPlayedMusic
	{
		get
		{
			return mLastPlayedMusic;
		}
	}

	public bool IsMusicEnabled
	{
		get
		{
			return Options.Inst.musicOn;
		}
	}

	public bool IsIPodMusicPlaying()
	{
		return false;
	}

	private bool _IsIPodMusicPlaying()
	{
		return false;
	}

	public void PauseSFX(bool pause)
	{
		if (pause)
		{
			mPauseSFX++;
			return;
		}
		mPauseSFX--;
		if (mPauseSFX < 0)
		{
			Debug.LogError("juke box pause count mismatch!!!");
		}
	}

	private void Awake()
	{
		if (sInst == null && !isMaster)
		{
			sInst = this;
		}
	}

	private void Start()
	{
		mIsIPodMusicPlaying = _IsIPodMusicPlaying();
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	public void Initialize()
	{
		if (mIdToData == null)
		{
			mIdToData = new Dictionary<string, AudioData>();
			if (sfx != null)
			{
				for (int i = 0; i < sfx.Length; i++)
				{
					if (sfx[i].clip != null)
					{
						if (!mIdToData.ContainsKey(sfx[i].id))
						{
							mIdToData.Add(sfx[i].id, new AudioData(sfx[i]));
						}
						else
						{
							Debug.LogWarning("duplicate sound ID in jukebox! " + sfx[i].id);
						}
					}
				}
			}
			mIdToMusic = new Dictionary<string, Music>();
			mMusicSource = GetComponent<AudioSource>();
			if (music != null)
			{
				for (int j = 0; j < music.Length; j++)
				{
					if (music[j].clip != null)
					{
						if (!mIdToMusic.ContainsKey(music[j].id))
						{
							mIdToMusic.Add(music[j].id, music[j]);
						}
						else
						{
							Debug.LogWarning("duplicate music ID in jukebox! " + music[j].id);
						}
					}
				}
			}
		}
		string key = initialMusic;
		if (mIdToMusic.ContainsKey(key))
		{
			PlayMusic(key);
		}
		SystemPause inst = SystemPause.Inst;
		inst.onPause = (Delegates.Action<bool>)Delegate.Combine(inst.onPause, new Delegates.Action<bool>(Mute));
	}

	public void PreloadSFX(string key)
	{
		if (mIdToData.ContainsKey(key))
		{
			mIdToData[key].Preload();
		}
	}

	public void Mute(bool flag = true)
	{
		if (flag)
		{
			if (mMuteCount == 0)
			{
				AudioListener.volume = 0f;
			}
			mMuteCount++;
		}
		else if (mMuteCount > 0)
		{
			mMuteCount--;
			if (mMuteCount == 0)
			{
				AudioListener.volume = PortCompat.MasterVolume;
			}
		}
	}

	public void MuteSFXOnly(bool flag = true)
	{
		if (flag)
		{
			mMuteSfxCount++;
		}
		else if (mMuteSfxCount > 0)
		{
			mMuteSfxCount--;
		}
	}

	public AudioSource PlaySFX(string name, float pitch = 1f)
	{
		if (mPauseSFX > 0)
		{
			return null;
		}
		if ((Options.Inst != null && !Options.Inst.soundOn) || mMuteSfxCount != 0)
		{
			return null;
		}
		if (mIdToData == null)
		{
			return null;
		}
		if (mIdToData.ContainsKey(name))
		{
			return mIdToData[name].Play(pitch);
		}
		return null;
	}

	public AudioSource PlaySFXLoop(string name, float fVolume = 1f, float fPitch = 1f)
	{
		if (mPauseSFX > 0)
		{
			return null;
		}
		if ((Options.Inst != null && !Options.Inst.soundOn) || mMuteSfxCount != 0 || PauseManager.Inst.IsPaused())
		{
			return null;
		}
		if (mIdToData == null)
		{
			return null;
		}
		if (mIdToData.ContainsKey(name))
		{
			return mIdToData[name].PlayLoop(fVolume, fPitch);
		}
		return null;
	}

	public AudioSource FadeOutSFX(string name, float fadeSeconds = 1f)
	{
		if (mIdToData != null && mIdToData.ContainsKey(name))
		{
			mIdToData[name].FadeOutSFX(fadeSeconds);
		}
		return null;
	}

	public AudioSource PlayLevelIntro()
	{
		if ((Options.Inst != null && !Options.Inst.soundOn) || mMuteSfxCount != 0)
		{
			return null;
		}
		if (mIdToData == null)
		{
			return null;
		}
		if (mIdToData.ContainsKey(introSFX))
		{
			return mIdToData[introSFX].Play(1f);
		}
		return null;
	}

	public bool IsMusicPlaying()
	{
		return mMusicSource != null && mMusicSource.isPlaying;
	}

	public void PlayLastAttemptedMusic()
	{
		if (!IsMusicPlaying())
		{
			PlayMusic(mLastPlayedMusic);
		}
	}

	public void PlayMusic(string name, float fadeSeconds = 1.2f)
	{
		if (mIdToData == null)
		{
			return;
		}
		if (name == "ingame")
		{
			name = initialMusic;
		}
		mLastPlayedMusic = name;
		if (Options.Inst != null && !Options.Inst.musicOn)
		{
			return;
		}
		bool isPlaying = mMusicSource.isPlaying;
		if (!isPlaying)
		{
			fadeSeconds = 0f;
		}
		if (!isPlaying)
		{
			mMusicSource.Play();
		}
		if (name != null && name.Length != 0 && !mIdToMusic.ContainsKey(name))
		{
			return;
		}
		if (name.Length == 0)
		{
			UpdateMgr.Inst.StartSequence(null, BlendMusicTo(null, fadeSeconds), SequenceType.RealTime, true);
			return;
		}
		Music music = mIdToMusic[name];
		if (music.clip != mMusicSource.clip)
		{
			if (mBlendingMusic)
			{
				mOnDeck = music;
				mOnDeckSeconds = fadeSeconds;
			}
			else
			{
				UpdateMgr.Inst.StartSequence(null, BlendMusicTo(music, fadeSeconds), SequenceType.RealTime, true);
			}
		}
	}

	public void PauseMusic(bool bPause = true)
	{
		if (!(mMusicSource == null))
		{
			if (bPause)
			{
				mMusicSource.Pause();
			}
			else if (Options.Inst.musicOn && !mIsIPodMusicPlaying)
			{
				mMusicSource.Play();
			}
		}
	}

	public void PlayNoMusic(float fadeSeconds = 1.2f)
	{
		PlayMusic(string.Empty, fadeSeconds);
	}

	public AudioSource GetCurrentMusic()
	{
		return mMusicSource;
	}

	private IEnumerator BlendMusicTo(Music m, float fadeSeconds)
	{
		mBlendingMusic = true;
		float v = mMusicSource.volume;
		float invHalfFadeDuration = 1f / (0.5f * fadeSeconds);
		for (float t = 0f; t < 1f; t += RealTime.DeltaTime * invHalfFadeDuration)
		{
			mMusicSource.volume = MathUtil.Lerp(v, 0f, t);
			yield return null;
		}
		mMusicSource.Stop();
		if (mOnDeck != null)
		{
			mMusicSource.clip = mOnDeck.clip;
			m = mOnDeck;
			mOnDeck = null;
		}
		else if (m != null)
		{
			mMusicSource.clip = m.clip;
		}
		else
		{
			mMusicSource.clip = null;
		}
		if (mMusicSource.clip != null)
		{
			mMusicSource.Play();
			v = 1f + m.volumeAdjust;
			for (float t2 = 0f; t2 < 1f; t2 += RealTime.DeltaTime * invHalfFadeDuration)
			{
				mMusicSource.volume = MathUtil.Lerp(0f, v, t2);
				yield return null;
			}
			mMusicSource.volume = v;
			mBlendingMusic = false;
			if (mOnDeck != null)
			{
				Music newm = mOnDeck;
				mOnDeck = null;
				UpdateMgr.Inst.StartSequence(null, BlendMusicTo(newm, mOnDeckSeconds));
			}
		}
		else
		{
			mBlendingMusic = false;
		}
	}

	public void PlayMusicClip(AudioClip clip, float fadeSeconds = 1.2f)
	{
		Music[] array = this.music;
		foreach (Music music in array)
		{
			if (music.clip == clip)
			{
				PlayMusic(music.id, fadeSeconds);
				return;
			}
		}
		Music music2 = new Music();
		music2.id = clip.ToString();
		music2.clip = clip;
		music2.volumeAdjust = 1f;
		Music music3 = music2;
		mIdToMusic[music3.id] = music3;
		PlayMusic(music3.id);
	}
}
