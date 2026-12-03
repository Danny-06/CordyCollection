using UnityEngine;

public class MasterTrackDataRef : MonoBehaviour
{
	public MasterTrackData prefab;

	private void Awake()
	{
		if (prefab != null)
		{
			prefab.Awake();
		}
	}
}
