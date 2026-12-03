using UnityEngine;

public class ProfilingHelper : ReloadableMonoBehaviour
{
	private const float kTimeInterval = 1f;

	private float mAccum;

	private float mFrames;

	private float mTimeLeft;

	private float mMinFPS = float.MaxValue;

	private float mMaxFPS = float.MinValue;

	private double mAccumFPS;

	private double mSamplesFPS;

	private void Awake()
	{
		mTimeLeft = 1f;
	}

	private void Update()
	{
		mTimeLeft -= RealTime.DeltaTime;
		mAccum += 1f / RealTime.DeltaTime;
		mFrames++;
		if (mTimeLeft < 0f)
		{
			float num = mAccum / mFrames;
			mMinFPS = Mathf.Min(mMinFPS, num);
			mMaxFPS = Mathf.Max(mMaxFPS, num);
			mAccumFPS += num;
			mSamplesFPS++;
			mTimeLeft = 1f;
			mAccum = 0f;
			mFrames = 0f;
		}
	}
}
