using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

// Port test helper. Does nothing unless the player is started with:  -devremote <folder>
// A script can then drive the running game. Commands are read from <folder>/cmd.txt (one per line, the first
// line "id <n>"); answers are appended to <folder>/out.txt, and <folder>/ack.txt receives <n> once all of the
// commands have been carried out.
//
//   tap x y [hold]             press at x,y (0..1 across and up the game area, 0 0 = bottom left)
//   drag x y x2 y2 [seconds]   press, slide, lift
//   down f x y  /  up f        put scripted finger f (1-3) down and keep it there / lift it
//   wait seconds
//   shot name                  save <folder>/name.png
//   info                       scene, frame rate, what is playing
//   physics                    the physics and time settings in effect
//   buttons [text]             interface sprites whose path contains text (default "btn"), with positions
//   texts                      the text fields being shown
//   dump                       cameras, renderers and shaders (written to the player log)
//   load scene                 go straight to a level, the way the game's own map does
//   where                      where Cordy is, and the colliders below him with what is drawn for them
//   teleport x y z             put Cordy there (test use: stay on the plane he is walking in)
//   bodies text                moving bodies whose path contains text: position, speed, wheels, grounded
//   wheels [name=value ...]    list the wheel colliders; set spring, damper, target, dist, cy, motor, brake,
//                              fstiff, sstiff, wdamp, fapp, mass, radius or sub (substeps) on all of them
//   shake text [seconds]       how far the matching bodies move while they should be resting
//   movebody text x y z        put the first matching body there, upright and at rest
//   pushbody text ax ay az s   accelerate the first matching body for s seconds
//   hinges [text]              hinge joints whose path contains text: angle, limits, body, lock state
//   turnbody text tz s         turn the first matching body about the z axis (angular acceleration tz) for s seconds
//   hingelimits text min max   set the limits of the matching hinges
//   near x y z r               the colliders within r of the point
//   triggers [text]            player trigger zones: the ones Cordy is in, the ones whose path contains text, and
//                              whether any would keep quiet as "level being closed" (PortCompat.IsSceneClosing)
//   setactive text 0|1         switch the first object whose path ends with (or else contains) text off or on
//   find text                  the active objects whose name contains text
//   view name x y z tx ty tz [fov]   save <folder>/name.png as seen from x,y,z looking at tx,ty,tz (no HUD)
//   spawnall [text]            instantiate every loaded prefab once and report logged errors
//   volume v                   overall volume for this run only (0..1)
//   prefs clear                forget this build's saved settings and progress
//   quit
public class DevRemote : MonoBehaviour
{
	private static readonly char[] Space = new char[] { (char)32 };
	private string mFolder;
	private float mVolume = -1f;
	private float mFps;
	private float mWorstFrame;
	private int mFrames;
	private float mWindowStart;
	private float mWindowWorst;
	private readonly bool[] mHeld = new bool[PortTouch.ScriptedFingers];
	private readonly Vector2[] mPos = new Vector2[PortTouch.ScriptedFingers];

	[CordyCollection.GameStart]
	private static void Init()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-devremote");
		if (i < 0 || i + 1 >= args.Length)
		{
			return;
		}
		GameObject go = new GameObject("DevRemote");
		DontDestroyOnLoad(go);
		DevRemote remote = go.AddComponent<DevRemote>();
		remote.mFolder = args[i + 1];
		int v = Array.IndexOf(args, "-devvolume");
		if (v >= 0 && v + 1 < args.Length)
		{
			remote.mVolume = Num(args[v + 1]);
		}
		// A test run must not stop when another window is clicked.
		Application.runInBackground = true;
	}

	private static float Num(string text)
	{
		return float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
	}

	private static string Str(float value, string format)
	{
		return value.ToString(format, System.Globalization.CultureInfo.InvariantCulture);
	}

	private static Vector2 ToWindow(float x, float y)
	{
		return PortScreen.offset + new Vector2(x * PortScreen.width, y * PortScreen.height);
	}

	private void Finger(int finger, bool held, Vector2 windowPos)
	{
		mHeld[finger] = held;
		mPos[finger] = windowPos;
		PortTouch.SetScriptedFinger(finger, held, windowPos);
	}

	private void Out(string text)
	{
		File.AppendAllText(Path.Combine(mFolder, "out.txt"), text + "\n");
	}

	private void Start()
	{
		mWindowStart = Time.realtimeSinceStartup;
		StartCoroutine(Run());
	}

	private void Update()
	{
		mFrames++;
		mWindowWorst = Mathf.Max(mWindowWorst, Time.unscaledDeltaTime);
		float now = Time.realtimeSinceStartup;
		if (now - mWindowStart >= 1f)
		{
			mFps = mFrames / (now - mWindowStart);
			mWorstFrame = mWindowWorst;
			mFrames = 0;
			mWindowWorst = 0f;
			mWindowStart = now;
		}
	}

	private void LateUpdate()
	{
		// A quieter volume for test runs; a listener the game has muted stays muted.
		if (mVolume >= 0f && AudioListener.volume > mVolume)
		{
			AudioListener.volume = mVolume;
		}
	}

	private IEnumerator Press(Vector2 from, Vector2 to, float seconds)
	{
		float start = Time.realtimeSinceStartup;
		int frames = 0;
		while (true)
		{
			float k = Mathf.Clamp01((Time.realtimeSinceStartup - start) / Mathf.Max(0.01f, seconds));
			Vector2 p = Vector2.Lerp(from, to, k);
			Finger(0, true, ToWindow(p.x, p.y));
			frames++;
			yield return null;
			if (k >= 1f && frames > 3)
			{
				break;
			}
		}
		Finger(0, false, mPos[0]);
		yield return null;
		yield return null;
	}

	private string Info()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + ", level " + MetagameHelper.loadedLevelName + ", time " + Str(Time.realtimeSinceStartup, "0.0") + "s, timeScale " + Str(Time.timeScale, "0.##") + ", fps " + Str(mFps, "0.0") + ", worst frame " + Str(mWorstFrame * 1000f, "0") + " ms, focused " + Application.isFocused + ", window " + Screen.width + "x" + Screen.height + ", game area " + PortScreen.width + "x" + PortScreen.height + ", listener volume " + Str(AudioListener.volume, "0.00") + ", master " + Str(PortCompat.MasterVolume, "0.00"));
		foreach (AudioSource src in FindObjectsOfType<AudioSource>())
		{
			if (src.isPlaying)
			{
				sb.Append(" | playing " + src.name + ":" + (src.clip != null ? src.clip.name : "none") + " vol " + Str(src.volume, "0.00"));
			}
		}
		return sb.ToString();
	}

	private static string PathFrom(Transform root, Transform t)
	{
		string path = t.name;
		while (t.parent != null && t != root)
		{
			t = t.parent;
			path = t.name + "/" + path;
		}
		return path;
	}

	private string Buttons(string filter)
	{
		StringBuilder sb = new StringBuilder();
		foreach (SpriteBatch batch in FindObjectsOfType<SpriteBatch>())
		{
			sb.Append("batch " + batch.name + (batch.isActive ? "" : " (inactive)") + "\n");
			if (!batch.isActive)
			{
				continue;
			}
			foreach (Sprite sprite in batch.GetComponentsInChildren<Sprite>())
			{
				if (!sprite.visible || sprite.Batch == null)
				{
					continue;
				}
				string path = PathFrom(batch.transform, sprite.transform);
				if (filter != "*" && path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				Vector2 c = sprite.GetNormalizedCenterPos();
				sb.Append("   " + Str(c.x, "0.000") + " " + Str(c.y, "0.000") + "  " + path + (sprite.clickEnabled ? "" : " (not clickable)") + " alpha " + Str(sprite.animColor.a * sprite.modColor.a, "0.00") + "\n");
			}
		}
		return sb.ToString();
	}

	private string Texts()
	{
		StringBuilder sb = new StringBuilder();
		foreach (TextField field in FindObjectsOfType<TextField>())
		{
			if (field.IsRendering && !string.IsNullOrEmpty(field.text))
			{
				sb.Append("   " + PathFrom(field.transform.root, field.transform) + ": " + field.text.Replace("\n", " / ") + "\n");
			}
		}
		return sb.ToString();
	}

	private static string Describe(Collider c)
	{
		StringBuilder sb = new StringBuilder(PathFrom(c.transform.root, c.transform) + " [" + c.GetType().Name);
		MeshCollider mc = c as MeshCollider;
		if (mc != null)
		{
			sb.Append((mc.convex ? " convex" : " exact") + " mesh " + (mc.sharedMesh != null ? mc.sharedMesh.name : "none"));
		}
		sb.Append((c.isTrigger ? " trigger" : "") + "] layer " + c.gameObject.layer + " box " + c.bounds.min.ToString("F2") + ".." + c.bounds.max.ToString("F2"));
		Renderer r = c.GetComponentInParent<Renderer>();
		if (r == null)
		{
			sb.Append(" | nothing drawn by it or its parents");
		}
		else
		{
			MeshFilter mf = r.GetComponent<MeshFilter>();
			sb.Append(" | drawn by " + r.name + (r.enabled ? "" : " (renderer off)") + (r.isVisible ? "" : " (not on screen)") + " mesh " + (mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : "none") + (r.isPartOfStaticBatch ? " (batched)" : "") + " box " + r.bounds.min.ToString("F2") + ".." + r.bounds.max.ToString("F2"));
		}
		return sb.ToString();
	}

	private string Where()
	{
		Cordy cordy = FindObjectOfType<Cordy>();
		if (cordy == null)
		{
			return "no Cordy in this scene";
		}
		Vector3 p = cordy.transform.position;
		StringBuilder sb = new StringBuilder("Cordy at " + p.ToString("F3"));
		Camera main = Camera.main;
		if (main != null)
		{
			sb.Append(", camera at " + main.transform.position.ToString("F3") + " looking " + main.transform.forward.ToString("F3") + " fov " + Str(main.fieldOfView, "0.0"));
		}
		RaycastHit[] hits = Physics.RaycastAll(p + Vector3.up * 0.5f, Vector3.down, 6f);
		Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
		foreach (RaycastHit hit in hits)
		{
			if (!hit.collider.transform.IsChildOf(cordy.transform))
			{
				sb.Append("\n   below at height " + Str(hit.point.y, "0.000") + ": " + Describe(hit.collider));
			}
		}
		return sb.ToString();
	}

	private string Bodies(string filter)
	{
		StringBuilder sb = new StringBuilder();
		foreach (Rigidbody body in FindObjectsOfType<Rigidbody>())
		{
			string path = PathFrom(body.transform.root, body.transform);
			if (path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			sb.Append(path + " at " + body.position.ToString("F3") + " angles " + body.rotation.eulerAngles.ToString("F1") + " velocity " + body.velocity.ToString("F2") + (body.IsSleeping() ? " asleep" : "") + (body.isKinematic ? " kinematic" : "") + " drag " + Str(body.drag, "0.##"));
			Block block = body.GetComponent<Block>();
			if (block != null)
			{
				sb.Append(" grounded " + block.IsGrounded);
			}
			foreach (Collider c in body.GetComponents<Collider>())
			{
				sb.Append(" | " + c.GetType().Name + " bottom " + Str(c.bounds.min.y, "0.000"));
			}
			foreach (WheelCollider wheel in body.GetComponentsInChildren<WheelCollider>())
			{
				WheelHit hit;
				sb.Append((char)10);
				if (wheel.GetGroundHit(out hit))
				{
					sb.Append("      wheel at " + wheel.transform.position.ToString("F3") + " touches " + hit.collider.name + " at " + hit.point.ToString("F3") + ", " + Str(Vector3.Distance(hit.point, wheel.transform.position), "0.000") + " away, force " + Str(hit.force, "0.00"));
				}
				else
				{
					sb.Append("      wheel at " + wheel.transform.position.ToString("F3") + " touches nothing");
				}
			}
			sb.Append((char)10);
		}
		return sb.Length > 0 ? sb.ToString() : "no moving body matches " + filter;
	}

	private string View(string[] a)
	{
		Camera main = Camera.main;
		if (main == null || a.Length < 8)
		{
			return "view: no main camera, or too few numbers";
		}
		Vector3 pos = new Vector3(Num(a[2]), Num(a[3]), Num(a[4]));
		Vector3 target = new Vector3(Num(a[5]), Num(a[6]), Num(a[7]));
		GameObject go = new GameObject("DevView");
		Camera cam = go.AddComponent<Camera>();
		cam.CopyFrom(main);
		cam.transform.position = pos;
		cam.transform.LookAt(target);
		if (a.Length > 8)
		{
			cam.fieldOfView = Num(a[8]);
		}
		cam.rect = new Rect(0f, 0f, 1f, 1f);
		// Layer 14 holds the interface, which draws itself straight onto the screen.
		cam.cullingMask = main.cullingMask & ~(1 << 14);
		RenderTexture rt = new RenderTexture(1280, 720, 24);
		cam.targetTexture = rt;
		cam.Render();
		RenderTexture.active = rt;
		Texture2D tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
		tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
		tex.Apply();
		RenderTexture.active = null;
		cam.targetTexture = null;
		File.WriteAllBytes(Path.Combine(mFolder, a[1] + ".png"), tex.EncodeToPNG());
		Destroy(tex);
		rt.Release();
		Destroy(rt);
		Destroy(go);
		return "view " + a[1] + " from " + pos.ToString("F2") + " towards " + target.ToString("F2");
	}

	// spawnall [text]: instantiate every loaded prefab once, far from the play area, let it run for a few
	// frames, destroy it, and report every error or exception that was logged meanwhile. Catches effects and
	// objects that only appear on rare events and fail when they are created.
	private IEnumerator SpawnAll(string filter)
	{
		System.Collections.Generic.List<string> problems = new System.Collections.Generic.List<string>();
		string current = "";
		Application.LogCallback watch = delegate(string condition, string stack, LogType type)
		{
			if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
			{
				problems.Add(current + ": " + condition);
			}
		};
		Application.logMessageReceived += watch;
		System.Collections.Generic.List<GameObject> prefabs = new System.Collections.Generic.List<GameObject>();
		foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
		{
			if (go.transform.parent == null && !go.scene.IsValid() && go.hideFlags == HideFlags.None && (filter.Length == 0 || go.name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				prefabs.Add(go);
			}
		}
		int count = 0;
		float timeScale = Time.timeScale;
		string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
		foreach (GameObject prefab in prefabs)
		{
			if (prefab == null)
			{
				continue;
			}
			current = prefab.name;
			GameObject copy = null;
			try
			{
				copy = (GameObject)Instantiate(prefab, new Vector3(300f, 600f, 0f), prefab.transform.rotation);
				copy.SetActive(true);
			}
			catch (Exception e)
			{
				problems.Add(current + ": " + e.GetType().Name + " " + e.Message);
			}
			count++;
			// Plain frames only, nothing that waits on game time: a level can be paused (time scale 0), and
			// a prefab can pause the game when it appears.
			yield return null;
			yield return null;
			yield return null;
			if (copy != null)
			{
				Destroy(copy);
			}
			if (Time.timeScale != timeScale)
			{
				problems.Add("(note) " + current + " set the time scale to " + Time.timeScale);
				Time.timeScale = timeScale;
			}
			yield return null;
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != scene)
			{
				problems.Add("(note) " + current + " changed the scene; stopped there");
				break;
			}
		}
		current = "(after the last prefab)";
		yield return null;
		Application.logMessageReceived -= watch;
		Out(count + " prefabs instantiated, " + problems.Count + " problem lines" + (char)10 + string.Join(((char)10).ToString(), problems.ToArray()));
	}

	private IEnumerator Run()
	{
		string cmdPath = Path.Combine(mFolder, "cmd.txt");
		string ackPath = Path.Combine(mFolder, "ack.txt");
		while (true)
		{
			if (!File.Exists(cmdPath))
			{
				yield return null;
				continue;
			}
			string[] lines = null;
			try
			{
				lines = File.ReadAllLines(cmdPath);
				File.Delete(cmdPath);
			}
			catch (IOException)
			{
			}
			if (lines == null)
			{
				yield return null;
				continue;
			}
			string id = "?";
			for (int n = 0; n < lines.Length; n++)
			{
				string line = lines[n].Trim();
				if (line.Length == 0)
				{
					continue;
				}
				string[] a = line.Split(Space, StringSplitOptions.RemoveEmptyEntries);
				switch (a[0])
				{
				case "id":
					id = a[1];
					Out("# " + id);
					break;
				case "tap":
				{
					Vector2 p = new Vector2(Num(a[1]), Num(a[2]));
					yield return StartCoroutine(Press(p, p, a.Length > 3 ? Num(a[3]) : 0.15f));
					break;
				}
				case "drag":
					yield return StartCoroutine(Press(new Vector2(Num(a[1]), Num(a[2])), new Vector2(Num(a[3]), Num(a[4])), a.Length > 5 ? Num(a[5]) : 0.4f));
					break;
				case "down":
					Finger(int.Parse(a[1]), true, ToWindow(Num(a[2]), Num(a[3])));
					break;
				case "up":
					Finger(int.Parse(a[1]), false, mPos[int.Parse(a[1])]);
					break;
				case "wait":
				{
					float end = Time.realtimeSinceStartup + Num(a[1]);
					while (Time.realtimeSinceStartup < end)
					{
						yield return null;
					}
					break;
				}
				case "shot":
					yield return new WaitForEndOfFrame();
					UnityEngine.ScreenCapture.CaptureScreenshot(Path.Combine(mFolder, a[1] + ".png"));
					yield return null;
					yield return null;
					Out("shot " + a[1] + ": " + Info());
					break;
				case "info":
					Out(Info());
					break;
				case "physics":
					Out(DevScreenshot.PhysicsInfo());
					break;
				case "where":
					Out(Where());
					break;
				case "teleport":
				{
					Cordy cordy = FindObjectOfType<Cordy>();
					if (cordy != null)
					{
						Vector3 p = new Vector3(Num(a[1]), Num(a[2]), Num(a[3]));
						Rigidbody body = cordy.GetComponent<Rigidbody>();
						if (body != null)
						{
							body.position = p;
							body.velocity = Vector3.zero;
						}
						cordy.transform.position = p;
					}
					break;
				}
				case "bodies":
					Out(Bodies(a.Length > 1 ? a[1] : ""));
					break;
				case "wheels":
					Out(DevWheels.Set(a));
					break;
				case "shake":
					yield return StartCoroutine(DevWheels.Shake(a[1], a.Length > 2 ? Num(a[2]) : 3f, Out));
					break;
				case "movebody":
					Out(DevWheels.Move(a[1], new Vector3(Num(a[2]), Num(a[3]), Num(a[4]))));
					break;
				case "pushbody":
					yield return StartCoroutine(DevWheels.Push(a[1], new Vector3(Num(a[2]), Num(a[3]), Num(a[4])), Num(a[5]), Out));
					break;
				case "hinges":
					Out(DevWheels.Hinges(a.Length > 1 ? a[1] : ""));
					break;
				case "hingelimits":
					Out(DevWheels.HingeLimits(a[1], Num(a[2]), Num(a[3])));
					break;
				case "turnbody":
					yield return StartCoroutine(DevWheels.Turn(a[1], Num(a[2]), Num(a[3]), Out));
					break;
				case "near":
					Out(DevWheels.Near(new Vector3(Num(a[1]), Num(a[2]), Num(a[3])), Num(a[4])));
					break;
				case "triggers":
					Out(DevWheels.Triggers(a.Length > 1 ? a[1] : ""));
					break;
				case "setactive":
					Out(DevWheels.SetActive(a[1], a[2] == "1"));
					break;
				case "find":
					Out(DevWheels.FindObjects(a[1]));
					break;
				case "view":
					yield return new WaitForEndOfFrame();
					Out(View(a));
					break;
				case "buttons":
					Out(Buttons(a.Length > 1 ? a[1] : "btn"));
					break;
				case "texts":
					Out(Texts());
					break;
				case "dump":
					DevScreenshot.Dump();
					break;
				case "load":
					Out("loading " + a[1]);
					StartCoroutine(MetagameHelper.LoadLevel(a[1]));
					break;
				case "spawnall":
					yield return StartCoroutine(SpawnAll(a.Length > 1 ? a[1] : ""));
					break;
				case "volume":
					mVolume = Num(a[1]);
					break;
				case "prefs":
					if (a.Length > 1 && a[1] == "clear")
					{
						ScopedPrefs.DeleteAll();
						ScopedPrefs.Save();
						Out("saved settings and progress cleared");
					}
					break;
				case "quit":
					File.WriteAllText(ackPath, id);
					Application.Quit();
					yield break;
				default:
					Out("unknown command: " + line);
					break;
				}
			}
			File.WriteAllText(ackPath, id);
		}
	}
}
