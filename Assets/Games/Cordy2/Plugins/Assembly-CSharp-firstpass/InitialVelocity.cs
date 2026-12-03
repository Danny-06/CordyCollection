using UnityEngine;

public class InitialVelocity : ReloadableMonoBehaviour
{
	public Vector3 velocity;

	public Vector3 angularVelocity;

	private void Start()
	{
		Rigidbody rigidbody = base.GetComponent<Rigidbody>();
		if ((bool)rigidbody)
		{
			rigidbody.velocity = velocity;
			rigidbody.angularVelocity = angularVelocity;
		}
	}
}
