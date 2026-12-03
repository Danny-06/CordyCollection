using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateMgr : MonoBehaviour
{
	private struct Sequence
	{
		public List<CoroutineHandle> mFunctions;

		public bool mCleanUpZombies;

		public void Initialize()
		{
			mFunctions = new List<CoroutineHandle>();
			mCleanUpZombies = false;
		}

		private static bool IsZombie(CoroutineHandle target)
		{
			return target.mZombie;
		}

		public void Update(float delta)
		{
			if (mCleanUpZombies)
			{
				mFunctions.RemoveAll(IsZombie);
				mCleanUpZombies = false;
			}
			int count = mFunctions.Count;
			for (int i = 0; i < count; i++)
			{
				CoroutineHandle coroutineHandle = mFunctions[i];
				if (coroutineHandle.Update(delta))
				{
					mCleanUpZombies = true;
				}
			}
		}
	}

	private static UpdateMgr sInst;

	public static bool isQuitting;

	public static bool isQuittingOrExitingLevel;

	private Sequence[] mSequences = new Sequence[2];

	private static bool mConfirmedHasNavigationKeyboard;

	private static bool mIsUnbuggedXperia;

	public static UpdateMgr Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool ConfirmedHasNavigationKeyboard
	{
		get
		{
			return (!mIsUnbuggedXperia) ? mConfirmedHasNavigationKeyboard : JavaHelper.IsSlideOpen;
		}
	}

	public CoroutineHandle StartSequence(GameObject target, IEnumerator function, SequenceType type = SequenceType.Normal, bool syncStart = false)
	{
		if (!syncStart || function.MoveNext())
		{
			CoroutineHandle coroutineHandle = new CoroutineHandle(target, function, type);
			mSequences[(int)type].mFunctions.Add(coroutineHandle);
			if (syncStart)
			{
				coroutineHandle.ProcessMoveResult();
			}
			return coroutineHandle;
		}
		return null;
	}

	public void StartSequence(ref CoroutineHandle coroutineHandle, GameObject target, IEnumerator function, SequenceType type = SequenceType.Normal, bool syncStart = false)
	{
		if (coroutineHandle != null)
		{
			StopSequence(coroutineHandle);
		}
		coroutineHandle = StartSequence(target, function, type, syncStart);
	}

	public void StopSequence(CoroutineHandle handle)
	{
		if (handle != null && !handle.mZombie)
		{
			handle.mZombie = true;
			mSequences[(int)handle.mType].mCleanUpZombies = true;
		}
	}

	private void Awake()
	{
		isQuittingOrExitingLevel = false;
		if (sInst == null)
		{
			sInst = this;
		}
		else
		{
			Debug.LogError("There are multiple UpdateMgr");
		}
		for (int i = 0; i < 2; i++)
		{
			mSequences[i].Initialize();
		}
		if (JavaHelper.PhoneModel.ToLower().Contains("r800") || JavaHelper.PhoneModel.ToLower().Contains("z1i"))
		{
			mIsUnbuggedXperia = true;
		}
	}

	private void Start()
	{
		if (MetagameHelper.Inst != null)
		{
			MetagameHelper.Inst.onExitLevel += (Dispatcher sender) =>
			{
				isQuittingOrExitingLevel = true;
			};
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		for (int i = 0; i < 2; i++)
		{
			mSequences[i].Initialize();
		}
	}

	private void Update()
	{
		CheckInputHack();
		mSequences[1].Update(RealTime.DeltaTime);
		if (!PauseManager.Inst.IsPaused())
		{
			mSequences[0].Update(Time.deltaTime);
		}
	}

	private void OnApplicationQuit()
	{
		isQuitting = true;
		isQuittingOrExitingLevel = true;
	}

	private void CheckInputHack()
	{
		bool flag = mIsUnbuggedXperia && !JavaHelper.IsSlideOpen;
		if ((!mConfirmedHasNavigationKeyboard || flag) && (GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown((KeyCode)10) || GameInput.GetKeyDown(KeyCode.JoystickButton0) || GameInput.GetKeyDown(KeyCode.Alpha1) || GameInput.GetKeyDown(KeyCode.UpArrow) || GameInput.GetKeyDown(KeyCode.W) || GameInput.GetKeyDown(KeyCode.LeftArrow) || GameInput.GetKeyDown(KeyCode.A) || GameInput.GetKeyDown(KeyCode.DownArrow) || GameInput.GetKeyDown(KeyCode.S) || GameInput.GetKeyDown(KeyCode.RightArrow) || GameInput.GetKeyDown(KeyCode.D)))
		{
			mConfirmedHasNavigationKeyboard = true;
			if (flag)
			{
				mIsUnbuggedXperia = false;
			}
		}
	}
}
