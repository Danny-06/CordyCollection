using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

public class PlayerPrefIO<S> : IStorageIO<S> where S : IStorable
{
	private static int mSyncCount;

	public override bool DoesFileExist(string path)
	{
		path = CleanUpPath(path);
		return ScopedPrefs.HasKey(path);
	}

	private string CleanUpPath(string path)
	{
		return path.Replace("/", "_");
	}

	private bool ReadRecursive(string path, IStorable data)
	{
		if (path != string.Empty)
		{
			path += ".";
		}
		FieldInfo[] fields = data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Type fieldType = fieldInfo.FieldType;
			object value = fieldInfo.GetValue(data);
			if (fieldType == typeof(bool) && ScopedPrefs.HasKey(path + fieldInfo.Name))
			{
				fieldInfo.SetValue(data, ScopedPrefs.GetInt(path + fieldInfo.Name) == 1);
			}
			else if (fieldType == typeof(float) && ScopedPrefs.HasKey(path + fieldInfo.Name))
			{
				fieldInfo.SetValue(data, ScopedPrefs.GetFloat(path + fieldInfo.Name));
			}
			else if (fieldType == typeof(int) && ScopedPrefs.HasKey(path + fieldInfo.Name))
			{
				fieldInfo.SetValue(data, ScopedPrefs.GetInt(path + fieldInfo.Name));
			}
			else if (fieldType == typeof(string) && ScopedPrefs.HasKey(path + fieldInfo.Name))
			{
				fieldInfo.SetValue(data, ScopedPrefs.GetString(path + fieldInfo.Name));
			}
			else if (fieldType.IsArray && ScopedPrefs.HasKey(path + fieldInfo.Name))
			{
				IList source = (IList)value;
				int newSize = ScopedPrefs.GetInt(path + fieldInfo.Name + "_count");
				string stype = ScopedPrefs.GetString(path + fieldInfo.Name + "_type");
				source = ExtendArray(source, newSize, stype);
				if (CheckArray(source))
				{
					return true;
				}
				for (int j = 0; j < source.Count; j++)
				{
					if (ReadRecursive(path + fieldInfo.Name + "_" + j, (IStorable)source[j]))
					{
						return true;
					}
				}
				fieldInfo.SetValue(data, source);
			}
			else
			{
				if (!(value is IStorable) || !ScopedPrefs.HasKey(path + fieldInfo.Name))
				{
					Debug.LogError("Unkown Type: " + fieldInfo.Name + " type: " + fieldType);
					return true;
				}
				if (ReadRecursive(path + fieldInfo.Name, (IStorable)value))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override IEnumerator Read(string path, S defaultData)
	{
		if (!DoesFileExist(path))
		{
			mHandle._SetResult(StorageHandle.Result.ERROR);
			yield break;
		}
		path = CleanUpPath(path);
		bool error = ReadRecursive(path, defaultData);
		yield return null;
		if (error)
		{
			mHandle._SetResult(StorageHandle.Result.ERROR);
		}
		else
		{
			mHandle._SetResult(StorageHandle.Result.OK);
		}
	}

	private bool WriteRecursive(string path, IStorable data)
	{
		if (path != string.Empty)
		{
			path += ".";
		}
		FieldInfo[] fields = data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Type fieldType = fieldInfo.FieldType;
			object value = fieldInfo.GetValue(data);
			if (fieldType == typeof(bool))
			{
				ScopedPrefs.SetInt(path + fieldInfo.Name, ((bool)value) ? 1 : 0);
			}
			else if (fieldType == typeof(float))
			{
				ScopedPrefs.SetFloat(path + fieldInfo.Name, (float)value);
			}
			else if (fieldType == typeof(int))
			{
				ScopedPrefs.SetInt(path + fieldInfo.Name, (int)value);
			}
			else if (fieldType == typeof(string))
			{
				ScopedPrefs.SetString(path + fieldInfo.Name, (string)value);
			}
			else if (fieldType.IsArray)
			{
				IList list = (IList)value;
				if (CheckArray(list))
				{
					return true;
				}
				ScopedPrefs.SetString(path + fieldInfo.Name, "array");
				ScopedPrefs.SetInt(path + fieldInfo.Name + "_count", list.Count);
				ScopedPrefs.SetString(path + fieldInfo.Name + "_type", list[0].GetType().ToString());
				for (int j = 0; j < list.Count; j++)
				{
					if (WriteRecursive(path + fieldInfo.Name + "_" + j, (IStorable)list[j]))
					{
						return true;
					}
				}
			}
			else
			{
				if (!(value is IStorable))
				{
					Debug.LogError("Unkown Type: " + fieldInfo.Name + " type: " + fieldType);
					return true;
				}
				ScopedPrefs.SetString(path + fieldInfo.Name, "object");
				if (WriteRecursive(path + fieldInfo.Name, (IStorable)value))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override IEnumerator Write(string path, S data)
	{
		path = CleanUpPath(path);
		ScopedPrefs.SetInt(path, mSyncCount++);
		bool error = WriteRecursive(path, data);
		ScopedPrefs.GetInt(path);
		yield return null;
		if (error)
		{
			mHandle._SetResult(StorageHandle.Result.ERROR);
		}
		else
		{
			mHandle._SetResult(StorageHandle.Result.OK);
		}
	}
}
