using System.Collections;
using UnityEngine;

public class QuitGame : ReloadableMonoBehaviour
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
		Achievement.Inst.Save(true);
		if (Purchase.Inst != null)
		{
			Purchase.Inst.Save();
		}
		GamePrefs.SaveForce();
		yield break;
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
