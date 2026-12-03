using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class IStorageIO<S> where S : IStorable
{
	private static Dictionary<string, Type> mTypes;

	protected StorageHandle mHandle;

	protected object mUserData;

	public virtual bool DoesFileExist(string path)
	{
		return false;
	}

	public virtual IEnumerator Read(string path, S defaultData)
	{
		return null;
	}

	public virtual IEnumerator Write(string path, S value)
	{
		return null;
	}

	public void SetParams(StorageHandle handle, object userdata)
	{
		mHandle = handle;
		mUserData = userdata;
	}

	public Type ConvType(string stype)
	{
		Type type = Type.GetType(stype);
		if (type == null)
		{
			if (mTypes == null)
			{
				mTypes = new Dictionary<string, Type>();
				mTypes["SaveManager+DataV2"] = typeof(SaveManager.DataV2);
				mTypes["SaveManager+DataV2+LevelRecord"] = typeof(SaveManager.DataV2.LevelRecord);
				mTypes["SaveManager+DataV2+HubRecord"] = typeof(SaveManager.DataV2.HubRecord);
				mTypes["SaveManager+DataV2+FullGameRecord"] = typeof(SaveManager.DataV2.FullGameRecord);
				mTypes["InventoryMgr+Record"] = typeof(InventoryMgr.Record);
			}
			if (mTypes.ContainsKey(stype))
			{
				type = mTypes[stype];
			}
			if (type == null)
			{
				Debug.Log("nulllllllll => " + stype);
			}
		}
		return type;
	}

	protected IList ExtendArray(IList source, int newSize, string stype)
	{
		Type type = ConvType(stype);
		if (source == null)
		{
			IStorable[] array = new IStorable[newSize];
			for (int i = 0; i < newSize; i++)
			{
				array[i] = (IStorable)System.Activator.CreateInstance(type);
				array[i].InitializeData(mUserData, i);
			}
			return array;
		}
		if (source.Count >= newSize)
		{
			return source;
		}
		IStorable[] array2 = new IStorable[newSize];
		for (int j = 0; j < newSize; j++)
		{
			if (j < source.Count)
			{
				array2[j] = (IStorable)source[j];
				continue;
			}
			array2[j] = (IStorable)System.Activator.CreateInstance(type);
			array2[j].InitializeData(mUserData, j);
		}
		return array2;
	}

	protected bool CheckArray(IList array)
	{
		if (array == null)
		{
			Debug.LogError("array cannot be null!");
			return true;
		}
		if (!(array[0] is IStorable))
		{
			Debug.LogError("array element has to implement IStorable!!");
			return true;
		}
		return false;
	}

	protected string GetArrayElementName(object elem)
	{
		FieldInfo[] fields = elem.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		return (string)fields[0].GetValue(elem);
	}

	protected string EncodeToJson(IStorable data)
	{
		Hashtable json = new Hashtable();
		if (EncodeToJsonRecursive(json, data))
		{
			return string.Empty;
		}
		return JSON.JsonEncode(json);
	}

	protected bool DecodeFromJson(string json, IStorable data)
	{
		bool success = false;
		Hashtable json2 = (Hashtable)JSON.JsonDecode(json, ref success);
		if (!success)
		{
			return true;
		}
		return DecodeFromJsonRecursive(json2, data);
	}

	private bool DecodeFromJsonRecursive(Hashtable json, IStorable data)
	{
		FieldInfo[] fields = data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Type fieldType = fieldInfo.FieldType;
			object value = fieldInfo.GetValue(data);
			if (fieldType == typeof(bool) && json.ContainsKey(fieldInfo.Name))
			{
				fieldInfo.SetValue(data, (bool)json[fieldInfo.Name]);
			}
			else if (fieldType == typeof(float) && json.ContainsKey(fieldInfo.Name))
			{
				fieldInfo.SetValue(data, (float)(double)json[fieldInfo.Name]);
			}
			else if (fieldType == typeof(int) && json.ContainsKey(fieldInfo.Name))
			{
				fieldInfo.SetValue(data, (int)(double)json[fieldInfo.Name]);
			}
			else if (fieldType == typeof(string) && json.ContainsKey(fieldInfo.Name))
			{
				fieldInfo.SetValue(data, (string)json[fieldInfo.Name]);
			}
			else if (fieldType.IsArray && json.ContainsKey(fieldInfo.Name))
			{
				IList source = (IList)value;
				ArrayList arrayList = (ArrayList)json[fieldInfo.Name];
				string stype = (string)json[fieldInfo.Name + "_type"];
				source = ExtendArray(source, arrayList.Count, stype);
				if (CheckArray(source))
				{
					return true;
				}
				for (int j = 0; j < arrayList.Count; j++)
				{
					if (DecodeFromJsonRecursive((Hashtable)arrayList[j], (IStorable)source[j]))
					{
						return true;
					}
				}
				fieldInfo.SetValue(data, source);
			}
			else if (value is IStorable)
			{
				if (DecodeFromJsonRecursive((Hashtable)json[fieldInfo.Name], (IStorable)value))
				{
					return true;
				}
			}
			else if (json.ContainsKey(fieldInfo.Name))
			{
				Debug.LogError("Unkown Type: " + fieldInfo.Name + " type: " + fieldType);
				return true;
			}
		}
		return false;
	}

	private bool EncodeToJsonRecursive(Hashtable json, IStorable data)
	{
		FieldInfo[] fields = data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Type fieldType = fieldInfo.FieldType;
			object value = fieldInfo.GetValue(data);
			if (fieldType == typeof(bool))
			{
				json.Add(fieldInfo.Name, (bool)value);
			}
			else if (fieldType == typeof(float))
			{
				json.Add(fieldInfo.Name, (float)value);
			}
			else if (fieldType == typeof(int))
			{
				json.Add(fieldInfo.Name, (int)value);
			}
			else if (fieldType == typeof(string))
			{
				json.Add(fieldInfo.Name, (string)value);
			}
			else if (fieldType.IsArray)
			{
				IList list = (IList)value;
				if (CheckArray(list))
				{
					return true;
				}
				ArrayList arrayList = new ArrayList(list.Count);
				json.Add(fieldInfo.Name, arrayList);
				json.Add(fieldInfo.Name + "_type", list[0].GetType().ToString());
				for (int j = 0; j < list.Count; j++)
				{
					Hashtable hashtable = new Hashtable();
					arrayList.Add(hashtable);
					if (EncodeToJsonRecursive(hashtable, (IStorable)list[j]))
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
				Hashtable hashtable2 = new Hashtable();
				json.Add(fieldInfo.Name, hashtable2);
				if (EncodeToJsonRecursive(hashtable2, (IStorable)value))
				{
					return true;
				}
			}
		}
		return false;
	}
}
