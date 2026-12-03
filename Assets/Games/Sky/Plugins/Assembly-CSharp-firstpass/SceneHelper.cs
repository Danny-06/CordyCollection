using UnityEngine;

public static class SceneHelper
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

	public static T SearchUpwardsForHighest<T>(Transform t) where T : Component
	{
		if (t == null)
		{
			return (T)null;
		}
		T val = SearchUpwardsForHighest<T>(t.parent);
		if (val != null)
		{
			return val;
		}
		return t.GetComponent<T>();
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

	public static string GetSearchablePathName(Transform t, Transform root)
	{
		if (t == root || t == null)
		{
			return null;
		}
		string searchablePathName = GetSearchablePathName(t.parent, root);
		if (searchablePathName == null)
		{
			return t.name;
		}
		return searchablePathName + "/" + t.name;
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

	public static T FastGetComponentInChildren<T>(Component c) where T : Component
	{
		T[] componentsInChildren = c.GetComponentsInChildren<T>();
		int num = 0;
		if (num < componentsInChildren.Length)
		{
			return componentsInChildren[num];
		}
		return (T)null;
	}

	public static T FastGetComponentInChildren<T>(GameObject go) where T : Component
	{
		T[] componentsInChildren = go.GetComponentsInChildren<T>();
		int num = 0;
		if (num < componentsInChildren.Length)
		{
			return componentsInChildren[num];
		}
		return (T)null;
	}

	public static void EnableRenderersRecursively(GameObject go, bool on)
	{
		if (go != null)
		{
			Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = on;
			}
		}
	}

	public static void EnableRenderersRecursively(Component c, bool on)
	{
		if (c != null)
		{
			Renderer[] componentsInChildren = c.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = on;
			}
		}
	}

	public static T[] GetComponentsInChildrenIncludingEditorPrefabs<T>(GameObject go) where T : Component
	{
		return go.GetComponentsInChildren<T>();
	}
}
