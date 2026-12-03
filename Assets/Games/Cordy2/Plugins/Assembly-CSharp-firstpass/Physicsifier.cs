using UnityEngine;

public class Physicsifier : ReloadableMonoBehaviour
{
	public float mass = 0.25f;

	public Vector3 initialVelocity = Vector3.zero;

	public Vector3 initialSpinVelocity = Vector3.zero;

	public bool constrainToPlane = true;

	public bool addSphereCollider = true;

	public float radius = 0.5f;

	public float bounciness = 0.5f;

	public float angularDrag = 0.05f;

	private bool added;

	public void Physicsify(Dispatcher sender)
	{
		if (!added)
		{
			AddRigidbody();
		}
	}

	private void AddRigidbody()
	{
		Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
		rigidbody.mass = mass;
		rigidbody.angularDrag = angularDrag;
		if (constrainToPlane)
		{
			rigidbody.constraints = (RigidbodyConstraints)56;
		}
		rigidbody.velocity = initialVelocity;
		rigidbody.angularVelocity = initialSpinVelocity;
		if (addSphereCollider)
		{
			SphereCollider sphereCollider = base.gameObject.AddComponent<SphereCollider>();
			sphereCollider.material.bounceCombine = PhysicMaterialCombine.Maximum;
			sphereCollider.material.bounciness = bounciness;
			sphereCollider.radius = radius;
		}
		PlanarStream.DisableAutomaticDespawn(base.transform);
		added = true;
	}
}
