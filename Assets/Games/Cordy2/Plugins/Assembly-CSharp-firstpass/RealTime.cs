using System.Collections;
using UnityEngine;

public class RealTime : MonoBehaviour
{
	private float mFixedDeltaTime;

	private static RealTime mInst;

	private float mPrevious;

	private float[] mCategorizedDeltas;

	private float[] mCategorizedTimes;

	public static float DeltaTime
	{
		get
		{
			return Inst.mCategorizedDeltas[0];
		}
	}

	public static float TimeNow
	{
		get
		{
			return Inst.mCategorizedTimes[0];
		}
	}

	public static RealTime Inst
	{
		get
		{
			if (!mInst)
			{
				mInst = new GameObject("RealTime", typeof(RealTime)).GetComponent<RealTime>();
			}
			return mInst;
		}
	}

	public float fixedDeltaTime
	{
		get
		{
			return mFixedDeltaTime;
		}
		set
		{
			mCategorizedDeltas[2] = (mFixedDeltaTime = value);
		}
	}

	public static float DeltaFor(TimeCategory cat)
	{
		return Inst.mCategorizedDeltas[(int)cat];
	}

	public static float TimeFor(TimeCategory cat)
	{
		return Inst.mCategorizedTimes[(int)cat];
	}

	private IEnumerator DoWaitForSeconds(float dt)
	{
		while (dt > 0f)
		{
			yield return null;
			dt -= mCategorizedDeltas[0];
		}
	}

	private void Awake()
	{
		if (mInst == null)
		{
			mInst = this;
		}
		mPrevious = Time.realtimeSinceStartup;
		mFixedDeltaTime = 1f / 30f;
		mCategorizedDeltas = new float[3];
		mCategorizedDeltas[0] = Time.deltaTime;
		mCategorizedDeltas[1] = Time.deltaTime;
		mCategorizedDeltas[2] = mFixedDeltaTime;
		mCategorizedTimes = new float[3];
		mCategorizedTimes[0] = Time.realtimeSinceStartup;
		mCategorizedTimes[1] = Time.time;
		mCategorizedTimes[2] = 0f;
	}

	private void OnDestroy()
	{
		if (mInst == this)
		{
			mInst = null;
		}
	}

	private void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float a = ((Time.timeScale != 1f) ? (realtimeSinceStartup - mPrevious) : Time.deltaTime);
		mCategorizedDeltas[0] = Mathf.Min(a, Time.maximumDeltaTime);
		mCategorizedDeltas[1] = Time.deltaTime;
		mCategorizedTimes[0] = realtimeSinceStartup;
		mCategorizedTimes[1] = Time.time;
		mCategorizedTimes[2] += mFixedDeltaTime;
		mPrevious = realtimeSinceStartup;
	}
}
