using UnityEngine;

public class DeactivateObject : MonoBehaviour
{
	public bool recursive;

	private void Awake()
	{
		Spawnable.RegisterCallbacks(this, OnBeforeWake);
	}

	private void OnBeforeWake(bool firstTime)
	{
		if (recursive)
		{
			base.gameObject.SetActiveRecursively(false);
		}
		else
		{
			base.gameObject.active = false;
		}
	}
}
