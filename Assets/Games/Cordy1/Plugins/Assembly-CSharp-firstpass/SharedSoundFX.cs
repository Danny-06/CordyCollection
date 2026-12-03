using System.Collections.Generic;
using UnityEngine;

public class SharedSoundFX : MonoBehaviour
{
	public enum PlayOrder
	{
		RoundRobin = 0,
		Seesaw = 1,
		Random = 2
	}

	private class SoundsData
	{
		public List<AudioSource> sharedSounds = new List<AudioSource>();

		public int sharedSoundPlayedCount;

		public int sharedSoundsRefcount;
	}

	public GameObject soundsPrefab;

	public PlayOrder playOrder;

	private static Dictionary<GameObject, SoundsData> soundDataMap = new Dictionary<GameObject, SoundsData>();

	private SoundsData mSoundData;

	private void Start()
	{
		if (!soundsPrefab)
		{
			return;
		}
		if (!soundDataMap.ContainsKey(soundsPrefab))
		{
			soundDataMap[soundsPrefab] = new SoundsData();
		}
		mSoundData = soundDataMap[soundsPrefab];
		if (mSoundData.sharedSoundsRefcount == 0)
		{
			GameObject gameObject = SceneHelper.Duplicate(soundsPrefab);
			Component[] componentsInChildren = gameObject.GetComponentsInChildren<AudioSource>();
			mSoundData.sharedSounds.Clear();
			Component[] array = componentsInChildren;
			foreach (Component component in array)
			{
				mSoundData.sharedSounds.Add((AudioSource)component);
			}
		}
		mSoundData.sharedSoundsRefcount++;
	}

	private void OnDestroy()
	{
		if (mSoundData != null)
		{
			mSoundData.sharedSoundsRefcount--;
			if (mSoundData.sharedSoundsRefcount == 0)
			{
				mSoundData.sharedSounds.Clear();
				mSoundData.sharedSoundPlayedCount = 0;
			}
		}
	}

	public void Play(float pitch = 1f)
	{
		if (mSoundData == null)
		{
			return;
		}
		List<AudioSource> sharedSounds = mSoundData.sharedSounds;
		if (sharedSounds.Count <= 0)
		{
			return;
		}
		int num;
		switch (playOrder)
		{
		default:
			num = mSoundData.sharedSoundPlayedCount++ % sharedSounds.Count;
			break;
		case PlayOrder.Seesaw:
		{
			int num2 = sharedSounds.Count * 2 - 2;
			num = mSoundData.sharedSoundPlayedCount++ % num2;
			if (num >= sharedSounds.Count)
			{
				num = num2 - num;
			}
			break;
		}
		case PlayOrder.Random:
			num = Random.Range(0, sharedSounds.Count);
			break;
		}
		AudioSource audioSource = sharedSounds[num];
		if ((bool)audioSource)
		{
			audioSource.pitch *= pitch;
			audioSource.Play();
		}
	}
}
