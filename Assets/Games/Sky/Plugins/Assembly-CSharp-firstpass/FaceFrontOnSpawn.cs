using UnityEngine;

public class FaceFrontOnSpawn : MonoBehaviour
{
	private Transform root;

	private void Awake()
	{
		root = base.transform;
		Spawnable.RegisterCallbacks(this, null, OnAfterWake);
	}

	private void OnAfterWake(bool isFirstTime)
	{
		root.forward = Vector3.forward;
	}
}
