using System;
using UnityEngine;

public class SystemPause : MonoBehaviour
{
	private enum LockState
	{
		UNPAUSED = 0,
		PAUSED = 1,
		LOCKED_SCREEN = 2
	}

	public Delegates.Action<bool> onPause;

	private static SystemPause sInst;

	private LockState mLockState;

	private bool mIsFirstTime = true;

	private DateTime mPauseTime;

	public static SystemPause Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("SystemPause(Clone)").AddComponent<SystemPause>();
			}
			return sInst;
		}
	}

	public static bool InstExists
	{
		get
		{
			return sInst != null;
		}
	}

	private void Awake()
	{
		sInst = this;
		UnityEngine.Object.DontDestroyOnLoad(sInst);
		ScreenEvent.Initialize();
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			if (mLockState == LockState.UNPAUSED)
			{
				if (onPause != null)
				{
					onPause(true);
				}
				mLockState = LockState.PAUSED;
				mPauseTime = DateTime.Now;
			}
		}
		else
		{
			if (mLockState != LockState.PAUSED)
			{
				return;
			}
			if (ScreenEvent.IsLocked())
			{
				mLockState = LockState.LOCKED_SCREEN;
				return;
			}
			if (onPause != null)
			{
				onPause(false);
			}
			mLockState = LockState.UNPAUSED;
		}
	}

	private void Update()
	{
		if (mLockState == LockState.LOCKED_SCREEN && !ScreenEvent.IsLocked())
		{
			if (onPause != null)
			{
				onPause(false);
			}
			mLockState = LockState.UNPAUSED;
		}
	}
}
