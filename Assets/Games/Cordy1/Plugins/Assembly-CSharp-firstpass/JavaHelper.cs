using UnityEngine;

public class JavaHelper
{
	private static AndroidJavaObject sObj;

	private static float sDPI;

	private static ANDROID_VERSION sVersion = ANDROID_VERSION.NOT_INITIALIZED;

	private static string sDeviceID = string.Empty;

	private static int sTotalMemory;

	private static int sCPUMHz;

	private static string sGLVersion = string.Empty;

	private static string sGLVendor = string.Empty;

	private static string sGLRenderer = string.Empty;

	private static string sPhoneModel = string.Empty;

	private static string sPackagePath = string.Empty;

	private static int sProcessCount;

	private static int sServiceCount;

	private static int sIsBadMultitouch = -1;

	private static int sIsTablet = -1;

	public static bool IsBadMultitouch
	{
		get
		{
			return GetBool(ref sIsBadMultitouch, "IsBadMultitouch");
		}
	}

	public static bool IsTablet
	{
		get
		{
			return GetBool(ref sIsTablet, "isTablet");
		}
	}

	public static float DPI
	{
		get
		{
			return GetFloat(ref sDPI, "getDPI");
		}
	}

	public static ANDROID_VERSION Version
	{
		get
		{
			if (!PortCompat.HasAndroidBridge && sVersion == ANDROID_VERSION.NOT_INITIALIZED)
			{
				sVersion = ANDROID_VERSION.UNKNOWN;
			}
			if (sVersion == ANDROID_VERSION.NOT_INITIALIZED)
			{
				AndroidJavaObject helper = GetHelper();
				int num = helper.Call<int>("getOSVersion", new object[0]);
				if (num >= 1)
				{
					sVersion = (ANDROID_VERSION)num;
				}
				else
				{
					sVersion = ANDROID_VERSION.UNKNOWN;
				}
			}
			return sVersion;
		}
	}

	public static string PackagePath
	{
		get
		{
			return GetString(ref sPackagePath, "getPackagePath");
		}
	}

	public static string DeviceID
	{
		get
		{
			return GetString(ref sDeviceID, "getDeviceID");
		}
	}

	public static string GLVersion
	{
		get
		{
			return GetString(ref sGLVersion, "getGLVersion");
		}
	}

	public static string GLVendor
	{
		get
		{
			return GetString(ref sGLVendor, "getGLVendor");
		}
	}

	public static string GLRendererName
	{
		get
		{
			return GetString(ref sGLRenderer, "getGLRendererName");
		}
	}

	public static string PhoneModel
	{
		get
		{
			return GetString(ref sPhoneModel, "getPhoneModel");
		}
	}

	public static int CPUMHz
	{
		get
		{
			if (!PortCompat.HasAndroidBridge && sCPUMHz == 0)
			{
				sCPUMHz = Mathf.Max(1, SystemInfo.processorFrequency);
			}
			if (sCPUMHz == 0)
			{
				AndroidJavaObject helper = GetHelper();
				string s = helper.Call<string>("getCPUHz", new object[0]);
				sCPUMHz = int.Parse(s) / 1000;
			}
			return sCPUMHz;
		}
	}

	public static int TotalMemory
	{
		get
		{
			return GetInt(ref sTotalMemory, "getTotalMemory");
		}
	}

	public static int ProcessCount
	{
		get
		{
			return GetInt(ref sProcessCount, "getRunningAppCount");
		}
	}

	public static int ServiceCount
	{
		get
		{
			return GetInt(ref sServiceCount, "getRunningServiceCount");
		}
	}

	public static bool DoesKeyBoardExist
	{
		get
		{
			if (PortCompat.HasAndroidBridge)
			{
				AndroidJavaObject helper = GetHelper();
				return helper.Call<bool>("doesKeyBoardExist", new object[0]);
			}
			return !Application.isMobilePlatform;
		}
	}

	public static bool IsSlideOpen
	{
		get
		{
			if (PortCompat.HasAndroidBridge)
			{
				AndroidJavaObject helper = GetHelper();
				return helper.Call<bool>("isSlideOpen", new object[0]);
			}
			return false;
		}
	}

	private static AndroidJavaObject GetHelper()
	{
		if (sObj == null)
		{
			sObj = new AndroidJavaObject("com.silvertree.cordy.CordyHelper");
		}
		return sObj;
	}

	private static string GetString(ref string val, string func)
	{
		if (!PortCompat.HasAndroidBridge && val == string.Empty)
		{
			val = PortCompat.DeviceString(func);
		}
		if (val == string.Empty)
		{
			AndroidJavaObject helper = GetHelper();
			val = helper.Call<string>(func, new object[0]);
		}
		return val;
	}

	private static float GetFloat(ref float val, string func)
	{
		if (!PortCompat.HasAndroidBridge && val == 0f)
		{
			val = PortCompat.DeviceFloat(func);
		}
		if (val == 0f)
		{
			AndroidJavaObject helper = GetHelper();
			val = helper.Call<float>(func, new object[0]);
		}
		return val;
	}

	private static bool GetBool(ref int val, string func)
	{
		if (!PortCompat.HasAndroidBridge && val == -1)
		{
			val = PortCompat.DeviceBool(func) ? 1 : 0;
		}
		if (val == -1)
		{
			AndroidJavaObject helper = GetHelper();
			if (helper.Call<bool>(func, new object[0]))
			{
				val = 1;
			}
			else
			{
				val = 0;
			}
		}
		return val == 1;
	}

	private static int GetInt(ref int val, string func)
	{
		if (!PortCompat.HasAndroidBridge && val == 0)
		{
			val = PortCompat.DeviceInt(func);
		}
		if (val == 0)
		{
			AndroidJavaObject helper = GetHelper();
			val = (int)helper.Call<long>(func, new object[0]);
		}
		return val;
	}
}
