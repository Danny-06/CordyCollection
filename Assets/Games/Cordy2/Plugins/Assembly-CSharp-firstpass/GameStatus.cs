using UnityEngine;

public class GameStatus : ReloadableMonoBehaviour
{
	public static GameStatus Inst;

	public int zapCount;

	public float levelTime;

	private bool frozen;

	public int gearCount
	{
		get
		{
			return GameStatusData.Inst.gearCount;
		}
		set
		{
			GameStatusData.Inst.gearCount = value;
		}
	}

	public float totalTime
	{
		get
		{
			return GameStatusData.Inst.totalTime;
		}
		set
		{
			GameStatusData.Inst.totalTime = value;
		}
	}

	public int starCount
	{
		get
		{
			return GameStatusData.Inst.starCount;
		}
	}

	public int starCountExcludingExtras
	{
		get
		{
			return GameStatusData.Inst.starCountExcludingExtras;
		}
	}

	public static int TotalStarCount
	{
		get
		{
			return GameStatusData.Inst.totalStarCount;
		}
	}

	public static int FreeLevelCountExcludingBonus
	{
		get
		{
			return GameStatusData.Inst.freeLevelCountExcludingBonus;
		}
	}

	public static int FreeBonusLevelCount
	{
		get
		{
			return GameStatusData.Inst.freeBonusLevelCount;
		}
	}

	public event Delegates.Action<int> onGotZap;

	public event Delegates.Action<int> onEarnGear;

	private void Update()
	{
		if ((bool)CordyInput.Inst && CordyInput.Inst.enabled && (bool)Cordy.Inst && !Cordy.Inst.Body.isKinematic)
		{
			float deltaTime = Time.deltaTime;
			if (!frozen && (DialogFX.dialogShowingCount <= 0 || !(Cordy.Inst.Body.velocity.sqrMagnitude < 0.010000001f)))
			{
				levelTime += deltaTime;
			}
			totalTime += deltaTime;
		}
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

	public void EarnZap(int units)
	{
		if (!frozen)
		{
			zapCount += units;
			if (units > 0 && onGotZap != null)
			{
				onGotZap(zapCount);
			}
		}
	}

	public int EarnGear(int amount)
	{
		if (frozen)
		{
			return gearCount;
		}
		int num = gearCount;
		gearCount += amount;
		if (gearCount != num && amount > 0)
		{
			if (onEarnGear != null)
			{
				onEarnGear(amount);
			}
			GameStatusData.Inst.sessionGearEarnedCount += amount;
		}
		else
		{
			GameStatusData.Inst.sessionGearSpentOrLostCount -= amount;
		}
		return gearCount;
	}

	public bool IsLevelReached(string levelName, bool resultWhenUnknown = false)
	{
		LevelData levelData = LevelDatabase.Inst[levelName];
		if (levelData == null)
		{
			return resultWhenUnknown;
		}
		string prerequisite = levelData.prerequisite;
		if (prerequisite == null || prerequisite.Length == 0)
		{
			return true;
		}
		if (GameStatusData.Inst == null)
		{
			return resultWhenUnknown;
		}
		LevelStatusData existingLevelStatus = GameStatusData.Inst.GetExistingLevelStatus(LevelDatabase.GetSceneName(prerequisite));
		if (existingLevelStatus != null && existingLevelStatus.completed)
		{
			return true;
		}
		existingLevelStatus = GameStatusData.Inst.GetExistingLevelStatus(LevelDatabase.GetSceneName(levelName));
		if (existingLevelStatus != null && existingLevelStatus.completed)
		{
			return true;
		}
		return false;
	}

	public void Freeze()
	{
		frozen = true;
	}

	public void Thaw()
	{
		frozen = false;
	}
}
