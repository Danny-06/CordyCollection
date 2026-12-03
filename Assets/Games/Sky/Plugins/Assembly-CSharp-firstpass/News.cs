using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class News : MonoBehaviour
{
	public enum FeedType
	{
		Disabled = 0,
		Info = 1,
		Link = 2,
		Data = 3,
		Update = 4
	}

	public enum FeedState
	{
		New = 0,
		Pending = 1,
		Read = 2
	}

	public class SavedData : IStorable
	{
		public string ID = string.Empty;

		public FeedState State;

		public int LastDayShowed;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class Feed
	{
		public string ID = string.Empty;

		public bool android;

		public bool ios;

		public FeedType Type = FeedType.Info;

		public float UpdateVersion;

		public string Link = string.Empty;

		public string TitleEnglish = string.Empty;

		public string MessageEnglish = string.Empty;

		public string TitleJapanese = string.Empty;

		public string MessageJapanse = string.Empty;

		public string TitleChinese = string.Empty;

		public string MessageChinese = string.Empty;

		public string TitleKorean = string.Empty;

		public string MessageKorean = string.Empty;

		public string TitleFrench = string.Empty;

		public string MessageFrench = string.Empty;

		public string TitleGerman = string.Empty;

		public string MessageGerman = string.Empty;

		public string TitleItalian = string.Empty;

		public string MessageItalian = string.Empty;

		public string TitleSpanish = string.Empty;

		public string MessageSpanish = string.Empty;

		public string LinkIOS = string.Empty;

		public string TitleEnglishIOS = string.Empty;

		public string MessageEnglishIOS = string.Empty;

		public string TitleJapaneseIOS = string.Empty;

		public string MessageJapanseIOS = string.Empty;

		public string TitleChineseIOS = string.Empty;

		public string MessageChineseIOS = string.Empty;

		public string TitleKoreanIOS = string.Empty;

		public string MessageKoreanIOS = string.Empty;

		public string TitleFrenchIOS = string.Empty;

		public string MessageFrenchIOS = string.Empty;

		public string TitleGermanIOS = string.Empty;

		public string MessageGermanIOS = string.Empty;

		public string TitleItalianIOS = string.Empty;

		public string MessageItalianIOS = string.Empty;

		public string TitleSpanishIOS = string.Empty;

		public string MessageSpanishIOS = string.Empty;

		public FeedState State;

		public int LastDayShowed;

		private string _GetTitle()
		{
			string text = TitleEnglish;
			if (Text.Inst.currentLanguage == Language.Japanese)
			{
				text = TitleJapanese;
			}
			else if (Text.Inst.currentLanguage == Language.Korean)
			{
				text = TitleKorean;
			}
			else if (Text.Inst.currentLanguage == Language.Chinese)
			{
				text = TitleChinese;
			}
			else if (Text.Inst.currentLanguage == Language.French)
			{
				text = TitleFrench;
			}
			else if (Text.Inst.currentLanguage == Language.German)
			{
				text = TitleGerman;
			}
			else if (Text.Inst.currentLanguage == Language.Italian)
			{
				text = TitleItalian;
			}
			else if (Text.Inst.currentLanguage == Language.Spanish)
			{
				text = TitleSpanish;
			}
			if (text == string.Empty)
			{
				text = TitleEnglish;
			}
			return text;
		}

		private string _GetTitleIOS()
		{
			string text = TitleEnglishIOS;
			if (Text.Inst.currentLanguage == Language.Japanese)
			{
				text = TitleJapaneseIOS;
			}
			else if (Text.Inst.currentLanguage == Language.Korean)
			{
				text = TitleKoreanIOS;
			}
			else if (Text.Inst.currentLanguage == Language.Chinese)
			{
				text = TitleChineseIOS;
			}
			else if (Text.Inst.currentLanguage == Language.French)
			{
				text = TitleFrenchIOS;
			}
			else if (Text.Inst.currentLanguage == Language.German)
			{
				text = TitleGermanIOS;
			}
			else if (Text.Inst.currentLanguage == Language.Italian)
			{
				text = TitleItalianIOS;
			}
			else if (Text.Inst.currentLanguage == Language.Spanish)
			{
				text = TitleSpanishIOS;
			}
			if (text == string.Empty)
			{
				text = TitleEnglishIOS;
			}
			return text;
		}

		private string _GetMsg()
		{
			string text = MessageEnglish;
			if (Text.Inst.currentLanguage == Language.Japanese)
			{
				text = MessageJapanse;
			}
			else if (Text.Inst.currentLanguage == Language.Korean)
			{
				text = MessageKorean;
			}
			else if (Text.Inst.currentLanguage == Language.Chinese)
			{
				text = MessageChinese;
			}
			else if (Text.Inst.currentLanguage == Language.French)
			{
				text = MessageFrench;
			}
			else if (Text.Inst.currentLanguage == Language.German)
			{
				text = MessageGerman;
			}
			else if (Text.Inst.currentLanguage == Language.Italian)
			{
				text = MessageItalian;
			}
			else if (Text.Inst.currentLanguage == Language.Spanish)
			{
				text = MessageSpanish;
			}
			if (text == string.Empty)
			{
				text = MessageEnglish;
			}
			return text;
		}

		private string _GetMsgIOS()
		{
			string text = MessageEnglishIOS;
			if (Text.Inst.currentLanguage == Language.Japanese)
			{
				text = MessageJapanseIOS;
			}
			else if (Text.Inst.currentLanguage == Language.Korean)
			{
				text = MessageKoreanIOS;
			}
			else if (Text.Inst.currentLanguage == Language.Chinese)
			{
				text = MessageChineseIOS;
			}
			else if (Text.Inst.currentLanguage == Language.French)
			{
				text = MessageFrenchIOS;
			}
			else if (Text.Inst.currentLanguage == Language.German)
			{
				text = MessageGermanIOS;
			}
			else if (Text.Inst.currentLanguage == Language.Italian)
			{
				text = MessageItalianIOS;
			}
			else if (Text.Inst.currentLanguage == Language.Spanish)
			{
				text = MessageSpanishIOS;
			}
			if (text == string.Empty)
			{
				text = MessageEnglishIOS;
			}
			return text;
		}

		public string GetLink()
		{
			return Link;
		}

		public string GetTitle()
		{
			return _GetTitle();
		}

		public string GetMsg()
		{
			return _GetMsg();
		}
	}

	private const string URL = "http://www.silvertreemedia.com/CordySkyConfig/CordySkyNewsV2.csv";

	private const float MAX_WAIT_TIME = 20f;

	private const int DAY_INTERVAL = 1;

	public const string KEY_SAVE_DATA = "NEWS_mSavedData";

	public const string KEY_SERVER_ACCESS = "NEWS_mLastServerAccess";

	public TextAsset defaultNews;

	[NonSerialized]
	public bool didGetData;

	private static News sInst;

	public Feed[] mFeeds;

	private Dictionary<string, Feed> mDict = new Dictionary<string, Feed>();

	private Dictionary<string, SavedData> mSavedData = new Dictionary<string, SavedData>();

	private int mStartIndex;

	private int mCurrentIndex;

	private int mLastServerAccess;

	public static News Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("News(Clone)").AddComponent<News>();
			}
			return sInst;
		}
	}

	public static CoroutineHandle ShowNews()
	{
		return UpdateMgr.Inst.StartSequence(null, Inst.DoShowNews(PrepareNews()), SequenceType.RealTime);
	}

	public static CoroutineHandle PrepareNews()
	{
		return UpdateMgr.Inst.StartSequence(null, Inst.GetFeedFromServer(), SequenceType.RealTime, true);
	}

	public static CoroutineHandle ShowNews(CoroutineHandle prepareNewsSequence)
	{
		return UpdateMgr.Inst.StartSequence(null, Inst.DoShowNews(prepareNewsSequence), SequenceType.RealTime);
	}

	public static Feed GetFeed(string ID)
	{
		Feed value;
		if (Inst.mDict.TryGetValue(ID, out value))
		{
			return value;
		}
		return null;
	}

	private void Awake()
	{
		if (sInst != null)
		{
			Debug.LogError("duplicated news...");
			base.gameObject.active = false;
		}
		else
		{
			sInst = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			mCurrentIndex = (mStartIndex = 0);
		}
	}

	private IEnumerator Start()
	{
		while (!GamePrefs.sIsLoaded)
		{
			yield return null;
		}
		Load();
		ParseCSV(defaultNews.text);
	}

	private void Load()
	{
		SavedData[] array = GamePrefs.Get<SavedData[]>("NEWS_mSavedData", null);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				mSavedData.Add(array[i].ID, array[i]);
			}
		}
		mLastServerAccess = GamePrefs.Get("NEWS_mLastServerAccess", 0);
	}

	private void Save()
	{
		if (mFeeds != null)
		{
			for (int i = 0; i < mFeeds.Length; i++)
			{
				SavedData value;
				if (mSavedData.TryGetValue(mFeeds[i].ID, out value))
				{
					value.State = mFeeds[i].State;
					value.LastDayShowed = mFeeds[i].LastDayShowed;
					continue;
				}
				value = new SavedData();
				value.ID = mFeeds[i].ID;
				value.State = mFeeds[i].State;
				value.LastDayShowed = mFeeds[i].LastDayShowed;
				mSavedData.Add(value.ID, value);
			}
		}
		if (mSavedData.Count > 0)
		{
			SavedData[] array = new SavedData[mSavedData.Count];
			mSavedData.Values.CopyTo(array, 0);
			GamePrefs.Set("NEWS_mSavedData", array);
		}
		GamePrefs.Set("NEWS_mLastServerAccess", mLastServerAccess);
		GamePrefs.SaveForce();
	}

	private bool ParseCSV(string csv)
	{
		Feed[] array = CSV.Load<Feed>(csv);
		if (array != null)
		{
			if (mSavedData != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					SavedData value;
					if (mSavedData.TryGetValue(array[i].ID, out value))
					{
						array[i].State = value.State;
						array[i].LastDayShowed = value.LastDayShowed;
					}
				}
			}
			mFeeds = array;
			mDict.Clear();
			for (int j = 0; j < mFeeds.Length; j++)
			{
				mDict.Add(mFeeds[j].ID, mFeeds[j]);
			}
			return true;
		}
		return false;
	}

	public IEnumerator GetFeedFromServer()
	{
		bool checkNewNews = false;
		int daysSinceLastServerAccess = (int)DateTime.Today.ToOADate() - mLastServerAccess;
		if (daysSinceLastServerAccess > 1)
		{
			checkNewNews = true;
		}
		if (!checkNewNews && mFeeds != null)
		{
			yield break;
		}
		WWW www = null;
		try
		{
			www = new WWW("http://www.silvertreemedia.com/CordySkyConfig/CordySkyNewsV2.csv");
		}
		catch
		{
		}
		if (www == null)
		{
			yield break;
		}
		bool isTimedOut = false;
		float startTime = Time.realtimeSinceStartup;
		while (!www.isDone && www.error == null)
		{
			yield return null;
			float diff = Time.realtimeSinceStartup - startTime;
			if (diff > 20f)
			{
				isTimedOut = true;
				break;
			}
		}
		if (!isTimedOut && www.error == null && ParseCSV(www.text))
		{
			mLastServerAccess = (int)DateTime.Today.ToOADate();
			didGetData = true;
		}
	}

	private IEnumerator DoShowNews(CoroutineHandle prepareNewsSequence)
	{
		if (prepareNewsSequence != null)
		{
			NewDialog.EnableSpinner(true);
			yield return prepareNewsSequence;
			NewDialog.EnableSpinner(false);
		}
		if (mFeeds == null)
		{
			Debug.Log("no news feed found localy or on server");
		}
		else
		{
			if (mStartIndex >= mFeeds.Length)
			{
				yield break;
			}
			if (mCurrentIndex >= mFeeds.Length)
			{
				mCurrentIndex = mStartIndex;
			}
			while (mCurrentIndex < mFeeds.Length)
			{
				bool needsToShow = false;
				bool end = false;
				if (mFeeds[mCurrentIndex].Type != FeedType.Data && mFeeds[mCurrentIndex].android)
				{
					if (mFeeds[mCurrentIndex].State == FeedState.New)
					{
						needsToShow = true;
					}
					else if (mFeeds[mCurrentIndex].State == FeedState.Pending)
					{
						int today = (int)DateTime.Today.ToOADate();
						int diff = today - mFeeds[mCurrentIndex].LastDayShowed;
						if (diff >= 1)
						{
							needsToShow = true;
						}
					}
				}
				if (needsToShow)
				{
					if (mFeeds[mCurrentIndex].Type == FeedType.Info)
					{
						end = true;
						if (Text.Inst.currentLanguage == Language.Japanese || Text.Inst.currentLanguage == Language.Chinese || Text.Inst.currentLanguage == Language.Korean)
						{
							yield return PlatformDialog.Alert(mFeeds[mCurrentIndex].GetTitle(), mFeeds[mCurrentIndex].GetMsg(), Text.Inst["ok"]);
						}
						else
						{
							yield return NewDialog.Alert(mFeeds[mCurrentIndex].GetTitle(), mFeeds[mCurrentIndex].GetMsg(), Text.Inst["ok"], DialogIcon.None);
						}
						mFeeds[mCurrentIndex].State = FeedState.Read;
						if (mCurrentIndex == mStartIndex)
						{
							mStartIndex++;
						}
					}
					else if (mFeeds[mCurrentIndex].Type == FeedType.Link || mFeeds[mCurrentIndex].Type == FeedType.Update)
					{
						bool skip = false;
						if (mFeeds[mCurrentIndex].Type == FeedType.Update && mFeeds[mCurrentIndex].UpdateVersion < LevelDatabase.Inst.buildVersion)
						{
							skip = true;
							mFeeds[mCurrentIndex].State = FeedState.Read;
							if (mCurrentIndex == mStartIndex)
							{
								mStartIndex++;
							}
						}
						if (!skip)
						{
							end = true;
							if (Text.Inst.currentLanguage == Language.Japanese || Text.Inst.currentLanguage == Language.Chinese || Text.Inst.currentLanguage == Language.Korean)
							{
								bool res = false;
								yield return PlatformDialog.Confirm(mFeeds[mCurrentIndex].GetTitle(), mFeeds[mCurrentIndex].GetMsg(), Text.Inst["yes"], Text.Inst["no"], (bool response) =>
								{
									res = response;
								});
								if (res)
								{
									mFeeds[mCurrentIndex].State = FeedState.Read;
									PortCompat.OpenURL(mFeeds[mCurrentIndex].GetLink());
									if (mCurrentIndex == mStartIndex)
									{
										mStartIndex++;
									}
								}
								else
								{
									mFeeds[mCurrentIndex].State = FeedState.Read;
									if (mCurrentIndex == mStartIndex)
									{
										mStartIndex++;
									}
								}
							}
							else
							{
								int res2 = 1;
								yield return NewDialog.Choice(mFeeds[mCurrentIndex].GetTitle(), mFeeds[mCurrentIndex].GetMsg(), Text.Inst["yes"], Text.Inst["later"], Text.Inst["no"], DialogIcon.None, (int response) =>
								{
									res2 = response;
								});
								switch (res2)
								{
								case 0:
									mFeeds[mCurrentIndex].State = FeedState.Read;
									PortCompat.OpenURL(mFeeds[mCurrentIndex].GetLink());
									if (mCurrentIndex == mStartIndex)
									{
										mStartIndex++;
									}
									break;
								case 1:
									mFeeds[mCurrentIndex].LastDayShowed = (int)DateTime.Today.ToOADate();
									mFeeds[mCurrentIndex].State = FeedState.Pending;
									break;
								case 2:
									mFeeds[mCurrentIndex].State = FeedState.Read;
									if (mCurrentIndex == mStartIndex)
									{
										mStartIndex++;
									}
									break;
								}
							}
						}
					}
					mCurrentIndex++;
					if (end)
					{
						break;
					}
				}
				else
				{
					mCurrentIndex++;
				}
			}
			Save();
		}
	}
}
