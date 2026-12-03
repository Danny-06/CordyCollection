using UnityEngine;

public class LockWorldRotationFX : ReloadableMonoBehaviour
{
	private Transform root;

	private Quaternion origRotation;

	private void OnEnable()
	{
		root = base.transform;
		origRotation = root.rotation;
	}

	private void LateUpdate()
	{
		root.rotation = origRotation;
	}

	public void LockRotation(Dispatcher sender)
	{
		base.enabled = true;
	}

	public void UnlockRotation(Dispatcher sender)
	{
		base.enabled = false;
	}
}
