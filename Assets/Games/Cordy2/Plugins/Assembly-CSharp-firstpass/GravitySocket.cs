using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class GravitySocket : Trigger<GravitySocketHook>
{
	public float power = 100f;

	public float minDistance = 0.5f;

	public float coneAngle = 50f;

	public bool isFreezing;

	public bool allowFreezeOffPlane;

	public bool lockOutlet;

	private bool done;

	private bool mIsEnabled = true;

	private List<GravitySocketHook> mPullees = new List<GravitySocketHook>();

	private float mConeAngleCos;

	private GravitySocketHook mCurrent;

	private Predicate<GravitySocketHook> gsPred;

	public event Callback onSnapped;

	public event Callback onUnsnapped;

	public void SetEnable(bool enable)
	{
		mIsEnabled = enable;
	}

	private void Start()
	{
		mConeAngleCos = Mathf.Cos(coneAngle * ((float)Math.PI / 180f));
		gsPred = (GravitySocketHook pullee) => pullee == mCurrent && !pullee.IsPullable();
	}

	private void Update()
	{
		if (mPullees.RemoveAll(gsPred) > 0)
		{
			mCurrent = null;
			if (onUnsnapped != null)
			{
				onUnsnapped(this);
			}
		}
		if (!mIsEnabled)
		{
			return;
		}
		if (mCurrent == null)
		{
			isFreezing = false;
			int count = mPullees.Count;
			for (int i = 0; i < count; i++)
			{
				GravitySocketHook gravitySocketHook = mPullees[i];
				IGravitySocketPullee pullee = gravitySocketHook.GetPullee();
				if (pullee == null)
				{
					continue;
				}
				Vector3 position = pullee.GetPosition();
				Vector3 vector = base.transform.position - position;
				float sqrMagnitude = vector.sqrMagnitude;
				if (sqrMagnitude > minDistance * minDistance)
				{
					vector.Normalize();
					float num = Vector3.Dot(vector, base.transform.up * -1f);
					if (num >= mConeAngleCos)
					{
						pullee.AddForce(vector * power);
					}
					continue;
				}
				pullee.Freeze(base.transform.position, allowFreezeOffPlane);
				mCurrent = gravitySocketHook;
				if (onSnapped != null && !done)
				{
					onSnapped(this);
				}
				if (!lockOutlet)
				{
					continue;
				}
				done = true;
				MonoBehaviour monoBehaviour = pullee.GetMonoBehaviour();
				if ((bool)monoBehaviour)
				{
					Outlet component = monoBehaviour.GetComponent<Outlet>();
					if ((bool)component)
					{
						component.enabled = false;
					}
				}
			}
		}
		else
		{
			isFreezing = true;
			IGravitySocketPullee pullee2 = mCurrent.GetPullee();
			if (pullee2 != null)
			{
				pullee2.Freeze(base.transform.position, allowFreezeOffPlane);
			}
		}
	}

	protected override void OnEnter(GravitySocketHook pullee)
	{
		if ((bool)pullee)
		{
			mPullees.Add(pullee);
		}
	}

	protected override void OnExit(GravitySocketHook pullee)
	{
		if (!pullee)
		{
			return;
		}
		if (pullee == mCurrent)
		{
			mCurrent = null;
			if (onUnsnapped != null)
			{
				onUnsnapped(this);
			}
		}
		mPullees.Remove(pullee);
	}
}
