using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

public class CSV
{
	public static T[] Load<T>(string csvContent)
	{
		CsvReader csvReader = new CsvReader(Encoding.UTF8, csvContent);
		if (csvReader == null)
		{
			Debug.Log("reader null");
			return null;
		}
		if (!csvReader.ReadNextRecord())
		{
			Debug.Log("no header");
			return null;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<string> fields = csvReader.Fields;
		int count = fields.Count;
		for (int i = 0; i < count; i++)
		{
			dictionary.Add(fields[i], i);
		}
		List<T> list = new List<T>();
		Type typeFromHandle = typeof(T);
		FieldInfo[] fields2 = typeFromHandle.GetFields(BindingFlags.Instance | BindingFlags.Public);
		while (csvReader.ReadNextRecord())
		{
			List<string> fields3 = csvReader.Fields;
			if (fields3.Count == 0 || fields3[0] == string.Empty)
			{
				continue;
			}
			T val = (T)System.Activator.CreateInstance(typeFromHandle);
			bool flag = false;
			FieldInfo[] array = fields2;
			foreach (FieldInfo fieldInfo in array)
			{
				int value = 0;
				if (!dictionary.TryGetValue(fieldInfo.Name, out value) || value >= fields3.Count)
				{
					continue;
				}
				flag = true;
				Type fieldType = fieldInfo.FieldType;
				string text = fields3[value];
				if (fieldType.IsEnum)
				{
					fieldInfo.SetValue(val, Enum.Parse(fieldType, text));
				}
				else if (fieldType == typeof(bool))
				{
					if (text != string.Empty)
					{
						switch (text)
						{
						case "x":
						case "true":
						case "True":
						case "TRUE":
						case "on":
						case "ON":
						case "yes":
						case "YES":
							fieldInfo.SetValue(val, true);
							continue;
						}
					}
					fieldInfo.SetValue(val, false);
				}
				else if (fieldType == typeof(float))
				{
					if (text == string.Empty || text == null)
					{
						fieldInfo.SetValue(val, 0f);
					}
					else
					{
						fieldInfo.SetValue(val, float.Parse(text));
					}
				}
				else if (fieldType == typeof(int))
				{
					if (text == string.Empty || text == null)
					{
						fieldInfo.SetValue(val, 0);
					}
					else
					{
						fieldInfo.SetValue(val, int.Parse(text));
					}
				}
				else if (fieldType == typeof(string))
				{
					fieldInfo.SetValue(val, text);
				}
				else
				{
					Debug.LogError("Unknown Type: " + fieldType.ToString());
				}
			}
			if (flag)
			{
				list.Add(val);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list.ToArray();
	}
}
