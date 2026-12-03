using System.Collections;
using UnityEngine;

public class ResumeData : IStorable
{
	public const string kSaveKey = "ResumeData";

	public bool resume;

	public float resumeHeight;

	public float lifetimeHeight;

	public float lifetimeMaxHeight;

	public float maxMaxHeight;

	public float maxMaxHeightProgression;

	public float cordyMaxHeight;

	public float levelTime = -1f;

	public bool mLevelStartTimeValid;

	public int sessionGearCount;

	public int tapChanceGameToken;

	public int voltTokenCount;

	private bool mSavedRecently;

	private bool mIsReady;

	public static ResumeData Inst;

	public object Clone()
	{
		return MemberwiseClone();
	}

	public bool Set(ResumeData copy)
	{
		if (copy == null)
		{
			return false;
		}
		resume = copy.resume;
		resumeHeight = copy.resumeHeight;
		cordyMaxHeight = copy.cordyMaxHeight;
		lifetimeHeight = copy.lifetimeHeight;
		lifetimeMaxHeight = copy.lifetimeMaxHeight;
		maxMaxHeight = copy.maxMaxHeight;
		maxMaxHeightProgression = copy.maxMaxHeightProgression;
		levelTime = copy.levelTime;
		mLevelStartTimeValid = copy.mLevelStartTimeValid;
		ApplyToCordy();
		return true;
	}

	public static void StaticInitialize()
	{
		if (Inst == null)
		{
			Inst = new ResumeData();
			if (!Inst.Load())
			{
				Inst.resume = false;
				Inst.resumeHeight = 0f;
			}
		}
	}

	public void Clear()
	{
		Set(new ResumeData());
	}

	public void ClearStory()
	{
		resume = false;
		maxMaxHeightProgression = 0f;
		ApplyToCordy();
	}

	public bool Load()
	{
		GamePrefs.Load();
		mIsReady = true;
		return Set(GamePrefs.Get<ResumeData>("ResumeData", null));
	}

	public void Save()
	{
		if (mIsReady)
		{
			GamePrefs.Set("ResumeData", this);
			AutoSaver.SaveNow();
		}
	}

	public void SaveStats(bool saveNow = true)
	{
		lifetimeMaxHeight = CordyStatus.Inst.lifetimeMaxHeight;
		maxMaxHeight = CordyStatus.Inst.maxMaxHeight;
		maxMaxHeightProgression = CordyStatus.Inst.maxMaxHeightProgression;
		if (saveNow)
		{
			Save();
		}
	}

	public void SaveNewResumeHeight(float height)
	{
		SaveStats(false);
		resumeHeight = height;
		cordyMaxHeight = CordyStatus.Inst.cordyMaxHeight;
		levelTime = Time.time - CordyStatus.Inst.mLevelStartTime;
		mLevelStartTimeValid = CordyStatus.Inst.mLevelStartTimeValid;
		sessionGearCount = CordyStatus.Inst.sessionGearCount;
		tapChanceGameToken = CordyStatus.Inst.tapChanceGameTokenCount;
		voltTokenCount = CordyStatus.Inst.voltTokenCount;
		resume = true;
		if (!mSavedRecently)
		{
			UpdateMgr.Inst.StartSequence(null, DoSaveNewResumeHeight(), SequenceType.RealTime, true);
		}
	}

	private IEnumerator DoSaveNewResumeHeight()
	{
		mSavedRecently = true;
		Save();
		yield return WaitTimer.Wait(5f);
		mSavedRecently = false;
	}

	public void ApplyToCordy()
	{
		if (CordyStatus.Inst != null)
		{
			CordyStatus.Inst.lifetimeMaxHeight = lifetimeMaxHeight;
			CordyStatus.Inst.maxMaxHeight = maxMaxHeight;
			CordyStatus.Inst.maxMaxHeightProgression = maxMaxHeightProgression;
			if (resume)
			{
				CordyStatus.Inst.mLevelStartTime = Time.time - levelTime;
				CordyStatus.Inst.mLevelStartTimeValid = mLevelStartTimeValid;
				CordyStatus.Inst.cordyMaxHeight = cordyMaxHeight;
				CordyStatus.Inst.sessionGearCount = sessionGearCount;
				CordyStatus.Inst.tapChanceGameTokenCount = tapChanceGameToken;
				CordyStatus.Inst.voltTokenCount = voltTokenCount;
			}
		}
		if (resume && Cordy.Inst != null)
		{
			Cordy.Inst.Body.position = new Vector3(0f, resumeHeight, 0f);
			if (!Cordy.Inst.Body.isKinematic)
			{
				Cordy.Inst.Body.velocity = new Vector3(0f, 0f, 0f);
			}
			Cordy.Inst.GetComponent<CordyCamera>().ResetEasing();
		}
	}
}
