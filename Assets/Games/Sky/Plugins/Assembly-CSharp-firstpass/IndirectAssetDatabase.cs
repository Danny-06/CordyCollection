using System.Collections.Generic;
using UnityEngine;

public class IndirectAssetDatabase : MonoBehaviour
{
	public Object[] values;

	private Dictionary<string, Object> dict;

	public static IndirectAssetDatabase Inst;

	public Object Lookup(string key)
	{
		return dict[key];
	}

	public static string GetKey(Object value)
	{
		return (!(value != null)) ? string.Empty : value.name;
	}

	public void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		if (dict == null)
		{
			int num = values.Length;
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = GetKey(values[i]);
			}
			dict = DictionarySewingMachine.SimpleSew(array, values);
		}
	}
}
