using System;
using System.Collections.Generic;
using UnityEngine;

public class Flurry : MonoBehaviour
{
	public enum Gender
	{
		MALE = 0,
		FEMALE = 1
	}

	private static string FlurryUniqueApplicationKey = "4M6YUU847FRHQVC6IV56";

	private static Flurry mInst;

	private bool mInSession;

	private bool mEnableLog;

	private AndroidJavaClass mJava;

	public static Flurry Inst
	{
		get
		{
			if (!mInst)
			{
				new GameObject("Flurry(Clone)").AddComponent<Flurry>();
			}
			return mInst;
		}
	}

	private void StartFlurry()
	{
		if (mInSession)
		{
			return;
		}
		if (PortCompat.HasAndroidBridge)
		{
			if (mJava == null)
			{
				mJava = new AndroidJavaClass("com.silvertree.framework.FlurryAgentWrapper");
			}
			mJava.CallStatic("onStartSession", FlurryUniqueApplicationKey, mEnableLog);
		}
		mInSession = true;
		if (mEnableLog)
		{
			Debug.Log("[Flurry] StartFlurry > onStartSession > FlurryUniqueApplicationKey = " + FlurryUniqueApplicationKey);
		}
	}

	private void EndFlurry()
	{
		if (mInSession)
		{
			if (PortCompat.HasAndroidBridge)
			{
				mJava.CallStatic("onEndSession");
			}
			mInSession = false;
			if (mEnableLog)
			{
				Debug.Log("[Flurry] EndFlurry");
			}
		}
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			StartFlurry();
		}
		else
		{
			EndFlurry();
		}
	}

	private void OnApplicationQuit()
	{
		EndFlurry();
	}

	private void Awake()
	{
		if (mInst != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		mInst = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		StartFlurry();
		FlurryHelper.StaticInitialize();
	}

	public void logEvent(string eventId)
	{
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			mJava.CallStatic("logEvent", eventId);
		}
		if (mEnableLog)
		{
			Debug.Log("[Flurry] logEvent > eventId = " + eventId);
		}
	}

	public void logEvent(string eventId, bool timed)
	{
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			mJava.CallStatic("logEvent", eventId, timed);
		}
		if (mEnableLog)
		{
			Debug.Log("[Flurry] logEvent > eventId = " + eventId + " > timed = " + timed);
		}
	}

	public void logEvent(string eventId, Dictionary<string, string> parameters)
	{
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.util.HashMap"))
			{
				IntPtr methodID = AndroidJNIHelper.GetMethodID(androidJavaObject.GetRawClass(), "put", "(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;");
				object[] array = new object[2];
				foreach (KeyValuePair<string, string> parameter in parameters)
				{
					using (AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("java.lang.String", parameter.Key))
					{
						using (AndroidJavaObject androidJavaObject3 = new AndroidJavaObject("java.lang.String", parameter.Value))
						{
							array[0] = androidJavaObject2;
							array[1] = androidJavaObject3;
							AndroidJNI.CallObjectMethod(androidJavaObject.GetRawObject(), methodID, AndroidJNIHelper.CreateJNIArgArray(array));
						}
					}
				}
				mJava.CallStatic("logEvent", eventId, androidJavaObject);
			}
		}
		if (!mEnableLog)
		{
			return;
		}
		string text = string.Empty;
		foreach (KeyValuePair<string, string> parameter2 in parameters)
		{
			string text2 = text;
			text = text2 + "<" + parameter2.Key + ", " + parameter2.Value + "> ";
		}
		Debug.Log("[Flurry] logEvent > eventId = " + eventId + " > parameters = " + text);
	}

	public void logEvent(string eventId, Dictionary<string, string> parameters, bool timed)
	{
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.util.HashMap"))
			{
				IntPtr methodID = AndroidJNIHelper.GetMethodID(androidJavaObject.GetRawClass(), "put", "(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;");
				object[] array = new object[2];
				foreach (KeyValuePair<string, string> parameter in parameters)
				{
					using (AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("java.lang.String", parameter.Key))
					{
						using (AndroidJavaObject androidJavaObject3 = new AndroidJavaObject("java.lang.String", parameter.Value))
						{
							array[0] = androidJavaObject2;
							array[1] = androidJavaObject3;
							AndroidJNI.CallObjectMethod(androidJavaObject.GetRawObject(), methodID, AndroidJNIHelper.CreateJNIArgArray(array));
						}
					}
				}
				mJava.CallStatic("logEvent", eventId, androidJavaObject, timed);
			}
		}
		if (!mEnableLog)
		{
			return;
		}
		string text = string.Empty;
		foreach (KeyValuePair<string, string> parameter2 in parameters)
		{
			string text2 = text;
			text = text2 + "<" + parameter2.Key + ", " + parameter2.Value + "> ";
		}
		Debug.Log("[Flurry] logEvent > eventId = " + eventId + " > parameters = " + text + "timed = " + timed);
	}

	public void endTimedEvent(string eventId)
	{
		if (PortCompat.HasAndroidBridge && mJava != null)
		{
			mJava.CallStatic("endTimedEvent", eventId);
		}
		if (mEnableLog)
		{
			Debug.Log("[Flurry] endTimedEvent > eventId = " + eventId);
		}
	}

	public void onPageView()
	{
		if (PortCompat.HasAndroidBridge && mJava != null) { mJava.CallStatic("onPageView"); }
	}

	public void setUseHttps(bool useHttps)
	{
		if (PortCompat.HasAndroidBridge && mJava != null) { mJava.CallStatic("setUseHttps", useHttps); }
	}

	public void setUserId(string userId)
	{
		if (PortCompat.HasAndroidBridge && mJava != null) { mJava.CallStatic("setUserId", userId); }
	}

	public void setAge(int age)
	{
		if (PortCompat.HasAndroidBridge && mJava != null) { mJava.CallStatic("setAge", age); }
	}

	public void setGender(Gender gender)
	{
		if (PortCompat.HasAndroidBridge && mJava != null) { mJava.CallStatic("setGender", gender); }
	}
}
