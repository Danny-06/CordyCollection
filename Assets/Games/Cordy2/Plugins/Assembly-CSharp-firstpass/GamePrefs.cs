using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class GamePrefs
{
	public class Node
	{
		public bool isDirty;

		public bool isWriting;

		public object data;

		public Node(bool dirty, object d)
		{
			isDirty = dirty;
			data = d;
			isWriting = false;
		}
	}

	public class FileArgs
	{
		public string key;

		public byte[] data;

		public FileArgs(string k, byte[] d)
		{
			key = k;
			data = d;
		}
	}

	private const string GAME_NAME = "CordySky_Enc";

	private static Dictionary<string, Type> sTypeMap = new Dictionary<string, Type>
	{
		{
			"SyncedInt",
			typeof(SyncedInt)
		},
		{
			"SyncedFloat",
			typeof(SyncedFloat)
		},
		{
			"News+SavedData",
			typeof(News.SavedData)
		},
		{
			"News+FeedState",
			typeof(News.FeedState)
		},
		{
			"Achievement+SavedData",
			typeof(Achievement.SavedData)
		},
		{
			"Achievement+SavedStats",
			typeof(Achievement.SavedStats)
		},
		{
			"Achievement+State",
			typeof(Achievement.State)
		},
		{
			"Options",
			typeof(Options)
		},
		{
			"EquipMgr+DataV1",
			typeof(EquipMgr.DataV1)
		},
		{
			"GameStatusData",
			typeof(GameStatusData)
		},
		{
			"LevelStatusData",
			typeof(LevelStatusData)
		},
		{
			"Purchase+Data",
			typeof(Purchase.Data)
		},
		{
			"Purchase+GearData",
			typeof(Purchase.GearData)
		},
		{
			"ControlScheme",
			typeof(ControlScheme)
		},
		{
			"GraphicSetting",
			typeof(GraphicSetting)
		},
		{
			"GraphicSettingOverride",
			typeof(GraphicSettingOverride)
		},
		{
			"Purchase+Level",
			typeof(Purchase.Level)
		},
		{
			"Sensitivity",
			typeof(Sensitivity)
		},
		{
			"Flurry",
			typeof(FlurryHelper.SavedData)
		},
		{
			"AppboyData",
			typeof(AppboyMgr.AppboyData)
		}
	};

	private static Dictionary<string, Merge> sMergeMap = new Dictionary<string, Merge>
	{
		{
			"PurchasedData",
			Purchase.Merge
		},
		{
			"PurchasedDataGear",
			Purchase.MergeGear
		},
		{ "PriceList", Merge_UseLocalData },
		{ "RestoreCount", Merge_UseLocalData },
		{ "GameStatusData", Merge_UseLocalData },
		{ "NEWS_mSavedData", Merge_UseLocalData },
		{ "NEWS_mLastServerAccess", Merge_UseLocalData },
		{
			"AchivementSavedData",
			Achievement.Merge
		},
		{ "AchivementSavedStats", Merge_UseLocalData },
		{ "AchivementSavedDatamLastAsked", Merge_UseLocalData },
		{ "equipment.bin", Merge_UseLocalData },
		{ "Options", Merge_UseLocalData },
		{ "BillingMgr", Merge_UseLocalData },
		{ "Flurry", Merge_UseLocalData },
		{
			AppboyMgr.AppboyData.KEY,
			Merge_UseLocalData
		}
	};

	private static Dictionary<string, Node> sCache = new Dictionary<string, Node>();

	public static bool sIsLoaded = false;

	private static bool sAbort = false;

	private static string ENC_KEY = "CordySkySecret";

	private static string mAndroidRoot = "none";

	private static IEnumerator currentAsyncProc;

	private static Node currentAsyncNode;

	[Conditional("DEVELOPMENT_BUILD")]
	private static void DebugLog(string msg)
	{
	}

	public static object Merge_UseLocalData(object local, object server)
	{
		return local;
	}

	public static void Set<T>(string key, T value)
	{
		sAbort = true;
		Load();
		Type type = value.GetType();
		if (type.IsArray)
		{
			IList list = (IList)(object)value;
			int count = list.Count;
			Type type2 = list[0].GetType();
			Array array = Array.CreateInstance(type2, count);
			for (int i = 0; i < count; i++)
			{
				if (value is IStorable)
				{
					IStorable storable = list[i] as IStorable;
					array.SetValue(storable.Clone(), i);
				}
				else
				{
					array.SetValue(list[i], i);
				}
			}
			sCache[key] = new Node(true, array);
		}
		else if (value is IStorable)
		{
			IStorable storable2 = value as IStorable;
			sCache[key] = new Node(true, storable2.Clone());
		}
		else if (value is string || value.GetType().IsPrimitive || type.IsEnum)
		{
			sCache[key] = new Node(true, value);
		}
		else
		{
			Debug.LogError("not supported");
		}
	}

	public static T Get<T>(string key, T defaultValue)
	{
		Load();
		Node value;
		if (sCache.TryGetValue(key, out value))
		{
			return (T)value.data;
		}
		return defaultValue;
	}

	public static bool HasKey(string key)
	{
		Load();
		return sCache.ContainsKey(key);
	}

	public static void DeleteKey(string key)
	{
		Load();
		sCache.Remove(key);
	}

	public static void DeleteAll()
	{
		sCache.Clear();
		foreach (KeyValuePair<string, Merge> item in sMergeMap)
		{
			string path = GetPath("CordySky_Enc" + item.Key);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			string path2 = GetPath("CordySky_Enc" + item.Key + "_temp");
			if (File.Exists(path2))
			{
				File.Delete(path2);
			}
			string path3 = GetPath("CordySky_Enc" + item.Key + "_new");
			if (File.Exists(path3))
			{
				File.Delete(path3);
			}
		}
	}

	private static bool ShouldSerialize(FieldInfo field)
	{
		if (field.IsPublic)
		{
			return true;
		}
		object[] customAttributes = field.GetCustomAttributes(true);
		foreach (object obj in customAttributes)
		{
			if (obj is SerializeField)
			{
				return true;
			}
		}
		return false;
	}

	private static Hashtable EncodeToJsonRecursive(object data)
	{
		if (data == null)
		{
			return null;
		}
		Hashtable hashtable = new Hashtable();
		Type type = data.GetType();
		if (type.IsArray)
		{
			IList list = (IList)data;
			if (list == null)
			{
				hashtable.Add("data", "null");
			}
			else if (list.Count == 0)
			{
				hashtable.Add("data", new ArrayList(0));
				hashtable.Add("type", list.GetType().ToString().Replace("[]", string.Empty));
			}
			else
			{
				ArrayList arrayList = new ArrayList(list.Count);
				Type type2 = list[0].GetType();
				hashtable.Add("data", arrayList);
				hashtable.Add("type", type2.ToString());
				for (int i = 0; i < list.Count; i++)
				{
					Hashtable hashtable2 = EncodeToJsonRecursive(list[i]);
					if (hashtable2 != null)
					{
						arrayList.Add(hashtable2);
					}
				}
			}
		}
		else if (data is IStorable)
		{
			Hashtable hashtable3 = new Hashtable();
			hashtable.Add("data", hashtable3);
			hashtable.Add("type", type.FullName);
			FieldInfo[] fields = data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if (ShouldSerialize(fieldInfo))
				{
					object value = fieldInfo.GetValue(data);
					Hashtable hashtable4 = EncodeToJsonRecursive(value);
					if (hashtable4 != null)
					{
						hashtable3.Add(fieldInfo.Name, hashtable4);
					}
				}
			}
		}
		else if (type.IsEnum)
		{
			hashtable.Add("data", data.ToString());
			hashtable.Add("type", type.FullName);
		}
		else if (type == typeof(bool))
		{
			hashtable.Add("data", (bool)data);
			hashtable.Add("type", type.FullName);
		}
		else if (type == typeof(float))
		{
			hashtable.Add("data", (float)data);
			hashtable.Add("type", type.FullName);
		}
		else if (type == typeof(double))
		{
			hashtable.Add("data", (double)data);
			hashtable.Add("type", type.FullName);
		}
		else if (type == typeof(int))
		{
			hashtable.Add("data", (int)data);
			hashtable.Add("type", type.FullName);
		}
		else if (type == typeof(string))
		{
			hashtable.Add("data", (string)data);
			hashtable.Add("type", type.FullName);
		}
		else
		{
			Debug.LogError("Unknown Type: " + type.FullName);
		}
		return hashtable;
	}

	private static object DecodeFromJsonRecursive(Hashtable json, out bool isError)
	{
		isError = false;
		if (json == null || !json.ContainsKey("type") || !json.ContainsKey("data"))
		{
			if (json == null || !json.ContainsKey("data") || (string)json["data"] != "null")
			{
				isError = true;
			}
			return null;
		}
		string text = (string)json["type"];
		if (text == null)
		{
			return null;
		}
		Type value = Type.GetType((string)json["type"]);
		if (value == null && !sTypeMap.TryGetValue((string)json["type"], out value))
		{
			Debug.LogWarning("Unknown save data class: " + (string)json["type"] + " please add to GamePrefs.sTypeMap");
			return null;
		}
		object obj = json["data"];
		if (obj is ArrayList)
		{
			ArrayList arrayList = obj as ArrayList;
			int count = arrayList.Count;
			Array array = Array.CreateInstance(value, count);
			for (int i = 0; i < count; i++)
			{
				array.SetValue(DecodeFromJsonRecursive((Hashtable)arrayList[i], out isError), i);
			}
			return array;
		}
		if (obj is Hashtable)
		{
			Hashtable hashtable = (Hashtable)obj;
			object obj2 = System.Activator.CreateInstance(value);
			FieldInfo[] fields = value.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo[] array2 = fields;
			foreach (FieldInfo fieldInfo in array2)
			{
				if (!ShouldSerialize(fieldInfo) || !hashtable.ContainsKey(fieldInfo.Name))
				{
					continue;
				}
				object obj3 = DecodeFromJsonRecursive((Hashtable)hashtable[fieldInfo.Name], out isError);
				if (obj3 != null)
				{
					try
					{
						fieldInfo.SetValue(obj2, obj3);
					}
					catch (ArgumentException)
					{
					}
				}
			}
			return obj2;
		}
		if (value.IsEnum)
		{
			foreach (object value2 in Enum.GetValues(value))
			{
				if (value2.ToString() == (string)obj)
				{
					return value2;
				}
			}
			return null;
		}
		if (value == typeof(bool))
		{
			return (bool)obj;
		}
		if (value == typeof(float))
		{
			return (float)(double)obj;
		}
		if (value == typeof(double))
		{
			return (double)obj;
		}
		if (value == typeof(int))
		{
			return (int)(double)obj;
		}
		if (value == typeof(string))
		{
			return (string)obj;
		}
		Debug.LogError("Unknown Type: " + value.FullName);
		return null;
	}

	private static string GetSaveString(string key, object obj, object iobj, bool isICloudAvail)
	{
		string result = string.Empty;
		if (obj != null)
		{
			if (isICloudAvail)
			{
				Merge value = null;
				if (sMergeMap.TryGetValue(key, out value))
				{
					obj = value(obj, iobj);
				}
				else
				{
					Debug.LogError("GamePrefs Data Merge Function is missing for: " + key);
				}
			}
			Hashtable json = EncodeToJsonRecursive(obj);
			result = JSON.JsonEncode(json);
		}
		return result;
	}

	public static void SaveFinish()
	{
		if (currentAsyncProc != null)
		{
			while (currentAsyncProc.MoveNext())
			{
			}
			if (currentAsyncNode != null)
			{
				currentAsyncNode.isWriting = false;
			}
			currentAsyncNode = null;
			currentAsyncProc = null;
		}
	}

	public static void SaveForce()
	{
		Load();
		SaveFinish();
		bool flag = IsICloudAvil();
		foreach (KeyValuePair<string, Node> item in sCache)
		{
			if (!item.Value.isWriting)
			{
				item.Value.isDirty = false;
				item.Value.isWriting = true;
				string key = item.Key;
				string key2 = "CordySky_Enc" + key;
				object iobj = null;
				if (flag)
				{
					iobj = GetICloudData(key);
				}
				string saveString = GetSaveString(key, item.Value.data, iobj, flag);
				byte[] array = EncryptString(saveString);
				if (array != null && WriteBytes(key2, array) && flag)
				{
					string value = Convert.ToBase64String(array);
					iCloudKeyValue.SetString(key2, value);
				}
				item.Value.isWriting = false;
			}
		}
		if (flag)
		{
			iCloudKeyValue.Synchronize();
		}
	}

	public static IEnumerator SaveAsync()
	{
		sAbort = false;
		Load();
		foreach (KeyValuePair<string, Node> next in sCache)
		{
			if (next.Value != null && next.Value.isDirty && !next.Value.isWriting)
			{
				if ("PurchasedData" == next.Key)
				{
					continue;
				}
				next.Value.isDirty = false;
				next.Value.isWriting = true;
				string saveKey = "CordySky_Enc" + next.Key;
				Hashtable data = EncodeToJsonRecursive(next.Value.data);
				JSON.Output output = new JSON.Output();
				IEnumerator proc = JSON.JsonEncode2(output, data);
				while (proc.MoveNext())
				{
					yield return null;
				}
				yield return null;
				byte[] enc = EncryptString(output.text);
				yield return null;
				if (enc != null)
				{
					FileArgs arg = new FileArgs(saveKey, enc);
					IEnumerator fileProc = (currentAsyncProc = AsyncWriteBytes(arg));
					currentAsyncNode = next.Value;
					while (fileProc.MoveNext())
					{
						yield return null;
					}
					currentAsyncNode = null;
					currentAsyncProc = null;
				}
				next.Value.isWriting = false;
				yield return null;
			}
			if (sAbort)
			{
				yield break;
			}
		}
		yield return null;
	}

	private static bool IsICloudAvil()
	{
		return iCloudKeyValue.Synchronize();
	}

	private static object GetICloudData(string key)
	{
		string text = iCloudKeyValue.GetString(key);
		if (text == null || text == string.Empty)
		{
			return null;
		}
		byte[] bytes = Convert.FromBase64String(text);
		string text2 = DecryptString(bytes);
		object result = null;
		if (text2 != string.Empty)
		{
			Hashtable json = JSON.JsonDecode(text2) as Hashtable;
			bool isError;
			result = DecodeFromJsonRecursive(json, out isError);
			if (isError)
			{
				return null;
			}
		}
		return result;
	}

	public static object LoadObject(string saveKey, bool isICloudAvail, out bool isError)
	{
		isError = false;
		byte[] array = ReadBytes(saveKey);
		string empty = string.Empty;
		if (array != null)
		{
			empty = DecryptString(array);
			if (empty != string.Empty)
			{
				Hashtable hashtable = JSON.JsonDecode(empty) as Hashtable;
				if (hashtable == null)
				{
					return null;
				}
				object result = DecodeFromJsonRecursive(hashtable, out isError);
				if (isError)
				{
					return null;
				}
				return result;
			}
			return null;
		}
		return null;
	}

	public static void Load()
	{
		if (sIsLoaded)
		{
			return;
		}
		string primaryAccount = DeviceInfo.PrimaryAccount;
		if (primaryAccount != string.Empty && primaryAccount != "none" && primaryAccount != null)
		{
			ENC_KEY = primaryAccount;
		}
		sIsLoaded = true;
		bool flag = IsICloudAvil();
		sCache.Clear();
		foreach (KeyValuePair<string, Merge> item in sMergeMap)
		{
			string key = item.Key;
			string text = "CordySky_Enc" + key;
			string text2 = "CordySky_Enc" + key + "_new";
			string saveKey = "CordySky_Enc" + key + "_backup";
			bool isError;
			object obj = LoadObject(text2, flag, out isError);
			if (obj == null || isError)
			{
				obj = LoadObject(text2, flag, out isError);
			}
			if (obj == null || isError)
			{
				if (obj == null)
				{
				}
				if (isError)
				{
				}
				obj = LoadObject(text, flag, out isError);
				if (obj == null || isError)
				{
					obj = LoadObject(saveKey, flag, out isError);
					if (isError)
					{
						obj = null;
					}
				}
			}
			else
			{
				string path = GetPath(text2);
				string path2 = GetPath(text);
				if (File.Exists(path2))
				{
					File.Delete(path2);
				}
				File.Move(path, path2);
			}
			object obj2 = null;
			if (flag)
			{
				obj2 = GetICloudData(text);
			}
			object obj3 = null;
			if (obj == null)
			{
				obj3 = ((obj2 != null) ? obj2 : null);
			}
			else
			{
				obj3 = obj;
				if (flag)
				{
					Merge value = null;
					if (sMergeMap.TryGetValue(key, out value))
					{
						obj3 = value(obj3, obj2);
					}
					else
					{
						Debug.LogError("GamePrefs Data Merge Function is missing for: " + key);
					}
				}
			}
			if (obj3 == null)
			{
				continue;
			}
			sCache[key] = new Node(false, obj3);
			if (flag)
			{
				string saveString = GetSaveString(key, obj3, null, flag);
				byte[] array = EncryptString(saveString);
				if (array != null)
				{
					string value2 = Convert.ToBase64String(array);
					iCloudKeyValue.SetString(text, value2);
				}
			}
		}
		if (flag)
		{
			iCloudKeyValue.Synchronize();
		}
	}

	private static byte[] XOR(byte[] bytes)
	{
		int length = ENC_KEY.Length;
		int num = 0;
		for (int i = 0; i < bytes.Length; i++)
		{
			int num2 = ENC_KEY[num];
			num++;
			if (num >= length)
			{
				num = 0;
			}
			int num3 = bytes[i] ^ num2;
			bytes[i] = (byte)num3;
		}
		return bytes;
	}

	private static byte[] EncryptString(string src)
	{
		if (src == null || src == string.Empty)
		{
			return null;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(src);
		return XOR(bytes);
	}

	private static string DecryptString(byte[] bytes)
	{
		bytes = XOR(bytes);
		return Encoding.UTF8.GetString(bytes);
	}

	private static IEnumerator AsyncWriteBytes(FileArgs arg)
	{
		string temp = GetPath(arg.key + "_temp");
		string newFile = GetPath(arg.key + "_new");
		string path = GetPath(arg.key);
		string dir = Path.GetDirectoryName(path);
		if (!Directory.Exists(dir))
		{
			Directory.CreateDirectory(dir);
		}
		FileStream fs = null;
		try
		{
			fs = new FileStream(temp, FileMode.Create);
		}
		catch
		{
			WriteBytes(arg.key, arg.data);
			yield break;
		}
		int pos = 0;
		int left = arg.data.Length;
		int SIZE_AT_TIME = 256;
		while (left > 0)
		{
			int nextSize = SIZE_AT_TIME;
			if (left < nextSize)
			{
				nextSize = left;
			}
			try
			{
				fs.Write(arg.data, pos, nextSize);
			}
			catch
			{
				fs.Close();
				WriteBytes(arg.key, arg.data);
				yield break;
			}
			pos += nextSize;
			left -= nextSize;
			yield return null;
		}
		fs.Close();
		for (int i = 100; i >= 0; i--)
		{
			try
			{
				if (File.Exists(newFile))
				{
					File.Delete(newFile);
				}
			}
			catch
			{
				if (i != 0)
				{
					continue;
				}
				yield break;
			}
			break;
		}
		for (int i2 = 100; i2 >= 0; i2--)
		{
			try
			{
				File.Move(temp, newFile);
				break;
			}
			catch
			{
				if (i2 == 0)
				{
					break;
				}
			}
		}
	}

	private static byte[] ReadBytes(string key)
	{
		string path = GetPath(key);
		if (File.Exists(path))
		{
			byte[] array = null;
			byte[] array2 = null;
			for (int i = 0; i < 1000; i++)
			{
				if (array != null && array2 != null && BytesEqual(array, array2))
				{
					break;
				}
				array2 = array;
				array = null;
				try
				{
					array = File.ReadAllBytes(path);
				}
				catch
				{
				}
			}
			return array;
		}
		return null;
	}

	private static bool BytesEqual(byte[] a1, byte[] a2)
	{
		if (a1 == null != (a2 == null))
		{
			return false;
		}
		if (a1 == null)
		{
			return true;
		}
		int num = a1.Length;
		if (num != a2.Length)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (a1[i] != a2[i])
			{
				return false;
			}
		}
		return true;
	}

	private static bool WriteBytes(string key, byte[] data)
	{
		string path = GetPath(key + "_temp");
		string path2 = GetPath(key + "_new");
		string path3 = GetPath(key);
		string directoryName = Path.GetDirectoryName(path3);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		for (int num = 100; num >= 0; num--)
		{
			try
			{
				File.WriteAllBytes(path, data);
			}
			catch (Exception)
			{
				if (num == 0)
				{
					return false;
				}
				continue;
			}
			break;
		}
		for (int num2 = 100; num2 >= 0; num2--)
		{
			try
			{
				if (File.Exists(path2))
				{
					File.Delete(path2);
				}
			}
			catch
			{
				if (num2 == 0)
				{
					return false;
				}
				continue;
			}
			break;
		}
		for (int num3 = 100; num3 >= 0; num3--)
		{
			try
			{
				File.Move(path, path2);
			}
			catch
			{
				if (num3 == 0)
				{
					return false;
				}
				continue;
			}
			break;
		}
		return true;
	}

	private static string GetPath(string key)
	{
		string empty = string.Empty;
		if (PortCompat.HasAndroidBridge)
		{
			if (mAndroidRoot == "none")
			{
				mAndroidRoot = AndroidFile.GetSaveDataRoot();
			}
			return mAndroidRoot + "/" + key + ".bin";
		}
		return GameScope.DataPath + "/" + key + ".bin";
	}
}
