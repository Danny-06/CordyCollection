using System.Collections;
using UnityEngine;

public class AutoSaver : ReloadableMonoBehaviour
{
	private static AutoSaver sInst;

	private bool mSaveNow;

	public static int saving;

	public static void SaveNow()
	{
		if (sInst != null)
		{
			sInst.mSaveNow = true;
		}
		else if (Application.loadedLevelName.Contains("evel") || Application.loadedLevelName.Contains("onus") || Application.loadedLevelName.Contains("uzzle"))
		{
			Debug.LogError("Missing Auto Saver");
		}
	}

	private void Awake()
	{
		if (sInst == null)
		{
			sInst = this;
		}
		else
		{
			Debug.LogError("There are multiple AutoSaver Instance!!!");
		}
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		while (true)
		{
			if (mSaveNow)
			{
				mSaveNow = false;
				saving++;
				IEnumerator proc = GamePrefs.SaveAsync();
				while (proc.MoveNext())
				{
					yield return null;
				}
				saving--;
			}
			yield return null;
		}
	}
}
