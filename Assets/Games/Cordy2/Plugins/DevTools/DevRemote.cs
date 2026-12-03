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
//   info                       scene, frame rate, what is playing, where Cordy is
//   physics                    the physics and time settings in effect
//   bodies text                moving bodies whose path contains text: position, speed
//   colliders text             colliders whose path contains text: kind, bounds, body
//   spawn prefab x y z         put a copy of a loaded prefab there (it is renamed <prefab>_devspawn)
//   teleport x y z             put Cordy there
//   volume v                   overall volume for this run only (0..1)
//   spawnall [text]             instantiate every loaded prefab once and report logged errors
//   jump                        make Cordy jump without a touch
//   oneway on|off|dump          record and print what PortOneWayPlatform's physics callback sees
//   quit
// -devvolume v on the command line sets that volume from the start.
public class DevRemote : MonoBehaviour
{
	private static readonly char[] Space = new char[] { (char)32 };
	private string mFolder;
	private readonly System.Collections.Generic.List<string> mOneWayTrace = new System.Collections.Generic.List<string>();
	private float mVolume = -1f;
	private float mFps;
	private float mWorstFrame;
	private int mFrames;
	private float mWindowStart;
	private float mWindowWorst;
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

	private static string PathOf(Transform t)
	{
		string path = t.name;
		while (t.parent != null)
		{
			t = t.parent;
			path = t.name + "/" + path;
		}
		return path;
	}

	private string Info()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + ", level " + MetagameHelper.loadedLevelName + ", time " + Str(Time.realtimeSinceStartup, "0.0") + "s, timeScale " + Str(Time.timeScale, "0.##") + ", fps " + Str(mFps, "0.0") + ", worst frame " + Str(mWorstFrame * 1000f, "0") + " ms, focused " + Application.isFocused + ", window " + Screen.width + "x" + Screen.height + ", game area " + PortScreen.width + "x" + PortScreen.height + ", listener volume " + Str(AudioListener.volume, "0.00") + ", master " + Str(PortCompat.MasterVolume, "0.00"));
		Cordy cordy = FindObjectOfType<Cordy>();
		if (cordy != null)
		{
			Rigidbody body = cordy.GetComponent<Rigidbody>();
			sb.Append(" | Cordy at " + cordy.transform.position.ToString("F2") + (body != null ? " velocity " + body.velocity.ToString("F2") : ""));
		}
		if (Camera.main != null)
		{
			sb.Append(" | camera at " + Camera.main.transform.position.ToString("F2"));
		}
		foreach (AudioSource src in FindObjectsOfType<AudioSource>())
		{
			if (src.isPlaying)
			{
				sb.Append(" | playing " + src.name + ":" + (src.clip != null ? src.clip.name : "none") + " vol " + Str(src.volume, "0.00"));
			}
		}
		return sb.ToString();
	}

	private string Bodies(string filter)
	{
		StringBuilder sb = new StringBuilder();
		int shown = 0;
		foreach (Rigidbody body in FindObjectsOfType<Rigidbody>())
		{
			string path = PathOf(body.transform);
			if (path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			if (shown++ >= 40)
			{
				sb.Append("..." + (char)10);
				break;
			}
			sb.Append(path + " at " + body.position.ToString("F3") + " angles " + body.rotation.eulerAngles.ToString("F1") + " velocity " + body.velocity.ToString("F2") + " turning " + body.angularVelocity.ToString("F2") + (body.IsSleeping() ? " asleep" : "") + " max depenetration " + body.maxDepenetrationVelocity.ToString("G4") + " inertia " + body.inertiaTensor.ToString("F2") + " centre of mass " + body.centerOfMass.ToString("F3") + (body.isKinematic ? " kinematic" : "") + " mass " + Str(body.mass, "0.##"));
			foreach (Collider c in body.GetComponentsInChildren<Collider>())
			{
				MeshCollider mesh = c as MeshCollider;
				sb.Append(" | " + c.GetType().Name + (mesh != null ? (mesh.convex ? " convex" : " NOT convex") : "") + (c.isTrigger ? " trigger" : "") + (c.enabled ? "" : " off") + " " + c.bounds.min.ToString("F2") + ".." + c.bounds.max.ToString("F2"));
			}
			sb.Append((char)10);
		}
		return sb.Length > 0 ? sb.ToString() : "no moving body matches " + filter;
	}

	private string Colliders(string filter)
	{
		StringBuilder sb = new StringBuilder();
		int shown = 0;
		foreach (Collider c in FindObjectsOfType<Collider>())
		{
			string path = PathOf(c.transform);
			if (path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			if (shown++ >= 40)
			{
				sb.Append("..." + (char)10);
				break;
			}
			MeshCollider mesh = c as MeshCollider;
			Rigidbody body = c.attachedRigidbody;
			sb.Append(path + " [" + c.GetType().Name + (mesh != null ? (mesh.convex ? " convex" : " not convex") : "") + (c.isTrigger ? " trigger" : "") + (c.enabled ? "" : " off") + "] layer " + c.gameObject.layer + " " + c.bounds.min.ToString("F2") + ".." + c.bounds.max.ToString("F2") + (body != null ? " body " + body.name + (body.isKinematic ? " (kinematic)" : "") : " no body") + (char)10);
		}
		return sb.Length > 0 ? sb.ToString() : "no collider matches " + filter;
	}

	// Puts a copy of a loaded prefab (a level piece, say) into the scene, to look at it in isolation.
	private string Spawn(string prefabName, Vector3 position)
	{
		foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
		{
			if (go.name == prefabName && go.transform.parent == null && !go.scene.IsValid())
			{
				GameObject copy = (GameObject)Instantiate(go, position, go.transform.rotation);
				copy.SetActive(true);
				copy.name = prefabName + "_devspawn";
				return "spawned " + prefabName + " at " + position.ToString("F2") + ": " + copy.GetComponentsInChildren<Transform>(true).Length + " objects, " + copy.GetComponentsInChildren<Renderer>(true).Length + " renderers, " + copy.GetComponentsInChildren<Collider>(true).Length + " colliders, " + copy.GetComponentsInChildren<Rigidbody>(true).Length + " bodies";
			}
		}
		return "no loaded prefab is called " + prefabName;
	}

	// spawnall [text]: instantiate every loaded prefab once, far from the play area, let it run for a few
	// frames, destroy it, and report every error or exception that was logged meanwhile. Catches effects and
	// level pieces that only appear on rare events and fail when they are created.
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
			yield return null;
			yield return null;
			yield return new WaitForFixedUpdate();
			if (copy != null)
			{
				Destroy(copy);
			}
			yield return null;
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
				case "load":
					// load <level name>, as the world map does it (level1-1, bonus2-3, ...)
					// The title screen stays alive until JUGAR is pressed (TitleSequence2 removes it then);
					// loading straight from the title would leave it drawn over the level.
					Out("loading " + a[1]);
					if (PreOpeningSequence.titleAnim != null)
					{
						Destroy(PreOpeningSequence.titleAnim.gameObject);
						PreOpeningSequence.titleAnim = null;
					}
					MetagameHelper.LoadLevel(a[1]);
					break;
				case "state":
					Out(GameState());
					break;
				case "find":
					Out(FindObjects(a[1], a.Length > 2 && a[2] == "all"));
					break;
				case "physics":
					Out(DevScreenshot.PhysicsInfo());
					break;
				case "bodies":
					Out(Bodies(a.Length > 1 ? a[1] : ""));
					break;
				case "colliders":
					Out(Colliders(a.Length > 1 ? a[1] : ""));
					break;
				case "spawn":
					Out(Spawn(a[1], new Vector3(Num(a[2]), Num(a[3]), Num(a[4]))));
					break;
				case "spawnall":
					yield return StartCoroutine(SpawnAll(a.Length > 1 ? a[1] : ""));
					break;
				case "jump":
				{
					// The game's own jump, without a touch (a touch also steers Cordy towards it).
					CordyJump jump = FindObjectOfType<CordyJump>();
					if (jump != null)
					{
						jump.Jump(false);
					}
					break;
				}
				case "oneway":
				{
					// oneway on | off | dump: record what PortOneWayPlatform's physics callback sees.
					if (a.Length > 1 && a[1] == "on")
					{
						PortOneWayPlatform.Trace = delegate(string line)
						{
							lock (mOneWayTrace)
							{
								if (mOneWayTrace.Count < 600)
								{
									mOneWayTrace.Add(line);
								}
							}
						};
					}
					else if (a.Length > 1 && a[1] == "off")
					{
						PortOneWayPlatform.Trace = null;
					}
					lock (mOneWayTrace)
					{
						Out(mOneWayTrace.Count + " trace lines" + (char)10 + string.Join(((char)10).ToString(), mOneWayTrace.ToArray()));
						mOneWayTrace.Clear();
					}
					break;
				}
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
				case "volume":
					mVolume = Num(a[1]);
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

	// find <text> [all]: objects whose name contains the text (active ones, or with "all" also inactive
	// scene objects): path, active state, position, components, renderer shader and visibility, TextField text.
	private static string FindObjects(string filter, bool all)
	{
		StringBuilder sb = new StringBuilder();
		int count = 0;
		foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
		{
			if (!t.gameObject.scene.IsValid() || (!all && !t.gameObject.activeInHierarchy) || t.name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			if (count++ >= 25)
			{
				continue;
			}
			string path = t.name;
			for (Transform p = t.parent; p != null; p = p.parent)
			{
				path = p.name + "/" + path;
			}
			sb.Append(path + (t.gameObject.activeInHierarchy ? "" : " (inactive)") + " at " + t.position.ToString("F2") + " scale " + t.lossyScale.ToString("F3") + " layer " + t.gameObject.layer + (char)10);
			foreach (Component c in t.GetComponents<Component>())
			{
				if (c == null || c is Transform)
				{
					continue;
				}
				Behaviour b = c as Behaviour;
				string line = "    " + c.GetType().Name + (b != null && !b.enabled ? " (disabled)" : "");
				Renderer r = c as Renderer;
				if (r != null)
				{
					line += (r.enabled ? "" : " (off)") + " visible " + r.isVisible + " shader " + (r.sharedMaterial != null && r.sharedMaterial.shader != null ? r.sharedMaterial.shader.name : "none") + " queue " + (r.sharedMaterial != null ? r.sharedMaterial.renderQueue : 0) + " bounds " + r.bounds.size.ToString("F2");
				}
				MeshFilter mf = c as MeshFilter;
				if (mf != null)
				{
					line += " mesh " + (mf.sharedMesh != null ? mf.sharedMesh.name + " verts " + mf.sharedMesh.vertexCount : "none");
				}
				TextField tf = c as TextField;
				if (tf != null)
				{
					line += " text \"" + tf.text + "\"";
				}
				sb.Append(line + (char)10);
			}
		}
		return count + " objects with " + filter + " in their name" + (char)10 + sb.ToString();
	}


	// state: the game's flow and input state (what decides whether the on-screen controls are shown).
	private static string GameState()
	{
		StringBuilder sb = new StringBuilder();
		if (MetagameHelper.Inst != null)
		{
			sb.Append("flow " + MetagameHelper.Inst.Status + ", menu " + MetagameHelper.Inst.Menu);
		}
		sb.Append(", touches " + PortTouch.touchCount);
		if (Options.Inst != null)
		{
			sb.Append(", controls " + Options.Inst.controlScheme + " visible " + Options.Inst.controlsVisible);
		}
		if (ControlUI.Inst != null)
		{
			sb.Append(", ControlUI forceHide " + ControlUI.Inst.forceHideControlUI + " enabled " + ControlUI.Inst.enabled);
		}
		if (CordyInput.Inst != null)
		{
			sb.Append(", CordyInput enabled " + CordyInput.Inst.enabled + " raceStartHack " + CordyInput.Inst.raceStartHack);
		}
		if (Cordy.Inst != null)
		{
			sb.Append(", controller " + (Cordy.Inst.CurrentController == null ? "none" : Cordy.Inst.CurrentController.GetType().Name));
		}
		if (PauseManager.InstExists)
		{
			sb.Append(", paused " + PauseManager.Inst.IsPaused());
		}
		return sb.ToString();
	}

}
