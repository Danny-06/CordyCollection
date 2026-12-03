using System.Collections;
using UnityEngine;

public class DebugLevelLoader : MonoBehaviour
{
	public float intervalInSec = 5f;

	private IEnumerator Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		while (true)
		{
			yield return new WaitForSeconds(intervalInSec);
			int next = GameScope.LoadedLevel + 1;
			if (next >= GameScope.LevelCount)
			{
				next = 0;
			}
			GameScope.LoadLevel(next);
		}
	}
}
