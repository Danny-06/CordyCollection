using UnityEngine;

public class SceneHelper
{
	public static T SearchUpwardsFor<T>(Transform t) where T : Component
	{
		if (t == null)
		{
			return (T)null;
		}
		T component = t.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		return SearchUpwardsFor<T>(t.parent);
	}

	public static T Find<T>() where T : Object
	{
		return (T)Object.FindObjectOfType(typeof(T));
	}

	public static string FullPathName(Transform t)
	{
		if (t.parent == null)
		{
			return t.name;
		}
		return FullPathName(t.parent) + "." + t.name;
	}

	public static T Duplicate<T>(T prefab) where T : Object
	{
		return Object.Instantiate(prefab) as T;
	}

	public static T Duplicate<T>(T prefab, Vector3 position) where T : Object
	{
		return Object.Instantiate(prefab, position, Quaternion.identity) as T;
	}

	public static T Duplicate<T>(T prefab, Vector3 position, Quaternion rotation) where T : Object
	{
		return Object.Instantiate(prefab, position, rotation) as T;
	}

	public static bool IsObjectStaticallyPlaced(GameObject obj)
	{
		if (!obj)
		{
			return false;
		}
		if (obj.isStatic)
		{
			return true;
		}
		if (obj.tag == "StaticRoot")
		{
			return true;
		}
		Transform parent = obj.transform.parent;
		if (parent == null)
		{
			return false;
		}
		return IsObjectStaticallyPlaced(parent.gameObject);
	}
}
