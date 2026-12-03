using UnityEngine;

public class LevelSettings : MonoBehaviour
{
	public TrackerData trackerData;

	public string musicId;

	public static LevelSettings Inst;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	public void Initialize()
	{
		if (trackerData != null)
		{
			SceneMgr.Inst.trackerData = trackerData;
		}
		if (musicId != string.Empty)
		{
			Jukebox.Inst.initialMusic = musicId;
		}
	}
}
