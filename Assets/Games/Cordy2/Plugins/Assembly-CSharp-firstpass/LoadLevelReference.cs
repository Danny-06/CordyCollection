using System.Collections;
using UnityEngine;

public class LoadLevelReference : Dispatcher
{
	public string levelName;

	public float delay;

	public bool additive = true;

	public bool async = true;

	public event Callback onFinishedLoading;

	private IEnumerator Start()
	{
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		if (levelName.Length != 0)
		{
			if (additive)
			{
				if (async)
				{
					yield return GameScope.LoadLevelAdditiveAsync(levelName);
				}
				else
				{
					GameScope.LoadLevelAdditive(levelName);
				}
			}
			else
			{
				GamePrefs.SaveFinish();
				if (async)
				{
					yield return GameScope.LoadLevelAsync(levelName);
				}
				else
				{
					GameScope.LoadLevel(levelName);
				}
			}
		}
		if (onFinishedLoading != null)
		{
			onFinishedLoading(this);
		}
		Object.Destroy(base.gameObject);
	}
}
