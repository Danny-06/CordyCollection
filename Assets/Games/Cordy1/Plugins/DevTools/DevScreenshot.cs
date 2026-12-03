using System;
using System.Collections;
using UnityEngine;

// Port test helper. Does nothing unless the player is started with:  -devshot <path prefix> [-devshotTimes 5,15,30]
// It then saves <prefix>_<n>.png at the given times (seconds) and quits after the last one.
//
// -devtaps "time:x,y[>x2,y2][:hold[:finger]];..."   presses the screen without a person: at 'time' seconds a
//    finger goes down at x,y (0..1 across and up the game area, 0,0 = bottom left), optionally slides to
//    x2,y2, and lifts after 'hold' seconds (default 0.15). 'finger' (0-3) allows several at once.
// -devdump    also logs the cameras, renderers and shaders in the scene at every screenshot.
public class DevScreenshot : MonoBehaviour
{
	private struct Tap
	{
		public float time;
		public float hold;
		public Vector2 from;
		public Vector2 to;
		public int finger;
	}

	private string mPrefix;
	private float[] mTimes = new float[] { 6f, 16f, 30f };
	private Tap[] mTaps = new Tap[0];
	private int[] mTapState = new int[0];
	private float[] mTapBegan = new float[0];
	private int[] mTapFrames = new int[0];
	private readonly bool[] mHeld = new bool[PortTouch.ScriptedFingers];
	private readonly Vector2[] mPos = new Vector2[PortTouch.ScriptedFingers];
	private float mStart;

	private static float Num(string text)
	{
		return float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
	}

	private static Vector2 Point(string text)
	{
		string[] xy = text.Split(',');
		return new Vector2(Num(xy[0]), Num(xy[1]));
	}

	private void ParseTaps(string text)
	{
		string[] entries = text.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		mTaps = new Tap[entries.Length];
		mTapState = new int[entries.Length];
		mTapBegan = new float[entries.Length];
		mTapFrames = new int[entries.Length];
		for (int i = 0; i < entries.Length; i++)
		{
			string[] parts = entries[i].Split(':');
			string[] ends = parts[1].Split('>');
			Tap tap = new Tap();
			tap.time = Num(parts[0]);
			tap.from = Point(ends[0]);
			tap.to = ends.Length > 1 ? Point(ends[1]) : tap.from;
			tap.hold = parts.Length > 2 ? Num(parts[2]) : 0.15f;
			tap.finger = parts.Length > 3 ? int.Parse(parts[3]) : 0;
			mTaps[i] = tap;
		}
	}

	private void Update()
	{
		if (mTaps.Length == 0)
		{
			return;
		}
		float now = Time.realtimeSinceStartup - mStart;
		for (int f = 0; f < mHeld.Length; f++)
		{
			mHeld[f] = false;
		}
		for (int i = 0; i < mTaps.Length; i++)
		{
			if (mTapState[i] == 2 || now < mTaps[i].time)
			{
				continue;
			}
			if (mTapState[i] == 0)
			{
				mTapState[i] = 1;
				mTapBegan[i] = now;
				mTapFrames[i] = 0;
				Debug.Log("[DevTap] " + mTaps[i].from + (mTaps[i].to != mTaps[i].from ? " > " + mTaps[i].to : "") + " at " + now.ToString("0.00") + "s, scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
			}
			mTapFrames[i]++;
			float k = Mathf.Clamp01((now - mTapBegan[i]) / Mathf.Max(0.01f, mTaps[i].hold));
			if (k >= 1f && mTapFrames[i] > 3)
			{
				mTapState[i] = 2;
				continue;
			}
			Vector2 p = Vector2.Lerp(mTaps[i].from, mTaps[i].to, k);
			int finger = mTaps[i].finger;
			mHeld[finger] = true;
			mPos[finger] = PortScreen.offset + new Vector2(p.x * PortScreen.width, p.y * PortScreen.height);
		}
		for (int f = 0; f < mHeld.Length; f++)
		{
			PortTouch.SetScriptedFinger(f, mHeld[f], mPos[f]);
		}
	}

	[CordyCollection.GameStart]
	private static void Init()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-devshot");
		if (i < 0 || i + 1 >= args.Length)
		{
			return;
		}
		GameObject go = new GameObject("DevScreenshot");
		DontDestroyOnLoad(go);
		DevScreenshot shot = go.AddComponent<DevScreenshot>();
		shot.mPrefix = args[i + 1];
		shot.mStart = Time.realtimeSinceStartup;
		// A test run must not stop when another window is clicked.
		Application.runInBackground = true;
		int tp = Array.IndexOf(args, "-devtaps");
		if (tp >= 0 && tp + 1 < args.Length)
		{
			shot.ParseTaps(args[tp + 1]);
		}
		int t = Array.IndexOf(args, "-devshotTimes");
		if (t >= 0 && t + 1 < args.Length)
		{
			string[] parts = args[t + 1].Split(',');
			shot.mTimes = new float[parts.Length];
			for (int k = 0; k < parts.Length; k++)
			{
				shot.mTimes[k] = Num(parts[k]);
			}
		}
	}

	// Optional (-devdump): log what is in the scene, to diagnose rendering problems.
	public static void Dump()
	{
		System.Text.StringBuilder sb = new System.Text.StringBuilder("[DevDump]\n");
		foreach (Camera cam in Camera.allCameras)
		{
			sb.AppendLine("camera " + cam.name + " mask 0x" + cam.cullingMask.ToString("X") + " clear " + cam.clearFlags + " bg " + cam.backgroundColor + " depth " + cam.depth + " target " + cam.targetTexture + " pos " + cam.transform.position + " ortho " + cam.orthographic + " near " + cam.nearClipPlane + " far " + cam.farClipPlane);
		}
		int[] perLayer = new int[32];
		int[] visible = new int[32];
		System.Collections.Generic.Dictionary<string, int> shaders = new System.Collections.Generic.Dictionary<string, int>();
		foreach (Renderer r in FindObjectsOfType<Renderer>())
		{
			if (!r.enabled)
			{
				continue;
			}
			perLayer[r.gameObject.layer]++;
			if (r.isVisible)
			{
				visible[r.gameObject.layer]++;
			}
			string s = r.sharedMaterial == null ? "<no material>" : (r.sharedMaterial.shader == null ? "<no shader>" : r.sharedMaterial.shader.name + (r.sharedMaterial.shader.isSupported ? "" : " (UNSUPPORTED)"));
			int n;
			shaders.TryGetValue(s, out n);
			shaders[s] = n + 1;
		}
		for (int l = 0; l < 32; l++)
		{
			if (perLayer[l] > 0)
			{
				sb.AppendLine("layer " + l + " (" + LayerMask.LayerToName(l) + "): " + perLayer[l] + " renderers, " + visible[l] + " visible");
			}
		}
		foreach (System.Collections.Generic.KeyValuePair<string, int> kv in shaders)
		{
			sb.AppendLine("shader " + kv.Key + ": " + kv.Value);
		}
		int li = Array.IndexOf(Environment.GetCommandLineArgs(), "-devlayers");
		Camera main = Camera.main;
		if (li >= 0 && main != null)
		{
			// Render the main camera once per layer group on a magenta background, to see what really draws.
			string prefix = Environment.GetCommandLineArgs()[li + 1];
			int[] masks = new int[] { 1 << 11, 1 << 0, 1 << 13, ~0 };
			string[] names = new string[] { "player", "default", "modal", "all" };
			RenderTexture rt = new RenderTexture(480, 270, 24);
			int oldMask = main.cullingMask;
			CameraClearFlags oldFlags = main.clearFlags;
			Color oldColor = main.backgroundColor;
			for (int k = 0; k < masks.Length; k++)
			{
				main.targetTexture = rt;
				main.clearFlags = CameraClearFlags.SolidColor;
				main.backgroundColor = Color.magenta;
				main.cullingMask = masks[k];
				main.Render();
				RenderTexture.active = rt;
				Texture2D tex = new Texture2D(480, 270, TextureFormat.RGB24, false);
				tex.ReadPixels(new Rect(0, 0, 480, 270), 0, 0);
				tex.Apply();
				RenderTexture.active = null;
				System.IO.File.WriteAllBytes(prefix + "_" + names[k] + ".png", tex.EncodeToPNG());
				sb.AppendLine("layer render " + names[k] + " projParams " + Shader.GetGlobalVector("_ProjectionParams"));
			}
			// Same again for player + default layers, but with a built-in shader on every opaque object.
			sb.AppendLine("globalMaximumLOD " + Shader.globalMaximumLOD + " quality " + QualitySettings.GetQualityLevel() + " proj " + main.projectionMatrix.ToString().Replace("\n", " | "));
			Shader plain = GameScope.FindShader("Hidden/Internal-Colored");
			System.Collections.Generic.List<Material> swapped = new System.Collections.Generic.List<Material>();
			System.Collections.Generic.List<Shader> originals = new System.Collections.Generic.List<Shader>();
			foreach (Renderer r in FindObjectsOfType<Renderer>())
			{
				Material m = r.sharedMaterial;
				if (!r.enabled || m == null || m.shader == null || m.renderQueue > 2500 || swapped.Contains(m))
				{
					continue;
				}
				sb.AppendLine("opaque " + r.GetType().Name + " " + r.name + " layer " + r.gameObject.layer + " active " + r.gameObject.activeInHierarchy + " visible " + r.isVisible + " scale " + r.transform.lossyScale + " pos " + r.transform.position + " shader " + m.shader.name + " supported " + m.shader.isSupported + " shaderLOD " + m.shader.maximumLOD + " passes " + m.passCount);
				swapped.Add(m);
				originals.Add(m.shader);
				if (plain != null)
				{
					m.shader = plain;
				}
			}
			main.targetTexture = rt;
			main.clearFlags = CameraClearFlags.SolidColor;
			main.backgroundColor = Color.magenta;
			main.cullingMask = (1 << 11) | (1 << 0);
			main.Render();
			RenderTexture.active = rt;
			Texture2D tex2 = new Texture2D(480, 270, TextureFormat.RGB24, false);
			tex2.ReadPixels(new Rect(0, 0, 480, 270), 0, 0);
			tex2.Apply();
			RenderTexture.active = null;
			System.IO.File.WriteAllBytes(prefix + "_plainshader.png", tex2.EncodeToPNG());
			for (int k = 0; k < swapped.Count; k++)
			{
				swapped[k].shader = originals[k];
			}
			main.targetTexture = null;
			main.cullingMask = oldMask;
			main.clearFlags = oldFlags;
			main.backgroundColor = oldColor;
		}
		bool hideSky = Array.IndexOf(Environment.GetCommandLineArgs(), "-devnosky") >= 0;
		foreach (Renderer r in FindObjectsOfType<Renderer>())
		{
			if (!r.enabled || !r.isVisible)
			{
				continue;
			}
			Material m = r.sharedMaterial;
			sb.AppendLine("visible " + r.name + " layer " + r.gameObject.layer + " center " + r.bounds.center + " size " + r.bounds.size + " shader " + (m != null && m.shader != null ? m.shader.name + " q" + m.renderQueue : "none") + " tex " + (m != null && m.HasProperty("_MainTex") && m.mainTexture != null ? m.mainTexture.name + " " + m.mainTexture.width + "x" + m.mainTexture.height : "none"));
			if (hideSky && m != null && m.shader != null && m.shader.name.Contains("SkyPanel"))
			{
				r.enabled = false;
			}
		}
		sb.AppendLine("root objects: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().rootCount + ", all transforms " + FindObjectsOfType<Transform>().Length);
		Debug.Log(sb.ToString());
	}

	// The physics and time settings the player is really running with (they come from old-format settings
	// files, so this shows how the current engine read them).
	public static string PhysicsInfo()
	{
		return "[DevPhysics] gravity " + Physics.gravity + ", queriesHitTriggers " + Physics.queriesHitTriggers + ", solverIterations " + Physics.defaultSolverIterations + ", solverVelocityIterations " + Physics.defaultSolverVelocityIterations + ", bounceThreshold " + Physics.bounceThreshold + ", sleepThreshold " + Physics.sleepThreshold + ", contactOffset " + Physics.defaultContactOffset + ", maxAngularSpeed " + Physics.defaultMaxAngularSpeed + ", autoSyncTransforms " + Physics.autoSyncTransforms + ", autoSimulation " + Physics.autoSimulation + ", fixedDeltaTime " + Time.fixedDeltaTime + ", maximumDeltaTime " + Time.maximumDeltaTime + ", quality " + QualitySettings.GetQualityLevel() + " (" + GameScope.QualityNames[QualitySettings.GetQualityLevel()] + "), activeColorSpace " + QualitySettings.activeColorSpace + ", graphics " + SystemInfo.graphicsDeviceType;
	}

	private IEnumerator Start()
	{
		Debug.Log(PhysicsInfo());
		float start = mStart;
		int lastFrame = Time.frameCount;
		float lastTime = Time.realtimeSinceStartup;
		for (int i = 0; i < mTimes.Length; i++)
		{
			while (Time.realtimeSinceStartup - start < mTimes[i])
			{
				yield return null;
			}
			yield return new WaitForEndOfFrame();
			float intervalFps = (Time.frameCount - lastFrame) / Mathf.Max(0.01f, Time.realtimeSinceStartup - lastTime);
			lastFrame = Time.frameCount;
			lastTime = Time.realtimeSinceStartup;
			string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
			UnityEngine.ScreenCapture.CaptureScreenshot(mPrefix + "_" + i + ".png");
			Debug.Log("[DevScreenshot] " + i + " at " + mTimes[i] + "s, scene " + scene + ", timeScale " + Time.timeScale + ", fps since last " + intervalFps.ToString("0.0") + ", focused " + Application.isFocused + ", window " + Screen.width + "x" + Screen.height + ", game area " + PortScreen.width + "x" + PortScreen.height + ", vsync " + QualitySettings.vSyncCount + ", target " + Application.targetFrameRate + ", refresh " + Screen.currentResolution.refreshRateRatio.value.ToString("0.0"));
			System.Text.StringBuilder au = new System.Text.StringBuilder("[DevAudio] listener volume " + AudioListener.volume + ", master setting " + PortCompat.MasterVolume + ", listeners " + FindObjectsOfType<AudioListener>().Length + ", paused " + AudioListener.pause);
			foreach (AudioSource src in FindObjectsOfType<AudioSource>())
			{
				if (src.isPlaying)
				{
					au.Append(" | playing " + src.name + " clip " + (src.clip != null ? src.clip.name : "none") + " volume " + src.volume + " ignoreListenerVolume " + src.ignoreListenerVolume + " spatialBlend " + src.spatialBlend + " mixer " + (src.outputAudioMixerGroup != null));
				}
			}
			Debug.Log(au.ToString());
			if (Array.IndexOf(Environment.GetCommandLineArgs(), "-devdump") >= 0)
			{
				Dump();
			}
			yield return null;
			yield return null;
		}
		Application.Quit();
	}
}
