using System.Collections;
using UnityEngine;

public class BlackScreen : MonoBehaviour
{
	private IEnumerator Start()
	{
		yield return null;
		GameScope.LoadLevel("Bootstrap");
	}
}
