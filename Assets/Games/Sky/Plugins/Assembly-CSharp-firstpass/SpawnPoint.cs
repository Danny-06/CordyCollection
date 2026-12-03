using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
	private void Awake()
	{
		base.gameObject.tag = "SpawnPoint";
	}
}
