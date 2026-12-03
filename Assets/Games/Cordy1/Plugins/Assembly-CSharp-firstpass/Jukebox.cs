using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jukebox : MonoBehaviour
{
	public AudioClip[] clips;

	private static Jukebox sInst;

	private AudioSource mSource;

	private AudioClip mCurrentClip;

	private AudioClip mPrevClip;

	private int mPrevClipTimeSamples;

	private float mPrevClipTime;

	private Dictionary<string, int> mDict;

	private bool musicEnabled = true;

	private bool mCheckIfUnlocked;

	private bool mFading;

	private int mHackResumeTimeSamples;

	public static Jukebox Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool IsMusicEnabled
	{
		get
		{
			return musicEnabled;
		}
	}

	private void Start()
	{
		ScreenEvent.Initialize();
		sInst = this;
		Object.DontDestroyOnLoad(base.gameObject);
		mSource = GetComponent<AudioSource>();
		mCurrentClip = clips[0];
		mSource.clip = mCurrentClip;
		if (musicEnabled)
		{
			mSource.Play();
		}
		LevelDatabase inst = LevelDatabase.Inst;
		mDict = new Dictionary<string, int>();
		for (int i = 0; i < clips.Length; i++)
		{
			mDict.Add(inst.hubData[i].hubLevel, i);
			for (int j = 0; j < inst.hubData[i].innerLevels.Length; j++)
			{
				string key = inst.hubData[i].innerLevels[j];
				LevelData levelData = LevelDatabase.Inst[key];
				int value = i;
				if (levelData != null)
				{
					int hubMusicIndex = levelData.hubMusicIndex;
					if (hubMusicIndex >= 0 && hubMusicIndex < clips.Length)
					{
						value = hubMusicIndex;
					}
				}
				mDict.Add(key, value);
			}
		}
	}

	public void OnLoadedLevel(string name)
	{
		if (mDict.ContainsKey(name))
		{
			int num = mDict[name];
			PlayMusicClip(clips[num]);
		}
	}

	public static void PlayMusic(AudioClip clip, float fadeTime = 2f)
	{
		if (Inst != null)
		{
			Inst.PlayMusicClip(clip, fadeTime);
		}
	}

	public static void StopMusic(float fadeTime = 2f)
	{
		if (Inst != null)
		{
			Inst.StopMusicClip(fadeTime);
		}
	}

	public void PlayMusicClip(AudioClip clip, float fadeTime = 2f)
	{
		if (clip == null)
		{
			if (mDict.ContainsKey(MetagameHelper.loadedLevelName))
			{
				clip = clips[mDict[MetagameHelper.loadedLevelName]];
			}
			else
			{
				LevelData nextLevelData = LevelDatabase.GetNextLevelData();
				if (nextLevelData != null && mDict.ContainsKey(nextLevelData.levelName))
				{
					clip = clips[mDict[nextLevelData.levelName]];
				}
			}
		}
		if (clip != mCurrentClip)
		{
			StartCoroutine(DoSwitchToMusic(clip, fadeTime));
		}
		else if (musicEnabled && !mSource.isPlaying)
		{
			mSource.Play();
		}
	}

	public void StopMusicClip(float fadeTime = 2f)
	{
		AudioClip audioClip = null;
		if (audioClip != mCurrentClip)
		{
			StartCoroutine(DoSwitchToMusic(audioClip, fadeTime));
		}
	}

	private IEnumerator DoSwitchToMusic(AudioClip clip, float fadeTime)
	{
		int resumeAt = mPrevClipTimeSamples;
		float resumeAtTime = mPrevClipTime;
		bool resume = clip == mPrevClip;
		mPrevClip = mCurrentClip;
		mPrevClipTimeSamples = mSource.timeSamples;
		mPrevClipTime = mSource.time;
		mCurrentClip = clip;
		while (mFading)
		{
			yield return null;
		}
		if (mCurrentClip != clip)
		{
			yield break;
		}
		if (mSource.isPlaying)
		{
			float initialVolume = mSource.volume;
			float t = 0f;
			mFading = true;
			while (t < fadeTime)
			{
				t += RealTime.DeltaTime;
				mSource.volume = Mathf.Lerp(initialVolume, 0f, t / fadeTime);
				yield return null;
			}
			mFading = false;
			mSource.Stop();
			mSource.volume = initialVolume;
			yield return null;
		}
		if (mCurrentClip != clip)
		{
			yield break;
		}
		mSource.clip = mCurrentClip;
		if (!musicEnabled || !(mCurrentClip != null))
		{
			yield break;
		}
		mSource.Play();
		if (!resume)
		{
			yield break;
		}
		mSource.timeSamples = resumeAt;
		if (resumeAtTime > fadeTime)
		{
			float finalVolume = mSource.volume;
			float t2 = 0f;
			mFading = true;
			while (t2 < fadeTime)
			{
				t2 += RealTime.DeltaTime;
				mSource.volume = Mathf.Lerp(0f, finalVolume, t2 / fadeTime);
				yield return null;
			}
			mFading = false;
			mSource.volume = finalVolume;
		}
	}

	public void DisableMusic()
	{
		musicEnabled = false;
		if ((bool)mSource && mSource.isPlaying)
		{
			mSource.Pause();
		}
	}

	public void EnableMusic()
	{
		musicEnabled = true;
		if ((bool)mSource && !mSource.isPlaying)
		{
			mSource.Play();
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			return;
		}
		if (ScreenEvent.GetPhoneLocked() == 1)
		{
			if (mSource != null && musicEnabled)
			{
				if (mSource.isPlaying)
				{
					mHackResumeTimeSamples = mSource.timeSamples;
				}
				else
				{
					mHackResumeTimeSamples = 0;
				}
				mSource.Stop();
				mCheckIfUnlocked = true;
			}
		}
		else if (mSource != null && musicEnabled)
		{
			if (mSource.isPlaying)
			{
				mHackResumeTimeSamples = mSource.timeSamples;
			}
			else
			{
				mHackResumeTimeSamples = 0;
			}
			mSource.Stop();
			mSource.clip = mCurrentClip;
			mSource.Play();
			mSource.timeSamples = mHackResumeTimeSamples;
		}
	}

	private void Update()
	{
		if (mCheckIfUnlocked && (ScreenEvent.GetPhoneLocked() == 2 || (Cordy.Inst != null && Cordy.Inst.inputDirection != Cordy.InputDirection.None)))
		{
			mSource.clip = mCurrentClip;
			mSource.Play();
			mSource.timeSamples = mHackResumeTimeSamples;
			mCheckIfUnlocked = false;
		}
	}
}
