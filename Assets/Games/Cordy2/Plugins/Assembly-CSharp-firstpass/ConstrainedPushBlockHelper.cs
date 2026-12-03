using UnityEngine;

public class ConstrainedPushBlockHelper : Dispatcher
{
	public ConstrainedPushBlock owner;

	private void OnCollisionEnter(Collision collision)
	{
		owner.OnChildCollision(collision);
	}

	private void OnTriggerEnter(Collider collider)
	{
		owner.OnChildTrigger(collider);
	}
}
