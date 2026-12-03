public class BreakableSensor : Trigger<BreakerHook>
{
	private Breakable mBreakable;

	public void Initialize(Breakable breakable)
	{
		mBreakable = breakable;
	}

	protected override void OnEnter(BreakerHook breaker)
	{
		if ((bool)mBreakable && (bool)breaker && breaker.Break(base.transform.position))
		{
			mBreakable.Break(this);
			breaker.OnBreak();
		}
	}
}
