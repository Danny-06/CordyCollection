using UnityEngine;

public class CenterOfMass : MonoBehaviour
{
	public bool overrideCenterOfMass = true;

	public Transform center;

	public Vector3 offset = Vector3.zero;

	private Vector3 GetNewCenterOfMass()
	{
		Vector3 result = offset;
		if ((bool)center)
		{
			result += base.transform.InverseTransformPoint(center.position);
		}
		return result;
	}

	private void Start()
	{
		if (overrideCenterOfMass)
		{
			Rigidbody rigidbody = base.transform.GetComponent<Rigidbody>();
			if (rigidbody == null)
			{
				rigidbody = base.transform.GetComponentInChildren<Rigidbody>();
			}
			if (rigidbody != null)
			{
				rigidbody.centerOfMass = GetNewCenterOfMass();
			}
		}
	}
}
