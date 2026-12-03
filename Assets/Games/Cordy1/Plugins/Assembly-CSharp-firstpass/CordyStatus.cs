using System;
using UnityEngine;

public class CordyStatus : MonoBehaviour
{
	public const int kMaxCharge = 6;

	public int chargeCount;

	public int gearCount;

	public float playSeconds;

	public event Action<int> onCharge;

	public event Action<int> onDischarge;

	public event Action<int> onEarnedGears;

	private void Update()
	{
		if (!PauseManager.Inst.IsPaused())
		{
			playSeconds += RealTime.DeltaTime;
		}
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

	public void EarnGears(int count)
	{
		if (count > 0)
		{
			gearCount += count;
			if (onEarnedGears != null)
			{
				onEarnedGears(gearCount);
			}
		}
	}
}
