public class EventCounter : Dispatcher
{
	public int count = 1;

	private int mCount;

	public event Callback onCounted;

	public void Reset(Dispatcher sender)
	{
		mCount = 0;
	}

	public void Increment(Dispatcher sender)
	{
		if (mCount <= -1)
		{
			return;
		}
		mCount++;
		if (mCount == count)
		{
			if (onCounted != null)
			{
				onCounted(this);
			}
			mCount = -1;
		}
	}
}
