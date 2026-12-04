using UnityEngine;

// Added during the port. The original game talks to a Java plugin (com.silvertree.cordy.*) for saved games,
// billing, analytics, dialogs and device info, and reads its extra data (resources.csv, Bootstrap.assetBundle)
// straight out of its own APK. Neither exists in this project, so those calls are replaced by fallbacks.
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

	// The original store sold level packs and outfits for real money through Android billing.
	// That service does not exist in this port. When true (and the Java plugin is absent), choosing one of
	// those items simply grants it. Set to false to make them unavailable instead.
	public const bool FreeStore = true;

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

	// At start-up the original asked its publisher's server for news and "new version available" messages.
	// When false that request is not made and the game uses its built-in offline defaults.
	public const bool AllowOnlineConfig = false;

	// The original kept resources.csv and Bootstrap.assetBundle (hats and colours) in the APK folder
	// assets/cordy_asset_data. In this project the csv and the bundle's contents live in
	// Assets/Resources/Bootstrap and are loaded from there by name. listing.csv (the store's items and prices,
	// which the original downloaded from its server at every start) is kept there as well.
	public const string BundledFolder = "Bootstrap/";

	// Contents of a data file that used to sit next to the asset bundle (for example "resources.csv").
	public static byte[] ReadBundledFile(string path)
	{
		string name = System.IO.Path.GetFileNameWithoutExtension(path);
		TextAsset asset = GameResources.Load<TextAsset>(BundledFolder + name);
		if (asset == null)
		{
			Debug.LogError("[Port] bundled file not found: " + path);
			return new byte[0];
		}
		return asset.bytes;
	}

	// Overall loudness of the game, 0..1. The original mix is tuned for phone speakers and is loud on a PC.
	// The starting value is DefaultMasterVolume; on desktop, Page Up / Page Down change it in steps while
	// playing and the choice is remembered.
	public const float DefaultMasterVolume = 0.3f;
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

	// Set by the game's own Quit button (QuitGame.Quit), which saves everything itself.
	public static bool SavedByGameOnExit;

	[CordyCollection.GameStart]
	private static void HookWindowClose()
	{
#if UNITY_STANDALONE
		Application.quitting += SaveOnWindowClose;
#endif
	}

	// Cordy Collection: leaving for the game selection saves like closing the window does.
	[CordyCollection.GameExit]
	private static void SaveOnLeave()
	{
#if UNITY_STANDALONE
		Application.quitting -= SaveOnWindowClose;
#endif
		SaveOnWindowClose();
	}

	// On the way out, the original wrote the saved game, the inventory and the equipped outfit only from its
	// own Quit button. A desktop window is usually closed with its title bar button or Alt+F4, which never
	// reaches that code (an outfit put on since the last change of level was then forgotten), so the same
	// three saves are made here. Nothing is written until the game has read its saved data: closing the
	// window during start-up must not replace a saved game with an empty one.
	private static void SaveOnWindowClose()
	{
		if (SavedByGameOnExit || MetagameHelper.loadedLevelName == "Bootstrap")
		{
			return;
		}
		try
		{
			if (SaveManager.Inst.IsDataLoaded)
			{
				SaveManager.Inst.SaveDataSync();
			}
			if (InventoryMgr.Inst.IsDataLoaded)
			{
				Finish(InventoryMgr.Inst.Save());
			}
			if (EquipMgr.IsDataLoaded)
			{
				Finish(EquipMgr.Inst.Save());
			}
			ScopedPrefs.Save();
			Debug.Log("[Port] saved on closing the window");
		}
		catch (System.Exception e)
		{
			Debug.LogException(e);
		}
	}

	// Runs a save to its end. One normally finishes within a few steps; if it is waiting for a read that is
	// still under way, give up rather than hang (nothing has changed yet in that case).
	private static void Finish(System.Collections.IEnumerator work)
	{
		for (int i = 0; i < 2000 && work.MoveNext(); i++)
		{
		}
	}

	// ---- The wheels of the blocks Cordy pulls ----
	// A pullable block rides on two wheel colliders (PullableBlock also uses them to feel the ground). Their
	// spring in the original data (0.75) could never carry a block: in the original engine (PhysX 2.8) a block
	// simply sat on the hard end stop of its suspension, pressed down by its own weight, and rolled freely.
	// The same data behaves differently in this Unity version:
	//  - a suspension now always pushes up with the weight resting on it, whatever its length. With next to
	//    no spring a block therefore floats: it bounces on the end stop, tips over when Cordy pushes it and
	//    is not held down by anything;
	//  - tire friction is worked out from that load and is noisy near standstill, which rocks a resting block
	//    and lets it wander off (far enough to get out of Cordy's reach while he stands next to it);
	//  - a wheel that stands still without drive torque gets locked in place ("sticky tire").
	// So the wheels get: a spring stiff enough to hold the block at a fixed height just above the end stop
	// (the block scripts compare that height with Cordy's, see CordyPull), a light damper, no tire friction,
	// a drive torque far too small to turn anything (its only effect is that the lock stays off), and one
	// suspension step per physics step (with more, the damper works against the spring and the block sinks).
	// Spring and damper are per kg of block so that a block of another mass behaves the same.
	public const float BlockWheelSpringPerKg = 2000f;
	public const float BlockWheelDamperPerKg = 4f;

	// How far above the suspension's end stop a block rests. With the block's own shape this puts its origin
	// 0.525 above the ground (the end stop is at 0.505, where it rested originally).
	public const float BlockWheelRestExtension = 0.02f;

	// Called by PullableBlock.Start for each of its wheels. restorationPower is the block's own setting: the
	// block script pulls each grounded wheel towards the ground with that acceleration, which the spring has
	// to make up for (the block's weight is carried by the suspension itself, see above).
	public static void TuneBlockWheel(WheelCollider wheel, Rigidbody body, float restorationPower)
	{
		float mass = body.mass;
		JointSpring spring = wheel.suspensionSpring;
		spring.spring = BlockWheelSpringPerKg * mass;
		spring.damper = BlockWheelDamperPerKg * mass;
		// targetPosition: 0 is the suspension fully extended, 1 fully compressed.
		float rest = BlockWheelRestExtension + restorationPower * mass / spring.spring;
		spring.targetPosition = Mathf.Clamp01(1f - rest / wheel.suspensionDistance);
		wheel.suspensionSpring = spring;
		WheelFrictionCurve friction = wheel.forwardFriction;
		friction.stiffness = 0f;
		wheel.forwardFriction = friction;
		friction = wheel.sidewaysFriction;
		friction.stiffness = 0f;
		wheel.sidewaysFriction = friction;
		wheel.motorTorque = 0.0001f;
		wheel.ConfigureVehicleSubsteps(5f, 1, 1);
	}

	// A wheel this close to its end stop (or beyond it) counts as standing. A block rests 0.02 above the stop.
	public const float BlockWheelStandingZone = 0.03f;

	// Called by PullableBlock.FixedUpdate once it has read its wheels.
	// In the original engine a standing block was in hard contact with the ground through its wheels, so a
	// sudden downward speed was simply absorbed. The game produces such speeds on purpose: the spring pad on
	// top of a block throws the block down whenever it throws Cordy up, and also whenever the pad touches a
	// ceiling (in Puzzle01-05 that happens the moment the level starts). In this Unity version the end stop
	// of a suspension only pushes back one physics step later, by which time the block has been driven into
	// the ground and comes out thrown aside (in Puzzle01-05 it then rolled down the ramp it starts on).
	// So, for a block standing on both wheels, the downward speed is limited beforehand to what brings it
	// exactly onto the end stop. A block that arrives from a fall is not standing yet and is left alone.
	public static void StopBlockAtWheelStop(Rigidbody body, WheelCollider a, bool groundedA, WheelHit hitA, WheelCollider b, bool groundedB, WheelHit hitB)
	{
		if (!groundedA || !groundedB)
		{
			return;
		}
		Vector3 up = body.rotation * Vector3.up;
		// How far each wheel still is from its end stop (negative: already pushed past it).
		float roomA = Vector3.Dot(a.transform.position - hitA.point, up) - a.radius;
		float roomB = Vector3.Dot(b.transform.position - hitB.point, up) - b.radius;
		if (Mathf.Max(roomA, roomB) > BlockWheelStandingZone)
		{
			return;
		}
		float down = -Vector3.Dot(body.velocity, up);
		float allowed = Mathf.Max(0f, Mathf.Min(roomA, roomB)) / Time.fixedDeltaTime;
		if (down > allowed)
		{
			body.velocity += up * (down - allowed);
		}
	}

	// ---- Hinges that lock when they reach an end stop (HingeLocker) ----
	// Two things differ from the original engine, and both kept such a hinge from locking where it should:
	//  - a hinge limit beyond 177 degrees is cut back to 177. The screen of the last boss (Maze03) turns
	//    half a circle to its stop at 180 and locks there, which starts the fight. It stopped at 177, never
	//    locked, and the level could not go on;
	//  - the original locked a hinge by making its two limits equal, which held it at that angle. Here a
	//    hinge with equal limits is locked at the angle it had when the level started, so the part jumped
	//    back to where it began (the turning cage of Puzzle03-02 and Puzzle03-05).
	// So HingeLocker takes a stop beyond 177 degrees as reached at 177, and a hinge is locked by turning
	// the part onto the angle the original would have held it at (at most 3 degrees more) and fixing it
	// there with a joint of its own.
	// Tried, and no good: "extended limits" (the hinge then measures its angle from another zero, and the
	// part moves by itself when the level starts), and freezing the body (Cordy's swing pushes the part he
	// hangs from with velocity changes, which a frozen body follows and which no limit can then stop).
	public const float HingeStopLimit = 177f;

	// Where a hinge limit really stops the hinge.
	public static float HingeStop(float limit)
	{
		return Mathf.Clamp(limit, -HingeStopLimit, HingeStopLimit);
	}

	// Called by HingeLocker once the hinge has reached a stop: hold it at this angle from now on.
	public static void LockHinge(HingeJoint joint, float angle)
	{
		Rigidbody body = joint.GetComponent<Rigidbody>();
		Transform t = joint.transform;
		Vector3 axis = t.TransformDirection(joint.axis).normalized;
		Vector3 pivot = t.TransformPoint(joint.anchor);
		Quaternion turn = Quaternion.AngleAxis(Mathf.DeltaAngle(joint.angle, angle), axis);
		Vector3 position = pivot + turn * (t.position - pivot);
		Quaternion rotation = turn * t.rotation;
		// The limits have done their work, and one that was cut back to 177 degrees would push against the lock.
		joint.useLimits = false;
		t.position = position;
		t.rotation = rotation;
		body.position = position;
		body.rotation = rotation;
		body.velocity = Vector3.zero;
		body.angularVelocity = Vector3.zero;
		FixedJoint hold = joint.gameObject.AddComponent<FixedJoint>();
		hold.connectedBody = joint.connectedBody;
	}

	// ---- While a level is being closed ----
	// True while the scene this object belongs to is being unloaded.
	// A PlayerTrigger that is switched off tells its listeners that the player has left it and that he is
	// now in the area around it. That also happened while a level was being torn down. In the Planet Core
	// the area around the start then began its lightning effect, whose pieces were created too late to be
	// removed with the level: they stayed in the next scene, where each one failed every frame (some 250
	// errors a second in the log, for as long as that scene stayed open).
	public static bool IsSceneClosing(GameObject go)
	{
		return !go.scene.isLoaded;
	}

	// ---- No in-app purchases ----
	// The original was a free game with a paid full version, single levels, a world, hats and colours for
	// sale. When true, this port is the full game with everything the store sold already owned: no store
	// list is loaded, nothing shows a price or a buy button, and the settings have no purchases switch.
	// (FreeStore above only matters when this is false: the store then works but charges nothing.)
	public const bool GameUnlocked = true;

	private static System.Collections.Generic.HashSet<string> sStoreItems;

	// True for a hat ("p") or colour ("m") that the store sold, as listed in Bootstrap/listing.csv.
	public static bool IsStoreItem(string id)
	{
		if (sStoreItems == null)
		{
			sStoreItems = new System.Collections.Generic.HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
			string text = System.Text.Encoding.UTF8.GetString(ReadBundledFile("listing.csv"));
			foreach (string line in text.Split((char)10))
			{
				string[] fields = line.Trim().Split(',');
				if (fields.Length >= 2 && (fields[0] == "p" || fields[0] == "m"))
				{
					sStoreItems.Add(fields[1].Trim());
				}
			}
		}
		return id != null && sStoreItems.Contains(id);
	}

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

	// Stand-ins for the answers the Java helper (com.silvertree.cordy.CordyHelper) used to give.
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
}
