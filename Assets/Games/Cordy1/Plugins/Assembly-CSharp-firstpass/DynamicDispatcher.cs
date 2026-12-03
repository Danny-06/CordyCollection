using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public abstract class DynamicDispatcher : Dispatcher
{
	private Dictionary<string, Callback> mRegistry;

	public abstract IEnumerable<string> ListDynamicEvents();

	public void Subscribe(string key, Callback val)
	{
		if (!mRegistry.ContainsKey(key))
		{
			mRegistry.Add(key, val);
			return;
		}
		Dictionary<string, Callback> dictionary2;
		Dictionary<string, Callback> dictionary = (dictionary2 = mRegistry);
		string key3;
		string key2 = (key3 = key);
		Callback a = dictionary2[key3];
		dictionary[key2] = (Callback)Delegate.Combine(a, val);
	}

	public void Unsubscribe(string key, Callback val)
	{
		if (mRegistry.ContainsKey(key))
		{
			Dictionary<string, Callback> dictionary2;
			Dictionary<string, Callback> dictionary = (dictionary2 = mRegistry);
			string key3;
			string key2 = (key3 = key);
			Callback source = dictionary2[key3];
			dictionary[key2] = (Callback)Delegate.Remove(source, val);
			if (mRegistry[key] == null)
			{
				mRegistry.Remove(key);
			}
		}
	}

	public void UnsubscribeAll(string key)
	{
		mRegistry.Remove(key);
	}

	public void Raise(string key)
	{
		if (mRegistry.ContainsKey(key))
		{
			mRegistry[key](this);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mRegistry = new Dictionary<string, Callback>();
		Type[] types = new Type[1] { typeof(Dispatcher) };
		if (defaultEvents == null || defaultEvents.Length <= 0)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(ListDynamicEvents());
		Event[] array = defaultEvents;
		foreach (Event obj in array)
		{
			if (!hashSet.Contains(obj.name))
			{
				continue;
			}
			MonoBehaviour[] components = obj.target.GetComponents<MonoBehaviour>();
			foreach (MonoBehaviour monoBehaviour in components)
			{
				MethodInfo method = monoBehaviour.GetType().GetMethod(obj.actionName, types);
				if (method != null)
				{
					Callback callback;
					try
					{
						callback = Delegate.CreateDelegate(typeof(Callback), monoBehaviour, method) as Callback;
					}
					catch
					{
						continue;
					}
					if (!mRegistry.ContainsKey(obj.name))
					{
						mRegistry.Add(obj.name, callback);
						continue;
					}
					Dictionary<string, Callback> dictionary2;
					Dictionary<string, Callback> dictionary = (dictionary2 = mRegistry);
					string key2;
					string key = (key2 = obj.name);
					Callback a = dictionary2[key2];
					dictionary[key] = (Callback)Delegate.Combine(a, callback);
				}
			}
		}
	}
}
