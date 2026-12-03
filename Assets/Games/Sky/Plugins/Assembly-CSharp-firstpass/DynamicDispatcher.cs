using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public abstract class DynamicDispatcher : Dispatcher
{
	private struct CallbackAndCallee
	{
		public Callback callback;

		public MonoBehaviour callee;

		public CallbackAndCallee(Callback callback, MonoBehaviour callee)
		{
			this.callback = callback;
			this.callee = callee;
		}
	}

	private Dictionary<string, CallbackAndCallee> mRegistry;

	public abstract IEnumerable<string> ListDynamicEvents();

	public void Subscribe(string key, Callback val, MonoBehaviour callee)
	{
		if (!mRegistry.ContainsKey(key))
		{
			mRegistry.Add(key, new CallbackAndCallee(val, callee ?? this));
			return;
		}
		Callback callback = mRegistry[key].callback;
		callback = (Callback)Delegate.Combine(callback, val);
	}

	public void Unsubscribe(string key, Callback val)
	{
		if (mRegistry.ContainsKey(key))
		{
			Callback callback = mRegistry[key].callback;
			callback = (Callback)Delegate.Remove(callback, val);
			if (callback == null)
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
		CallbackAndCallee value;
		if (mRegistry.TryGetValue(key, out value) && (bool)value.callee)
		{
			value.callback(this);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mRegistry = new Dictionary<string, CallbackAndCallee>();
		Type[] types = new Type[1] { typeof(Dispatcher) };
		if (defaultEvents == null || defaultEvents.Length <= 0)
		{
			return;
		}
		List<string> list = new List<string>(ListDynamicEvents());
		Event[] array = defaultEvents;
		foreach (Event obj in array)
		{
			if (!list.Contains(obj.name))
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
						mRegistry.Add(obj.name, new CallbackAndCallee(callback, monoBehaviour));
						continue;
					}
					Callback callback2 = mRegistry[obj.name].callback;
					callback2 = (Callback)Delegate.Combine(callback2, callback);
				}
			}
		}
	}
}
