using UnityEngine;

public class Preallocator : MonoBehaviour
{
	public static Preallocator Inst;

	public PreAllocateSet[] preallocate;

	public SoundSet[] soundSets;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		else
		{
			Debug.LogError("There are multiple Preallocator!!!");
		}
	}

	public void Preallocate()
	{
		for (int i = 0; i < preallocate.Length; i++)
		{
			if (preallocate[i].prefab != null)
			{
				for (int j = 0; j < preallocate[i].count; j++)
				{
					SpawnMgr.Inst.PreAllocate(preallocate[i].prefab, true);
				}
			}
		}
		for (int k = 0; k < soundSets.Length; k++)
		{
			if (soundSets[k].audioSource != null && soundSets[k].audioSource != string.Empty)
			{
				Jukebox.Inst.PreloadSFX(soundSets[k].audioSource);
			}
		}
	}
}
