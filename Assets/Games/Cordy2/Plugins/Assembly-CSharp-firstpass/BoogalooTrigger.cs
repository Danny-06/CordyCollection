public class BoogalooTrigger : Dispatcher
{
	public event Callback onIntro;

	public event Callback onOutro;

	public event Callback onSpawn;

	public event Callback onRound1;

	public event Callback onRound2;

	public event Callback onRound3;

	public event Callback onHit;

	public event Callback onLastHit;

	public event Callback onBreak;

	public void Spawn()
	{
		if (onSpawn != null)
		{
			onSpawn(this);
		}
	}

	public void OnHit()
	{
		if (onHit != null)
		{
			onHit(this);
		}
	}

	public void OnLastHit()
	{
		if (onLastHit != null)
		{
			onLastHit(this);
		}
	}

	public void OnRound1()
	{
		if (onRound1 != null)
		{
			onRound1(this);
		}
	}

	public void OnRound2()
	{
		if (onRound2 != null)
		{
			onRound2(this);
		}
	}

	public void OnRound3()
	{
		if (onRound3 != null)
		{
			onRound3(this);
		}
	}

	public void Intro()
	{
		if (onIntro != null)
		{
			onIntro(this);
		}
	}

	public void Outro()
	{
		if (onOutro != null)
		{
			onOutro(this);
		}
	}

	public void Break()
	{
		if (onBreak != null)
		{
			onBreak(this);
		}
	}
}
