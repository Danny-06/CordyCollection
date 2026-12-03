using System.Collections;
using UnityEngine;

public class RealTime : MonoBehaviour
{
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
				mInst = new GameObject("RealTime", typeof(RealTime)).GetComponent<RealTime>();
			}
			return mInst;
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
		mCategorizedDeltas = new float[2];
		mCategorizedDeltas[0] = Time.deltaTime;
		mCategorizedDeltas[1] = Time.deltaTime;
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
