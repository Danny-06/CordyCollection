using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CordyCollection
{
	// Runs the collection: starts a game from the selection screen, and takes the player back when they
	// press Back (Escape on a computer, the back button on Android) and confirm. Lives for the whole run.
	public class Shell : MonoBehaviour
	{
		public const string SelectorScene = "Assets/Collection/Scenes/Selector.unity";

		private static Shell sInst;
		private static bool sQuitting;
		private static int sBlockFrames;

		private ConfirmDialog mDialog;
		private RawImage mFade;
		private float mFadeAlpha;
		private bool mBusy;
		private float mPausedTimeScale = 1f;
		private bool mPausedGame;
		private GameInfo mActive;
		private Assembly mActiveAssembly;
		private SelectorMenu mMenu;

		// Selection-screen values of the settings each game changes (the collection's project settings).
		private Vector3 mGravity;
		private float mMaxAngular, mFixedDt, mMaxDt;
		private int mQuality;
		private bool[,] mCollisions;

		// Window size before a portrait game made it portrait (desktop).
		private int mSavedW, mSavedH;
		private bool mResized;

		public static GameInfo ActiveGame
		{
			get { return sInst != null ? sInst.mActive : null; }
		}

		// True while the "leave the game?" box is up (and for a moment after), so the game ignores input.
		public static bool InputBlocked
		{
			get { return sInst != null && (sInst.mDialog.IsOpen || Time.frameCount <= sBlockFrames); }
		}

		public static bool DialogOpen
		{
			get { return sInst != null && sInst.mDialog.IsOpen; }
		}

		public static bool Busy
		{
			get { return sInst != null && sInst.mBusy; }
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Boot()
		{
			GameObject go = new GameObject("CordyCollectionShell");
			DontDestroyOnLoad(go);
			go.AddComponent<Shell>();
			Application.runInBackground = true;   // the games keep playing when the window loses focus
			Application.quitting += () => sQuitting = true;
		}

		private void Awake()
		{
			sInst = this;
			mGravity = Physics.gravity;
			mMaxAngular = Physics.defaultMaxAngularSpeed;
			mFixedDt = Time.fixedDeltaTime;
			mMaxDt = Time.maximumDeltaTime;
			mQuality = QualitySettings.GetQualityLevel();
			mCollisions = new bool[32, 32];
			for (int i = 0; i < 32; i++)
			{
				for (int j = 0; j < 32; j++)
				{
					mCollisions[i, j] = !Physics.GetIgnoreLayerCollision(i, j);
				}
			}
			mDialog = ConfirmDialog.Create(transform);
			Canvas fadeCanvas = UiKit.Canvas(transform, "CollectionFade", 32000);
			mFade = UiKit.Raw(fadeCanvas.transform, "Fade", Texture2D.whiteTexture, new Color(0f, 0f, 0f, 1f));
			UiKit.Stretch(mFade.rectTransform);
			mFadeAlpha = 1f;
			SetSelectorOrientation();
			SceneManager.sceneLoaded += OnSceneLoaded;
			ShellRemote.Start(this);
			AppVersion.ApplyWindowTitle();
		}

		private void Start()
		{
			StartCoroutine(Begin());
		}

		// Chooses the save folder first (on Android that can mean asking for permission), then shows the menu.
		private IEnumerator Begin()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			yield return AndroidSaves.Choose(this, mDialog, (float a) => mFadeAlpha = a);
#else
			SaveStore.UseRoot(SaveStore.DefaultRoot());
			yield return null;
#endif
			AudioListener.volume = SaveStore.MasterVolume;
			// The first scene can be up before the sceneLoaded subscription takes effect.
			if (mMenu == null)
			{
				OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
			}
		}

		private float mFlushTimer;

		// Settings changed by a game are written every couple of seconds, and whenever the app is left.
		private void FlushSaves()
		{
			mFlushTimer -= Time.unscaledDeltaTime;
			if (mFlushTimer <= 0f)
			{
				mFlushTimer = 2f;
				if (SaveStore.Ready)
				{
					SaveStore.FlushAll();
				}
			}
		}

		private void OnApplicationPause(bool paused)
		{
			if (paused && SaveStore.Ready)
			{
				SaveStore.FlushAll();
			}
		}

		private void OnApplicationFocus(bool focus)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			AndroidSaves.OnFocus(focus);
#endif
		}

		private void OnApplicationQuit()
		{
			if (SaveStore.Ready)
			{
				SaveStore.FlushAll();
			}
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			Debug.Log("[Collection] scene " + scene.path + " loaded (" + mode + ")");
			if (scene.path == SelectorScene && mode == LoadSceneMode.Single && mMenu == null && SaveStore.Ready)
			{
				mMenu = SelectorMenu.Create();
				SceneManager.MoveGameObjectToScene(mMenu.gameObject, scene);
				if (!mBusy)
				{
					StartCoroutine(Fade(0f, 0.5f));
				}
			}
		}

		private void Update()
		{
			UiButton.Poll();
			KeepPaused();
			FlushSaves();
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				Back();
			}
			if (mActive == null)
			{
				SelectorFrameRate();
				SelectorVolumeKeys();
			}
			mFade.color = new Color(0f, 0f, 0f, mFadeAlpha);
			mFade.raycastTarget = false;
			mFade.enabled = mFadeAlpha > 0.001f;
		}

		// The back key: asks before leaving a game; on the selection screen, asks before closing.
		public static void Back()
		{
			Shell s = sInst;
			if (s == null || s.mBusy)
			{
				return;
			}
			if (s.mDialog.IsOpen)
			{
				s.mDialog.Cancel();
				return;
			}
			if (LanguagePicker.CloseIfOpen())
			{
				return;
			}
			if (s.mActive != null)
			{
				s.PauseGame();
				s.mDialog.Show(Texts.LeaveTitle, Texts.LeaveMessage(s.mActive.DisplayName), ExitToSelector, s.ResumeGame);
			}
			else
			{
#if !UNITY_IOS && !UNITY_WEBGL
				s.mDialog.Show(Texts.QuitTitle, Texts.QuitMessage, Application.Quit, null);
#endif
			}
		}

		private void PauseGame()
		{
			mPausedTimeScale = Time.timeScale;
			mPausedGame = true;
			Time.timeScale = 0f;
			AudioListener.pause = true;
		}

		// A game can set the time scale itself while the box is open (Cordy 1's title does when it finishes
		// loading). Keep it paused, and resume with the value the game asked for.
		private void KeepPaused()
		{
			if (mPausedGame)
			{
				if (Time.timeScale != 0f)
				{
					mPausedTimeScale = Time.timeScale;
					Time.timeScale = 0f;
				}
				AudioListener.pause = true;
			}
		}

		private void LateUpdate()
		{
			KeepPaused();
		}

		private void ResumeGame()
		{
			if (mPausedGame)
			{
				Time.timeScale = mPausedTimeScale;
				AudioListener.pause = false;
				mPausedGame = false;
			}
			sBlockFrames = Time.frameCount + 2;
		}

		// ------------------------------------------------------------------ starting a game

		public static void StartGame(string id)
		{
			GameInfo game = GameCatalog.Find(id);
			if (sInst == null || game == null || sInst.mBusy || sInst.mActive != null || !SaveStore.Ready)
			{
				return;
			}
			sInst.StartCoroutine(sInst.DoStart(game));
		}

		private IEnumerator DoStart(GameInfo game)
		{
			mBusy = true;
			yield return Fade(1f, 0.45f);
			Assembly asm = FindAssembly(game.Assembly);
			if (asm == null)
			{
				Debug.LogError("[Collection] the code of " + game.DisplayName + " (" + game.Assembly + ") is missing");
				mBusy = false;
				yield return Fade(0f, 0.3f);
				yield break;
			}
			SaveStore.ImportOnce(game);
			StaticState.Snapshot(asm);
			ApplySettings(game);
			mActive = game;
			mActiveAssembly = asm;
			mMenu = null;
			AudioListener.volume = SaveStore.MasterVolume;
			Debug.Log("[Collection] starting " + game.DisplayName);
			CallHooks(asm, typeof(GameStartAttribute));
			SceneManager.LoadScene(game.FirstScene);
			yield return null;
			yield return null;
			mBusy = false;
			yield return Fade(0f, 0.35f);
		}

		// ------------------------------------------------------------------ leaving a game

		// Back to the selection screen. Also what the games' own "quit" buttons do inside the collection.
		public static void ExitToSelector()
		{
			if (sInst == null || sQuitting || sInst.mActive == null || sInst.mBusy)
			{
				return;
			}
			sInst.StartCoroutine(sInst.DoExit());
		}

		private IEnumerator DoExit()
		{
			mBusy = true;
			GameInfo game = mActive;
			Assembly asm = mActiveAssembly;
			yield return Fade(1f, 0.35f);
			mDialog.HideNow();
			Debug.Log("[Collection] leaving " + game.DisplayName);
			CallHooks(asm, typeof(GameExitAttribute));
			mPausedGame = false;
			Time.timeScale = 0f;

			// What the game kept across its scenes (managers, its screen and audio helpers, ...): switched off
			// first, so none of it reacts to the selection scene, and removed once that scene is up.
			List<GameObject> kept = new List<GameObject>();
			GameObject probe = new GameObject("probe");
			DontDestroyOnLoad(probe);
			foreach (GameObject root in probe.scene.GetRootGameObjects())
			{
				if (root != gameObject && root != probe)
				{
					kept.Add(root);
				}
			}
			Destroy(probe);
			foreach (GameObject root in kept)
			{
				root.SetActive(false);
			}
			AsyncOperation load = SceneManager.LoadSceneAsync(SelectorScene, LoadSceneMode.Single);
			while (!load.isDone)
			{
				yield return null;
			}
			Time.timeScale = 1f;
			AudioListener.pause = false;
			int removed = 0;
			foreach (GameObject root in kept)
			{
				if (root != null)
				{
					Destroy(root);
					removed++;
				}
			}
			yield return null;
			yield return null;
			StaticState.Restore(asm);
			RestoreSettings();
			mActive = null;
			mActiveAssembly = null;
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
			SaveStore.FlushAll();
			AudioListener.volume = SaveStore.MasterVolume;
			yield return Resources.UnloadUnusedAssets();
			GC.Collect();
			Debug.Log("[Collection] back at the selection (" + removed + " objects of " + game.DisplayName + " removed)");
			mBusy = false;
			yield return Fade(0f, 0.4f);
		}

		private static Assembly FindAssembly(string name)
		{
			foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (a.GetName().Name == name)
				{
					return a;
				}
			}
			return null;
		}

		private static readonly Dictionary<string, List<MethodInfo>> sHooks = new Dictionary<string, List<MethodInfo>>();

		private static void CallHooks(Assembly asm, Type attribute)
		{
			string key = asm.GetName().Name + "/" + attribute.Name;
			List<MethodInfo> methods;
			if (!sHooks.TryGetValue(key, out methods))
			{
				methods = new List<MethodInfo>();
				foreach (Type type in asm.GetTypes())
				{
					foreach (MethodInfo m in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
					{
						if (m.IsDefined(attribute, false) && m.GetParameters().Length == 0)
						{
							methods.Add(m);
						}
					}
				}
				sHooks[key] = methods;
			}
			foreach (MethodInfo m in methods)
			{
				try
				{
					m.Invoke(null, null);
				}
				catch (Exception e)
				{
					Debug.LogError("[Collection] " + m.DeclaringType.Name + "." + m.Name + ": " + (e.InnerException ?? e));
				}
			}
		}

		// ------------------------------------------------------------------ per-game settings

		private void ApplySettings(GameInfo g)
		{
			Physics.gravity = g.Gravity;
			Physics.defaultMaxAngularSpeed = g.MaxAngularSpeed;
			Time.fixedDeltaTime = g.FixedDeltaTime;
			Time.maximumDeltaTime = g.MaximumDeltaTime;
			for (int i = 0; i < 32; i++)
			{
				for (int j = i; j < 32; j++)
				{
					bool collide = (g.LayerCollisions[i] & (1u << j)) != 0;
					Physics.IgnoreLayerCollision(i, j, !collide);
				}
			}
			QualitySettings.SetQualityLevel(Application.isMobilePlatform ? g.MobileQuality : g.StandaloneQuality, true);
			if (g.Portrait)
			{
				SetPortrait();
			}
			else
			{
				SetLandscape();
			}
		}

		private void RestoreSettings()
		{
			Physics.gravity = mGravity;
			Physics.defaultMaxAngularSpeed = mMaxAngular;
			Time.fixedDeltaTime = mFixedDt;
			Time.maximumDeltaTime = mMaxDt;
			for (int i = 0; i < 32; i++)
			{
				for (int j = i; j < 32; j++)
				{
					Physics.IgnoreLayerCollision(i, j, !mCollisions[i, j]);
				}
			}
			QualitySettings.SetQualityLevel(mQuality, true);
			SetSelectorOrientation();
		}

		// Cordy Sky is portrait; the two older games are landscape. The selection screen works both ways (it has
		// a portrait layout), so on a phone it turns with the device.
		private void SetSelectorOrientation()
		{
#if UNITY_ANDROID || UNITY_IOS
			Screen.autorotateToPortrait = true;
			Screen.autorotateToPortraitUpsideDown = true;
			Screen.autorotateToLandscapeLeft = true;
			Screen.autorotateToLandscapeRight = true;
			StopCoroutine("AutoRotateWhenTurned");
			Screen.orientation = ScreenOrientation.AutoRotation;
			RequestAndroidOrientation(AndroidFullUser);
#elif UNITY_STANDALONE
			if (mResized && !Screen.fullScreen)
			{
				Screen.SetResolution(mSavedW, mSavedH, FullScreenMode.Windowed);
			}
			mResized = false;
#endif
		}

		// Cordy and Cordy 2: a phone turns to landscape (the selection screen may have been upright).
		private static void SetLandscape()
		{
#if UNITY_ANDROID || UNITY_IOS
			Screen.autorotateToPortrait = false;
			Screen.autorotateToPortraitUpsideDown = false;
			Screen.autorotateToLandscapeLeft = true;
			Screen.autorotateToLandscapeRight = true;
			TurnTo(true);
#endif
		}

#if UNITY_ANDROID || UNITY_IOS
		// Unity's AutoRotation keeps whatever orientation the screen is in when the phone's auto-rotate is off,
		// even one the game doesn't allow (Cordy 2 opened as a strip across an upright phone), and the selection
		// screen stayed sideways after a landscape game. Android's "user" orientations do the right thing: they
		// follow the sensor when auto-rotate is on and the phone's chosen orientation when it is off.
		private const int AndroidUserLandscape = 11;   // ActivityInfo.SCREEN_ORIENTATION_USER_LANDSCAPE
		private const int AndroidUserPortrait = 12;    // ActivityInfo.SCREEN_ORIENTATION_USER_PORTRAIT
		private const int AndroidFullUser = 13;        // ActivityInfo.SCREEN_ORIENTATION_FULL_USER

		private static void TurnTo(bool landscape)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			// Unity's own request first (it posts it to the UI thread), then ours, which lands after it.
			Screen.orientation = landscape ? ScreenOrientation.LandscapeLeft : ScreenOrientation.Portrait;
			RequestAndroidOrientation(landscape ? AndroidUserLandscape : AndroidUserPortrait);
#else
			if ((Screen.width > Screen.height) == landscape || sInst == null)
			{
				Screen.orientation = ScreenOrientation.AutoRotation;
				return;
			}
			Screen.orientation = landscape ? ScreenOrientation.LandscapeLeft : ScreenOrientation.Portrait;
			sInst.StopCoroutine("AutoRotateWhenTurned");
			sInst.StartCoroutine("AutoRotateWhenTurned", landscape);
#endif
		}

		private IEnumerator AutoRotateWhenTurned(bool landscape)
		{
			float end = Time.realtimeSinceStartup + 3f;
			while ((Screen.width > Screen.height) != landscape && Time.realtimeSinceStartup < end)
			{
				yield return null;
			}
			yield return new WaitForSecondsRealtime(0.3f);
			Screen.orientation = ScreenOrientation.AutoRotation;
		}

		private static void RequestAndroidOrientation(int orientation)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			try
			{
				using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
					activity.Call("runOnUiThread", new AndroidJavaRunnable(() => activity.Call("setRequestedOrientation", orientation)));
				}
			}
			catch (System.Exception e)
			{
				Debug.LogWarning("[Collection] orientation request failed: " + e.Message);
			}
#endif
		}
#endif

		private void SetPortrait()
		{
#if UNITY_ANDROID || UNITY_IOS
			Screen.autorotateToLandscapeLeft = false;
			Screen.autorotateToLandscapeRight = false;
			Screen.autorotateToPortrait = true;
			Screen.autorotateToPortraitUpsideDown = true;
			TurnTo(false);
#elif UNITY_STANDALONE
			// A window: make it portrait (as Cordy Sky's own build opened). Full screen: the game shows
			// itself between black bars.
			if (!Screen.fullScreen && Screen.width > Screen.height)
			{
				mSavedW = Screen.width;
				mSavedH = Screen.height;
				int h = Mathf.Min(960, Mathf.RoundToInt(Display.main.systemHeight * 0.85f));
				int w = Mathf.RoundToInt(h * 768f / 1214f);
				Screen.SetResolution(w, h, FullScreenMode.Windowed);
				mResized = true;
			}
#endif
		}

		// ------------------------------------------------------------------ selection screen extras

		private static void SelectorFrameRate()
		{
#if UNITY_STANDALONE
			if (QualitySettings.vSyncCount != 1)
			{
				QualitySettings.vSyncCount = 1;
			}
#else
			if (Application.targetFrameRate != 60)
			{
				Application.targetFrameRate = 60;
			}
#endif
		}

		// Page Up / Page Down: the same overall volume the games use.
		private static void SelectorVolumeKeys()
		{
#if UNITY_STANDALONE
			bool up = Input.GetKeyDown(KeyCode.PageUp);
			bool down = !up && Input.GetKeyDown(KeyCode.PageDown);
			if (!up && !down)
			{
				return;
			}
			float v = SaveStore.MasterVolume;
			v = up ? (v < 0.01f ? 0.01f : Mathf.Min(1f, v / 0.75f)) : (v * 0.75f < 0.01f ? 0f : v * 0.75f);
			SaveStore.MasterVolume = v;
			AudioListener.volume = v;
#endif
		}

		private IEnumerator Fade(float to, float seconds)
		{
			float from = mFadeAlpha;
			float start = Time.unscaledTime;
			while (true)
			{
				float k = Mathf.Clamp01((Time.unscaledTime - start) / Mathf.Max(0.01f, seconds));
				mFadeAlpha = Mathf.Lerp(from, to, UiKit.Ease(k));
				if (k >= 1f)
				{
					break;
				}
				yield return null;
			}
		}

		// For the test remote.
		public static string State()
		{
			Shell s = sInst;
			GameObject probe = new GameObject("probe");
			DontDestroyOnLoad(probe);
			List<string> kept = new List<string>();
			foreach (GameObject root in probe.scene.GetRootGameObjects())
			{
				if (root != probe)
				{
					kept.Add(root.name);
				}
			}
			DestroyImmediate(probe);
			return "game " + (s.mActive != null ? s.mActive.Id : "-") + ", scene " + SceneManager.GetActiveScene().name
				+ ", busy " + s.mBusy + ", dialog " + s.mDialog.IsOpen + ", inputBlocked " + InputBlocked
				+ ", timeScale " + Time.timeScale + ", audioPaused " + AudioListener.pause + ", volume " + AudioListener.volume.ToString("0.00")
				+ ", gravity " + Physics.gravity + ", quality " + QualitySettings.names[QualitySettings.GetQualityLevel()]
				+ ", window " + Screen.width + "x" + Screen.height + ", selected " + (s.mMenu != null ? s.mMenu.SelectedId : "-")
				+ ", kept [" + string.Join(", ", kept.ToArray()) + "]";
		}

		public static SelectorMenu Menu
		{
			get { return sInst != null ? sInst.mMenu : null; }
		}
	}
}
