using System.Collections.Generic;
using UnityEngine;

public class ResourceMgr : ReloadableMonoBehaviour
{
	private static ResourceMgr cInst;

	public readonly Dictionary<string, Resource> Registry = new Dictionary<string, Resource>();

	public static ResourceMgr Inst
	{
		get
		{
			if (cInst == null)
			{
				new GameObject("ResourceMgr", typeof(ResourceMgr));
			}
			return cInst;
		}
	}

	public void Register(Resource r)
	{
		if (!Registry.ContainsKey(r.id))
		{
			Registry.Add(r.id, r);
		}
	}

	public Resource Load(string id)
	{
		try
		{
			Resource resource = Registry[id];
			resource.Retain();
			return resource;
		}
		catch
		{
			return null;
		}
	}

	public T Find<T>(string id) where T : Resource
	{
		if (Registry.ContainsKey(id))
		{
			return Registry[id] as T;
		}
		return (T)null;
	}

	private void Awake()
	{
		if (cInst == null)
		{
			cInst = this;
		}
		SceneHelper.Immortalize(base.gameObject);
	}

	private void OnDestroy()
	{
		if (cInst == this)
		{
			cInst = null;
		}
	}

	public T FindAny<T>() where T : Resource
	{
		foreach (Resource value in Registry.Values)
		{
			if (value is T)
			{
				return value as T;
			}
		}
		return (T)null;
	}
}
