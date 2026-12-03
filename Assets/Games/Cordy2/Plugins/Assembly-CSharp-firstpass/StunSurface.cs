using UnityEngine;

[RequireComponent(typeof(StunTrigger))]
public class StunSurface : ReloadableMonoBehaviour
{
	private StunTrigger stunTrigger;

	private void Start()
	{
		stunTrigger = GetComponent<StunTrigger>();
	}

	private void OnCollisionEnter(Collision collision)
	{
		StunTrigger stunTrigger = this.stunTrigger;
		Collider collider = collision.collider;
		bool flag = false;
		ContactPoint[] contacts = collision.contacts;
		foreach (ContactPoint contactPoint in contacts)
		{
			Collider thisCollider = contactPoint.thisCollider;
			if ((bool)thisCollider && !thisCollider.isTrigger)
			{
				flag = true;
				StunTrigger component = thisCollider.GetComponent<StunTrigger>();
				if ((bool)component)
				{
					stunTrigger = component;
				}
				break;
			}
		}
		if (flag && (bool)stunTrigger)
		{
			Rigidbody attachedRigidbody = collider.attachedRigidbody;
			if (!(attachedRigidbody == null) && !attachedRigidbody.isKinematic && !(attachedRigidbody.GetComponent<Cordy>() == null))
			{
				stunTrigger.StunCordy(null);
			}
		}
	}
}
