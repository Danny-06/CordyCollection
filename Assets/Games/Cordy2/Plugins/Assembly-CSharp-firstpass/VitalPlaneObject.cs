using UnityEngine;

public class VitalPlaneObject : ReloadableMonoBehaviour
{
	public float extent = 1f;

	private int index;

	private Transform root;

	private void Start()
	{
		index = PlanarStream.RegisterVitalTransform(base.transform);
		root = base.transform;
	}

	private void Update()
	{
		Vector3 position = root.position;
		PlanarStream.UpdateAllSecondary(index, position, extent);
	}
}
