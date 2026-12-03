using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

[AddComponentMenu("Gameplay/Metagame Helper")]
public class MetagameHelper : Dispatcher, IDynamicActor
{
	public enum FlowStatus
	{
		IrisOpening = 0,
		CustomIntro = 1,
		Gameplay = 2,
		CustomOutro = 3,
		IrisClosing = 4,
		AboutToLoadNextLevel = 5
	}

	public enum MenuStatus
	{
		NotInMenu = 0,
		StartMenu = 1,
		PauseMenu = 2,
		TapGameMenu = 3,
		AchievementReviewMenu = 4,
		ResultsMenu = 5,
		StoreMenu = 6,
		Cutscene = 7
	}

	private sealed class ListDynamicActions_003Ec__IteratorF5 : IEnumerable<string>, IEnumerator<string>, IDisposable, IEnumerator, IEnumerable
	{
		internal int _003Ci_003E__0;

		internal int _0024PC;

		internal string _0024current;

		internal MetagameHelper _003C_003Ef__this;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cstring_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _0024current;
			}
		}

		[DebuggerHidden]
		private string System_002ECollections_002EGeneric_002EIEnumerator_003Cstring_003E_002Eget_Current()
		{
			return _0024current;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (Interlocked.CompareExchange(ref _0024PC, 0, -2) == -2)
			{
				return this;
			}
			ListDynamicActions_003Ec__IteratorF5 obj = new ListDynamicActions_003Ec__IteratorF5();
			obj._003C_003Ef__this = _003C_003Ef__this;
			return obj;
		}

		public bool MoveNext()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 0u:
				_003Ci_003E__0 = 0;
				goto IL_0069;
			case 1u:
				{
					_003Ci_003E__0++;
					goto IL_0069;
				}
				IL_0069:
				if (_003Ci_003E__0 < _003C_003Ef__this.levels.Length)
				{
					_0024current = "Goto" + _003C_003Ef__this.levels[_003Ci_003E__0];
					_0024PC = 1;
					return true;
				}
				_0024PC = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_0024PC = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private const string kPrefix = "Goto";

	private FlowStatus mStatus;

	private MenuStatus mMenuStatus;

	public static string previousLevel = string.Empty;

	public Iris irisPrefab;

	public string[] levels;

	public Anim loadingPrefab;

	public static string loadedSceneName = "Bootstrap";

	public static string loadedLevelName = "Bootstrap";

	private static MetagameHelper cInst;

	private bool mPhaseComplete;

	private string mNextLevel = string.Empty;

	private LevelData mCurrentLevelData;

	private bool mReloading;

	private bool mShowMapAtEnd;

	private bool mShowVideoAtEnd;

	private static bool mFirstTime = true;

	public bool skipIrisIn;

	public bool skipWaitForCordy;

	private static bool pastFirstAwake;

	public FlowStatus Status
	{
		get
		{
			return mStatus;
		}
	}

	public MenuStatus Menu
	{
		get
		{
			return mMenuStatus;
		}
		set
		{
			mMenuStatus = value;
		}
	}

	public static MetagameHelper Inst
	{
		get
		{
			return (!(cInst == null)) ? cInst : (cInst = SceneHelper.Find<MetagameHelper>());
		}
	}

	public event Callback onCustomIntro;

	public event Callback onGameplayBegin;

	public event Callback onCustomOutro;

	public event Callback onQuitApp;

	public event Callback onExitLevel;

	public event Callback onEnterLevel;

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__IteratorF5 obj = new ListDynamicActions_003Ec__IteratorF5();
		obj._003C_003Ef__this = this;
		obj._0024PC = -2;
		return obj;
	}

	void IDynamicActor.DoAction(Dispatcher sender, string action)
	{
		if (mStatus == FlowStatus.Gameplay && action.StartsWith("Goto"))
		{
			mNextLevel = action.Substring("Goto".Length);
			mPhaseComplete = true;
		}
	}

	public void ShowMapAtEnd()
	{
		mShowMapAtEnd = true;
	}

	public void ShowVideoAtEnd()
	{
		mShowVideoAtEnd = true;
	}

	public bool WillShowMapAtEnd()
	{
		return mShowMapAtEnd;
	}

	public bool WillShowVideoAtEnd()
	{
		return mShowVideoAtEnd;
	}

	public bool IsShowingMapAtEnd()
	{
		return mShowMapAtEnd && mStatus == FlowStatus.CustomOutro;
	}

	public bool IsPhaseComplete()
	{
		return mPhaseComplete;
	}

	public void CompleteCustomIntro(Dispatcher sender)
	{
		if (mStatus == FlowStatus.CustomIntro)
		{
			mPhaseComplete = true;
		}
	}

	public void CompleteCustomOutro(Dispatcher sender)
	{
		if (mStatus == FlowStatus.CustomOutro)
		{
			mPhaseComplete = true;
		}
	}

	public void EndLevel()
	{
		if (mStatus == FlowStatus.Gameplay)
		{
			mPhaseComplete = true;
			if (mCurrentLevelData != null)
			{
				mNextLevel = mCurrentLevelData.nextLevel;
			}
		}
	}

	public static void LoadLevel(string levelName)
	{
		loadedSceneName = LevelDatabase.GetSceneName(levelName);
		loadedLevelName = levelName;
		MetagameHelper inst = Inst;
		if ((bool)inst && inst.onExitLevel != null)
		{
			inst.onExitLevel(inst);
		}
		GamePrefs.SaveFinish();
		GameScope.LoadLevel(loadedSceneName);
	}

	public static void LoadScene(string sceneName)
	{
		loadedSceneName = sceneName;
		loadedLevelName = LevelDatabase.GetLevelName(sceneName);
		MetagameHelper inst = Inst;
		if ((bool)inst && inst.onExitLevel != null)
		{
			inst.onExitLevel(inst);
		}
		GamePrefs.SaveFinish();
		GameScope.LoadLevel(sceneName);
	}

	public static AsyncOperation LoadLevelAsync(string levelName)
	{
		loadedSceneName = LevelDatabase.GetSceneName(levelName);
		loadedLevelName = levelName;
		MetagameHelper inst = Inst;
		if ((bool)inst && inst.onExitLevel != null)
		{
			inst.onExitLevel(inst);
		}
		GamePrefs.SaveFinish();
		return GameScope.LoadLevelAsync(loadedSceneName);
	}

	public static AsyncOperation LoadSceneAsync(string sceneName)
	{
		loadedSceneName = sceneName;
		loadedLevelName = LevelDatabase.GetLevelName(sceneName);
		MetagameHelper inst = Inst;
		if ((bool)inst && inst.onExitLevel != null)
		{
			inst.onExitLevel(inst);
		}
		GamePrefs.SaveFinish();
		return GameScope.LoadLevelAsync(sceneName);
	}

	private void OnApplicationQuit()
	{
		if (onQuitApp != null)
		{
			onQuitApp(this);
		}
	}

	public LevelData GetCurrentLevelData()
	{
		return mCurrentLevelData;
	}

	public void GoToLevel(string levelName)
	{
		GoToScene(LevelDatabase.GetSceneName(levelName));
	}

	public void GoToScene(string sceneName)
	{
		mNextLevel = sceneName;
		mPhaseComplete = true;
	}

	public void JumpToLevel(string levelName)
	{
		JumpToScene(LevelDatabase.GetSceneName(levelName));
	}

	public void JumpToScene(string sceneName)
	{
		mNextLevel = sceneName;
		previousLevel = "__JUMPING__";
		mPhaseComplete = true;
	}

	public void ReloadCurrentLevel()
	{
		mNextLevel = loadedSceneName;
		mPhaseComplete = true;
		mReloading = true;
	}

	protected override void Awake()
	{
		if (cInst == null)
		{
			cInst = this;
		}
		base.transform.localPosition = Vector3.zero;
		base.Awake();
		if (pastFirstAwake)
		{
			PortCompat.UnloadAsset(loadingPrefab.GetComponent<Atlas>().textureSheet);
		}
		else
		{
			pastFirstAwake = true;
		}
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.Normal, true);
	}

	private IEnumerator DoStart()
	{
		GamePrefs.Load();
		if (Application.loadedLevelName != null && Application.loadedLevelName != string.Empty)
		{
			loadedSceneName = Application.loadedLevelName;
			loadedLevelName = LevelDatabase.GetLevelName(loadedSceneName);
		}
		DialogFX.dialogShowingCount = 0;
		if (mFirstTime)
		{
			mFirstTime = false;
			FirstTimeInit();
		}
		if (onEnterLevel != null)
		{
			onEnterLevel(this);
		}
		mStatus = FlowStatus.IrisOpening;
		Iris irisIn = null;
		if (!irisPrefab)
		{
			skipIrisIn = true;
		}
		if (!skipIrisIn)
		{
			irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
			irisIn.type = IrisType.TransitionIn;
			irisIn.waitBeforeFrames = 6f;
			irisIn.wait = true;
		}
		mCurrentLevelData = LevelDatabase.Inst[loadedLevelName];
		if (SystemInfo.graphicsDeviceVendor != "Qualcomm")
		{
			Shader.WarmupAllShaders();
		}
		if (!skipIrisIn)
		{
			irisIn.wait = false;
		}
		Cordy cordy = Cordy.Inst;
		if (!skipWaitForCordy)
		{
			for (int i = 0; i < 30; i++)
			{
				if (cordy != null && cordy.IsStarted)
				{
					cordy = Cordy.Inst;
					break;
				}
				yield return null;
			}
		}
		if ((bool)FlareMgr.Inst)
		{
			FlareMgr.Inst.Enable(true);
		}
		HUD hud = null;
		List<AppDrop> zapdrops = new List<AppDrop>();
		if ((bool)cordy)
		{
			Achievement.Inst.LevelStart();
			hud = GetComponentInChildren<HUD>();
			if (mCurrentLevelData == null || mCurrentLevelData.isRegularLevel)
			{
				int numZaps = 0;
				UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(Transform));
				for (int j = 0; j < array.Length; j++)
				{
					Transform t = (Transform)array[j];
					if (!(t.parent != null))
					{
						AppDrop[] apps = t.GetComponentsInChildren<AppDrop>(true);
						zapdrops.AddRange(apps);
						numZaps += apps.Length;
					}
				}
				if ((bool)hud)
				{
					if (mCurrentLevelData == null)
					{
						hud.showGear = true;
						hud.goalSeconds = 300;
						hud.maxZaps = numZaps;
					}
					else
					{
						hud.showGear = mCurrentLevelData.isRegularLevel;
						hud.goalSeconds = mCurrentLevelData.goalSeconds;
						hud.maxZaps = numZaps;
					}
				}
				zapdrops.Sort((AppDrop a, AppDrop b) =>
				{
					Vector3 initialPosition = a.initialPosition;
					Vector3 initialPosition2 = b.initialPosition;
					if (!MathUtil.NearEqual(initialPosition.x + initialPosition.y + initialPosition.z, initialPosition2.x + initialPosition2.y + initialPosition2.z))
					{
						return (initialPosition.x + initialPosition.y + initialPosition.z).CompareTo(initialPosition2.x + initialPosition2.y + initialPosition2.z);
					}
					if (!MathUtil.NearEqual(initialPosition.x, initialPosition2.x))
					{
						return initialPosition.x.CompareTo(initialPosition2.x);
					}
					return (!MathUtil.NearEqual(initialPosition.y, initialPosition2.y)) ? initialPosition.y.CompareTo(initialPosition2.y) : initialPosition.z.CompareTo(initialPosition2.z);
				});
				if (GameStatusData.Inst != null)
				{
					LevelStatusData lsd = GameStatusData.Inst.GetOrCreateLevelStatus(loadedSceneName);
					if (lsd != null)
					{
						if (lsd.zapsCollected.Length < numZaps)
						{
							bool[] zapsCollected = new bool[numZaps];
							Array.Copy(lsd.zapsCollected, 0, zapsCollected, 0, lsd.zapsCollected.Length);
							lsd.zapsCollected = zapsCollected;
						}
						for (int i2 = 0; i2 < numZaps; i2++)
						{
							if (lsd.zapsCollected[i2])
							{
								AppDrop zapdrop = zapdrops[i2];
								zapdrop.SetIsGhost();
							}
						}
					}
				}
			}
			else if ((bool)hud)
			{
				hud.showGear = false;
				hud.goalSeconds = 0;
				hud.maxZaps = 0;
			}
			cordy.ClearVelocity();
			for (int i3 = 0; i3 < 8; i3++)
			{
				cordy.Body.isKinematic = true;
				yield return null;
			}
			cordy.Body.isKinematic = false;
		}
		if ((bool)cordy && !skipIrisIn)
		{
			cordy.GetComponent<CordyInput>().DisableInput(null);
		}
		if (mCurrentLevelData == null || !mCurrentLevelData.isRegularLevel || loadedLevelName != "Title")
		{
		}
		if ((bool)irisIn)
		{
			while (!irisIn.done)
			{
				yield return null;
			}
		}
		if ((bool)cordy)
		{
			mStatus = FlowStatus.CustomIntro;
			if (onCustomIntro != null)
			{
				mPhaseComplete = false;
				onCustomIntro(this);
				while (!mPhaseComplete)
				{
					yield return null;
				}
			}
			bool anyDemoPlaying = false;
			UnityEngine.Object[] array2 = UnityEngine.Object.FindObjectsOfType(typeof(DemoRecorder));
			for (int num = 0; num < array2.Length; num++)
			{
				DemoRecorder dr = (DemoRecorder)array2[num];
				if (dr.IsPlaying)
				{
					anyDemoPlaying = true;
					break;
				}
			}
			if (!anyDemoPlaying && (bool)hud && hud != null && hud.gameObject.activeInHierarchy)
			{
				IEnumerator hudProcess = hud.DoShowHUD();
				while (hudProcess.MoveNext())
				{
					yield return null;
				}
			}
		}
		mPhaseComplete = false;
		mStatus = FlowStatus.Gameplay;
		if (!skipIrisIn)
		{
			for (float t2 = 0f; t2 < 0.5f; t2 += Time.deltaTime)
			{
				yield return null;
			}
		}
		if (onGameplayBegin != null)
		{
			onGameplayBegin(this);
		}
		else if ((bool)cordy)
		{
			cordy.GetComponent<CordyInput>().EnableInput(null);
		}
		if (FlurryHelper.Inst != null)
		{
			string levelName = ((mCurrentLevelData == null) ? Application.loadedLevelName : mCurrentLevelData.levelName);
			if (levelName != "Opening")
			{
				FlurryHelper.Inst.flurryLogEvent("LevelStart_" + levelName, FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelName), FlurryHelper.Inst.LevelStars(levelName), FlurryHelper.Inst.Zaps(levelName), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
			}
		}
		while (!mPhaseComplete)
		{
			yield return null;
		}
		while (mMenuStatus == MenuStatus.Cutscene)
		{
			yield return null;
		}
		if ((bool)cordy && !mReloading)
		{
			Achievement.Inst.LevelEnd();
		}
		if (!mReloading && previousLevel != "__JUMPING__")
		{
			if (GameStatusData.Inst != null && mCurrentLevelData != null && mCurrentLevelData.isRegularLevel)
			{
				LevelStatusData lsd2 = GameStatusData.Inst.GetOrCreateLevelStatus(loadedSceneName);
				if (lsd2 != null)
				{
					lsd2.completed = true;
					int numZaps2 = zapdrops.Count;
					for (int i4 = 0; i4 < numZaps2; i4++)
					{
						AppDrop zapdrop2 = zapdrops[i4];
						bool collected = !zapdrop2 || zapdrop2.alreadyCollected;
						lsd2.zapsCollected[i4] = collected;
					}
				}
			}
			GameStatusData.Inst.Save();
		}
		else
		{
			GameStatusData.Inst.Load();
		}
		mStatus = FlowStatus.CustomOutro;
		if (onCustomOutro != null)
		{
			mPhaseComplete = false;
			onCustomOutro(this);
			while (!mPhaseComplete)
			{
				yield return null;
			}
		}
		if ((bool)FlareMgr.Inst)
		{
			FlareMgr.Inst.Enable(false);
		}
		if ((bool)IndicatorUI.Inst)
		{
			IndicatorUI.Inst.HideAll();
		}
		PauseManager.Inst.Pause();
		if ((bool)cordy)
		{
			cordy.GetComponent<CordyInput>().DisableInput(null);
			if ((bool)hud)
			{
				hud.ImmediateHideHUD();
			}
		}
		PauseManager.Inst.Unpause(true);
		string nextLevel = mNextLevel;
		mStatus = FlowStatus.IrisClosing;
		Iris irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.waitAfterFrames = 4f;
		irisOut.destroyOnComplete = false;
		yield return null;
		if (loadedLevelName != "PreVideo")
		{
			while (!irisOut.done)
			{
				yield return null;
			}
			mStatus = FlowStatus.AboutToLoadNextLevel;
			yield return null;
			yield return null;
		}
		else
		{
			mStatus = FlowStatus.AboutToLoadNextLevel;
			yield return null;
		}
		if (mShowMapAtEnd && loadedLevelName == "level3-10")
		{
			while (AutoSaver.saving != 0)
			{
				yield return null;
			}
			GamePrefs.SaveFinish();
			WorldMapSequence.ForceReloadTexures();
			nextLevel = "levelEnding";
			mShowMapAtEnd = false;
		}
		if (!mReloading && previousLevel != "__JUMPING__")
		{
			if (mShowVideoAtEnd)
			{
				while (AutoSaver.saving != 0)
				{
					yield return null;
				}
				LoadScene("PreVideo");
				yield return null;
			}
			if (mShowMapAtEnd)
			{
				if ((bool)irisPrefab)
				{
					irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
					irisIn.type = IrisType.TransitionIn;
					irisIn.waitBeforeFrames = 3f;
					irisIn.destroyOnComplete = true;
				}
				mStatus = FlowStatus.CustomOutro;
				yield return null;
				irisOut.gameObject.layer = 0;
				irisOut.destroyOnComplete = true;
				if (loadedLevelName == "PreVideo")
				{
					while (!irisOut.done)
					{
						yield return null;
					}
					yield return null;
					yield return null;
				}
				PauseUI.Inst.ForceShowMenu();
				mPhaseComplete = false;
				while (!mPhaseComplete)
				{
					yield return null;
				}
				mShowMapAtEnd = false;
				nextLevel = mNextLevel;
				mStatus = FlowStatus.IrisClosing;
				irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
				irisOut.type = IrisType.TransitionOut;
				irisOut.waitAfterFrames = 4f;
				irisOut.destroyOnComplete = false;
				while (!irisOut.done)
				{
					yield return null;
				}
				mStatus = FlowStatus.AboutToLoadNextLevel;
				yield return null;
				yield return null;
			}
		}
		if ((bool)IndicatorUI.Inst && IndicatorUI.Inst.Exists(IndicatorUI.Index.Tap))
		{
			IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap).InstantForceHide();
		}
		IEnumerator processEquip = EquipMgr.Inst.Save();
		while (processEquip.MoveNext())
		{
			yield return null;
		}
		while (NewDialog.IsShowing)
		{
			yield return null;
		}
		if (nextLevel.Length <= 0)
		{
			yield break;
		}
		if (!mReloading)
		{
			if (previousLevel == "__JUMPING__")
			{
				previousLevel = string.Empty;
			}
			else
			{
				previousLevel = loadedLevelName;
			}
		}
		if ((bool)LoadingUI.Inst)
		{
			Anim loadingAnim = UnityEngine.Object.Instantiate(loadingPrefab) as Anim;
			LoadingUI.Inst.InitializeAnim(loadingAnim, true);
			loadingAnim.PlayTrack(0, 1f, LoopType.Clamp);
			while (!loadingAnim.AtEnd)
			{
				yield return null;
			}
			if ((bool)IndicatorUI.Inst && IndicatorUI.Inst.Exists(IndicatorUI.Index.Tap))
			{
				IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap).InstantForceHide();
			}
			yield return null;
			yield return null;
			yield return null;
		}
		while (AutoSaver.saving != 0)
		{
			yield return null;
		}
		ScopedPrefs.SetString("LastLevelPlayed", nextLevel);
		LoadScene(nextLevel);
	}

	public bool IsInvAlreadyUnlocked()
	{
		return true;
	}

	public IEnumerator DoInvUnlock()
	{
		yield return null;
	}

	public static bool IsInRegularLevel()
	{
		MetagameHelper inst = Inst;
		if (!inst || inst.mCurrentLevelData == null)
		{
			return false;
		}
		return inst.mCurrentLevelData.isRegularLevel;
	}

	private void OnDestroy()
	{
		if (cInst == this)
		{
			cInst = null;
		}
	}

	private void FirstTimeInit()
	{
	}
}
