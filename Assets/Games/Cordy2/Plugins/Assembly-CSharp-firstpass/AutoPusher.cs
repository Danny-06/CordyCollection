using UnityEngine;

public class AutoPusher : ReloadableMonoBehaviour
{
	public float force = 10f;

	private Transform root;

	private void Awake()
	{
		root = base.transform;
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!c.isTrigger)
		{
			Rigidbody attachedRigidbody = c.attachedRigidbody;
			if ((bool)attachedRigidbody && !attachedRigidbody.isKinematic)
			{
				Vector3 position = attachedRigidbody.position;
				Vector3 position2 = root.position;
				Vector3 normalized = (position - position2).normalized;
				attachedRigidbody.velocity += normalized * force;
			}
		}
	}

	public void OnBulletEnter(Collider c)
	{
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if ((bool)attachedRigidbody && attachedRigidbody.isKinematic)
		{
			Bullet component = attachedRigidbody.GetComponent<Bullet>();
			if ((bool)component)
			{
				Vector3 position = attachedRigidbody.position;
				Vector3 position2 = root.position;
				Vector3 normalized = (position - position2).normalized;
				component.velocity += normalized * force;
			}
		}
	}
}
