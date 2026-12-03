using System.Collections;
using UnityEngine;

public class CoroutineHandle
{
	internal GameObject mTarget;

	internal IEnumerator mFunction;

	internal CoroutineHandle mWaitSequence;

	internal float mWaitTime;

	internal bool mWaiting;

	internal bool mWaitingForTime;

	internal bool mWaitingForSequence;

	internal SequenceType mType;

	internal bool mZombie;

	internal bool mPaused;

	public bool IsDone
	{
		get
		{
			return mZombie;
		}
	}

	public CoroutineHandle(GameObject target, IEnumerator function, SequenceType type)
	{
		mTarget = target;
		mFunction = function;
		mWaiting = false;
		mType = type;
		mZombie = false;
		mPaused = false;
	}

	public void Pause(bool pause)
	{
		mPaused = pause;
	}

	public bool Update(float deltaTime)
	{
		if (mZombie)
		{
			return mZombie;
		}
		if (mTarget != null && !mTarget.active)
		{
			mZombie = true;
			return mZombie;
		}
		if (mPaused)
		{
			return mZombie;
		}
		if (mWaiting)
		{
			if (mWaitingForTime)
			{
				mWaitTime -= deltaTime;
				if (mWaitTime <= 0f)
				{
					mWaiting = false;
					mWaitingForTime = false;
				}
			}
			else if (mWaitingForSequence && mWaitSequence.mZombie)
			{
				mWaiting = false;
				mWaitingForSequence = false;
			}
		}
		else
		{
			do
			{
				if (!mFunction.MoveNext())
				{
					mZombie = true;
					break;
				}
			}
			while (ProcessMoveResult());
		}
		return mZombie;
	}

	internal bool ProcessMoveResult()
	{
		object current = mFunction.Current;
		if (current == null)
		{
			return false;
		}
		if (current is float)
		{
			mWaitTime += (float)current;
			mWaitingForTime = mWaitTime > 0f;
			mWaiting |= mWaitingForTime;
			return !mWaitingForTime;
		}
		if (current is CoroutineHandle)
		{
			mWaitSequence = (CoroutineHandle)current;
			mWaitingForSequence = !mWaitSequence.mZombie;
			mWaiting |= mWaitingForSequence;
			return !mWaitingForSequence;
		}
		return false;
	}
}
