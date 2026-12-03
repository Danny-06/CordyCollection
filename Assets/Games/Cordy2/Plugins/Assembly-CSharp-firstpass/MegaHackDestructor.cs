using System.Collections.Generic;
using UnityEngine;

public class MegaHackDestructor : ReloadableMonoBehaviour
{
	public bool onlyOnIpad1;

	public Transform[] deleteRoots;

	public Transform[] doNotDeletes;

	public bool deleteOnX = true;

	public bool deleteOnY = true;

	public bool deleteOnZ = true;

	public bool autoDestroyOnAwake;

	public Renderer[] texturesToUnload;

	public Transform[] forceDeletes;

	public Transform[] forceDeletesAllPlatforms;

	private void Awake()
	{
		if (autoDestroyOnAwake)
		{
			DestroyEverything(null);
		}
	}

	public void DestroyEverything(Dispatcher d)
	{
		if (onlyOnIpad1)
		{
			Transform[] array = forceDeletesAllPlatforms;
			foreach (Transform transform in array)
			{
				if ((bool)transform)
				{
					Object.Destroy(transform.gameObject);
				}
			}
			return;
		}
		Renderer[] array2 = texturesToUnload;
		foreach (Renderer renderer in array2)
		{
			if ((bool)renderer && (bool)renderer.sharedMaterial && (bool)renderer.sharedMaterial.mainTexture)
			{
				PortCompat.UnloadAsset(renderer.sharedMaterial.mainTexture);
			}
		}
		Transform[] array3 = forceDeletesAllPlatforms;
		foreach (Transform transform2 in array3)
		{
			if ((bool)transform2)
			{
				Object.Destroy(transform2.gameObject);
			}
		}
		Transform transform3 = base.transform;
		Vector3 position = transform3.position;
		Vector3 right = transform3.right;
		Vector3 up = transform3.up;
		Vector3 forward = transform3.forward;
		List<Transform> list = new List<Transform>();
		Transform[] array4 = deleteRoots;
		foreach (Transform transform4 in array4)
		{
			if (!transform4)
			{
				continue;
			}
			Transform[] componentsInChildren = transform4.GetComponentsInChildren<Transform>(true);
			foreach (Transform transform5 in componentsInChildren)
			{
				Vector3 rhs = transform5.position - position;
				if (((!deleteOnX || !(Vector3.Dot(right, rhs) > 0f)) && (!deleteOnY || !(Vector3.Dot(up, rhs) > 0f)) && (!deleteOnZ || !(Vector3.Dot(forward, rhs) > 0f))) || (transform5.GetComponentsInChildren<Renderer>(true).Length == 0 && transform5.GetComponentsInChildren<Collider>(true).Length == 0) || transform5.name.Contains("(Clone)"))
				{
					continue;
				}
				bool flag = false;
				Transform[] componentsInChildren2 = transform5.GetComponentsInChildren<Transform>(true);
				foreach (Transform transform6 in componentsInChildren2)
				{
					Transform[] array5 = doNotDeletes;
					foreach (Transform transform7 in array5)
					{
						if (transform7 == transform6)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					continue;
				}
				Transform parent = transform5.parent;
				while (parent != null)
				{
					Transform[] array6 = doNotDeletes;
					foreach (Transform transform8 in array6)
					{
						if (transform8 == parent)
						{
							flag = true;
							break;
						}
					}
					parent = parent.parent;
				}
				if (!flag)
				{
					list.Add(transform5);
				}
			}
		}
		bool flag2 = true;
		while (flag2)
		{
			flag2 = false;
			int count = list.Count;
			for (int num3 = 0; num3 < count; num3++)
			{
				Transform transform9 = list[num3];
				if ((bool)transform9 && transform9.childCount == 0)
				{
					flag2 = true;
					Object.Destroy(transform9.gameObject);
					list[num3] = null;
				}
			}
		}
		Transform[] array7 = forceDeletes;
		foreach (Transform transform10 in array7)
		{
			if ((bool)transform10)
			{
				Object.Destroy(transform10.gameObject);
			}
		}
		Object.Destroy(base.gameObject);
	}
}
