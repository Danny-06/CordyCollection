using System;
using UnityEngine;

public class LiveOpsPrefab : ReloadableMonoBehaviour
{
	[Serializable]
	public class SpawnInfo
	{
		public string eventName;

		public Transform prefab;

		public Vector3 localPosition;

		public Quaternion localRotation = Quaternion.identity;

		public Vector3 localScale = Vector3.one;
	}

	public SpawnInfo[] options;

	public int maxSpawn = 1;

	public bool activateInsteadOfSpawning;

	public bool deleteSelf;

	public bool inheritLayer;

	private Transform Spawn(SpawnInfo info, Transform parent)
	{
		Transform transform;
		if (info.prefab != null)
		{
			if (activateInsteadOfSpawning)
			{
				transform = info.prefab;
				info.prefab.gameObject.SetActive(true);
			}
			else
			{
				transform = SceneHelper.Duplicate(info.prefab);
			}
		}
		else
		{
			transform = new GameObject().transform;
		}
		transform.parent = parent;
		transform.localPosition = info.localPosition;
		transform.localRotation = info.localRotation;
		transform.localScale = info.localScale;
		if (inheritLayer)
		{
			LayerHelper.SetLayerRecursively(transform, base.gameObject.layer);
		}
		return transform;
	}

	private void Start()
	{
		Transform transform = base.transform;
		int num = 0;
		for (int i = 0; i < 2; i++)
		{
			SpawnInfo[] array = options;
			foreach (SpawnInfo spawnInfo in array)
			{
				string eventName = spawnInfo.eventName;
				bool flag = eventName == null || eventName.Length == 0 || eventName.ToLower() == "default" || eventName.ToLower() == "global" || eventName.ToLower() == "fallback";
				if ((i != 0 || (!flag && LiveOps.CheckMisc(spawnInfo.eventName))) && (i != 1 || flag))
				{
					Transform transform2 = Spawn(spawnInfo, transform);
					if (deleteSelf)
					{
						transform2.parent = transform.parent;
					}
					num++;
					if (num >= maxSpawn)
					{
						i = 2;
						break;
					}
				}
			}
		}
		options = null;
		UnityEngine.Object obj = ((!deleteSelf) ? ((UnityEngine.Object)this) : ((UnityEngine.Object)base.gameObject));
		UnityEngine.Object.Destroy(obj);
	}
}
