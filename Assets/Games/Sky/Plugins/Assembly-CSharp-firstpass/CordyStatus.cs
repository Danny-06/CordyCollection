using System;
using UnityEngine;

public class CordyStatus : MonoBehaviour
{
	public const int kMaxCharge = 6;

	public static CordyStatus Inst;

	public int chargeCount;

	public float cordyHeight;

	public float cordyMaxHeight;

	public float lifetimeMaxHeight;

	public float maxMaxHeight;

	public float maxMaxHeightProgression;

	public int sessionGearCount;

	public int tapChanceGameTokenCount;

	public int voltTokenCount;

	public bool shouldDoBumperBooster;

	public bool shouldDoBumperBlaster;

	private float maxHeightAlreadyAdded;

	public float levelTime = -1f;

	public float sessionTime;

	[NonSerialized]
	public float mLevelStartTime;

	[NonSerialized]
	public bool mLevelStartTimeValid;

	[NonSerialized]
	public float leaderboardHeight;

	private bool waitingForReset;

	private bool setNewRecord;

	public int displaySessionGearCount
	{
		get
		{
			return MathUtil.Min(sessionGearCount, Purchase.Inst.gearCount);
		}
	}

	public event Delegates.Action<int> onCharge;

	public event Delegates.Action<int> onDischarge;

	public event Delegates.Action<float> onHeightChange;

	public event Delegates.Action<float> onGoal;

	public event Delegates.Action<int> onEarnSessionGear;

	public event Delegates.Action<int> onEarnTapChanceToken;

	public event Delegates.Action<int> onEarnVoltToken;

	public void StartCountingTime()
	{
		mLevelStartTime = Time.time;
		mLevelStartTimeValid = true;
	}

	public void EndCountingTime()
	{
		if (mLevelStartTimeValid)
		{
			levelTime = Time.time - mLevelStartTime;
			sessionTime += levelTime;
			mLevelStartTime = -1f;
			mLevelStartTimeValid = false;
		}
	}

	public void EraseCountingTime(float delta)
	{
		if (mLevelStartTimeValid)
		{
			mLevelStartTime += delta;
		}
	}

	public void OnReachedGoal(bool isLastGoal)
	{
		EndCountingTime();
		if (onGoal != null)
		{
			onGoal(levelTime);
		}
		if (isLastGoal)
		{
			lifetimeMaxHeight += cordyHeight - maxHeightAlreadyAdded;
			maxMaxHeight = MathUtil.Max(maxMaxHeight, cordyHeight);
			maxMaxHeightProgression = MathUtil.Max(maxMaxHeightProgression, cordyHeight);
			maxHeightAlreadyAdded = cordyHeight;
			if (ResumeData.Inst != null)
			{
				ResumeData.Inst.SaveStats();
			}
		}
	}

	public void OnDeathStarted()
	{
		if (!waitingForReset)
		{
			EndCountingTime();
			sessionTime = 0f;
			if ((bool)FlurryHelper.Inst)
			{
				FlurryHelper.Inst.flurryLogEvent("Gameplay_GearsThisGame", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.ConsumablesUsedThisGame(), FlurryHelper.Inst.ConsumablesUsedLifetime(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.SessionGearCount(), FlurryHelper.Inst.LastLoadedTrackerName()));
				FlurryHelper.Inst.flurryLogEvent("Gameplay_FellFrom", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.ConsumablesUsedThisGame(), FlurryHelper.Inst.ConsumablesUsedLifetime(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.CurrentMaxHeight("FellFromHeight"), FlurryHelper.Inst.TimeElapsedThisGame(), FlurryHelper.Inst.LastLoadedTrackerName()));
				FlurryHelper.Inst.flurryLogEvent("FunnelPostGame_GameEnds", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.CurrentMaxHeight("FellFromHeight"), FlurryHelper.Inst.AchievementsEarned(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.TimeElapsedThisGame()));
				FlurryHelper.Inst.ClearSessionData();
				FlurryHelper.Inst.gameInProgress = false;
				FlurryHelper.Inst.lastGameHeight = cordyMaxHeight;
			}
			ResumeData.Inst.lifetimeHeight += cordyMaxHeight;
			lifetimeMaxHeight += cordyMaxHeight - maxHeightAlreadyAdded;
			maxMaxHeight = MathUtil.Max(maxMaxHeight, cordyMaxHeight);
			maxMaxHeightProgression = MathUtil.Max(maxMaxHeightProgression, cordyMaxHeight);
			maxHeightAlreadyAdded = cordyMaxHeight;
			if (ResumeData.Inst != null)
			{
				ResumeData.Inst.SaveStats();
			}
			waitingForReset = true;
		}
	}

	public void OnReset()
	{
		maxHeightAlreadyAdded = 0f;
		cordyMaxHeight = cordyHeight;
		sessionGearCount = 0;
		waitingForReset = false;
		setNewRecord = false;
	}

	public void Charge(int units)
	{
		if (units > 0 && chargeCount < 6)
		{
			chargeCount += units;
			if (chargeCount > 6)
			{
				chargeCount = 6;
			}
			if (onCharge != null)
			{
				onCharge(chargeCount);
			}
		}
	}

	public void Discharge(int units)
	{
		if (units > 0 && chargeCount >= units)
		{
			chargeCount -= units;
			if (onDischarge != null)
			{
				onDischarge(chargeCount);
			}
		}
	}

	public void HeightChange(float height)
	{
		cordyHeight = height;
		if (onHeightChange != null)
		{
			onHeightChange(cordyHeight);
		}
		cordyMaxHeight = MathUtil.Max(cordyMaxHeight, height);
		if (leaderboardHeight < cordyMaxHeight)
		{
			leaderboardHeight = cordyMaxHeight;
		}
		if (cordyHeight > maxMaxHeight && !setNewRecord && maxMaxHeight != 0f)
		{
			setNewRecord = true;
			NewRecordPopUpUI.Inst.Show();
		}
	}

	public int EarnSessionGear(int amount)
	{
		int num = sessionGearCount;
		sessionGearCount += amount;
		if (sessionGearCount != num && amount > 0 && onEarnSessionGear != null)
		{
			onEarnSessionGear(amount);
		}
		return sessionGearCount;
	}

	public int EarnTapChanceGameToken(int amount)
	{
		int num = tapChanceGameTokenCount;
		tapChanceGameTokenCount += amount;
		if (tapChanceGameTokenCount != num && amount > 0 && onEarnTapChanceToken != null)
		{
			onEarnTapChanceToken(amount);
		}
		return tapChanceGameTokenCount;
	}

	public int EarnVoltToken(int amount)
	{
		int num = voltTokenCount;
		voltTokenCount += amount;
		if (voltTokenCount != num && onEarnVoltToken != null)
		{
			onEarnVoltToken(amount);
		}
		return voltTokenCount;
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}
}
