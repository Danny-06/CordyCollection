using UnityEngine;

public class DeviceInfo
{
	private const float defaultEditorDpi = 160f;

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

	private static string sLanguage = "en";

	private static string sCurrencyCode = string.Empty;

	private static string sPrimaryAccount = string.Empty;

	private static bool slideInfoCached;

	private static bool slideInfoIsEModel;

	private static AndroidJavaObject currentConfig;

	public static int ScreenWidth
	{
		get
		{
			return PortScreen.width;
		}
	}

	public static int ScreenHeight
	{
		get
		{
			return PortScreen.height;
		}
	}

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

	public static bool IsPlaystationPhone
	{
		get
		{
			return PhoneModel.ToLower().Contains("r800") || PhoneModel.ToLower().Contains("z1i");
		}
	}

	// Port: this APK ("Full Unlocked") had IsTV hard-wired to true, which opens every level but also runs the
	// game in its Android TV mode (no on-screen buttons, no skip buttons). See PortCompat.IsTV / AllLevelsUnlocked.
	public static bool IsTV
	{
		get
		{
			return PortCompat.IsTV;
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
			if (sVersion == ANDROID_VERSION.NOT_INITIALIZED && !PortCompat.HasAndroidBridge)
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
			if (sCPUMHz == 0 && !PortCompat.HasAndroidBridge)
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
			if (!PortCompat.HasAndroidBridge)
			{
				return !Application.isMobilePlatform;
			}
			AndroidJavaObject helper = GetHelper();
			return helper.Call<bool>("doesKeyBoardExist", new object[0]);
		}
	}

	public static bool IsSlideOpen
	{
		get
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return false;
			}
			AndroidJavaObject helper = GetHelper();
			return helper.Call<bool>("isSlideOpen", new object[0]);
		}
	}

	public static bool IsDecent
	{
		get
		{
			string text = PhoneModel.ToLower();
			if (text.Contains("htc desire") || text.Contains("pc36100") || text.Contains("gt-i8") || text.Contains("gt-i90") || text.Contains("gt-i91"))
			{
				return false;
			}
			return SystemInfo.graphicsMemorySize >= 128 || SystemInfo.systemMemorySize >= 395 || SystemInfo.graphicsDeviceName.ToLower().Contains("tegra") || SystemInfo.processorCount > 1;
		}
	}

	public static string Language
	{
		get
		{
			if (!PortCompat.HasAndroidBridge)
			{
				return PortCompat.LanguageCode();
			}
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.silvertree.framework.PlatformDialog");
			return androidJavaClass.CallStatic<string>("getCurrentLanguage", new object[0]);
		}
	}

	public static string PrimaryAccount
	{
		get
		{
			return GetString(ref sPrimaryAccount, "GetPrimaryAccount");
		}
	}

	public static AndroidJavaObject GetHelper()
	{
		if (sObj == null)
		{
			sObj = new AndroidJavaObject("com.silvertree.framework.Misc");
		}
		return sObj;
	}

	private static string GetString(ref string val, string func)
	{
		if (val == string.Empty && !PortCompat.HasAndroidBridge)
		{
			val = PortCompat.DeviceString(func);
		}
		if (val == string.Empty && PortCompat.HasAndroidBridge)   // port: no Java fallback without the plugin
		{
			AndroidJavaObject helper = GetHelper();
			val = helper.Call<string>(func, new object[0]);
			if (val == null)
			{
				val = string.Empty;
			}
		}
		return val;
	}

	private static float GetFloat(ref float val, string func)
	{
		if (val == 0f && !PortCompat.HasAndroidBridge)
		{
			val = PortCompat.DeviceFloat(func);
		}
		if (val == 0f && PortCompat.HasAndroidBridge)   // port: no Java fallback without the plugin
		{
			AndroidJavaObject helper = GetHelper();
			val = helper.Call<float>(func, new object[0]);
		}
		return val;
	}

	private static bool GetBool(ref int val, string func)
	{
		if (val == -1 && !PortCompat.HasAndroidBridge)
		{
			val = PortCompat.DeviceBool(func) ? 1 : 0;
		}
		if (val == -1 && PortCompat.HasAndroidBridge)   // port: no Java fallback without the plugin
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
		if (val == 0 && !PortCompat.HasAndroidBridge)
		{
			val = PortCompat.DeviceInt(func);
		}
		if (val == 0 && PortCompat.HasAndroidBridge)   // port: no Java fallback without the plugin
		{
			AndroidJavaObject helper = GetHelper();
			val = (int)helper.Call<long>(func, new object[0]);
		}
		return val;
	}

	public static int GetCurrentUsedMemory()
	{
		int val = 0;
		return GetInt(ref val, "getUsedMemory");
	}

	public static string GetCurrencyCode()
	{
		string text = GetString(ref sCurrencyCode, "GetCurrencyCode");
		if (text == string.Empty)
		{
			text = "USD";
		}
		return text;
	}
}
