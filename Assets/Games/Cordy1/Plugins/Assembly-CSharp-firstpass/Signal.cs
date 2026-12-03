using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[AddComponentMenu("Signals/Signal Binding")]
public class Signal : MonoBehaviour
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

	[HideInInspector]
	public SerializedCallback source;

	[HideInInspector]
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

	private void DrawParabolaGizmo(SerializedCallback callback)
	{
		if (callback != null && !callback.IsUndefined && !(callback.target == base.gameObject))
		{
			Gizmos.color = new Color(1f, 1f, 0.75f, 0.5f);
			Vector3 position = base.transform.position;
			Gizmos.color = new Color(0.2f, 0.2f, 1f, 0.5f);
			Gizmos.matrix = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);
			GizmoHelper.DrawCircleZ(0.5f);
			Vector3 position2 = callback.target.transform.position;
			int num = 10;
			float num2 = 1f / (float)num;
			Vector3 vector = position;
			float num3 = 0f;
			Vector3 vector2 = 0.1f * (position2 - position);
			float y = vector2.y;
			if (vector2.x > 0f)
			{
				vector2.y = vector2.x;
				vector2.x = 0f - y;
			}
			else
			{
				vector2.y = 0f - vector2.x;
				vector2.x = y;
			}
			float num4 = 0f;
			Gizmos.matrix = Matrix4x4.TRS(position2, Quaternion.identity, Vector3.one);
			GizmoHelper.DrawCircleZ(0.5f);
			Gizmos.matrix = Matrix4x4.identity;
			for (int i = 0; i < num; i++)
			{
				num4 += num2;
				float num5 = 1f - (2f * num4 - 1f) * (2f * num4 - 1f);
				Vector3 vector3 = Vector3.Lerp(position, position2, num4);
				Gizmos.DrawLine(vector + num3 * vector2, vector3 + num5 * vector2);
				vector = vector3;
				num3 = num5;
			}
			Vector3 position3 = Vector3.Lerp(position, position2, 0.5f) + vector2;
			GizmoHelper.DrawText(position3, callback.methodName);
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "signal.png");
		if (!showSignals)
		{
			return;
		}
		DrawParabolaGizmo(source);
		if (sinks != null)
		{
			SerializedCallback[] array = sinks;
			foreach (SerializedCallback callback in array)
			{
				DrawParabolaGizmo(callback);
			}
		}
	}

	public void RegisterSink(SerializedCallback sink)
	{
		if (sinks != null)
		{
			List<SerializedCallback> list = new List<SerializedCallback>(sinks);
			list.Add(sink);
			sinks = list.ToArray();
		}
	}

	public void UnregisterSink(SerializedCallback sink)
	{
		if (sinks == null)
		{
			return;
		}
		for (int i = 0; i < sinks.Length; i++)
		{
			if (sinks[i].Equals(sink))
			{
				UnregisterSink(i);
				break;
			}
		}
	}

	public void UnregisterSink(int index)
	{
		if (sinks != null)
		{
			SerializedCallback[] array = new SerializedCallback[sinks.Length - 1];
			for (int i = 0; i < index; i++)
			{
				array[i] = sinks[i];
			}
			for (int j = index + 1; j < sinks.Length; j++)
			{
				array[j - 1] = sinks[j];
			}
			sinks = array;
		}
	}
}
