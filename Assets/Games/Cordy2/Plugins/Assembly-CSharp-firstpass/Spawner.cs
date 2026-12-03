using System.Collections.Generic;
using UnityEngine;

public class Spawner : ReloadableMonoBehaviour
{
	public GameObject prefab;

	public int maxObjects = -1;

	public bool destroySpawnedObjectsOnDisable;

	public Transform parent;

	private Transform mRoot;

	private List<GameObject> instantiatedObjects;

	public void Spawn(Dispatcher d)
	{
		if (!this || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (maxObjects >= 0)
		{
			instantiatedObjects.RemoveAll((GameObject x) => x == null);
			if (instantiatedObjects.Count >= maxObjects)
			{
				return;
			}
		}
		GameObject gameObject = (GameObject)Object.Instantiate(prefab, mRoot.position, mRoot.rotation);
		if ((bool)parent)
		{
			gameObject.transform.parent = parent;
		}
		if (maxObjects >= 0)
		{
			instantiatedObjects.Add(gameObject);
		}
	}

	public int GetSpawnObjectCount()
	{
		if (maxObjects >= 0)
		{
			instantiatedObjects.RemoveAll((GameObject x) => x == null);
		}
		return instantiatedObjects.Count;
	}

	private void Start()
	{
		if (maxObjects >= 0)
		{
			instantiatedObjects = new List<GameObject>();
		}
		mRoot = base.transform;
	}

	private void OnDisable()
	{
		if (!destroySpawnedObjectsOnDisable || maxObjects < 0 || instantiatedObjects == null)
		{
			return;
		}
		int count = instantiatedObjects.Count;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = instantiatedObjects[i];
			if (gameObject != null)
			{
				Object.Destroy(gameObject);
			}
		}
		instantiatedObjects.Clear();
	}
}
