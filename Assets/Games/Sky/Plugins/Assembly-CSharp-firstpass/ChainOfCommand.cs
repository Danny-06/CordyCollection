using System.Collections.Generic;

public class ChainOfCommand
{
	public struct Subscriber
	{
		public int priority;

		public Callback callback;

		public string debug;
	}

	public delegate bool Callback(TouchRef arg);

	private List<Subscriber> mSubscribers;

	private List<Callback> mRemoveQueue;

	private List<Subscriber> mAddQueue;

	private int mCurrent = -1;

	public bool IsExecuting
	{
		get
		{
			return mCurrent >= 0;
		}
	}

	public ChainOfCommand()
	{
		mSubscribers = new List<Subscriber>();
		mRemoveQueue = new List<Callback>();
		mAddQueue = new List<Subscriber>();
	}

	public void Subscribe(Callback callback)
	{
		Subscribe(callback, 0, string.Empty);
	}

	public void Subscribe(Callback callback, int priority, string debug = "")
	{
		if (IsExecuting)
		{
			Subscriber item = default(Subscriber);
			item.callback = callback;
			item.priority = priority;
			item.debug = debug;
			mAddQueue.Add(item);
			return;
		}
		for (int i = 0; i < mSubscribers.Count; i++)
		{
			Subscriber subscriber = mSubscribers[i];
			if (subscriber.callback == callback)
			{
				if (subscriber.priority == priority)
				{
					return;
				}
				mSubscribers.RemoveAt(i);
				break;
			}
		}
		Subscriber item2 = default(Subscriber);
		item2.callback = callback;
		item2.priority = priority;
		item2.debug = debug;
		for (int j = 0; j < mSubscribers.Count; j++)
		{
			if (mSubscribers[j].priority < priority)
			{
				mSubscribers.Insert(j, item2);
				return;
			}
		}
		mSubscribers.Add(item2);
	}

	public void Unsubscribe(Callback callback)
	{
		if (IsExecuting)
		{
			mRemoveQueue.Add(callback);
		}
		for (int i = 0; i < mSubscribers.Count; i++)
		{
			if (mSubscribers[i].callback == callback)
			{
				mSubscribers.RemoveAt(i);
				break;
			}
		}
	}

	public void UnsubscribeAll()
	{
		mSubscribers.Clear();
		mAddQueue.Clear();
		mRemoveQueue.Clear();
	}

	public void ExecuteCommand(TouchRef arg)
	{
		if (IsExecuting)
		{
			return;
		}
		try
		{
			for (mCurrent = 0; mCurrent < mSubscribers.Count; mCurrent++)
			{
				Callback callback = mSubscribers[mCurrent].callback;
				if (!mRemoveQueue.Contains(callback) && !callback(arg))
				{
					break;
				}
			}
		}
		finally
		{
			mCurrent = -1;
			foreach (Callback item in mRemoveQueue)
			{
				Unsubscribe(item);
			}
			foreach (Subscriber item2 in mAddQueue)
			{
				Subscribe(item2.callback, item2.priority, string.Empty);
			}
			mAddQueue.Clear();
			mRemoveQueue.Clear();
		}
	}
}
