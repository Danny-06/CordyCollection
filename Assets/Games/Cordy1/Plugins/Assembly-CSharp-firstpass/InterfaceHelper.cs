using System.Collections.Generic;
using UnityEngine;

public class InterfaceHelper
{
	public static InterfaceType ScanFirst<InterfaceType>(GameObject go) where InterfaceType : class
	{
		MonoBehaviour[] components = go.GetComponents<MonoBehaviour>();
		foreach (MonoBehaviour monoBehaviour in components)
		{
			InterfaceType val = monoBehaviour as InterfaceType;
			if (val != null)
			{
				return val;
			}
		}
		return (InterfaceType)null;
	}

	public static IEnumerable<InterfaceType> ScanFor<InterfaceType>(GameObject go) where InterfaceType : class
	{
		MonoBehaviour[] components = go.GetComponents<MonoBehaviour>();
		foreach (MonoBehaviour script in components)
		{
			InterfaceType it = script as InterfaceType;
			if (it != null)
			{
				yield return it;
			}
		}
	}

	public static IEnumerable<InterfaceType> ScanChildrenFor<InterfaceType>(GameObject go) where InterfaceType : class
	{
		MonoBehaviour[] componentsInChildren = go.GetComponentsInChildren<MonoBehaviour>();
		foreach (MonoBehaviour script in componentsInChildren)
		{
			InterfaceType it = script as InterfaceType;
			if (it != null)
			{
				yield return it;
			}
		}
	}

	public static IEnumerable<InterfaceType> ScanAllFor<InterfaceType>() where InterfaceType : class
	{
		Object[] array = Object.FindObjectsOfType(typeof(MonoBehaviour));
		for (int i = 0; i < array.Length; i++)
		{
			MonoBehaviour script = (MonoBehaviour)array[i];
			InterfaceType it = script as InterfaceType;
			if (it != null)
			{
				yield return it;
			}
		}
	}
}
