using UnityEngine;

// Added during the port. The original game talks to a Java plugin (com.silvertree.framework.*) for files,
// billing, analytics, dialogs and device info. That plugin only existed inside the Android APK, so on every
// other platform (and on Android until the plugin is re-added) those calls are replaced by fallbacks.
public static class PortCompat
{
	// True only when the original Java plugin is available. To use it again on Android, add the plugin to
	// Assets/Plugins/Android and add CORDY_ANDROID_JAVA to Player Settings > Scripting Define Symbols.
	public static bool HasAndroidBridge
	{
		get
		{
#if UNITY_ANDROID && !UNITY_EDITOR && CORDY_ANDROID_JAVA
			return true;
#else
			return false;
#endif
		}
	}

	// Android TV mode of the game: played with a gamepad or keys, without on-screen buttons or skip buttons,
	// with gamepad pictures in the tutorial texts. The APK this port comes from had it switched on for good
	// (that is how it was "Full Unlocked"); here it is off so that touch and mouse play work, and the
	// unlocking is done by AllLevelsUnlocked instead. Keyboard keys work either way.
	public const bool IsTV = false;

	// Every level on the world map is open from the start, with no star or gear requirement (what the
	// "Full Unlocked" APK gave). Set to false for the original progression.
	public const bool AllLevelsUnlocked = true;

	// The title's "More games" icon opened SilverTree's games page, which is gone. Hidden the way the game's
	// TV mode hid it (TitleSequence2, PauseUI). Set to true to show it again.
	public const bool ShowMoreGames = false;

	// The original store sold items for real money through Android billing (Cordy 2: gear packs, costumes,
	// the full game). That service does not exist in this port. When true (and the Java plugin is absent),
	// choosing one of those items simply grants it. Set to false to make them unavailable instead.
	public const bool FreeStore = true;

	// Controls a new player starts with (Cordy Sky's Options.Load uses it). Cordy 2 itself already starts with
	// VirtualGamePad (on-screen buttons), so it does not read this.
	public static readonly ControlScheme DefaultControlScheme = ControlScheme.VirtualGamePad;

	// When true, taking something from the store does not ask for in-app billing to be switched on or for a
	// network connection, and shows no "Thank you for purchasing" message (with FreeStore it costs nothing).
	public const bool NoInAppPurchases = true;

	// The game's links (store pages, Facebook, Twitter, news) point at pages for the original Android
	// release. When false they are not opened; the button still does everything else it did.
	public const bool AllowExternalLinks = false;

	public static void OpenURL(string url)
	{
		if (AllowExternalLinks)
		{
			Application.OpenURL(url);
		}
		else
		{
			Debug.Log("[Port] link not opened: " + url);
		}
	}

	// Overall loudness of the game, 0..1. The original mix is tuned for phone speakers and is loud on a PC.
	// The starting value is DefaultMasterVolume; on desktop, Page Up / Page Down change it in steps while
	// playing and the choice is remembered.
	public const float DefaultMasterVolume = 0.07f;
	private const string MasterVolumeKey = "PortMasterVolume";
	private static float sMasterVolume = -1f;

	public static float MasterVolume
	{
		get
		{
#if UNITY_ANDROID || UNITY_IOS
			return 1f;   // phones: the original mix is made for phone speakers; the phone's volume buttons set the level
#else
			if (sMasterVolume < 0f)
			{
				sMasterVolume = Mathf.Clamp01(ScopedPrefs.GetFloat(MasterVolumeKey, DefaultMasterVolume));
			}
			return sMasterVolume;
#endif
		}
		set
		{
			sMasterVolume = Mathf.Clamp01(value);
			ScopedPrefs.SetFloat(MasterVolumeKey, sMasterVolume);
			ScopedPrefs.Save();
			// Leave the listener alone while the game has muted it (volume 0).
			if (AudioListener.volume > 0f || sMasterVolume == 0f)
			{
				AudioListener.volume = sMasterVolume;
			}
		}
	}

	[CordyCollection.GameStart]
	private static void ApplyMasterVolume()
	{
		AudioListener.volume = MasterVolume;
	}

	// Desktop only: Page Up / Page Down adjust the overall volume. Each press changes it by about a
	// quarter of its current value, so the steps stay useful at the quiet end; below 1% it goes silent.
	public static void HandleVolumeKeys()
	{
#if UNITY_STANDALONE
		bool up = GameInput.GetKeyDown(KeyCode.PageUp);
		bool down = !up && GameInput.GetKeyDown(KeyCode.PageDown);
		if (!up && !down)
		{
			return;
		}
		float current = MasterVolume;
		float next;
		if (up)
		{
			next = current < 0.01f ? 0.01f : Mathf.Min(1f, current / 0.75f);
		}
		else
		{
			next = current * 0.75f;
			if (next < 0.01f)
			{
				next = 0f;
			}
		}
		bool listenerSilent = AudioListener.volume <= 0f;
		MasterVolume = next;
		// The setter leaves a silent listener alone in case the game muted it. If it was only silent
		// because the volume had been turned all the way down, turn it back up here.
		if (up && listenerSilent && sMasterVolumeWasZero)
		{
			AudioListener.volume = MasterVolume;
		}
		sMasterVolumeWasZero = MasterVolume <= 0f;
		Debug.Log("[Port] volume " + (MasterVolume * 100f).ToString("0.0") + "%");
#endif
	}

	private static bool sMasterVolumeWasZero;

	// Frame rate cap for desktop builds. The original ran at a phone's 60 Hz; 0 means no cap.
	public const int DesktopFrameRate = 60;

	// Keeps desktop builds at DesktopFrameRate. Uses the monitor's vertical sync when the refresh rate
	// divides evenly (60 Hz, 120 Hz, 240 Hz: no tearing), otherwise a plain frame limiter.
	// Called every frame because the game re-applies its quality level, which resets vertical sync.
	public static void ApplyDesktopFrameRate()
	{
#if UNITY_STANDALONE
		if (DesktopFrameRate <= 0)
		{
			return;
		}
		double refresh = Screen.currentResolution.refreshRateRatio.value;
		int vsync = 0;
		if (refresh > 1.0)
		{
			double ratio = refresh / DesktopFrameRate;
			int rounded = (int)System.Math.Round(ratio);
			if (rounded >= 1 && rounded <= 4 && System.Math.Abs(ratio - rounded) < 0.02)
			{
				vsync = rounded;
			}
		}
		if (QualitySettings.vSyncCount != vsync)
		{
			QualitySettings.vSyncCount = vsync;
		}
		int target = vsync == 0 ? DesktopFrameRate : -1;
		if (Application.targetFrameRate != target)
		{
			Application.targetFrameRate = target;
		}
#endif
	}

	public static string LanguageCode()
	{
		string picked = CordyCollection.Lang.GameCode;   // Cordy Collection: the language picked in its menu
		if (picked != null)
		{
			return picked;
		}
		// "-lang <code>" on the command line picks the language (es, fr, de, it, ru, ja, ko, zh, en)
		string[] args = System.Environment.GetCommandLineArgs();
		for (int i = 0; i + 1 < args.Length; i++)
		{
			if (args[i] == "-lang")
			{
				return args[i + 1].ToLowerInvariant();
			}
		}
		switch (Application.systemLanguage)
		{
		case SystemLanguage.Japanese: return "ja";
		case SystemLanguage.Korean: return "ko";
		case SystemLanguage.Chinese:
		case SystemLanguage.ChineseSimplified:
		case SystemLanguage.ChineseTraditional: return "zh";
		case SystemLanguage.French: return "fr";
		case SystemLanguage.German: return "de";
		case SystemLanguage.Italian: return "it";
		case SystemLanguage.Spanish: return "es";
		case SystemLanguage.Portuguese: return "pt";
		case SystemLanguage.Russian: return "ru";
		default: return "en";
		}
	}

	public static string DeviceString(string func)
	{
		switch (func)
		{
		case "getPackagePath": return Application.dataPath;
		case "getDeviceID": return SystemInfo.deviceUniqueIdentifier;
		case "getGLVersion": return SystemInfo.graphicsDeviceVersion;
		case "getGLVendor": return SystemInfo.graphicsDeviceVendor;
		case "getGLRendererName": return SystemInfo.graphicsDeviceName;
		case "getPhoneModel": return SystemInfo.deviceModel;
		case "GetCurrencyCode": return "USD";
		default: return "unknown";
		}
	}

	public static float DeviceFloat(string func)
	{
		if (func == "getDPI")
		{
			return Screen.dpi > 0f ? Screen.dpi : 160f;
		}
		return 1f;
	}

	public static bool DeviceBool(string func)
	{
		return false;
	}

	public static int DeviceInt(string func)
	{
		switch (func)
		{
		case "getTotalMemory":
			return (int)Mathf.Min(2000f, SystemInfo.systemMemorySize) * 1024 * 1024;
		case "getUsedMemory":
			return (int)(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() & 0x7FFFFFFF);
		default:
			return 1;
		}
	}

	// The original game frees atlas textures, meshes and costume textures with Resources.UnloadAsset as soon as
	// a menu closes (OptionsUI, PauseUI, NewDialog, the store, ...). Old Unity reloaded an unloaded asset when
	// something drew it again; Unity 2022 does not, so the settings menu, the pause menu and dialogs came up as
	// white boxes. These assets are small, so the port keeps them loaded: every such call comes here instead.
	public static void UnloadAsset(Object asset)
	{
	}
}
