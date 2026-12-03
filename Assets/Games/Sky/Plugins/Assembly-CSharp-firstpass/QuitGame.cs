using System.Collections;
using UnityEngine;

public class QuitGame : MonoBehaviour
{
	public static IEnumerator Quit()
	{
		IEnumerator proc = SaveProgress();
		while (proc.MoveNext())
		{
			yield return null;
		}
		GameScope.Quit();
	}

	// Cordy Collection: leaving for the game selection saves what the game's own Quit saves.
	[CordyCollection.GameExit]
	private static void SaveOnLeave()
	{
		IEnumerator proc = SaveProgress();
		while (proc.MoveNext())
		{
		}
	}

	private static IEnumerator SaveProgress()
	{
		Achievement.Inst.Save();
		if (ResumeData.Inst != null)
		{
			ResumeData.Inst.Save();
		}
		if (Purchase.Inst != null)
		{
			Purchase.Inst.Save();
		}
		GamePrefs.SaveForce();
		if (Analytics.InstExists)
		{
			IEnumerator proc = Analytics.Inst.Stop();
			while (proc.MoveNext())
			{
				yield return null;
			}
		}
	}

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
	}

	private IEnumerator OnApplicationPause(bool pause)
	{
		if (pause)
		{
			IEnumerator proc = SaveProgress();
			while (proc.MoveNext())
			{
				yield return null;
			}
		}
	}
}
