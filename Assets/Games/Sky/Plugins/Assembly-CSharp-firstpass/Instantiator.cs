using System;
using UnityEngine;

public class Instantiator : MonoBehaviour
{
	[Serializable]
	public class SpawnInfo
	{
		public string name;

		public Transform prefab;

		public Vector3 localPosition;

		public Quaternion localRotation = Quaternion.identity;

		public Vector3 localScale = Vector3.one;

		public SpawnInfo[] children;
	}

	public SpawnInfo[] children;

	public bool deleteSelf;

	public bool childrenInheritLayer;

	public bool spreadOverMultipleFrames;

	private int gradualSpawnCount;

	public static bool forceSpread;

	private Transform SpawnPrefab(Transform prefab)
	{
		if (prefab == null)
		{
			return new GameObject().transform;
		}
		return SceneHelper.Duplicate(prefab);
	}

	private Transform Spawn(SpawnInfo info, Transform parent)
	{
		Transform transform = SpawnPrefab(info.prefab);
		transform.parent = parent;
		transform.localPosition = info.localPosition;
		transform.localRotation = info.localRotation;
		transform.localScale = info.localScale;
		if (info.name.Length != 0)
		{
			transform.gameObject.name = info.name;
		}
		else if (info.prefab != null)
		{
			transform.gameObject.name = info.prefab.gameObject.name;
		}
		if (childrenInheritLayer)
		{
			transform.gameObject.layer = base.gameObject.layer;
		}
		SpawnInfo[] array = info.children;
		foreach (SpawnInfo info2 in array)
		{
			Spawn(info2, transform);
		}
		return transform;
	}

	public void SpawnAllOneShot()
	{
		Transform transform = base.transform;
		SpawnInfo[] array = children;
		foreach (SpawnInfo info in array)
		{
			Transform transform2 = Spawn(info, transform);
			if (deleteSelf)
			{
				transform2.parent = transform.parent;
			}
		}
		children = null;
		UnityEngine.Object obj = ((!deleteSelf) ? ((UnityEngine.Object)this) : ((UnityEngine.Object)base.gameObject));
		UnityEngine.Object.Destroy(obj);
	}

	private void Awake()
	{
		if (!spreadOverMultipleFrames || forceSpread)
		{
			SpawnAllOneShot();
		}
	}

	private void Update()
	{
		if (children == null)
		{
			return;
		}
		if (gradualSpawnCount < children.Length)
		{
			Transform transform = base.transform;
			SpawnInfo info = children[gradualSpawnCount];
			Transform transform2 = Spawn(info, transform);
			if (deleteSelf)
			{
				transform2.parent = transform.parent;
			}
			gradualSpawnCount++;
		}
		else
		{
			children = null;
			UnityEngine.Object obj = ((!deleteSelf) ? ((UnityEngine.Object)this) : ((UnityEngine.Object)base.gameObject));
			UnityEngine.Object.Destroy(obj);
		}
	}
}
