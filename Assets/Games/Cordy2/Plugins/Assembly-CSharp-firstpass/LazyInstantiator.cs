using System.Collections.Generic;
using UnityEngine;

public class LazyInstantiator : ReloadableMonoBehaviour
{
	public LazyAsset prefabAsset;

	public bool staticOneShot = true;

	private static Dictionary<string, bool> already;

	public GameObject prefab
	{
		get
		{
			return prefabAsset.GetAsset<GameObject>();
		}
	}

	private void Awake()
	{
		if (staticOneShot)
		{
			if (already == null)
			{
				already = new Dictionary<string, bool>();
			}
			if (already.ContainsKey(prefabAsset.name))
			{
				return;
			}
			already.Add(prefabAsset.name, true);
		}
		Object.Instantiate(prefab);
		Object.Destroy(base.gameObject);
	}
}
