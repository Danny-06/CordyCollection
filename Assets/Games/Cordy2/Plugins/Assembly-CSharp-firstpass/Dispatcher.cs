using System;
using System.Reflection;
using UnityEngine;

public class Dispatcher : ReloadableMonoBehaviour
{
	[Serializable]
	public class Event
	{
		public string name;

		public GameObject target;

		public string actionName;

		public bool Equals(Event e)
		{
			return name == e.name && target == e.target && actionName == e.actionName;
		}
	}

	public delegate void Callback(Dispatcher sender);

	public Event[] defaultEvents;

	protected virtual void Awake()
	{
		if (defaultEvents == null || defaultEvents.Length <= 0)
		{
			return;
		}
		Type type = GetType();
		Type[] types = new Type[1] { typeof(Dispatcher) };
		Event[] array = defaultEvents;
		foreach (Event obj in array)
		{
			if (obj.target == null || obj.actionName.Length == 0)
			{
				continue;
			}
			EventInfo eventInfo = type.GetEvent(obj.name);
			if (eventInfo == null)
			{
				continue;
			}
			MethodInfo addMethod = eventInfo.GetAddMethod();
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
					addMethod.Invoke(this, new object[1] { callback });
				}
			}
			while (flag);
		}
	}
}
