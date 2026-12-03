using System;
using UnityEngine;

[Serializable]
public class IndirectReference
{
	public string key;

	public T Get<T>() where T : UnityEngine.Object
	{
		if (key.Length == 0)
		{
			return (T)null;
		}
		IndirectAssetDatabase inst = IndirectAssetDatabase.Inst;
		UnityEngine.Object obj = inst.Lookup(key);
		if (obj is T)
		{
			return (T)obj;
		}
		Debug.Log(string.Concat(key, " = ", obj, " isn't a ", typeof(T).Name));
		return (T)null;
	}

	public void Set(UnityEngine.Object obj, bool storeInDatabase = true)
	{
	}
}
