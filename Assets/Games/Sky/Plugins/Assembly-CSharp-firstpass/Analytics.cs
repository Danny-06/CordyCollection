using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Analytics : MonoBehaviour
{
	private struct FPSData
	{
		public float mMinFPS;

		public float mMaxFPS;

		public float mAvgFPS;

		public float mAvgAccum;

		public int mUpdateCount;

		public void Init()
		{
			mMinFPS = float.MaxValue;
			mMaxFPS = 0f;
			mAvgFPS = 0f;
			mAvgAccum = 0f;
			mUpdateCount = 0;
		}

		public void Update(float fps)
		{
			if (mMinFPS > fps)
			{
				mMinFPS = fps;
			}
			if (mMaxFPS < fps)
			{
				mMaxFPS = fps;
			}
			mAvgAccum += fps;
			mUpdateCount++;
			mAvgFPS = mAvgAccum / (float)mUpdateCount;
		}
	}

	[Serializable]
	public class SavedData : IStorable
	{
		public int startedDate;

		public int lastPlayedDate;

		public int lastDAUDate;

		public int lastMAUDate;

		public int firstPlayEnd;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	private class DoEventData
	{
		public string action;

		public string label;

		public int count;
	}

	private const float FPS_INTERVAL = 1f;

	public static string SAVED_DATA_KEY = "Analytics";

	public bool autoDispatch = true;

	public int dispatchIntervalInSec = 10;

	public int heapMapIntervalInSec = 1;

	public SavedData savedData;

	private static Analytics sInst;

	private bool mEnableLog;

	private FPSData mGlobalFPS;

	private FPSData mLevelFPS;

	private string mDeviceID;

	private string mPhoneModel;

	private float fpsAccum;

	private int fpsFrames;

	private float fpsTimeLeft;

	private int mCurrentDays;

	private float mSessionStarted;

	private int mGearCount;

	private int mGearCountGamePlay;

	private bool mIsStarted;

	private List<DoEventData> mDoEvents = new List<DoEventData>();

	private AndroidJavaClass mJava;

	public static Analytics Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("Analytics(Clone)").AddComponent<Analytics>();
			}
			return sInst;
		}
	}

	public static bool InstExists
	{
		get
		{
			return sInst != null;
		}
	}

	public void Dispatch()
	{
	}

	public IEnumerator Stop()
	{
		IEnumerator proc = Flush(true);
		while (proc.MoveNext())
		{
			yield return null;
		}
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			mJava.CallStatic("stop");
		}
	}

	public void LevelStarted()
	{
	}

	public void LevelFinished()
	{
	}

	public void Event(string action, string label, int count = 1)
	{
	}

	public void LevelEvent(string action)
	{
	}

	public void GlobalEvent(string action)
	{
	}

	public void DoEvent(string action, string label, int count = 1)
	{
	}

	public void DoPayRelevantEvent(string action, string label, int count = 1)
	{
	}

	public void FirstTimePurchaseEvent(string item)
	{
	}

	public void PurchaseEvent(string item)
	{
	}

	public void RefundEvent(string item)
	{
	}

	private void StartAnalytics()
	{
	}

	private void TrackEvent(string category, string action, string label, int value)
	{
	}

	private void TrackPage(string page)
	{
	}

	private void Awake()
	{
		if (sInst != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		sInst = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Start()
	{
		mIsStarted = true;
		mDeviceID = DeviceInfo.DeviceID;
		mPhoneModel = DeviceInfo.PhoneModel + ":" + DeviceInfo.Version.ToString() + ":SleepyJackVer" + LevelDatabase.Inst.buildVersion;
		StartAnalytics();
		mGlobalFPS.Init();
		mLevelFPS.Init();
		fpsAccum = 0f;
		fpsFrames = 0;
		fpsTimeLeft = 1f;
		TrackEvent(mPhoneModel, "Booted", mDeviceID, 1);
		savedData = GamePrefs.Get(SAVED_DATA_KEY, new SavedData());
		int num = (int)DateTime.Today.ToOADate();
		if (savedData.startedDate == 0)
		{
			mCurrentDays = 1;
			savedData.startedDate = num;
		}
		else
		{
			mCurrentDays = num - savedData.startedDate + 1;
		}
		mSessionStarted = Time.realtimeSinceStartup;
		if (savedData.lastPlayedDate != 0)
		{
			int num2 = num - savedData.lastPlayedDate;
			if (num2 > 0)
			{
				string text = "returned_day" + num2;
			}
		}
		savedData.lastPlayedDate = num;
		int num3 = num - savedData.lastDAUDate;
		if (num3 > 0)
		{
			savedData.lastDAUDate = num;
		}
		int num4 = num - savedData.lastMAUDate;
		if (num4 > 30)
		{
			savedData.lastMAUDate = num;
		}
		GamePrefs.Set(SAVED_DATA_KEY, savedData);
	}

	public void IncrementGearCount(int gain)
	{
	}

	public void ReportGaerCountGamePlay()
	{
	}

	public void StartDispatchData()
	{
	}

	private IEnumerator Flush(bool endOfGame)
	{
		yield return null;
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			mSessionStarted = Time.realtimeSinceStartup;
		}
	}

	private void Update()
	{
	}

	public void MarkFirstPlayEnd()
	{
		savedData.firstPlayEnd++;
		GamePrefs.Set(SAVED_DATA_KEY, savedData);
	}

	public void Track1stRun(string label)
	{
	}
}
