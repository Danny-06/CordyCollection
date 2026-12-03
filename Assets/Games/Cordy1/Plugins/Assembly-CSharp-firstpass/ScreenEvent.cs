using UnityEngine;

public class ScreenEvent
{
	private static AndroidJavaObject mObj;

	public static void Initialize()
	{
		if (mObj == null && PortCompat.HasAndroidBridge)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.silvertree.cordy.ScreenEvent");
			mObj = androidJavaClass.CallStatic<AndroidJavaObject>("Create", new object[0]);
		}
	}

	public static int GetPhoneLocked()
	{
		if (mObj == null)
		{
			return 0;
		}
		return mObj.Call<int>("IsPhoneUnlocked", new object[0]);
	}
}
