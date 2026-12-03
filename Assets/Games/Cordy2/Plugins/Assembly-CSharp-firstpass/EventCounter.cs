public class EventCounter : Dispatcher
{
	public int startingCount;

	public int count = 1;

	private int mCount;

	public event Callback onCounted;

	protected override void Awake()
	{
		base.Awake();
		mCount = startingCount;
	}

	public void Reset(Dispatcher sender)
	{
		mCount = startingCount;
	}

	public void Increment(Dispatcher sender)
	{
		if (mCount <= -1 || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		mCount++;
		if (mCount == count)
		{
			if (onCounted != null && (bool)MetagameHelper.Inst && MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay)
			{
				onCounted(this);
			}
			mCount = -1;
		}
	}

	public void Decrement(Dispatcher sender)
	{
		if (mCount > 0 && base.gameObject.activeInHierarchy)
		{
			mCount--;
		}
	}

	public void UnSet(Dispatcher sender)
	{
		mCount = -1;
	}
}
