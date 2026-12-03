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

	private sealed class ListDynamicActions_003Ec__Iterator41 : IEnumerator, IDisposable, IEnumerable, IEnumerable<string>, IEnumerator<string>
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
			ListDynamicActions_003Ec__Iterator41 obj = new ListDynamicActions_003Ec__Iterator41();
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

	private int mNumGearsCounted;

	private bool mShowMapAtEnd;

	private static bool mFirstTime = true;

	public FlowStatus Status
	{
		get
		{
			return mStatus;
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

	public event Callback onExitLevel;

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__Iterator41 obj = new ListDynamicActions_003Ec__Iterator41();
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

	public static IEnumerator LoadLevel(string name)
	{
		loadedLevelName = name;
		MetagameHelper inst = Inst;
		if ((bool)inst && inst.onExitLevel != null)
		{
			inst.onExitLevel(inst);
		}
		GameScope.LoadLevel(name);
		yield return null;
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
		base.Awake();
		CollectibleGear[] array = UnityEngine.Object.FindObjectsOfType(typeof(CollectibleGear)) as CollectibleGear[];
		mNumGearsCounted = array.Length;
	}

	private IEnumerator Start()
	{
		if (Application.loadedLevelName != null && Application.loadedLevelName != string.Empty)
		{
			loadedLevelName = Application.loadedLevelName;
		}
		GenerateStaticBatch.Generate();
		if (mFirstTime)
		{
			mFirstTime = false;
			FirstTimeInit();
		}
		SettingsMgr.Inst.InitializeLevel();
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.OnLoadedLevel(loadedLevelName);
		}
		mStatus = FlowStatus.IrisOpening;
		Iris iris = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		float irisDist = new Vector2(Camera.main.nearClipPlane, iris.outerRadius).magnitude;
		iris.transform.parent = Camera.main.transform;
		iris.transform.localRotation = Quaternion.identity;
		iris.transform.localPosition = new Vector3(0f, 0f, irisDist);
		iris.inDelay = 0.5f;
		iris.outerRadius *= irisDist * 3.3333333f;
		iris.innerRadius = 0f;
		iris.targetInnerRadius = iris.outerRadius;
		iris.outDelay = 0f;
		Analytics.Inst.LevelStarted();
		if (loadingPrefab != null)
		{
			iris.pause = true;
			LoadingUI loadingUi = UnityEngine.Object.Instantiate(loadingPrefab) as LoadingUI;
			loadingUi.transitionOut = true;
			while (!loadingUi.IsDone)
			{
				yield return null;
			}
			UnityEngine.Object.Destroy(loadingUi.gameObject);
			iris.pause = false;
		}
		mCurrentLevelData = LevelDatabase.Inst[loadedLevelName];
		AudioSource[] audioSources = UnityEngine.Object.FindObjectsOfType(typeof(AudioSource)) as AudioSource[];
		List<AudioClip> playedClips = new List<AudioClip>();
		AudioSource[] array = audioSources;
		foreach (AudioSource audioSource in array)
		{
			if (!playedClips.Contains(audioSource.clip) && !audioSource.isPlaying)
			{
				playedClips.Add(audioSource.clip);
				audioSource.PlayOneShot(audioSource.clip, 0f);
				audioSource.Stop();
			}
		}
		Shader.WarmupAllShaders();
		if (mCurrentLevelData != null)
		{
			mCurrentLevelData.goalCollection = mNumGearsCounted;
		}
		Cordy cordy = Cordy.Inst;
		while (cordy == null || !cordy.IsStarted)
		{
			yield return null;
			cordy = Cordy.Inst;
		}
		GC.Collect();
		cordy.GetComponent<CordyInput>().DisableInput(null);
		if (mCurrentLevelData != null && mCurrentLevelData.showResultScreen && loadedLevelName != "Title")
		{
			yield return RealTime.Inst.WaitForSeconds(0.5f);
			Anim levelTitle = UnityEngine.Object.Instantiate(levelTitlePrefab) as Anim;
			levelTitle.Batch.GetTextField("txt_titleLevel").DrawText(mCurrentLevelData.levelDisplayName);
			while (!levelTitle.AtEnd)
			{
				yield return null;
			}
			UnityEngine.Object.Destroy(levelTitle.gameObject);
			levelTitle = null;
		}
		else
		{
			while (!iris.IsComplete)
			{
				yield return null;
			}
		}
		iris = null;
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
		if (mCurrentLevelData == null || mCurrentLevelData.showHUDGear || mCurrentLevelData.showHUDBattery || mCurrentLevelData.showHUDTime || mCurrentLevelData.showMapButton)
		{
			if (mCurrentLevelData == null)
			{
				hud.showGear = true;
				hud.showBattery = true;
				hud.showTime = true;
				hud.showMapButton = true;
			}
			else
			{
				hud.showGear = mCurrentLevelData.showHUDGear;
				hud.showBattery = mCurrentLevelData.showHUDBattery;
				hud.showTime = mCurrentLevelData.showHUDTime;
				hud.showMapButton = mCurrentLevelData.showMapButton;
			}
		}
		else
		{
			hud.showGear = false;
			hud.showBattery = false;
			hud.showTime = false;
			hud.showMapButton = false;
		}
		IEnumerator hudProcess = hud.ShowHUD();
		while (hudProcess.MoveNext())
		{
			cordy.Status.playSeconds = 0f;
			yield return null;
		}
		cordy.Status.playSeconds = 0f;
		mPhaseComplete = false;
		mStatus = FlowStatus.Gameplay;
		for (float t = 0f; t < 0.5f; t += Time.deltaTime)
		{
			yield return null;
		}
		if ((bool)PurchaseUI.Inst)
		{
			PurchaseUI.Inst.Enable(true);
		}
		if (onGameplayBegin != null)
		{
			onGameplayBegin(this);
		}
		else
		{
			Cordy.Inst.GetComponent<CordyInput>().EnableInput(null);
		}
		if ((bool)PurchaseUI.Inst)
		{
			float startTime = Time.realtimeSinceStartup;
			while (!mPhaseComplete)
			{
				float diff = Time.realtimeSinceStartup - startTime;
				if (diff < 3f)
				{
					yield return null;
					continue;
				}
				break;
			}
		}
		while (!mPhaseComplete)
		{
			yield return null;
		}
		if (InventoryUI.IsShowing)
		{
			InventoryUI.RequestClose();
			while (InventoryUI.IsShowing)
			{
				yield return null;
			}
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
		PauseManager.Inst.Pause();
		cordy.GetComponent<CordyInput>().DisableInput(null);
		hud.ImmediateHideHUD();
		if (!mReloading && previousLevel != "__JUMPING__")
		{
			ResultUI result = GetComponentInChildren<ResultUI>();
			IEnumerator resultProcess = result.ShowResult();
			while (resultProcess.MoveNext())
			{
				yield return null;
			}
		}
		string nextLevel = mNextLevel;
		mStatus = FlowStatus.IrisClosing;
		iris = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisDist = new Vector2(Camera.main.nearClipPlane, iris.outerRadius).magnitude;
		iris.transform.parent = Camera.main.transform;
		iris.transform.localRotation = Quaternion.identity;
		iris.transform.localPosition = new Vector3(0f, 0f, irisDist);
		iris.inDelay = 0f;
		iris.outerRadius *= irisDist * 3.3333333f;
		iris.innerRadius = iris.outerRadius;
		iris.targetInnerRadius = 0f;
		iris.outDelay = 0f;
		while (!iris.IsComplete)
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
		SettingsMgr.Inst.FinalizeLevel();
		Analytics.Inst.LevelEnded();
		if (loadingPrefab != null)
		{
			yield return new WaitForSeconds(0.5f);
			LoadingUI loadingUi2 = UnityEngine.Object.Instantiate(loadingPrefab) as LoadingUI;
			while (!loadingUi2.IsDone)
			{
				yield return null;
			}
		}
		SaveManager.Inst.StartSavingData(null);
		while (SaveManager.Inst.IsProcessing)
		{
			yield return null;
		}
		IEnumerator processInv = InventoryMgr.Inst.Save();
		while (processInv.MoveNext())
		{
			yield return null;
		}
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
		SaveManager.DataV2.LevelRecord saveRecord = SaveManager.Inst.GetLevelRecord(nextLevel);
		if (saveRecord != null && !saveRecord.IsPurchased())
		{
			nextLevel = "Title";
		}
		ScopedPrefs.SetString("LastLevelPlayed", nextLevel);
		IEnumerator load = LoadLevel(nextLevel);
		while (load.MoveNext())
		{
			yield return null;
		}
	}

	public bool IsInvAlreadyUnlocked()
	{
		if (mCurrentLevelData != null && mCurrentLevelData.invUnlock.Length > 0)
		{
			InventoryMgr.Record recordById = InventoryMgr.Inst.GetRecordById(mCurrentLevelData.invUnlock);
			if (recordById != null && (!recordById.IsListed || Application.isEditor) && !recordById.isUnlocked)
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerator DoInvUnlock()
	{
		if (mCurrentLevelData != null && mCurrentLevelData.invUnlock.Length > 0)
		{
			InventoryMgr.Record data = InventoryMgr.Inst.GetRecordById(mCurrentLevelData.invUnlock);
			if (data != null && (!data.IsListed || Application.isEditor) && !data.isUnlocked)
			{
				data.isUnlocked = true;
				yield return StartCoroutine(InventoryMgr.Inst.Save());
				yield return StartCoroutine(PurchaseUI.Inst.DoAnnounceInventoryPurchase(data, "ctBonus", "cmBonus"));
			}
		}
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
