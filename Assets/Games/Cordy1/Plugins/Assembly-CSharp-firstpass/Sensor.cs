using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Sensor : MonoBehaviour
{
	public bool collectContents;

	private Collider mCollider;

	private HashSet<Collider> mContents;

	private int mTriggerCount;

	private int mColliderCount;

	private Transform mRoot;

	public Collider Collider
	{
		get
		{
			return mCollider;
		}
	}

	public int TriggerCount
	{
		get
		{
			return mTriggerCount;
		}
	}

	public int ColliderCount
	{
		get
		{
			return mColliderCount;
		}
	}

	public int ContentCount
	{
		get
		{
			return mTriggerCount + mColliderCount;
		}
	}

	public HashSet<Collider> Contents
	{
		get
		{
			return mContents;
		}
	}

	public event Action<Collider> onEnter;

	public event Action<Collider> onExit;

	public void Reset()
	{
		mTriggerCount = 0;
		mColliderCount = 0;
	}

	private void Awake()
	{
		mCollider = base.GetComponent<Collider>();
		if (collectContents)
		{
			mContents = new HashSet<Collider>();
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (collectContents)
		{
			mContents.Add(c);
		}
		if (c.isTrigger)
		{
			mTriggerCount++;
		}
		else
		{
			mColliderCount++;
		}
		if (onEnter != null)
		{
			onEnter(c);
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (collectContents)
		{
			mContents.Remove(c);
		}
		if (c.isTrigger)
		{
			mTriggerCount--;
			if (mTriggerCount < 0)
			{
				mTriggerCount = 0;
			}
		}
		else
		{
			mColliderCount--;
			if (mColliderCount < 0)
			{
				mColliderCount = 0;
			}
		}
		if (onExit != null)
		{
			onExit(c);
		}
	}
}
