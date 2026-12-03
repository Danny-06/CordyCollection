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
		if (mRegistry != null && mRegistry.TryGetValue(key, out value) && (bool)value.callee)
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
			if (!list.Contains(obj.name) || !obj.target)
			{
				continue;
			}
			bool flag = false;
			do
			{
				flag = false;
				MonoBehaviour[] components = obj.target.GetComponents<MonoBehaviour>();
				foreach (MonoBehaviour monoBehaviour in components)
				{
					if (!monoBehaviour)
					{
						continue;
					}
					MethodInfo method = monoBehaviour.GetType().GetMethod(obj.actionName, types);
					Callback callback;
					if (method == null)
					{
						IDynamicActor actor = monoBehaviour as IDynamicActor;
						if (actor == null)
						{
							if (flag)
							{
								continue;
							}
							EventRelay eventRelay = monoBehaviour as EventRelay;
							if (!(eventRelay == null))
							{
								GameObject target = eventRelay.GetTarget();
								if ((bool)target)
								{
									obj.target = target;
									flag = true;
									break;
								}
							}
							continue;
						}
						string action = obj.actionName;
						callback = (Dispatcher sender) =>
						{
							actor.DoAction(sender, action);
						};
					}
					else
					{
						try
						{
							callback = Delegate.CreateDelegate(typeof(Callback), monoBehaviour, method) as Callback;
						}
						catch
						{
							continue;
						}
					}
					if (!mRegistry.ContainsKey(obj.name))
					{
						mRegistry.Add(obj.name, new CallbackAndCallee(callback, monoBehaviour));
						continue;
					}
					CallbackAndCallee value = mRegistry[obj.name];
					value.callback = (Callback)Delegate.Combine(value.callback, callback);
					mRegistry[obj.name] = value;
				}
			}
			while (flag);
		}
	}
}
