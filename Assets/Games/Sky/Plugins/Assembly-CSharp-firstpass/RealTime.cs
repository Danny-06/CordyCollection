using System.Collections;
using UnityEngine;

public class RealTime : MonoBehaviour
{
	private float mFixedDeltaTime;

	private static RealTime mInst;

	private float mPrevious;

	private float[] mCategorizedDeltas;

	public static float DeltaTime
	{
		get
		{
			return Inst.mCategorizedDeltas[0];
		}
	}

	public static RealTime Inst
	{
		get
		{
			if (!mInst)
			{
				mInst = SceneHelper.Find<RealTime>();
				if (!mInst)
				{
					mInst = new GameObject("RealTime", typeof(RealTime)).GetComponent<RealTime>();
				}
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

	public Coroutine WaitForSeconds(float dt)
	{
		return StartCoroutine(DoWaitForSeconds(dt));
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
		mPrevious = Time.realtimeSinceStartup;
		mFixedDeltaTime = 1f / 30f;
		mCategorizedDeltas = new float[3];
		mCategorizedDeltas[0] = Time.deltaTime;
		mCategorizedDeltas[1] = Time.deltaTime;
		mCategorizedDeltas[2] = mFixedDeltaTime;
	}

	private void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (Time.timeScale == 1f)
		{
			mCategorizedDeltas[0] = Mathf.Min(Time.deltaTime, Time.maximumDeltaTime);
		}
		else
		{
			mCategorizedDeltas[0] = Mathf.Min(realtimeSinceStartup - mPrevious, Time.maximumDeltaTime);
		}
		mPrevious = realtimeSinceStartup;
		mCategorizedDeltas[1] = Time.deltaTime;
	}
}
