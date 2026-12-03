using System.Collections.Generic;
using UnityEngine;

public class StaticInstantiator : ReloadableMonoBehaviour
{
	public static Dictionary<string, bool> already;

	public Transform[] prefabs;

	private void Awake()
	{
		if (already == null)
		{
			already = new Dictionary<string, bool>();
		}
		Transform[] array = prefabs;
		foreach (Transform transform in array)
		{
			if ((bool)transform)
			{
				string key = transform.name;
				if (!already.ContainsKey(key))
				{
					already.Add(key, true);
					Transform transform2 = SceneHelper.Duplicate(transform);
					SceneHelper.Immortalize(transform2.gameObject);
				}
			}
		}
		Object.Destroy(base.gameObject);
	}
}
