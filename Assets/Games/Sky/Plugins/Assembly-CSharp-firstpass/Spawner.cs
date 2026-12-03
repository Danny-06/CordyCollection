using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
	public GameObject prefab;

	public int maxObjects = -1;

	public bool destroySpawnedObjectsOnDisable;

	private Transform mRoot;

	private List<GameObject> instantiatedObjects;

	public void Spawn(Dispatcher d)
	{
		if (!base.gameObject.active)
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
		GameObject item = (GameObject)Object.Instantiate(prefab, mRoot.position, mRoot.rotation);
		if (maxObjects >= 0)
		{
			instantiatedObjects.Add(item);
		}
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
