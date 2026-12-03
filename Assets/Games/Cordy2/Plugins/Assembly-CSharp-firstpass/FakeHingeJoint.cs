using UnityEngine;

public class FakeHingeJoint : ReloadableMonoBehaviour
{
	private Transform root;

	private Quaternion rotation;

	private void Awake()
	{
		root = base.transform;
		rotation = root.rotation;
	}

	private void Update()
	{
		root.rotation = rotation;
	}
}
