using UnityEngine;

public class PhysicsHelper
{
	public static int kNoCollisionsLayer = 8;

	public static int kNoCollisionsMask = 256;

	public static float FixedTimeRatio
	{
		get
		{
			return Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
		}
	}

	public static void DisableCollisionsBetweenObjects(GameObject objectA, GameObject objectB, bool disable)
	{
		Collider[] componentsInChildren = objectA.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			if (!objectA.activeInHierarchy)
			{
				continue;
			}
			Collider[] componentsInChildren2 = objectB.GetComponentsInChildren<Collider>();
			foreach (Collider collider2 in componentsInChildren2)
			{
				if (objectB.activeInHierarchy)
				{
					Physics.IgnoreCollision(collider, collider2, disable);
				}
			}
		}
	}

	public static Bounds GetColliderBounds(GameObject obj)
	{
		Bounds result = new Bounds(Vector3.zero, Vector3.zero);
		bool flag = false;
		Collider[] componentsInChildren = obj.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			Bounds bounds = collider.bounds;
			if (!flag)
			{
				flag = true;
				result = bounds;
			}
			else
			{
				result.SetMinMax(Vector3.Min(result.min, bounds.min), Vector3.Max(result.max, bounds.max));
			}
		}
		return result;
	}

	public static bool Raycast(ref Ray ray, out RaycastHit hitInfo, float distance = float.PositiveInfinity, int layerMask = -5)
	{
		return Physics.Raycast(ray, out hitInfo, distance, layerMask);
	}

	public static Bounds GetSimpleColliderLocalBounds(Collider c)
	{
		CapsuleCollider capsuleCollider = c as CapsuleCollider;
		if (capsuleCollider != null)
		{
			float num = capsuleCollider.radius * 2f;
			return new Bounds(capsuleCollider.center, new Vector3(num, capsuleCollider.height, num));
		}
		SphereCollider sphereCollider = c as SphereCollider;
		if (sphereCollider != null)
		{
			float num2 = sphereCollider.radius * 2f;
			return new Bounds(sphereCollider.center, new Vector3(num2, num2, num2));
		}
		BoxCollider boxCollider = c as BoxCollider;
		if (boxCollider != null)
		{
			return new Bounds(boxCollider.center, boxCollider.size);
		}
		return new Bounds(Vector3.zero, Vector3.one);
	}
}
