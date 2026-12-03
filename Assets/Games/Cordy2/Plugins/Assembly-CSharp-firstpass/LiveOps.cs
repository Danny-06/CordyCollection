using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public class LiveOps : MonoBehaviour
{
	[Serializable]
	public class LevelTagData
	{
		public string levelName;

		public string eventName;

		public int eventNumber;

		public string[] tags = new string[0];

		public int index;

		public string eventId
		{
			get
			{
				return eventName + "__" + eventNumber;
			}
		}
	}

	public string url;

	private float timeOut = 30f;

	private string PUBLIC_KEY = "<RSAKeyValue><Modulus>vmGCTvDfuAE/25O0hZAqQJQ+KpmGy5h6SNhPKwJooYM25XjQVOZA0pbQgjspvsQUgpTu8NiNg6E0e9gts6UhvIADX/EvzmGnO2jWs9+Znvs2QPgIGBWvjQMsoKXvU/vLgEmF4xEnHK7fDrHOBI4kKacGaGmPeRI5WwUQg3N8Gz8=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	private string SAVE_KEY = "LiveOpsSaveData";

	private string SAVE_TIME_KEY = "LiveOpsSaveTimeData";

	private LevelTagData[] tags = new LevelTagData[0];

	private Dictionary<string, LevelTagData> dictTags = new Dictionary<string, LevelTagData>();

	private Dictionary<KeyValuePair<string, string>, string> levelEventIdLookup = new Dictionary<KeyValuePair<string, string>, string>();

	private static LiveOps sInst;

	private bool isInitialized;

	private Hashtable misc = new Hashtable();

	public static bool IsInitialized
	{
		get
		{
			if (sInst == null)
			{
				return true;
			}
			return sInst.isInitialized;
		}
	}

	public static int CheckTag(string levelName, string tagToCheck)
	{
		if (sInst == null)
		{
			return -1;
		}
		LevelTagData value = null;
		if (!sInst.dictTags.TryGetValue(levelName, out value) && !sInst.dictTags.TryGetValue("global", out value))
		{
			return -1;
		}
		return Array.IndexOf(value.tags, tagToCheck);
	}

	public static LevelTagData GetTag(string levelname)
	{
		if (sInst == null)
		{
			return null;
		}
		LevelTagData value = null;
		if (sInst.dictTags.TryGetValue(levelname, out value) || sInst.dictTags.TryGetValue("global", out value))
		{
			return value;
		}
		return null;
	}

	public static string GetActiveTagID(string levelName, string tagToCheck)
	{
		if (sInst == null)
		{
			return tagToCheck;
		}
		string value;
		if (sInst.levelEventIdLookup.TryGetValue(new KeyValuePair<string, string>(levelName, tagToCheck), out value) || sInst.levelEventIdLookup.TryGetValue(new KeyValuePair<string, string>("global", tagToCheck), out value))
		{
			return tagToCheck + "_" + value;
		}
		return tagToCheck;
	}

	public static bool CheckMisc(string eventName)
	{
		int eventNumber;
		return GetMisc(eventName, out eventNumber) != null;
	}

	public static Hashtable GetMisc(string eventName)
	{
		int eventNumber;
		return GetMisc(eventName, out eventNumber);
	}

	public static Hashtable GetMisc(string eventName, out int eventNumber)
	{
		eventNumber = 0;
		if (sInst == null)
		{
			return null;
		}
		if (!sInst.misc.ContainsKey(eventName))
		{
			return null;
		}
		Hashtable hashtable = sInst.misc[eventName] as Hashtable;
		string start = hashtable["_startDate"] as string;
		string end = hashtable["_endDate"] as string;
		string duration = hashtable["_duration"] as string;
		string recurring = hashtable["_recurring"] as string;
		string text = hashtable["_eventName"] as string;
		text = "misc: " + text;
		eventNumber = sInst.IsInTimeRange(start, end, duration, recurring, text);
		if (eventNumber > 0)
		{
			return hashtable;
		}
		return null;
	}

	private void AddTagData(string levelName, string stringTags, string eventName, int eventNumber)
	{
		if (!IsNullOrWhiteSpace(stringTags))
		{
			LevelTagData value = null;
			if (!dictTags.TryGetValue(levelName, out value))
			{
				value = new LevelTagData();
				value.levelName = levelName;
				value.index = tags.Length;
				ArrayHelper.Add(ref tags, value);
			}
			value.eventName = eventName;
			value.eventNumber = eventNumber;
			value.tags = stringTags.Split(' ');
			tags[value.index] = value;
			dictTags[levelName] = value;
			string[] array = value.tags;
			foreach (string value2 in array)
			{
				levelEventIdLookup[new KeyValuePair<string, string>(levelName, value2)] = value.eventId;
			}
		}
	}

	public TimeSpan ParseTimeSpan(string input, DateTime start)
	{
		int num = 0;
		int hours = 0;
		int minutes = 0;
		int seconds = 0;
		Match match = Regex.Match(input, "(\\d+)s", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			seconds = int.Parse(match.Groups[1].ToString());
		}
		match = Regex.Match(input, "(\\d+)m([^o]+|$)", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			minutes = int.Parse(match.Groups[1].ToString());
		}
		match = Regex.Match(input, "(\\d+)h", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			hours = int.Parse(match.Groups[1].ToString());
		}
		match = Regex.Match(input, "(\\d+)d", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			num = int.Parse(match.Groups[1].ToString());
		}
		match = Regex.Match(input, "(\\d+)w", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			int num2 = int.Parse(match.Groups[1].ToString());
			num += num2 * 7;
		}
		match = Regex.Match(input, "(\\d+)mo", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			int months = int.Parse(match.Groups[1].ToString());
			int days = (start.AddMonths(months) - start).Days;
			num += days;
		}
		match = Regex.Match(input, "(\\d+)y", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			int value = int.Parse(match.Groups[1].ToString());
			int days2 = (start.AddYears(value) - start).Days;
			num += days2;
		}
		return new TimeSpan(num, hours, minutes, seconds);
	}

	public bool TimeSpanNeedsToBeReparsedEachTime(string input)
	{
		Match match = Regex.Match(input, "(\\d+)mo", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			return true;
		}
		match = Regex.Match(input, "(\\d+)y", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			return true;
		}
		return false;
	}

	private void Awake()
	{
		if (sInst != null)
		{
			Debug.LogError("Multiple Instance");
		}
		sInst = this;
	}

	private IEnumerator Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		while (UpdateMgr.Inst == null)
		{
			yield return null;
		}
		UpdateMgr.Inst.StartSequence(null, DownloadData(true), SequenceType.RealTime, true);
	}

	private void OnApplicationPause(bool pause)
	{
		if (isInitialized && !pause)
		{
			UpdateMgr.Inst.StartSequence(null, DownloadData(false), SequenceType.RealTime, true);
		}
	}

	private IEnumerator DownloadData(bool force)
	{
		string json = ScopedPrefs.GetString(SAVE_KEY, string.Empty);
		if (!force)
		{
			string lastDownloadTimeString = ScopedPrefs.GetString(SAVE_TIME_KEY, string.Empty);
			DateTime lastDownloadTime = DateTime.MinValue;
			if (lastDownloadTimeString != string.Empty)
			{
				lastDownloadTime = DateTime.Parse(lastDownloadTimeString);
			}
			TimeSpan timeSinceLastDownload = DateTime.Now - lastDownloadTime;
			if (timeSinceLastDownload < TimeSpan.FromMinutes(3.0))
			{
				UpdateLiveOps();
				yield break;
			}
		}
		for (int i = 0; i < 1; i++)
		{
			WWW www = null;
			try
			{
				www = new WWW(url);
			}
			catch
			{
				Debug.LogError("Error loading live ops data: " + url);
				break;
			}
			if (www == null)
			{
				Debug.LogError("Error loading live ops data2: " + url);
				break;
			}
			bool isTimedOut = false;
			float startTime = Time.realtimeSinceStartup;
			while (!www.isDone && www.error == null)
			{
				yield return null;
				float diff = Time.realtimeSinceStartup - startTime;
				if (diff > timeOut)
				{
					isTimedOut = true;
					break;
				}
			}
			if (isTimedOut)
			{
				Debug.LogError("live ops data time out");
				break;
			}
			if (www.error != null)
			{
				Debug.LogError("live ops data error: " + www.error);
				break;
			}
			ScopedPrefs.SetString(value: www.text, key: SAVE_KEY);
			ScopedPrefs.SetString(SAVE_TIME_KEY, DateTime.Now.ToString());
			ScopedPrefs.Save();
		}
		UpdateLiveOps();
		isInitialized = true;
	}

	private void UpdateLiveOps()
	{
		LevelDatabase.Inst.RestoreData();
		if ((bool)StoreUI2.Inst)
		{
			StoreUI2.Inst.RestoreData();
		}
		string json = ScopedPrefs.GetString(SAVE_KEY, string.Empty);
		DateTime dateTime = DateTime.MaxValue;
		Hashtable hashtable = Verify(json);
		if (hashtable == null)
		{
			return;
		}
		if (hashtable.ContainsKey("levels"))
		{
			ArrayList arrayList = hashtable["levels"] as ArrayList;
			UpdateLevelDatabase(arrayList);
			DateTime nextEventTime = GetNextEventTime(arrayList);
			if (nextEventTime < dateTime)
			{
				dateTime = nextEventTime;
			}
		}
		if (hashtable.ContainsKey("storeitems"))
		{
			ArrayList arrayList2 = hashtable["storeitems"] as ArrayList;
			UpdateStoreUI2(arrayList2);
			DateTime nextEventTime2 = GetNextEventTime(arrayList2);
			if (nextEventTime2 < dateTime)
			{
				dateTime = nextEventTime2;
			}
		}
		if (hashtable.ContainsKey("misc"))
		{
			ArrayList arrayList3 = hashtable["misc"] as ArrayList;
			int count = arrayList3.Count;
			for (int i = 0; i < count; i++)
			{
				Hashtable hashtable2 = arrayList3[i] as Hashtable;
				string key = hashtable2["_eventName"] as string;
				misc[key] = hashtable2;
			}
		}
		if (dateTime < DateTime.MaxValue)
		{
			StartCoroutine(UpdateTimer((long)(dateTime - DateTime.Now).TotalSeconds));
		}
	}

	private IEnumerator UpdateTimer(long secs)
	{
		yield return new WaitForSeconds(secs);
		UpdateLiveOps();
	}

	private DateTime GetNextEventTime(ArrayList events)
	{
		int count = events.Count;
		DateTime dateTime = DateTime.MaxValue;
		for (int i = 0; i < count; i++)
		{
			Hashtable nextEvent = events[i] as Hashtable;
			DateTime nextEventTime = GetNextEventTime(nextEvent);
			if (nextEventTime < dateTime)
			{
				dateTime = nextEventTime;
			}
		}
		return dateTime;
	}

	private DateTime GetNextEventTime(Hashtable nextEvent)
	{
		string text = nextEvent["_startDate"] as string;
		string text2 = nextEvent["_endDate"] as string;
		string text3 = nextEvent["_duration"] as string;
		string text4 = nextEvent["_recurring"] as string;
		DateTime now = DateTime.Now;
		IFormatProvider provider = new CultureInfo("en-US", true);
		DateTime dateTime = DateTime.MinValue;
		DateTime dateTime2 = DateTime.MaxValue;
		if (!IsNullOrWhiteSpace(text))
		{
			dateTime = DateTime.Parse(text, provider);
		}
		if (!IsNullOrWhiteSpace(text2))
		{
			dateTime2 = DateTime.Parse(text2, provider);
		}
		if (dateTime2 < now)
		{
			return DateTime.MaxValue;
		}
		if (now < dateTime)
		{
			return dateTime;
		}
		if (IsNullOrWhiteSpace(text3))
		{
			return dateTime2;
		}
		TimeSpan timeSpan = ParseTimeSpan(text3, dateTime);
		if (IsNullOrWhiteSpace(text4))
		{
			if (now < dateTime + timeSpan)
			{
				return dateTime + timeSpan;
			}
			return DateTime.MaxValue;
		}
		DateTime dateTime3 = dateTime;
		DateTime dateTime4 = dateTime + timeSpan;
		TimeSpan timeSpan2 = ParseTimeSpan(text4, dateTime3);
		bool flag = TimeSpanNeedsToBeReparsedEachTime(text4);
		bool flag2 = TimeSpanNeedsToBeReparsedEachTime(text3);
		int num = 1;
		while (dateTime3 < dateTime2)
		{
			if (now < dateTime3)
			{
				return dateTime3;
			}
			if (now < dateTime4)
			{
				return dateTime4;
			}
			if (timeSpan == TimeSpan.Zero || timeSpan2 == TimeSpan.Zero)
			{
				break;
			}
			dateTime3 += timeSpan2;
			dateTime4 = dateTime3 + timeSpan;
			if (dateTime4 > dateTime2)
			{
				dateTime4 = dateTime2;
			}
			else
			{
				if (flag)
				{
					timeSpan2 = ParseTimeSpan(text4, dateTime3);
				}
				if (flag2)
				{
					timeSpan = ParseTimeSpan(text3, dateTime3);
				}
			}
			num++;
			if (num > 4096)
			{
				Debug.LogError("Too much recurring...");
				break;
			}
		}
		return DateTime.MaxValue;
	}

	private Hashtable Verify(string json)
	{
		Hashtable hashtable = JSON.JsonDecode(json) as Hashtable;
		if (hashtable == null)
		{
			Debug.LogError("Invalid data");
			return null;
		}
		string text = hashtable["signature"] as string;
		string text2 = hashtable["content"] as string;
		if (text == null || text2 == null)
		{
			Debug.LogError("Invalid data");
			return null;
		}
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		rSACryptoServiceProvider.FromXmlString(PUBLIC_KEY);
		RSAPKCS1SignatureDeformatter rSAPKCS1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rSACryptoServiceProvider);
		rSAPKCS1SignatureDeformatter.SetHashAlgorithm("SHA1");
		byte[] bytes = Encoding.UTF8.GetBytes(text2);
		byte[] rgbSignature = Convert.FromBase64String(text);
		SHA1 sHA = new SHA1CryptoServiceProvider();
		if (sHA == null)
		{
			Debug.LogError("masaki, fix this!");
			return null;
		}
		byte[] rgbHash = sHA.ComputeHash(bytes);
		if (!rSAPKCS1SignatureDeformatter.VerifySignature(rgbHash, rgbSignature))
		{
			return null;
		}
		return JSON.JsonDecode(text2) as Hashtable;
	}

	private void PrintDate(string title, DateTime dt)
	{
	}

	private int IsInTimeRange(string start, string end, string duration, string recurring, string info)
	{
		DateTime now = DateTime.Now;
		IFormatProvider provider = new CultureInfo("en-US", true);
		DateTime dateTime = DateTime.MinValue;
		DateTime dateTime2 = DateTime.MaxValue;
		if (!IsNullOrWhiteSpace(start))
		{
			dateTime = DateTime.Parse(start, provider);
		}
		if (!IsNullOrWhiteSpace(end))
		{
			dateTime2 = DateTime.Parse(end, provider);
		}
		if (now < dateTime || dateTime2 < now)
		{
			return 0;
		}
		if (IsNullOrWhiteSpace(duration))
		{
			return 1;
		}
		DateTime dateTime3 = dateTime;
		TimeSpan timeSpan = ParseTimeSpan(duration, dateTime3);
		DateTime dateTime4 = dateTime + timeSpan;
		TimeSpan timeSpan2 = TimeSpan.Zero;
		bool flag = false;
		bool flag2 = TimeSpanNeedsToBeReparsedEachTime(duration);
		if (!IsNullOrWhiteSpace(recurring))
		{
			timeSpan2 = ParseTimeSpan(recurring, dateTime3);
			flag = TimeSpanNeedsToBeReparsedEachTime(recurring);
		}
		int num = 1;
		while (dateTime3 < dateTime2)
		{
			if (dateTime3 <= now && now < dateTime4)
			{
				return num;
			}
			if (timeSpan == TimeSpan.Zero || timeSpan2 == TimeSpan.Zero)
			{
				break;
			}
			dateTime3 += timeSpan2;
			dateTime4 = dateTime3 + timeSpan;
			if (dateTime4 > dateTime2)
			{
				dateTime4 = dateTime2;
			}
			else
			{
				if (flag)
				{
					timeSpan2 = ParseTimeSpan(recurring, dateTime3);
				}
				if (flag2)
				{
					timeSpan = ParseTimeSpan(duration, dateTime3);
				}
			}
			num++;
			if (now < dateTime3)
			{
				break;
			}
			if (num > 4096)
			{
				Debug.LogError("Too much recurring...\n" + info);
				break;
			}
		}
		return 0;
	}

	private void UpdateLevelDatabase(ArrayList levels)
	{
		LevelDatabase inst = LevelDatabase.Inst;
		int count = levels.Count;
		tags = new LevelTagData[0];
		dictTags = new Dictionary<string, LevelTagData>();
		levelEventIdLookup = new Dictionary<KeyValuePair<string, string>, string>();
		for (int i = 0; i < count; i++)
		{
			Hashtable hashtable = levels[i] as Hashtable;
			string text = hashtable["_levelName"] as string;
			string start = hashtable["_startDate"] as string;
			string end = hashtable["_endDate"] as string;
			string duration = hashtable["_duration"] as string;
			string recurring = hashtable["_recurring"] as string;
			string eventName = hashtable["_eventName"] as string;
			string stringTags = hashtable["_tags"] as string;
			string text2 = hashtable["_eventName"] as string;
			text2 = text2 + "_" + text;
			int num = IsInTimeRange(start, end, duration, recurring, text2);
			if (num <= 0)
			{
				continue;
			}
			AddTagData(text, stringTags, eventName, num);
			if (text == "global")
			{
				LevelData[] data = inst.data;
				foreach (LevelData target in data)
				{
					UpdateClass(target, hashtable);
				}
			}
			else
			{
				LevelData levelData = inst[text];
				if (levelData == null)
				{
					Debug.LogError("level: " + text + " does not exist in LevelDatabase.prefab");
				}
				else
				{
					UpdateClass(levelData, hashtable);
				}
			}
		}
	}

	private void UpdateStoreUI2(ArrayList items)
	{
		StoreUI2 inst = StoreUI2.Inst;
		int count = items.Count;
		for (int i = 0; i < count; i++)
		{
			Hashtable hashtable = items[i] as Hashtable;
			string text = hashtable["_itemID"] as string;
			string start = hashtable["_startDate"] as string;
			string end = hashtable["_endDate"] as string;
			string duration = hashtable["_duration"] as string;
			string recurring = hashtable["_recurring"] as string;
			int num = IsInTimeRange(start, end, duration, recurring, text);
			if (num <= 0)
			{
				continue;
			}
			if (text == "global")
			{
				StoreUI2.StoreItem[] storeItems = inst.storeItems;
				foreach (StoreUI2.StoreItem target in storeItems)
				{
					UpdateClass(target, hashtable);
				}
				continue;
			}
			bool flag = false;
			StoreUI2.StoreItem[] storeItems2 = inst.storeItems;
			foreach (StoreUI2.StoreItem storeItem in storeItems2)
			{
				if (storeItem.ID == text)
				{
					UpdateClass(storeItem, hashtable);
					flag = true;
				}
			}
			if (!flag)
			{
				Debug.LogError("item: " + text + " does not exist in StoreUI2.prefab");
			}
		}
	}

	private bool IsNullOrWhiteSpace(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		return string.IsNullOrEmpty(value.Trim());
	}

	private void UpdateClass<T>(T target, Hashtable data)
	{
		Type typeFromHandle = typeof(T);
		FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Type fieldType = fieldInfo.FieldType;
			if (!data.ContainsKey(fieldInfo.Name))
			{
				continue;
			}
			string text = data[fieldInfo.Name].ToString();
			if (IsNullOrWhiteSpace(text))
			{
				continue;
			}
			if (fieldType.IsEnum)
			{
				bool flag = false;
				foreach (object value in Enum.GetValues(fieldType))
				{
					if (value.ToString() == text)
					{
						fieldInfo.SetValue(target, value);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Debug.LogError("unknown enum string: " + text + " for " + fieldType.FullName);
				}
			}
			else if (fieldType == typeof(bool))
			{
				string text2 = text.ToLower().Replace(" ", string.Empty).Replace("\t", string.Empty);
				if (text2.Contains("true") || text2.Contains("yes") || text2.Contains("on") || text2 == "x")
				{
					fieldInfo.SetValue(target, true);
				}
				else if (text2.Contains("false") || text2.Contains("no") || text2.Contains("off"))
				{
					fieldInfo.SetValue(target, false);
				}
				else
				{
					Debug.LogError("unknown bool string: " + text2);
				}
			}
			else if (fieldType == typeof(float))
			{
				float result = 0f;
				if (float.TryParse(text, out result))
				{
					fieldInfo.SetValue(target, result);
				}
				else
				{
					Debug.LogError("unknown float string: " + text);
				}
			}
			else if (fieldType == typeof(double))
			{
				double result2 = 0.0;
				if (double.TryParse(text, out result2))
				{
					fieldInfo.SetValue(target, result2);
				}
				else
				{
					Debug.LogError("unknown double string: " + text);
				}
			}
			else if (fieldType == typeof(int))
			{
				int result3 = 0;
				if (int.TryParse(text, out result3))
				{
					fieldInfo.SetValue(target, result3);
				}
				else
				{
					Debug.LogError("unknown int string: " + text);
				}
			}
			else if (fieldType == typeof(string))
			{
				fieldInfo.SetValue(target, text);
			}
			else
			{
				Debug.LogError("Unknown Type: " + fieldType.FullName);
			}
		}
	}
}
