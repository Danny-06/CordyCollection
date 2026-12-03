using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZapFX : Dispatcher
{
	public LightningController lightningPrefab;

	public Transform alternateRoot;

	public float duration = 1f;

	public bool doDamp = true;

	private List<Parametric> mSplines;

	private TubeFX[] mTubes;

	private bool mFirstTime = true;

	public event Callback onComplete;

	public void Zap(Dispatcher sender)
	{
		StartCoroutine(DoZap(mFirstTime));
		mFirstTime = false;
	}

	public void SetOn(Dispatcher sender)
	{
		for (int i = 0; i < mTubes.Length; i++)
		{
			mTubes[i].SetGlowRatio(1f);
		}
		mFirstTime = false;
	}

	public void SetOff(Dispatcher sender)
	{
		for (int i = 0; i < mTubes.Length; i++)
		{
			mTubes[i].SetGlowRatio(0f);
		}
	}

	private void Start()
	{
		if ((bool)alternateRoot)
		{
			InitFrom(alternateRoot);
		}
		else
		{
			InitFrom(base.transform);
		}
	}

	private void InitFrom(Transform root)
	{
		mTubes = root.GetComponentsInChildren<TubeFX>();
		mSplines = new List<Parametric>(root.GetComponentsInChildren<Parametric>());
		CompositeSpline[] composites = root.GetComponentsInChildren<CompositeSpline>();
		mSplines.RemoveAll((Parametric spline) =>
		{
			for (int i = 0; i < composites.Length; i++)
			{
				if (composites[i].Contains(spline))
				{
					return true;
				}
			}
			return false;
		});
	}

	private IEnumerator DoZap(bool firstTime)
	{
		LightningController[] controllers = new LightningController[mSplines.Count];
		for (int i = 0; i < mSplines.Count; i++)
		{
			controllers[i] = SceneHelper.Duplicate(lightningPrefab, mSplines[i].PositionAt(0f), Quaternion.LookRotation(mSplines[i].DirectionAt(0f)));
		}
		Color c = Color.white;
		float dInv = 1f / duration;
		for (float t = 0f; t < duration; t += RealTime.DeltaTime)
		{
			float u = t * dInv;
			c.a = 1f - u * u;
			for (int j = 0; j < controllers.Length; j++)
			{
				controllers[j].Root.position = mSplines[j].PositionAt(u);
				if (!doDamp)
				{
					controllers[j].Mat.SetColor("_Color", c);
				}
			}
			if (firstTime)
			{
				for (int k = 0; k < mTubes.Length; k++)
				{
					mTubes[k].SetGlowRatio(u);
				}
			}
			yield return null;
		}
		if (doDamp)
		{
			for (int l = 0; l < controllers.Length; l++)
			{
				controllers[l].DampAndDestroy();
				controllers[l] = null;
			}
		}
		else
		{
			for (int m = 0; m < controllers.Length; m++)
			{
				Object.Destroy(controllers[m].gameObject);
				controllers[m] = null;
			}
		}
		if (onComplete != null)
		{
			onComplete(this);
		}
	}
}
