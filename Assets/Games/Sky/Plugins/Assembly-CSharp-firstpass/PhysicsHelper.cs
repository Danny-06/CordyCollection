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
			if (!objectA.active)
			{
				continue;
			}
			Collider[] componentsInChildren2 = objectB.GetComponentsInChildren<Collider>();
			foreach (Collider collider2 in componentsInChildren2)
			{
				if (objectB.active)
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
				result.min = Vector3.Min(result.min, bounds.min);
				result.max = Vector3.Max(result.max, bounds.max);
			}
		}
		return result;
	}

	public static bool Raycast(ref Ray ray, out RaycastHit physXHitInfo, float distance = float.PositiveInfinity, int layerMask = -5)
	{
		return Physics.Raycast(ray, out physXHitInfo, distance, layerMask);
	}
}
