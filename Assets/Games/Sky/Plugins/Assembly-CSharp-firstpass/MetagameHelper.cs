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
		IrisClosing = 4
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

	private sealed class ListDynamicActions_003Ec__Iterator5D : IEnumerator, IDisposable, IEnumerable, IEnumerable<string>, IEnumerator<string>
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
			ListDynamicActions_003Ec__Iterator5D obj = new ListDynamicActions_003Ec__Iterator5D();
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

	public LoadingUI loadingPrefab;

	public Anim levelTitlePrefab;

	public static string loadedLevelName = "Bootstrap";

	private static MetagameHelper cInst;

	private bool mPhaseComplete;

	private string mNextLevel = string.Empty;

	private LevelData mCurrentLevelData;

	private bool mReloading;

	private bool mShowMapAtEnd;

	private static bool mFirstTime = true;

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

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__Iterator5D obj = new ListDynamicActions_003Ec__Iterator5D();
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

	public bool WillShowMapAtEnd()
	{
		return mShowMapAtEnd;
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
		}
	}

	public static void LoadLevel(string name)
	{
		loadedLevelName = name;
		GameScope.LoadLevel(name);
	}

	public static AsyncOperation LoadLevelAsync(string name)
	{
		loadedLevelName = name;
		return GameScope.LoadLevelAsync(name);
	}

	public LevelData GetCurrentLevelData()
	{
		return mCurrentLevelData;
	}

	public void GoToLevel(string levelName)
	{
		mNextLevel = levelName;
		mPhaseComplete = true;
	}

	public void JumpToLevel(string levelName)
	{
		mNextLevel = levelName;
		previousLevel = "__JUMPING__";
		mPhaseComplete = true;
	}

	public void ReloadCurrentLevel()
	{
		mNextLevel = loadedLevelName;
		mPhaseComplete = true;
		mReloading = true;
	}

	protected override void Awake()
	{
		base.transform.localPosition = Vector3.zero;
		base.Awake();
	}

	private IEnumerator Start()
	{
		GamePrefs.Load();
		if (Application.loadedLevelName != null && Application.loadedLevelName != string.Empty)
		{
			loadedLevelName = Application.loadedLevelName;
		}
		if (mFirstTime)
		{
			mFirstTime = false;
			FirstTimeInit();
		}
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.OnLoadedLevel(loadedLevelName);
		}
		mStatus = FlowStatus.IrisOpening;
		Iris irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisIn.type = IrisType.TransitionIn;
		irisIn.waitBeforeFrames = 3f;
		irisIn.wait = true;
		Analytics.Inst.LevelStarted();
		mCurrentLevelData = LevelDatabase.Inst[loadedLevelName];
		if (SystemInfo.graphicsDeviceVendor != "Qualcomm")
		{
			Shader.WarmupAllShaders();
		}
		irisIn.wait = false;
		Cordy cordy = Cordy.Inst;
		while (cordy == null || !cordy.IsStarted)
		{
			yield return null;
			cordy = Cordy.Inst;
		}
		GC.Collect();
		Achievement.Inst.LevelStart();
		cordy.GetComponent<CordyInput>().DisableInput(null);
		if (mCurrentLevelData == null || !mCurrentLevelData.isRegularLevel || loadedLevelName != "Title")
		{
		}
		while (!irisIn.done)
		{
			yield return null;
		}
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
		HUD hud = GetComponentInChildren<HUD>();
		if (mCurrentLevelData == null || mCurrentLevelData.isRegularLevel)
		{
			if (mCurrentLevelData == null)
			{
				hud.showGear = true;
				hud.showHeight = true;
			}
			else
			{
				hud.showGear = mCurrentLevelData.isRegularLevel;
				hud.showHeight = mCurrentLevelData.isRegularLevel;
			}
		}
		else
		{
			hud.showGear = false;
			hud.showHeight = false;
		}
		IEnumerator hudProcess = hud.DoShowHUD();
		while (hudProcess.MoveNext())
		{
			yield return null;
		}
		mPhaseComplete = false;
		mStatus = FlowStatus.Gameplay;
		for (float t = 0f; t < 0.5f; t += Time.deltaTime)
		{
			yield return null;
		}
		if (onGameplayBegin != null)
		{
			onGameplayBegin(this);
		}
		else
		{
			Cordy.Inst.GetComponent<CordyInput>().EnableInput(null);
		}
		while (!mPhaseComplete)
		{
			yield return null;
		}
		Achievement.Inst.LevelEnd();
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
		PauseManager.Inst.Pause();
		cordy.GetComponent<CordyInput>().DisableInput(null);
		hud.ImmediateHideHUD();
		if (mReloading || previousLevel != "__JUMPING__")
		{
		}
		string nextLevel = mNextLevel;
		mStatus = FlowStatus.IrisClosing;
		Iris irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.waitAfterFrames = 4f;
		irisOut.destroyOnComplete = false;
		while (!irisOut.done)
		{
			yield return null;
		}
		if (!mReloading && previousLevel != "__JUMPING__" && mShowMapAtEnd)
		{
			mStatus = FlowStatus.CustomOutro;
			mShowMapAtEnd = false;
			PauseUI.Inst.ForceShowMenu();
			while (PauseUI.Inst.IsActive)
			{
				yield return null;
			}
			nextLevel = mNextLevel;
			mStatus = FlowStatus.IrisClosing;
		}
		PauseManager.Inst.Unpause(true);
		Analytics.Inst.LevelFinished();
		AutoSaver.SaveNow();
		IEnumerator processEquip = EquipMgr.Inst.Save();
		while (processEquip.MoveNext())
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
		if (!Application.isEditor)
		{
			Resource resource = ResourceMgr.Inst.Find<Resource>(nextLevel);
			if (resource != null && !resource.IsLoaded)
			{
				resource.Retain();
				yield return resource.PendingLoad;
			}
		}
		ScopedPrefs.SetString("LastLevelPlayed", nextLevel);
		LoadLevel(nextLevel);
	}

	public bool IsInvAlreadyUnlocked()
	{
		return true;
	}

	public IEnumerator DoInvUnlock()
	{
		yield return null;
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
