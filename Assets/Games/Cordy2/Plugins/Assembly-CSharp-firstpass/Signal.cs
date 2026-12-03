using System;
using System.Reflection;
using UnityEngine;

[AddComponentMenu("Signals/Signal Binding")]
public class Signal : ReloadableMonoBehaviour
{
	[Serializable]
	public class SerializedCallback
	{
		public GameObject target;

		public string methodName;

		public bool IsUndefined
		{
			get
			{
				return target == null || methodName == string.Empty;
			}
		}
	}

	public delegate float Getter();

	public delegate void Setter(float u);

	public bool isActive = true;

	public bool forceUpdateEveryFrame;

	public float scale = 1f;

	public float offset;

	public SerializedCallback source;

	public SerializedCallback[] sinks;

	public Getter getSource;

	private float mPrevValue = float.NaN;

	public static bool showSignals = true;

	public event Setter setSink;

	public void Activate(Dispatcher d)
	{
		if (!isActive)
		{
			mPrevValue = float.NaN;
			isActive = true;
		}
	}

	public void Deactivate(Dispatcher d)
	{
		isActive = false;
	}

	private void Awake()
	{
		if (!source.IsUndefined)
		{
			Type[] types = new Type[0];
			MonoBehaviour[] components = source.target.GetComponents<MonoBehaviour>();
			foreach (MonoBehaviour monoBehaviour in components)
			{
				MethodInfo method = monoBehaviour.GetType().GetMethod(source.methodName, types);
				if (method != null && method.ReturnType == typeof(float))
				{
					getSource = Delegate.CreateDelegate(typeof(Getter), monoBehaviour, method) as Getter;
					break;
				}
			}
		}
		Type[] types2 = new Type[1] { typeof(float) };
		SerializedCallback[] array = sinks;
		foreach (SerializedCallback serializedCallback in array)
		{
			if (serializedCallback.IsUndefined)
			{
				continue;
			}
			MonoBehaviour[] components2 = serializedCallback.target.GetComponents<MonoBehaviour>();
			foreach (MonoBehaviour monoBehaviour2 in components2)
			{
				MethodInfo method2 = monoBehaviour2.GetType().GetMethod(serializedCallback.methodName, types2);
				if (method2 != null && method2.ReturnType == typeof(void))
				{
					setSink = (Setter)Delegate.Combine(setSink, Delegate.CreateDelegate(typeof(Setter), monoBehaviour2, method2) as Setter);
				}
			}
		}
		if (!Application.isEditor)
		{
			source = null;
			sinks = null;
		}
	}

	private void Update()
	{
		if (isActive && getSource != null && setSink != null)
		{
			float num = scale * getSource() + offset;
			if (forceUpdateEveryFrame || mPrevValue != num)
			{
				mPrevValue = num;
				setSink(num);
			}
		}
	}
}
