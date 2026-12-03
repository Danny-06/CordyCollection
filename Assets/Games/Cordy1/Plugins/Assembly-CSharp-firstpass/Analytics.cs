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

	private const float FPS_INTERVAL = 1f;

	public bool autoDispatch = true;

	public int dispatchIntervalInSec = 10;

	public int heapMapIntervalInSec = 1;

	private static Analytics mInst;

	private bool mEnableLog;

	private FPSData mGlobalFPS;

	private FPSData mLevelFPS;

	private string mDeviceID;

	private string mPhoneModel;

	private float fpsAccum;

	private int fpsFrames;

	private float fpsTimeLeft;

	private Cordy mCordy;

	private float heatMapTimeAccum;

	private List<string> mLevelPenetrations = new List<string>();

	private AndroidJavaClass mJava;

	public static Analytics Inst
	{
		get
		{
			if (mInst == null)
			{
				if (MetagameHelper.loadedLevelName == "Bootstrap" || Application.isEditor)
				{
					mInst = SceneHelper.Find<Analytics>();
					if ((bool)mInst)
					{
						goto IL_0073;
					}
				}
				mInst = new GameObject("Analytics", typeof(Analytics)).GetComponent<Analytics>();
				goto IL_0073;
			}
			goto IL_0082;
			IL_0073:
			Object.DontDestroyOnLoad(mInst.gameObject);
			goto IL_0082;
			IL_0082:
			return mInst;
		}
	}

	public void Dispatch()
	{
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			mJava.CallStatic("dispatch");
		}
	}

	public void Quitted()
	{
		TrackEvent(mPhoneModel, "LevelQuited", MetagameHelper.loadedLevelName, 1);
		TrackEvent(mPhoneModel, "TimePlayed", "Total", (int)Time.realtimeSinceStartup);
		TrackEvent(mPhoneModel, "MinFPS", MetagameHelper.loadedLevelName, (int)mGlobalFPS.mMinFPS);
		TrackEvent(mPhoneModel, "MaxFPS", MetagameHelper.loadedLevelName, (int)mGlobalFPS.mMaxFPS);
		TrackEvent(mPhoneModel, "AvgFPS", MetagameHelper.loadedLevelName, (int)mGlobalFPS.mAvgFPS);
		Dispatch();
	}

	public void Stop()
	{
		LevelEnded();
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			mJava.CallStatic("stop");
		}
	}

	public void LevelStarted()
	{
		fpsAccum = 0f;
		fpsFrames = 0;
		fpsTimeLeft = 1f;
		TrackPage(MetagameHelper.loadedLevelName);
		TrackEvent(mPhoneModel, "LevelPlayed", MetagameHelper.loadedLevelName, 1);
		LevelPenetrationEvent("Start");
		mLevelFPS.Init();
	}

	public void LevelFinished(bool isFirstTime)
	{
		if (isFirstTime)
		{
			TrackEvent(mPhoneModel, "LevelPenetrated", MetagameHelper.loadedLevelName, 1);
		}
		else
		{
			TrackEvent(mPhoneModel, "LevelFinished", MetagameHelper.loadedLevelName, 1);
		}
		LevelPenetrationEvent("End");
		TrackEvent(mPhoneModel, "LevelPlayedTime", MetagameHelper.loadedLevelName, (int)Time.timeSinceLevelLoad);
		TrackEvent(mPhoneModel, "LevelMinFPS", MetagameHelper.loadedLevelName, (int)mLevelFPS.mMinFPS);
		TrackEvent(mPhoneModel, "LevelMaxFPS", MetagameHelper.loadedLevelName, (int)mLevelFPS.mMaxFPS);
		TrackEvent(mPhoneModel, "LevelAvgFPS", MetagameHelper.loadedLevelName, (int)mLevelFPS.mAvgFPS);
	}

	public void LevelEnded()
	{
		string loadedLevelName = MetagameHelper.loadedLevelName;
		for (int i = 0; i < mLevelPenetrations.Count; i++)
		{
			TrackEvent(mPhoneModel, "Penetration: " + loadedLevelName, mLevelPenetrations[i], 1);
		}
		mLevelPenetrations.Clear();
	}

	public void LevelEvent(string action)
	{
		TrackEvent(mPhoneModel, action, MetagameHelper.loadedLevelName, 1);
	}

	public void LevelPenetrationEvent(string action)
	{
		mLevelPenetrations.Add(action);
	}

	public void GlobalEvent(string action)
	{
		TrackEvent(mPhoneModel, action, "Global", 1);
	}

	public void FirstTimePurchaseEvent(string item)
	{
		TrackEvent(mPhoneModel, "FirstTimePurchase", item, 1);
	}

	public void PurchaseEvent(string item)
	{
		TrackEvent(mPhoneModel, "Purchase", item, 1);
	}

	public void RefundEvent(string item)
	{
		TrackEvent(mPhoneModel, "Refund", item, 1);
	}

	private void StartAnalytics()
	{
		if (PortCompat.HasAndroidBridge)
		{
			mJava = new AndroidJavaClass("com.silvertree.cordy.AnalyticsWrapper");
			if (autoDispatch)
			{
				mJava.CallStatic("startTracker", 1.512f.ToString(), dispatchIntervalInSec, mEnableLog);
			}
			else
			{
				mJava.CallStatic("startTracker", 1.512f.ToString(), 0, mEnableLog);
			}
		}
	}

	private void TrackEvent(string category, string action, string label, int value)
	{
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			mJava.CallStatic("trackEvent", category, action, label, value);
		}
		if (mEnableLog)
		{
			Debug.Log("[TrackEvent] " + category + " > " + action + " > " + label + " > " + value);
		}
	}

	private void TrackPage(string page)
	{
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			mJava.CallStatic("trackPage", page);
		}
		if (mEnableLog)
		{
			Debug.Log("[TrackPage] " + page);
		}
	}

	private void Awake()
	{
		if (mInst != null)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		mInst = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Start()
	{
		mDeviceID = JavaHelper.DeviceID;
		mPhoneModel = JavaHelper.PhoneModel + ":" + JavaHelper.Version.ToString() + ":CordyVer" + 1.512f;
		StartAnalytics();
		mGlobalFPS.Init();
		mLevelFPS.Init();
		fpsAccum = 0f;
		fpsFrames = 0;
		fpsTimeLeft = 1f;
		TrackEvent(mPhoneModel, "Booted", mDeviceID, 1);
	}

	private int Encode(int val, int clamp)
	{
		if (val < 0)
		{
			val = -val + 1;
			if (val > clamp - 1)
			{
				val = clamp - 1;
			}
			val |= clamp + 1;
		}
		else if (val > clamp)
		{
			val = clamp;
		}
		return val;
	}

	private int EncodePosition(Vector3 position)
	{
		int val = (int)position.x;
		int val2 = (int)position.y;
		int val3 = (int)position.z;
		val = Encode(val, 1023);
		val2 = Encode(val2, 511);
		val3 = Encode(val3, 1023);
		return (val << 21) | (val2 << 11) | val3;
	}

	private Vector3 DecodePosition(int val)
	{
		int num = (val >> 21) & 0x3FF;
		int num2 = (val >> 11) & 0x1FF;
		int num3 = val & 0x3FF;
		if (((val >> 21) & 0x400) != 0)
		{
			num = -num;
		}
		if (((val >> 11) & 0x200) != 0)
		{
			num2 = -num2;
		}
		if ((val & 0x400) != 0)
		{
			num3 = -num3;
		}
		return new Vector3(num, num2, num3);
	}

	private void HeatMap()
	{
		heatMapTimeAccum += Time.deltaTime;
		if (heatMapTimeAccum >= (float)heapMapIntervalInSec)
		{
			if (!mCordy)
			{
				mCordy = Cordy.Inst;
			}
			if ((bool)mCordy)
			{
				Vector3 position = mCordy.transform.position;
				int value = EncodePosition(position);
				TrackEvent(mPhoneModel, "HeatMap", MetagameHelper.loadedLevelName, value);
			}
			heatMapTimeAccum = heatMapTimeAccum;
		}
	}

	private void Update()
	{
		if (Time.deltaTime > 1E-30f)
		{
			fpsTimeLeft -= Time.deltaTime;
			fpsAccum += Time.timeScale / Time.deltaTime;
			fpsFrames++;
		}
		if (fpsTimeLeft <= 0f)
		{
			float fps = fpsAccum / (float)fpsFrames;
			mGlobalFPS.Update(fps);
			mLevelFPS.Update(fps);
			fpsTimeLeft = 1f;
			fpsAccum = 0f;
			fpsFrames = 0;
		}
	}
}
