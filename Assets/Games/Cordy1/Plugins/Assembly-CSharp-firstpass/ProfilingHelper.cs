using UnityEngine;

public class ProfilingHelper : MonoBehaviour
{
	private const float kTimeInterval = 1f;

	private float mAccum;

	private float mFrames;

	private float mTimeLeft;

	private float mMinFPS = float.MaxValue;

	private float mMaxFPS = float.MinValue;

	private double mAccumFPS;

	private double mSamplesFPS;

	private Rect mLabelRect;

	private void Awake()
	{
		mTimeLeft = 1f;
		float num = 0.25f;
		mLabelRect = new Rect(0f, num * (float)PortScreen.height, PortScreen.width, (1f - num) * (float)PortScreen.height);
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

	private void OnGUI()
	{
		GUI.Label(mLabelRect, string.Format("MinFPS: {0}\nMaxFPS: {1}\nAvgFPS:{2}\n", mMinFPS.ToString("f2"), mMaxFPS.ToString("f2"), (mAccumFPS / mSamplesFPS).ToString("f2")));
	}
}
