using System.Collections;
using UnityEngine;

public class BlackScreen : MonoBehaviour
{
	public Anim prefab;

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
		yield return new WaitForSeconds(0.5f);
		GameScope.LoadLevel("Opening");
	}
}
