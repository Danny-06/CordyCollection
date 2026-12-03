public class ComboCounter
{
	public int comboTotal;

	public int comboCount;

	public int comboMask;

	public int comboCountdown;

	public Spawnable tail;

	public void Reset()
	{
		comboMask = 0;
		comboCount = 0;
		comboCountdown = comboTotal;
	}

	public void SetComplete(int i)
	{
		if ((comboMask & (1 << i)) == 0)
		{
			comboCount++;
			comboMask |= 1 << i;
		}
	}

	public bool IsComplete(int i)
	{
		return (comboMask & (1 << i)) != 0;
	}

	public bool IsComplete()
	{
		return comboCount == comboTotal;
	}

	public bool OneLeft()
	{
		return comboCount == comboTotal - 1;
	}

	public void SatisfyRequirement()
	{
		comboCountdown--;
	}

	public void AddRequirement(int n = 1)
	{
		comboCountdown += n;
	}

	public bool IsSatisfied()
	{
		return comboCountdown <= 0;
	}
}
