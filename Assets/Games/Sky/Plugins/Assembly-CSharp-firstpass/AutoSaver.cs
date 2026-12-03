using System.Collections;
using UnityEngine;

public class AutoSaver : MonoBehaviour
{
	public float interval = 30f;

	private static AutoSaver sInst;

	private bool mSaveNow;

	public static void SaveNow()
	{
		if (sInst != null)
		{
			sInst.mSaveNow = true;
		}
		else if (Application.loadedLevelName != "Opening" && Application.loadedLevelName != "ending")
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
		StartCoroutine(DoStart());
	}

	private IEnumerator DoStart()
	{
		float time = 0f;
		while (true)
		{
			if (mSaveNow || time >= interval)
			{
				mSaveNow = false;
				time = 0f;
				IEnumerator proc = GamePrefs.SaveAsync();
				while (proc.MoveNext())
				{
					yield return null;
				}
			}
			yield return null;
			time += Time.deltaTime;
		}
	}
}
