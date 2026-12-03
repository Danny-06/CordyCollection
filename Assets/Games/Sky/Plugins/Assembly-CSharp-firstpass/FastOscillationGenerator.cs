using System;
using UnityEngine;

[AddComponentMenu("Signals/Fast Oscillation Generator")]
public class FastOscillationGenerator : MonoBehaviour
{
	public int resolution = 10;

	public float oscillationsPerSecond = 1f;

	private Complex mDelta;

	private Complex mCurrent;

	private float mTimePerStep;

	private float mTimePerStepInv;

	private float mTimer;

	private float mPrev;

	private float mValue;

	public float Value
	{
		get
		{
			return mValue;
		}
	}

	private void Start()
	{
		float num = 1f / (float)resolution;
		mTimePerStep = num / oscillationsPerSecond;
		mTimePerStepInv = 1f / mTimePerStep;
		mDelta = Complex.Rotation((float)Math.PI * 2f * num);
		mCurrent = Complex.One;
	}

	private void Update()
	{
		mTimer += Time.deltaTime;
		while (mTimer > mTimePerStep)
		{
			mPrev = mCurrent.y;
			mCurrent *= mDelta;
			mTimer -= mTimePerStep;
		}
		float num = mTimer * mTimePerStepInv;
		mValue = mPrev + num * (mCurrent.y - mPrev);
	}
}
