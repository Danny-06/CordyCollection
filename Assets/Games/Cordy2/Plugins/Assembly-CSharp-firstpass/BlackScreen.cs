using System.Collections;
using UnityEngine;

public class BlackScreen : ReloadableMonoBehaviour
{
	public string nextSceneName = "PreOpening";

	public Anim prefab;

	public GameObject activateAtEnd;

	private IEnumerator Start()
	{
		Anim logo = Object.Instantiate(prefab) as Anim;
		logo.EnableRendering(false);
		logo.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		logo.EnableRendering(true);
		while (!logo.AtEnd)
		{
			yield return null;
		}
		for (int i = 0; i < 3; i++)
		{
			yield return null;
		}
		if ((bool)activateAtEnd)
		{
			activateAtEnd.SetActive(true);
		}
		GameScope.LoadLevel(nextSceneName);
	}
}
