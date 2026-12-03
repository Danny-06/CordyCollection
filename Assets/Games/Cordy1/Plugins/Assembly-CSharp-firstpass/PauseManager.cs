using System;
using UnityEngine;

public class PauseManager : MonoBehaviour
{
	private class PauseGuard : IDisposable
	{
		public void Dispose()
		{
			Inst.Unpause();
		}
	}

	private static PauseManager mInst;

	private float mUnpausedTimeScale = 1f;

	internal int mPauseCount;

	public static PauseManager Inst
	{
		get
		{
			if (mInst == null)
			{
				if (UpdateMgr.isQuitting)
				{
					Debug.LogError("WTF");
					return null;
				}
				new GameObject("PauseManager", typeof(PauseManager));
			}
			return mInst;
		}
	}

	public float UnpausedTimeScale
	{
		get
		{
			return mUnpausedTimeScale;
		}
	}

	private void Awake()
	{
		if (mInst == null)
		{
			mInst = this;
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnDestroy()
	{
		if (mInst == this)
		{
			mInst = null;
			Time.timeScale = 1f;
		}
	}

	public void SetUnpausedTimeScale(float s)
	{
		mUnpausedTimeScale = s;
		if (mPauseCount == 0)
		{
			Time.timeScale = s;
		}
	}

	public IDisposable Pause()
	{
		if (mPauseCount == 0)
		{
			Time.timeScale = 0f;
			if ((bool)Cordy.Inst)
			{
				Cordy.Inst.GetComponent<CordyInput>().DisableInput(null);
			}
		}
		mPauseCount++;
		return new PauseGuard();
	}

	public void Unpause()
	{
		Unpause(false);
	}

	public void Unpause(bool keepInputDisabled)
	{
		if (keepInputDisabled && mPauseCount > 0)
		{
			mPauseCount = 1;
		}
		mPauseCount--;
		if (mPauseCount == 0)
		{
			Time.timeScale = mUnpausedTimeScale;
			if (!keepInputDisabled && (bool)Cordy.Inst)
			{
				Cordy.Inst.GetComponent<CordyInput>().EnableInput(null);
			}
		}
	}

	public bool IsPaused()
	{
		if (mPauseCount > 0)
		{
			return true;
		}
		return false;
	}
}
